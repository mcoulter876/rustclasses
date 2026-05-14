using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001CA RID: 458
public class Detonator : global::HeldEntity, global::IRFObject
{
	// Token: 0x06001FB2 RID: 8114 RVA: 0x000C4604 File Offset: 0x000C2804
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Detonator.OnRpcMessage", 0))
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
			if (rpc == 1106698135U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetPressed ");
				}
				using (TimeWarning.New("SetPressed", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage pressed = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetPressed(pressed);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SetPressed", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x000C4880 File Offset: 0x000C2A80
	[global::BaseEntity.RPC_Server]
	public void SetPressed(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || msg.player != base.GetOwnerPlayer())
		{
			return;
		}
		bool flag = base.HasFlag(global::BaseEntity.Flags.On);
		bool flag2 = msg.read.Bit();
		this.InternalSetPressed(flag2);
		if (flag != flag2)
		{
			global::Effect.server.Run(flag2 ? this.attackEffect.resourcePath : this.unAttackEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x000C4900 File Offset: 0x000C2B00
	internal void InternalSetPressed(bool pressed)
	{
		base.SetFlag(global::BaseEntity.Flags.On, pressed, false, true);
		if (pressed)
		{
			global::RFManager.AddBroadcaster(this.frequency, this);
			return;
		}
		global::RFManager.RemoveBroadcaster(this.frequency, this);
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x000C4928 File Offset: 0x000C2B28
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x000C4938 File Offset: 0x000C2B38
	public float GetMaxRange()
	{
		return 100000f;
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x000C4940 File Offset: 0x000C2B40
	public void RFSignalUpdate(bool on)
	{
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x000C4944 File Offset: 0x000C2B44
	public override void SetHeld(bool bHeld)
	{
		if (!bHeld)
		{
			this.InternalSetPressed(false);
		}
		base.SetHeld(bHeld);
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x000C4958 File Offset: 0x000C2B58
	[global::BaseEntity.RPC_Server]
	public void ServerSetFrequency(global::BaseEntity.RPCMessage msg)
	{
		this.ServerSetFrequency(msg.player, msg.read.Int32());
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x000C4974 File Offset: 0x000C2B74
	public void ServerSetFrequency(global::BasePlayer player, int freq)
	{
		if (player == null)
		{
			return;
		}
		if (base.GetOwnerPlayer() != player)
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextChangeTime)
		{
			return;
		}
		this.nextChangeTime = UnityEngine.Time.time + 2f;
		if (global::RFManager.IsReserved(freq))
		{
			global::RFManager.ReserveErrorPrint(player);
			return;
		}
		if (Interface.CallHook("OnRfFrequencyChange", this, freq, player) != null)
		{
			return;
		}
		global::Item ownerItem = base.GetOwnerItem();
		global::RFManager.ChangeFrequency(this.frequency, freq, this, false, base.IsOn());
		this.frequency = freq;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		global::Item item = this.GetItem();
		if (item != null)
		{
			if (item.instanceData == null)
			{
				item.instanceData = new ProtoBuf.Item.InstanceData();
				item.instanceData.ShouldPool = false;
			}
			item.instanceData.dataInt = this.frequency;
			item.MarkDirty();
		}
		if (ownerItem != null)
		{
			ownerItem.LoseCondition(ownerItem.maxCondition * 0.01f);
		}
		Interface.CallHook("OnRfFrequencyChanged", this, freq, player);
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x000C4A70 File Offset: 0x000C2C70
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.ioEntity == null)
		{
			info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		}
		info.msg.ioEntity.genericInt1 = this.frequency;
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x000C4AAC File Offset: 0x000C2CAC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.frequency = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x000C4AD8 File Offset: 0x000C2CD8
	public int GetFrequency()
	{
		return this.frequency;
	}

	// Token: 0x04000F76 RID: 3958
	public int frequency = 55;

	// Token: 0x04000F77 RID: 3959
	private float timeSinceDeploy;

	// Token: 0x04000F78 RID: 3960
	public global::GameObjectRef frequencyPanelPrefab;

	// Token: 0x04000F79 RID: 3961
	public global::GameObjectRef attackEffect;

	// Token: 0x04000F7A RID: 3962
	public global::GameObjectRef unAttackEffect;

	// Token: 0x04000F7B RID: 3963
	private float nextChangeTime;
}
