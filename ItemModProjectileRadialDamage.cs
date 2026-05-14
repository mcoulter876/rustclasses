using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000C57 RID: 3159
public class ItemModProjectileRadialDamage : global::ItemModProjectileMod
{
	// Token: 0x06005BEE RID: 23534 RVA: 0x00208690 File Offset: 0x00206890
	public override void ServerProjectileHit(global::HitInfo info)
	{
		if (this.effect.isValid)
		{
			global::Effect.server.Run(this.effect.resourcePath, info.HitPositionWorld, info.HitNormalWorld, null, false, null, 0, global::Effect.Type.Generic);
		}
		List<global::BaseCombatEntity> list = Pool.Get<List<global::BaseCombatEntity>>();
		List<global::BaseEntity> list2 = Pool.Get<List<global::BaseEntity>>();
		List<global::BaseCombatEntity> list3 = Pool.Get<List<global::BaseCombatEntity>>();
		global::Vis.Entities<global::BaseCombatEntity>(info.HitPositionWorld, this.radius, list3, 1237003025, QueryTriggerInteraction.Collide);
		if (this.damage.type == Rust.DamageType.Explosion)
		{
			global::SeismicSensor.Notify(info.HitPositionWorld, this.vibrationLevel);
		}
		foreach (global::BaseCombatEntity baseCombatEntity in list3)
		{
			if (baseCombatEntity.isServer && !list.Contains(baseCombatEntity) && (!this.onlyDoors || baseCombatEntity is global::Door))
			{
				global::BaseEntity parentEntity = baseCombatEntity.GetParentEntity();
				bool flag = global::DamageUtil.ShouldSingleHitSharedParentEntity(baseCombatEntity, parentEntity);
				if ((!flag || !list2.Contains(parentEntity)) && (!(baseCombatEntity == info.HitEntity) || !this.ignoreHitObject))
				{
					baseCombatEntity.CenterPoint();
					Vector3 a = baseCombatEntity.ClosestPoint(info.HitPositionWorld);
					float num = Vector3.Distance(a, info.HitPositionWorld) / this.radius;
					if (num <= 1f)
					{
						float num2 = 1f - num;
						if (flag)
						{
							num2 = 0.9f;
						}
						if (baseCombatEntity.IsVisibleAndCanSeeLegacy(info.HitPositionWorld - info.ProjectileVelocity.normalized * 0.1f, float.PositiveInfinity) && baseCombatEntity.IsVisibleAndCanSeeLegacy(info.HitPositionWorld - (a - info.HitPositionWorld).normalized * 0.1f, float.PositiveInfinity))
						{
							list.Add(baseCombatEntity);
							if (flag)
							{
								list2.Add(parentEntity);
							}
							global::BasePlayer component = baseCombatEntity.GetComponent<global::BasePlayer>();
							global::Shield shield;
							if (component != null && component.GetActiveShield(out shield) && info.Initiator != null && shield.SphereCastAgainstColliders(info.HitPositionWorld, this.radius))
							{
								shield.OnAttacked(new global::HitInfo(info.Initiator, baseCombatEntity, this.damage.type, this.damage.amount * num2));
							}
							else
							{
								baseCombatEntity.OnAttacked(new global::HitInfo(info.Initiator, baseCombatEntity, this.damage.type, this.damage.amount * num2));
							}
						}
					}
				}
			}
		}
		Pool.FreeUnmanaged<global::BaseCombatEntity>(ref list3);
		Pool.FreeUnmanaged<global::BaseCombatEntity>(ref list);
		Pool.FreeUnmanaged<global::BaseEntity>(ref list2);
	}

	// Token: 0x04004A1C RID: 18972
	public float radius = 0.5f;

	// Token: 0x04004A1D RID: 18973
	public Rust.DamageTypeEntry damage;

	// Token: 0x04004A1E RID: 18974
	public global::GameObjectRef effect;

	// Token: 0x04004A1F RID: 18975
	public bool ignoreHitObject = true;

	// Token: 0x04004A20 RID: 18976
	public bool onlyDoors;

	// Token: 0x04004A21 RID: 18977
	public int vibrationLevel = 2;
}
