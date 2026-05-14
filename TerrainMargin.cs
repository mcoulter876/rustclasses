using System;
using UnityEngine;

// Token: 0x02000DE3 RID: 3555
public class TerrainMargin
{
	// Token: 0x06006279 RID: 25209 RVA: 0x0022E054 File Offset: 0x0022C254
	public static void Create()
	{
		Material marginMaterial = global::TerrainMeta.Config.MarginMaterial;
		Vector3 center = global::TerrainMeta.Center;
		Vector3 size = global::TerrainMeta.Size;
		Vector3 b = new Vector3(size.x, 0f, 0f);
		Vector3 b2 = new Vector3(0f, 0f, size.z);
		center.y = global::TerrainMeta.HeightMap.GetHeight(0, 0);
		global::TerrainMargin.Create(center - b2, size, marginMaterial);
		global::TerrainMargin.Create(center - b2 - b, size, marginMaterial);
		global::TerrainMargin.Create(center - b2 + b, size, marginMaterial);
		global::TerrainMargin.Create(center - b, size, marginMaterial);
		global::TerrainMargin.Create(center + b, size, marginMaterial);
		global::TerrainMargin.Create(center + b2, size, marginMaterial);
		global::TerrainMargin.Create(center + b2 - b, size, marginMaterial);
		global::TerrainMargin.Create(center + b2 + b, size, marginMaterial);
	}

	// Token: 0x0600627A RID: 25210 RVA: 0x0022E148 File Offset: 0x0022C348
	private static void Create(Vector3 position, Vector3 size, Material material)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Plane);
		gameObject.name = "TerrainMargin";
		gameObject.layer = 16;
		gameObject.transform.position = position;
		gameObject.transform.localScale = size * 0.1f;
		UnityEngine.Object.Destroy(gameObject.GetComponent<MeshRenderer>());
		UnityEngine.Object.Destroy(gameObject.GetComponent<MeshFilter>());
	}

	// Token: 0x040050CE RID: 20686
	private static MaterialPropertyBlock materialPropertyBlock;
}
