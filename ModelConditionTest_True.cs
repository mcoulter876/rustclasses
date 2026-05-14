using System;

// Token: 0x020005D6 RID: 1494
public class ModelConditionTest_True : global::ModelConditionTest
{
	// Token: 0x06003F6E RID: 16238 RVA: 0x001802F8 File Offset: 0x0017E4F8
	public override bool DoTest(global::BaseEntity ent)
	{
		return this.reference.RunTests(ent);
	}

	// Token: 0x04002BE7 RID: 11239
	public global::ConditionalModel reference;
}
