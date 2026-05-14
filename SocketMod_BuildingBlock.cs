using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005E6 RID: 1510
public class SocketMod_BuildingBlock : global::SocketMod
{
	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06003FAA RID: 16298 RVA: 0x00181320 File Offset: 0x0017F520
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::ConstructionErrors.MustPlaceOnConstruction;
		}
	}

	// Token: 0x06003FAB RID: 16299 RVA: 0x00181328 File Offset: 0x0017F528
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 pos = place.position + place.rotation * this.worldPosition;
		bool contained = this.GetContained(pos);
		return (contained && this.wantsCollide) || (!contained && !this.wantsCollide);
	}

	// Token: 0x06003FAC RID: 16300 RVA: 0x00181378 File Offset: 0x0017F578
	protected virtual bool GetContained(Vector3 pos)
	{
		List<global::BuildingBlock> list = Pool.Get<List<global::BuildingBlock>>();
		global::Vis.Entities<global::BuildingBlock>(pos, this.sphereRadius, list, this.layerMask.value, this.queryTriggers);
		bool result = list.Count > 0;
		Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
		return result;
	}

	// Token: 0x04002C17 RID: 11287
	public float sphereRadius = 1f;

	// Token: 0x04002C18 RID: 11288
	public LayerMask layerMask;

	// Token: 0x04002C19 RID: 11289
	public QueryTriggerInteraction queryTriggers;

	// Token: 0x04002C1A RID: 11290
	public bool wantsCollide;
}
