using System;
using UnityEngine;

// Token: 0x020005CB RID: 1483
public class ModelConditionTest_RampLow : global::ModelConditionTest
{
	// Token: 0x06003F51 RID: 16209 RVA: 0x0017FA48 File Offset: 0x0017DC48
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(0f, 0.375f, 0f), new Vector3(3f, 0.75f, 3f));
	}

	// Token: 0x06003F52 RID: 16210 RVA: 0x0017FA9C File Offset: 0x0017DC9C
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink("ramp/sockets/block-male/1");
		return entityLink != null && !entityLink.IsEmpty();
	}

	// Token: 0x04002BA7 RID: 11175
	private const string socket = "ramp/sockets/block-male/1";
}
