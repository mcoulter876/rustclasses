using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000B8F RID: 2959
public class TriggerParentElevator : global::TriggerParentEnclosed
{
	// Token: 0x060058A9 RID: 22697 RVA: 0x001F6054 File Offset: 0x001F4254
	protected override bool IsClipping(global::BaseEntity ent)
	{
		if (this.AllowHorsesToBypassClippingChecks && ent is global::RidableHorse)
		{
			return false;
		}
		if ((this.AllowBikesToBypassClippingChecks && ent is global::Bike) || ent is global::Snowmobile)
		{
			return false;
		}
		if (this.IgnoreParentEntityColliders)
		{
			List<Collider> list = Pool.Get<List<Collider>>();
			global::GamePhysics.OverlapOBB(ent.WorldSpaceBounds(), list, 1218511105, QueryTriggerInteraction.Ignore);
			global::BaseEntity y = base.gameObject.ToBaseEntity(false);
			foreach (Collider collider in list)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity != null))
				{
					return true;
				}
				if (!(baseEntity == y) && baseEntity is global::Elevator)
				{
				}
			}
			Pool.FreeUnmanaged<Collider>(ref list);
			return false;
		}
		return base.IsClipping(ent);
	}

	// Token: 0x04004667 RID: 18023
	public bool AllowHorsesToBypassClippingChecks = true;

	// Token: 0x04004668 RID: 18024
	public bool AllowBikesToBypassClippingChecks = true;

	// Token: 0x04004669 RID: 18025
	public bool IgnoreParentEntityColliders;
}
