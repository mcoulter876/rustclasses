using System;

// Token: 0x020005C9 RID: 1481
public class ModelConditionTest_Outside : global::ModelConditionTest
{
	// Token: 0x06003F4B RID: 16203 RVA: 0x0017F988 File Offset: 0x0017DB88
	public override bool DoTest(global::BaseEntity ent)
	{
		return global::ModelConditionTest_Outside.CheckCondition(ent);
	}

	// Token: 0x06003F4C RID: 16204 RVA: 0x0017F990 File Offset: 0x0017DB90
	public static bool CheckCondition(global::BaseEntity ent)
	{
		return ent.IsOutside(ent.WorldSpaceBounds().GetPoint(0f, 1f, 0f));
	}
}
