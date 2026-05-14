using System;
using UnityEngine;

// Token: 0x02000D8B RID: 3467
public class EnvironmentVolumeCheck : global::PrefabAttribute
{
	// Token: 0x06006093 RID: 24723 RVA: 0x00224278 File Offset: 0x00222478
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0f, 0.5f, 1f);
		Gizmos.DrawWireCube(this.Center, this.Size);
	}

	// Token: 0x06006094 RID: 24724 RVA: 0x002242C4 File Offset: 0x002224C4
	public bool Check(OBB obb)
	{
		return !global::EnvironmentManager.Check(obb, this.Type);
	}

	// Token: 0x06006095 RID: 24725 RVA: 0x002242D8 File Offset: 0x002224D8
	protected override Type GetIndexedType()
	{
		return typeof(global::EnvironmentVolumeCheck);
	}

	// Token: 0x04004FBB RID: 20411
	[InspectorFlags]
	public global::EnvironmentType Type = global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels;

	// Token: 0x04004FBC RID: 20412
	public Vector3 Center = Vector3.zero;

	// Token: 0x04004FBD RID: 20413
	public Vector3 Size = Vector3.one;
}
