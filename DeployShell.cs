using System;
using UnityEngine;

// Token: 0x02000A7F RID: 2687
public class DeployShell : global::PrefabAttribute
{
	// Token: 0x06005447 RID: 21575 RVA: 0x001E212C File Offset: 0x001E032C
	public OBB WorldSpaceBounds(Transform transform)
	{
		return new OBB(transform.position, transform.lossyScale, transform.rotation, this.bounds);
	}

	// Token: 0x06005448 RID: 21576 RVA: 0x001E214C File Offset: 0x001E034C
	public float LineOfSightPadding()
	{
		return 0.025f;
	}

	// Token: 0x06005449 RID: 21577 RVA: 0x001E2154 File Offset: 0x001E0354
	protected override Type GetIndexedType()
	{
		return typeof(global::DeployShell);
	}

	// Token: 0x04004229 RID: 16937
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
