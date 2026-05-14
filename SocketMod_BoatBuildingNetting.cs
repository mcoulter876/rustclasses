using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005AE RID: 1454
public class SocketMod_BoatBuildingNetting : global::SocketMod_BuildingBlock
{
	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x0017CAD8 File Offset: 0x0017ACD8
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			if (!this.wantsCollide)
			{
				return global::ConstructionErrors.CantPlaceOnNetting;
			}
			return global::ConstructionErrors.MustPlaceOnNetting;
		}
	}

	// Token: 0x06003EE9 RID: 16105 RVA: 0x0017CAF0 File Offset: 0x0017ACF0
	protected override bool GetContained(Vector3 pos)
	{
		List<global::BoatBuildingNetting> list = Pool.Get<List<global::BoatBuildingNetting>>();
		global::Vis.Components<global::BoatBuildingNetting>(pos, this.sphereRadius, list, this.layerMask.value, this.queryTriggers);
		bool result = list.Count > 0;
		Pool.FreeUnmanaged<global::BoatBuildingNetting>(ref list);
		return result;
	}
}
