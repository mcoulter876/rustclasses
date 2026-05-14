using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200067C RID: 1660
public class Projectile : ListComponent<global::Projectile>
{
	// Token: 0x06004134 RID: 16692 RVA: 0x00189124 File Offset: 0x00187324
	private Vector3? GetCustomEffectNormal()
	{
		return null;
	}

	// Token: 0x06004135 RID: 16693 RVA: 0x0018913C File Offset: 0x0018733C
	public void CalculateDamage(global::HitInfo info, global::Projectile.Modifier mod, float scale)
	{
		float num = this.damageMultipliers.Lerp(mod.distanceOffset + mod.distanceScale * this.damageDistances.x, mod.distanceOffset + mod.distanceScale * this.damageDistances.y, info.ProjectileDistance);
		float num2 = scale * (mod.damageOffset + mod.damageScale * num);
		foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
		{
			info.damageTypes.Add(damageTypeEntry.type, damageTypeEntry.amount * num2);
		}
		if (ConVar.Global.developer > 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				" Projectile damage: ",
				info.damageTypes.Total().ToString(),
				" (scalar=",
				num2.ToString(),
				")"
			}));
		}
	}

	// Token: 0x06004136 RID: 16694 RVA: 0x00189248 File Offset: 0x00187448
	public static uint FleshMaterialID()
	{
		if (global::Projectile._fleshMaterialID == 0U)
		{
			global::Projectile._fleshMaterialID = global::StringPool.Get("flesh");
		}
		return global::Projectile._fleshMaterialID;
	}

	// Token: 0x06004137 RID: 16695 RVA: 0x00189268 File Offset: 0x00187468
	public static uint WaterMaterialID()
	{
		if (global::Projectile._waterMaterialID == 0U)
		{
			global::Projectile._waterMaterialID = global::StringPool.Get("Water");
		}
		return global::Projectile._waterMaterialID;
	}

	// Token: 0x06004138 RID: 16696 RVA: 0x00189288 File Offset: 0x00187488
	public static bool IsWaterMaterial(string hitMaterial)
	{
		if (global::Projectile.cachedWaterString == 0U)
		{
			global::Projectile.cachedWaterString = global::StringPool.Get("Water");
		}
		return global::StringPool.Get(hitMaterial) == global::Projectile.cachedWaterString;
	}

	// Token: 0x06004139 RID: 16697 RVA: 0x001892B0 File Offset: 0x001874B0
	public static bool ShouldStopProjectile(RaycastHit hit)
	{
		global::BaseEntity entity = hit.GetEntity();
		return !(entity != null) || entity.ShouldBlockProjectiles();
	}

	// Token: 0x04002E47 RID: 11847
	public const float moveDeltaTime = 0.03125f;

	// Token: 0x04002E48 RID: 11848
	public const float lifeTime = 8f;

	// Token: 0x04002E49 RID: 11849
	[Header("Attributes")]
	public Vector3 initialVelocity;

	// Token: 0x04002E4A RID: 11850
	public float drag;

	// Token: 0x04002E4B RID: 11851
	public float gravityModifier = 1f;

	// Token: 0x04002E4C RID: 11852
	public float thickness;

	// Token: 0x04002E4D RID: 11853
	[Tooltip("Tick this box to be able to change the initial orientation of the projectile")]
	[Header("Orientation")]
	public bool changeInitialOrientation;

	// Token: 0x04002E4E RID: 11854
	[Tooltip("This projectile will raycast for this many units, and then become a projectile. This is typically done for bullets.")]
	public float initialDistance;

	// Token: 0x04002E4F RID: 11855
	public Vector3 initialOrientation;

	// Token: 0x04002E50 RID: 11856
	[Header("Impact Rules")]
	public bool remainInWorld;

	// Token: 0x04002E51 RID: 11857
	[Range(0f, 1f)]
	public float stickProbability = 1f;

	// Token: 0x04002E52 RID: 11858
	[Range(0f, 1f)]
	public float breakProbability;

	// Token: 0x04002E53 RID: 11859
	[Range(0f, 1f)]
	public float conditionLoss;

	// Token: 0x04002E54 RID: 11860
	[Range(0f, 1f)]
	public float ricochetChance;

	// Token: 0x04002E55 RID: 11861
	public float penetrationPower = 1f;

	// Token: 0x04002E56 RID: 11862
	public bool canRefract = true;

	// Token: 0x04002E57 RID: 11863
	public bool penetratesVehicles;

	// Token: 0x04002E58 RID: 11864
	[Range(0f, 1f)]
	public float waterIntegrityLoss = 0.1f;

	// Token: 0x04002E59 RID: 11865
	[Header("Damage")]
	public global::DamageProperties damageProperties;

	// Token: 0x04002E5A RID: 11866
	[Horizontal(2, -1)]
	public global::MinMax damageDistances = new global::MinMax(10f, 100f);

	// Token: 0x04002E5B RID: 11867
	[Horizontal(2, -1)]
	public global::MinMax damageMultipliers = new global::MinMax(1f, 0.8f);

	// Token: 0x04002E5C RID: 11868
	public List<Rust.DamageTypeEntry> damageTypes = new List<Rust.DamageTypeEntry>();

	// Token: 0x04002E5D RID: 11869
	[Header("Rendering")]
	public global::ScaleRenderer rendererToScale;

	// Token: 0x04002E5E RID: 11870
	public global::ScaleRenderer firstPersonRenderer;

	// Token: 0x04002E5F RID: 11871
	public bool createDecals = true;

	// Token: 0x04002E60 RID: 11872
	[FormerlySerializedAs("doDefaultHitEffects")]
	[Header("Effects")]
	public bool doHitEffects = true;

	// Token: 0x04002E61 RID: 11873
	[Header("Audio")]
	public global::SoundDefinition flybySound;

	// Token: 0x04002E62 RID: 11874
	public float flybySoundDistance = 7f;

	// Token: 0x04002E63 RID: 11875
	public global::SoundDefinition closeFlybySound;

	// Token: 0x04002E64 RID: 11876
	public float closeFlybyDistance = 3f;

	// Token: 0x04002E65 RID: 11877
	[Header("Tumble")]
	public float tumbleSpeed;

	// Token: 0x04002E66 RID: 11878
	public Vector3 tumbleAxis = Vector3.right;

	// Token: 0x04002E67 RID: 11879
	[Header("Clientside Custom Impact Effects")]
	public bool playDefaultHitEffects = true;

	// Token: 0x04002E68 RID: 11880
	public global::Projectile.CustomEffectData clientEffectData;

	// Token: 0x04002E69 RID: 11881
	public global::GameObjectRef clientEffectPrefab;

	// Token: 0x04002E6A RID: 11882
	[Header("Swim")]
	public Vector3 swimScale;

	// Token: 0x04002E6B RID: 11883
	public Vector3 swimSpeed;

	// Token: 0x04002E6C RID: 11884
	[NonSerialized]
	public global::BasePlayer owner;

	// Token: 0x04002E6D RID: 11885
	[NonSerialized]
	public global::AttackEntity sourceWeaponPrefab;

	// Token: 0x04002E6E RID: 11886
	[NonSerialized]
	public global::Projectile sourceProjectilePrefab;

	// Token: 0x04002E6F RID: 11887
	[NonSerialized]
	public global::ItemModProjectile mod;

	// Token: 0x04002E70 RID: 11888
	[NonSerialized]
	public int projectileID;

	// Token: 0x04002E71 RID: 11889
	[NonSerialized]
	public int seed;

	// Token: 0x04002E72 RID: 11890
	[NonSerialized]
	public bool clientsideEffect;

	// Token: 0x04002E73 RID: 11891
	[NonSerialized]
	public bool clientsideAttack;

	// Token: 0x04002E74 RID: 11892
	[NonSerialized]
	public float integrity = 1f;

	// Token: 0x04002E75 RID: 11893
	[NonSerialized]
	public float maxDistance = float.PositiveInfinity;

	// Token: 0x04002E76 RID: 11894
	[NonSerialized]
	public global::Projectile.Modifier modifier = global::Projectile.Modifier.Default;

	// Token: 0x04002E77 RID: 11895
	[NonSerialized]
	public bool invisible;

	// Token: 0x04002E78 RID: 11896
	[NonSerialized]
	public bool noHeadshots;

	// Token: 0x04002E79 RID: 11897
	[NonSerialized]
	public bool noGravity;

	// Token: 0x04002E7A RID: 11898
	[NonSerialized]
	public float currentThickness;

	// Token: 0x04002E7B RID: 11899
	[ClientVar(Help = "Should the projectile model attempt to prevent itself being clipped by the camera?", Saved = true)]
	public static bool preventCameraClip = true;

	// Token: 0x04002E7C RID: 11900
	[ClientVar(Help = "Buffer seconds before turning back on the projectile model.")]
	public static float preventCameraClipBufferSeconds = 0.01f;

	// Token: 0x04002E7D RID: 11901
	[ClientVar(Help = "Distance before turning back on the server spawned projectiles model.")]
	public static float serverProjectileCameraClipDistance = 0.3f;

	// Token: 0x04002E7E RID: 11902
	private static uint _fleshMaterialID = 0U;

	// Token: 0x04002E7F RID: 11903
	private static uint _waterMaterialID = 0U;

	// Token: 0x04002E80 RID: 11904
	private static uint cachedWaterString = 0U;

	// Token: 0x0200067D RID: 1661
	public enum EffectMatchMode
	{
		// Token: 0x04002E82 RID: 11906
		None,
		// Token: 0x04002E83 RID: 11907
		Velocity,
		// Token: 0x04002E84 RID: 11908
		InverseVelocity
	}

	// Token: 0x0200067E RID: 1662
	[Serializable]
	public class CustomEffectData
	{
		// Token: 0x04002E85 RID: 11909
		public bool UseCustomEffect;

		// Token: 0x04002E86 RID: 11910
		public global::Projectile.EffectMatchMode MatchMode;
	}

	// Token: 0x0200067F RID: 1663
	public struct Modifier
	{
		// Token: 0x04002E87 RID: 11911
		public float damageScale;

		// Token: 0x04002E88 RID: 11912
		public float damageOffset;

		// Token: 0x04002E89 RID: 11913
		public float distanceScale;

		// Token: 0x04002E8A RID: 11914
		public float distanceOffset;

		// Token: 0x04002E8B RID: 11915
		public static global::Projectile.Modifier Default = new global::Projectile.Modifier
		{
			damageScale = 1f,
			damageOffset = 0f,
			distanceScale = 1f,
			distanceOffset = 0f
		};
	}
}
