using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001457 RID: 5207
	public class InstancedMeshRenderer
	{
		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x0600765B RID: 30299 RVA: 0x0029AA28 File Offset: 0x00298C28
		public int RendererId { get; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600765C RID: 30300 RVA: 0x0029AA30 File Offset: 0x00298C30
		public int DrawCallIndex { get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600765D RID: 30301 RVA: 0x0029AA38 File Offset: 0x00298C38
		public int DrawCallCount { get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600765E RID: 30302 RVA: 0x0029AA40 File Offset: 0x00298C40
		public string MeshName
		{
			get
			{
				return this.Mesh.name;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600765F RID: 30303 RVA: 0x0029AA50 File Offset: 0x00298C50
		public Mesh Mesh { get; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06007660 RID: 30304 RVA: 0x0029AA58 File Offset: 0x00298C58
		// (set) Token: 0x06007661 RID: 30305 RVA: 0x0029AA60 File Offset: 0x00298C60
		public Material[] Materials { get; private set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06007662 RID: 30306 RVA: 0x0029AA6C File Offset: 0x00298C6C
		// (set) Token: 0x06007663 RID: 30307 RVA: 0x0029AA74 File Offset: 0x00298C74
		public Material[] MultidrawMaterials { get; private set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06007664 RID: 30308 RVA: 0x0029AA80 File Offset: 0x00298C80
		public ShadowCastingMode CastShadows { get; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06007665 RID: 30309 RVA: 0x0029AA88 File Offset: 0x00298C88
		public bool RecieveShadows { get; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06007666 RID: 30310 RVA: 0x0029AA90 File Offset: 0x00298C90
		public LightProbeUsage LightProbes { get; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06007667 RID: 30311 RVA: 0x0029AA98 File Offset: 0x00298C98
		public int Verticies { get; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06007668 RID: 30312 RVA: 0x0029AAA0 File Offset: 0x00298CA0
		public int Triangles { get; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06007669 RID: 30313 RVA: 0x0029AAA8 File Offset: 0x00298CA8
		// (set) Token: 0x0600766A RID: 30314 RVA: 0x0029AAB0 File Offset: 0x00298CB0
		public int VertexStart { get; private set; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600766B RID: 30315 RVA: 0x0029AABC File Offset: 0x00298CBC
		// (set) Token: 0x0600766C RID: 30316 RVA: 0x0029AAC4 File Offset: 0x00298CC4
		public int IndexStart { get; private set; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600766D RID: 30317 RVA: 0x0029AAD0 File Offset: 0x00298CD0
		public int LodLevel { get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600766E RID: 30318 RVA: 0x0029AAD8 File Offset: 0x00298CD8
		public int TotalLodLevels { get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600766F RID: 30319 RVA: 0x0029AAE0 File Offset: 0x00298CE0
		public bool IsLastLod { get; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06007670 RID: 30320 RVA: 0x0029AAE8 File Offset: 0x00298CE8
		public InstancedMeshCategory MeshCategory { get; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06007671 RID: 30321 RVA: 0x0029AAF0 File Offset: 0x00298CF0
		public MultidrawMeshInfo[] MultidrawSubmeshes { get; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06007672 RID: 30322 RVA: 0x0029AAF8 File Offset: 0x00298CF8
		public bool HasShadow
		{
			get
			{
				return this.CastShadows > ShadowCastingMode.Off;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06007673 RID: 30323 RVA: 0x0029AB04 File Offset: 0x00298D04
		public bool HasMesh
		{
			get
			{
				return this.CastShadows != ShadowCastingMode.ShadowsOnly;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06007674 RID: 30324 RVA: 0x0029AB14 File Offset: 0x00298D14
		public Vector3[] BoundsPoints { get; }

		// Token: 0x06007675 RID: 30325 RVA: 0x0029AB1C File Offset: 0x00298D1C
		public InstancedMeshRenderer(int rendererIndex, int drawCallIndex, MeshRenderKey key, Material[] multidrawMaterials, int lodLevel, int lodLevels, InstancedMeshCategory meshCategory, GeometryBuffers buffers)
		{
			this.RendererId = rendererIndex;
			this.DrawCallIndex = drawCallIndex;
			this.Mesh = key.Mesh;
			this.Materials = key.Materials;
			this.MultidrawMaterials = multidrawMaterials;
			this.CastShadows = key.CastShadows;
			this.RecieveShadows = key.RecieveShadows;
			this.LightProbes = key.LightProbeUsages;
			this.Verticies = this.Mesh.vertexCount;
			this.LodLevel = lodLevel;
			this.TotalLodLevels = lodLevels;
			this.IsLastLod = (lodLevel == lodLevels - 1);
			this.MeshCategory = meshCategory;
			this.DrawCallCount = Mathf.Min(this.Mesh.subMeshCount, this.Materials.Length);
			if (this.Materials.Length > this.Mesh.subMeshCount)
			{
				string name = this.Mesh.name;
				Debug.LogError("More submesh than material for mesh " + name);
			}
			if (this.Mesh.subMeshCount > this.Materials.Length)
			{
				string name2 = this.Mesh.name;
				Debug.LogWarning("More materials than submesh for mesh " + name2);
			}
			for (int i = 0; i < this.Mesh.subMeshCount; i++)
			{
				this.Triangles += (int)(this.Mesh.GetIndexCount(i) / 3U);
			}
			Bounds bounds = this.Mesh.bounds;
			this.BoundsPoints = new Vector3[]
			{
				bounds.min,
				bounds.max,
				new Vector3(bounds.max.x, bounds.min.y, bounds.min.z),
				new Vector3(bounds.min.x, bounds.max.y, bounds.min.z),
				new Vector3(bounds.min.x, bounds.min.y, bounds.max.z),
				new Vector3(bounds.max.x, bounds.max.y, bounds.min.z),
				new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
				new Vector3(bounds.max.x, bounds.min.y, bounds.max.z)
			};
			this.MultidrawSubmeshes = buffers.CopyMesh(this.Mesh);
		}

		// Token: 0x06007676 RID: 30326 RVA: 0x0029ADD0 File Offset: 0x00298FD0
		public void SetMaterials(Material[] materials)
		{
			this.Materials = materials;
		}

		// Token: 0x06007677 RID: 30327 RVA: 0x0029ADDC File Offset: 0x00298FDC
		public void SetPlaceholderMaterials(Material[] materials)
		{
			this.Materials = materials;
		}

		// Token: 0x06007678 RID: 30328 RVA: 0x0029ADE8 File Offset: 0x00298FE8
		public int GetDrawCallIndex(int submesh)
		{
			return this.DrawCallIndex + submesh;
		}

		// Token: 0x06007679 RID: 30329 RVA: 0x0029ADF4 File Offset: 0x00298FF4
		public int GetIndirectArgIndex(int submesh)
		{
			return this.GetDrawCallIndex(submesh) * 5;
		}

		// Token: 0x0600767A RID: 30330 RVA: 0x0029AE00 File Offset: 0x00299000
		public int GetIndirectArgByteIndex(int submesh)
		{
			return this.GetIndirectArgIndex(submesh) * 4;
		}
	}
}
