using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A88 RID: 2696
public class DeployVolumeSphere : global::DeployVolume
{
	// Token: 0x06005478 RID: 21624 RVA: 0x001E2D30 File Offset: 0x001E0F30
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		position += rotation * (this.worldRotation * this.center + this.worldPosition);
		return global::DeployVolume.CheckSphere(position, this.radius, this.layers & mask, this);
	}

	// Token: 0x06005479 RID: 21625 RVA: 0x001E2D88 File Offset: 0x001E0F88
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		return this.Check(position, rotation, mask);
	}

	// Token: 0x0600547A RID: 21626 RVA: 0x001E2D94 File Offset: 0x001E0F94
	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		position += rotation * (this.worldRotation * this.center + this.worldPosition);
		return (this.layers & mask) != 0 && Vector3.Distance(position, obb.ClosestPoint(position)) <= this.radius;
	}

	// Token: 0x04004240 RID: 16960
	public Vector3 center = Vector3.zero;

	// Token: 0x04004241 RID: 16961
	public float radius = 0.5f;
}
