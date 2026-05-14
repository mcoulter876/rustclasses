using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002C0 RID: 704
public class SpookySpeaker : global::IOEntity
{
	// Token: 0x06002E21 RID: 11809 RVA: 0x00124704 File Offset: 0x00122904
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SpookySpeaker.OnRpcMessage", 0))
		{
			if (rpc == 2523893445U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetWantsOn ");
				}
				using (TimeWarning.New("SetWantsOn", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2523893445U, "SetWantsOn", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage wantsOn = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetWantsOn(wantsOn);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetWantsOn", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x001248B8 File Offset: 0x00122AB8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.UpdateInvokes();
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x001248C8 File Offset: 0x00122AC8
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		if (inputSlot == 1)
		{
			this.SetTargetState(false);
		}
		if (inputSlot == 0)
		{
			this.SetTargetState(true);
		}
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x001248E8 File Offset: 0x00122AE8
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x001248EC File Offset: 0x00122AEC
	private void SetTargetState(bool state)
	{
		base.SetFlag(global::BaseEntity.Flags.On, state, false, true);
		this.UpdateInvokes();
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x00124900 File Offset: 0x00122B00
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SetWantsOn(global::BaseEntity.RPCMessage msg)
	{
		bool targetState = msg.read.Bit();
		this.SetTargetState(targetState);
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00124920 File Offset: 0x00122B20
	public void UpdateInvokes()
	{
		if (base.IsOn())
		{
			base.InvokeRandomized(new Action(this.SendPlaySound), this.soundSpacing, this.soundSpacing, this.soundSpacingRand);
			base.Invoke(new Action(this.DelayedOff), 7200f);
			return;
		}
		base.CancelInvoke(new Action(this.SendPlaySound));
		base.CancelInvoke(new Action(this.DelayedOff));
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00124998 File Offset: 0x00122B98
	public void SendPlaySound()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("PlaySpookySound"));
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x001249AC File Offset: 0x00122BAC
	public void DelayedOff()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x040019D9 RID: 6617
	public global::SoundPlayer soundPlayer;

	// Token: 0x040019DA RID: 6618
	public float soundSpacing = 12f;

	// Token: 0x040019DB RID: 6619
	public float soundSpacingRand = 5f;
}
