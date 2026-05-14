using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005AB RID: 1451
public class SocketMod_BoatBuildingBlock : global::SocketMod_BuildingBlock
{
	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x0017C80C File Offset: 0x0017AA0C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			global::SocketMod_BoatBuildingBlock.BoatBuildFailReason boatBuildFailReason = this.lastFailReason;
			if (boatBuildFailReason == global::SocketMod_BoatBuildingBlock.BoatBuildFailReason.NotOnHull)
			{
				return global::ConstructionErrors.RequiresHull;
			}
			if (boatBuildFailReason != global::SocketMod_BoatBuildingBlock.BoatBuildFailReason.CannotBePlacedOnBoat)
			{
				return global::ConstructionErrors.MustPlaceOnBoat;
			}
			return global::ConstructionErrors.CannotPlaceOnBoat;
		}
	}

	// Token: 0x06003EE1 RID: 16097 RVA: 0x0017C83C File Offset: 0x0017AA3C
	protected override bool GetContained(Vector3 pos)
	{
		bool flag = global::SocketMod_BoatBuildingBlock.Contained(pos, this.sphereRadius, this.layerMask.value, this.queryTriggers, this.RequireHull, this.RequireNoParentBoat, out this.lastFailReason);
		if (flag && !this.wantsCollide)
		{
			this.lastFailReason = global::SocketMod_BoatBuildingBlock.BoatBuildFailReason.CannotBePlacedOnBoat;
			return true;
		}
		return flag;
	}

	// Token: 0x06003EE2 RID: 16098 RVA: 0x0017C890 File Offset: 0x0017AA90
	public static bool Contained(Vector3 pos, float sphereRadius, int layerMask, QueryTriggerInteraction queryTriggers, bool requireHull, bool requireNoParentBoat, out global::SocketMod_BoatBuildingBlock.BoatBuildFailReason failReason)
	{
		failReason = global::SocketMod_BoatBuildingBlock.BoatBuildFailReason.None;
		List<global::BoatBuildingBlock> list = Pool.Get<List<global::BoatBuildingBlock>>();
		global::Vis.Entities<global::BoatBuildingBlock>(pos, sphereRadius, list, layerMask, queryTriggers);
		bool flag = list.Count > 0;
		if (flag && (requireHull || requireNoParentBoat))
		{
			flag = false;
			foreach (global::BoatBuildingBlock boatBuildingBlock in list)
			{
				if (requireHull && !boatBuildingBlock.Hull)
				{
					failReason = global::SocketMod_BoatBuildingBlock.BoatBuildFailReason.NotOnHull;
				}
				else if (!requireNoParentBoat || !(boatBuildingBlock.GetParentEntity() is global::PlayerBoat))
				{
					flag = true;
					break;
				}
			}
		}
		Pool.FreeUnmanaged<global::BoatBuildingBlock>(ref list);
		return flag;
	}

	// Token: 0x04002AC6 RID: 10950
	public bool RequireHull;

	// Token: 0x04002AC7 RID: 10951
	public bool RequireNoParentBoat = true;

	// Token: 0x04002AC8 RID: 10952
	private global::SocketMod_BoatBuildingBlock.BoatBuildFailReason lastFailReason;

	// Token: 0x020005AC RID: 1452
	public enum BoatBuildFailReason
	{
		// Token: 0x04002ACA RID: 10954
		None,
		// Token: 0x04002ACB RID: 10955
		NotOnHull,
		// Token: 0x04002ACC RID: 10956
		CannotBePlacedOnBoat
	}
}
