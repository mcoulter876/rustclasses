using System;
using UnityEngine;

// Token: 0x02000B26 RID: 2854
public static class Radiation
{
	// Token: 0x170006B8 RID: 1720
	// (get) Token: 0x06005663 RID: 22115 RVA: 0x001EAB64 File Offset: 0x001E8D64
	// (set) Token: 0x06005664 RID: 22116 RVA: 0x001EAB6C File Offset: 0x001E8D6C
	[ServerVar]
	public static float materialToRadsRatio
	{
		get
		{
			return global::Radiation.MaterialToRadsRatio;
		}
		set
		{
			global::Radiation.MaterialToRadsRatio = value;
		}
	}

	// Token: 0x170006B9 RID: 1721
	// (get) Token: 0x06005665 RID: 22117 RVA: 0x001EAB74 File Offset: 0x001E8D74
	public static float MaxExposureProtection
	{
		get
		{
			return 0.5f;
		}
	}

	// Token: 0x06005666 RID: 22118 RVA: 0x001EAB7C File Offset: 0x001E8D7C
	public static float GetRadiation(global::Radiation.Tier tier)
	{
		if (tier == global::Radiation.Tier.NONE)
		{
			return 0f;
		}
		if (tier == global::Radiation.Tier.MINIMAL)
		{
			return 2f;
		}
		if (tier == global::Radiation.Tier.LOW)
		{
			return 10f;
		}
		if (tier == global::Radiation.Tier.MEDIUM)
		{
			return 25f;
		}
		if (tier == global::Radiation.Tier.HIGH)
		{
			return 51f;
		}
		return 1f;
	}

	// Token: 0x06005667 RID: 22119 RVA: 0x001EABB4 File Offset: 0x001E8DB4
	public static float GetRadiationAfterProtection(float radiationAmount, float radiationProtection)
	{
		return Mathf.Clamp(radiationAmount - radiationProtection, 0f, radiationAmount);
	}

	// Token: 0x04004496 RID: 17558
	[ServerVar]
	public static bool water_loot_damage = true;

	// Token: 0x04004497 RID: 17559
	[ServerVar]
	public static bool water_inventory_damage = true;

	// Token: 0x04004498 RID: 17560
	public static float MaterialToRadsRatio = 0.0044f;

	// Token: 0x02000B27 RID: 2855
	public enum Tier
	{
		// Token: 0x0400449A RID: 17562
		MINIMAL,
		// Token: 0x0400449B RID: 17563
		LOW,
		// Token: 0x0400449C RID: 17564
		MEDIUM,
		// Token: 0x0400449D RID: 17565
		HIGH,
		// Token: 0x0400449E RID: 17566
		NONE
	}
}
