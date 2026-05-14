using System;
using UnityEngine;

// Token: 0x02000EA4 RID: 3748
public static class TerrainModifierEx
{
	// Token: 0x060064BE RID: 25790 RVA: 0x002455C8 File Offset: 0x002437C8
	public static void ApplyTerrainModifiers(this Transform transform, global::TerrainModifier[] modifiers, Vector3 pos, Quaternion rot, Vector3 scale)
	{
		foreach (global::TerrainModifier terrainModifier in modifiers)
		{
			Vector3 point = Vector3.Scale(terrainModifier.worldPosition, scale);
			Vector3 pos2 = pos + rot * point;
			float y = scale.y;
			terrainModifier.Apply(pos2, y);
		}
	}

	// Token: 0x060064BF RID: 25791 RVA: 0x00245614 File Offset: 0x00243814
	public static void ApplyTerrainModifiers(this Transform transform, global::TerrainModifier[] modifiers)
	{
		transform.ApplyTerrainModifiers(modifiers, transform.position, transform.rotation, transform.lossyScale);
	}
}
