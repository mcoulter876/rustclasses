using System;
using UnityEngine;

// Token: 0x02000DA5 RID: 3493
public static class TerrainAnchorEx
{
	// Token: 0x060060C8 RID: 24776 RVA: 0x00225468 File Offset: 0x00223668
	public static bool ApplyTerrainAnchors(this Transform transform, global::TerrainAnchor[] anchors, ref Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter filter = null)
	{
		return transform.ApplyTerrainAnchors(anchors, ref pos, rot, scale, global::TerrainAnchorMode.MinimizeError, filter);
	}

	// Token: 0x060060C9 RID: 24777 RVA: 0x00225478 File Offset: 0x00223678
	public static bool ApplyTerrainAnchors(this Transform transform, global::TerrainAnchor[] anchors, ref Vector3 pos, Quaternion rot, Vector3 scale, global::TerrainAnchorMode mode, global::SpawnFilter filter = null)
	{
		if (anchors.Length == 0)
		{
			return true;
		}
		float num = 0f;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		foreach (global::TerrainAnchor terrainAnchor in anchors)
		{
			Vector3 vector = Vector3.Scale(terrainAnchor.worldPosition, scale);
			vector = rot * vector;
			Vector3 vector2 = pos + vector;
			if (filter != null && filter.GetFactor(vector2, true, 0f) == 0f)
			{
				return false;
			}
			float num4;
			float num5;
			float num6;
			terrainAnchor.Apply(out num4, out num5, out num6, vector2, scale, rot);
			num += num4 - vector.y;
			num2 = Mathf.Max(num2, num5 - vector.y);
			num3 = Mathf.Min(num3, num6 - vector.y);
			if (num3 < num2)
			{
				return false;
			}
		}
		if (num3 > 1f && num2 < 1f)
		{
			num2 = 1f;
		}
		if (mode == global::TerrainAnchorMode.MinimizeError)
		{
			pos.y = Mathf.Clamp(num / (float)anchors.Length, num2, num3);
		}
		else if (mode == global::TerrainAnchorMode.MinimizeMovement)
		{
			pos.y = Mathf.Clamp(pos.y, num2, num3);
		}
		else
		{
			pos.y = num3;
		}
		return true;
	}

	// Token: 0x060060CA RID: 24778 RVA: 0x00225594 File Offset: 0x00223794
	public static void ApplyTerrainAnchors(this Transform transform, global::TerrainAnchor[] anchors)
	{
		Vector3 position = transform.position;
		transform.ApplyTerrainAnchors(anchors, ref position, transform.rotation, transform.lossyScale, null);
		transform.position = position;
	}
}
