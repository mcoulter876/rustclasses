using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005F0 RID: 1520
public class SocketMod_PlantCheck : global::SocketMod
{
	// Token: 0x06003FCD RID: 16333 RVA: 0x00181D5C File Offset: 0x0017FF5C
	public override bool DoCheck(global::Construction.Placement place)
	{
		if (!this.CanBePotted && place.transform != null)
		{
			global::PlanterBox planterBox = place.transform.ToBaseEntity(false) as global::PlanterBox;
			if (planterBox != null && planterBox.PlantPot)
			{
				return false;
			}
		}
		Vector3 position = place.position + place.rotation * this.worldPosition;
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, this.sphereRadius, list, this.layerMask.value, this.queryTriggers);
		bool result = !this.wantsCollide;
		foreach (global::BaseEntity baseEntity in list)
		{
			global::GrowableEntity component = baseEntity.GetComponent<global::GrowableEntity>();
			if (component && this.wantsCollide)
			{
				result = true;
				break;
			}
			if (component && !this.wantsCollide)
			{
				result = false;
				break;
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return result;
	}

	// Token: 0x04002C31 RID: 11313
	public bool CanBePotted = true;

	// Token: 0x04002C32 RID: 11314
	public float sphereRadius = 1f;

	// Token: 0x04002C33 RID: 11315
	public LayerMask layerMask;

	// Token: 0x04002C34 RID: 11316
	public QueryTriggerInteraction queryTriggers;

	// Token: 0x04002C35 RID: 11317
	public bool wantsCollide;
}
