using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200025D RID: 605
public class PagerEntity : global::BaseEntity, global::IRFObject
{
	// Token: 0x0600278F RID: 10127 RVA: 0x000FA1F4 File Offset: 0x000F83F4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PagerEntity.OnRpcMessage", 0))
		{
			if (rpc == 2778616053U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerSetFrequency ");
				}
				using (TimeWarning.New("ServerSetFrequency", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2778616053U, "ServerSetFrequency", this, player, 3f))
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
							this.ServerSetFrequency(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerSetFrequency", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x000FA3A8 File Offset: 0x000F85A8
	public int GetFrequency()
	{
		return this.frequency;
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x000FA3B0 File Offset: 0x000F85B0
	public override void SwitchParent(global::BaseEntity ent)
	{
		base.SetParent(ent, false, true);
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x000FA3BC File Offset: 0x000F85BC
	public override void ServerInit()
	{
		base.ServerInit();
		global::RFManager.AddListener(this.frequency, this);
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x000FA3D0 File Offset: 0x000F85D0
	internal override void DoServerDestroy()
	{
		global::RFManager.RemoveListener(this.frequency, this);
		base.DoServerDestroy();
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x000FA3E4 File Offset: 0x000F85E4
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x000FA3F4 File Offset: 0x000F85F4
	public float GetMaxRange()
	{
		return float.PositiveInfinity;
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x000FA3FC File Offset: 0x000F85FC
	public void RFSignalUpdate(bool on)
	{
		if (base.IsDestroyed)
		{
			return;
		}
		bool flag = base.IsOn();
		if (on != flag)
		{
			base.SetFlag(global::BaseEntity.Flags.On, on, false, true);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x000FA430 File Offset: 0x000F8630
	public void SetSilentMode(bool wantsSilent)
	{
		base.SetFlag(global::PagerEntity.Flag_Silent, wantsSilent, false, true);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x000FA440 File Offset: 0x000F8640
	public void SetOff()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x000FA44C File Offset: 0x000F864C
	public void ChangeFrequency(int newFreq)
	{
		global::RFManager.ChangeFrequency(this.frequency, newFreq, this, true, true);
		this.frequency = newFreq;
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x000FA464 File Offset: 0x000F8664
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void ServerSetFrequency(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || !msg.player.CanBuild())
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextChangeTime)
		{
			return;
		}
		this.nextChangeTime = UnityEngine.Time.time + 2f;
		int num = msg.read.Int32();
		if (Interface.CallHook("OnRfFrequencyChange", this, num, msg.player) != null)
		{
			return;
		}
		global::RFManager.ChangeFrequency(this.frequency, num, this, true, true);
		this.frequency = num;
		base.SendNetworkUpdateImmediate();
		Interface.CallHook("OnRfFrequencyChanged", this, num, msg.player);
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x000FA508 File Offset: 0x000F8708
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericInt1 = this.frequency;
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x000FA538 File Offset: 0x000F8738
	internal override void OnParentRemoved()
	{
		base.SetParent(null, false, true);
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x000FA544 File Offset: 0x000F8744
	public void OnParentDestroying()
	{
		if (base.isServer)
		{
			base.transform.parent = null;
		}
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x000FA55C File Offset: 0x000F875C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.frequency = info.msg.ioEntity.genericInt1;
		}
		if (base.isServer && info.fromDisk)
		{
			this.ChangeFrequency(this.frequency);
		}
	}

	// Token: 0x04001589 RID: 5513
	public static global::BaseEntity.Flags Flag_Silent = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400158A RID: 5514
	private int frequency = 55;

	// Token: 0x0400158B RID: 5515
	public float beepRepeat = 2f;

	// Token: 0x0400158C RID: 5516
	public global::GameObjectRef pagerEffect;

	// Token: 0x0400158D RID: 5517
	public global::GameObjectRef silentEffect;

	// Token: 0x0400158E RID: 5518
	private float nextChangeTime;
}
