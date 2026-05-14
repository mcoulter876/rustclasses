using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020003DC RID: 988
public class GraveyardFence : global::SimpleBuildingBlock
{
	// Token: 0x0600365E RID: 13918 RVA: 0x00157EA8 File Offset: 0x001560A8
	public override void ServerInit()
	{
		base.ServerInit();
		this.UpdatePillars();
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x00157EB8 File Offset: 0x001560B8
	public override void DestroyShared()
	{
		base.DestroyShared();
		List<global::GraveyardFence> list = Pool.Get<List<global::GraveyardFence>>();
		global::Vis.Entities<global::GraveyardFence>(base.transform.position, 5f, list, 2097152, QueryTriggerInteraction.Collide);
		foreach (global::GraveyardFence graveyardFence in list)
		{
			graveyardFence.UpdatePillars();
		}
		Pool.FreeUnmanaged<global::GraveyardFence>(ref list);
	}

	// Token: 0x06003660 RID: 13920 RVA: 0x00157F34 File Offset: 0x00156134
	public virtual void UpdatePillars()
	{
		foreach (BoxCollider boxCollider in this.pillars)
		{
			boxCollider.gameObject.SetActive(true);
			foreach (Collider collider in Physics.OverlapBox(boxCollider.transform.TransformPoint(boxCollider.center), boxCollider.size * 0.5f, boxCollider.transform.rotation, 2097152))
			{
				if (collider.CompareTag("Usable Auxiliary"))
				{
					global::BaseEntity baseEntity = collider.gameObject.ToBaseEntity(false);
					if (!(baseEntity == null) && !base.EqualNetID(baseEntity) && collider != boxCollider)
					{
						boxCollider.gameObject.SetActive(false);
					}
				}
			}
		}
	}

	// Token: 0x040021E9 RID: 8681
	public BoxCollider[] pillars;
}
