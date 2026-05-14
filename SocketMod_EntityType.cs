using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005E9 RID: 1513
public class SocketMod_EntityType : global::SocketMod
{
	// Token: 0x1700049D RID: 1181
	// (get) Token: 0x06003FB3 RID: 16307 RVA: 0x001814E8 File Offset: 0x0017F6E8
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::ConstructionErrors.InvalidEntityType;
		}
	}

	// Token: 0x06003FB4 RID: 16308 RVA: 0x001814F0 File Offset: 0x0017F6F0
	public override string GetDebugErrorMessage()
	{
		return base.GetDebugErrorMessage() + string.Format(" {0}", this.searchType);
	}

	// Token: 0x06003FB5 RID: 16309 RVA: 0x00181510 File Offset: 0x0017F710
	public override bool DoCheck(global::Construction.Placement place)
	{
		bool result = !this.wantsCollide;
		Vector3 position = place.position + place.rotation * this.worldPosition;
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, this.sphereRadius, list, this.layerMask.value, this.queryTriggers);
		foreach (global::BaseEntity baseEntity in list)
		{
			bool flag = baseEntity.GetType().IsAssignableFrom(this.searchType.GetType());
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
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return result;
	}

	// Token: 0x04002C21 RID: 11297
	public float sphereRadius = 1f;

	// Token: 0x04002C22 RID: 11298
	public LayerMask layerMask;

	// Token: 0x04002C23 RID: 11299
	public QueryTriggerInteraction queryTriggers;

	// Token: 0x04002C24 RID: 11300
	public global::BaseEntity searchType;

	// Token: 0x04002C25 RID: 11301
	public bool wantsCollide;
}
