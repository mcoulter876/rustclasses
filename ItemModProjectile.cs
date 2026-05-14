using System;
using Rust;
using UnityEngine;

// Token: 0x02000C53 RID: 3155
public class ItemModProjectile : MonoBehaviour
{
	// Token: 0x06005BDE RID: 23518 RVA: 0x00208374 File Offset: 0x00206574
	public float GetRandomVelocity()
	{
		return this.projectileVelocity + UnityEngine.Random.Range(-this.projectileVelocitySpread, this.projectileVelocitySpread);
	}

	// Token: 0x06005BDF RID: 23519 RVA: 0x00208390 File Offset: 0x00206590
	public float GetSpreadScalar()
	{
		if (this.useCurve)
		{
			return this.spreadScalar.Evaluate(UnityEngine.Random.Range(0f, 1f));
		}
		return 1f;
	}

	// Token: 0x06005BE0 RID: 23520 RVA: 0x002083BC File Offset: 0x002065BC
	public float GetIndexedSpreadScalar(int shotIndex, int maxShots)
	{
		float time;
		if (shotIndex != -1)
		{
			float num = 1f / (float)maxShots;
			time = (float)shotIndex * num;
		}
		else
		{
			time = UnityEngine.Random.Range(0f, 1f);
		}
		return this.spreadScalar.Evaluate(time);
	}

	// Token: 0x06005BE1 RID: 23521 RVA: 0x00208400 File Offset: 0x00206600
	public float GetAverageVelocity()
	{
		return this.projectileVelocity;
	}

	// Token: 0x06005BE2 RID: 23522 RVA: 0x00208408 File Offset: 0x00206608
	public float GetMinVelocity()
	{
		return this.projectileVelocity - this.projectileVelocitySpread;
	}

	// Token: 0x06005BE3 RID: 23523 RVA: 0x00208418 File Offset: 0x00206618
	public float GetMaxVelocity()
	{
		return this.projectileVelocity + this.projectileVelocitySpread;
	}

	// Token: 0x06005BE4 RID: 23524 RVA: 0x00208428 File Offset: 0x00206628
	public bool IsAmmo(AmmoTypes ammo)
	{
		return (this.ammoType & ammo) > (AmmoTypes)0;
	}

	// Token: 0x06005BE5 RID: 23525 RVA: 0x00208438 File Offset: 0x00206638
	public virtual void ServerProjectileHit(global::HitInfo info)
	{
		if (this.mods == null)
		{
			return;
		}
		foreach (global::ItemModProjectileMod itemModProjectileMod in this.mods)
		{
			if (!(itemModProjectileMod == null))
			{
				itemModProjectileMod.ServerProjectileHit(info);
			}
		}
	}

	// Token: 0x06005BE6 RID: 23526 RVA: 0x00208478 File Offset: 0x00206678
	public virtual void ServerProjectileHitEntity(global::HitInfo hitInfo)
	{
		if (this.mods == null)
		{
			return;
		}
		foreach (global::ItemModProjectileMod itemModProjectileMod in this.mods)
		{
			if (!(itemModProjectileMod == null))
			{
				itemModProjectileMod.ServerProjectileHitEntity(hitInfo);
			}
		}
	}

	// Token: 0x06005BE7 RID: 23527 RVA: 0x002084B8 File Offset: 0x002066B8
	public global::GameObjectRef GetOverrideProjectile(global::BaseEntity firingFrom)
	{
		foreach (global::ItemModProjectile.SkinOverride skinOverride in this.SkinOverrides)
		{
			if (skinOverride.SkinnedWeapon.resourceID == firingFrom.prefabID)
			{
				return skinOverride.OverrideProjectile;
			}
		}
		return this.projectileObject;
	}

	// Token: 0x04004A08 RID: 18952
	public global::GameObjectRef projectileObject = new global::GameObjectRef();

	// Token: 0x04004A09 RID: 18953
	public global::ItemModProjectileMod[] mods;

	// Token: 0x04004A0A RID: 18954
	public AmmoTypes ammoType;

	// Token: 0x04004A0B RID: 18955
	public AmmoSubTypes ammoSubType;

	// Token: 0x04004A0C RID: 18956
	public int numProjectiles = 1;

	// Token: 0x04004A0D RID: 18957
	public float projectileSpread;

	// Token: 0x04004A0E RID: 18958
	public float projectileVelocity = 100f;

	// Token: 0x04004A0F RID: 18959
	public float projectileVelocitySpread;

	// Token: 0x04004A10 RID: 18960
	public bool useCurve;

	// Token: 0x04004A11 RID: 18961
	public AnimationCurve spreadScalar;

	// Token: 0x04004A12 RID: 18962
	public global::GameObjectRef attackEffectOverride;

	// Token: 0x04004A13 RID: 18963
	public float barrelConditionLoss;

	// Token: 0x04004A14 RID: 18964
	public string category = "bullet";

	// Token: 0x04004A15 RID: 18965
	public global::ItemModProjectile.SkinOverride[] SkinOverrides = new global::ItemModProjectile.SkinOverride[0];

	// Token: 0x02000C54 RID: 3156
	[Serializable]
	public struct SkinOverride
	{
		// Token: 0x04004A16 RID: 18966
		public global::GameObjectRef SkinnedWeapon;

		// Token: 0x04004A17 RID: 18967
		public global::GameObjectRef OverrideProjectile;
	}
}
