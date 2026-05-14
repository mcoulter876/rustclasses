using System;
using ConVar;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020004E4 RID: 1252
public class ScarecrowNPC : global::NPCPlayer, global::IAISenses, global::IAIAttack, global::IThinker
{
	// Token: 0x06003B6F RID: 15215 RVA: 0x0016D304 File Offset: 0x0016B504
	public override float StartHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003B70 RID: 15216 RVA: 0x0016D30C File Offset: 0x0016B50C
	public override float StartMaxHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003B71 RID: 15217 RVA: 0x0016D314 File Offset: 0x0016B514
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this.startHealth;
	}

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x06003B72 RID: 15218 RVA: 0x0016D330 File Offset: 0x0016B530
	// (set) Token: 0x06003B73 RID: 15219 RVA: 0x0016D338 File Offset: 0x0016B538
	public global::ScarecrowBrain Brain { get; set; }

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x06003B74 RID: 15220 RVA: 0x0016D344 File Offset: 0x0016B544
	public override global::BaseNpc.AiStatistics.FamilyEnum Family
	{
		get
		{
			return global::BaseNpc.AiStatistics.FamilyEnum.Murderer;
		}
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x0016D348 File Offset: 0x0016B548
	public override void ServerInit()
	{
		base.ServerInit();
		this.Brain = base.GetComponent<global::ScarecrowBrain>();
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.Add(this);
		this.wasSoulReleased = false;
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x0016D374 File Offset: 0x0016B574
	internal override void DoServerDestroy()
	{
		global::AIThinkManager.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003B77 RID: 15223 RVA: 0x0016D384 File Offset: 0x0016B584
	public virtual void TryThink()
	{
		base.ServerThink_Internal();
	}

	// Token: 0x06003B78 RID: 15224 RVA: 0x0016D38C File Offset: 0x0016B58C
	public override void ServerThink(float delta)
	{
		base.ServerThink(delta);
		if (this.Brain.ShouldServerThink())
		{
			this.Brain.DoThink();
		}
	}

	// Token: 0x06003B79 RID: 15225 RVA: 0x0016D3B0 File Offset: 0x0016B5B0
	public override string Categorize()
	{
		return "Scarecrow";
	}

	// Token: 0x06003B7A RID: 15226 RVA: 0x0016D3B8 File Offset: 0x0016B5B8
	public override void EquipWeapon(bool skipDeployDelay = false)
	{
		base.EquipWeapon(skipDeployDelay);
		global::HeldEntity heldEntity = base.GetHeldEntity();
		if (heldEntity != null)
		{
			global::Chainsaw chainsaw = heldEntity as global::Chainsaw;
			if (chainsaw != null)
			{
				chainsaw.ServerNPCStart();
			}
		}
	}

	// Token: 0x06003B7B RID: 15227 RVA: 0x0016D3EC File Offset: 0x0016B5EC
	public float EngagementRange()
	{
		global::AttackEntity attackEntity = base.GetAttackEntity();
		if (attackEntity)
		{
			return attackEntity.effectiveRange * (attackEntity.aiOnlyInRange ? 1f : 2f) * this.Brain.AttackRangeMultiplier;
		}
		return this.Brain.SenseRange;
	}

	// Token: 0x06003B7C RID: 15228 RVA: 0x0016D43C File Offset: 0x0016B63C
	public bool IsThreat(global::BaseEntity entity)
	{
		return this.IsTarget(entity);
	}

	// Token: 0x06003B7D RID: 15229 RVA: 0x0016D448 File Offset: 0x0016B648
	public bool IsTarget(global::BaseEntity entity)
	{
		return entity is global::BasePlayer && !entity.IsNpc;
	}

	// Token: 0x06003B7E RID: 15230 RVA: 0x0016D460 File Offset: 0x0016B660
	public bool IsFriendly(global::BaseEntity entity)
	{
		return false;
	}

	// Token: 0x06003B7F RID: 15231 RVA: 0x0016D464 File Offset: 0x0016B664
	public bool CanAttack(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (this.NeedsToReload())
		{
			return false;
		}
		if (this.IsOnCooldown())
		{
			return false;
		}
		float num;
		if (!this.IsTargetInRange(entity, out num))
		{
			return false;
		}
		if (!this.InSafeZone())
		{
			global::BasePlayer basePlayer = entity as global::BasePlayer;
			if (basePlayer == null || !basePlayer.InSafeZone())
			{
				return this.CanSeeTarget(entity);
			}
		}
		return false;
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x0016D4C8 File Offset: 0x0016B6C8
	public bool IsTargetInRange(global::BaseEntity entity, out float dist)
	{
		dist = Vector3.Distance(entity.transform.position, base.transform.position);
		return dist <= this.EngagementRange();
	}

	// Token: 0x06003B81 RID: 15233 RVA: 0x0016D4F4 File Offset: 0x0016B6F4
	public bool CanSeeTarget(global::BaseEntity entity)
	{
		return !(entity == null) && entity.IsVisible(this.GetEntity().CenterPoint(), entity.CenterPoint(), float.PositiveInfinity);
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x0016D520 File Offset: 0x0016B720
	public bool NeedsToReload()
	{
		return false;
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x0016D524 File Offset: 0x0016B724
	public bool Reload()
	{
		return true;
	}

	// Token: 0x06003B84 RID: 15236 RVA: 0x0016D528 File Offset: 0x0016B728
	public float CooldownDuration()
	{
		return this.BaseAttackRate;
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x0016D530 File Offset: 0x0016B730
	public bool IsOnCooldown()
	{
		global::AttackEntity attackEntity = base.GetAttackEntity();
		return !attackEntity || attackEntity.HasAttackCooldown();
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x0016D554 File Offset: 0x0016B754
	public bool StartAttacking(global::BaseEntity target)
	{
		global::BaseCombatEntity baseCombatEntity = target as global::BaseCombatEntity;
		if (baseCombatEntity == null)
		{
			return false;
		}
		this.Attack(baseCombatEntity);
		return true;
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x0016D57C File Offset: 0x0016B77C
	private void Attack(global::BaseCombatEntity target)
	{
		if (target == null)
		{
			return;
		}
		Vector3 vector = target.ServerPosition - this.ServerPosition;
		if (vector.magnitude > 0.001f)
		{
			this.ServerRotation = Quaternion.LookRotation(vector.normalized);
		}
		global::AttackEntity attackEntity = base.GetAttackEntity();
		if (attackEntity)
		{
			attackEntity.ServerUse(1f, 1f, null, true);
		}
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x0016D5F0 File Offset: 0x0016B7F0
	public void StopAttacking()
	{
	}

	// Token: 0x06003B89 RID: 15241 RVA: 0x0016D5F4 File Offset: 0x0016B7F4
	public float GetAmmoFraction()
	{
		return this.AmmoFractionRemaining();
	}

	// Token: 0x06003B8A RID: 15242 RVA: 0x0016D5FC File Offset: 0x0016B7FC
	public global::BaseEntity GetBestTarget()
	{
		return null;
	}

	// Token: 0x06003B8B RID: 15243 RVA: 0x0016D600 File Offset: 0x0016B800
	public void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS)
	{
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x0016D604 File Offset: 0x0016B804
	public override bool ShouldDropActiveItem()
	{
		return false;
	}

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06003B8D RID: 15245 RVA: 0x0016D608 File Offset: 0x0016B808
	protected override string CorpsePath
	{
		get
		{
			return "assets/prefabs/npc/murderer/murderer_corpse.prefab";
		}
	}

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06003B8E RID: 15246 RVA: 0x0016D610 File Offset: 0x0016B810
	protected override bool ShouldCorpseTakeChildren
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06003B8F RID: 15247 RVA: 0x0016D614 File Offset: 0x0016B814
	protected override string OverrideCorpseName
	{
		get
		{
			return "Scarecrow";
		}
	}

	// Token: 0x06003B90 RID: 15248 RVA: 0x0016D61C File Offset: 0x0016B81C
	protected override void ApplyLoot(global::NPCPlayerCorpse corpse)
	{
		base.ApplyLoot(corpse);
		if (this.LootSpawnSlots.Length != 0)
		{
			foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot in this.LootSpawnSlots)
			{
				for (int j = 0; j < lootSpawnSlot.numberToSpawn; j++)
				{
					if (UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot.probability)
					{
						lootSpawnSlot.definition.SpawnIntoContainer(corpse.containers[0], default(global::ItemOwnershipShare), null);
					}
				}
			}
		}
		if (this.wasSoulReleased)
		{
			foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot2 in this.bonusLootSlots)
			{
				for (int k = 0; k < lootSpawnSlot2.numberToSpawn; k++)
				{
					if (UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot2.probability)
					{
						lootSpawnSlot2.definition.SpawnIntoContainer(corpse.containers[0], default(global::ItemOwnershipShare), null);
					}
				}
			}
		}
	}

	// Token: 0x06003B91 RID: 15249 RVA: 0x0016D710 File Offset: 0x0016B910
	public override void Hurt(global::HitInfo info)
	{
		bool flag = info.damageTypes.Has(Rust.DamageType.Slash) && info.damageTypes.Has(Rust.DamageType.Stab) && info.damageTypes.Has(Rust.DamageType.Generic) && info.damageTypes.Get(Rust.DamageType.Generic) <= 0.1f;
		if (flag)
		{
			if (info.ProjectilePrefab != null && !info.ProjectilePrefab.name.Contains("vamp"))
			{
				flag = false;
			}
			if (info.WeaponPrefab != null && !info.WeaponPrefab.name.Contains("vamp"))
			{
				flag = false;
			}
		}
		if (flag)
		{
			this.wasSoulReleased = true;
			info.damageTypes.ScaleAll(1000f);
			global::Effect.server.Run(this.soulReleaseEffect.resourcePath, this, global::StringPool.Get("spine3"), Vector3.zero, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
		}
		else if (!info.isHeadshot)
		{
			if ((info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc) || (info.InitiatorPlayer == null && info.Initiator != null && info.Initiator.IsNpc))
			{
				info.damageTypes.ScaleAll(ConVar.Halloween.scarecrow_body_dmg_modifier);
			}
			else
			{
				info.damageTypes.ScaleAll(2f);
			}
		}
		base.Hurt(info);
	}

	// Token: 0x06003B92 RID: 15250 RVA: 0x0016D870 File Offset: 0x0016BA70
	public override void AttackerInfo(PlayerLifeStory.DeathInfo info)
	{
		base.AttackerInfo(info);
		info.inflictorName = base.inventory.containerBelt.GetSlot(0).info.shortname;
		info.attackerName = base.ShortPrefabName;
	}

	// Token: 0x0400269A RID: 9882
	public float BaseAttackRate = 2f;

	// Token: 0x0400269B RID: 9883
	[Header("Loot")]
	public global::LootContainer.LootSpawnSlot[] LootSpawnSlots;

	// Token: 0x0400269C RID: 9884
	public global::LootContainer.LootSpawnSlot[] bonusLootSlots;

	// Token: 0x0400269D RID: 9885
	public static float NextBeanCanAllowedTime;

	// Token: 0x0400269E RID: 9886
	public bool BlockClothingOnCorpse;

	// Token: 0x0400269F RID: 9887
	public bool RoamAroundHomePoint;

	// Token: 0x040026A0 RID: 9888
	public global::GameObjectRef soulReleaseEffect;

	// Token: 0x040026A1 RID: 9889
	public bool wasSoulReleased;
}
