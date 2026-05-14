using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A83 RID: 2691
public class DeployVolumeCapsule : global::DeployVolume
{
	// Token: 0x06005461 RID: 21601 RVA: 0x001E2698 File Offset: 0x001E0898
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		position += rotation * (this.worldRotation * this.center + this.worldPosition);
		Vector3 start = position + rotation * this.worldRotation * Vector3.up * this.height * 0.5f;
		Vector3 end = position + rotation * this.worldRotation * Vector3.down * this.height * 0.5f;
		return global::DeployVolume.CheckCapsule(start, end, this.radius, this.layers & mask, this);
	}

	// Token: 0x06005462 RID: 21602 RVA: 0x001E2754 File Offset: 0x001E0954
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		position += rotation * (this.worldRotation * this.center + this.worldPosition);
		Vector3 start = position + rotation * this.worldRotation * Vector3.up * this.height * 0.5f;
		Vector3 end = position + rotation * this.worldRotation * Vector3.down * this.height * 0.5f;
		return global::DeployVolume.CheckCapsule(start, end, this.radius, this.layers & mask, this, types, filterMode, ignoredEntity);
	}

	// Token: 0x06005463 RID: 21603 RVA: 0x001E2814 File Offset: 0x001E0A14
	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		return false;
	}

	// Token: 0x04004238 RID: 16952
	public Vector3 center = Vector3.zero;

	// Token: 0x04004239 RID: 16953
	public float radius = 0.5f;

	// Token: 0x0400423A RID: 16954
	public float height = 1f;
}
