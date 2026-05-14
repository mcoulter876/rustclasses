using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000C58 RID: 3160
public class ItemModProjectileRagdoll : global::ItemModProjectileMod
{
	// Token: 0x06005BF0 RID: 23536 RVA: 0x00208974 File Offset: 0x00206B74
	public override void ServerProjectileHit(global::HitInfo info)
	{
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(info.HitPositionWorld, this.radius, list, 131072, QueryTriggerInteraction.Collide);
		foreach (global::BasePlayer basePlayer in list)
		{
			if (basePlayer.isServer && !basePlayer.IsDead() && !basePlayer.InSafeZone())
			{
				Vector3 b;
				if (info.HitEntity == basePlayer)
				{
					b = info.ProjectileVelocity * this.velocityInheritFactor;
				}
				else
				{
					b = (basePlayer.transform.position - info.HitPositionWorld + Vector3.up).normalized * 7.5f;
				}
				basePlayer.Ragdoll(basePlayer.GetWorldVelocity() + b, true, false, false, null);
			}
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x04004A22 RID: 18978
	public float radius = 0.5f;

	// Token: 0x04004A23 RID: 18979
	public float velocityInheritFactor = 0.25f;
}
