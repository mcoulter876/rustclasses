using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using UnityEngine;

// Token: 0x020005E7 RID: 1511
public class SocketMod_EntityCheck : global::SocketMod
{
	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x06003FAE RID: 16302 RVA: 0x001813D0 File Offset: 0x0017F5D0
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::ConstructionErrors.InvalidEntity;
		}
	}

	// Token: 0x06003FAF RID: 16303 RVA: 0x001813D8 File Offset: 0x0017F5D8
	public override bool DoCheck(global::Construction.Placement place)
	{
		bool result = !this.wantsCollide;
		Vector3 position = place.position + place.rotation * this.worldPosition;
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, this.sphereRadius, list, this.layerMask.value, this.queryTriggers);
		using (List<global::BaseEntity>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::BaseEntity ent = enumerator.Current;
				bool flag = this.entityTypes.Any((global::BaseEntity x) => x.prefabID == ent.prefabID);
				if (flag && this.wantsCollide)
				{
					result = true;
					break;
				}
				if (flag && !this.wantsCollide)
				{
					result = false;
					break;
				}
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return result;
	}

	// Token: 0x04002C1B RID: 11291
	public float sphereRadius = 1f;

	// Token: 0x04002C1C RID: 11292
	public LayerMask layerMask;

	// Token: 0x04002C1D RID: 11293
	public QueryTriggerInteraction queryTriggers;

	// Token: 0x04002C1E RID: 11294
	public global::BaseEntity[] entityTypes;

	// Token: 0x04002C1F RID: 11295
	public bool wantsCollide;
}
