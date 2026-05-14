using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x0200143E RID: 5182
	[Serializable]
	public class InstancedLODState
	{
		// Token: 0x06007602 RID: 30210 RVA: 0x0029932C File Offset: 0x0029752C
		public InstancedLODState(Matrix4x4 localToWorld, MeshRenderer renderer, float minDistance, float maxDistance, int lodLevel, int lodLevels, InstancedMeshCategory category)
		{
			global::MeshCull component = renderer.GetComponent<global::MeshCull>();
			MeshFilter component2 = renderer.GetComponent<MeshFilter>();
			this.Mesh = component2.sharedMesh;
			this.Materials = renderer.sharedMaterials;
			this.LocalToWorld = localToWorld;
			this.CastShadows = renderer.shadowCastingMode;
			this.RecieveShadows = renderer.receiveShadows;
			this.LightProbes = renderer.lightProbeUsage;
			this.MinimumDistance = minDistance;
			this.MaximumDistance = ((component != null) ? component.Distance : maxDistance);
			this.MeshCategory = category;
			this.LodLevel = lodLevel;
			this.TotalLodLevels = lodLevels;
		}

		// Token: 0x04006F73 RID: 28531
		public Mesh Mesh;

		// Token: 0x04006F74 RID: 28532
		public Material[] Materials;

		// Token: 0x04006F75 RID: 28533
		public Matrix4x4 LocalToWorld;

		// Token: 0x04006F76 RID: 28534
		public ShadowCastingMode CastShadows;

		// Token: 0x04006F77 RID: 28535
		public bool RecieveShadows;

		// Token: 0x04006F78 RID: 28536
		public LightProbeUsage LightProbes;

		// Token: 0x04006F79 RID: 28537
		public int LodLevel;

		// Token: 0x04006F7A RID: 28538
		public int TotalLodLevels;

		// Token: 0x04006F7B RID: 28539
		public InstancedMeshCategory MeshCategory;

		// Token: 0x04006F7C RID: 28540
		public float MinimumDistance;

		// Token: 0x04006F7D RID: 28541
		public float MaximumDistance;
	}
}
