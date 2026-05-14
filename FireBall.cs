using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x0200084D RID: 2125
public class FireBall : global::BaseEntity, global::ISplashable
{
	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x0600494E RID: 18766 RVA: 0x001ACF8C File Offset: 0x001AB18C
	private bool IsStationary
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x001ACF9C File Offset: 0x001AB19C
	public void SetDelayedVelocity(Vector3 delayed)
	{
		if (this.delayedVelocity != Vector3.zero)
		{
			return;
		}
		this.delayedVelocity = delayed;
		base.Invoke(new Action(this.ApplyDelayedVelocity), 0.1f);
	}

	// Token: 0x06004950 RID: 18768 RVA: 0x001ACFD0 File Offset: 0x001AB1D0
	private void ApplyDelayedVelocity()
	{
		this.SetVelocity(this.delayedVelocity);
		this.delayedVelocity = Vector3.zero;
	}

	// Token: 0x06004951 RID: 18769 RVA: 0x001ACFEC File Offset: 0x001AB1EC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.Think), UnityEngine.Random.Range(0f, 1f), this.tickRate);
		float num = UnityEngine.Random.Range(this.lifeTimeMin, this.lifeTimeMax);
		float num2 = num * UnityEngine.Random.Range(0.9f, 1.1f);
		base.Invoke(new Action(this.Extinguish), num2);
		base.Invoke(new Action(this.TryToSpread), num * UnityEngine.Random.Range(0.3f, 0.5f));
		this.deathTime = Time.realtimeSinceStartup + num2;
		this.spawnTime = Time.realtimeSinceStartup;
		base.transform.rotation = Quaternion.identity;
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
	}

	// Token: 0x06004952 RID: 18770 RVA: 0x001AD0B4 File Offset: 0x001AB2B4
	public float GetDeathTime()
	{
		return this.deathTime;
	}

	// Token: 0x06004953 RID: 18771 RVA: 0x001AD0BC File Offset: 0x001AB2BC
	public void AddLife(float amountToAdd)
	{
		float time = Mathf.Clamp(this.GetDeathTime() + amountToAdd, 0f, this.MaxLifeTime());
		base.Invoke(new Action(this.Extinguish), time);
		this.deathTime = time;
	}

	// Token: 0x06004954 RID: 18772 RVA: 0x001AD0FC File Offset: 0x001AB2FC
	public float MaxLifeTime()
	{
		return this.lifeTimeMax * 2.5f;
	}

	// Token: 0x06004955 RID: 18773 RVA: 0x001AD10C File Offset: 0x001AB30C
	public float TimeLeft()
	{
		float num = this.deathTime - Time.realtimeSinceStartup;
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	// Token: 0x06004956 RID: 18774 RVA: 0x001AD138 File Offset: 0x001AB338
	public void TryToSpread()
	{
		float num = 0.9f - this.generation * 0.1f;
		if (UnityEngine.Random.Range(0f, 1f) >= num)
		{
			return;
		}
		if (this.spreadSubEntity.isValid)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.spreadSubEntity.resourcePath, default(Vector3), default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.transform.position = base.transform.position + Vector3.up * 0.25f;
				baseEntity.Spawn();
				Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(45f, Vector3.up, true);
				baseEntity.creatorEntity = ((this.creatorEntity == null) ? baseEntity : this.creatorEntity);
				Interface.CallHook("OnFireBallSpread", this, baseEntity);
				baseEntity.SetVelocity(modifiedAimConeDirection * UnityEngine.Random.Range(5f, 8f));
				baseEntity.SendMessage("SetGeneration", this.generation + 1f);
			}
		}
	}

	// Token: 0x06004957 RID: 18775 RVA: 0x001AD258 File Offset: 0x001AB458
	public void SetGeneration(int gen)
	{
		this.generation = (float)gen;
	}

	// Token: 0x06004958 RID: 18776 RVA: 0x001AD264 File Offset: 0x001AB464
	public void Think()
	{
		if (!base.isServer)
		{
			return;
		}
		this.UpdateIsStationary(((base.transform.localPosition - this.lastPos) / Time.deltaTime).magnitude < 0.05f);
		this.lastPos = base.transform.localPosition;
		if (this.IsStationary)
		{
			this.DoRadialDamage();
		}
		if (this.WaterFactor() > 0.5f)
		{
			this.Extinguish();
		}
		if (this.wetness > this.waterToExtinguish)
		{
			this.Extinguish();
		}
	}

	// Token: 0x06004959 RID: 18777 RVA: 0x001AD2F8 File Offset: 0x001AB4F8
	public void DoRadialDamage()
	{
		List<global::BaseCombatEntity> list = Pool.Get<List<global::BaseCombatEntity>>();
		Vector3 position = base.transform.position + new Vector3(0f, this.radius * 0.75f, 0f);
		global::Vis.Entities<global::BaseCombatEntity>(position, this.radius, list, this.AttackLayers, QueryTriggerInteraction.Ignore);
		global::HitInfo hitInfo = new global::HitInfo();
		hitInfo.DoHitEffects = true;
		hitInfo.DidHit = true;
		hitInfo.HitBone = 0U;
		hitInfo.Initiator = ((this.creatorEntity == null) ? base.gameObject.ToBaseEntity(false) : this.creatorEntity);
		hitInfo.PointStart = base.transform.position;
		foreach (global::BaseCombatEntity baseCombatEntity in list)
		{
			if (!(baseCombatEntity == null) && baseCombatEntity.isServer && baseCombatEntity.IsAlive() && (!this.ignoreNPC || !baseCombatEntity.IsNpc) && baseCombatEntity.IsVisible(position, float.PositiveInfinity))
			{
				if (baseCombatEntity is global::BasePlayer)
				{
					global::Effect.server.Run("assets/bundled/prefabs/fx/impacts/additive/fire.prefab", baseCombatEntity, 0U, new Vector3(0f, 1f, 0f), Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				}
				hitInfo.PointEnd = baseCombatEntity.transform.position;
				hitInfo.HitPositionWorld = baseCombatEntity.transform.position;
				hitInfo.damageTypes.Set(Rust.DamageType.Heat, this.damagePerSecond * this.tickRate);
				Interface.CallHook("OnFireBallDamage", this, baseCombatEntity, hitInfo);
				baseCombatEntity.OnAttacked(hitInfo);
			}
		}
		Pool.FreeUnmanaged<global::BaseCombatEntity>(ref list);
	}

	// Token: 0x0600495A RID: 18778 RVA: 0x001AD4C0 File Offset: 0x001AB6C0
	public bool CanMerge()
	{
		return this.canMerge && this.TimeLeft() < this.MaxLifeTime() * 0.8f;
	}

	// Token: 0x0600495B RID: 18779 RVA: 0x001AD4E0 File Offset: 0x001AB6E0
	public float TimeAlive()
	{
		return Time.realtimeSinceStartup - this.spawnTime;
	}

	// Token: 0x0600495C RID: 18780 RVA: 0x001AD4F0 File Offset: 0x001AB6F0
	public void UpdateIsStationary(bool shouldBeStationary)
	{
		if (shouldBeStationary != this.IsStationary && shouldBeStationary && this.CanMerge())
		{
			List<Collider> list = Pool.Get<List<Collider>>();
			global::Vis.Colliders<Collider>(base.transform.position, 0.5f, list, 512, QueryTriggerInteraction.Collide);
			foreach (Collider collider in list)
			{
				global::BaseEntity baseEntity = collider.gameObject.ToBaseEntity(false);
				if (baseEntity)
				{
					global::FireBall fireBall = baseEntity.ToServer<global::FireBall>();
					if (fireBall && fireBall.CanMerge() && fireBall != this)
					{
						fireBall.Invoke(new Action(this.Extinguish), 1f);
						fireBall.canMerge = false;
						this.AddLife(fireBall.TimeLeft() * 0.25f);
					}
				}
			}
			Pool.FreeUnmanaged<Collider>(ref list);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, shouldBeStationary, false, true);
	}

	// Token: 0x0600495D RID: 18781 RVA: 0x001AD5F0 File Offset: 0x001AB7F0
	public void Extinguish()
	{
		base.CancelInvoke(new Action(this.Extinguish));
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600495E RID: 18782 RVA: 0x001AD614 File Offset: 0x001AB814
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsDestroyed;
	}

	// Token: 0x0600495F RID: 18783 RVA: 0x001AD620 File Offset: 0x001AB820
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		this.wetness += amount;
		return amount;
	}

	// Token: 0x06004960 RID: 18784 RVA: 0x001AD634 File Offset: 0x001AB834
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x04003569 RID: 13673
	private const global::BaseEntity.Flags StationaryFlag = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400356A RID: 13674
	public float lifeTimeMin = 20f;

	// Token: 0x0400356B RID: 13675
	public float lifeTimeMax = 40f;

	// Token: 0x0400356C RID: 13676
	public ParticleSystem[] movementSystems;

	// Token: 0x0400356D RID: 13677
	public ParticleSystem[] restingSystems;

	// Token: 0x0400356E RID: 13678
	[NonSerialized]
	public float generation;

	// Token: 0x0400356F RID: 13679
	public global::GameObjectRef spreadSubEntity;

	// Token: 0x04003570 RID: 13680
	public float tickRate = 0.5f;

	// Token: 0x04003571 RID: 13681
	public float damagePerSecond = 2f;

	// Token: 0x04003572 RID: 13682
	public float radius = 0.5f;

	// Token: 0x04003573 RID: 13683
	public int waterToExtinguish = 200;

	// Token: 0x04003574 RID: 13684
	public bool canMerge;

	// Token: 0x04003575 RID: 13685
	public LayerMask AttackLayers = 1220225809;

	// Token: 0x04003576 RID: 13686
	public bool ignoreNPC;

	// Token: 0x04003577 RID: 13687
	private Vector3 lastPos = Vector3.zero;

	// Token: 0x04003578 RID: 13688
	private float deathTime;

	// Token: 0x04003579 RID: 13689
	private int wetness;

	// Token: 0x0400357A RID: 13690
	private float spawnTime;

	// Token: 0x0400357B RID: 13691
	private Vector3 delayedVelocity;
}
