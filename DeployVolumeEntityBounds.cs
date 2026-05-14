using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A84 RID: 2692
public class DeployVolumeEntityBounds : global::DeployVolume
{
	// Token: 0x06005465 RID: 21605 RVA: 0x001E2844 File Offset: 0x001E0A44
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		position += rotation * this.bounds.center;
		return global::DeployVolume.CheckOBB(new OBB(position, this.bounds.size, rotation), this.layers & mask, this);
	}

	// Token: 0x06005466 RID: 21606 RVA: 0x001E2894 File Offset: 0x001E0A94
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		return this.Check(position, rotation, mask);
	}

	// Token: 0x06005467 RID: 21607 RVA: 0x001E28A0 File Offset: 0x001E0AA0
	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		return false;
	}

	// Token: 0x06005468 RID: 21608 RVA: 0x001E28A4 File Offset: 0x001E0AA4
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.bounds = rootObj.GetComponent<global::BaseEntity>().bounds;
	}

	// Token: 0x0400423B RID: 16955
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
