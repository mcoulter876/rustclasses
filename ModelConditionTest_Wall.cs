using System;

// Token: 0x020005D8 RID: 1496
public class ModelConditionTest_Wall : global::ModelConditionTest
{
	// Token: 0x06003F72 RID: 16242 RVA: 0x00180370 File Offset: 0x0017E570
	public override bool DoTest(global::BaseEntity ent)
	{
		return !global::ModelConditionTest_WallTriangleLeft.CheckCondition(ent) && !global::ModelConditionTest_WallTriangleRight.CheckCondition(ent);
	}
}
