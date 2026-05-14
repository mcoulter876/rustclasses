using System;
using UnityEngine;

// Token: 0x02001371 RID: 4977
public struct OccludeeSphere
{
	// Token: 0x170008DB RID: 2267
	// (get) Token: 0x06007236 RID: 29238 RVA: 0x00284F44 File Offset: 0x00283144
	public bool IsRegistered
	{
		get
		{
			return this.id >= 0;
		}
	}

	// Token: 0x06007237 RID: 29239 RVA: 0x00284F54 File Offset: 0x00283154
	public void Invalidate()
	{
		this.id = -1;
		this.state = null;
		this.sphere = default(global::OcclusionCulling.Sphere);
	}

	// Token: 0x06007238 RID: 29240 RVA: 0x00284F70 File Offset: 0x00283170
	public OccludeeSphere(int id)
	{
		this.id = id;
		this.state = ((id < 0) ? null : global::OcclusionCulling.GetStateById(id));
		this.sphere = new global::OcclusionCulling.Sphere(Vector3.zero, 0f);
	}

	// Token: 0x06007239 RID: 29241 RVA: 0x00284FA4 File Offset: 0x002831A4
	public OccludeeSphere(int id, global::OcclusionCulling.Sphere sphere)
	{
		this.id = id;
		this.state = ((id < 0) ? null : global::OcclusionCulling.GetStateById(id));
		this.sphere = sphere;
	}

	// Token: 0x04006BB9 RID: 27577
	public int id;

	// Token: 0x04006BBA RID: 27578
	public global::OccludeeState state;

	// Token: 0x04006BBB RID: 27579
	public global::OcclusionCulling.Sphere sphere;
}
