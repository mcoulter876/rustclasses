using System;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000178 RID: 376
public class Catapult : global::BaseSiegeWeapon
{
	// Token: 0x06001CAA RID: 7338 RVA: 0x000ADA58 File Offset: 0x000ABC58
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Catapult.OnRpcMessage", 0))
		{
			if (rpc == 1188838966U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_CancelReload ");
				}
				using (TimeWarning.New("SERVER_CancelReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1188838966U, "SERVER_CancelReload", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1188838966U, "SERVER_CancelReload", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1188838966U, "SERVER_CancelReload", this, player, 3f, false))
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
							this.SERVER_CancelReload(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_CancelReload", true);
					}
				}
				return true;
			}
			if (rpc == 3952894422U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_OpenAmmo ");
				}
				using (TimeWarning.New("SERVER_OpenAmmo", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3952894422U, "SERVER_OpenAmmo", this, player, 3f))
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
							this.SERVER_OpenAmmo(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_OpenAmmo", true);
					}
				}
				return true;
			}
			if (rpc == 2817383917U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_ReloadStart ");
				}
				using (TimeWarning.New("SERVER_ReloadStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2817383917U, "SERVER_ReloadStart", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2817383917U, "SERVER_ReloadStart", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2817383917U, "SERVER_ReloadStart", this, player, 3f, false))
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
							this.SERVER_ReloadStart(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_ReloadStart", true);
					}
				}
				return true;
			}
			if (rpc == 4172853352U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_WantsFire ");
				}
				using (TimeWarning.New("SERVER_WantsFire", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4172853352U, "SERVER_WantsFire", this, player, 3f, false))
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
							this.SERVER_WantsFire(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_WantsFire", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x000AE0BC File Offset: 0x000AC2BC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.catapult = Facepunch.Pool.Get<ProtoBuf.Catapult>();
		info.msg.catapult.ammoStorageID = this.ammoStorageRef.uid;
		info.msg.catapult.reloadProgress = this.reloadProgress;
		info.msg.catapult.ammoType = ((this.loadedAmmoItem != null) ? this.loadedAmmoDef.itemid : 0);
	}

	// Token: 0x06001CAC RID: 7340 RVA: 0x000AE138 File Offset: 0x000AC338
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.catapult != null)
		{
			this.ammoStorageRef.uid = info.msg.catapult.ammoStorageID;
			this.reloadProgress = info.msg.catapult.reloadProgress;
			global::ItemDefinition itemDefinition = this.loadedAmmoDef;
			this.loadedAmmoDef = global::ItemManager.FindItemDefinition(info.msg.catapult.ammoType);
		}
	}

	// Token: 0x06001CAD RID: 7341 RVA: 0x000AE1AC File Offset: 0x000AC3AC
	public override void InitShared()
	{
		base.InitShared();
		base.Invoke(delegate()
		{
			this.animator.SetFloat("Reload", this.reloadProgress);
		}, 0.25f);
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x000AE1CC File Offset: 0x000AC3CC
	protected override void CreateEngineController()
	{
	}

	// Token: 0x06001CAF RID: 7343 RVA: 0x000AE1D0 File Offset: 0x000AC3D0
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.ammoStoragePrefab.GetEntity().prefabID)
		{
			global::CatapultAmmoContainer catapultAmmoContainer = (global::CatapultAmmoContainer)child;
			this.ammoStorageRef.Set(catapultAmmoContainer);
			catapultAmmoContainer.catapult = this;
		}
	}

	// Token: 0x06001CB0 RID: 7344 RVA: 0x000AE218 File Offset: 0x000AC418
	public bool IsArmed()
	{
		return this.reloadProgress >= 0.4f;
	}

	// Token: 0x06001CB1 RID: 7345 RVA: 0x000AE22C File Offset: 0x000AC42C
	public bool IsReloading()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x000AE23C File Offset: 0x000AC43C
	public bool CanReload()
	{
		return !this.IsReloading() && !base.HasFlag(global::BaseEntity.Flags.Reserved12) && this.reloadProgress != 1f && !this.IsWaterlogged();
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x000AE26C File Offset: 0x000AC46C
	public bool CanFire()
	{
		return this.IsArmed() && !this.IsReloading() && !this.IsWaterlogged();
	}

	// Token: 0x06001CB4 RID: 7348 RVA: 0x000AE28C File Offset: 0x000AC48C
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && this.timeSinceLastFire > 2f;
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x000AE2AC File Offset: 0x000AC4AC
	private void FireAnimation()
	{
		this.animator.ResetTrigger("Fire");
		this.animator.SetTrigger("Fire");
		base.Invoke(delegate()
		{
			this.reloadProgress = 0f;
			this.animator.SetFloat("Reload", this.reloadProgress);
		}, 0.5f);
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x000AE2E8 File Offset: 0x000AC4E8
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved11) && base.CanBeLooted(player);
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x000AE300 File Offset: 0x000AC500
	public override float DriveWheelVelocity { get; }

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x000AE308 File Offset: 0x000AC508
	public static global::ItemDefinition BoulderItemDef
	{
		get
		{
			if (global::Catapult._boulderItemDef == null)
			{
				global::Catapult._boulderItemDef = global::ItemManager.FindItemDefinition("catapult.ammo.boulder");
			}
			return global::Catapult._boulderItemDef;
		}
	}

	// Token: 0x06001CB9 RID: 7353 RVA: 0x000AE32C File Offset: 0x000AC52C
	public override void ServerInit()
	{
		base.ServerInit();
		this.ammoStorageRef.Set(this.ammoStoragePrefab);
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x000AE348 File Offset: 0x000AC548
	public void UpdateLoadedAmmo(global::Item item, bool added)
	{
		this.loadedAmmoItem = (added ? item : null);
		this.loadedAmmoDef = (added ? item.info : null);
		base.SetFlag(global::BaseEntity.Flags.Unused23, this.loadedAmmoDef != null, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06001CBB RID: 7355 RVA: 0x000AE388 File Offset: 0x000AC588
	public bool Fire(global::BasePlayer shooter, float force)
	{
		this.FireRecoil();
		float num = Mathf.Lerp(2f, 1f, Mathf.Clamp01(force));
		float num2 = Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(force));
		bool flag = true;
		Vector3 firingPos = this.muzzle.position;
		global::BasePlayer passenger = base.GetPassenger();
		object obj = Interface.CallHook("OnCatapultFireForce", this, shooter, num2);
		if (obj is float)
		{
			num2 = (float)obj;
		}
		if (passenger != null)
		{
			passenger.ServerPosition = this.muzzle.transform.position;
			passenger.Ragdoll(this.muzzle.transform.forward * (20f * num2) + Vector3.up * (2.5f * num), false, true, true, this);
			return true;
		}
		if (global::GamePhysics.CheckSphere(this.muzzle.position, 1f, 1236994833, QueryTriggerInteraction.Ignore))
		{
			Vector3 vector = base.transform.position + Vector3.up * 2f;
			RaycastHit raycastHit;
			if (global::GamePhysics.Trace(new Ray(vector, this.muzzle.position - vector), 0f, out raycastHit, 10f, 1236994833, QueryTriggerInteraction.Ignore, null))
			{
				flag = false;
				firingPos = raycastHit.point - Vector3.up;
			}
		}
		global::ServerProjectile serverProjectile2;
		if (this.loadedAmmoDef == global::Catapult.BoulderItemDef)
		{
			global::ItemModCatapultBoulder component = this.loadedAmmoDef.GetComponent<global::ItemModCatapultBoulder>();
			if (component == null)
			{
				return false;
			}
			foreach (global::ItemModCatapultBoulder.ProjectileSettings projectileSettings in component.projectileSettings)
			{
				for (int i = 0; i < projectileSettings.count; i++)
				{
					Vector3 vector2 = this.muzzle.forward;
					vector2 = Quaternion.Euler(UnityEngine.Random.Range(-component.spreadAngle, component.spreadAngle), UnityEngine.Random.Range(-component.spreadAngle, component.spreadAngle), 0f) * vector2;
					global::ServerProjectile serverProjectile;
					if (base.FireProjectile(projectileSettings.prefab, firingPos, vector2, shooter, 0.25f, 30f * num2, out serverProjectile))
					{
						if (!flag)
						{
							global::TimedExplosive component2 = serverProjectile.GetComponent<global::TimedExplosive>();
							if (component2 != null)
							{
								component2.ForceExplode();
							}
						}
						serverProjectile.ignoreEntity = this;
						serverProjectile.gravityModifier *= num * UnityEngine.Random.Range(1f - projectileSettings.gravityModifier, 1f + projectileSettings.gravityModifier);
						shooter.MarkHostileFor(60f);
					}
				}
			}
			this.loadedAmmoItem.UseItem(1);
		}
		else if (base.TryFireProjectile(this.ammoStorageRef.Get(base.isServer), AmmoTypes.CATAPULT_BOULDER, firingPos, this.muzzle.forward, shooter, 0.25f, 30f * num2, out serverProjectile2))
		{
			serverProjectile2.ignoreEntity = this;
			if (!flag)
			{
				global::TimedExplosive component3 = serverProjectile2.GetComponent<global::TimedExplosive>();
				if (component3 != null)
				{
					component3.ForceExplode();
				}
			}
			serverProjectile2.gravityModifier *= num;
			shooter.MarkHostileFor(60f);
			return true;
		}
		return false;
	}

	// Token: 0x06001CBC RID: 7356 RVA: 0x000AE6BC File Offset: 0x000AC8BC
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_WantsFire(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanFire())
		{
			return;
		}
		if (Interface.CallHook("OnSiegeWeaponFire", this, player) != null)
		{
			return;
		}
		float force = this.reloadProgress;
		this.Fire(player, force);
		this.reloadProgress = 0f;
		this.timeSinceLastFire = 0f;
		this.FireAnimation();
		global::GameObjectRef loadedAmmoFiringEffect = this.GetLoadedAmmoFiringEffect();
		if (loadedAmmoFiringEffect != null && loadedAmmoFiringEffect.isValid)
		{
			global::Effect.server.Run(loadedAmmoFiringEffect.resourcePath, this, 0U, Vector3.zero, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
		base.RefreshLastUseTime();
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_Fire"));
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x000AE760 File Offset: 0x000AC960
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Unused23))
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06001CBE RID: 7358 RVA: 0x000AE778 File Offset: 0x000AC978
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_OpenAmmo(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		this.ammoStorageRef.Get(base.isServer).PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x000AE7B4 File Offset: 0x000AC9B4
	public void FireRecoil()
	{
		if (this.rigidBody == null)
		{
			return;
		}
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
		Vector3 normalized = Vector3.ProjectOnPlane(base.transform.forward, base.transform.up).normalized;
		this.rigidBody.AddForce(normalized * this.rigidBody.mass * (this.carPhysics.HasHandbrake() ? 5f : 1f), ForceMode.Impulse);
		this.rigidBody.AddForceAtPosition(Vector3.up * this.rigidBody.mass * 1.5f, this.centreOfMassTransform.position + base.transform.forward * 1f, ForceMode.Impulse);
	}

	// Token: 0x06001CC0 RID: 7360 RVA: 0x000AE898 File Offset: 0x000ACA98
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SERVER_ReloadStart(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanReload())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
		base.RefreshLastUseTime();
		this.reloadingPlayer = msg.player;
		base.InvokeRepeating(new Action(this.ReloadProgress), 0f, this.progressTickRate);
	}

	// Token: 0x06001CC1 RID: 7361 RVA: 0x000AE8FC File Offset: 0x000ACAFC
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_CancelReload(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == this.reloadingPlayer)
		{
			this.StopPlayerReload();
		}
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x000AE918 File Offset: 0x000ACB18
	private void ReloadProgress()
	{
		if (this.reloadingPlayer == null || this.reloadingPlayer.IsDead() || this.reloadingPlayer.IsSleeping() || Vector3Ex.Distance2D(this.reloadingPlayer.transform.position, base.transform.position) > 5f)
		{
			this.StopPlayerReload();
			return;
		}
		this.reloadProgress += this.progressTickRate / this.reloadTime;
		this.animator.SetFloat("Reload", this.reloadProgress);
		if (this.reloadProgress >= 1f)
		{
			this.reloadProgress = 1f;
			this.StopPlayerReload();
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x000AE9D0 File Offset: 0x000ACBD0
	public void AdminReload(int ammo)
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
		{
			global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
			if (mounted != null && !mounted.IsBot)
			{
				return;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
		this.reloadProgress = 1f;
		this.animator.SetFloat("Reload", this.reloadProgress);
		if (ammo == 5)
		{
			this.ammoStorageRef.Get(base.isServer).inventory.Clear();
			this.SpawnAndMountBotPlayer();
		}
		else if (ammo != 0)
		{
			this.ammoStorageRef.Get(base.isServer).inventory.Clear();
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo2 in base.allMountPoints)
			{
				global::BasePlayer mounted2 = mountPointInfo2.mountable.GetMounted();
				if (mounted2 != null && mounted2.IsBot)
				{
					mounted2.EnsureDismounted();
					mounted2.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
			global::ItemDefinition itemToCreate = null;
			switch (ammo)
			{
			case 1:
				itemToCreate = global::ItemManager.FindItemDefinition("catapult.ammo.boulder");
				break;
			case 2:
				itemToCreate = global::ItemManager.FindItemDefinition("catapult.ammo.incendiary");
				break;
			case 3:
				itemToCreate = global::ItemManager.FindItemDefinition("catapult.ammo.explosive");
				break;
			case 4:
				itemToCreate = global::ItemManager.FindItemDefinition("catapult.ammo.bee");
				break;
			}
			this.ammoStorageRef.Get(base.isServer).inventory.AddItem(itemToCreate, 1, 0UL, global::ItemContainer.LimitStack.Existing);
		}
		base.SendNetworkUpdateImmediate();
		base.Invoke(new Action(this.StopPlayerReload), 0.5f);
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x000AEBB0 File Offset: 0x000ACDB0
	private void SpawnAndMountBotPlayer()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
		{
			global::BasePlayer basePlayer = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", default(Vector3), default(Quaternion), true) as global::BasePlayer;
			basePlayer.Spawn();
			mountPointInfo.mountable.AttemptMount(basePlayer, false);
			if (!basePlayer.isMounted)
			{
				basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06001CC5 RID: 7365 RVA: 0x000AEC48 File Offset: 0x000ACE48
	public void StopPlayerReload()
	{
		base.CancelInvoke(new Action(this.ReloadProgress));
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
		this.reloadingPlayer = null;
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x000AEC74 File Offset: 0x000ACE74
	public override void OnTowAttach()
	{
		base.OnTowAttach();
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x000AEC7C File Offset: 0x000ACE7C
	public override void OnTowDetach()
	{
		base.OnTowDetach();
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x000AEC84 File Offset: 0x000ACE84
	public override void OnEngineStartFailed()
	{
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x000AEC88 File Offset: 0x000ACE88
	public override bool MeetsEngineRequirements()
	{
		return false;
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x000AEC8C File Offset: 0x000ACE8C
	private global::GameObjectRef GetLoadedAmmoFiringEffect()
	{
		if (this.loadedAmmoDef == null)
		{
			return this.dryFireEffectPrefab;
		}
		global::Catapult.FiringEffect firingEffect = this.fireEffects.FindWith((global::Catapult.FiringEffect x) => x.item, this.loadedAmmoDef, null);
		if (firingEffect.effectPrefab != null && firingEffect.effectPrefab.isValid)
		{
			return firingEffect.effectPrefab;
		}
		return null;
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x000AED00 File Offset: 0x000ACF00
	[ServerVar(Help = "Reload all catapults. 0: empty, 1: stone boulder, 2: fire bomb, 3: propane explosive, 4: bee bomb, 5: bot player")]
	public static void reload(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			arg.ReplyWith("Null player.");
			return;
		}
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		int num = arg.GetInt(0, 1);
		num = Mathf.Clamp(num, 0, 5);
		global::Catapult[] array = global::BaseEntity.Util.FindAll<global::Catapult>();
		int num2 = 0;
		foreach (global::Catapult catapult in array)
		{
			if (catapult.isServer && Vector3.Distance(catapult.transform.position, basePlayer.transform.position) <= 100f)
			{
				catapult.AdminReload(num);
				num2++;
			}
		}
		arg.ReplyWith(string.Format("Reloaded {0} catapults.", num2));
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x000AEDB4 File Offset: 0x000ACFB4
	[ServerVar(Help = "Fire all catapults")]
	public static void fire(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			arg.ReplyWith("Null player.");
			return;
		}
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		foreach (global::Catapult catapult in global::BaseEntity.Util.FindAll<global::Catapult>())
		{
			if (catapult.isServer && Vector3.Distance(catapult.transform.position, basePlayer.transform.position) <= 100f)
			{
				global::BaseEntity.RPCMessage msg = new global::BaseEntity.RPCMessage
				{
					player = basePlayer
				};
				catapult.SERVER_WantsFire(msg);
			}
		}
	}

	// Token: 0x04000CFA RID: 3322
	[SerializeField]
	[Header("Catapult")]
	private Animator animator;

	// Token: 0x04000CFB RID: 3323
	[SerializeField]
	private Transform muzzle;

	// Token: 0x04000CFC RID: 3324
	[SerializeField]
	private float reloadTime = 6f;

	// Token: 0x04000CFD RID: 3325
	[SerializeField]
	private global::Catapult.Ammo[] ammoPrefabs;

	// Token: 0x04000CFE RID: 3326
	[SerializeField]
	private GameObject ammoParent;

	// Token: 0x04000CFF RID: 3327
	[HideInInspector]
	public float reloadProgress;

	// Token: 0x04000D00 RID: 3328
	private const AmmoTypes ammoType = AmmoTypes.CATAPULT_BOULDER;

	// Token: 0x04000D01 RID: 3329
	[SerializeField]
	private global::CatapultAmmoContainer ammoStoragePrefab;

	// Token: 0x04000D02 RID: 3330
	private global::EntityRef<global::CatapultAmmoContainer> ammoStorageRef;

	// Token: 0x04000D03 RID: 3331
	private const global::BaseEntity.Flags Flag_Reloading = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04000D04 RID: 3332
	private const global::BaseEntity.Flags Flag_Loaded = global::BaseEntity.Flags.Unused23;

	// Token: 0x04000D05 RID: 3333
	private global::BasePlayer reloadingPlayer;

	// Token: 0x04000D06 RID: 3334
	private global::ItemDefinition loadedAmmoDef;

	// Token: 0x04000D07 RID: 3335
	private TimeSince timeSinceLastFire;

	// Token: 0x04000D08 RID: 3336
	[Header("Effects")]
	[SerializeField]
	public global::GameObjectRef dryFireEffectPrefab;

	// Token: 0x04000D09 RID: 3337
	[SerializeField]
	private global::Catapult.FiringEffect[] fireEffects;

	// Token: 0x04000D0B RID: 3339
	private static global::ItemDefinition _boulderItemDef;

	// Token: 0x04000D0C RID: 3340
	private global::Item loadedAmmoItem;

	// Token: 0x04000D0D RID: 3341
	private readonly float progressTickRate = 0.1f;

	// Token: 0x02000179 RID: 377
	[Serializable]
	private struct Ammo
	{
		// Token: 0x04000D0E RID: 3342
		public global::ItemDefinition item;

		// Token: 0x04000D0F RID: 3343
		public GameObject go;
	}

	// Token: 0x0200017A RID: 378
	[Serializable]
	private struct FiringEffect
	{
		// Token: 0x04000D10 RID: 3344
		public global::ItemDefinition item;

		// Token: 0x04000D11 RID: 3345
		public global::GameObjectRef effectPrefab;
	}
}
