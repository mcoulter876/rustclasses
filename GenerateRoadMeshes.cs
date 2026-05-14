using System;
using UnityEngine;

// Token: 0x02000E5A RID: 3674
public class GenerateRoadMeshes : global::ProceduralComponent
{
	// Token: 0x06006418 RID: 25624 RVA: 0x0023D564 File Offset: 0x0023B764
	public override void Process(uint seed)
	{
		if (this.RoadMeshes == null || this.RoadMeshes.Length == 0)
		{
			this.RoadMeshes = new Mesh[]
			{
				this.RoadMesh
			};
		}
		foreach (global::PathList pathList in global::TerrainMeta.Path.Roads)
		{
			if (pathList.Hierarchy < 2)
			{
				GameObject gameObject = new GameObject(pathList.Name);
				foreach (global::PathList.MeshObject meshObject in pathList.CreateMesh(this.RoadMeshes, 0f, true, !pathList.Path.Circular, !pathList.Path.Circular, false, false, 0))
				{
					GameObject gameObject2 = new GameObject("Road Mesh");
					gameObject2.transform.position = meshObject.Position;
					gameObject2.layer = 16;
					gameObject2.tag = "IgnoreCollider";
					gameObject2.transform.SetParent(gameObject.transform, true);
					gameObject2.SetActive(false);
					MeshCollider meshCollider = gameObject2.AddComponent<MeshCollider>();
					meshCollider.sharedMaterial = this.RoadPhysicMaterial;
					meshCollider.sharedMesh = meshObject.Meshes[0];
					gameObject2.SetCustomTag(global::GameObjectTag.Road, true);
					gameObject2.AddComponent<global::AddToHeightMap>();
					gameObject2.SetActive(true);
				}
			}
		}
	}

	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x06006419 RID: 25625 RVA: 0x0023D6FC File Offset: 0x0023B8FC
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04005295 RID: 21141
	public const float NormalSmoothing = 0f;

	// Token: 0x04005296 RID: 21142
	public const bool SnapToTerrain = true;

	// Token: 0x04005297 RID: 21143
	public Mesh RoadMesh;

	// Token: 0x04005298 RID: 21144
	public Mesh[] RoadMeshes;

	// Token: 0x04005299 RID: 21145
	public Material RoadMaterial;

	// Token: 0x0400529A RID: 21146
	public Material RoadRingMaterial;

	// Token: 0x0400529B RID: 21147
	public PhysicMaterial RoadPhysicMaterial;
}
