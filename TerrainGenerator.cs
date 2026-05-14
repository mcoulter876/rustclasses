using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000E97 RID: 3735
public class TerrainGenerator : SingletonComponent<global::TerrainGenerator>
{
	// Token: 0x06006491 RID: 25745 RVA: 0x00243B2C File Offset: 0x00241D2C
	public static int GetHeightMapRes()
	{
		return Mathf.Min(4096, Mathf.ClosestPowerOfTwo((int)(global::World.Size * 1f))) + 1;
	}

	// Token: 0x06006492 RID: 25746 RVA: 0x00243B50 File Offset: 0x00241D50
	public static int GetSplatMapRes()
	{
		return Mathf.Min(2048, Mathf.NextPowerOfTwo((int)(global::World.Size * 0.5f)));
	}

	// Token: 0x06006493 RID: 25747 RVA: 0x00243B70 File Offset: 0x00241D70
	public static int GetBaseMapRes()
	{
		return Mathf.Min(2048, Mathf.NextPowerOfTwo((int)(global::World.Size * 0.01f)));
	}

	// Token: 0x06006494 RID: 25748 RVA: 0x00243B90 File Offset: 0x00241D90
	public GameObject CreateTerrain()
	{
		return this.CreateTerrain(global::TerrainGenerator.GetHeightMapRes(), global::TerrainGenerator.GetSplatMapRes());
	}

	// Token: 0x06006495 RID: 25749 RVA: 0x00243BA4 File Offset: 0x00241DA4
	public GameObject CreateTerrain(int heightmapResolution, int alphamapResolution)
	{
		Interface.CallHook("OnTerrainCreate", this);
		Terrain component = Terrain.CreateTerrainGameObject(new TerrainData
		{
			baseMapResolution = global::TerrainGenerator.GetBaseMapRes(),
			heightmapResolution = heightmapResolution,
			alphamapResolution = alphamapResolution,
			size = new Vector3(global::World.Size, 1000f, global::World.Size)
		}).GetComponent<Terrain>();
		component.transform.position = base.transform.position + new Vector3((float)(-(float)((ulong)global::World.Size)) * 0.5f, 0f, (float)(-(float)((ulong)global::World.Size)) * 0.5f);
		component.drawInstanced = false;
		component.castShadows = this.config.CastShadows;
		component.materialType = Terrain.MaterialType.Custom;
		component.materialTemplate = this.config.Material;
		component.gameObject.tag = base.gameObject.tag;
		component.gameObject.layer = base.gameObject.layer;
		component.gameObject.GetComponent<TerrainCollider>().sharedMaterial = this.config.GenericMaterial;
		global::TerrainMeta terrainMeta = component.gameObject.AddComponent<global::TerrainMeta>();
		component.gameObject.AddComponent<global::TerrainPhysics>();
		component.gameObject.AddComponent<global::TerrainColors>();
		component.gameObject.AddComponent<global::TerrainCollision>();
		component.gameObject.AddComponent<global::TerrainBiomeMap>();
		component.gameObject.AddComponent<global::TerrainAlphaMap>();
		component.gameObject.AddComponent<global::TerrainHeightMap>();
		component.gameObject.AddComponent<global::TerrainSplatMap>();
		component.gameObject.AddComponent<global::TerrainTopologyMap>();
		component.gameObject.AddComponent<global::TerrainWaterMap>();
		component.gameObject.AddComponent<global::TerrainPlacementMap>();
		component.gameObject.AddComponent<global::TerrainPath>();
		component.gameObject.AddComponent<global::TerrainTexturing>();
		component.gameObject.AddComponent<global::TerrainWaterFlowMap>();
		terrainMeta.terrain = component;
		terrainMeta.config = this.config;
		UnityEngine.Object.DestroyImmediate(base.gameObject);
		return component.gameObject;
	}

	// Token: 0x040053A3 RID: 21411
	public global::TerrainConfig config;

	// Token: 0x040053A4 RID: 21412
	private const float HeightMapRes = 1f;

	// Token: 0x040053A5 RID: 21413
	private const float SplatMapRes = 0.5f;

	// Token: 0x040053A6 RID: 21414
	private const float BaseMapRes = 0.01f;
}
