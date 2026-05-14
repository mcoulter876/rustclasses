using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000294 RID: 660
public class RFTimedExplosive : global::TimedExplosive, global::IRFObject
{
	// Token: 0x06002AF2 RID: 10994 RVA: 0x001101B8 File Offset: 0x0010E3B8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RFTimedExplosive.OnRpcMessage", 0))
		{
			if (rpc == 2778075470U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Pickup ");
				}
				using (TimeWarning.New("Pickup", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2778075470U, "Pickup", this, player, 3f))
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
							this.Pickup(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Pickup", true);
					}
				}
				return true;
			}
			if (rpc == 2145528377U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PickupTimer ");
				}
				using (TimeWarning.New("PickupTimer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2145528377U, "PickupTimer", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.PickupTimer(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in PickupTimer", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002AF3 RID: 10995 RVA: 0x001104D4 File Offset: 0x0010E6D4
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06002AF4 RID: 10996 RVA: 0x001104E4 File Offset: 0x0010E6E4
	public float GetMaxRange()
	{
		return float.PositiveInfinity;
	}

	// Token: 0x06002AF5 RID: 10997 RVA: 0x001104EC File Offset: 0x0010E6EC
	public void RFSignalUpdate(bool on)
	{
		if (this.IsArmed() && on && !base.IsInvoking(new Action(this.Explode)))
		{
			base.Invoke(new Action(this.Explode), UnityEngine.Random.Range(0f, 0.2f));
		}
	}

	// Token: 0x06002AF6 RID: 10998 RVA: 0x0011053C File Offset: 0x0010E73C
	public void SetFrequency(int newFreq)
	{
		global::RFManager.RemoveListener(this.RFFrequency, this);
		this.RFFrequency = newFreq;
		if (this.RFFrequency > 0)
		{
			global::RFManager.AddListener(this.RFFrequency, this);
		}
	}

	// Token: 0x06002AF7 RID: 10999 RVA: 0x00110568 File Offset: 0x0010E768
	public int GetFrequency()
	{
		return this.RFFrequency;
	}

	// Token: 0x06002AF8 RID: 11000 RVA: 0x00110570 File Offset: 0x0010E770
	public override void SetFuse(float fuseLength)
	{
		if (base.isServer)
		{
			if (this.GetFrequency() > 0)
			{
				if (base.IsInvoking(new Action(this.Explode)))
				{
					base.CancelInvoke(new Action(this.Explode));
				}
				base.Invoke(new Action(this.ArmRF), fuseLength);
				base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, false);
				base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
				return;
			}
			base.SetFuse(fuseLength);
		}
	}

	// Token: 0x06002AF9 RID: 11001 RVA: 0x001105F0 File Offset: 0x0010E7F0
	public void ArmRF()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002AFA RID: 11002 RVA: 0x00110614 File Offset: 0x0010E814
	public void DisarmRF()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002AFB RID: 11003 RVA: 0x00110628 File Offset: 0x0010E828
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.explosive == null)
		{
			info.msg.explosive = Facepunch.Pool.Get<ProtoBuf.TimedExplosive>();
		}
		if (info.forDisk)
		{
			info.msg.explosive.freq = this.GetFrequency();
		}
		info.msg.explosive.creatorID = this.creatorPlayerID;
	}

	// Token: 0x06002AFC RID: 11004 RVA: 0x00110690 File Offset: 0x0010E890
	public override void ServerInit()
	{
		base.ServerInit();
		this.SetFrequency(this.RFFrequency);
		base.InvokeRandomized(new Action(this.DecayCheck), this.decayTickDuration, this.decayTickDuration, 10f);
	}

	// Token: 0x06002AFD RID: 11005 RVA: 0x001106C8 File Offset: 0x0010E8C8
	public void DecayCheck()
	{
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(this.creatorPlayerID);
		if (basePlayer != null && (buildingPrivilege == null || !buildingPrivilege.IsAuthed(basePlayer)))
		{
			this.minutesDecayed += this.decayTickDuration / 60f;
		}
		if (this.minutesDecayed >= this.minutesUntilDecayed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002AFE RID: 11006 RVA: 0x00110734 File Offset: 0x0010E934
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.RFFrequency > 0)
		{
			if (base.IsInvoking(new Action(this.Explode)))
			{
				base.CancelInvoke(new Action(this.Explode));
			}
			this.SetFrequency(this.RFFrequency);
			this.ArmRF();
		}
	}

	// Token: 0x06002AFF RID: 11007 RVA: 0x0011078C File Offset: 0x0010E98C
	internal override void DoServerDestroy()
	{
		if (this.RFFrequency > 0)
		{
			global::RFManager.RemoveListener(this.RFFrequency, this);
		}
		base.DoServerDestroy();
	}

	// Token: 0x06002B00 RID: 11008 RVA: 0x001107AC File Offset: 0x0010E9AC
	public void ChangeFrequency(int newFreq)
	{
		global::RFManager.ChangeFrequency(this.RFFrequency, newFreq, this, true, true);
		this.RFFrequency = newFreq;
	}

	// Token: 0x06002B01 RID: 11009 RVA: 0x001107C4 File Offset: 0x0010E9C4
	public override void SetCreatorEntity(global::BaseEntity newCreatorEntity)
	{
		base.SetCreatorEntity(newCreatorEntity);
		global::BasePlayer component = newCreatorEntity.GetComponent<global::BasePlayer>();
		if (component)
		{
			this.creatorPlayerID = component.userID;
		}
	}

	// Token: 0x06002B02 RID: 11010 RVA: 0x001107F8 File Offset: 0x0010E9F8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void Pickup(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("ICanPickupEntity", msg.player, this) != null)
		{
			return;
		}
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.IsArmed())
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.pickupDefinition, 1, 0UL, true);
		if (item == null)
		{
			return;
		}
		if (this.ItemOwnership.IsValid())
		{
			item.SetItemOwnership(this.ItemOwnership);
		}
		if (Mathf.Abs(this.startPickupTime + 5f - UnityEngine.Time.realtimeSinceStartup) > ConVar.AntiHack.rpc_timer_forgiveness)
		{
			return;
		}
		item.instanceData.dataInt = this.GetFrequency();
		item.SetFlag(global::Item.Flag.IsOn, this.IsArmed());
		msg.player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x001108B4 File Offset: 0x0010EAB4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void PickupTimer(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.IsArmed())
		{
			return;
		}
		this.startPickupTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002B04 RID: 11012 RVA: 0x001108D8 File Offset: 0x0010EAD8
	public bool IsArmed()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06002B05 RID: 11013 RVA: 0x001108E4 File Offset: 0x0010EAE4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.explosive != null)
		{
			this.creatorPlayerID = info.msg.explosive.creatorID;
			if (base.isServer)
			{
				if (info.fromDisk)
				{
					this.RFFrequency = info.msg.explosive.freq;
				}
				this.creatorEntity = global::BasePlayer.FindByID(this.creatorPlayerID);
			}
		}
	}

	// Token: 0x06002B06 RID: 11014 RVA: 0x00110954 File Offset: 0x0010EB54
	public bool CanPickup(global::BasePlayer player)
	{
		return this.IsArmed();
	}

	// Token: 0x04001764 RID: 5988
	private const float pickupTime = 5f;

	// Token: 0x04001765 RID: 5989
	public global::SoundPlayer beepLoop;

	// Token: 0x04001766 RID: 5990
	private ulong creatorPlayerID;

	// Token: 0x04001767 RID: 5991
	public global::ItemDefinition pickupDefinition;

	// Token: 0x04001768 RID: 5992
	public float minutesUntilDecayed = 1440f;

	// Token: 0x04001769 RID: 5993
	private float startPickupTime;

	// Token: 0x0400176A RID: 5994
	private int RFFrequency = -1;

	// Token: 0x0400176B RID: 5995
	private float decayTickDuration = 3600f;

	// Token: 0x0400176C RID: 5996
	private float minutesDecayed;
}
