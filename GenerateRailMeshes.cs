using System;
using UnityEngine;

// Token: 0x02000E3F RID: 3647
public class GenerateRailMeshes : global::ProceduralComponent
{
	// Token: 0x060063D0 RID: 25552 RVA: 0x00239FE8 File Offset: 0x002381E8
	public override void Process(uint seed)
	{
		if (this.RailMeshes == null || this.RailMeshes.Length == 0)
		{
			this.RailMeshes = new Mesh[]
			{
				this.RailMesh
			};
		}
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
		{
			GameObject gameObject = new GameObject(pathList.Name);
			foreach (global::PathList.MeshObject meshObject in pathList.CreateMesh(this.RailMeshes, 0f, false, !pathList.Path.Circular && !pathList.Start, !pathList.Path.Circular && !pathList.End, false, false, 0))
			{
				GameObject gameObject2 = new GameObject("Rail Mesh");
				gameObject2.transform.position = meshObject.Position;
				gameObject2.tag = "Railway";
				gameObject2.SetCustomTag(global::GameObjectTag.AllowBarricadePlacement, true);
				gameObject2.layer = 16;
				gameObject2.transform.SetParent(gameObject.transform, true);
				gameObject2.SetActive(false);
				MeshCollider meshCollider = gameObject2.AddComponent<MeshCollider>();
				meshCollider.sharedMaterial = this.RailPhysicMaterial;
				meshCollider.sharedMesh = meshObject.Meshes[0];
				gameObject2.AddComponent<global::AddToHeightMap>();
				gameObject2.SetActive(true);
			}
			this.AddTrackSpline(gameObject, pathList);
		}
	}

	// Token: 0x170007B9 RID: 1977
	// (get) Token: 0x060063D1 RID: 25553 RVA: 0x0023A194 File Offset: 0x00238394
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060063D2 RID: 25554 RVA: 0x0023A198 File Offset: 0x00238398
	private void AddTrackSpline(GameObject rootGO, global::PathList rail)
	{
		global::TrainTrackSpline trainTrackSpline = rootGO.AddComponent<global::TrainTrackSpline>();
		trainTrackSpline.aboveGroundSpawn = (rail.Hierarchy == 2);
		trainTrackSpline.hierarchy = rail.Hierarchy;
		if (trainTrackSpline.aboveGroundSpawn)
		{
			global::TrainTrackSpline.SidingSplines.Add(trainTrackSpline);
		}
		Vector3[] array = new Vector3[rail.Path.Points.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = rail.Path.Points[i];
			Vector3[] array2 = array;
			int num = i;
			array2[num].y = array2[num].y + 0.41f;
		}
		Vector3[] array3 = new Vector3[rail.Path.Tangents.Length];
		for (int j = 0; j < array.Length; j++)
		{
			array3[j] = rail.Path.Tangents[j];
		}
		trainTrackSpline.SetAll(array, array3, 0.25f);
	}

	// Token: 0x0400522C RID: 21036
	public const float NormalSmoothing = 0f;

	// Token: 0x0400522D RID: 21037
	public const bool SnapToTerrain = false;

	// Token: 0x0400522E RID: 21038
	public Mesh RailMesh;

	// Token: 0x0400522F RID: 21039
	public Mesh[] RailMeshes;

	// Token: 0x04005230 RID: 21040
	public Material RailMaterial;

	// Token: 0x04005231 RID: 21041
	public PhysicMaterial RailPhysicMaterial;
}
