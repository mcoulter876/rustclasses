using System;
using ConVar;
using UnityEngine;

// Token: 0x02000C59 RID: 3161
public class ItemModProjectileSpawn : global::ItemModProjectile
{
	// Token: 0x06005BF2 RID: 23538 RVA: 0x00208A8C File Offset: 0x00206C8C
	public override void ServerProjectileHit(global::HitInfo info)
	{
		for (int i = 0; i < this.numToCreateChances; i++)
		{
			if (this.createOnImpact.isValid && UnityEngine.Random.Range(0f, 1f) < this.createOnImpactChance)
			{
				Vector3 hitPositionWorld = info.HitPositionWorld;
				Vector3 pointStart = info.PointStart;
				Vector3 normalized = info.ProjectileVelocity.normalized;
				Vector3 normalized2 = info.HitNormalWorld.normalized;
				Vector3 vector = hitPositionWorld - normalized * 0.1f;
				Quaternion rotation = Quaternion.LookRotation(-normalized);
				int num = 1075904512;
				if (ConVar.AntiHack.projectile_terraincheck)
				{
					num |= 8388608;
				}
				if (ConVar.AntiHack.projectile_vehiclecheck)
				{
					num |= 134217728;
				}
				if (global::GamePhysics.LineOfSight(pointStart, vector, num, null))
				{
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.createOnImpact.resourcePath, default(Vector3), default(Quaternion), true);
					if (baseEntity)
					{
						baseEntity.transform.position = vector;
						baseEntity.transform.rotation = rotation;
						baseEntity.Spawn();
						if (this.spreadAngle > 0f)
						{
							Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(this.spreadAngle, normalized2, true);
							baseEntity.SetVelocity(modifiedAimConeDirection * UnityEngine.Random.Range(this.spreadVelocityMin, this.spreadVelocityMax));
						}
					}
				}
			}
		}
		base.ServerProjectileHit(info);
	}

	// Token: 0x04004A24 RID: 18980
	public float createOnImpactChance;

	// Token: 0x04004A25 RID: 18981
	public global::GameObjectRef createOnImpact = new global::GameObjectRef();

	// Token: 0x04004A26 RID: 18982
	public float spreadAngle = 30f;

	// Token: 0x04004A27 RID: 18983
	public float spreadVelocityMin = 1f;

	// Token: 0x04004A28 RID: 18984
	public float spreadVelocityMax = 3f;

	// Token: 0x04004A29 RID: 18985
	public int numToCreateChances = 1;
}
