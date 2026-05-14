using System;
using System.Collections;
using System.IO;
using ConVar;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x020004C4 RID: 1220
public class HumanNPC : global::NPCPlayer, global::IAISenses, global::IAIAttack, global::IThinker
{
	// Token: 0x06003A83 RID: 14979 RVA: 0x00169828 File Offset: 0x00167A28
	public override float StartHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x00169830 File Offset: 0x00167A30
	public override float StartMaxHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003A85 RID: 14981 RVA: 0x00169838 File Offset: 0x00167A38
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this.startHealth;
	}

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06003A86 RID: 14982 RVA: 0x00169854 File Offset: 0x00167A54
	// (set) Token: 0x06003A87 RID: 14983 RVA: 0x0016985C File Offset: 0x00167A5C
	public global::ScientistBrain Brain { get; set; }

	// Token: 0x06003A88 RID: 14984 RVA: 0x00169868 File Offset: 0x00167A68
	public override bool IsLoadBalanced()
	{
		return true;
	}

	// Token: 0x06003A89 RID: 14985 RVA: 0x0016986C File Offset: 0x00167A6C
	public override void ServerInit()
	{
		base.ServerInit();
		this.Brain = base.GetComponent<global::ScientistBrain>();
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.Add(this);
	}

	// Token: 0x06003A8A RID: 14986 RVA: 0x00169890 File Offset: 0x00167A90
	internal override void DoServerDestroy()
	{
		global::AIThinkManager.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003A8B RID: 14987 RVA: 0x001698A0 File Offset: 0x00167AA0
	public void LightCheck()
	{
		if ((TOD_Sky.Instance.IsNight && !this.lightsOn) || (TOD_Sky.Instance.IsDay && this.lightsOn))
		{
			base.LightToggle(true);
			this.lightsOn = !this.lightsOn;
		}
	}

	// Token: 0x06003A8C RID: 14988 RVA: 0x001698E0 File Offset: 0x00167AE0
	public override float GetAimConeScale()
	{
		return this.aimConeScale;
	}

	// Token: 0x06003A8D RID: 14989 RVA: 0x001698E8 File Offset: 0x00167AE8
	public override void EquipWeapon(bool skipDeployDelay = false)
	{
		base.EquipWeapon(skipDeployDelay);
	}

	// Token: 0x06003A8E RID: 14990 RVA: 0x001698F4 File Offset: 0x00167AF4
	public override void DismountObject()
	{
		base.DismountObject();
		this.lastDismountTime = UnityEngine.Time.time;
	}

	// Token: 0x06003A8F RID: 14991 RVA: 0x00169908 File Offset: 0x00167B08
	public bool RecentlyDismounted()
	{
		return UnityEngine.Time.time < this.lastDismountTime + 10f;
	}

	// Token: 0x06003A90 RID: 14992 RVA: 0x00169920 File Offset: 0x00167B20
	public virtual float GetIdealDistanceFromTarget()
	{
		return Mathf.Max(5f, this.EngagementRange() * 0.75f);
	}

	// Token: 0x06003A91 RID: 14993 RVA: 0x00169938 File Offset: 0x00167B38
	public global::AIInformationZone GetInformationZone(Vector3 pos)
	{
		if (this.VirtualInfoZone != null)
		{
			return this.VirtualInfoZone;
		}
		if (this.cachedInfoZone == null || UnityEngine.Time.time > this.nextZoneSearchTime)
		{
			this.cachedInfoZone = global::AIInformationZone.GetForPoint(pos, true);
			this.nextZoneSearchTime = UnityEngine.Time.time + 5f;
		}
		return this.cachedInfoZone;
	}

	// Token: 0x06003A92 RID: 14994 RVA: 0x0016999C File Offset: 0x00167B9C
	public float EngagementRange()
	{
		global::AttackEntity attackEntity = base.GetAttackEntity();
		if (attackEntity)
		{
			return attackEntity.effectiveRange * (attackEntity.aiOnlyInRange ? 1f : 2f) * this.Brain.AttackRangeMultiplier;
		}
		return this.Brain.SenseRange;
	}

	// Token: 0x06003A93 RID: 14995 RVA: 0x001699EC File Offset: 0x00167BEC
	public void SetDucked(bool flag)
	{
		if (Interface.CallHook("OnNpcDuck", this) != null)
		{
			return;
		}
		this.modelState.ducked = flag;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003A94 RID: 14996 RVA: 0x00169A10 File Offset: 0x00167C10
	public virtual void TryThink()
	{
		base.ServerThink_Internal();
	}

	// Token: 0x06003A95 RID: 14997 RVA: 0x00169A18 File Offset: 0x00167C18
	public override void ServerThink(float delta)
	{
		base.ServerThink(delta);
		if (this.Brain.ShouldServerThink())
		{
			this.Brain.DoThink();
		}
	}

	// Token: 0x06003A96 RID: 14998 RVA: 0x00169A3C File Offset: 0x00167C3C
	public void TickAttack(float delta, global::BaseCombatEntity target, bool targetIsLOS)
	{
		if (target == null)
		{
			return;
		}
		float num = Vector3.Dot(base.eyes.BodyForward(), (target.CenterPoint() - base.eyes.position).normalized);
		if (targetIsLOS)
		{
			if (num > 0.2f)
			{
				this.targetAimedDuration += delta;
			}
		}
		else
		{
			if (num < 0.5f)
			{
				this.targetAimedDuration = 0f;
			}
			base.CancelBurst(0.2f);
		}
		if (this.targetAimedDuration >= 0.2f && targetIsLOS)
		{
			bool flag = false;
			float num2 = 0f;
			if (this != null)
			{
				flag = ((global::IAIAttack)this).IsTargetInRange(target, out num2);
			}
			else
			{
				global::AttackEntity attackEntity = base.GetAttackEntity();
				if (attackEntity)
				{
					num2 = ((target != null) ? Vector3.Distance(base.transform.position, target.transform.position) : -1f);
					flag = (num2 < attackEntity.effectiveRange * (attackEntity.aiOnlyInRange ? 1f : 2f));
				}
			}
			if (flag)
			{
				this.ShotTest(num2);
				return;
			}
		}
		else
		{
			base.CancelBurst(0.2f);
		}
	}

	// Token: 0x06003A97 RID: 14999 RVA: 0x00169B64 File Offset: 0x00167D64
	public override void Hurt(global::HitInfo info)
	{
		if (base.isMounted)
		{
			info.damageTypes.ScaleAll(0.1f);
		}
		base.Hurt(info);
		global::BaseEntity initiator = info.Initiator;
		if (initiator != null && !initiator.EqualNetID(this))
		{
			this.Brain.Senses.Memory.SetKnown(initiator, this, null);
		}
	}

	// Token: 0x06003A98 RID: 15000 RVA: 0x00169BC4 File Offset: 0x00167DC4
	public float GetAimSwayScalar()
	{
		return 1f - Mathf.InverseLerp(1f, 3f, UnityEngine.Time.time - this.lastGunShotTime);
	}

	// Token: 0x06003A99 RID: 15001 RVA: 0x00169BE8 File Offset: 0x00167DE8
	public override Vector3 GetAimDirection()
	{
		if (this.Brain != null && this.Brain.Navigator != null && this.Brain.Navigator.IsOverridingFacingDirection)
		{
			return this.Brain.Navigator.FacingDirectionOverride;
		}
		return base.GetAimDirection();
	}

	// Token: 0x06003A9A RID: 15002 RVA: 0x00169C40 File Offset: 0x00167E40
	public override void SetAimDirection(Vector3 newAim)
	{
		if (newAim == Vector3.zero || base.eyes.IsUnityNull<global::PlayerEyes>() || base.transform.IsUnityNull<Transform>())
		{
			return;
		}
		float num = UnityEngine.Time.time - this.lastAimSetTime;
		this.lastAimSetTime = UnityEngine.Time.time;
		global::AttackEntity attackEntity = base.GetAttackEntity();
		if (attackEntity)
		{
			newAim = attackEntity.ModifyAIAim(newAim, this.GetAimSwayScalar());
		}
		if (base.isMounted)
		{
			global::BaseMountable mounted = base.GetMounted();
			Vector3 eulerAngles = mounted.transform.eulerAngles;
			Quaternion rotation = Quaternion.Euler(Quaternion.LookRotation(newAim, mounted.transform.up).eulerAngles);
			Vector3 vector = Quaternion.LookRotation(base.transform.InverseTransformDirection(rotation * Vector3.forward), base.transform.up).eulerAngles;
			vector = global::BaseMountable.ConvertVector(vector);
			Quaternion rotation2 = Quaternion.Euler(Mathf.Clamp(vector.x, mounted.pitchClamp.x, mounted.pitchClamp.y), Mathf.Clamp(vector.y, mounted.yawClamp.x, mounted.yawClamp.y), eulerAngles.z);
			newAim = global::BaseMountable.ConvertVector(Quaternion.LookRotation(base.transform.TransformDirection(rotation2 * Vector3.forward), base.transform.up).eulerAngles);
		}
		else
		{
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (!parentEntity.IsUnityNull<global::BaseEntity>())
			{
				Vector3 vector2 = parentEntity.transform.InverseTransformDirection(newAim);
				Vector3 forward = new Vector3(newAim.x, vector2.y, newAim.z);
				base.eyes.rotation = Quaternion.Lerp(base.eyes.rotation, Quaternion.LookRotation(forward, parentEntity.transform.up), num * 25f);
				this.viewAngles = base.eyes.bodyRotation.eulerAngles;
				this.ServerRotation = base.eyes.bodyRotation;
				return;
			}
		}
		base.eyes.rotation = (base.isMounted ? Quaternion.Slerp(base.eyes.rotation, Quaternion.Euler(newAim), num * 70f) : Quaternion.Lerp(base.eyes.rotation, Quaternion.LookRotation(newAim, base.transform.up), num * 25f));
		this.viewAngles = base.eyes.rotation.eulerAngles;
		this.ServerRotation = base.eyes.rotation;
	}

	// Token: 0x06003A9B RID: 15003 RVA: 0x00169ED8 File Offset: 0x001680D8
	public void SetStationaryAimPoint(Vector3 aimAt)
	{
		this.aimOverridePosition = aimAt;
	}

	// Token: 0x06003A9C RID: 15004 RVA: 0x00169EE4 File Offset: 0x001680E4
	public void ClearStationaryAimPoint()
	{
		this.aimOverridePosition = Vector3.zero;
	}

	// Token: 0x06003A9D RID: 15005 RVA: 0x00169EF4 File Offset: 0x001680F4
	public override bool ShouldDropActiveItem()
	{
		return false;
	}

	// Token: 0x06003A9E RID: 15006 RVA: 0x00169EF8 File Offset: 0x001680F8
	public override void AttackerInfo(PlayerLifeStory.DeathInfo info)
	{
		base.AttackerInfo(info);
		info.inflictorName = base.inventory.containerBelt.GetSlot(0).info.shortname;
		if (this.DeathIconOverride != null && this.DeathIconOverride.isValid)
		{
			info.attackerName = Path.GetFileNameWithoutExtension(this.DeathIconOverride.resourcePath);
			return;
		}
		info.attackerName = base.ShortPrefabName;
	}

	// Token: 0x06003A9F RID: 15007 RVA: 0x00169F68 File Offset: 0x00168168
	public bool IsThreat(global::BaseEntity entity)
	{
		return this.IsTarget(entity);
	}

	// Token: 0x06003AA0 RID: 15008 RVA: 0x00169F74 File Offset: 0x00168174
	public bool IsTarget(global::BaseEntity entity)
	{
		return (entity is global::BasePlayer && !entity.IsNpc) || entity is global::BasePet || entity is global::ScarecrowNPC;
	}

	// Token: 0x06003AA1 RID: 15009 RVA: 0x00169FA0 File Offset: 0x001681A0
	public bool IsFriendly(global::BaseEntity entity)
	{
		return !(entity == null) && entity.prefabID == this.prefabID;
	}

	// Token: 0x06003AA2 RID: 15010 RVA: 0x00169FBC File Offset: 0x001681BC
	public bool CanAttack(global::BaseEntity entity)
	{
		return true;
	}

	// Token: 0x06003AA3 RID: 15011 RVA: 0x00169FC0 File Offset: 0x001681C0
	public bool IsTargetInRange(global::BaseEntity entity, out float dist)
	{
		dist = Vector3.Distance(entity.transform.position, base.transform.position);
		return dist <= this.EngagementRange();
	}

	// Token: 0x06003AA4 RID: 15012 RVA: 0x00169FEC File Offset: 0x001681EC
	public bool CanSeeTarget(global::BaseEntity entity)
	{
		return this.CanSeeTarget(entity, Vector3.zero);
	}

	// Token: 0x06003AA5 RID: 15013 RVA: 0x00169FFC File Offset: 0x001681FC
	public bool CanSeeTarget(global::BaseEntity entity, Vector3 fromOffset)
	{
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer == null)
		{
			return true;
		}
		if (this.AdditionalLosBlockingLayer == 0)
		{
			return base.IsPlayerVisibleToUs(basePlayer, fromOffset, 1218519041);
		}
		return base.IsPlayerVisibleToUs(basePlayer, fromOffset, 1218519041 | 1 << this.AdditionalLosBlockingLayer);
	}

	// Token: 0x06003AA6 RID: 15014 RVA: 0x0016A04C File Offset: 0x0016824C
	public bool NeedsToReload()
	{
		return false;
	}

	// Token: 0x06003AA7 RID: 15015 RVA: 0x0016A050 File Offset: 0x00168250
	public bool Reload()
	{
		return true;
	}

	// Token: 0x06003AA8 RID: 15016 RVA: 0x0016A054 File Offset: 0x00168254
	public float CooldownDuration()
	{
		return 5f;
	}

	// Token: 0x06003AA9 RID: 15017 RVA: 0x0016A05C File Offset: 0x0016825C
	public bool IsOnCooldown()
	{
		return false;
	}

	// Token: 0x06003AAA RID: 15018 RVA: 0x0016A060 File Offset: 0x00168260
	public bool StartAttacking(global::BaseEntity entity)
	{
		return true;
	}

	// Token: 0x06003AAB RID: 15019 RVA: 0x0016A064 File Offset: 0x00168264
	public void StopAttacking()
	{
	}

	// Token: 0x06003AAC RID: 15020 RVA: 0x0016A068 File Offset: 0x00168268
	public float GetAmmoFraction()
	{
		return this.AmmoFractionRemaining();
	}

	// Token: 0x06003AAD RID: 15021 RVA: 0x0016A070 File Offset: 0x00168270
	public global::BaseEntity GetBestTarget()
	{
		global::BaseEntity result = null;
		float num = -1f;
		foreach (global::BaseEntity baseEntity in this.Brain.Senses.Players)
		{
			if (!(baseEntity == null) && baseEntity.Health() > 0f && Interface.CallHook("OnNpcTarget", this, baseEntity) == null)
			{
				float value = Vector3.Distance(baseEntity.transform.position, base.transform.position);
				float num2 = 1f - Mathf.InverseLerp(1f, this.Brain.SenseRange, value);
				float value2 = Vector3.Dot((baseEntity.transform.position - base.eyes.position).normalized, base.eyes.BodyForward());
				num2 += Mathf.InverseLerp(this.Brain.VisionCone, 1f, value2) / 2f;
				num2 += (this.Brain.Senses.Memory.IsLOS(baseEntity) ? 2f : 0f);
				if (num2 > num)
				{
					result = baseEntity;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x06003AAE RID: 15022 RVA: 0x0016A1D8 File Offset: 0x001683D8
	public void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS)
	{
		global::BaseCombatEntity target2 = target as global::BaseCombatEntity;
		this.TickAttack(delta, target2, targetIsLOS);
	}

	// Token: 0x06003AAF RID: 15023 RVA: 0x0016A1F8 File Offset: 0x001683F8
	public void UseHealingItem(global::Item item)
	{
		base.StartCoroutine(this.Heal(item));
	}

	// Token: 0x06003AB0 RID: 15024 RVA: 0x0016A208 File Offset: 0x00168408
	private IEnumerator Heal(global::Item item)
	{
		base.UpdateActiveItem(item.uid);
		global::Item activeItem = base.GetActiveItem();
		global::MedicalTool heldItem = activeItem.GetHeldEntity() as global::MedicalTool;
		if (heldItem == null)
		{
			yield break;
		}
		yield return new WaitForSeconds(1f);
		heldItem.ServerUse(1f, 1f, null, true);
		this.Heal(this.MaxHealth());
		yield return new WaitForSeconds(2f);
		this.EquipWeapon(false);
		yield break;
	}

	// Token: 0x06003AB1 RID: 15025 RVA: 0x0016A220 File Offset: 0x00168420
	public global::Item FindHealingItem()
	{
		if (this.Brain == null)
		{
			return null;
		}
		if (!this.Brain.CanUseHealingItems)
		{
			return null;
		}
		if (base.inventory == null || base.inventory.containerBelt == null)
		{
			return null;
		}
		for (int i = 0; i < base.inventory.containerBelt.capacity; i++)
		{
			global::Item slot = base.inventory.containerBelt.GetSlot(i);
			if (slot != null && slot.amount > 1 && slot.GetHeldEntity() as global::MedicalTool != null)
			{
				return slot;
			}
		}
		return null;
	}

	// Token: 0x06003AB2 RID: 15026 RVA: 0x0016A2B8 File Offset: 0x001684B8
	protected override void ApplyLoot(global::NPCPlayerCorpse corpse)
	{
		base.ApplyLoot(corpse);
		if (this.LootSpawnSlots.Length != 0)
		{
			foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot in this.LootSpawnSlots)
			{
				for (int j = 0; j < lootSpawnSlot.numberToSpawn; j++)
				{
					if ((string.IsNullOrEmpty(lootSpawnSlot.onlyWithLoadoutNamed) || lootSpawnSlot.onlyWithLoadoutNamed == base.GetLoadoutName()) && UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot.probability)
					{
						lootSpawnSlot.definition.SpawnIntoContainer(corpse.containers[0], default(global::ItemOwnershipShare), null);
					}
				}
			}
		}
		if (ConVar.Server.npcAmmoLootMultiplier != 1f)
		{
			foreach (global::Item item in corpse.containers[0].itemList)
			{
				if ((item.info.lootDistributionType & global::ItemDefinition.LootDistributionModifierType.FirearmAmmunition) == global::ItemDefinition.LootDistributionModifierType.FirearmAmmunition)
				{
					item.amount = Mathf.Max(1, Mathf.RoundToInt((float)item.amount * ConVar.Server.npcAmmoLootMultiplier));
				}
			}
		}
	}

	// Token: 0x06003AB3 RID: 15027 RVA: 0x0016A3E0 File Offset: 0x001685E0
	public override bool IsOnGround()
	{
		return true;
	}

	// Token: 0x0400264E RID: 9806
	[Header("LOS")]
	public int AdditionalLosBlockingLayer;

	// Token: 0x0400264F RID: 9807
	[Header("Loot")]
	public global::LootContainer.LootSpawnSlot[] LootSpawnSlots;

	// Token: 0x04002650 RID: 9808
	[Header("Damage")]
	public float aimConeScale = 2f;

	// Token: 0x04002651 RID: 9809
	public float lastDismountTime;

	// Token: 0x04002653 RID: 9811
	[NonSerialized]
	public bool lightsOn;

	// Token: 0x04002654 RID: 9812
	public float nextZoneSearchTime;

	// Token: 0x04002655 RID: 9813
	public global::AIInformationZone cachedInfoZone;

	// Token: 0x04002656 RID: 9814
	public float targetAimedDuration;

	// Token: 0x04002657 RID: 9815
	private float lastAimSetTime;

	// Token: 0x04002658 RID: 9816
	public Vector3 aimOverridePosition = Vector3.zero;
}
