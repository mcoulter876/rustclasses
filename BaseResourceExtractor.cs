using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200086F RID: 2159
public class BaseResourceExtractor : global::BaseCombatEntity
{
	// Token: 0x060049CC RID: 18892 RVA: 0x001AED74 File Offset: 0x001ACF74
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		List<global::SurveyCrater> list = Pool.Get<List<global::SurveyCrater>>();
		global::Vis.Entities<global::SurveyCrater>(base.transform.position, 3f, list, 1, QueryTriggerInteraction.Collide);
		foreach (global::SurveyCrater surveyCrater in list)
		{
			if (surveyCrater.isServer)
			{
				surveyCrater.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Pool.FreeUnmanaged<global::SurveyCrater>(ref list);
	}

	// Token: 0x04003618 RID: 13848
	public bool canExtractLiquid;

	// Token: 0x04003619 RID: 13849
	public bool canExtractSolid = true;
}
