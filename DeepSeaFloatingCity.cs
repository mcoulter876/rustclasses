using System;
using UnityEngine;

// Token: 0x02000834 RID: 2100
public class DeepSeaFloatingCity : global::BaseEntity
{
	// Token: 0x060048E5 RID: 18661 RVA: 0x001ABE58 File Offset: 0x001AA058
	public override void ServerInit()
	{
		base.ServerInit();
		global::DeepSeaManager.ServerFloatingCities.Add(this);
		global::BakedShoreVectors bakedShoreVectors = global::PrefabAttribute.server.Find<global::BakedShoreVectors>(this.prefabID);
		if (bakedShoreVectors != null)
		{
			base.Invoke(delegate()
			{
				global::TerrainMeta.Texturing.ApplyBakedDeepSeaVectors(bakedShoreVectors, this.transform);
			}, 1f);
		}
		if (this.MapMarker.isValid)
		{
			base.gameManager.CreateEntity(this.MapMarker.resourcePath, base.transform.position, base.transform.rotation, true).Spawn();
		}
	}

	// Token: 0x060048E6 RID: 18662 RVA: 0x001ABF00 File Offset: 0x001AA100
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::DeepSeaManager.ServerFloatingCities.Remove(this);
	}

	// Token: 0x060048E7 RID: 18663 RVA: 0x001ABF14 File Offset: 0x001AA114
	public override void AdminKill()
	{
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x001ABF18 File Offset: 0x001AA118
	public void TriggerWipeAlarm(global::GameObjectRef effectPrefab)
	{
		global::Effect.server.Run(effectPrefab.resourcePath, this, 0U, default(Vector3), default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x04003525 RID: 13605
	public global::GameObjectRef MapMarker;
}
