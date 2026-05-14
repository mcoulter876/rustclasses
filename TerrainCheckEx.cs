using System;
using UnityEngine;

// Token: 0x02000DA8 RID: 3496
public static class TerrainCheckEx
{
	// Token: 0x060060CF RID: 24783 RVA: 0x00225670 File Offset: 0x00223870
	public static bool ApplyTerrainChecks(this Transform transform, global::TerrainCheck[] anchors, Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter filter = null)
	{
		if (anchors.Length == 0)
		{
			return true;
		}
		foreach (global::TerrainCheck terrainCheck in anchors)
		{
			Vector3 vector = Vector3.Scale(terrainCheck.worldPosition, scale);
			if (terrainCheck.Rotate)
			{
				vector = rot * vector;
			}
			Vector3 vector2 = pos + vector;
			if (filter != null && filter.GetFactor(vector2, true, 0f) == 0f)
			{
				return false;
			}
			if (!terrainCheck.Check(vector2))
			{
				return false;
			}
		}
		return true;
	}
}
