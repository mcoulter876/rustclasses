using System;

// Token: 0x020005D4 RID: 1492
public class ModelConditionTest_RoofTriangle : global::ModelConditionTest
{
	// Token: 0x06003F68 RID: 16232 RVA: 0x00180198 File Offset: 0x0017E398
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink("roof/sockets/wall-female");
		return entityLink == null || entityLink.IsEmpty();
	}

	// Token: 0x04002BE2 RID: 11234
	private const string socket = "roof/sockets/wall-female";
}
