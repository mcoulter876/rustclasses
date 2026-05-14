using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A86 RID: 2694
public class DeployVolumeOBB : global::DeployVolume
{
	// Token: 0x0600546F RID: 21615 RVA: 0x001E2A60 File Offset: 0x001E0C60
	public DeployVolumeOBB(Bounds bounds, LayerMask layers)
	{
		this.bounds = bounds;
		this.layers = layers;
	}

	// Token: 0x06005470 RID: 21616 RVA: 0x001E2A8C File Offset: 0x001E0C8C
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		position += rotation * (this.worldRotation * this.bounds.center + this.worldPosition);
		return global::DeployVolume.CheckOBB(new OBB(position, this.bounds.size, rotation * this.worldRotation), this.layers & mask, this);
	}

	// Token: 0x06005471 RID: 21617 RVA: 0x001E2B00 File Offset: 0x001E0D00
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		position += rotation * (this.worldRotation * this.bounds.center + this.worldPosition);
		return global::DeployVolume.CheckOBB(new OBB(position, this.bounds.size, rotation * this.worldRotation), this.layers & mask, this, types, filterMode, ignoredEntity, ignoreChildrenOfEntity);
	}

	// Token: 0x06005472 RID: 21618 RVA: 0x001E2B7C File Offset: 0x001E0D7C
	protected override bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1)
	{
		position += rotation * (this.worldRotation * this.bounds.center + this.worldPosition);
		OBB obb = new OBB(position, this.bounds.size, rotation * this.worldRotation);
		return (this.layers & mask) != 0 && obb.Intersects(test);
	}

	// Token: 0x0400423E RID: 16958
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
