using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001FF RID: 511
public class HotAirBalloon : global::BaseCombatEntity, global::VehicleSpawner.IVehicleSpawnUser, global::SamSite.ISamSiteTarget, global::SeekerTarget.ISeekerTargetOwner, global::TriggerHurtNotChild.IHurtTriggerUser
{
	// Token: 0x060022F2 RID: 8946 RVA: 0x000D7A08 File Offset: 0x000D5C08
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HotAirBalloon.OnRpcMessage", 0))
		{
			if (rpc == 578721460U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - EngineSwitch ");
				}
				using (TimeWarning.New("EngineSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(578721460U, "EngineSwitch", this, player, 3f))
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
							this.EngineSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in EngineSwitch", true);
					}
				}
				return true;
			}
			if (rpc == 1851540757U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenFuel ");
				}
				using (TimeWarning.New("RPC_OpenFuel", 0))
				{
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
							this.RPC_OpenFuel(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenFuel", true);
					}
				}
				return true;
			}
			if (rpc == 2441951484U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqEquipItem ");
				}
				using (TimeWarning.New("RPC_ReqEquipItem", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2441951484U, "RPC_ReqEquipItem", this, player, 3f))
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
							this.RPC_ReqEquipItem(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_ReqEquipItem", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x060022F3 RID: 8947 RVA: 0x000D7E3C File Offset: 0x000D603C
	public bool IsFullyInflated
	{
		get
		{
			return this.inflationLevel >= 1f;
		}
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x000D7E50 File Offset: 0x000D6050
	public override void InitShared()
	{
		this.fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x060022F5 RID: 8949 RVA: 0x000D7E74 File Offset: 0x000D6074
	public bool Grounded
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved7);
		}
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x000D7E84 File Offset: 0x000D6084
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.hotAirBalloon != null)
		{
			this.inflationLevel = info.msg.hotAirBalloon.inflationAmount;
			this.sinceLastBlast = info.msg.hotAirBalloon.sinceLastBlast;
			if (info.fromDisk && this.myRigidbody)
			{
				this.myRigidbody.velocity = info.msg.hotAirBalloon.velocity;
			}
		}
		if (info.msg.motorBoat != null)
		{
			this.fuelSystem.SetInstanceID(info.msg.motorBoat.fuelStorageID);
			this.storageUnitInstance.uid = info.msg.motorBoat.storageid;
		}
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x000D7F4C File Offset: 0x000D614C
	public bool CanModifyEquipment()
	{
		return !base.isServer || UnityEngine.Time.time >= this.NextUpgradeTime;
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x000D7F68 File Offset: 0x000D6168
	public void DelayNextUpgrade(float delay)
	{
		if (UnityEngine.Time.time + delay > this.NextUpgradeTime)
		{
			this.NextUpgradeTime = UnityEngine.Time.time + delay;
		}
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x000D7F88 File Offset: 0x000D6188
	public int GetEquipmentCount(global::ItemModHABEquipment item)
	{
		int num = 0;
		for (int i = this.children.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this.children[i];
			if (!(baseEntity == null) && baseEntity.prefabID == item.Prefab.resourceID)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x000D7FE0 File Offset: 0x000D61E0
	public void RemoveItemsOfType(global::ItemModHABEquipment item)
	{
		for (int i = this.children.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this.children[i];
			if (!(baseEntity == null) && baseEntity.prefabID == item.Prefab.resourceID)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x000D8038 File Offset: 0x000D6238
	public bool WaterLogged()
	{
		return global::WaterLevel.Test(this.engineHeight.position, true, true, this);
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x000D8050 File Offset: 0x000D6250
	public bool OnlyOwnerAccessible()
	{
		return base.HasFlag(global::BaseEntity.Flags.Locked);
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x060022FD RID: 8957 RVA: 0x000D805C File Offset: 0x000D625C
	public global::SamSite.SamTargetType SAMTargetType
	{
		get
		{
			return global::SamSite.targetTypeVehicle;
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x060022FE RID: 8958 RVA: 0x000D8064 File Offset: 0x000D6264
	public bool IsClient
	{
		get
		{
			return base.isClient;
		}
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x000D806C File Offset: 0x000D626C
	public override void OnAttacked(global::HitInfo info)
	{
		if (this.IsSafe() && !info.damageTypes.Has(Rust.DamageType.Decay))
		{
			info.damageTypes.ScaleAll(0f);
		}
		base.OnAttacked(info);
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x000D809C File Offset: 0x000D629C
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (this.isSpawned)
			{
				this.fuelSystem.CheckNewChild(child);
			}
			if (child.prefabID == this.storageUnitPrefab.GetEntity().prefabID)
			{
				this.storageUnitInstance.Set((global::StorageContainer)child);
				global::ItemContainer inventory = this.storageUnitInstance.Get(true).inventory;
			}
			bool isLoadingSave = Rust.Application.isLoadingSave;
			global::HotAirBalloonEquipment hotAirBalloonEquipment = child as global::HotAirBalloonEquipment;
			if (hotAirBalloonEquipment != null)
			{
				hotAirBalloonEquipment.Added(this, isLoadingSave);
			}
		}
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x000D8128 File Offset: 0x000D6328
	protected override void OnChildRemoved(global::BaseEntity child)
	{
		base.OnChildRemoved(child);
		if (base.isServer)
		{
			global::HotAirBalloonEquipment hotAirBalloonEquipment = child as global::HotAirBalloonEquipment;
			if (hotAirBalloonEquipment != null)
			{
				hotAirBalloonEquipment.Removed(this);
			}
		}
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x000D815C File Offset: 0x000D635C
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot && this.storageUnitInstance.IsValid(base.isServer))
		{
			this.storageUnitInstance.Get(base.isServer).DropItems(null);
		}
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		base.DoServerDestroy();
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x000D819C File Offset: 0x000D639C
	public bool IsValidSAMTarget(bool staticRespawn)
	{
		if (this.myRigidbody.IsSleeping() || this.myRigidbody.isKinematic)
		{
			return false;
		}
		if (staticRespawn)
		{
			return this.IsFullyInflated;
		}
		return this.IsFullyInflated && !this.InSafeZone();
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x000D81D8 File Offset: 0x000D63D8
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x000D81E0 File Offset: 0x000D63E0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.ClearOwnerEntry();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x000D81F8 File Offset: 0x000D63F8
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.OnlyOwnerAccessible() && msg.player != this.creatorEntity)
		{
			return;
		}
		this.fuelSystem.LootFuel(player);
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x000D8240 File Offset: 0x000D6440
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.hotAirBalloon = Facepunch.Pool.Get<ProtoBuf.HotAirBalloon>();
		info.msg.hotAirBalloon.inflationAmount = this.inflationLevel;
		info.msg.hotAirBalloon.sinceLastBlast = this.sinceLastBlast;
		if (info.forDisk && this.myRigidbody)
		{
			info.msg.hotAirBalloon.velocity = this.myRigidbody.velocity;
		}
		info.msg.motorBoat = Facepunch.Pool.Get<Motorboat>();
		info.msg.motorBoat.storageid = this.storageUnitInstance.uid;
		info.msg.motorBoat.fuelStorageID = this.fuelSystem.GetInstanceID();
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x000D830C File Offset: 0x000D650C
	public override void ServerInit()
	{
		this.myRigidbody.centerOfMass = this.centerOfMass.localPosition;
		this.myRigidbody.isKinematic = false;
		this.avgTerrainHeight = global::TerrainMeta.HeightMap.GetHeight(base.transform.position);
		base.ServerInit();
		this.bounds = this.collapsedBounds;
		base.InvokeRandomized(new Action(this.DecayTick), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
		base.InvokeRandomized(new Action(this.UpdateIsGrounded), 0f, 3f, 0.2f);
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x000D83C0 File Offset: 0x000D65C0
	public void DecayTick()
	{
		if (base.healthFraction == 0f)
		{
			return;
		}
		if (this.IsFullyInflated)
		{
			bool flag = true;
			if (this.lastFailedDecayPosition != Vector3.zero && base.Distance(this.lastFailedDecayPosition) < 2f)
			{
				flag = false;
			}
			this.lastFailedDecayPosition = base.transform.position;
			if (flag)
			{
				return;
			}
			this.myRigidbody.AddForceAtPosition(Vector3.up * -UnityEngine.Physics.gravity.y * this.myRigidbody.mass * 20f, this.buoyancyPoint.position, ForceMode.Force);
			this.myRigidbody.AddForceAtPosition(UnityEngine.Random.onUnitSphere.WithY(0f) * 20f, this.buoyancyPoint.position, ForceMode.Force);
		}
		if (this.sinceLastBlast < 600f)
		{
			return;
		}
		float num = 1f / global::HotAirBalloon.outsidedecayminutes;
		if (this.IsOutside() || this.IsFullyInflated)
		{
			base.Hurt(this.MaxHealth() * num, Rust.DamageType.Decay, this, false);
		}
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x000D84DC File Offset: 0x000D66DC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void EngineSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnHotAirBalloonToggle", this, msg.player) != null)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.OnlyOwnerAccessible() && player != this.creatorEntity)
		{
			return;
		}
		bool b = msg.read.Bit();
		base.SetFlag(global::BaseEntity.Flags.On, b, false, true);
		if (base.IsOn())
		{
			base.Invoke(new Action(this.ScheduleOff), 60f);
			Interface.CallHook("OnHotAirBalloonToggled", this, msg.player);
			return;
		}
		base.CancelInvoke(new Action(this.ScheduleOff));
		Interface.CallHook("OnHotAirBalloonToggled", this, msg.player);
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x000D8594 File Offset: 0x000D6794
	public void ScheduleOff()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x000D85A0 File Offset: 0x000D67A0
	public void UpdateIsGrounded()
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(this.groundSample.transform.position, 1.25f, list, 1218511105, QueryTriggerInteraction.Ignore);
		this.grounded = (list.Count > 0);
		this.CheckGlobal(this.flags);
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x000D85F8 File Offset: 0x000D67F8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			this.CheckGlobal(next);
			if (this.myRigidbody != null)
			{
				this.myRigidbody.isKinematic = base.IsTransferProtected();
			}
		}
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x000D8630 File Offset: 0x000D6830
	public void CheckGlobal(global::BaseEntity.Flags flags)
	{
		bool wants = flags.HasFlag(global::BaseEntity.Flags.On) || flags.HasFlag(global::BaseEntity.Flags.Reserved2) || flags.HasFlag(global::BaseEntity.Flags.Reserved1) || !this.grounded;
		base.EnableGlobalBroadcast(wants);
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x000D8694 File Offset: 0x000D6894
	protected void FixedUpdate()
	{
		if (!this.isSpawned)
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		if (base.IsTransferProtected())
		{
			return;
		}
		if (!this.fuelSystem.HasFuel(false) || this.WaterLogged())
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
		if (base.IsOn())
		{
			this.fuelSystem.TryUseFuel(UnityEngine.Time.fixedDeltaTime, this.fuelPerSec);
			this.engineOffTime = 0f;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, this.fuelSystem.HasFuel(false), false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, this.grounded, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.CanModifyEquipment(), false, true);
		bool flag = (this.IsFullyInflated && this.myRigidbody.velocity.y < 0f) || (this.myRigidbody.velocity.y > 0f && this.myRigidbody.velocity.y < 0.75f);
		foreach (GameObject gameObject in this.crushTriggers)
		{
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
		}
		float num = this.inflationLevel;
		if (base.IsOn() && !this.IsFullyInflated)
		{
			this.inflationLevel = Mathf.Clamp01(this.inflationLevel + UnityEngine.Time.fixedDeltaTime / 10f);
		}
		else if (this.grounded && this.inflationLevel > 0f && !base.IsOn() && (this.sinceLastBlast > 30f || this.WaterLogged()))
		{
			this.inflationLevel = Mathf.Clamp01(this.inflationLevel - UnityEngine.Time.fixedDeltaTime / 10f);
		}
		if (num != this.inflationLevel)
		{
			if (this.IsFullyInflated)
			{
				this.bounds = this.raisedBounds;
			}
			else if (this.inflationLevel == 0f)
			{
				this.bounds = this.collapsedBounds;
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved1, this.inflationLevel > 0.3f, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, this.inflationLevel >= 1f, false, true);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			float num2 = this.inflationLevel;
		}
		bool flag2 = !this.myRigidbody.IsSleeping() || this.inflationLevel > 0f;
		foreach (GameObject gameObject2 in this.balloonColliders)
		{
			if (gameObject2.activeSelf != flag2)
			{
				gameObject2.SetActive(flag2);
			}
		}
		if (base.IsOn())
		{
			if (this.IsFullyInflated)
			{
				this.currentBuoyancy += UnityEngine.Time.fixedDeltaTime * 0.2f;
				this.sinceLastBlast = 0f;
			}
		}
		else
		{
			this.currentBuoyancy -= UnityEngine.Time.fixedDeltaTime * 0.1f;
		}
		this.currentBuoyancy = Mathf.Clamp(this.currentBuoyancy, 0f, 0.8f + 0.2f * base.healthFraction);
		if (this.inflationLevel > 0f)
		{
			float b = Mathf.Max(global::HotAirBalloon.minimumAltitudeTerrain, global::TerrainMeta.HeightMap.GetHeight(base.transform.position));
			this.avgTerrainHeight = Mathf.Lerp(this.avgTerrainHeight, b, UnityEngine.Time.deltaTime);
			float num3 = 1f - Mathf.InverseLerp(this.avgTerrainHeight + global::HotAirBalloon.serviceCeiling - 20f, this.avgTerrainHeight + global::HotAirBalloon.serviceCeiling, this.buoyancyPoint.position.y);
			this.myRigidbody.AddForceAtPosition(Vector3.up * -UnityEngine.Physics.gravity.y * this.myRigidbody.mass * 0.5f * this.inflationLevel, this.buoyancyPoint.position, ForceMode.Force);
			this.myRigidbody.AddForceAtPosition(Vector3.up * this.liftAmount * this.currentBuoyancy * num3, this.buoyancyPoint.position, ForceMode.Force);
			Vector3 windAtPos = this.GetWindAtPos(this.buoyancyPoint.position);
			float magnitude = windAtPos.magnitude;
			float num4 = 1f;
			float waterOrTerrainSurface = global::WaterLevel.GetWaterOrTerrainSurface(this.buoyancyPoint.position, false, false, null);
			float num5 = Mathf.InverseLerp(waterOrTerrainSurface + 20f, waterOrTerrainSurface + 60f, this.buoyancyPoint.position.y);
			float num6 = 1f;
			RaycastHit raycastHit;
			if (UnityEngine.Physics.SphereCast(new Ray(base.transform.position + Vector3.up * 2f, Vector3.down), 1.5f, out raycastHit, 5f, 1218511105))
			{
				num6 = Mathf.Clamp01(raycastHit.distance / 5f);
			}
			num4 *= num5 * num3 * num6;
			num4 *= 0.2f + 0.8f * base.healthFraction;
			Vector3 vector = windAtPos.normalized * num4 * this.windForce;
			this.currentWindVec = Vector3.Lerp(this.currentWindVec, vector, UnityEngine.Time.fixedDeltaTime * 0.25f);
			this.myRigidbody.AddForceAtPosition(vector * 0.1f, this.buoyancyPoint.position, ForceMode.Force);
			this.myRigidbody.AddForce(vector * 0.9f, ForceMode.Force);
		}
		if (this.OnlyOwnerAccessible() && this.safeAreaRadius != -1f && Vector3.Distance(base.transform.position, this.safeAreaOrigin) > this.safeAreaRadius)
		{
			this.ClearOwnerEntry();
		}
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x000D8C2C File Offset: 0x000D6E2C
	public override Vector3 GetLocalVelocityServer()
	{
		if (this.myRigidbody == null)
		{
			return Vector3.zero;
		}
		return this.myRigidbody.velocity;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x000D8C50 File Offset: 0x000D6E50
	public override Quaternion GetAngularVelocityServer()
	{
		if (this.myRigidbody == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler(this.myRigidbody.angularVelocity * 57.29578f);
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x000D8C80 File Offset: 0x000D6E80
	public void ClearOwnerEntry()
	{
		this.creatorEntity = null;
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		this.safeAreaRadius = -1f;
		this.safeAreaOrigin = Vector3.zero;
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x000D8CAC File Offset: 0x000D6EAC
	public bool IsSafe()
	{
		return this.OnlyOwnerAccessible() && Vector3.Distance(this.safeAreaOrigin, base.transform.position) <= this.safeAreaRadius;
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x000D8CDC File Offset: 0x000D6EDC
	public void SetupOwner(global::BasePlayer owner, Vector3 newSafeAreaOrigin, float newSafeAreaRadius)
	{
		if (owner != null)
		{
			this.creatorEntity = owner;
			base.OwnerID = owner.userID;
			bool b = true;
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(base.isServer);
			if (activeGameMode != null && !activeGameMode.safeZone)
			{
				b = false;
			}
			base.SetFlag(global::BaseEntity.Flags.Locked, b, false, true);
			this.safeAreaRadius = newSafeAreaRadius;
			this.safeAreaOrigin = newSafeAreaOrigin;
			this.spawnTime = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x000D8D50 File Offset: 0x000D6F50
	public bool IsDespawnEligable()
	{
		return this.spawnTime == -1f || this.spawnTime + 300f < UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002316 RID: 8982 RVA: 0x000D8D74 File Offset: 0x000D6F74
	public global::IFuelSystem GetFuelSystem()
	{
		return this.fuelSystem;
	}

	// Token: 0x06002317 RID: 8983 RVA: 0x000D8D7C File Offset: 0x000D6F7C
	public int StartingFuelUnits()
	{
		return 75;
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x000D8D80 File Offset: 0x000D6F80
	public global::BasePlayer GetPlayerDamageInitiator()
	{
		global::BasePlayer basePlayer = null;
		global::TriggerParentEnclosed component = this.parentTrigger.GetComponent<global::TriggerParentEnclosed>();
		if (component == null || component.contents == null || component.contents.Count == 0)
		{
			return null;
		}
		foreach (GameObject go in component.contents)
		{
			global::BaseEntity baseEntity = go.ToBaseEntity(false);
			if (!(baseEntity == null))
			{
				global::BasePlayer basePlayer2 = baseEntity.ToPlayer();
				if (!(basePlayer2 == null) && !basePlayer2.isClient && !basePlayer2.IsDead())
				{
					if (basePlayer == null)
					{
						basePlayer = basePlayer2;
					}
					else
					{
						basePlayer2.MarkHostileFor(60f);
					}
				}
			}
		}
		return basePlayer;
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x000D8E48 File Offset: 0x000D7048
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return 1f;
	}

	// Token: 0x0600231A RID: 8986 RVA: 0x000D8E50 File Offset: 0x000D7050
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x0600231B RID: 8987 RVA: 0x000D8E54 File Offset: 0x000D7054
	public Vector3 GetWindAtPos(Vector3 pos)
	{
		float num = pos.y * 6f;
		Vector3 vector = new Vector3(Mathf.Sin(num * 0.017453292f), 0f, Mathf.Cos(num * 0.017453292f));
		return vector.normalized * 1f;
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x000D8EA4 File Offset: 0x000D70A4
	public bool PlayerHasEquipmentItem(global::BasePlayer player, int tokenItemID)
	{
		return this.GetEquipmentItem(player, tokenItemID) != null;
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x000D8EB4 File Offset: 0x000D70B4
	public global::Item GetEquipmentItem(global::BasePlayer player, int tokenItemID)
	{
		return player.inventory.FindItemByItemID(tokenItemID);
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x000D8EC4 File Offset: 0x000D70C4
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		if (base.isServer)
		{
			return base.MaxHealth();
		}
		float num = base.MaxHealth();
		float num2 = 0f;
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::HotAirBalloonArmor hotAirBalloonArmor = baseEntity as global::HotAirBalloonArmor;
			if (hotAirBalloonArmor != null)
			{
				num2 += hotAirBalloonArmor.AdditionalHealth;
			}
		}
		return num + num2;
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x000D8F54 File Offset: 0x000D7154
	public override List<global::ItemAmount> BuildCost()
	{
		List<global::ItemAmount> list = new List<global::ItemAmount>(base.BuildCost());
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::HotAirBalloonEquipment hotAirBalloonEquipment = baseEntity as global::HotAirBalloonEquipment;
			if (hotAirBalloonEquipment != null)
			{
				list.AddRange(hotAirBalloonEquipment.BuildCost());
			}
		}
		return list;
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x000D8FC4 File Offset: 0x000D71C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_ReqEquipItem(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		int tokenItemID = msg.read.Int32();
		global::Item equipmentItem = this.GetEquipmentItem(player, tokenItemID);
		if (equipmentItem == null)
		{
			return;
		}
		global::ItemModHABEquipment component = equipmentItem.info.GetComponent<global::ItemModHABEquipment>();
		if (component == null)
		{
			return;
		}
		if (!component.CanEquipToHAB(this))
		{
			return;
		}
		component.ApplyToHAB(this);
		equipmentItem.UseItem(1);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x000D9030 File Offset: 0x000D7230
	public bool IsValidHomingTarget()
	{
		return ConVar.Server.homingMissileTargetsHab && this.flags.HasFlag(global::BaseEntity.Flags.Reserved2) && this.engineOffTime <= this.engineOffTimeToPreventHomingTarget;
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x000D9070 File Offset: 0x000D7270
	public bool AdminFixUp()
	{
		if (this.IsDead())
		{
			return false;
		}
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		if (fuelSystem != null)
		{
			fuelSystem.FillFuel();
		}
		base.SetHealth(this.MaxHealth());
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::HotAirBalloonEquipment hotAirBalloonEquipment = baseEntity as global::HotAirBalloonEquipment;
			if (hotAirBalloonEquipment != null && !hotAirBalloonEquipment.IsDead())
			{
				using (List<global::BaseEntity>.Enumerator enumerator2 = hotAirBalloonEquipment.children.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						global::BaseEntity baseEntity2 = enumerator2.Current;
						global::Door door = baseEntity2 as global::Door;
						if (door != null && !door.IsDead())
						{
							door.SetHealth(door.MaxHealth());
							door.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
							break;
						}
					}
					break;
				}
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x040011B8 RID: 4536
	public const global::BaseEntity.Flags Flag_HasFuel = global::BaseEntity.Flags.Reserved6;

	// Token: 0x040011B9 RID: 4537
	public const global::BaseEntity.Flags Flag_Grounded = global::BaseEntity.Flags.Reserved7;

	// Token: 0x040011BA RID: 4538
	public const global::BaseEntity.Flags Flag_CanModifyEquipment = global::BaseEntity.Flags.Reserved8;

	// Token: 0x040011BB RID: 4539
	public const global::BaseEntity.Flags Flag_HalfInflated = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040011BC RID: 4540
	public const global::BaseEntity.Flags Flag_FullInflated = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040011BD RID: 4541
	public const global::BaseEntity.Flags Flag_OnlyOwnerEntry = global::BaseEntity.Flags.Locked;

	// Token: 0x040011BE RID: 4542
	public Transform centerOfMass;

	// Token: 0x040011BF RID: 4543
	public Rigidbody myRigidbody;

	// Token: 0x040011C0 RID: 4544
	public Transform buoyancyPoint;

	// Token: 0x040011C1 RID: 4545
	public float liftAmount = 10f;

	// Token: 0x040011C2 RID: 4546
	public Transform windSock;

	// Token: 0x040011C3 RID: 4547
	public Transform[] windFlags;

	// Token: 0x040011C4 RID: 4548
	public GameObject staticBalloonDeflated;

	// Token: 0x040011C5 RID: 4549
	public GameObject staticBalloon;

	// Token: 0x040011C6 RID: 4550
	public GameObject animatedBalloon;

	// Token: 0x040011C7 RID: 4551
	public Animator balloonAnimator;

	// Token: 0x040011C8 RID: 4552
	public Transform groundSample;

	// Token: 0x040011C9 RID: 4553
	public GameObject parentTrigger;

	// Token: 0x040011CA RID: 4554
	[Tooltip("Turning off the engine for this long will prevent homing missiles from locking on")]
	public float engineOffTimeToPreventHomingTarget = 4f;

	// Token: 0x040011CB RID: 4555
	public float inflationLevel;

	// Token: 0x040011CC RID: 4556
	[Header("Fuel")]
	public global::GameObjectRef fuelStoragePrefab;

	// Token: 0x040011CD RID: 4557
	public float fuelPerSec = 0.25f;

	// Token: 0x040011CE RID: 4558
	[Header("Storage")]
	public global::GameObjectRef storageUnitPrefab;

	// Token: 0x040011CF RID: 4559
	public global::EntityRef<global::StorageContainer> storageUnitInstance;

	// Token: 0x040011D0 RID: 4560
	[Header("Damage")]
	public global::DamageRenderer damageRenderer;

	// Token: 0x040011D1 RID: 4561
	public Transform engineHeight;

	// Token: 0x040011D2 RID: 4562
	public GameObject[] crushTriggers;

	// Token: 0x040011D3 RID: 4563
	[Header("Upgrades")]
	public List<global::HotAirBalloon.UpgradeOption> UpgradeOptions;

	// Token: 0x040011D4 RID: 4564
	public global::EntityFuelSystem fuelSystem;

	// Token: 0x040011D5 RID: 4565
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population = 1f;

	// Token: 0x040011D6 RID: 4566
	[ServerVar(Help = "How long before a HAB loses all its health while outside")]
	public static float outsidedecayminutes = 180f;

	// Token: 0x040011D7 RID: 4567
	public float NextUpgradeTime;

	// Token: 0x040011D8 RID: 4568
	public float windForce = 30000f;

	// Token: 0x040011D9 RID: 4569
	public Vector3 currentWindVec = Vector3.zero;

	// Token: 0x040011DA RID: 4570
	public Bounds collapsedBounds;

	// Token: 0x040011DB RID: 4571
	public Bounds raisedBounds;

	// Token: 0x040011DC RID: 4572
	public GameObject[] balloonColliders;

	// Token: 0x040011DD RID: 4573
	private TimeSince engineOffTime;

	// Token: 0x040011DE RID: 4574
	[ServerVar]
	public static float serviceCeiling = 175f;

	// Token: 0x040011DF RID: 4575
	[ServerVar]
	public static float minimumAltitudeTerrain = 25f;

	// Token: 0x040011E0 RID: 4576
	public Vector3 lastFailedDecayPosition = Vector3.zero;

	// Token: 0x040011E1 RID: 4577
	public float currentBuoyancy;

	// Token: 0x040011E2 RID: 4578
	public TimeSince sinceLastBlast;

	// Token: 0x040011E3 RID: 4579
	public float avgTerrainHeight;

	// Token: 0x040011E4 RID: 4580
	public bool grounded;

	// Token: 0x040011E5 RID: 4581
	public float spawnTime = -1f;

	// Token: 0x040011E6 RID: 4582
	public float safeAreaRadius;

	// Token: 0x040011E7 RID: 4583
	public Vector3 safeAreaOrigin;

	// Token: 0x02000200 RID: 512
	[Serializable]
	public struct UpgradeOption
	{
		// Token: 0x040011E8 RID: 4584
		public global::ItemDefinition TokenItem;

		// Token: 0x040011E9 RID: 4585
		public Translate.Phrase Title;

		// Token: 0x040011EA RID: 4586
		public Translate.Phrase Description;

		// Token: 0x040011EB RID: 4587
		public Sprite Icon;

		// Token: 0x040011EC RID: 4588
		public int order;
	}
}
