using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000261 RID: 609
public class PatrolHelicopter : global::BaseCombatEntity, global::SeekerTarget.ISeekerTargetOwner
{
	// Token: 0x060027D4 RID: 10196 RVA: 0x000FB89C File Offset: 0x000F9A9C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PatrolHelicopter.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060027D5 RID: 10197 RVA: 0x000FB8DC File Offset: 0x000F9ADC
	// (set) Token: 0x060027D6 RID: 10198 RVA: 0x000FB8E4 File Offset: 0x000F9AE4
	[global::Sync(Autosave = true)]
	public NetworkableId FleeMarkerId
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_FleeMarkerId;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<NetworkableId>(this.__sync_FleeMarkerId, value))
			{
				return;
			}
			this.__sync_FleeMarkerId = value;
			byte nameID = this.__GetWeaverID("FleeMarkerId");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x000FB928 File Offset: 0x000F9B28
	public override float AntiHackVelocity()
	{
		return 100f;
	}

	// Token: 0x060027D8 RID: 10200 RVA: 0x000FB930 File Offset: 0x000F9B30
	public override void InitShared()
	{
		base.InitShared();
		this.InitalizeWeakspots();
		global::PatrolHelicopter.Instance = this;
	}

	// Token: 0x060027D9 RID: 10201 RVA: 0x000FB944 File Offset: 0x000F9B44
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.helicopter != null)
		{
			this.spotlightTarget = info.msg.helicopter.spotlightVec;
		}
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x000FB970 File Offset: 0x000F9B70
	public void RadarLock(global::SeekingServerProjectile incoming)
	{
		if (base.IsInvoking(new Action(this.CancelRadar)))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		base.Invoke(new Action(this.CancelRadar), 5f);
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x000FB9AC File Offset: 0x000F9BAC
	public void CancelRadar()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x000FB9BC File Offset: 0x000F9BBC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.helicopter = Facepunch.Pool.Get<Helicopter>();
		info.msg.helicopter.tiltRot = this.rotorPivot.transform.localRotation.eulerAngles;
		info.msg.helicopter.spotlightVec = this.spotlightTarget;
		info.msg.helicopter.weakspothealths = Facepunch.Pool.Get<List<float>>();
		for (int i = 0; i < this.weakspots.Length; i++)
		{
			info.msg.helicopter.weakspothealths.Add(this.weakspots[i].health);
		}
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x000FBA68 File Offset: 0x000F9C68
	public override void ServerInit()
	{
		base.ServerInit();
		this.myAI = base.GetComponent<global::PatrolHelicopterAI>();
		if (!this.myAI.hasInterestZone)
		{
			this.myAI.SetInitialDestination(Vector3.zero, 1.25f);
			this.myAI.targetThrottleSpeed = 1f;
			this.myAI.ExitCurrentState();
			this.myAI.State_Patrol_Enter();
		}
		this.CreateMapMarker();
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x000FBAE0 File Offset: 0x000F9CE0
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		}
		if (this.fleeMapMarkerInstance != null)
		{
			this.DestroyFleeMarker();
		}
		global::PatrolHelicopter.Instance = null;
		base.DestroyShared();
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x000FBB14 File Offset: 0x000F9D14
	public void CreateMapMarker()
	{
		if (this.mapMarkerInstance)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mapMarkerEntityPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		baseEntity.SetParent(this, false, false);
		baseEntity.Spawn();
		this.mapMarkerInstance = baseEntity;
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x000FBB74 File Offset: 0x000F9D74
	public bool HasFleeMarker()
	{
		return this.fleeMapMarkerInstance != null && this.fleeMapMarkerInstance.IsValid();
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x000FBB94 File Offset: 0x000F9D94
	public void CreateFleeMarker(Vector3 fleePosition)
	{
		if (this.fleeMapMarkerInstance)
		{
			this.fleeMapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fleeMapMarkerEntityPrefab.resourcePath, fleePosition, Quaternion.identity, true);
		baseEntity.Spawn();
		this.fleeMapMarkerInstance = baseEntity;
		this.FleeMarkerId = this.fleeMapMarkerInstance.net.ID;
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x000FBBFC File Offset: 0x000F9DFC
	public void DestroyFleeMarker()
	{
		if (!this.HasFleeMarker())
		{
			return;
		}
		this.fleeMapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		this.fleeMapMarkerInstance = null;
		this.FleeMarkerId = default(NetworkableId);
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x000FBC34 File Offset: 0x000F9E34
	public override void OnPositionalNetworkUpdate()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.OnPositionalNetworkUpdate();
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x000FBC44 File Offset: 0x000F9E44
	public void CreateExplosionMarker(float durationMinutes)
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.debrisFieldMarker.resourcePath, base.transform.position, Quaternion.identity, true);
		baseEntity.Spawn();
		baseEntity.SendMessage("SetDuration", durationMinutes, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x000FBC84 File Offset: 0x000F9E84
	public override void OnDied(global::HitInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		this.CreateExplosionMarker(10f);
		global::Effect.server.Run(this.explosionEffect.resourcePath, base.transform.position, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		Vector3 vector = this.myAI.GetLastMoveDir() * this.myAI.GetMoveSpeed() * 0.75f;
		GameObject gibSource = this.servergibs.Get().GetComponent<global::ServerGib>()._gibSource;
		List<global::ServerGib> list = global::ServerGib.CreateGibs(this.servergibs.resourcePath, base.gameObject, gibSource, vector, 3f);
		if (info.damageTypes.GetMajorityDamageType() != Rust.DamageType.Decay)
		{
			for (int i = 0; i < 12 - this.maxCratesToSpawn; i++)
			{
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireBall.resourcePath, base.transform.position, base.transform.rotation, true);
				if (baseEntity)
				{
					float minInclusive = 3f;
					float maxInclusive = 10f;
					Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
					baseEntity.transform.position = base.transform.position + new Vector3(0f, 1.5f, 0f) + onUnitSphere * UnityEngine.Random.Range(-4f, 4f);
					Collider component = baseEntity.GetComponent<Collider>();
					baseEntity.Spawn();
					baseEntity.SetVelocity(vector + onUnitSphere * UnityEngine.Random.Range(minInclusive, maxInclusive));
					foreach (global::ServerGib serverGib in list)
					{
						UnityEngine.Physics.IgnoreCollision(component, serverGib.GetCollider(), true);
					}
				}
			}
		}
		for (int j = 0; j < this.maxCratesToSpawn; j++)
		{
			Vector3 onUnitSphere2 = UnityEngine.Random.onUnitSphere;
			Vector3 pos = base.transform.position + new Vector3(0f, 1.5f, 0f) + onUnitSphere2 * UnityEngine.Random.Range(2f, 3f);
			global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(this.crateToDrop.resourcePath, pos, Quaternion.LookRotation(onUnitSphere2), true);
			baseEntity2.Spawn();
			global::LootContainer lootContainer = baseEntity2 as global::LootContainer;
			if (lootContainer)
			{
				lootContainer.Invoke(new Action(lootContainer.RemoveMe), 1800f);
			}
			Collider component2 = baseEntity2.GetComponent<Collider>();
			Rigidbody rigidbody = baseEntity2.gameObject.AddComponent<Rigidbody>();
			rigidbody.useGravity = true;
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			rigidbody.mass = 2f;
			rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
			rigidbody.velocity = vector + onUnitSphere2 * UnityEngine.Random.Range(1f, 3f);
			rigidbody.angularVelocity = Vector3Ex.Range(-1.75f, 1.75f);
			rigidbody.drag = 0.5f * (rigidbody.mass / 5f);
			rigidbody.angularDrag = 0.2f * (rigidbody.mass / 5f);
			global::FireBall fireBall = global::GameManager.server.CreateEntity(this.fireBall.resourcePath, default(Vector3), default(Quaternion), true) as global::FireBall;
			if (fireBall)
			{
				fireBall.SetParent(baseEntity2, false, false);
				fireBall.Spawn();
				fireBall.GetComponent<Rigidbody>().isKinematic = true;
				fireBall.GetComponent<Collider>().enabled = false;
			}
			baseEntity2.SendMessage("SetLockingEnt", fireBall.gameObject, SendMessageOptions.DontRequireReceiver);
			foreach (global::ServerGib serverGib2 in list)
			{
				UnityEngine.Physics.IgnoreCollision(component2, serverGib2.GetCollider(), true);
			}
			Interface.CallHook("OnCrateSpawned", this, baseEntity2);
		}
		base.OnDied(info);
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x000FC098 File Offset: 0x000FA298
	public bool IsValidHomingTarget()
	{
		object obj = Interface.CallHook("CanBeHomingTargeted", this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x000FC0C4 File Offset: 0x000FA2C4
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == "RadarLock" && !base.IsInvoking(new Action(this.DoFlare)))
		{
			base.Invoke(new Action(this.DoFlare), UnityEngine.Random.Range(0.5f, 1f));
		}
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x000FC11C File Offset: 0x000FA31C
	public void DoFlare()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		base.Invoke(new Action(this.ClearFlares), this.flareDuration);
	}

	// Token: 0x060027E9 RID: 10217 RVA: 0x000FC148 File Offset: 0x000FA348
	public void ClearFlares()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
	}

	// Token: 0x060027EA RID: 10218 RVA: 0x000FC160 File Offset: 0x000FA360
	public void Update()
	{
		if (base.isServer && UnityEngine.Time.realtimeSinceStartup - this.lastNetworkUpdate >= 0.25f)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.lastNetworkUpdate = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x060027EB RID: 10219 RVA: 0x000FC190 File Offset: 0x000FA390
	public void InitalizeWeakspots()
	{
		global::PatrolHelicopter.weakspot[] array = this.weakspots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].body = this;
		}
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x000FC1BC File Offset: 0x000FA3BC
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isServer)
		{
			this.myAI.WasAttacked(info);
		}
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x000FC1DC File Offset: 0x000FA3DC
	public override void Hurt(global::HitInfo info)
	{
		if (Interface.CallHook("OnPatrolHelicopterTakeDamage", this, info) != null)
		{
			return;
		}
		bool flag = false;
		if (info.damageTypes.Total() >= base.health)
		{
			if (Interface.CallHook("OnPatrolHelicopterKill", this, info) != null)
			{
				return;
			}
			base.health = 10000f;
			this.myAI.CriticalDamage();
			flag = true;
		}
		base.Hurt(info);
		if (!flag)
		{
			this.myAI.OtherDamaged(info);
			foreach (global::PatrolHelicopter.weakspot weakspot in this.weakspots)
			{
				foreach (string str in weakspot.bonenames)
				{
					if (info.HitBone == global::StringPool.Get(str))
					{
						weakspot.Hurt(info.damageTypes.Total(), info);
						this.myAI.WeakspotDamaged(weakspot, info);
					}
				}
			}
		}
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x000FC2B8 File Offset: 0x000FA4B8
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: FleeMarkerId for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_FleeMarkerId);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x000FC310 File Offset: 0x000FA510
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				NetworkableId _sync_FleeMarkerId = this.__sync_FleeMarkerId;
				NetworkableId _sync_FleeMarkerId2 = reader.EntityID();
				this.__sync_FleeMarkerId = _sync_FleeMarkerId2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x000FC360 File Offset: 0x000FA560
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "FleeMarkerId")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x000FC378 File Offset: 0x000FA578
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x000FC38C File Offset: 0x000FA58C
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x000FC3A0 File Offset: 0x000FA5A0
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x000FC44C File Offset: 0x000FA64C
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x000FC4B4 File Offset: 0x000FA6B4
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_FleeMarkerId = default(NetworkableId);
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x000FC4C8 File Offset: 0x000FA6C8
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x040015AC RID: 5548
	public GameObject rotorPivot;

	// Token: 0x040015AD RID: 5549
	public GameObject mainRotor;

	// Token: 0x040015AE RID: 5550
	public GameObject mainRotor_blades;

	// Token: 0x040015AF RID: 5551
	public GameObject mainRotor_blur;

	// Token: 0x040015B0 RID: 5552
	public GameObject tailRotor;

	// Token: 0x040015B1 RID: 5553
	public GameObject tailRotor_blades;

	// Token: 0x040015B2 RID: 5554
	public GameObject tailRotor_blur;

	// Token: 0x040015B3 RID: 5555
	public GameObject rocket_tube_left;

	// Token: 0x040015B4 RID: 5556
	public GameObject rocket_tube_right;

	// Token: 0x040015B5 RID: 5557
	public GameObject left_gun_yaw;

	// Token: 0x040015B6 RID: 5558
	public GameObject left_gun_pitch;

	// Token: 0x040015B7 RID: 5559
	public GameObject left_gun_muzzle;

	// Token: 0x040015B8 RID: 5560
	public GameObject right_gun_yaw;

	// Token: 0x040015B9 RID: 5561
	public GameObject right_gun_pitch;

	// Token: 0x040015BA RID: 5562
	public GameObject right_gun_muzzle;

	// Token: 0x040015BB RID: 5563
	public GameObject spotlight_rotation;

	// Token: 0x040015BC RID: 5564
	public global::GameObjectRef rocket_fire_effect;

	// Token: 0x040015BD RID: 5565
	public global::GameObjectRef gun_fire_effect;

	// Token: 0x040015BE RID: 5566
	public global::GameObjectRef bulletEffect;

	// Token: 0x040015BF RID: 5567
	public global::GameObjectRef explosionEffect;

	// Token: 0x040015C0 RID: 5568
	public global::GameObjectRef fireBall;

	// Token: 0x040015C1 RID: 5569
	public global::GameObjectRef crateToDrop;

	// Token: 0x040015C2 RID: 5570
	public int maxCratesToSpawn = 4;

	// Token: 0x040015C3 RID: 5571
	public float bulletSpeed = 250f;

	// Token: 0x040015C4 RID: 5572
	public float bulletDamage = 20f;

	// Token: 0x040015C5 RID: 5573
	public global::GameObjectRef servergibs;

	// Token: 0x040015C6 RID: 5574
	public global::GameObjectRef debrisFieldMarker;

	// Token: 0x040015C7 RID: 5575
	public float flareDuration = 5f;

	// Token: 0x040015C8 RID: 5576
	public global::SoundDefinition rotorWashSoundDef;

	// Token: 0x040015C9 RID: 5577
	private global::Sound _rotorWashSound;

	// Token: 0x040015CA RID: 5578
	public global::SoundDefinition flightEngineSoundDef;

	// Token: 0x040015CB RID: 5579
	public global::SoundDefinition flightThwopsSoundDef;

	// Token: 0x040015CC RID: 5580
	private global::Sound flightEngineSound;

	// Token: 0x040015CD RID: 5581
	private global::Sound flightThwopsSound;

	// Token: 0x040015CE RID: 5582
	public global::SoundModulation.Modulator flightEngineGainMod;

	// Token: 0x040015CF RID: 5583
	public global::SoundModulation.Modulator flightThwopsGainMod;

	// Token: 0x040015D0 RID: 5584
	public float rotorGainModSmoothing = 0.25f;

	// Token: 0x040015D1 RID: 5585
	public float engineGainMin = 0.5f;

	// Token: 0x040015D2 RID: 5586
	public float engineGainMax = 1f;

	// Token: 0x040015D3 RID: 5587
	public float thwopGainMin = 0.5f;

	// Token: 0x040015D4 RID: 5588
	public float thwopGainMax = 1f;

	// Token: 0x040015D5 RID: 5589
	public float spotlightJitterAmount = 5f;

	// Token: 0x040015D6 RID: 5590
	public float spotlightJitterSpeed = 5f;

	// Token: 0x040015D7 RID: 5591
	public GameObject[] nightLights;

	// Token: 0x040015D8 RID: 5592
	public Vector3 spotlightTarget;

	// Token: 0x040015D9 RID: 5593
	public float engineSpeed = 1f;

	// Token: 0x040015DA RID: 5594
	public float targetEngineSpeed = 1f;

	// Token: 0x040015DB RID: 5595
	public float blur_rotationScale = 0.05f;

	// Token: 0x040015DC RID: 5596
	public ParticleSystem[] _rotorWashParticles;

	// Token: 0x040015DD RID: 5597
	public global::PatrolHelicopterAI myAI;

	// Token: 0x040015DE RID: 5598
	public global::GameObjectRef mapMarkerEntityPrefab;

	// Token: 0x040015DF RID: 5599
	public global::GameObjectRef fleeMapMarkerEntityPrefab;

	// Token: 0x040015E0 RID: 5600
	public static global::PatrolHelicopter Instance;

	// Token: 0x040015E1 RID: 5601
	public static global::BaseEntity ClientFleeMapMarker;

	// Token: 0x040015E3 RID: 5603
	public float lastNetworkUpdate = float.NegativeInfinity;

	// Token: 0x040015E4 RID: 5604
	private const float networkUpdateRate = 0.25f;

	// Token: 0x040015E5 RID: 5605
	private global::BaseEntity mapMarkerInstance;

	// Token: 0x040015E6 RID: 5606
	private global::BaseEntity fleeMapMarkerInstance;

	// Token: 0x040015E7 RID: 5607
	public global::PatrolHelicopter.weakspot[] weakspots;

	// Token: 0x040015E8 RID: 5608
	private NetworkableId __sync_FleeMarkerId;

	// Token: 0x02000262 RID: 610
	[Serializable]
	public class weakspot
	{
		// Token: 0x060027F8 RID: 10232 RVA: 0x000FC58C File Offset: 0x000FA78C
		public float HealthFraction()
		{
			return this.health / this.maxHealth;
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000FC59C File Offset: 0x000FA79C
		public void Hurt(float amount, global::HitInfo info)
		{
			if (this.isDestroyed)
			{
				return;
			}
			this.health -= amount;
			global::Effect.server.Run(this.damagedParticles.resourcePath, this.body, global::StringPool.Get(this.bonenames[UnityEngine.Random.Range(0, this.bonenames.Length)]), Vector3.zero, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
			if (this.health <= 0f)
			{
				this.health = 0f;
				this.WeakspotDestroyed();
			}
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000FC620 File Offset: 0x000FA820
		public void Heal(float amount)
		{
			this.health += amount;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x000FC630 File Offset: 0x000FA830
		public void WeakspotDestroyed()
		{
			this.isDestroyed = true;
			global::Effect.server.Run(this.destroyedParticles.resourcePath, this.body, global::StringPool.Get(this.bonenames[UnityEngine.Random.Range(0, this.bonenames.Length)]), Vector3.zero, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
			this.body.Hurt(this.body.MaxHealth() * this.healthFractionOnDestroyed, Rust.DamageType.Generic, null, false);
		}

		// Token: 0x040015E9 RID: 5609
		[NonSerialized]
		public global::PatrolHelicopter body;

		// Token: 0x040015EA RID: 5610
		public string[] bonenames;

		// Token: 0x040015EB RID: 5611
		public float maxHealth;

		// Token: 0x040015EC RID: 5612
		public float health;

		// Token: 0x040015ED RID: 5613
		public float healthFractionOnDestroyed = 0.5f;

		// Token: 0x040015EE RID: 5614
		public global::GameObjectRef destroyedParticles;

		// Token: 0x040015EF RID: 5615
		public global::GameObjectRef damagedParticles;

		// Token: 0x040015F0 RID: 5616
		public GameObject damagedEffect;

		// Token: 0x040015F1 RID: 5617
		public GameObject destroyedEffect;

		// Token: 0x040015F2 RID: 5618
		public List<global::BasePlayer> attackers;

		// Token: 0x040015F3 RID: 5619
		private bool isDestroyed;
	}
}
