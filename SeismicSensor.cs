using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002A5 RID: 677
public class SeismicSensor : global::IOEntity
{
	// Token: 0x06002C49 RID: 11337 RVA: 0x001191BC File Offset: 0x001173BC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SeismicSensor.OnRpcMessage", 0))
		{
			if (rpc == 128851379U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetRange ");
				}
				using (TimeWarning.New("RPC_SetRange", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(128851379U, "RPC_SetRange", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(128851379U, "RPC_SetRange", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_SetRange(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetRange", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x0011938C File Offset: 0x0011758C
	public void SetVibrationLevel(int value)
	{
		float num = (float)value;
		if (num <= 0f)
		{
			this.SetOff();
			return;
		}
		if (num > (float)this.vibrationLevel)
		{
			this.vibrationLevel = Mathf.RoundToInt(num);
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			this.MarkDirty();
		}
		if (base.IsInvoking(new Action(this.SetOff)))
		{
			base.CancelInvoke(new Action(this.SetOff));
		}
		base.Invoke(new Action(this.SetOff), 3f);
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x00119410 File Offset: 0x00117610
	public int GetVibrationLevel()
	{
		return this.vibrationLevel;
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x00119418 File Offset: 0x00117618
	private void SetOff()
	{
		this.vibrationLevel = 0;
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x06002C4D RID: 11341 RVA: 0x00119434 File Offset: 0x00117634
	public void SetRange(int value)
	{
		value = Mathf.Clamp(value, global::SeismicSensor.MinRange, global::SeismicSensor.MaxRange);
		this.range = value;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002C4E RID: 11342 RVA: 0x00119458 File Offset: 0x00117658
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void RPC_SetRange(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || !player.CanBuild())
		{
			return;
		}
		int num = msg.read.Int32();
		this.SetRange(num);
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x00119494 File Offset: 0x00117694
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		if (inputAmount == 0)
		{
			this.ResetIOState();
		}
	}

	// Token: 0x06002C50 RID: 11344 RVA: 0x001194A8 File Offset: 0x001176A8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!this.IsPowered())
		{
			return 0;
		}
		return this.vibrationLevel;
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x001194BC File Offset: 0x001176BC
	public override void ResetIOState()
	{
		this.vibrationLevel = 0;
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002C52 RID: 11346 RVA: 0x001194D0 File Offset: 0x001176D0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericInt1 = this.range;
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x001194F0 File Offset: 0x001176F0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.range = info.msg.ioEntity.genericInt1;
			if (info.fromDisk && base.isServer)
			{
				this.SetVibrationLevel(0);
			}
		}
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x00119540 File Offset: 0x00117740
	public static void Notify(Vector3 position, int value)
	{
		if (value == 0)
		{
			return;
		}
		int inSphereFast = global::BaseEntity.Query.Server.GetInSphereFast(position, (float)global::SeismicSensor.MaxRange, global::SeismicSensor.resultBuffer, new Func<global::BaseEntity, bool>(global::SeismicSensor.FilterOutSensors));
		for (int i = 0; i < inSphereFast; i++)
		{
			global::SeismicSensor seismicSensor = global::SeismicSensor.resultBuffer[i] as global::SeismicSensor;
			Vector3 position2 = seismicSensor.transform.position;
			float sqrMagnitude = (position - position2).sqrMagnitude;
			float num = (float)seismicSensor.range + 0.5f;
			if (sqrMagnitude < num * num)
			{
				seismicSensor.SetVibrationLevel(value);
			}
		}
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x001195C8 File Offset: 0x001177C8
	private static bool FilterOutSensors(global::BaseEntity entity)
	{
		global::SeismicSensor seismicSensor = entity as global::SeismicSensor;
		return seismicSensor != null && seismicSensor.IsValidEntityReference<global::SeismicSensor>() && seismicSensor.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x040018B7 RID: 6327
	public static int MinRange = 1;

	// Token: 0x040018B8 RID: 6328
	public static int MaxRange = 30;

	// Token: 0x040018B9 RID: 6329
	public int range = 30;

	// Token: 0x040018BA RID: 6330
	public global::GameObjectRef sensorPanelPrefab;

	// Token: 0x040018BB RID: 6331
	private int vibrationLevel;

	// Token: 0x040018BC RID: 6332
	private const int holdTime = 3;

	// Token: 0x040018BD RID: 6333
	private static readonly global::BaseEntity[] resultBuffer = new global::BaseEntity[128];
}
