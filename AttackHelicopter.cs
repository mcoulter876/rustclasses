using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200007B RID: 123
public class AttackHelicopter : global::PlayerHelicopter
{
	// Token: 0x06000E7E RID: 3710 RVA: 0x0004C154 File Offset: 0x0004A354
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AttackHelicopter.OnRpcMessage", 0))
		{
			if (rpc == 3309981499U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_CloseGunnerView ");
				}
				using (TimeWarning.New("RPC_CloseGunnerView", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3309981499U, "RPC_CloseGunnerView", this, player, 3f))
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
							this.RPC_CloseGunnerView(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_CloseGunnerView", true);
					}
				}
				return true;
			}
			if (rpc == 1427416040U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenGunnerView ");
				}
				using (TimeWarning.New("RPC_OpenGunnerView", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1427416040U, "RPC_OpenGunnerView", this, player, 3f))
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
							this.RPC_OpenGunnerView(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenGunnerView", true);
					}
				}
				return true;
			}
			if (rpc == 4185921214U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenStorage ");
				}
				using (TimeWarning.New("RPC_OpenStorage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4185921214U, "RPC_OpenStorage", this, player, 3f))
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
							this.RPC_OpenStorage(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_OpenStorage", true);
					}
				}
				return true;
			}
			if (rpc == 148009183U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenTurret ");
				}
				using (TimeWarning.New("RPC_OpenTurret", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(148009183U, "RPC_OpenTurret", this, player, 3f))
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
							this.RPC_OpenTurret(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_OpenTurret", true);
					}
				}
				return true;
			}
			if (rpc == 46796481U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetRocketAmmoType ");
				}
				using (TimeWarning.New("RPC_SetRocketAmmoType", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(46796481U, "RPC_SetRocketAmmoType", this, player, 3f))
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
							this.RPC_SetRocketAmmoType(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_SetRocketAmmoType", true);
					}
				}
				return true;
			}
			if (rpc == 3589595843U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TriggerRocketReload ");
				}
				using (TimeWarning.New("RPC_TriggerRocketReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3589595843U, "RPC_TriggerRocketReload", this, player, 3f))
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
							this.RPC_TriggerRocketReload(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_TriggerRocketReload", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0004CA10 File Offset: 0x0004AC10
	public bool HasSafeZoneFlag
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved10);
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0004CA20 File Offset: 0x0004AC20
	public bool GunnerIsInGunnerView
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved9);
		}
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x0004CA30 File Offset: 0x0004AC30
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			global::VehicleEngineController<global::PlayerHelicopter>.EngineState engineState = this.engineController.EngineStateFrom(old);
			if (this.engineController.CurEngineState != engineState)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved5, this.engineController.IsStartingOrOn, false, true);
				global::AttackHelicopterTurret turret = this.GetTurret();
				if (turret && !this.engineController.IsStartingOrOn)
				{
					global::HeldEntity attachedHeldEntity = turret.GetAttachedHeldEntity();
					if (attachedHeldEntity)
					{
						global::ITurretNotify turretNotify = attachedHeldEntity as global::ITurretNotify;
						if (turretNotify != null)
						{
							turretNotify.OnAddedRemovedToTurret(false);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x0004CABC File Offset: 0x0004ACBC
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.turretStoragePrefab.GetEntity().prefabID)
		{
			global::AttackHelicopterTurret attackHelicopterTurret = (global::AttackHelicopterTurret)child;
			this.turretInstance.Set(attackHelicopterTurret);
			attackHelicopterTurret.owner = this;
		}
		if (child.prefabID == this.rocketStoragePrefab.GetEntity().prefabID)
		{
			global::AttackHelicopterRockets attackHelicopterRockets = (global::AttackHelicopterRockets)child;
			this.rocketsInstance.Set(attackHelicopterRockets);
			attackHelicopterRockets.owner = this;
		}
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x0004CB34 File Offset: 0x0004AD34
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.attackHeli != null)
		{
			this.turretInstance.uid = info.msg.attackHeli.turretID;
			this.rocketsInstance.uid = info.msg.attackHeli.rocketsID;
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0004CB8C File Offset: 0x0004AD8C
	public global::AttackHelicopterTurret GetTurret()
	{
		global::AttackHelicopterTurret attackHelicopterTurret = this.turretInstance.Get(base.isServer);
		if (attackHelicopterTurret.IsValid())
		{
			return attackHelicopterTurret;
		}
		return null;
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0004CBB8 File Offset: 0x0004ADB8
	public global::AttackHelicopterRockets GetRockets()
	{
		global::AttackHelicopterRockets attackHelicopterRockets = this.rocketsInstance.Get(base.isServer);
		if (attackHelicopterRockets.IsValid())
		{
			return attackHelicopterRockets;
		}
		return null;
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x0004CBE4 File Offset: 0x0004ADE4
	public override void PilotInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PilotInput(inputState, player);
		if (base.IsOn())
		{
			bool flag = inputState.IsDown(global::BUTTON.FIRE_PRIMARY);
			bool flag2 = inputState.WasJustPressed(global::BUTTON.FIRE_SECONDARY);
			if (flag)
			{
				global::AttackHelicopterRockets rockets = this.GetRockets();
				if (rockets.TryFireRocket(player))
				{
					this.MarkAllMountedPlayersAsHostile();
				}
				else if (inputState.WasJustPressed(global::BUTTON.FIRE_PRIMARY))
				{
					this.WeaponFireFailed(rockets.GetRocketAmount(), player);
				}
			}
			if (flag2 && !this.GetRockets().TryFireFlare())
			{
				this.FlareFireFailed(player);
			}
		}
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x0004CC64 File Offset: 0x0004AE64
	public override void PassengerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PassengerInput(inputState, player);
		this.timeSinceLastGunnerInput = 0f;
		this.gunnerInputState.fire1 = inputState.IsDown(global::BUTTON.FIRE_PRIMARY);
		this.gunnerInputState.fire2 = inputState.IsDown(global::BUTTON.FIRE_SECONDARY);
		this.gunnerInputState.reload = inputState.IsDown(global::BUTTON.RELOAD);
		this.gunnerInputState.eyeRay.direction = Quaternion.Euler(inputState.current.aimAngles) * Vector3.forward;
		this.gunnerInputState.eyeRay.origin = player.eyes.position + this.gunnerInputState.eyeRay.direction * 0.5f;
		if (base.IsOn() && this.GunnerIsInGunnerView)
		{
			global::AttackHelicopterTurret turret = this.GetTurret();
			if (turret.InputTick(this.gunnerInputState))
			{
				this.MarkAllMountedPlayersAsHostile();
			}
			else if (inputState.WasJustPressed(global::BUTTON.FIRE_PRIMARY))
			{
				int num;
				int ammo;
				turret.GetAmmoAmounts(out num, out ammo);
				this.WeaponFireFailed(ammo, player);
			}
			global::AttackHelicopterRockets rockets = this.GetRockets();
			if (rockets.InputTick(this.gunnerInputState, player))
			{
				this.MarkAllMountedPlayersAsHostile();
				return;
			}
			if (inputState.WasJustPressed(global::BUTTON.FIRE_SECONDARY))
			{
				this.WeaponFireFailed(rockets.GetRocketAmount(), player);
				return;
			}
		}
		else if (base.IsOn() && !this.GunnerIsInGunnerView)
		{
			global::AttackHelicopterTurret turret2 = this.GetTurret();
			if (turret2)
			{
				global::HeldEntity attachedHeldEntity = turret2.GetAttachedHeldEntity();
				if (attachedHeldEntity)
				{
					global::ITurretNotify turretNotify = attachedHeldEntity as global::ITurretNotify;
					if (turretNotify != null)
					{
						turretNotify.WarmupTick(false);
					}
				}
			}
		}
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x0004CDFC File Offset: 0x0004AFFC
	public void WeaponFireFailed(int ammo, global::BasePlayer player)
	{
		if (this.timeSinceFailedWeaponFireRPC <= 1f)
		{
			return;
		}
		if (ammo > 0)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("WeaponFireFailed", player));
		this.timeSinceFailedWeaponFireRPC = 0f;
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x0004CE38 File Offset: 0x0004B038
	public void FlareFireFailed(global::BasePlayer player)
	{
		if (this.timeSinceFailedFlareRPC <= 1f)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("FlareFireFailed", player));
		this.timeSinceFailedFlareRPC = 0f;
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x0004CE70 File Offset: 0x0004B070
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("AttackHelicopter.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.timeSinceLastGunnerInput > 0.5f)
			{
				this.gunnerInputState.Reset();
			}
		}
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x0004CEC8 File Offset: 0x0004B0C8
	public override bool EnterTrigger(global::TriggerBase trigger)
	{
		bool result = base.EnterTrigger(trigger);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, this.InSafeZone(), false, true);
		return result;
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x0004CEE4 File Offset: 0x0004B0E4
	public override void LeaveTrigger(global::TriggerBase trigger)
	{
		base.LeaveTrigger(trigger);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, this.InSafeZone(), false, true);
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x0004CF00 File Offset: 0x0004B100
	public override void PrePlayerDismount(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PrePlayerDismount(player, seat);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9) && base.IsPassenger(player))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
			return;
		}
		if (base.IsPassenger(player))
		{
			global::AttackHelicopterTurret turret = this.GetTurret();
			if (turret)
			{
				global::HeldEntity attachedHeldEntity = turret.GetAttachedHeldEntity();
				if (attachedHeldEntity)
				{
					global::ITurretNotify turretNotify = attachedHeldEntity as global::ITurretNotify;
					if (turretNotify != null)
					{
						turretNotify.OnAddedRemovedToTurret(false);
					}
				}
			}
		}
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0004CF74 File Offset: 0x0004B174
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot)
		{
			if (this.turretInstance.IsValid(base.isServer))
			{
				this.turretInstance.Get(base.isServer).DropItems(null);
			}
			if (this.rocketsInstance.IsValid(base.isServer))
			{
				this.rocketsInstance.Get(base.isServer).DropItems(null);
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0004CFE4 File Offset: 0x0004B1E4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.attackHeli = Facepunch.Pool.Get<AttackHeli>();
		info.msg.attackHeli.turretID = this.turretInstance.uid;
		info.msg.attackHeli.rocketsID = this.rocketsInstance.uid;
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x0004D040 File Offset: 0x0004B240
	public void MarkAllMountedPlayersAsHostile()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (mounted != null)
				{
					mounted.MarkHostileFor(60f);
				}
			}
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0004D0BC File Offset: 0x0004B2BC
	public override bool AdminFixUp(int tier)
	{
		if (!base.AdminFixUp(tier))
		{
			return false;
		}
		global::AttackHelicopterTurret turret = this.GetTurret();
		if (turret != null)
		{
			global::ItemDefinition itemToCreate;
			global::ItemDefinition itemDefinition;
			switch (tier)
			{
			case 1:
				turret.inventory.Clear();
				itemToCreate = global::ItemManager.FindItemDefinition("hmlmg");
				itemDefinition = global::ItemManager.FindItemDefinition("ammo.rifle");
				goto IL_9B;
			case 2:
				turret.inventory.Clear();
				itemToCreate = global::ItemManager.FindItemDefinition("rifle.ak");
				itemDefinition = global::ItemManager.FindItemDefinition("ammo.rifle");
				goto IL_9B;
			}
			turret.inventory.Clear();
			itemToCreate = global::ItemManager.FindItemDefinition("lmg.m249");
			itemDefinition = global::ItemManager.FindItemDefinition("ammo.rifle");
			IL_9B:
			turret.inventory.AddItem(itemToCreate, 1, 0UL, global::ItemContainer.LimitStack.Existing);
			int num;
			int num2;
			turret.GetAmmoAmounts(out num, out num2);
			int num3 = itemDefinition.stackable * (turret.inventory.capacity - 1);
			turret.forceAcceptAmmo = true;
			if (num2 < num3)
			{
				int num4;
				for (int i = num3 - num2; i > 0; i -= num4)
				{
					num4 = Mathf.Min(i, itemDefinition.stackable);
					turret.inventory.AddItem(itemDefinition, itemDefinition.stackable, 0UL, global::ItemContainer.LimitStack.Existing);
				}
			}
			turret.forceAcceptAmmo = false;
		}
		global::AttackHelicopterRockets rockets = this.GetRockets();
		if (rockets != null)
		{
			global::ItemDefinition itemDefinition2 = global::ItemManager.FindItemDefinition("flare");
			global::ItemDefinition itemToCreate2 = global::ItemManager.FindItemDefinition("ammo.rocket.hv");
			global::ItemDefinition itemDefinition3 = global::ItemManager.FindItemDefinition("ammo.rocket.fire");
			int amount = itemDefinition2.stackable * 6;
			int amount2 = itemDefinition3.stackable * 6;
			switch (tier)
			{
			case 1:
				rockets.inventory.Clear();
				rockets.inventory.AddItem(itemDefinition2, amount, 0UL, global::ItemContainer.LimitStack.All);
				return true;
			case 2:
				rockets.inventory.Clear();
				rockets.inventory.AddItem(itemDefinition2, amount, 0UL, global::ItemContainer.LimitStack.All);
				rockets.inventory.AddItem(itemToCreate2, amount2, 0UL, global::ItemContainer.LimitStack.All);
				rockets.inventory.AddItem(itemDefinition3, amount2, 0UL, global::ItemContainer.LimitStack.All);
				return true;
			}
			rockets.inventory.Clear();
			rockets.inventory.AddItem(itemDefinition2, amount, 0UL, global::ItemContainer.LimitStack.All);
			rockets.inventory.AddItem(itemToCreate2, amount2, 0UL, global::ItemContainer.LimitStack.All);
		}
		return true;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0004D2D8 File Offset: 0x0004B4D8
	public void LaunchFlare()
	{
		global::Effect.server.Run(this.flareFireFX.resourcePath, this, global::StringPool.Get("FlareLaunchPos"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		global::GameManager.server.CreatePrefab(this.pilotFlare.resourcePath, this.leftFlareLaunchPos.position, Quaternion.identity, true).GetComponent<global::HeliPilotFlare>().Init(-base.transform.right * this.flareLaunchVel);
		global::GameManager.server.CreatePrefab(this.pilotFlare.resourcePath, this.rightFlareLaunchPos.position, Quaternion.identity, true).GetComponent<global::HeliPilotFlare>().Init(base.transform.right * this.flareLaunchVel);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0004D3A0 File Offset: 0x0004B5A0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenTurret(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (player.isMounted)
		{
			return;
		}
		if (base.IsSafe() && player != this.creatorEntity)
		{
			return;
		}
		global::StorageContainer turret = this.GetTurret();
		if (turret == null)
		{
			return;
		}
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && driver != player)
		{
			return;
		}
		turret.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0004D418 File Offset: 0x0004B618
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenStorage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (player.isMounted)
		{
			return;
		}
		if (base.IsSafe() && player != this.creatorEntity)
		{
			return;
		}
		global::StorageContainer rockets = this.GetRockets();
		if (rockets == null)
		{
			return;
		}
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && driver != player)
		{
			return;
		}
		rockets.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0004D490 File Offset: 0x0004B690
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenGunnerView(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player) || !base.IsOn())
		{
			return;
		}
		if (!base.IsPassenger(player))
		{
			return;
		}
		if (this.InSafeZone())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved9, true, false, true);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0004D4D8 File Offset: 0x0004B6D8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_CloseGunnerView(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!base.IsPassenger(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0004D504 File Offset: 0x0004B704
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_SetRocketAmmoType(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetDriver() != msg.player)
		{
			return;
		}
		global::AttackHelicopter.PreferredRocketType ammoType = (global::AttackHelicopter.PreferredRocketType)msg.read.Int32();
		this.GetRockets().SetAmmoType(ammoType);
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0004D540 File Offset: 0x0004B740
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_TriggerRocketReload(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetDriver() != msg.player)
		{
			return;
		}
		this.GetRockets().StartReload();
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0004D564 File Offset: 0x0004B764
	public override void FilterServerProjectileAmmo(List<global::Item> ammoList)
	{
		base.FilterServerProjectileAmmo(ammoList);
		global::AttackHelicopterRockets rockets = this.GetRockets();
		for (int i = 0; i < ammoList.Count; i++)
		{
			global::Item item = ammoList[i];
			if ((item.info == rockets.hvRocketDef && rockets.preferredRocketType != global::AttackHelicopter.PreferredRocketType.HV) || (item.info == rockets.incendiaryRocketDef && rockets.preferredRocketType != global::AttackHelicopter.PreferredRocketType.Incendiary))
			{
				ammoList.RemoveAt(i);
				i--;
			}
		}
	}

	// Token: 0x040002AC RID: 684
	[Header("Attack Helicopter")]
	public Transform gunnerEyePos;

	// Token: 0x040002AD RID: 685
	[SerializeField]
	private Transform turbofanBone;

	// Token: 0x040002AE RID: 686
	[SerializeField]
	private global::GameObjectRef turretStoragePrefab;

	// Token: 0x040002AF RID: 687
	[SerializeField]
	private global::GameObjectRef rocketStoragePrefab;

	// Token: 0x040002B0 RID: 688
	[SerializeField]
	private global::GameObjectRef gunCamUIPrefab;

	// Token: 0x040002B1 RID: 689
	[SerializeField]
	private global::GameObjectRef gunCamUIDialogPrefab;

	// Token: 0x040002B2 RID: 690
	[SerializeField]
	private GameObject gunCamUIParent;

	// Token: 0x040002B3 RID: 691
	[SerializeField]
	private global::ParticleSystemContainer fxLightDamage;

	// Token: 0x040002B4 RID: 692
	[SerializeField]
	private global::ParticleSystemContainer fxMediumDamage;

	// Token: 0x040002B5 RID: 693
	[SerializeField]
	private global::ParticleSystemContainer fxHeavyDamage;

	// Token: 0x040002B6 RID: 694
	[SerializeField]
	private global::SoundDefinition damagedLightLoop;

	// Token: 0x040002B7 RID: 695
	[SerializeField]
	private global::SoundDefinition damagedHeavyLoop;

	// Token: 0x040002B8 RID: 696
	[SerializeField]
	private GameObject damageSoundTarget;

	// Token: 0x040002B9 RID: 697
	[SerializeField]
	private MeshRenderer monitorStaticRenderer;

	// Token: 0x040002BA RID: 698
	[SerializeField]
	private Material monitorStatic;

	// Token: 0x040002BB RID: 699
	[SerializeField]
	private Material monitorStaticSafeZone;

	// Token: 0x040002BC RID: 700
	[Header("Heli Pilot Flares")]
	[SerializeField]
	public global::GameObjectRef flareFireFX;

	// Token: 0x040002BD RID: 701
	[SerializeField]
	public global::GameObjectRef pilotFlare;

	// Token: 0x040002BE RID: 702
	[SerializeField]
	public Transform leftFlareLaunchPos;

	// Token: 0x040002BF RID: 703
	[SerializeField]
	public Transform rightFlareLaunchPos;

	// Token: 0x040002C0 RID: 704
	[SerializeField]
	public float flareLaunchVel = 10f;

	// Token: 0x040002C1 RID: 705
	[Header("Heli Pilot Lights")]
	[SerializeField]
	private Renderer rocketLightOff;

	// Token: 0x040002C2 RID: 706
	[SerializeField]
	private Renderer rocketLightRed;

	// Token: 0x040002C3 RID: 707
	[SerializeField]
	private Renderer rocketLightGreen;

	// Token: 0x040002C4 RID: 708
	[SerializeField]
	private Renderer flareLightOff;

	// Token: 0x040002C5 RID: 709
	[SerializeField]
	private Renderer flareLightRed;

	// Token: 0x040002C6 RID: 710
	[SerializeField]
	private Renderer flareLightGreen;

	// Token: 0x040002C7 RID: 711
	[Header("Heli Turret")]
	public Vector2 turretPitchClamp = new Vector2(-15f, 70f);

	// Token: 0x040002C8 RID: 712
	public Vector2 turretYawClamp = new Vector2(-90f, 90f);

	// Token: 0x040002C9 RID: 713
	public const global::BaseEntity.Flags IN_GUNNER_VIEW_FLAG = global::BaseEntity.Flags.Reserved9;

	// Token: 0x040002CA RID: 714
	public const global::BaseEntity.Flags IN_SAFE_ZONE_FLAG = global::BaseEntity.Flags.Reserved10;

	// Token: 0x040002CB RID: 715
	protected static int headingGaugeIndex = Animator.StringToHash("headingFraction");

	// Token: 0x040002CC RID: 716
	protected static int altGaugeIndex = Animator.StringToHash("altFraction");

	// Token: 0x040002CD RID: 717
	protected int altShakeIndex = -1;

	// Token: 0x040002CE RID: 718
	public global::EntityRef<global::AttackHelicopterTurret> turretInstance;

	// Token: 0x040002CF RID: 719
	public global::EntityRef<global::AttackHelicopterRockets> rocketsInstance;

	// Token: 0x040002D0 RID: 720
	public global::AttackHelicopter.GunnerInputState gunnerInputState = new global::AttackHelicopter.GunnerInputState();

	// Token: 0x040002D1 RID: 721
	public TimeSince timeSinceLastGunnerInput;

	// Token: 0x040002D2 RID: 722
	public TimeSince timeSinceFailedWeaponFireRPC;

	// Token: 0x040002D3 RID: 723
	public TimeSince timeSinceFailedFlareRPC;

	// Token: 0x0200007C RID: 124
	public enum PreferredRocketType
	{
		// Token: 0x040002D5 RID: 725
		HV,
		// Token: 0x040002D6 RID: 726
		Incendiary
	}

	// Token: 0x0200007D RID: 125
	public class GunnerInputState
	{
		// Token: 0x06000E9C RID: 3740 RVA: 0x0004D658 File Offset: 0x0004B858
		public void Reset()
		{
			this.fire1 = false;
			this.fire2 = false;
			this.reload = false;
			this.eyeRay = default(Ray);
		}

		// Token: 0x040002D7 RID: 727
		public bool fire1;

		// Token: 0x040002D8 RID: 728
		public bool fire2;

		// Token: 0x040002D9 RID: 729
		public bool reload;

		// Token: 0x040002DA RID: 730
		public Ray eyeRay;

		// Token: 0x040002DB RID: 731
		public Vector3 eyePos;
	}
}
