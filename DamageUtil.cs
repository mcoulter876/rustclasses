using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x020006B4 RID: 1716
public static class DamageUtil
{
	// Token: 0x06004212 RID: 16914 RVA: 0x0018E420 File Offset: 0x0018C620
	public static void RadiusDamage(global::BaseEntity attackingPlayer, global::BaseEntity weaponPrefab, Vector3 pos, float minradius, float radius, List<Rust.DamageTypeEntry> damage, int layers, bool useLineOfSight, bool ignoreAI = false, bool ignoreAttackingPlayer = false, bool extendedLineOfSight = false, List<Rust.DamageTypeEntry> playerDamage = null, bool removeWallpaper = false, bool includeBoatBuildingPieces = true)
	{
		using (TimeWarning.New("DamageUtil.RadiusDamage", 0))
		{
			List<global::HitInfo> list = Pool.Get<List<global::HitInfo>>();
			List<global::BaseEntity> list2 = Pool.Get<List<global::BaseEntity>>();
			List<global::BaseEntity> list3 = Pool.Get<List<global::BaseEntity>>();
			List<global::BaseEntity> list4 = Pool.Get<List<global::BaseEntity>>();
			global::Vis.Entities<global::BaseEntity>(pos, radius, list4, layers, QueryTriggerInteraction.Collide);
			for (int i = 0; i < list4.Count; i++)
			{
				global::BaseEntity baseEntity = list4[i];
				if (baseEntity.isServer && !list2.Contains(baseEntity) && (includeBoatBuildingPieces || (!(baseEntity is global::BoatBuildingBlock) && !(baseEntity is IBoatBuildingPiece))))
				{
					global::BaseEntity parentEntity = baseEntity.GetParentEntity();
					bool flag = global::DamageUtil.ShouldSingleHitSharedParentEntity(baseEntity, parentEntity);
					if ((!flag || !list3.Contains(parentEntity)) && (!ignoreAI || !global::DamageUtil.IsIgnoredAI(baseEntity)))
					{
						Vector3 vector = baseEntity.ClosestPoint(pos);
						float num = Mathf.Clamp01((Vector3.Distance(vector, pos) - minradius) / (radius - minradius));
						if (num <= 1f)
						{
							float amount = 1f - num;
							if (flag)
							{
								amount = 0.85f;
							}
							if (removeWallpaper)
							{
								global::BuildingBlock buildingBlock = baseEntity as global::BuildingBlock;
								if (buildingBlock != null)
								{
									buildingBlock.RemoveWallpaper(0);
									buildingBlock.RemoveWallpaper(1);
								}
							}
							if ((!extendedLineOfSight || global::GamePhysics.LineOfSight(baseEntity.CenterPoint(), pos, 1218519041, baseEntity)) && (!useLineOfSight || baseEntity.IsVisible(pos, float.PositiveInfinity)))
							{
								global::HitInfo hitInfo = new global::HitInfo();
								hitInfo.Initiator = attackingPlayer;
								hitInfo.WeaponPrefab = weaponPrefab;
								if (playerDamage != null && playerDamage.Count > 0 && baseEntity is global::BasePlayer)
								{
									hitInfo.damageTypes.Add(playerDamage);
								}
								else
								{
									hitInfo.damageTypes.Add(damage);
								}
								hitInfo.damageTypes.ScaleAll(amount);
								hitInfo.HitPositionWorld = vector;
								hitInfo.HitNormalWorld = (pos - vector).normalized;
								hitInfo.PointStart = pos;
								hitInfo.PointEnd = hitInfo.HitPositionWorld;
								list.Add(hitInfo);
								list2.Add(baseEntity);
								if (flag)
								{
									list3.Add(parentEntity);
								}
							}
						}
					}
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				global::BaseEntity baseEntity2 = list2[j];
				global::HitInfo info = list[j];
				if (!ignoreAttackingPlayer || !(attackingPlayer != null) || !baseEntity2.EqualNetID(attackingPlayer))
				{
					baseEntity2.OnAttacked(info);
				}
			}
			Pool.FreeUnmanaged<global::HitInfo>(ref list);
			Pool.FreeUnmanaged<global::BaseEntity>(ref list2);
			Pool.FreeUnmanaged<global::BaseEntity>(ref list3);
			Pool.FreeUnmanaged<global::BaseEntity>(ref list4);
		}
	}

	// Token: 0x06004213 RID: 16915 RVA: 0x0018E6C4 File Offset: 0x0018C8C4
	public static bool ShouldSingleHitSharedParentEntity(global::BaseEntity hitEnt, global::BaseEntity parentEntity)
	{
		return !(parentEntity == null) && parentEntity is global::PlayerBoat && (hitEnt is global::BoatBuildingBlock || hitEnt is IBoatBuildingPiece);
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x0018E6F0 File Offset: 0x0018C8F0
	private static bool IsIgnoredAI(global::BaseEntity ent)
	{
		return ent is global::ScientistNPC;
	}
}
