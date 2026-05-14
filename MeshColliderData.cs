using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x02000635 RID: 1589
public class MeshColliderData
{
	// Token: 0x06004072 RID: 16498 RVA: 0x00186024 File Offset: 0x00184224
	public void Alloc()
	{
		if (this.triangles == null)
		{
			this.triangles = Facepunch.Pool.Get<List<int>>();
		}
		if (this.vertices == null)
		{
			this.vertices = Facepunch.Pool.Get<List<Vector3>>();
		}
		if (this.normals == null)
		{
			this.normals = Facepunch.Pool.Get<List<Vector3>>();
		}
	}

	// Token: 0x06004073 RID: 16499 RVA: 0x00186060 File Offset: 0x00184260
	public void Free()
	{
		if (this.triangles != null)
		{
			Facepunch.Pool.FreeUnmanaged<int>(ref this.triangles);
		}
		if (this.vertices != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector3>(ref this.vertices);
		}
		if (this.normals != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector3>(ref this.normals);
		}
	}

	// Token: 0x06004074 RID: 16500 RVA: 0x0018609C File Offset: 0x0018429C
	public void Clear()
	{
		if (this.triangles != null)
		{
			this.triangles.Clear();
		}
		if (this.vertices != null)
		{
			this.vertices.Clear();
		}
		if (this.normals != null)
		{
			this.normals.Clear();
		}
	}

	// Token: 0x06004075 RID: 16501 RVA: 0x001860D8 File Offset: 0x001842D8
	public void Apply(UnityEngine.Mesh mesh)
	{
		mesh.Clear();
		if (this.vertices != null)
		{
			mesh.SetVertices(this.vertices);
		}
		if (this.triangles != null)
		{
			mesh.SetTriangles(this.triangles, 0);
		}
		if (this.normals != null)
		{
			if (this.normals.Count == this.vertices.Count)
			{
				mesh.SetNormals(this.normals);
				return;
			}
			if (this.normals.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping collider normals because some meshes were missing them.");
			}
		}
	}

	// Token: 0x06004076 RID: 16502 RVA: 0x00186164 File Offset: 0x00184364
	public void Combine(global::MeshColliderGroup meshGroup)
	{
		for (int i = 0; i < meshGroup.Count; i++)
		{
			global::MeshColliderInstance meshColliderInstance = meshGroup[i];
			Matrix4x4 matrix4x = Matrix4x4.TRS(meshColliderInstance.position, meshColliderInstance.rotation, meshColliderInstance.scale);
			int count = this.vertices.Count;
			for (int j = 0; j < meshColliderInstance.data.triangles.Length; j++)
			{
				this.triangles.Add(count + meshColliderInstance.data.triangles[j]);
			}
			for (int k = 0; k < meshColliderInstance.data.vertices.Length; k++)
			{
				this.vertices.Add(matrix4x.MultiplyPoint3x4(meshColliderInstance.data.vertices[k]));
			}
			for (int l = 0; l < meshColliderInstance.data.normals.Length; l++)
			{
				this.normals.Add(matrix4x.MultiplyVector(meshColliderInstance.data.normals[l]));
			}
		}
	}

	// Token: 0x06004077 RID: 16503 RVA: 0x0018626C File Offset: 0x0018446C
	public void Combine(global::MeshColliderGroup meshGroup, global::MeshColliderLookup colliderLookup)
	{
		for (int i = 0; i < meshGroup.Count; i++)
		{
			global::MeshColliderInstance meshColliderInstance = meshGroup[i];
			Matrix4x4 matrix4x = Matrix4x4.TRS(meshColliderInstance.position, meshColliderInstance.rotation, meshColliderInstance.scale);
			int count = this.vertices.Count;
			for (int j = 0; j < meshColliderInstance.data.triangles.Length; j++)
			{
				this.triangles.Add(count + meshColliderInstance.data.triangles[j]);
			}
			for (int k = 0; k < meshColliderInstance.data.vertices.Length; k++)
			{
				this.vertices.Add(matrix4x.MultiplyPoint3x4(meshColliderInstance.data.vertices[k]));
			}
			for (int l = 0; l < meshColliderInstance.data.normals.Length; l++)
			{
				this.normals.Add(matrix4x.MultiplyVector(meshColliderInstance.data.normals[l]));
			}
			colliderLookup.Add(meshColliderInstance);
		}
	}

	// Token: 0x04002D47 RID: 11591
	public List<int> triangles;

	// Token: 0x04002D48 RID: 11592
	public List<Vector3> vertices;

	// Token: 0x04002D49 RID: 11593
	public List<Vector3> normals;
}
