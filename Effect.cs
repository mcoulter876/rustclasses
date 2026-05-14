using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000700 RID: 1792
public class Effect : EffectData
{
	// Token: 0x06004348 RID: 17224 RVA: 0x00194544 File Offset: 0x00192744
	public Effect()
	{
	}

	// Token: 0x06004349 RID: 17225 RVA: 0x0019454C File Offset: 0x0019274C
	public Effect(string effectName, Vector3 posWorld, Vector3 normWorld, Connection sourceConnection = null)
	{
		this.Init(global::Effect.Type.Generic, posWorld, normWorld, sourceConnection);
		this.pooledString = effectName;
	}

	// Token: 0x0600434A RID: 17226 RVA: 0x00194568 File Offset: 0x00192768
	public Effect(string effectName, global::BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null)
	{
		this.Init(global::Effect.Type.Generic, ent, boneID, posLocal, normLocal, sourceConnection);
		this.pooledString = effectName;
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x00194588 File Offset: 0x00192788
	public void Init(global::Effect.Type fxtype, global::BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null)
	{
		this.Clear();
		this.type = (uint)fxtype;
		this.attached = true;
		this.origin = posLocal;
		this.normal = normLocal;
		if (ent != null && !ent.IsValid())
		{
			Debug.LogWarning("Effect.Init - invalid entity");
		}
		this.entity = (ent.IsValid() ? ent.net.ID : default(NetworkableId));
		this.source = ((sourceConnection != null) ? sourceConnection.userid : 0UL);
		this.bone = boneID;
	}

	// Token: 0x0600434C RID: 17228 RVA: 0x00194614 File Offset: 0x00192814
	public void Init(global::Effect.Type fxtype, Vector3 posWorld, Vector3 normWorld, Connection sourceConnection = null)
	{
		this.Clear();
		this.type = (uint)fxtype;
		this.attached = false;
		this.worldPos = posWorld;
		this.origin = posWorld;
		this.worldNrm = normWorld;
		this.normal = normWorld;
		this.source = ((sourceConnection != null) ? sourceConnection.userid : 0UL);
	}

	// Token: 0x0600434D RID: 17229 RVA: 0x0019466C File Offset: 0x0019286C
	public void Clear()
	{
		this.type = 0U;
		this.pooledstringid = 0U;
		this.number = 0;
		this.origin = default(Vector3);
		this.normal = default(Vector3);
		this.scale = 0f;
		this.entity = default(NetworkableId);
		this.bone = 0U;
		this.source = 0UL;
		this.distanceOverride = 0f;
		this.upDir = Vector3.zero;
		this.worldPos = Vector3.zero;
		this.worldNrm = Vector3.zero;
		this.attached = false;
		this.transform = null;
		this.gameObject = null;
		this.pooledString = null;
		this.broadcast = false;
		this.targets = null;
	}

	// Token: 0x04003079 RID: 12409
	public Vector3 upDir;

	// Token: 0x0400307A RID: 12410
	public Vector3 worldPos;

	// Token: 0x0400307B RID: 12411
	public Vector3 worldNrm;

	// Token: 0x0400307C RID: 12412
	public bool attached;

	// Token: 0x0400307D RID: 12413
	public Transform transform;

	// Token: 0x0400307E RID: 12414
	public GameObject gameObject;

	// Token: 0x0400307F RID: 12415
	public string pooledString;

	// Token: 0x04003080 RID: 12416
	public bool broadcast;

	// Token: 0x04003081 RID: 12417
	public List<Connection> targets;

	// Token: 0x04003082 RID: 12418
	private static global::Effect reusableInstance = new global::Effect();

	// Token: 0x02000701 RID: 1793
	public enum Type : uint
	{
		// Token: 0x04003084 RID: 12420
		Generic,
		// Token: 0x04003085 RID: 12421
		Projectile,
		// Token: 0x04003086 RID: 12422
		GenericGlobal,
		// Token: 0x04003087 RID: 12423
		PaintballSplat
	}

	// Token: 0x02000702 RID: 1794
	public static class client
	{
		// Token: 0x0600434F RID: 17231 RVA: 0x00194730 File Offset: 0x00192930
		public static void Run(global::Effect.Type fxtype, global::BaseEntity ent, uint boneID = 0U, Vector3 posLocal = default(Vector3), Vector3 normLocal = default(Vector3))
		{
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x00194734 File Offset: 0x00192934
		public static void Run(string strName, global::BaseEntity ent, uint boneID = 0U, Vector3 posLocal = default(Vector3), Vector3 normLocal = default(Vector3), global::Effect.Type effectType = global::Effect.Type.Generic, int number = 0)
		{
			string.IsNullOrEmpty(strName);
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x00194740 File Offset: 0x00192940
		public static void Run(global::Effect.Type fxtype, Vector3 posWorld = default(Vector3), Vector3 normWorld = default(Vector3), Vector3 up = default(Vector3))
		{
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x00194744 File Offset: 0x00192944
		public static void Run(string strName, Vector3 posWorld = default(Vector3), Vector3 normWorld = default(Vector3), Vector3 up = default(Vector3), global::Effect.Type overrideType = global::Effect.Type.Generic, int number = 0)
		{
			string.IsNullOrEmpty(strName);
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x00194750 File Offset: 0x00192950
		public static void Run(string strName, GameObject obj)
		{
			string.IsNullOrEmpty(strName);
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x0019475C File Offset: 0x0019295C
		public static void DoAdditiveImpactEffect(global::HitInfo info, string effectName)
		{
			if (info.HitEntity.IsValid())
			{
				global::Effect.client.Run(effectName, info.HitEntity, info.HitBone, info.HitPositionLocal + info.HitNormalLocal * 0.1f, info.HitNormalLocal, global::Effect.Type.Generic, 0);
				return;
			}
			global::Effect.client.Run(effectName, info.HitPositionWorld + info.HitNormalWorld * 0.1f, info.HitNormalWorld, default(Vector3), global::Effect.Type.Generic, 0);
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x001947E0 File Offset: 0x001929E0
		private static bool CanPlayImpactEffect(global::HitInfo info)
		{
			return !(global::TerrainMeta.WaterMap != null) || info.HitMaterial == global::Projectile.WaterMaterialID() || info.HitMaterial == global::Projectile.FleshMaterialID() || !global::WaterLevel.Test(info.HitPositionWorld, false, false, null);
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x0019481C File Offset: 0x00192A1C
		private static global::Effect.Type GetOverrideType(global::HitInfo info)
		{
			return global::Effect.Type.Generic;
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x00194820 File Offset: 0x00192A20
		private static void HandleAdditiveEffects(global::HitInfo info)
		{
			if (info.damageTypes.Has(Rust.DamageType.Explosion))
			{
				global::Effect.client.DoAdditiveImpactEffect(info, "assets/bundled/prefabs/fx/impacts/additive/explosion.prefab");
			}
			if (info.damageTypes.Has(Rust.DamageType.Heat))
			{
				global::Effect.client.DoAdditiveImpactEffect(info, "assets/bundled/prefabs/fx/impacts/additive/fire.prefab");
			}
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x00194858 File Offset: 0x00192A58
		public static void ImpactEffect(global::HitInfo info, string customEffect = null)
		{
			if (!info.DoHitEffects)
			{
				return;
			}
			if (!global::Effect.client.CanPlayImpactEffect(info))
			{
				return;
			}
			int number = 0;
			global::Effect.Type overrideType = global::Effect.client.GetOverrideType(info);
			string materialName = global::StringPool.Get(info.HitMaterial);
			global::AttackEntity attackEntity = info.WeaponPrefab as global::AttackEntity;
			Rust.DamageType damageType;
			if (attackEntity != null)
			{
				damageType = attackEntity.GetDamageTypeForEffect(info);
				number = attackEntity.GetImpactEffectNumberValue(info);
			}
			else
			{
				damageType = info.damageTypes.GetMajorityDamageType();
			}
			string strName = customEffect ?? global::EffectDictionary.GetParticle(damageType, materialName);
			string decal = global::EffectDictionary.GetDecal(damageType, materialName);
			if (info.HitEntity.IsValid())
			{
				if (customEffect == null)
				{
					global::GameObjectRef impactEffect = info.HitEntity.GetImpactEffect(info);
					if (impactEffect.isValid)
					{
						strName = impactEffect.resourcePath;
					}
				}
				global::Effect.client.Run(strName, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, overrideType, number);
				if (info.DoDecals)
				{
					global::Effect.client.Run(decal, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, overrideType, number);
				}
			}
			else
			{
				global::Effect.client.Run(strName, info.HitPositionWorld, info.HitNormalWorld, default(Vector3), overrideType, number);
				global::Effect.client.Run(decal, info.HitPositionWorld, info.HitNormalWorld, default(Vector3), overrideType, number);
			}
			global::BaseMelee baseMelee = info.WeaponPrefab as global::BaseMelee;
			if (baseMelee != null)
			{
				string strikeEffectPath = baseMelee.GetStrikeEffectPath(materialName);
				if (info.HitEntity.IsValid())
				{
					global::Effect.client.Run(strikeEffectPath, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, global::Effect.Type.Generic, 0);
				}
				else
				{
					global::Effect.client.Run(strikeEffectPath, info.HitPositionWorld, info.HitNormalWorld, default(Vector3), global::Effect.Type.Generic, 0);
				}
			}
			global::Effect.client.HandleAdditiveEffects(info);
		}
	}

	// Token: 0x02000703 RID: 1795
	public static class server
	{
		// Token: 0x06004359 RID: 17241 RVA: 0x00194A00 File Offset: 0x00192C00
		public static void Run(global::Effect.Type fxtype, global::BaseEntity ent, uint boneID = 0U, Vector3 posLocal = default(Vector3), Vector3 normLocal = default(Vector3), Connection sourceConnection = null, bool broadcast = false, List<Connection> targets = null, int number = 0)
		{
			global::Effect.reusableInstance.Init(fxtype, ent, boneID, posLocal, normLocal, sourceConnection);
			global::Effect.reusableInstance.broadcast = broadcast;
			global::Effect.reusableInstance.targets = targets;
			global::Effect.reusableInstance.number = number;
			global::EffectNetwork.Send(global::Effect.reusableInstance);
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x00194A50 File Offset: 0x00192C50
		public static void Run(string strName, global::BaseEntity ent, uint boneID = 0U, Vector3 posLocal = default(Vector3), Vector3 normLocal = default(Vector3), Connection sourceConnection = null, bool broadcast = false, List<Connection> targets = null, int number = 0, global::Effect.Type type = global::Effect.Type.Generic)
		{
			if (string.IsNullOrEmpty(strName))
			{
				return;
			}
			global::Effect.reusableInstance.Init(type, ent, boneID, posLocal, normLocal, sourceConnection);
			global::Effect.reusableInstance.pooledString = strName;
			global::Effect.reusableInstance.broadcast = broadcast;
			global::Effect.reusableInstance.targets = targets;
			global::Effect.reusableInstance.number = number;
			global::EffectNetwork.Send(global::Effect.reusableInstance);
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x00194AB4 File Offset: 0x00192CB4
		public static void Run(global::Effect.Type fxtype, Vector3 posWorld = default(Vector3), Vector3 normWorld = default(Vector3), Connection sourceConnection = null, bool broadcast = false, List<Connection> targets = null, int number = 0)
		{
			global::Effect.reusableInstance.Init(fxtype, posWorld, normWorld, sourceConnection);
			global::Effect.reusableInstance.broadcast = broadcast;
			global::Effect.reusableInstance.targets = targets;
			global::Effect.reusableInstance.number = number;
			global::EffectNetwork.Send(global::Effect.reusableInstance);
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x00194AF4 File Offset: 0x00192CF4
		public static void Run(string strName, Vector3 posWorld = default(Vector3), Vector3 normWorld = default(Vector3), Connection sourceConnection = null, bool broadcast = false, List<Connection> targets = null, int number = 0, global::Effect.Type type = global::Effect.Type.Generic)
		{
			if (string.IsNullOrEmpty(strName))
			{
				return;
			}
			global::Effect.reusableInstance.Init(type, posWorld, normWorld, sourceConnection);
			global::Effect.reusableInstance.pooledString = strName;
			global::Effect.reusableInstance.broadcast = broadcast;
			global::Effect.reusableInstance.targets = targets;
			global::Effect.reusableInstance.number = number;
			global::EffectNetwork.Send(global::Effect.reusableInstance);
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x00194B54 File Offset: 0x00192D54
		public static void DoAdditiveImpactEffect(global::HitInfo info, string effectName)
		{
			if (info.HitEntity.IsValid())
			{
				global::Effect.server.Run(effectName, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted, false, null, 0, global::Effect.Type.Generic);
				return;
			}
			global::Effect.server.Run(effectName, info.HitPositionWorld, info.HitNormalWorld, info.Predicted, false, null, 0, global::Effect.Type.Generic);
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x00194BB4 File Offset: 0x00192DB4
		private static bool CanPlayImpactEffect(global::HitInfo info)
		{
			return !(global::TerrainMeta.WaterMap != null) || info.HitMaterial == global::Projectile.WaterMaterialID() || info.HitMaterial == global::Projectile.FleshMaterialID() || !global::WaterLevel.Test(info.HitPositionWorld, false, false, null);
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x00194BF0 File Offset: 0x00192DF0
		private static void HandleAdditiveEffects(global::HitInfo info)
		{
			if (info.damageTypes.Has(Rust.DamageType.Explosion))
			{
				global::Effect.server.DoAdditiveImpactEffect(info, "assets/bundled/prefabs/fx/impacts/additive/explosion.prefab");
			}
			if (info.damageTypes.Has(Rust.DamageType.Heat))
			{
				global::Effect.server.DoAdditiveImpactEffect(info, "assets/bundled/prefabs/fx/impacts/additive/fire.prefab");
			}
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x00194C28 File Offset: 0x00192E28
		private static void HandleWeaponEffects(global::HitInfo info, string materialName)
		{
			if (info.WeaponPrefab)
			{
				global::BaseMelee baseMelee = info.WeaponPrefab as global::BaseMelee;
				if (baseMelee != null)
				{
					string strikeEffectPath = baseMelee.GetStrikeEffectPath(materialName);
					if (info.HitEntity.IsValid())
					{
						global::Effect.server.Run(strikeEffectPath, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted, false, null, 0, global::Effect.Type.Generic);
						return;
					}
					global::Effect.server.Run(strikeEffectPath, info.HitPositionWorld, info.HitNormalWorld, info.Predicted, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x00194CB4 File Offset: 0x00192EB4
		private static bool IsLegalPlacement(global::HitInfo info)
		{
			Bounds bounds = info.HitEntity.bounds;
			float num = info.HitEntity.AntiHackPadding();
			bounds.extents += new Vector3(num, num, num);
			if (!bounds.Contains(info.HitPositionLocal))
			{
				global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
				if (initiatorPlayer != null && initiatorPlayer.GetType() == typeof(global::BasePlayer))
				{
					float num2 = Mathf.Sqrt(bounds.SqrDistance(info.HitPositionLocal));
					if (num2 > ConVar.AntiHack.impact_effect_distance_forgiveness)
					{
						global::AntiHack.Log(initiatorPlayer, global::AntiHackType.EffectHack, string.Format("Tried to run an impact effect outside of entity '{0}' bounds by {1}m", info.HitEntity.ShortPrefabName, num2), true);
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x00194D6C File Offset: 0x00192F6C
		public static void ImpactEffect(global::HitInfo info, string customEffect = null)
		{
			if (Interface.CallHook("OnImpactEffectCreate", info, customEffect) != null)
			{
				return;
			}
			if (info.InitiatorPlayer && info.InitiatorPlayer.limitNetworking)
			{
				return;
			}
			if (!info.DoHitEffects)
			{
				return;
			}
			if (!global::Effect.server.CanPlayImpactEffect(info))
			{
				return;
			}
			string materialName = global::StringPool.Get(info.HitMaterial);
			int number = 0;
			global::Effect.Type type = global::Effect.Type.Generic;
			global::AttackEntity attackEntity = info.WeaponPrefab as global::AttackEntity;
			Rust.DamageType damageType;
			if (attackEntity != null)
			{
				damageType = attackEntity.GetDamageTypeForEffect(info);
				number = info.Weapon.GetImpactEffectNumberValue(info);
				type = info.Weapon.GetEffectType(info);
			}
			else
			{
				damageType = info.damageTypes.GetMajorityDamageType();
			}
			string strName = customEffect ?? global::EffectDictionary.GetParticle(damageType, materialName);
			string decal = global::EffectDictionary.GetDecal(damageType, materialName);
			if (info.HitEntity.IsValid())
			{
				if (customEffect == null)
				{
					global::GameObjectRef impactEffect = info.HitEntity.GetImpactEffect(info);
					if (impactEffect.isValid)
					{
						strName = impactEffect.resourcePath;
					}
				}
				if (!global::Effect.server.IsLegalPlacement(info))
				{
					return;
				}
				global::Effect.server.Run(strName, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted, false, null, number, type);
				global::Effect.server.Run(decal, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted, false, null, number, type);
			}
			else
			{
				global::Effect.server.Run(strName, info.HitPositionWorld, info.HitNormalWorld, info.Predicted, false, null, number, type);
				global::Effect.server.Run(decal, info.HitPositionWorld, info.HitNormalWorld, info.Predicted, false, null, number, type);
			}
			global::Effect.server.HandleWeaponEffects(info, materialName);
			global::Effect.server.HandleAdditiveEffects(info);
		}
	}
}
