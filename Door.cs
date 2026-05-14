using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions;

// Token: 0x020001D0 RID: 464
public class Door : global::AnimatedBuildingBlock, global::INotifyTrigger, global::ISimpleUpgradable
{
	// Token: 0x0600201B RID: 8219 RVA: 0x000C6924 File Offset: 0x000C4B24
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Door.OnRpcMessage", 0))
		{
			if (rpc == 2824056853U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoSimpleUpgrade ");
				}
				using (TimeWarning.New("DoSimpleUpgrade", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2824056853U, "DoSimpleUpgrade", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2824056853U, "DoSimpleUpgrade", this, player, 3f))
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
							this.DoSimpleUpgrade(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoSimpleUpgrade", true);
					}
				}
				return true;
			}
			if (rpc == 3999508679U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_CloseDoor ");
				}
				using (TimeWarning.New("RPC_CloseDoor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3999508679U, "RPC_CloseDoor", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_CloseDoor(rpc2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_CloseDoor", true);
					}
				}
				return true;
			}
			if (rpc == 1487779344U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_KnockDoor ");
				}
				using (TimeWarning.New("RPC_KnockDoor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1487779344U, "RPC_KnockDoor", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_KnockDoor(rpc3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_KnockDoor", true);
					}
				}
				return true;
			}
			if (rpc == 3314360565U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenDoor ");
				}
				using (TimeWarning.New("RPC_OpenDoor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3314360565U, "RPC_OpenDoor", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenDoor(rpc4);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_OpenDoor", true);
					}
				}
				return true;
			}
			if (rpc == 3000490601U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ToggleHatch ");
				}
				using (TimeWarning.New("RPC_ToggleHatch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3000490601U, "RPC_ToggleHatch", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ToggleHatch(rpc5);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_ToggleHatch", true);
					}
				}
				return true;
			}
			if (rpc == 3672787865U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_NotifyWoundedClose ");
				}
				using (TimeWarning.New("Server_NotifyWoundedClose", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3672787865U, "Server_NotifyWoundedClose", this, player, 3f))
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
							this.Server_NotifyWoundedClose(msg3);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in Server_NotifyWoundedClose", true);
					}
				}
				return true;
			}
			if (rpc == 3730851545U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_NotifyWoundedOpen ");
				}
				using (TimeWarning.New("Server_NotifyWoundedOpen", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3730851545U, "Server_NotifyWoundedOpen", this, player, 3f))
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
							this.Server_NotifyWoundedOpen(msg4);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in Server_NotifyWoundedOpen", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x000C7368 File Offset: 0x000C5568
	public override void ResetState()
	{
		base.ResetState();
		if (base.isServer)
		{
			this.decayResetTimeLast = float.NegativeInfinity;
			if (this.isSecurityDoor && this.NavMeshLink != null)
			{
				this.SetNavMeshLinkEnabled(false);
			}
			this.woundedCloses.Clear();
			this.woundedOpens.Clear();
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x0600201D RID: 8221 RVA: 0x000C73C4 File Offset: 0x000C55C4
	public override bool AllowOnCargoShip
	{
		get
		{
			return this.allowOnCargoShip;
		}
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x000C73CC File Offset: 0x000C55CC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.door = Facepunch.Pool.Get<ProtoBuf.Door>();
		info.msg.door.canNpcOpen = this.canNpcOpen;
		info.msg.door.canHandOpen = this.canHandOpen;
		info.msg.door.isSecurityDoor = this.isSecurityDoor;
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x000C7434 File Offset: 0x000C5634
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::Door.nonWalkableArea < 0)
		{
			global::Door.nonWalkableArea = NavMesh.GetAreaFromName("Not Walkable");
		}
		if (global::Door.animalAgentTypeId < 0)
		{
			global::Door.animalAgentTypeId = NavMesh.GetSettingsByIndex(1).agentTypeID;
		}
		if (this.NavMeshVolumeAnimals == null)
		{
			this.NavMeshVolumeAnimals = base.gameObject.AddComponent<NavMeshModifierVolume>();
			this.NavMeshVolumeAnimals.area = global::Door.nonWalkableArea;
			this.NavMeshVolumeAnimals.AddAgentType(global::Door.animalAgentTypeId);
			this.NavMeshVolumeAnimals.center = Vector3.zero;
			this.NavMeshVolumeAnimals.size = Vector3.one;
		}
		if (!Rust.Application.isLoadingSave)
		{
			this.InitializeNpcInteraction();
		}
		global::AIInformationZone forPoint = global::AIInformationZone.GetForPoint(base.transform.position, true);
		if (forPoint != null && this.NavMeshLink == null)
		{
			this.NavMeshLink = forPoint.GetClosestNavMeshLink(base.transform.position);
		}
		this.DisableVehiclePhysBox();
		this.UpdateColliderStates();
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x000C7534 File Offset: 0x000C5734
	private void InitializeNpcInteraction()
	{
		if (this.HasSlot(global::BaseEntity.Slot.Lock))
		{
			this.canNpcOpen = false;
		}
		if (!this.canNpcOpen)
		{
			if (global::Door.humanoidAgentTypeId < 0)
			{
				global::Door.humanoidAgentTypeId = NavMesh.GetSettingsByIndex(0).agentTypeID;
			}
			if (this.NavMeshVolumeHumanoids == null)
			{
				this.NavMeshVolumeHumanoids = base.gameObject.AddComponent<NavMeshModifierVolume>();
				this.NavMeshVolumeHumanoids.area = global::Door.nonWalkableArea;
				this.NavMeshVolumeHumanoids.AddAgentType(global::Door.humanoidAgentTypeId);
				this.NavMeshVolumeHumanoids.center = Vector3.zero;
				this.NavMeshVolumeHumanoids.size = Vector3.one + Vector3.up + Vector3.forward;
				return;
			}
		}
		else if (this.NpcTriggerBox == null)
		{
			if (this.isSecurityDoor)
			{
				NavMeshObstacle navMeshObstacle = base.gameObject.AddComponent<NavMeshObstacle>();
				navMeshObstacle.carving = true;
				navMeshObstacle.center = Vector3.zero;
				navMeshObstacle.size = Vector3.one;
				navMeshObstacle.shape = NavMeshObstacleShape.Box;
			}
			this.NpcTriggerBox = new GameObject("NpcTriggerBox").AddComponent<global::NPCDoorTriggerBox>();
			this.NpcTriggerBox.Setup(this);
		}
	}

	// Token: 0x06002021 RID: 8225 RVA: 0x000C7654 File Offset: 0x000C5854
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.InitializeNpcInteraction();
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x000C7664 File Offset: 0x000C5864
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == "ForceOpenNPCDoor")
		{
			this.ForceOpenNPCDoor();
		}
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x000C7684 File Offset: 0x000C5884
	public void ForceOpenNPCDoor()
	{
		this.SetOpen(true, false);
		base.Invoke(new Action(this.CloseRequest), 5f);
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x000C76A8 File Offset: 0x000C58A8
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return (slot == global::BaseEntity.Slot.Lock && this.canTakeLock) || slot == global::BaseEntity.Slot.UpperModifier || (slot == global::BaseEntity.Slot.CenterDecoration && this.canTakeCloser) || (slot == global::BaseEntity.Slot.LowerCenterDecoration && this.canTakeKnocker) || base.HasSlot(slot);
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x000C76E0 File Offset: 0x000C58E0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.door != null)
		{
			this.canNpcOpen = info.msg.door.canNpcOpen;
			this.canHandOpen = info.msg.door.canHandOpen;
			this.isSecurityDoor = info.msg.door.isSecurityDoor;
		}
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x000C7744 File Offset: 0x000C5944
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.IsOpen() && !base.GetSlot(global::BaseEntity.Slot.Lock) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x000C7768 File Offset: 0x000C5968
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		this.pickupErrorToFormat.Item2 = this.pickup.itemTarget.displayName;
		if (base.GetSlot(global::BaseEntity.Slot.UpperModifier))
		{
			this.pickupErrorToFormat.Item1 = global::BaseCombatEntity.PickupErrors.ItemHasCloser;
			return false;
		}
		if (base.GetSlot(global::BaseEntity.Slot.CenterDecoration) || base.GetSlot(global::BaseEntity.Slot.LowerCenterDecoration))
		{
			this.pickupErrorToFormat.Item1 = global::BaseCombatEntity.PickupErrors.ItemHasDecoration;
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x000C77E8 File Offset: 0x000C59E8
	public void CloseRequest()
	{
		this.SetOpen(false, false);
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x000C77F4 File Offset: 0x000C59F4
	public void SetOpen(bool open, bool suppressBlockageChecks = false)
	{
		base.SetFlag(global::BaseEntity.Flags.Open, open, false, true);
		base.SendNetworkUpdateImmediate();
		if (this.isSecurityDoor && this.NavMeshLink != null)
		{
			this.SetNavMeshLinkEnabled(open);
		}
		if (!suppressBlockageChecks && (!open || this.checkPhysBoxesOnOpen))
		{
			this.StartCheckingForBlockages(open);
		}
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x000C784C File Offset: 0x000C5A4C
	public void SetLocked(bool locked)
	{
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x000C7860 File Offset: 0x000C5A60
	public bool GetPlayerLockPermission(global::BasePlayer player)
	{
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		return baseLock == null || baseLock.GetPlayerLockPermission(player);
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x000C788C File Offset: 0x000C5A8C
	public void SetNavMeshLinkEnabled(bool wantsOn)
	{
		if (this.NavMeshLink != null)
		{
			if (wantsOn)
			{
				this.NavMeshLink.gameObject.SetActive(true);
				this.NavMeshLink.enabled = true;
				return;
			}
			this.NavMeshLink.enabled = false;
			this.NavMeshLink.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600202D RID: 8237 RVA: 0x000C78E8 File Offset: 0x000C5AE8
	protected virtual bool CanDoorBeOpened()
	{
		return true;
	}

	// Token: 0x0600202E RID: 8238 RVA: 0x000C78EC File Offset: 0x000C5AEC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	protected void RPC_OpenDoor(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.canHandOpen)
		{
			return;
		}
		if (base.IsOpen())
		{
			return;
		}
		if (base.IsBusy())
		{
			return;
		}
		if (base.IsLocked())
		{
			return;
		}
		if (base.IsInvoking(new Action(this.DelayedDoorOpening)))
		{
			return;
		}
		if (!this.CanDoorBeOpened())
		{
			return;
		}
		if (rpc.player.IsWounded())
		{
			if (!this.woundedOpens.ContainsKey(rpc.player) || this.woundedOpens[rpc.player] <= 2.5f)
			{
				return;
			}
			this.woundedOpens.Remove(rpc.player);
		}
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		if (baseLock != null)
		{
			if (!baseLock.OnTryToOpen(rpc.player))
			{
				return;
			}
			if (baseLock.IsLocked() && UnityEngine.Time.realtimeSinceStartup - this.decayResetTimeLast > 60f)
			{
				global::BuildingBlock buildingBlock = base.FindLinkedEntity<global::BuildingBlock>();
				if (buildingBlock)
				{
					global::Decay.BuildingDecayTouch(buildingBlock);
				}
				else
				{
					global::Decay.RadialDecayTouch(base.transform.position, 40f, 2097408);
				}
				this.decayResetTimeLast = UnityEngine.Time.realtimeSinceStartup;
			}
		}
		if (this.canReverseOpen)
		{
			Vector3 vector = base.transform.InverseTransformPoint(rpc.player.transform.position);
			base.SetFlag(global::BaseEntity.Flags.Reserved1, vector.x > 0f, false, false);
		}
		float time;
		if (this.ShouldDelayOpen(rpc.player, out time))
		{
			base.Invoke(new Action(this.DelayedDoorOpening), time);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			base.SendNetworkUpdateImmediate();
		}
		if (this.isSecurityDoor && this.NavMeshLink != null)
		{
			this.SetNavMeshLinkEnabled(true);
		}
		if (this.checkPhysBoxesOnOpen)
		{
			this.StartCheckingForBlockages(true);
		}
		Facepunch.Rust.Analytics.Azure.OnBaseInteract(rpc.player, this);
		this.OnPlayerOpenedDoor(rpc.player);
		Interface.CallHook("OnDoorOpened", this, rpc.player);
	}

	// Token: 0x0600202F RID: 8239 RVA: 0x000C7AE4 File Offset: 0x000C5CE4
	private void DelayedDoorOpening()
	{
		base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002030 RID: 8240 RVA: 0x000C7AF8 File Offset: 0x000C5CF8
	protected virtual void OnPlayerOpenedDoor(global::BasePlayer p)
	{
	}

	// Token: 0x06002031 RID: 8241 RVA: 0x000C7AFC File Offset: 0x000C5CFC
	protected virtual bool ShouldDelayOpen(global::BasePlayer forPlayer, out float delay)
	{
		delay = 0f;
		return false;
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x000C7B08 File Offset: 0x000C5D08
	private void StartCheckingForBlockages(bool isOpening)
	{
		using (TimeWarning.New("StartCheckingForBlockages", 0))
		{
			if (this.HasVehiclePushBoxes)
			{
				if (this.enableVehiclePhysBoxesAction == null)
				{
					this.enableVehiclePhysBoxesAction = new Action(this.EnableVehiclePhysBoxes);
				}
				if (this.disableVehiclePhysBoxAction == null)
				{
					this.disableVehiclePhysBoxAction = new Action(this.DisableVehiclePhysBox);
				}
				float num = isOpening ? this.openAnimLength : this.closeAnimLength;
				base.Invoke(this.enableVehiclePhysBoxesAction, num * 0.1f);
				base.Invoke(this.disableVehiclePhysBoxAction, num * 0.8f);
			}
		}
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x000C7BB4 File Offset: 0x000C5DB4
	private void StopCheckingForBlockages()
	{
		using (TimeWarning.New("StopCheckingForBlockages", 0))
		{
			if (this.HasVehiclePushBoxes)
			{
				if (this.disableVehiclePhysBoxAction == null)
				{
					this.disableVehiclePhysBoxAction = new Action(this.DisableVehiclePhysBox);
				}
				this.ToggleVehiclePushBoxes(false);
				base.CancelInvoke(this.disableVehiclePhysBoxAction);
			}
		}
	}

	// Token: 0x06002034 RID: 8244 RVA: 0x000C7C20 File Offset: 0x000C5E20
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_CloseDoor(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.canHandOpen)
		{
			return;
		}
		if (!base.IsOpen())
		{
			return;
		}
		if (base.IsBusy())
		{
			return;
		}
		if (base.IsLocked())
		{
			return;
		}
		if (rpc.player.IsWounded())
		{
			if (!this.woundedCloses.ContainsKey(rpc.player) || this.woundedCloses[rpc.player] <= 2.5f)
			{
				return;
			}
			this.woundedCloses.Remove(rpc.player);
		}
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		if (baseLock != null && !baseLock.OnTryToClose(rpc.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SendNetworkUpdateImmediate();
		if (this.isSecurityDoor && this.NavMeshLink != null)
		{
			this.SetNavMeshLinkEnabled(false);
		}
		Facepunch.Rust.Analytics.Azure.OnBaseInteract(rpc.player, this);
		this.StartCheckingForBlockages(false);
		Interface.CallHook("OnDoorClosed", this, rpc.player);
	}

	// Token: 0x06002035 RID: 8245 RVA: 0x000C7D2C File Offset: 0x000C5F2C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_KnockDoor(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.knockEffect.isValid)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup < this.nextKnockTime)
		{
			return;
		}
		this.nextKnockTime = UnityEngine.Time.realtimeSinceStartup + 0.5f;
		global::BaseEntity slot = base.GetSlot(global::BaseEntity.Slot.LowerCenterDecoration);
		if (slot != null)
		{
			global::DoorKnocker component = slot.GetComponent<global::DoorKnocker>();
			if (component)
			{
				component.Knock(rpc.player);
				return;
			}
		}
		global::Effect.server.Run(this.knockEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		Interface.CallHook("OnDoorKnocked", this, rpc.player);
	}

	// Token: 0x06002036 RID: 8246 RVA: 0x000C7DD8 File Offset: 0x000C5FD8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_ToggleHatch(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.hasHatch)
		{
			return;
		}
		global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
		if (!baseLock || baseLock.OnTryToOpen(rpc.player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, !base.HasFlag(global::BaseEntity.Flags.Reserved3), false, true);
		}
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x000C7E3C File Offset: 0x000C603C
	private void EnableVehiclePhysBoxes()
	{
		this.ToggleVehiclePushBoxes(true);
	}

	// Token: 0x06002038 RID: 8248 RVA: 0x000C7E48 File Offset: 0x000C6048
	private void DisableVehiclePhysBox()
	{
		this.ToggleVehiclePushBoxes(false);
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06002039 RID: 8249 RVA: 0x000C7E54 File Offset: 0x000C6054
	private bool HasVehiclePushBoxes
	{
		get
		{
			return this.vehiclePhysBoxes != null && this.vehiclePhysBoxes.Length != 0;
		}
	}

	// Token: 0x0600203A RID: 8250 RVA: 0x000C7E6C File Offset: 0x000C606C
	private void ToggleVehiclePushBoxes(bool state)
	{
		if (this.vehiclePhysBoxes == null)
		{
			return;
		}
		foreach (global::TriggerNotify triggerNotify in this.vehiclePhysBoxes)
		{
			if (triggerNotify != null)
			{
				triggerNotify.gameObject.SetActive(state);
			}
		}
	}

	// Token: 0x0600203B RID: 8251 RVA: 0x000C7EB0 File Offset: 0x000C60B0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void Server_NotifyWoundedOpen(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.IsWounded())
		{
			return;
		}
		if (!this.woundedOpens.ContainsKey(player))
		{
			this.woundedOpens.Add(player, default(TimeSince));
		}
		else
		{
			this.woundedOpens[player] = 0f;
		}
		base.Invoke(delegate()
		{
			this.CheckTimedOutPlayers(this.woundedOpens);
		}, 5f);
	}

	// Token: 0x0600203C RID: 8252 RVA: 0x000C7F20 File Offset: 0x000C6120
	private void CheckTimedOutPlayers(Dictionary<global::BasePlayer, TimeSince> dictionary)
	{
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		foreach (KeyValuePair<global::BasePlayer, TimeSince> keyValuePair in dictionary)
		{
			if (keyValuePair.Value > 5f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (global::BasePlayer key in list)
		{
			if (dictionary.ContainsKey(key))
			{
				dictionary.Remove(key);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x0600203D RID: 8253 RVA: 0x000C7FE0 File Offset: 0x000C61E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void Server_NotifyWoundedClose(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.IsWounded())
		{
			return;
		}
		if (!this.woundedCloses.ContainsKey(player))
		{
			this.woundedCloses.Add(player, default(TimeSince));
		}
		else
		{
			this.woundedCloses[player] = 0f;
		}
		base.Invoke(delegate()
		{
			this.CheckTimedOutPlayers(this.woundedCloses);
		}, 5f);
	}

	// Token: 0x0600203E RID: 8254 RVA: 0x000C8050 File Offset: 0x000C6250
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x0600203F RID: 8255 RVA: 0x000C8054 File Offset: 0x000C6254
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::CustomDoorManipulator customDoorManipulator = baseEntity as global::CustomDoorManipulator;
			if (customDoorManipulator != null)
			{
				player.GiveItem(global::ItemManager.CreateByItemID(customDoorManipulator.sourceItem.itemid, 1, 0UL), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			}
		}
	}

	// Token: 0x06002040 RID: 8256 RVA: 0x000C80CC File Offset: 0x000C62CC
	protected virtual void ReverseDoorAnimation(bool wasOpening, bool reverse)
	{
		if (this.model == null || this.model.animator == null)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = this.model.animator.GetCurrentAnimatorStateInfo(0);
		if (reverse)
		{
			this.model.animator.Play(wasOpening ? global::Door.reverseCloseAnimHash : global::Door.reverseOpenAnimHash, 0, 1f - currentAnimatorStateInfo.normalizedTime);
			return;
		}
		this.model.animator.Play(wasOpening ? global::Door.closeHash : global::Door.openHash, 0, 1f - currentAnimatorStateInfo.normalizedTime);
	}

	// Token: 0x06002041 RID: 8257 RVA: 0x000C816C File Offset: 0x000C636C
	public override float AntiHackPadding()
	{
		return 2f;
	}

	// Token: 0x06002042 RID: 8258 RVA: 0x000C8174 File Offset: 0x000C6374
	protected virtual bool OnlyCheckForVehicles()
	{
		return true;
	}

	// Token: 0x06002043 RID: 8259 RVA: 0x000C8178 File Offset: 0x000C6378
	protected virtual bool InverseDotCheck()
	{
		return false;
	}

	// Token: 0x06002044 RID: 8260 RVA: 0x000C817C File Offset: 0x000C637C
	protected virtual bool CheckOnClose()
	{
		return true;
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06002045 RID: 8261 RVA: 0x000C8180 File Offset: 0x000C6380
	protected virtual bool IgnoreBlockageDotCheck
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002046 RID: 8262 RVA: 0x000C8184 File Offset: 0x000C6384
	public void OnObjects(global::TriggerNotify trigger)
	{
		if (base.isServer)
		{
			if (!base.HasFlag(global::BaseEntity.Flags.Open) && !this.CheckOnClose())
			{
				return;
			}
			bool flag = false;
			global::BaseEntity baseEntity = null;
			if (!flag && (trigger.entityContents != null || trigger.entityContents.Count != 0))
			{
				foreach (global::BaseEntity baseEntity2 in trigger.entityContents)
				{
					if (this.OnlyCheckForVehicles())
					{
						global::BaseMountable baseMountable = baseEntity2 as global::BaseMountable;
						if (baseMountable != null && baseMountable.BlocksDoors)
						{
							flag = true;
							baseEntity = baseMountable;
							break;
						}
						global::BaseVehicleModule baseVehicleModule = baseEntity2 as global::BaseVehicleModule;
						if (baseVehicleModule != null && baseVehicleModule.Vehicle != null && baseVehicleModule.Vehicle.BlocksDoors)
						{
							flag = true;
							baseEntity = baseVehicleModule.VehicleParent();
							break;
						}
						if (baseEntity2 is global::BoatBuildingBlock)
						{
							flag = true;
							baseEntity = baseEntity2;
							break;
						}
					}
					else if (!(baseEntity2 == null) && baseEntity2.IsValid() && !(baseEntity2 == this) && !(this.parentEntity.Get(true) == baseEntity2))
					{
						flag = true;
						baseEntity = baseEntity2;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			bool flag2 = base.HasFlag(global::BaseEntity.Flags.Open);
			bool flag3 = base.HasFlag(global::BaseEntity.Flags.Reserved1);
			if (this.checkPhysBoxesOnOpen && !this.canReverseOpen && !this.IgnoreBlockageDotCheck)
			{
				bool flag4 = true;
				foreach (global::TriggerNotify triggerNotify in this.vehiclePhysBoxes)
				{
					float num = Vector3.Dot(triggerNotify.transform.forward, (baseEntity.transform.position - triggerNotify.transform.position).normalized);
					if (this.InverseDotCheck() ? (num < 0f) : (num > 0f))
					{
						flag4 = false;
						break;
					}
				}
				if (flag4 == flag2 || flag4 == flag3)
				{
					return;
				}
			}
			this.ReverseDoorAnimation(flag2, flag3);
			this.SetOpen(!flag2, true);
			this.StopCheckingForBlockages();
			base.ClientRPC(global::RpcTarget.NetworkGroup("OnDoorInterrupted"), flag2, flag3);
		}
	}

	// Token: 0x06002047 RID: 8263 RVA: 0x000C83B0 File Offset: 0x000C65B0
	public void OnEmpty()
	{
	}

	// Token: 0x06002048 RID: 8264 RVA: 0x000C83B4 File Offset: 0x000C65B4
	protected override void ApplySubAnimationParameters(bool init, Animator toAnimator)
	{
		base.ApplySubAnimationParameters(init, toAnimator);
		if (this.canReverseOpen)
		{
			toAnimator.SetBool(global::Door.reverseOpenHash, base.HasFlag(global::BaseEntity.Flags.Reserved1));
		}
	}

	// Token: 0x06002049 RID: 8265 RVA: 0x000C83DC File Offset: 0x000C65DC
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			global::BaseEntity slot = base.GetSlot(global::BaseEntity.Slot.UpperModifier);
			if (slot)
			{
				slot.SendMessage("Think");
			}
		}
		this.UpdateColliderStates();
	}

	// Token: 0x0600204A RID: 8266 RVA: 0x000C841C File Offset: 0x000C661C
	private void UpdateColliderStates()
	{
		this.UpdateBusyColliderState();
		this.UpdateClosedColliderState();
	}

	// Token: 0x0600204B RID: 8267 RVA: 0x000C842C File Offset: 0x000C662C
	private void UpdateBusyColliderState()
	{
		if (this.BusyColliderRoots != null)
		{
			bool flag = base.HasFlag(global::BaseEntity.Flags.Busy);
			foreach (GameObject gameObject in this.BusyColliderRoots)
			{
				if (gameObject != null && gameObject.gameObject.activeSelf != flag)
				{
					gameObject.gameObject.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x0600204C RID: 8268 RVA: 0x000C848C File Offset: 0x000C668C
	private void UpdateClosedColliderState()
	{
		if (this.ClosedColliderRoots != null)
		{
			bool flag = !base.HasFlag(global::BaseEntity.Flags.Open) && !base.HasFlag(global::BaseEntity.Flags.Busy);
			foreach (GameObject gameObject in this.ClosedColliderRoots)
			{
				if (gameObject != null && gameObject.gameObject.activeSelf != flag)
				{
					gameObject.gameObject.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x0600204D RID: 8269 RVA: 0x000C84F8 File Offset: 0x000C66F8
	public List<global::ItemDefinition> GetUpgradeItems()
	{
		return this.UpgradeItems;
	}

	// Token: 0x0600204E RID: 8270 RVA: 0x000C8500 File Offset: 0x000C6700
	public bool CanUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem)
	{
		return !base.IsOpen() && SimpleUpgrade.CanUpgrade(this, upgradeItem, player);
	}

	// Token: 0x0600204F RID: 8271 RVA: 0x000C8514 File Offset: 0x000C6714
	public bool HasLock()
	{
		return base.GetSlot(global::BaseEntity.Slot.Lock) != null;
	}

	// Token: 0x06002050 RID: 8272 RVA: 0x000C8524 File Offset: 0x000C6724
	public void DoUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem)
	{
		SimpleUpgrade.DoUpgrade(this, player, upgradeItem);
	}

	// Token: 0x06002051 RID: 8273 RVA: 0x000C8530 File Offset: 0x000C6730
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void DoSimpleUpgrade(global::BaseEntity.RPCMessage msg)
	{
		if (base.SecondsSinceAttacked < 30f)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CantUpgradeRecentlyDamaged, false, new string[]
			{
				(30f - base.SecondsSinceAttacked).ToString("N0")
			});
			return;
		}
		int num = msg.read.Int32();
		if (num < 0 || num >= this.UpgradeItems.Count)
		{
			return;
		}
		if (!this.CanUpgrade(msg.player, this.UpgradeItems[num]))
		{
			return;
		}
		this.DoUpgrade(msg.player, this.UpgradeItems[num]);
	}

	// Token: 0x06002052 RID: 8274 RVA: 0x000C85D4 File Offset: 0x000C67D4
	public bool UpgradingEnabled()
	{
		return this.UpgradeItems != null && this.UpgradeItems.Count > 0;
	}

	// Token: 0x06002053 RID: 8275 RVA: 0x000C85F0 File Offset: 0x000C67F0
	public bool CostIsItem()
	{
		return true;
	}

	// Token: 0x04000FC6 RID: 4038
	public static readonly Translate.Phrase UpgradeBlockedLock = new Translate.Phrase("simple.upgrade.blocked_lock", "Remove lock to upgrade.");

	// Token: 0x04000FC7 RID: 4039
	public global::GameObjectRef knockEffect;

	// Token: 0x04000FC8 RID: 4040
	public bool canTakeLock = true;

	// Token: 0x04000FC9 RID: 4041
	public bool hasHatch;

	// Token: 0x04000FCA RID: 4042
	public bool canTakeCloser;

	// Token: 0x04000FCB RID: 4043
	public bool canTakeKnocker;

	// Token: 0x04000FCC RID: 4044
	public bool canNpcOpen = true;

	// Token: 0x04000FCD RID: 4045
	public bool canHandOpen = true;

	// Token: 0x04000FCE RID: 4046
	public bool isSecurityDoor;

	// Token: 0x04000FCF RID: 4047
	public bool canReverseOpen;

	// Token: 0x04000FD0 RID: 4048
	public global::TriggerNotify[] vehiclePhysBoxes;

	// Token: 0x04000FD1 RID: 4049
	public bool checkPhysBoxesOnOpen;

	// Token: 0x04000FD2 RID: 4050
	public global::SoundDefinition vehicleCollisionSfx;

	// Token: 0x04000FD3 RID: 4051
	public GameObject[] BusyColliderRoots;

	// Token: 0x04000FD4 RID: 4052
	public GameObject[] ClosedColliderRoots;

	// Token: 0x04000FD5 RID: 4053
	public bool allowOnCargoShip;

	// Token: 0x04000FD6 RID: 4054
	public List<global::ItemDefinition> UpgradeItems;

	// Token: 0x04000FD7 RID: 4055
	public global::BaseEntity.Menu.Option UpgradeMenu;

	// Token: 0x04000FD8 RID: 4056
	[ReadOnly]
	[SerializeField]
	private float openAnimLength = 4f;

	// Token: 0x04000FD9 RID: 4057
	[SerializeField]
	[ReadOnly]
	private float closeAnimLength = 4f;

	// Token: 0x04000FDA RID: 4058
	public const global::BaseEntity.Flags ReverseOpen = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000FDB RID: 4059
	public NavMeshModifierVolume NavMeshVolumeAnimals;

	// Token: 0x04000FDC RID: 4060
	public NavMeshModifierVolume NavMeshVolumeHumanoids;

	// Token: 0x04000FDD RID: 4061
	public global::NPCDoorTriggerBox NpcTriggerBox;

	// Token: 0x04000FDE RID: 4062
	public NavMeshLink NavMeshLink;

	// Token: 0x04000FDF RID: 4063
	private static int nonWalkableArea = -1;

	// Token: 0x04000FE0 RID: 4064
	private static int animalAgentTypeId = -1;

	// Token: 0x04000FE1 RID: 4065
	private static int humanoidAgentTypeId = -1;

	// Token: 0x04000FE2 RID: 4066
	private float decayResetTimeLast = float.NegativeInfinity;

	// Token: 0x04000FE3 RID: 4067
	private Dictionary<global::BasePlayer, TimeSince> woundedOpens = new Dictionary<global::BasePlayer, TimeSince>();

	// Token: 0x04000FE4 RID: 4068
	private Dictionary<global::BasePlayer, TimeSince> woundedCloses = new Dictionary<global::BasePlayer, TimeSince>();

	// Token: 0x04000FE5 RID: 4069
	private Action enableVehiclePhysBoxesAction;

	// Token: 0x04000FE6 RID: 4070
	private Action disableVehiclePhysBoxAction;

	// Token: 0x04000FE7 RID: 4071
	private float nextKnockTime = float.NegativeInfinity;

	// Token: 0x04000FE8 RID: 4072
	private static int openHash = Animator.StringToHash("open");

	// Token: 0x04000FE9 RID: 4073
	private static int closeHash = Animator.StringToHash("close");

	// Token: 0x04000FEA RID: 4074
	private static int reverseOpenHash = Animator.StringToHash("reverseOpen");

	// Token: 0x04000FEB RID: 4075
	private static int reverseCloseAnimHash = Animator.StringToHash("CloseReverse");

	// Token: 0x04000FEC RID: 4076
	private static int reverseOpenAnimHash = Animator.StringToHash("OpenReverse");
}
