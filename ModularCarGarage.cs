using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000249 RID: 585
public class ModularCarGarage : global::ContainerIOEntity
{
	// Token: 0x06002663 RID: 9827 RVA: 0x000F1024 File Offset: 0x000EF224
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ModularCarGarage.OnRpcMessage", 0))
		{
			if (rpc == 554177909U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_DeselectedLootItem ");
				}
				using (TimeWarning.New("RPC_DeselectedLootItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(554177909U, "RPC_DeselectedLootItem", this, player, 3f, false))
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
							this.RPC_DeselectedLootItem(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_DeselectedLootItem", true);
					}
				}
				return true;
			}
			if (rpc == 3683966290U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_DiedWithKeypadOpen ");
				}
				using (TimeWarning.New("RPC_DiedWithKeypadOpen", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3683966290U, "RPC_DiedWithKeypadOpen", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3683966290U, "RPC_DiedWithKeypadOpen", this, player, 3f, false))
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
							this.RPC_DiedWithKeypadOpen(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_DiedWithKeypadOpen", true);
					}
				}
				return true;
			}
			if (rpc == 3659332720U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenEditing ");
				}
				using (TimeWarning.New("RPC_OpenEditing", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3659332720U, "RPC_OpenEditing", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3659332720U, "RPC_OpenEditing", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenEditing(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_OpenEditing", true);
					}
				}
				return true;
			}
			if (rpc == 1582295101U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RepairItem ");
				}
				using (TimeWarning.New("RPC_RepairItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1582295101U, "RPC_RepairItem", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1582295101U, "RPC_RepairItem", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RepairItem(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_RepairItem", true);
					}
				}
				return true;
			}
			if (rpc == 3710764312U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestAddLock ");
				}
				using (TimeWarning.New("RPC_RequestAddLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3710764312U, "RPC_RequestAddLock", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3710764312U, "RPC_RequestAddLock", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestAddLock(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_RequestAddLock", true);
					}
				}
				return true;
			}
			if (rpc == 3305106830U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestNewCode ");
				}
				using (TimeWarning.New("RPC_RequestNewCode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3305106830U, "RPC_RequestNewCode", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3305106830U, "RPC_RequestNewCode", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestNewCode(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_RequestNewCode", true);
					}
				}
				return true;
			}
			if (rpc == 1046853419U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestRemoveLock ");
				}
				using (TimeWarning.New("RPC_RequestRemoveLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1046853419U, "RPC_RequestRemoveLock", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1046853419U, "RPC_RequestRemoveLock", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestRemoveLock(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in RPC_RequestRemoveLock", true);
					}
				}
				return true;
			}
			if (rpc == 4033916654U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SelectedLootItem ");
				}
				using (TimeWarning.New("RPC_SelectedLootItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4033916654U, "RPC_SelectedLootItem", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg9 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_SelectedLootItem(msg9);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in RPC_SelectedLootItem", true);
					}
				}
				return true;
			}
			if (rpc == 2974124904U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StartDestroyingChassis ");
				}
				using (TimeWarning.New("RPC_StartDestroyingChassis", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2974124904U, "RPC_StartDestroyingChassis", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2974124904U, "RPC_StartDestroyingChassis", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2974124904U, "RPC_StartDestroyingChassis", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg10 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_StartDestroyingChassis(msg10);
						}
					}
					catch (Exception exception9)
					{
						Debug.LogException(exception9);
						player.Kick("RPC Error in RPC_StartDestroyingChassis", true);
					}
				}
				return true;
			}
			if (rpc == 3872977075U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StartKeycodeEntry ");
				}
				using (TimeWarning.New("RPC_StartKeycodeEntry", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3872977075U, "RPC_StartKeycodeEntry", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg11 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_StartKeycodeEntry(msg11);
						}
					}
					catch (Exception exception10)
					{
						Debug.LogException(exception10);
						player.Kick("RPC Error in RPC_StartKeycodeEntry", true);
					}
				}
				return true;
			}
			if (rpc == 3830531963U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StopDestroyingChassis ");
				}
				using (TimeWarning.New("RPC_StopDestroyingChassis", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3830531963U, "RPC_StopDestroyingChassis", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3830531963U, "RPC_StopDestroyingChassis", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3830531963U, "RPC_StopDestroyingChassis", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg12 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_StopDestroyingChassis(msg12);
						}
					}
					catch (Exception exception11)
					{
						Debug.LogException(exception11);
						player.Kick("RPC Error in RPC_StopDestroyingChassis", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06002664 RID: 9828 RVA: 0x000F2120 File Offset: 0x000F0320
	// (set) Token: 0x06002665 RID: 9829 RVA: 0x000F2128 File Offset: 0x000F0328
	public bool PlatformIsOccupied { get; set; }

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06002666 RID: 9830 RVA: 0x000F2134 File Offset: 0x000F0334
	// (set) Token: 0x06002667 RID: 9831 RVA: 0x000F213C File Offset: 0x000F033C
	public bool HasEditableOccupant { get; set; }

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06002668 RID: 9832 RVA: 0x000F2148 File Offset: 0x000F0348
	// (set) Token: 0x06002669 RID: 9833 RVA: 0x000F2150 File Offset: 0x000F0350
	public bool HasDriveableOccupant { get; set; }

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600266A RID: 9834 RVA: 0x000F215C File Offset: 0x000F035C
	// (set) Token: 0x0600266B RID: 9835 RVA: 0x000F2164 File Offset: 0x000F0364
	public global::ModularCarGarage.OccupantLock OccupantLockState { get; set; }

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x0600266C RID: 9836 RVA: 0x000F2170 File Offset: 0x000F0370
	public bool LiftIsUp
	{
		get
		{
			return this.vehicleLiftState == global::ModularCarGarage.VehicleLiftState.Up;
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x0600266D RID: 9837 RVA: 0x000F217C File Offset: 0x000F037C
	public bool LiftIsMoving
	{
		get
		{
			return this.vehicleLiftAnim.isPlaying;
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x0600266E RID: 9838 RVA: 0x000F218C File Offset: 0x000F038C
	public bool LiftIsDown
	{
		get
		{
			return this.vehicleLiftState == global::ModularCarGarage.VehicleLiftState.Down;
		}
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x0600266F RID: 9839 RVA: 0x000F2198 File Offset: 0x000F0398
	public bool IsDestroyingChassis
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06002670 RID: 9840 RVA: 0x000F21A8 File Offset: 0x000F03A8
	private bool IsEnteringKeycode
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved7);
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06002671 RID: 9841 RVA: 0x000F21B8 File Offset: 0x000F03B8
	public bool PlayerObstructingLift
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8);
		}
	}

	// Token: 0x06002672 RID: 9842 RVA: 0x000F21C8 File Offset: 0x000F03C8
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.downPos = this.vehicleLift.transform.position;
	}

	// Token: 0x06002673 RID: 9843 RVA: 0x000F21E0 File Offset: 0x000F03E0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			this.UpdateOccupantMode();
		}
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x000F21F8 File Offset: 0x000F03F8
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.IsOn() && base.CanBeLooted(player);
	}

	// Token: 0x06002675 RID: 9845 RVA: 0x000F220C File Offset: 0x000F040C
	public override int ConsumptionAmount()
	{
		return 5;
	}

	// Token: 0x06002676 RID: 9846 RVA: 0x000F2210 File Offset: 0x000F0410
	public override bool ShouldUseCastNoClipChecks()
	{
		return true;
	}

	// Token: 0x06002677 RID: 9847 RVA: 0x000F2214 File Offset: 0x000F0414
	public void SetOccupantState(bool hasOccupant, bool editableOccupant, bool driveableOccupant, global::ModularCarGarage.OccupantLock occupantLockState, bool forced = false)
	{
		if (this.PlatformIsOccupied == hasOccupant && this.HasEditableOccupant == editableOccupant && this.HasDriveableOccupant == driveableOccupant && this.OccupantLockState == occupantLockState && !forced)
		{
			return;
		}
		bool hasEditableOccupant = this.HasEditableOccupant;
		this.PlatformIsOccupied = hasOccupant;
		this.HasEditableOccupant = editableOccupant;
		this.HasDriveableOccupant = driveableOccupant;
		this.OccupantLockState = occupantLockState;
		if (base.isServer)
		{
			this.UpdateOccupantMode();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			if (hasEditableOccupant && !editableOccupant)
			{
				this.EditableOccupantLeft();
			}
			else if (editableOccupant && !hasEditableOccupant)
			{
				this.EditableOccupantEntered();
			}
		}
		this.RefreshLiftState(false);
	}

	// Token: 0x06002678 RID: 9848 RVA: 0x000F22A8 File Offset: 0x000F04A8
	public void RefreshLiftState(bool forced = false)
	{
		global::ModularCarGarage.VehicleLiftState desiredLiftState = (base.IsOpen() || this.IsEnteringKeycode || (this.HasEditableOccupant && !this.HasDriveableOccupant)) ? global::ModularCarGarage.VehicleLiftState.Up : global::ModularCarGarage.VehicleLiftState.Down;
		this.MoveLift(desiredLiftState, 0f, forced);
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000F22F0 File Offset: 0x000F04F0
	public void MoveLift(global::ModularCarGarage.VehicleLiftState desiredLiftState, float startDelay = 0f, bool forced = false)
	{
		if (this.vehicleLiftState == desiredLiftState && !forced)
		{
			return;
		}
		global::ModularCarGarage.VehicleLiftState vehicleLiftState = this.vehicleLiftState;
		this.vehicleLiftState = desiredLiftState;
		if (base.isServer)
		{
			this.UpdateOccupantMode();
			this.WakeNearbyRigidbodies();
		}
		if (!base.gameObject.activeSelf)
		{
			this.vehicleLiftAnim[this.animName].time = ((desiredLiftState == global::ModularCarGarage.VehicleLiftState.Up) ? 1f : 0f);
			this.vehicleLiftAnim.Play();
			return;
		}
		if (desiredLiftState == global::ModularCarGarage.VehicleLiftState.Up)
		{
			base.Invoke(new Action(this.MoveLiftUp), startDelay);
			return;
		}
		base.Invoke(new Action(this.MoveLiftDown), startDelay);
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000F2398 File Offset: 0x000F0598
	public void MoveLiftUp()
	{
		this.vehicleLiftAnim[this.animName].length /= this.liftMoveTime;
		this.vehicleLiftAnim.Play();
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x000F23CC File Offset: 0x000F05CC
	public void MoveLiftDown()
	{
		AnimationState animationState = this.vehicleLiftAnim[this.animName];
		animationState.speed = animationState.length / this.liftMoveTime;
		if (!this.vehicleLiftAnim.isPlaying && Vector3.Distance(this.vehicleLift.transform.position, this.downPos) > 0.01f)
		{
			animationState.time = 1f;
		}
		animationState.speed *= -1f;
		this.vehicleLiftAnim.Play();
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x0600267C RID: 9852 RVA: 0x000F2458 File Offset: 0x000F0658
	public global::ModularCar carOccupant
	{
		get
		{
			if (!(this.lockedOccupant != null))
			{
				return this.occupantTrigger.carOccupant;
			}
			return this.lockedOccupant;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x0600267D RID: 9853 RVA: 0x000F247C File Offset: 0x000F067C
	public bool HasOccupant
	{
		get
		{
			return this.carOccupant != null && this.carOccupant.IsFullySpawned();
		}
	}

	// Token: 0x0600267E RID: 9854 RVA: 0x000F249C File Offset: 0x000F069C
	public void FixedUpdate()
	{
		if (!base.isServer)
		{
			return;
		}
		if (this.magnetSnap == null)
		{
			return;
		}
		if (this.playerTrigger != null)
		{
			bool hasAnyContents = this.playerTrigger.HasAnyContents;
			if (this.PlayerObstructingLift != hasAnyContents)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved8, hasAnyContents, false, true);
			}
		}
		this.UpdateCarOccupant();
		if (this.HasOccupant && this.carOccupant.CouldBeEdited() && this.carOccupant.GetSpeed() <= 1f)
		{
			if (base.IsOn() || !this.carOccupant.IsComplete())
			{
				if (this.lockedOccupant == null && !this.carOccupant.rigidBody.isKinematic)
				{
					this.GrabOccupant(this.occupantTrigger.carOccupant);
				}
				this.magnetSnap.FixedUpdate(this.carOccupant.transform);
			}
			if (this.carOccupant.CarLock.HasALock && !this.carOccupant.CarLock.CanHaveALock())
			{
				this.carOccupant.CarLock.RemoveLock();
			}
		}
		else if (this.HasOccupant && this.carOccupant.rigidBody.isKinematic)
		{
			this.ReleaseOccupant();
		}
		if (this.HasOccupant && this.IsDestroyingChassis && this.carOccupant.HasAnyModules)
		{
			this.StopChassisDestroy();
		}
	}

	// Token: 0x0600267F RID: 9855 RVA: 0x000F25F8 File Offset: 0x000F07F8
	internal override void DoServerDestroy()
	{
		if (this.HasOccupant)
		{
			this.ReleaseOccupant();
			if (!this.HasDriveableOccupant)
			{
				this.carOccupant.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06002680 RID: 9856 RVA: 0x000F2624 File Offset: 0x000F0824
	public override void ServerInit()
	{
		base.ServerInit();
		this.magnetSnap = new global::MagnetSnap(this.vehicleLiftPos);
		this.RefreshOnOffState();
		this.SetOccupantState(false, false, false, global::ModularCarGarage.OccupantLock.CannotHaveLock, true);
		this.RefreshLiftState(true);
	}

	// Token: 0x06002681 RID: 9857 RVA: 0x000F2658 File Offset: 0x000F0858
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vehicleLift = Facepunch.Pool.Get<VehicleLift>();
		info.msg.vehicleLift.platformIsOccupied = this.PlatformIsOccupied;
		info.msg.vehicleLift.editableOccupant = this.HasEditableOccupant;
		info.msg.vehicleLift.driveableOccupant = this.HasDriveableOccupant;
		info.msg.vehicleLift.occupantLockState = (int)this.OccupantLockState;
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x000F26D4 File Offset: 0x000F08D4
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.PlatformIsOccupied)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemIsOccupied, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x000F2708 File Offset: 0x000F0908
	public override ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifier)
	{
		return default(ItemContainerId);
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x000F2720 File Offset: 0x000F0920
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		if (player == null)
		{
			return false;
		}
		bool flag = base.PlayerOpenLoot(player, panelToOpen, true);
		if (!flag)
		{
			return false;
		}
		if (this.HasEditableOccupant)
		{
			player.inventory.loot.AddContainer(this.carOccupant.Inventory.ModuleContainer);
			player.inventory.loot.AddContainer(this.carOccupant.Inventory.ChassisContainer);
			player.inventory.loot.SendImmediate();
		}
		this.lootingPlayers.Add(player);
		this.RefreshLiftState(false);
		return flag;
	}

	// Token: 0x06002685 RID: 9861 RVA: 0x000F27C4 File Offset: 0x000F09C4
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		if (!this.IsEnteringKeycode)
		{
			this.lootingPlayers.Remove(player);
			this.RefreshLiftState(false);
		}
	}

	// Token: 0x06002686 RID: 9862 RVA: 0x000F27EC File Offset: 0x000F09EC
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		this.RefreshOnOffState();
	}

	// Token: 0x06002687 RID: 9863 RVA: 0x000F27FC File Offset: 0x000F09FC
	public bool TryGetModuleForItem(global::Item item, out global::BaseVehicleModule result)
	{
		if (!this.HasOccupant)
		{
			result = null;
			return false;
		}
		result = this.carOccupant.GetModuleForItem(item);
		return result != null;
	}

	// Token: 0x06002688 RID: 9864 RVA: 0x000F2824 File Offset: 0x000F0A24
	public void RefreshOnOffState()
	{
		bool flag = !this.needsElectricity || this.currentEnergy >= this.ConsumptionAmount();
		if (flag != base.IsOn())
		{
			base.SetFlag(global::BaseEntity.Flags.On, flag, false, true);
		}
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x000F2864 File Offset: 0x000F0A64
	public void UpdateCarOccupant()
	{
		if (!base.isServer)
		{
			return;
		}
		if (this.HasOccupant)
		{
			bool editableOccupant = Vector3.SqrMagnitude(this.carOccupant.transform.position - this.vehicleLiftPos.position) < 1f && this.carOccupant.CouldBeEdited() && !this.PlayerObstructingLift;
			bool driveableOccupant = this.carOccupant.IsComplete();
			global::ModularCarGarage.OccupantLock occupantLockState;
			if (this.carOccupant.CarLock.CanHaveALock())
			{
				if (this.carOccupant.CarLock.HasALock)
				{
					occupantLockState = global::ModularCarGarage.OccupantLock.HasLock;
				}
				else
				{
					occupantLockState = global::ModularCarGarage.OccupantLock.NoLock;
				}
			}
			else
			{
				occupantLockState = global::ModularCarGarage.OccupantLock.CannotHaveLock;
			}
			this.SetOccupantState(this.HasOccupant, editableOccupant, driveableOccupant, occupantLockState, false);
			return;
		}
		this.SetOccupantState(false, false, false, global::ModularCarGarage.OccupantLock.CannotHaveLock, false);
	}

	// Token: 0x0600268A RID: 9866 RVA: 0x000F2924 File Offset: 0x000F0B24
	public void UpdateOccupantMode()
	{
		if (!this.HasOccupant)
		{
			return;
		}
		this.carOccupant.inEditableLocation = (this.HasEditableOccupant && this.LiftIsUp);
		this.carOccupant.immuneToDecay = base.IsOn();
	}

	// Token: 0x0600268B RID: 9867 RVA: 0x000F295C File Offset: 0x000F0B5C
	public void WakeNearbyRigidbodies()
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::Vis.Colliders<Collider>(base.transform.position, 7f, list, 34816, QueryTriggerInteraction.Collide);
		foreach (Collider collider in list)
		{
			Rigidbody attachedRigidbody = collider.attachedRigidbody;
			if (attachedRigidbody != null && attachedRigidbody.IsSleeping())
			{
				attachedRigidbody.WakeUp();
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x000F29E8 File Offset: 0x000F0BE8
	public void EditableOccupantEntered()
	{
		this.RefreshLoot();
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x000F29F0 File Offset: 0x000F0BF0
	public void EditableOccupantLeft()
	{
		this.RefreshLoot();
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x000F29F8 File Offset: 0x000F0BF8
	public void RefreshLoot()
	{
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		list.AddRange(this.lootingPlayers);
		foreach (global::BasePlayer basePlayer in list)
		{
			basePlayer.inventory.loot.Clear();
			this.PlayerOpenLoot(basePlayer, "", true);
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x000F2A78 File Offset: 0x000F0C78
	public void GrabOccupant(global::ModularCar occupant)
	{
		if (occupant == null)
		{
			return;
		}
		this.lockedOccupant = occupant;
		this.lockedOccupant.DisablePhysics();
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x000F2A98 File Offset: 0x000F0C98
	public void ReleaseOccupant()
	{
		if (!this.HasOccupant)
		{
			return;
		}
		this.carOccupant.inEditableLocation = false;
		this.carOccupant.immuneToDecay = false;
		if (this.lockedOccupant != null)
		{
			this.lockedOccupant.EnablePhysics();
			this.lockedOccupant = null;
		}
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x000F2AE8 File Offset: 0x000F0CE8
	public void StopChassisDestroy()
	{
		if (base.IsInvoking(new Action(this.FinishDestroyingChassis)))
		{
			base.CancelInvoke(new Action(this.FinishDestroyingChassis));
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x000F2B20 File Offset: 0x000F0D20
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_RepairItem(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		ItemId itemId = msg.read.ItemID();
		if (player == null || !this.HasOccupant)
		{
			return;
		}
		global::Item vehicleItem = this.carOccupant.GetVehicleItem(itemId);
		if (vehicleItem != null)
		{
			global::RepairBench.RepairAnItem(vehicleItem, player, this, 0f, false);
			global::Effect.server.Run(this.repairEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			return;
		}
		string name = base.GetType().Name;
		string str = ": Couldn't get item to repair, with ID: ";
		ItemId itemId2 = itemId;
		Debug.LogError(name + str + itemId2.ToString());
	}

	// Token: 0x06002693 RID: 9875 RVA: 0x000F2BBC File Offset: 0x000F0DBC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenEditing(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || this.LiftIsMoving)
		{
			return;
		}
		this.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x000F2BF0 File Offset: 0x000F0DF0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_DiedWithKeypadOpen(global::BaseEntity.RPCMessage msg)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		this.lootingPlayers.Clear();
		this.RefreshLiftState(false);
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x000F2C14 File Offset: 0x000F0E14
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_SelectedLootItem(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		ItemId itemUID = msg.read.ItemID();
		if (player == null || !player.inventory.loot.IsLooting() || player.inventory.loot.entitySource != this)
		{
			return;
		}
		if (!this.HasOccupant)
		{
			return;
		}
		global::Item vehicleItem = this.carOccupant.GetVehicleItem(itemUID);
		if (vehicleItem != null)
		{
			if (Interface.CallHook("OnVehicleModuleSelect", vehicleItem, this, player) != null)
			{
				return;
			}
			bool flag = player.inventory.loot.RemoveContainerAt(3);
			global::BaseVehicleModule baseVehicleModule;
			if (this.TryGetModuleForItem(vehicleItem, out baseVehicleModule))
			{
				global::VehicleModuleStorage vehicleModuleStorage = baseVehicleModule as global::VehicleModuleStorage;
				if (vehicleModuleStorage != null)
				{
					global::IItemContainerEntity container = vehicleModuleStorage.GetContainer();
					if (!container.IsUnityNull<global::IItemContainerEntity>())
					{
						player.inventory.loot.AddContainer(container.inventory);
						flag = true;
					}
				}
				else
				{
					global::VehicleModuleCamper vehicleModuleCamper = baseVehicleModule as global::VehicleModuleCamper;
					if (vehicleModuleCamper != null)
					{
						global::IItemContainerEntity container2 = vehicleModuleCamper.GetContainer();
						if (!container2.IsUnityNull<global::IItemContainerEntity>())
						{
							player.inventory.loot.AddContainer(container2.inventory);
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				player.inventory.loot.SendImmediate();
			}
			Interface.CallHook("OnVehicleModuleSelected", vehicleItem, this, player);
		}
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x000F2D48 File Offset: 0x000F0F48
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_DeselectedLootItem(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.inventory.loot.IsLooting() || player.inventory.loot.entitySource != this)
		{
			return;
		}
		if (player.inventory.loot.RemoveContainerAt(3))
		{
			player.inventory.loot.SendImmediate();
		}
		Interface.CallHook("OnVehicleModuleDeselected", this, player);
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x000F2DB8 File Offset: 0x000F0FB8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_StartKeycodeEntry(global::BaseEntity.RPCMessage msg)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved7, true, false, true);
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x000F2DC8 File Offset: 0x000F0FC8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_RequestAddLock(global::BaseEntity.RPCMessage msg)
	{
		if (!this.HasOccupant)
		{
			return;
		}
		if (this.carOccupant.CarLock.HasALock)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string text = msg.read.String(256, false);
		if (Interface.CallHook("OnVehicleLockRequest", this, player, text) != null)
		{
			return;
		}
		global::ItemAmount itemAmount = this.lockResourceCost;
		if ((float)player.inventory.GetAmount(itemAmount.itemDef.itemid, false) >= itemAmount.amount && this.carOccupant.CarLock.TryAddALock(text, player.userID))
		{
			player.inventory.Take(null, itemAmount.itemDef.itemid, Mathf.CeilToInt(itemAmount.amount));
			global::Effect.server.Run(this.addRemoveLockEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06002699 RID: 9881 RVA: 0x000F2EB0 File Offset: 0x000F10B0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_RequestRemoveLock(global::BaseEntity.RPCMessage msg)
	{
		if (!this.HasOccupant)
		{
			return;
		}
		if (!this.carOccupant.CarLock.HasALock)
		{
			return;
		}
		if (Interface.CallHook("OnLockRemove", this.carOccupant, msg.player) != null)
		{
			return;
		}
		this.carOccupant.CarLock.RemoveLock();
		global::Effect.server.Run(this.addRemoveLockEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x000F2F24 File Offset: 0x000F1124
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_RequestNewCode(global::BaseEntity.RPCMessage msg)
	{
		if (!this.HasOccupant)
		{
			return;
		}
		if (!this.carOccupant.CarLock.HasALock)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string text = msg.read.String(256, false);
		if (Interface.CallHook("OnCodeChange", this.carOccupant, player, text) != null)
		{
			return;
		}
		if (this.carOccupant.CarLock.TrySetNewCode(text, player.userID))
		{
			global::Effect.server.Run(this.changeLockCodeEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x000F2FC8 File Offset: 0x000F11C8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void RPC_StartDestroyingChassis(global::BaseEntity.RPCMessage msg)
	{
		if (this.carOccupant.HasAnyModules)
		{
			return;
		}
		base.Invoke(new Action(this.FinishDestroyingChassis), 10f);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x000F3000 File Offset: 0x000F1200
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	public void RPC_StopDestroyingChassis(global::BaseEntity.RPCMessage msg)
	{
		this.StopChassisDestroy();
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x000F3008 File Offset: 0x000F1208
	public void FinishDestroyingChassis()
	{
		if (!this.HasOccupant)
		{
			return;
		}
		if (this.carOccupant.HasAnyModules)
		{
			return;
		}
		this.carOccupant.Kill(global::BaseNetworkable.DestroyMode.Gib);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
	}

	// Token: 0x0400147E RID: 5246
	[SerializeField]
	public Transform vehicleLift;

	// Token: 0x0400147F RID: 5247
	[SerializeField]
	public Animation vehicleLiftAnim;

	// Token: 0x04001480 RID: 5248
	[SerializeField]
	private string animName = "LiftUp";

	// Token: 0x04001481 RID: 5249
	[SerializeField]
	public global::VehicleLiftOccupantTrigger occupantTrigger;

	// Token: 0x04001482 RID: 5250
	[SerializeField]
	public float liftMoveTime = 1f;

	// Token: 0x04001483 RID: 5251
	[SerializeField]
	public global::EmissionToggle poweredLight;

	// Token: 0x04001484 RID: 5252
	[SerializeField]
	public global::EmissionToggle inUseLight;

	// Token: 0x04001485 RID: 5253
	[SerializeField]
	public Transform vehicleLiftPos;

	// Token: 0x04001486 RID: 5254
	[SerializeField]
	[Range(0f, 1f)]
	public float recycleEfficiency = 0.5f;

	// Token: 0x04001487 RID: 5255
	[SerializeField]
	public Transform recycleDropPos;

	// Token: 0x04001488 RID: 5256
	[SerializeField]
	public bool needsElectricity;

	// Token: 0x04001489 RID: 5257
	[SerializeField]
	private global::SoundDefinition liftStartSoundDef;

	// Token: 0x0400148A RID: 5258
	[SerializeField]
	private global::SoundDefinition liftStopSoundDef;

	// Token: 0x0400148B RID: 5259
	[SerializeField]
	private global::SoundDefinition liftStopDownSoundDef;

	// Token: 0x0400148C RID: 5260
	[SerializeField]
	private global::SoundDefinition liftLoopSoundDef;

	// Token: 0x0400148D RID: 5261
	[SerializeField]
	private global::GameObjectRef addRemoveLockEffect;

	// Token: 0x0400148E RID: 5262
	[SerializeField]
	private global::GameObjectRef changeLockCodeEffect;

	// Token: 0x0400148F RID: 5263
	[SerializeField]
	private global::GameObjectRef repairEffect;

	// Token: 0x04001490 RID: 5264
	[SerializeField]
	private global::TriggerBase playerTrigger;

	// Token: 0x04001491 RID: 5265
	public global::ModularCarGarage.ChassisBuildOption[] chassisBuildOptions;

	// Token: 0x04001492 RID: 5266
	public global::ItemAmount lockResourceCost;

	// Token: 0x04001497 RID: 5271
	public global::ModularCarGarage.VehicleLiftState vehicleLiftState;

	// Token: 0x04001498 RID: 5272
	private global::Sound liftLoopSound;

	// Token: 0x04001499 RID: 5273
	public Vector3 downPos;

	// Token: 0x0400149A RID: 5274
	public const global::BaseEntity.Flags Flag_DestroyingChassis = global::BaseEntity.Flags.Reserved6;

	// Token: 0x0400149B RID: 5275
	public const float TimeToDestroyChassis = 10f;

	// Token: 0x0400149C RID: 5276
	public const global::BaseEntity.Flags Flag_EnteringKeycode = global::BaseEntity.Flags.Reserved7;

	// Token: 0x0400149D RID: 5277
	public const global::BaseEntity.Flags Flag_PlayerObstructing = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400149E RID: 5278
	public global::ModularCar lockedOccupant;

	// Token: 0x0400149F RID: 5279
	public readonly HashSet<global::BasePlayer> lootingPlayers = new HashSet<global::BasePlayer>();

	// Token: 0x040014A0 RID: 5280
	public global::MagnetSnap magnetSnap;

	// Token: 0x0200024A RID: 586
	[Serializable]
	public class ChassisBuildOption
	{
		// Token: 0x040014A1 RID: 5281
		public global::GameObjectRef prefab;

		// Token: 0x040014A2 RID: 5282
		public global::ItemDefinition itemDef;
	}

	// Token: 0x0200024B RID: 587
	public enum OccupantLock
	{
		// Token: 0x040014A4 RID: 5284
		CannotHaveLock,
		// Token: 0x040014A5 RID: 5285
		NoLock,
		// Token: 0x040014A6 RID: 5286
		HasLock
	}

	// Token: 0x0200024C RID: 588
	private enum VehicleLiftState
	{
		// Token: 0x040014A8 RID: 5288
		Down,
		// Token: 0x040014A9 RID: 5289
		Up
	}
}
