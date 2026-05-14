using System;
using UnityEngine;

// Token: 0x020005CA RID: 1482
public class ModelConditionTest_RampHigh : global::ModelConditionTest
{
	// Token: 0x06003F4E RID: 16206 RVA: 0x0017F9C8 File Offset: 0x0017DBC8
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(0f, 0.75f, 0f), new Vector3(3f, 1.5f, 3f));
	}

	// Token: 0x06003F4F RID: 16207 RVA: 0x0017FA1C File Offset: 0x0017DC1C
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink("ramp/sockets/block-male/1");
		return entityLink != null && entityLink.IsEmpty();
	}

	// Token: 0x04002BA6 RID: 11174
	private const string socket = "ramp/sockets/block-male/1";
}
