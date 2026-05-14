using System;
using Rust;
using UnityEngine;

// Token: 0x020009B9 RID: 2489
public class VehicleLiftOccupantTrigger : global::TriggerBase
{
	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x06005091 RID: 20625 RVA: 0x001D0A14 File Offset: 0x001CEC14
	// (set) Token: 0x06005092 RID: 20626 RVA: 0x001D0A1C File Offset: 0x001CEC1C
	public global::ModularCar carOccupant { get; private set; }

	// Token: 0x06005093 RID: 20627 RVA: 0x001D0A28 File Offset: 0x001CEC28
	protected override void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		base.OnDisable();
		if (this.carOccupant != null)
		{
			this.carOccupant = null;
		}
	}

	// Token: 0x06005094 RID: 20628 RVA: 0x001D0A50 File Offset: 0x001CEC50
	internal override GameObject InterestedInObject(GameObject obj)
	{
		if (base.InterestedInObject(obj) == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null || baseEntity.isClient)
		{
			return null;
		}
		if (!(baseEntity is global::ModularCar))
		{
			return null;
		}
		return obj;
	}

	// Token: 0x06005095 RID: 20629 RVA: 0x001D0A94 File Offset: 0x001CEC94
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (this.carOccupant == null && ent.isServer)
		{
			this.carOccupant = (global::ModularCar)ent;
		}
	}

	// Token: 0x06005096 RID: 20630 RVA: 0x001D0AC0 File Offset: 0x001CECC0
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (this.carOccupant == ent)
		{
			this.carOccupant = null;
			if (this.entityContents != null && this.entityContents.Count > 0)
			{
				foreach (global::BaseEntity baseEntity in this.entityContents)
				{
					if (baseEntity != null)
					{
						this.carOccupant = (global::ModularCar)baseEntity;
						break;
					}
				}
			}
		}
	}
}
