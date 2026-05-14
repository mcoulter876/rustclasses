using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x020002EF RID: 751
[ExecuteInEditMode]
public class TreeEntity : global::ResourceEntity, IPrefabPreProcess
{
	// Token: 0x060030A0 RID: 12448 RVA: 0x00136460 File Offset: 0x00134660
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TreeEntity.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x001364A0 File Offset: 0x001346A0
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x001364A8 File Offset: 0x001346A8
	public override float AntiHackPadding()
	{
		return 1f;
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x001364B0 File Offset: 0x001346B0
	public override void OnAttacked(global::HitInfo info)
	{
		bool canGather = info.CanGather;
		float num = UnityEngine.Time.time - this.lastHitTime;
		this.lastHitTime = UnityEngine.Time.time;
		this.DoBirds();
		if (!this.hasBonusGame || !canGather || info.Initiator == null || (this.BonusActive() && !this.DidHitMarker(info)))
		{
			base.OnAttacked(info);
			return;
		}
		if (this.xMarker != null && !info.DidGather && info.gatherScale > 0f)
		{
			this.xMarker.ClientRPC<int>(null, "MarkerHit", this.currentBonusLevel);
			this.currentBonusLevel++;
			info.gatherScale = 1f + Mathf.Clamp((float)this.currentBonusLevel * 0.125f, 0f, 1f);
		}
		Vector3 vector = (this.xMarker != null) ? this.xMarker.transform.position : info.HitPositionWorld;
		this.CleanupMarker();
		global::TreeMarkerData treeMarkerData = global::PrefabAttribute.server.Find<global::TreeMarkerData>(this.prefabID);
		if (treeMarkerData != null)
		{
			Vector3 direction;
			Vector3 vector2 = treeMarkerData.GetNearbyPoint(base.transform.InverseTransformPoint(vector), ref this.lastHitMarkerIndex, out direction);
			vector2 = base.transform.TransformPoint(vector2);
			Quaternion rot = UnityEngine.QuaternionEx.LookRotationNormal(base.transform.TransformDirection(direction), default(Vector3));
			this.xMarker = global::GameManager.server.CreateEntity("assets/content/nature/treesprefabs/trees/effects/tree_marking_nospherecast.prefab", vector2, rot, true);
		}
		else
		{
			Vector3 vector3 = Vector3Ex.Direction2D(base.transform.position, vector);
			Vector3 a = Vector3.Cross(vector3, Vector3.up);
			float d = this.lastDirection;
			float t = UnityEngine.Random.Range(0.5f, 0.5f);
			Vector3 vector4 = Vector3.Lerp(-vector3, a * d, t);
			Vector3 vector5 = base.transform.InverseTransformDirection(vector4.normalized) * 2.5f;
			vector5 = base.transform.InverseTransformPoint(this.serverCollider.ClosestPoint(base.transform.TransformPoint(vector5)));
			Vector3 aimFrom = base.transform.TransformPoint(vector5);
			Vector3 vector6 = base.transform.InverseTransformPoint(info.HitPositionWorld);
			vector5.y = vector6.y;
			Vector3 vector7 = base.transform.InverseTransformPoint(info.Initiator.CenterPoint());
			float min = Mathf.Max(0.75f, vector7.y);
			float max = vector7.y + 0.5f;
			vector5.y = Mathf.Clamp(vector5.y + UnityEngine.Random.Range(0.1f, 0.2f) * ((UnityEngine.Random.Range(0, 2) == 0) ? -1f : 1f), min, max);
			Vector3 vector8 = Vector3Ex.Direction2D(base.transform.position, aimFrom);
			Vector3 a2 = vector8;
			vector8 = base.transform.InverseTransformDirection(vector8);
			Quaternion rot2 = UnityEngine.QuaternionEx.LookRotationNormal(-vector8, Vector3.zero);
			vector5 = base.transform.TransformPoint(vector5);
			rot2 = UnityEngine.QuaternionEx.LookRotationNormal(-a2, Vector3.zero);
			vector5 = this.serverCollider.ClosestPoint(vector5);
			Line line = new Line(this.serverCollider.transform.TransformPoint(new Vector3(0f, 10f, 0f)), this.serverCollider.transform.TransformPoint(new Vector3(0f, -10f, 0f)));
			rot2 = UnityEngine.QuaternionEx.LookRotationNormal(-Vector3Ex.Direction(line.ClosestPoint(vector5), vector5), default(Vector3));
			this.xMarker = global::GameManager.server.CreateEntity("assets/content/nature/treesprefabs/trees/effects/tree_marking.prefab", vector5, rot2, true);
		}
		this.xMarker.Spawn();
		if (num > 5f)
		{
			this.StartBonusGame();
		}
		base.OnAttacked(info);
		if (this.health > 0f)
		{
			this.lastAttackDamage = info.damageTypes.Total();
			int num2 = Mathf.CeilToInt(this.health / this.lastAttackDamage);
			if (num2 < 2)
			{
				base.ClientRPC<int>(null, "CrackSound", 1);
				return;
			}
			if (num2 < 5)
			{
				base.ClientRPC<int>(null, "CrackSound", 0);
			}
		}
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x001368D8 File Offset: 0x00134AD8
	public override void ServerInit()
	{
		if (this.serverCollider == null)
		{
			this.serverCollider = (this.clientCollider ?? base.GetComponentInChildren<Collider>());
		}
		base.ServerInit();
		this.lastDirection = (float)((UnityEngine.Random.Range(0, 2) == 0) ? -1 : 1);
		this.TryAddTreeAddition();
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x0013692C File Offset: 0x00134B2C
	public override void ServerInitPostNetworkGroupAssign()
	{
		base.ServerInitPostNetworkGroupAssign();
		global::TreeManager.OnTreeSpawned(this);
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x0013693C File Offset: 0x00134B3C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		this.CleanupMarker();
		this.TryKillTreeAddition();
		global::TreeManager.OnTreeDestroyed(this);
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x00136958 File Offset: 0x00134B58
	public bool DidHitMarker(global::HitInfo info)
	{
		if (this.xMarker == null)
		{
			return false;
		}
		object obj = Interface.CallHook("OnTreeMarkerHit", this, info);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (global::PrefabAttribute.server.Find<global::TreeMarkerData>(this.prefabID) != null)
		{
			Bounds bounds = new Bounds(this.xMarker.transform.position, Vector3.one * 0.2f);
			if (bounds.Contains(info.HitPositionWorld))
			{
				return true;
			}
		}
		else
		{
			Vector3 lhs = Vector3Ex.Direction2D(base.transform.position, this.xMarker.transform.position);
			Vector3 attackNormal = info.attackNormal;
			float num = Vector3.Dot(lhs, attackNormal);
			float num2 = Vector3.Distance(this.xMarker.transform.position, info.HitPositionWorld);
			if (num >= 0.3f && num2 <= 0.2f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x00136A3C File Offset: 0x00134C3C
	public float GetLastHitTime()
	{
		return this.lastHitTime;
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x00136A44 File Offset: 0x00134C44
	public void StartBonusGame()
	{
		if (base.IsInvoking(new Action(this.StopBonusGame)))
		{
			base.CancelInvoke(new Action(this.StopBonusGame));
		}
		base.Invoke(new Action(this.StopBonusGame), 60f);
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x00136A84 File Offset: 0x00134C84
	public void StopBonusGame()
	{
		this.CleanupMarker();
		this.lastHitTime = 0f;
		this.currentBonusLevel = 0;
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x00136AA0 File Offset: 0x00134CA0
	public bool BonusActive()
	{
		return this.xMarker != null;
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x00136AB0 File Offset: 0x00134CB0
	private void DoBirds()
	{
		if (base.isClient)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup < this.nextBirdTime)
		{
			return;
		}
		if (this.bounds.extents.y < 6f)
		{
			return;
		}
		uint num = (uint)this.net.ID.Value + this.birdCycleIndex;
		if (SeedRandom.Range(ref num, 0, 2) == 0)
		{
			global::Effect.server.Run("assets/prefabs/npc/birds/birdemission.prefab", base.transform.position + Vector3.up * UnityEngine.Random.Range(this.bounds.extents.y * 0.65f, this.bounds.extents.y * 0.9f), Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		this.birdCycleIndex += 1U;
		this.nextBirdTime = UnityEngine.Time.realtimeSinceStartup + 90f;
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x00136B94 File Offset: 0x00134D94
	public void CleanupMarker()
	{
		if (this.xMarker)
		{
			this.xMarker.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		this.xMarker = null;
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x00136BB8 File Offset: 0x00134DB8
	public override void OnDied(global::HitInfo info)
	{
		if (this.isKilled)
		{
			return;
		}
		this.isKilled = true;
		this.CleanupMarker();
		if (base.isServer)
		{
			global::StabilityEntity.updateSurroundingsQueue.Add(this.WorldSpaceBounds().ToBounds());
			this.TryKillTreeAddition();
		}
		if (this.fallOnDied)
		{
			Collider collider = this.serverCollider;
			if (collider)
			{
				collider.enabled = false;
			}
			Vector3 vector = info.attackNormal;
			if (vector == Vector3.zero)
			{
				vector = Vector3Ex.Direction2D(base.transform.position, info.PointStart);
			}
			using (PooledList<global::TimedExplosive> pooledList = Facepunch.Pool.Get<PooledList<global::TimedExplosive>>())
			{
				foreach (global::BaseEntity baseEntity in this.children)
				{
					global::TimedExplosive timedExplosive = baseEntity as global::TimedExplosive;
					if (timedExplosive != null)
					{
						pooledList.Add(timedExplosive);
					}
				}
				foreach (global::TimedExplosive timedExplosive2 in pooledList)
				{
					timedExplosive2.UnStick();
				}
				this.OnFallServer();
				base.ClientRPC(global::RpcTarget.NetworkGroup("TreeFall"), vector);
				base.Invoke(new Action(this.DelayedKill), this.fallDuration + 1f);
				return;
			}
		}
		this.DelayedKill();
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x00136D34 File Offset: 0x00134F34
	protected virtual void OnFallServer()
	{
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x00136D38 File Offset: 0x00134F38
	public void DelayedKill()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x00136D44 File Offset: 0x00134F44
	private void TryAddTreeAddition()
	{
		if (!this.spawnTreeAddition || !this.treeAdditionPrefab.isValid)
		{
			return;
		}
		if (UnityEngine.Random.value > this.treeAdditionSpawnChance)
		{
			return;
		}
		if (this.treeAdditionRef != null)
		{
			return;
		}
		this.treeAdditionRef = global::GameManager.server.CreateEntity(this.treeAdditionPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		this.treeAdditionRef.transform.position = base.transform.TransformPoint(this.treeAdditionSpawnPosition);
		this.treeAdditionRef.transform.rotation = base.transform.rotation * Quaternion.Euler(this.treeAdditionSpawnRotation);
		if (this.treeAdditionRef.GetComponent<global::Poolable>() != null)
		{
			this.treeAdditionRef.gameObject.AwakeFromInstantiate();
		}
		this.treeAdditionRef.Spawn();
		this.treeAdditionRef.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x00136E30 File Offset: 0x00135030
	private void TryKillTreeAddition()
	{
		if (this.spawnTreeAddition && this.treeAdditionRef != null)
		{
			global::BaseCombatEntity baseCombatEntity = this.treeAdditionRef as global::BaseCombatEntity;
			if (baseCombatEntity != null)
			{
				baseCombatEntity.Die(null);
			}
			else
			{
				this.treeAdditionRef.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
			this.treeAdditionRef = null;
		}
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x00136E80 File Offset: 0x00135080
	public global::BaseEntity GetBonusGame()
	{
		return this.xMarker;
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x060030B4 RID: 12468 RVA: 0x00136E88 File Offset: 0x00135088
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x00136E8C File Offset: 0x0013508C
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (serverside)
		{
			this.globalBroadcast = ConVar.Tree.global_broadcast;
		}
	}

	// Token: 0x04001C0B RID: 7179
	[Header("Falling")]
	public bool fallOnDied = true;

	// Token: 0x04001C0C RID: 7180
	public float fallDuration = 1.5f;

	// Token: 0x04001C0D RID: 7181
	public global::GameObjectRef fallStartSound;

	// Token: 0x04001C0E RID: 7182
	public global::GameObjectRef fallImpactSound;

	// Token: 0x04001C0F RID: 7183
	public global::GameObjectRef fallImpactParticles;

	// Token: 0x04001C10 RID: 7184
	public global::SoundDefinition fallLeavesLoopDef;

	// Token: 0x04001C11 RID: 7185
	[NonSerialized]
	public bool[] usedHeights = new bool[20];

	// Token: 0x04001C12 RID: 7186
	public bool impactSoundPlayed;

	// Token: 0x04001C13 RID: 7187
	private float treeDistanceUponFalling;

	// Token: 0x04001C14 RID: 7188
	public global::GameObjectRef prefab;

	// Token: 0x04001C15 RID: 7189
	public bool hasBonusGame = true;

	// Token: 0x04001C16 RID: 7190
	public global::GameObjectRef bonusHitEffect;

	// Token: 0x04001C17 RID: 7191
	public global::GameObjectRef bonusHitSound;

	// Token: 0x04001C18 RID: 7192
	public Collider serverCollider;

	// Token: 0x04001C19 RID: 7193
	public Collider clientCollider;

	// Token: 0x04001C1A RID: 7194
	public global::SoundDefinition smallCrackSoundDef;

	// Token: 0x04001C1B RID: 7195
	public global::SoundDefinition medCrackSoundDef;

	// Token: 0x04001C1C RID: 7196
	private float lastAttackDamage;

	// Token: 0x04001C1D RID: 7197
	[Header("Tree Addition Settings")]
	public bool spawnTreeAddition;

	// Token: 0x04001C1E RID: 7198
	public global::GameObjectRef treeAdditionPrefab;

	// Token: 0x04001C1F RID: 7199
	public float treeAdditionSpawnChance = 0.1f;

	// Token: 0x04001C20 RID: 7200
	public Vector3 treeAdditionSpawnPosition;

	// Token: 0x04001C21 RID: 7201
	public Vector3 treeAdditionSpawnRotation;

	// Token: 0x04001C22 RID: 7202
	private global::BaseEntity treeAdditionRef;

	// Token: 0x04001C23 RID: 7203
	[NonSerialized]
	public global::BaseEntity xMarker;

	// Token: 0x04001C24 RID: 7204
	private int currentBonusLevel;

	// Token: 0x04001C25 RID: 7205
	private float lastDirection = -1f;

	// Token: 0x04001C26 RID: 7206
	private float lastHitTime;

	// Token: 0x04001C27 RID: 7207
	private int lastHitMarkerIndex = -1;

	// Token: 0x04001C28 RID: 7208
	private float nextBirdTime;

	// Token: 0x04001C29 RID: 7209
	private uint birdCycleIndex;
}
