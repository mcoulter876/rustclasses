using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001B1 RID: 433
public class CustomDoorManipulator : global::DoorManipulator
{
	// Token: 0x06001E82 RID: 7810 RVA: 0x000BDB9C File Offset: 0x000BBD9C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CustomDoorManipulator.OnRpcMessage", 0))
		{
			if (rpc == 114855818U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_DoPair ");
				}
				using (TimeWarning.New("RPC_DoPair", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(114855818U, "RPC_DoPair", this, player, 3f))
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
							this.RPC_DoPair(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_DoPair", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x000BDD50 File Offset: 0x000BBF50
	public bool IsPaired()
	{
		return this.targetDoor != null;
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x000BDD60 File Offset: 0x000BBF60
	public override void SetupInitialDoorConnection()
	{
		if (this.entityRef.IsValid(true) && !this.IsPaired())
		{
			global::Door component = this.entityRef.Get(true).GetComponent<global::Door>();
			this.SetTargetDoor(component);
		}
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x000BDD9C File Offset: 0x000BBF9C
	public override void SetTargetDoor(global::Door newTargetDoor)
	{
		this.targetDoor = newTargetDoor;
		base.SetFlag(global::BaseEntity.Flags.On, this.targetDoor != null, false, true);
		this.entityRef.Set(newTargetDoor);
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x000BDDC8 File Offset: 0x000BBFC8
	public override void DoAction(global::DoorManipulator.DoorEffect action)
	{
		if (!this.IsPaired())
		{
			this.DoActionDoorMissing();
			return;
		}
		if (this.targetDoor.IsBusy())
		{
			this.delayedAction = action;
			base.Invoke(new Action(this.DoDelayedAction), 1f);
			return;
		}
		if (action != global::DoorManipulator.DoorEffect.Close)
		{
			if (action == global::DoorManipulator.DoorEffect.Open)
			{
				this.targetDoor.SetOpen(true, false);
				return;
			}
		}
		else
		{
			this.targetDoor.SetOpen(false, false);
		}
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x000BDE34 File Offset: 0x000BC034
	private void DoDelayedAction()
	{
		this.DoAction(this.delayedAction);
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x000BDE44 File Offset: 0x000BC044
	public override void DoActionDoorMissing()
	{
		this.SetTargetDoor(null);
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x000BDE50 File Offset: 0x000BC050
	public override global::Door FindDoor(bool allowLocked = true)
	{
		global::Door door = this.parentEntity.Get(true) as global::Door;
		if (door != null)
		{
			return door;
		}
		return null;
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x000BDE78 File Offset: 0x000BC078
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_DoPair(global::BaseEntity.RPCMessage msg)
	{
		global::Door targetDoor = this.targetDoor;
		global::Door door = this.FindDoor(true);
		if (door != null && door != targetDoor)
		{
			this.PairDoorAttempt(door, msg.player);
		}
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x000BDEB4 File Offset: 0x000BC0B4
	private void PairDoorAttempt(global::Door door, global::BasePlayer byPlayer)
	{
		if (door.GetPlayerLockPermission(byPlayer))
		{
			this.SetTargetDoor(door);
			return;
		}
		byPlayer.ShowToast(global::GameTip.Styles.Blue_Normal, global::CustomDoorManipulator.pairAttemptPhrase, false, Array.Empty<string>());
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x000BDEDC File Offset: 0x000BC0DC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		global::Door door = parent as global::Door;
		if (door != null)
		{
			base.Invoke(delegate()
			{
				this.PairDoorAttempt(door, deployedBy);
			}, 0.25f);
		}
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x000BDF3C File Offset: 0x000BC13C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x000BDF4C File Offset: 0x000BC14C
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x000BDF50 File Offset: 0x000BC150
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			bool flag = this.currentEnergy != 0;
			base.UpdateFromInput(inputAmount, inputSlot);
			if (inputAmount == 0 && flag && this.inputOpenAmount == 0)
			{
				this.DoAction(global::DoorManipulator.DoorEffect.Close);
			}
			else if (inputAmount > 0 && !flag)
			{
				this.inputCloseAmount = this.GetPowerAtInput(2);
				this.DoAction((this.inputCloseAmount == 0) ? global::DoorManipulator.DoorEffect.Open : global::DoorManipulator.DoorEffect.Close);
			}
		}
		if (inputSlot == 1 && this.inputOpenAmount != inputAmount)
		{
			if (inputAmount > 0 && this.IsPowered())
			{
				this.DoAction(global::DoorManipulator.DoorEffect.Open);
			}
			this.inputOpenAmount = inputAmount;
			return;
		}
		if (inputSlot == 2 && this.inputCloseAmount != inputAmount)
		{
			if (inputAmount > 0 && this.IsPowered())
			{
				this.DoAction(global::DoorManipulator.DoorEffect.Close);
			}
			this.inputCloseAmount = inputAmount;
		}
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x000BE000 File Offset: 0x000BC200
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0;
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x000BE008 File Offset: 0x000BC208
	private int GetPowerAtInput(int slotIndex)
	{
		global::IOEntity.IOSlot ioslot = this.inputs[slotIndex];
		if (!ioslot.IsConnected())
		{
			return 0;
		}
		int connectedToSlot = ioslot.connectedToSlot;
		return ioslot.connectedTo.Get(true).GetPassthroughAmount(connectedToSlot);
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000BE044 File Offset: 0x000BC244
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.targetDoor = (this.entityRef.Get(base.isServer) as global::Door);
	}

	// Token: 0x04000EE1 RID: 3809
	public static Translate.Phrase pairAttemptPhrase = new Translate.Phrase("doorcontroller.unlock", "Door must be unlocked for pairing!");

	// Token: 0x04000EE2 RID: 3810
	private int inputOpenAmount;

	// Token: 0x04000EE3 RID: 3811
	private int inputCloseAmount;

	// Token: 0x04000EE4 RID: 3812
	private global::DoorManipulator.DoorEffect delayedAction;
}
