using System;
using UnityEngine;

// Token: 0x02000EB6 RID: 3766
public static class TerrainPlacementEx
{
	// Token: 0x060064FB RID: 25851 RVA: 0x00247664 File Offset: 0x00245864
	public static void ApplyTerrainPlacements(this Transform transform, global::TerrainPlacement[] placements, Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (placements.Length == 0)
		{
			return;
		}
		for (int i = 0; i < placements.Length; i++)
		{
			global::TerrainPlacement terrainPlacement = placements[i];
			Vector3 pos2 = pos + rot * Vector3.Scale(terrainPlacement.worldPosition, scale);
			Quaternion q = rot * terrainPlacement.worldRotation;
			Matrix4x4 localToWorld = Matrix4x4.TRS(pos2, q, scale);
			Matrix4x4 inverse = localToWorld.inverse;
			placements[i].Apply(localToWorld, inverse);
		}
	}

	// Token: 0x060064FC RID: 25852 RVA: 0x002476CC File Offset: 0x002458CC
	public static void ApplyTerrainPlacements(this Transform transform, global::TerrainPlacement[] placements)
	{
		transform.ApplyTerrainPlacements(placements, transform.position, transform.rotation, transform.lossyScale);
	}
}
