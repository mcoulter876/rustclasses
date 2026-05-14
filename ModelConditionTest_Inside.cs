using System;

// Token: 0x020005C8 RID: 1480
public class ModelConditionTest_Inside : global::ModelConditionTest
{
	// Token: 0x06003F49 RID: 16201 RVA: 0x0017F974 File Offset: 0x0017DB74
	public override bool DoTest(global::BaseEntity ent)
	{
		return !global::ModelConditionTest_Outside.CheckCondition(ent);
	}
}
