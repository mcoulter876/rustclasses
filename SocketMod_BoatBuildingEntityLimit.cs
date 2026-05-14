using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005AD RID: 1453
public class SocketMod_BoatBuildingEntityLimit : global::SocketMod
{
	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x0017C940 File Offset: 0x0017AB40
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::ConstructionErrors.BoatBuildingEntityLimit;
		}
	}

	// Token: 0x06003EE5 RID: 16101 RVA: 0x0017C948 File Offset: 0x0017AB48
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 point = place.position + place.rotation * this.worldPosition;
		return this.IsBelowLimit(point);
	}

	// Token: 0x06003EE6 RID: 16102 RVA: 0x0017C97C File Offset: 0x0017AB7C
	private bool IsBelowLimit(Vector3 point)
	{
		List<global::TriggerBoatBuildingArea> list = Pool.Get<List<global::TriggerBoatBuildingArea>>();
		global::Vis.Components<global::TriggerBoatBuildingArea>(point, 3f, list, 262144, QueryTriggerInteraction.Collide);
		int num = 0;
		foreach (global::TriggerBoatBuildingArea triggerBoatBuildingArea in list)
		{
			global::BoatBuildingStation boatBuildingStation = triggerBoatBuildingArea.gameObject.ToBaseEntity(false) as global::BoatBuildingStation;
			if (!(boatBuildingStation == null) && boatBuildingStation.isServer == this.isServer)
			{
				List<global::BaseEntity> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BaseEntity>(boatBuildingStation.BuildArea, 256, this.isServer);
				foreach (global::BaseEntity baseEntity in entitiesInBuildArea)
				{
					if (!(baseEntity == null) && baseEntity.isServer == this.isServer && baseEntity.GetType() == this.LimitedEntityType.GetType())
					{
						num++;
						if (num >= this.Limit)
						{
							Pool.FreeUnmanaged<global::BaseEntity>(ref entitiesInBuildArea);
							Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
							return false;
						}
					}
				}
				Pool.FreeUnmanaged<global::BaseEntity>(ref entitiesInBuildArea);
			}
		}
		Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
		return true;
	}

	// Token: 0x04002ACD RID: 10957
	public global::BaseEntity LimitedEntityType;

	// Token: 0x04002ACE RID: 10958
	public int Limit = 1;
}
