using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001F6 RID: 502
public class HBHFSensor : global::BaseDetector
{
	// Token: 0x0600228A RID: 8842 RVA: 0x000D6478 File Offset: 0x000D4678
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HBHFSensor.OnRpcMessage", 0))
		{
			if (rpc == 4073303808U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetConfig ");
				}
				using (TimeWarning.New("SetConfig", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4073303808U, "SetConfig", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4073303808U, "SetConfig", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage config = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetConfig(config);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetConfig", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x0600228B RID: 8843 RVA: 0x000D6648 File Offset: 0x000D4848
	public int DetectedPlayers
	{
		get
		{
			return this.detectedPlayers;
		}
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x000D6650 File Offset: 0x000D4850
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return Mathf.Min(this.detectedPlayers, this.GetCurrentEnergy());
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x000D6664 File Offset: 0x000D4864
	public override void OnObjects()
	{
		base.OnObjects();
		this.UpdatePassthroughAmount();
		base.InvokeRandomized(new Action(this.UpdatePassthroughAmount), 0f, 1f, 0.1f);
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x000D6694 File Offset: 0x000D4894
	public override void OnEmpty()
	{
		base.OnEmpty();
		this.UpdatePassthroughAmount();
		base.CancelInvoke(new Action(this.UpdatePassthroughAmount));
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x000D66B4 File Offset: 0x000D48B4
	public void UpdatePassthroughAmount()
	{
		if (base.isClient)
		{
			return;
		}
		if (!this.IsPowered())
		{
			return;
		}
		int num = this.detectedPlayers;
		this.detectedPlayers = 0;
		if (this.myTrigger.entityContents != null && this.myTrigger.entityContents.Count > 0)
		{
			global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
			foreach (global::BaseEntity baseEntity in this.myTrigger.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && Interface.CallHook("OnSensorDetect", this, basePlayer) == null && !(basePlayer == null) && !basePlayer.IsDead() && !basePlayer.IsSleeping() && basePlayer.isServer)
				{
					bool flag = buildingPrivilege != null && buildingPrivilege.IsAuthed(basePlayer);
					if ((!flag || this.ShouldIncludeAuthorized()) && (flag || this.ShouldIncludeOthers()) && baseEntity.IsVisible(base.transform.position + base.transform.forward * 0.1f, (float)this.range))
					{
						this.detectedPlayers++;
					}
				}
			}
		}
		if (num != this.detectedPlayers)
		{
			this.MarkDirty();
			if (this.detectedPlayers > num)
			{
				global::Effect.server.Run(this.detectUp.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				return;
			}
			if (this.detectedPlayers < num)
			{
				global::Effect.server.Run(this.detectDown.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x000D6880 File Offset: 0x000D4A80
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SetConfig(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.CanUse(player))
		{
			bool b = msg.read.Bit();
			bool b2 = msg.read.Bit();
			base.SetFlag(global::BaseEntity.Flags.Reserved3, b, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, b2, false, true);
			int num = msg.read.Int32();
			this.SetRange(num);
		}
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x000D68F0 File Offset: 0x000D4AF0
	public void SetRange(int value)
	{
		value = Mathf.Clamp(value, global::HBHFSensor.MinRange, global::HBHFSensor.MaxRange);
		this.range = value;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x000D6914 File Offset: 0x000D4B14
	public bool CanUse(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseHBHFSensor", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return player.CanBuild();
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x000D6944 File Offset: 0x000D4B44
	public bool ShouldIncludeAuthorized()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x000D6954 File Offset: 0x000D4B54
	public bool ShouldIncludeOthers()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x000D6964 File Offset: 0x000D4B64
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericInt1 = this.range;
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x000D6984 File Offset: 0x000D4B84
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.range = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x04001172 RID: 4466
	public static int MinRange = 2;

	// Token: 0x04001173 RID: 4467
	public static int MaxRange = 10;

	// Token: 0x04001174 RID: 4468
	public int range = 10;

	// Token: 0x04001175 RID: 4469
	public global::GameObjectRef detectUp;

	// Token: 0x04001176 RID: 4470
	public global::GameObjectRef detectDown;

	// Token: 0x04001177 RID: 4471
	public global::GameObjectRef panelPrefab;

	// Token: 0x04001178 RID: 4472
	public const global::BaseEntity.Flags Flag_IncludeOthers = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001179 RID: 4473
	public const global::BaseEntity.Flags Flag_IncludeAuthed = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400117A RID: 4474
	private int detectedPlayers;
}
