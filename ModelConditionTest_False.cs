using System;

// Token: 0x020005C6 RID: 1478
public class ModelConditionTest_False : global::ModelConditionTest
{
	// Token: 0x06003F43 RID: 16195 RVA: 0x0017F784 File Offset: 0x0017D984
	public override bool DoTest(global::BaseEntity ent)
	{
		return !this.reference.RunTests(ent);
	}

	// Token: 0x04002B9D RID: 11165
	public global::ConditionalModel reference;
}
