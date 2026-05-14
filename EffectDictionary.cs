using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000A8E RID: 2702
public class EffectDictionary
{
	// Token: 0x06005486 RID: 21638 RVA: 0x001E2F64 File Offset: 0x001E1164
	public static string GetParticle(string impactType, string materialName)
	{
		return global::EffectDictionary.LookupEffect("impacts", impactType, materialName);
	}

	// Token: 0x06005487 RID: 21639 RVA: 0x001E2F74 File Offset: 0x001E1174
	public static string GetParticle(Rust.DamageType damageType, string materialName)
	{
		switch (damageType)
		{
		case Rust.DamageType.Bullet:
			return global::EffectDictionary.GetParticle("bullet", materialName);
		case Rust.DamageType.Slash:
			return global::EffectDictionary.GetParticle("slash", materialName);
		case Rust.DamageType.Blunt:
			return global::EffectDictionary.GetParticle("blunt", materialName);
		case Rust.DamageType.Fall:
		case Rust.DamageType.Radiation:
		case Rust.DamageType.Bite:
			break;
		case Rust.DamageType.Stab:
			return global::EffectDictionary.GetParticle("stab", materialName);
		default:
			if (damageType == Rust.DamageType.Arrow)
			{
				return global::EffectDictionary.GetParticle("bullet", materialName);
			}
			if (damageType == Rust.DamageType.Paintball)
			{
				return global::EffectDictionary.GetParticle("paintball", materialName);
			}
			break;
		}
		return global::EffectDictionary.GetParticle("blunt", materialName);
	}

	// Token: 0x06005488 RID: 21640 RVA: 0x001E3008 File Offset: 0x001E1208
	public static string GetDecal(string impactType, string materialName)
	{
		return global::EffectDictionary.LookupEffect("decals", impactType, materialName);
	}

	// Token: 0x06005489 RID: 21641 RVA: 0x001E3018 File Offset: 0x001E1218
	public static string GetDecal(Rust.DamageType damageType, string materialName)
	{
		switch (damageType)
		{
		case Rust.DamageType.Bullet:
			return global::EffectDictionary.GetDecal("bullet", materialName);
		case Rust.DamageType.Slash:
			return global::EffectDictionary.GetDecal("slash", materialName);
		case Rust.DamageType.Blunt:
			return global::EffectDictionary.GetDecal("blunt", materialName);
		case Rust.DamageType.Fall:
		case Rust.DamageType.Radiation:
		case Rust.DamageType.Bite:
			break;
		case Rust.DamageType.Stab:
			return global::EffectDictionary.GetDecal("stab", materialName);
		default:
			if (damageType == Rust.DamageType.Arrow)
			{
				return global::EffectDictionary.GetDecal("bullet", materialName);
			}
			if (damageType == Rust.DamageType.Paintball)
			{
				return global::EffectDictionary.GetDecal("paintball", materialName);
			}
			break;
		}
		return global::EffectDictionary.GetDecal("blunt", materialName);
	}

	// Token: 0x0600548A RID: 21642 RVA: 0x001E30AC File Offset: 0x001E12AC
	public static string GetDisplacement(string impactType, string materialName)
	{
		return global::EffectDictionary.LookupEffect("displacement", impactType, materialName);
	}

	// Token: 0x0600548B RID: 21643 RVA: 0x001E30BC File Offset: 0x001E12BC
	private static string LookupEffect(string category, string effect, string material)
	{
		if (global::EffectDictionary.effectDictionary == null)
		{
			global::EffectDictionary.effectDictionary = global::GameManifest.LoadEffectDictionary();
		}
		string format = "assets/bundled/prefabs/fx/{0}/{1}/{2}";
		string[] array;
		if (!global::EffectDictionary.effectDictionary.TryGetValue(global::StringFormatCache.Get(format, category, effect, material), out array) && !global::EffectDictionary.effectDictionary.TryGetValue(global::StringFormatCache.Get(format, category, effect, "generic"), out array))
		{
			return string.Empty;
		}
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	// Token: 0x04004248 RID: 16968
	private static Dictionary<string, string[]> effectDictionary;
}
