using System;
using UnityEngine;

// Token: 0x02000D5E RID: 3422
[Serializable]
public class SpawnFilter
{
	// Token: 0x06005FBE RID: 24510 RVA: 0x002205D0 File Offset: 0x0021E7D0
	public bool Test(Vector3 worldPos)
	{
		return this.GetFactor(worldPos, true, 0f) > 0.5f;
	}

	// Token: 0x06005FBF RID: 24511 RVA: 0x002205E8 File Offset: 0x0021E7E8
	public bool Test(float normX, float normZ)
	{
		return this.GetFactor(normX, normZ, true, 0f) > 0.5f;
	}

	// Token: 0x06005FC0 RID: 24512 RVA: 0x00220600 File Offset: 0x0021E800
	public float GetFactor(Vector3 worldPos, bool checkPlacementMap = true, float checkTopologyRadius = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetFactor(normX, normZ, checkPlacementMap, checkTopologyRadius);
	}

	// Token: 0x06005FC1 RID: 24513 RVA: 0x00220630 File Offset: 0x0021E830
	public float GetFactor(float normX, float normZ, bool checkPlacementMap = true, float checkTopologyRadius = 0f)
	{
		if (global::TerrainMeta.TopologyMap == null)
		{
			return 0f;
		}
		if (checkPlacementMap && global::TerrainMeta.PlacementMap != null && global::TerrainMeta.PlacementMap.GetBlocked(normX, normZ))
		{
			return 0f;
		}
		int splatType = (int)this.SplatType;
		int biomeType = (int)this.BiomeType;
		int topologyAny = (int)this.TopologyAny;
		int topologyAll = (int)this.TopologyAll;
		int topologyNot = (int)this.TopologyNot;
		if (topologyAny == 0)
		{
			Debug.LogError("Empty topology filter is invalid.");
		}
		else if (topologyAny != -1 || topologyAll != 0 || topologyNot != 0)
		{
			int num = (checkTopologyRadius > 0f) ? global::TerrainMeta.TopologyMap.GetTopology(normX, normZ, checkTopologyRadius) : global::TerrainMeta.TopologyMap.GetTopology(normX, normZ);
			if (topologyAny != -1 && (num & topologyAny) == 0)
			{
				return 0f;
			}
			if (topologyNot != 0 && (num & topologyNot) != 0)
			{
				return 0f;
			}
			if (topologyAll != 0 && (num & topologyAll) != topologyAll)
			{
				return 0f;
			}
		}
		if (biomeType == 0)
		{
			Debug.LogError("Empty biome filter is invalid.");
		}
		else if (biomeType != -1 && (global::TerrainMeta.BiomeMap.GetBiomeMaxType(normX, normZ, -1) & biomeType) == 0)
		{
			return 0f;
		}
		if (splatType == 0)
		{
			Debug.LogError("Empty splat filter is invalid.");
		}
		else if (splatType != -1)
		{
			return global::TerrainMeta.SplatMap.GetSplat(normX, normZ, splatType);
		}
		return 1f;
	}

	// Token: 0x04004ED0 RID: 20176
	[InspectorFlags]
	public TerrainSplat.Enum SplatType = (TerrainSplat.Enum)(-1);

	// Token: 0x04004ED1 RID: 20177
	[InspectorFlags]
	public TerrainBiome.Enum BiomeType = (TerrainBiome.Enum)(-1);

	// Token: 0x04004ED2 RID: 20178
	[InspectorFlags]
	public TerrainTopology.Enum TopologyAny = (TerrainTopology.Enum)(-1);

	// Token: 0x04004ED3 RID: 20179
	[InspectorFlags]
	public TerrainTopology.Enum TopologyAll;

	// Token: 0x04004ED4 RID: 20180
	[InspectorFlags]
	public TerrainTopology.Enum TopologyNot;
}
