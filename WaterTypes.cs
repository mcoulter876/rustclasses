using System;

// Token: 0x02000BAD RID: 2989
public static class WaterTypes
{
	// Token: 0x170006F6 RID: 1782
	// (get) Token: 0x0600595F RID: 22879 RVA: 0x001FAA68 File Offset: 0x001F8C68
	public static global::ItemDefinition WaterItemDef
	{
		get
		{
			if (global::WaterTypes._waterItemDef == null)
			{
				global::WaterTypes._waterItemDef = global::ItemManager.FindItemDefinition("water");
			}
			return global::WaterTypes._waterItemDef;
		}
	}

	// Token: 0x170006F7 RID: 1783
	// (get) Token: 0x06005960 RID: 22880 RVA: 0x001FAA8C File Offset: 0x001F8C8C
	public static global::ItemDefinition SaltWaterItemDef
	{
		get
		{
			if (global::WaterTypes._saltWaterItemDef == null)
			{
				global::WaterTypes._saltWaterItemDef = global::ItemManager.FindItemDefinition("water.salt");
			}
			return global::WaterTypes._saltWaterItemDef;
		}
	}

	// Token: 0x170006F8 RID: 1784
	// (get) Token: 0x06005961 RID: 22881 RVA: 0x001FAAB0 File Offset: 0x001F8CB0
	public static global::ItemDefinition RadioactiveWaterItemDef
	{
		get
		{
			if (global::WaterTypes._radioactiveWaterItemDef == null)
			{
				global::WaterTypes._radioactiveWaterItemDef = global::ItemManager.FindItemDefinition("water.radioactive");
			}
			return global::WaterTypes._radioactiveWaterItemDef;
		}
	}

	// Token: 0x040046CF RID: 18127
	private static global::ItemDefinition _waterItemDef;

	// Token: 0x040046D0 RID: 18128
	private static global::ItemDefinition _saltWaterItemDef;

	// Token: 0x040046D1 RID: 18129
	private static global::ItemDefinition _radioactiveWaterItemDef;
}
