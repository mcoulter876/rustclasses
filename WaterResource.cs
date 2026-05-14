using System;
using UnityEngine;

// Token: 0x02000BAC RID: 2988
public class WaterResource
{
	// Token: 0x06005958 RID: 22872 RVA: 0x001FA930 File Offset: 0x001F8B30
	public static global::ItemDefinition SV_GetAtPoint(Vector3 pos)
	{
		if (global::WaterResource.IsRadioactive(pos))
		{
			return global::WaterTypes.RadioactiveWaterItemDef;
		}
		if (!global::WaterResource.IsFreshWater(pos))
		{
			return global::WaterTypes.SaltWaterItemDef;
		}
		return global::WaterTypes.WaterItemDef;
	}

	// Token: 0x06005959 RID: 22873 RVA: 0x001FA954 File Offset: 0x001F8B54
	public static global::WaterBody FindWaterBodyAtPos(Vector3 pos)
	{
		float d = 1.5f;
		RaycastHit hit;
		bool flag = global::GamePhysics.Trace(new Ray(pos + Vector3.up * d, Vector3.down), 0f, out hit, 3f, 16, QueryTriggerInteraction.UseGlobal, null);
		global::WaterBody result = null;
		if (flag)
		{
			result = hit.GetWaterBody();
		}
		return result;
	}

	// Token: 0x0600595A RID: 22874 RVA: 0x001FA9A4 File Offset: 0x001F8BA4
	public static bool IsRadioactive(global::WaterBody body)
	{
		return body.Type == global::WaterBodyType.Radioactive;
	}

	// Token: 0x0600595B RID: 22875 RVA: 0x001FA9B0 File Offset: 0x001F8BB0
	public static bool IsRadioactive(Vector3 pos)
	{
		global::WaterBody waterBody = global::WaterResource.FindWaterBodyAtPos(pos);
		return waterBody && waterBody.Type == global::WaterBodyType.Radioactive;
	}

	// Token: 0x0600595C RID: 22876 RVA: 0x001FA9D8 File Offset: 0x001F8BD8
	public static bool IsFreshWater(Vector3 pos)
	{
		return !(global::TerrainMeta.TopologyMap == null) && global::TerrainMeta.TopologyMap.GetTopology(pos, 245760);
	}

	// Token: 0x0600595D RID: 22877 RVA: 0x001FA9FC File Offset: 0x001F8BFC
	public static global::ItemDefinition Merge(global::ItemDefinition first, global::ItemDefinition second)
	{
		if (first == second)
		{
			return first;
		}
		if (first == global::WaterTypes.RadioactiveWaterItemDef || second == global::WaterTypes.RadioactiveWaterItemDef)
		{
			return global::WaterTypes.RadioactiveWaterItemDef;
		}
		if (first == global::WaterTypes.SaltWaterItemDef || second == global::WaterTypes.SaltWaterItemDef)
		{
			return global::WaterTypes.SaltWaterItemDef;
		}
		return global::WaterTypes.WaterItemDef;
	}
}
