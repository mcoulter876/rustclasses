using System;
using UnityEngine;

// Token: 0x02000DFA RID: 3578
public static class TerrainFilterEx
{
	// Token: 0x06006326 RID: 25382 RVA: 0x00231B88 File Offset: 0x0022FD88
	public static bool ApplyTerrainFilters(this Transform transform, global::TerrainFilter[] filters, Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter globalFilter = null)
	{
		if (filters.Length == 0)
		{
			return true;
		}
		foreach (global::TerrainFilter terrainFilter in filters)
		{
			Vector3 vector = Vector3.Scale(terrainFilter.worldPosition, scale);
			vector = rot * vector;
			Vector3 vector2 = pos + vector;
			if (globalFilter != null && globalFilter.GetFactor(vector2, true, 0f) == 0f)
			{
				return false;
			}
			if (!terrainFilter.Check(vector2))
			{
				return false;
			}
		}
		return true;
	}
}
