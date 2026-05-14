using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020012A4 RID: 4772
public class FoliageGridMeshData
{
	// Token: 0x06006F66 RID: 28518 RVA: 0x00278788 File Offset: 0x00276988
	public void Alloc()
	{
		if (this.triangles == null)
		{
			this.triangles = Pool.Get<List<int>>();
		}
		if (this.vertices == null)
		{
			this.vertices = Pool.Get<List<global::FoliageGridMeshData.FoliageVertex>>();
		}
	}

	// Token: 0x06006F67 RID: 28519 RVA: 0x002787B0 File Offset: 0x002769B0
	public void Free()
	{
		if (this.triangles != null)
		{
			Pool.FreeUnmanaged<int>(ref this.triangles);
		}
		if (this.vertices != null)
		{
			Pool.FreeUnmanaged<global::FoliageGridMeshData.FoliageVertex>(ref this.vertices);
		}
	}

	// Token: 0x06006F68 RID: 28520 RVA: 0x002787D8 File Offset: 0x002769D8
	public void Clear()
	{
		List<int> list = this.triangles;
		if (list != null)
		{
			list.Clear();
		}
		List<global::FoliageGridMeshData.FoliageVertex> list2 = this.vertices;
		if (list2 == null)
		{
			return;
		}
		list2.Clear();
	}

	// Token: 0x06006F69 RID: 28521 RVA: 0x002787FC File Offset: 0x002769FC
	public void Combine(global::MeshGroup meshGroup)
	{
		if (meshGroup.Count == 0)
		{
			return;
		}
		this.bounds = new Bounds(meshGroup[0].position, Vector3.zero);
		for (int i = 0; i < meshGroup.Count; i++)
		{
			global::MeshInstance meshInstance = meshGroup[i];
			Matrix4x4 matrix4x = Matrix4x4.TRS(meshInstance.position, meshInstance.rotation, meshInstance.scale);
			int count = this.vertices.Count;
			for (int j = 0; j < meshInstance.data.triangles.Length; j++)
			{
				this.triangles.Add(count + meshInstance.data.triangles[j]);
			}
			for (int k = 0; k < meshInstance.data.vertices.Length; k++)
			{
				Vector4 vector = meshInstance.data.tangents[k];
				Vector3 vector2 = new Vector3(vector.x, vector.y, vector.z);
				Vector3 vector3 = matrix4x.MultiplyVector(vector2);
				global::FoliageGridMeshData.FoliageVertex item = default(global::FoliageGridMeshData.FoliageVertex);
				item.position = matrix4x.MultiplyPoint3x4(meshInstance.data.vertices[k]);
				item.normal = matrix4x.MultiplyVector(meshInstance.data.normals[k]);
				item.uv = meshInstance.data.uv[k];
				item.uv2 = meshInstance.position;
				item.tangent = new Vector4(vector3.x, vector3.y, vector3.z, vector.w);
				if (meshInstance.data.colors32.Length != 0)
				{
					item.color = meshInstance.data.colors32[k];
				}
				this.vertices.Add(item);
			}
			this.bounds.Encapsulate(new Bounds(meshInstance.position + meshInstance.data.bounds.center, meshInstance.data.bounds.size));
		}
		this.bounds.size = this.bounds.size + Vector3.one;
	}

	// Token: 0x06006F6A RID: 28522 RVA: 0x00278A2C File Offset: 0x00276C2C
	public void Apply(Mesh mesh)
	{
		mesh.SetVertexBufferParams(this.vertices.Count, global::FoliageGridMeshData.FoliageVertex.VertexLayout);
		mesh.SetVertexBufferData<global::FoliageGridMeshData.FoliageVertex>(this.vertices, 0, 0, this.vertices.Count, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds);
		mesh.SetIndices(this.triangles, MeshTopology.Triangles, 0, false, 0);
		mesh.bounds = this.bounds;
	}

	// Token: 0x04006871 RID: 26737
	public List<global::FoliageGridMeshData.FoliageVertex> vertices;

	// Token: 0x04006872 RID: 26738
	public List<int> triangles;

	// Token: 0x04006873 RID: 26739
	public Bounds bounds;

	// Token: 0x020012A5 RID: 4773
	public struct FoliageVertex
	{
		// Token: 0x04006874 RID: 26740
		public Vector3 position;

		// Token: 0x04006875 RID: 26741
		public Vector3 normal;

		// Token: 0x04006876 RID: 26742
		public Vector4 tangent;

		// Token: 0x04006877 RID: 26743
		public Color32 color;

		// Token: 0x04006878 RID: 26744
		public Vector2 uv;

		// Token: 0x04006879 RID: 26745
		public Vector4 uv2;

		// Token: 0x0400687A RID: 26746
		public static readonly VertexAttributeDescriptor[] VertexLayout = new VertexAttributeDescriptor[]
		{
			new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
			new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3, 0),
			new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4, 0),
			new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 0),
			new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2, 0),
			new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4, 0)
		};
	}
}
