using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000E4C RID: 3660
public class GenerateRiverMeshes : global::ProceduralComponent
{
	// Token: 0x060063F4 RID: 25588 RVA: 0x0023C398 File Offset: 0x0023A598
	public override void Process(uint seed)
	{
		this.RiverMeshes = new Mesh[]
		{
			this.RiverMesh
		};
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rivers)
		{
			GameObject gameObject = new GameObject(pathList.Name);
			List<global::PathList.MeshObject> list = pathList.CreateMesh(this.RiverMeshes, 0.1f, false, !pathList.Path.Circular, !pathList.Path.Circular, true, false, 4);
			for (int i = 0; i < list.Count; i++)
			{
				global::PathList.MeshObject meshObject = list[i];
				GameObject gameObject2 = new GameObject("River Mesh");
				gameObject2.transform.position = meshObject.Position;
				gameObject2.tag = "River";
				gameObject2.layer = 4;
				gameObject2.transform.SetParent(gameObject.transform, true);
				gameObject2.SetActive(false);
				MeshCollider meshCollider = gameObject2.AddComponent<MeshCollider>();
				meshCollider.sharedMaterial = this.RiverPhysicMaterial;
				meshCollider.sharedMesh = meshObject.Meshes[0];
				gameObject2.AddComponent<global::RiverInfo>();
				global::WaterBody waterBody = gameObject2.AddComponent<global::WaterBody>();
				waterBody.Type = global::WaterBodyType.River;
				waterBody.FishingType = global::WaterBody.FishingTag.River;
				gameObject2.AddComponent<global::AddToWaterMap>();
				gameObject2.SetActive(true);
			}
		}
	}

	// Token: 0x170007BA RID: 1978
	// (get) Token: 0x060063F5 RID: 25589 RVA: 0x0023C500 File Offset: 0x0023A700
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04005269 RID: 21097
	public const float NormalSmoothing = 0.1f;

	// Token: 0x0400526A RID: 21098
	public const bool SnapToTerrain = false;

	// Token: 0x0400526B RID: 21099
	public Mesh RiverMesh;

	// Token: 0x0400526C RID: 21100
	public Mesh RiverInteriorMesh;

	// Token: 0x0400526D RID: 21101
	public Mesh RiverInteriorFrontCapMesh;

	// Token: 0x0400526E RID: 21102
	public Mesh RiverInteriorBackCapMesh;

	// Token: 0x0400526F RID: 21103
	public Mesh[] RiverMeshes;

	// Token: 0x04005270 RID: 21104
	public Material RiverMaterial;

	// Token: 0x04005271 RID: 21105
	public PhysicMaterial RiverPhysicMaterial;
}
