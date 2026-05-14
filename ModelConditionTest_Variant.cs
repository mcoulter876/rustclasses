using System;

// Token: 0x020005D7 RID: 1495
public class ModelConditionTest_Variant : global::ModelConditionTest
{
	// Token: 0x06003F70 RID: 16240 RVA: 0x00180310 File Offset: 0x0017E510
	public override bool DoTest(global::BaseEntity ent)
	{
		ulong num = ent.net.ID.Value + this.VariantSeed;
		SeedRandom.Wanghash(ref num);
		SeedRandom.Wanghash(ref num);
		SeedRandom.Wanghash(ref num);
		return num % this.VariantCount == this.VariantIndex;
	}

	// Token: 0x04002BE8 RID: 11240
	public ulong VariantSeed;

	// Token: 0x04002BE9 RID: 11241
	public ulong VariantIndex;

	// Token: 0x04002BEA RID: 11242
	public ulong VariantCount = 3UL;
}
