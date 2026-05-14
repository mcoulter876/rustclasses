using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x0200063B RID: 1595
public class MeshData
{
	// Token: 0x06004085 RID: 16517 RVA: 0x001864FC File Offset: 0x001846FC
	public void AllocMinimal()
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
		if (this.tangents == null)
		{
			this.tangents = Facepunch.Pool.Get<List<Vector4>>();
		}
		if (this.uv == null)
		{
			this.uv = Facepunch.Pool.Get<List<Vector2>>();
		}
	}

	// Token: 0x06004086 RID: 16518 RVA: 0x00186568 File Offset: 0x00184768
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
		if (this.tangents == null)
		{
			this.tangents = Facepunch.Pool.Get<List<Vector4>>();
		}
		if (this.colors32 == null)
		{
			this.colors32 = Facepunch.Pool.Get<List<Color32>>();
		}
		if (this.uv == null)
		{
			this.uv = Facepunch.Pool.Get<List<Vector2>>();
		}
		if (this.uv2 == null)
		{
			this.uv2 = Facepunch.Pool.Get<List<Vector2>>();
		}
		if (this.positions == null)
		{
			this.positions = Facepunch.Pool.Get<List<Vector4>>();
		}
	}

	// Token: 0x06004087 RID: 16519 RVA: 0x00186610 File Offset: 0x00184810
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
		if (this.tangents != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector4>(ref this.tangents);
		}
		if (this.colors32 != null)
		{
			Facepunch.Pool.FreeUnmanaged<Color32>(ref this.colors32);
		}
		if (this.uv != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector2>(ref this.uv);
		}
		if (this.uv2 != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector2>(ref this.uv2);
		}
		if (this.positions != null)
		{
			Facepunch.Pool.FreeUnmanaged<Vector4>(ref this.positions);
		}
	}

	// Token: 0x06004088 RID: 16520 RVA: 0x001866B8 File Offset: 0x001848B8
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
		if (this.tangents != null)
		{
			this.tangents.Clear();
		}
		if (this.colors32 != null)
		{
			this.colors32.Clear();
		}
		if (this.uv != null)
		{
			this.uv.Clear();
		}
		if (this.uv2 != null)
		{
			this.uv2.Clear();
		}
		if (this.positions != null)
		{
			this.positions.Clear();
		}
	}

	// Token: 0x06004089 RID: 16521 RVA: 0x00186760 File Offset: 0x00184960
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
			}
			else if (this.normals.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping mesh normals because some meshes were missing them.");
			}
		}
		if (this.tangents != null)
		{
			if (this.tangents.Count == this.vertices.Count)
			{
				mesh.SetTangents(this.tangents);
			}
			else if (this.tangents.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping mesh tangents because some meshes were missing them.");
			}
		}
		if (this.colors32 != null)
		{
			if (this.colors32.Count == this.vertices.Count)
			{
				mesh.SetColors(this.colors32);
			}
			else if (this.colors32.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping mesh colors because some meshes were missing them.");
			}
		}
		if (this.uv != null)
		{
			if (this.uv.Count == this.vertices.Count)
			{
				mesh.SetUVs(0, this.uv);
			}
			else if (this.uv.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping mesh uvs because some meshes were missing them.");
			}
		}
		if (this.uv2 != null)
		{
			if (this.uv2.Count == this.vertices.Count)
			{
				mesh.SetUVs(1, this.uv2);
			}
			else if (this.uv2.Count > 0 && ConVar.Batching.verbose > 0)
			{
				Debug.LogWarning("Skipping mesh uv2s because some meshes were missing them.");
			}
		}
		if (this.positions != null)
		{
			mesh.SetUVs(2, this.positions);
		}
	}

	// Token: 0x0600408A RID: 16522 RVA: 0x0018693C File Offset: 0x00184B3C
	public void Combine(global::MeshGroup meshGroup)
	{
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
				this.vertices.Add(matrix4x.MultiplyPoint3x4(meshInstance.data.vertices[k]));
				this.positions.Add(meshInstance.position);
			}
			for (int l = 0; l < meshInstance.data.normals.Length; l++)
			{
				this.normals.Add(matrix4x.MultiplyVector(meshInstance.data.normals[l]));
			}
			for (int m = 0; m < meshInstance.data.tangents.Length; m++)
			{
				Vector4 vector = meshInstance.data.tangents[m];
				Vector3 vector2 = new Vector3(vector.x, vector.y, vector.z);
				Vector3 vector3 = matrix4x.MultiplyVector(vector2);
				this.tangents.Add(new Vector4(vector3.x, vector3.y, vector3.z, vector.w));
			}
			for (int n = 0; n < meshInstance.data.colors32.Length; n++)
			{
				this.colors32.Add(meshInstance.data.colors32[n]);
			}
			for (int num = 0; num < meshInstance.data.uv.Length; num++)
			{
				this.uv.Add(meshInstance.data.uv[num]);
			}
			for (int num2 = 0; num2 < meshInstance.data.uv2.Length; num2++)
			{
				this.uv2.Add(meshInstance.data.uv2[num2]);
			}
		}
	}

	// Token: 0x04002D5A RID: 11610
	public List<int> triangles;

	// Token: 0x04002D5B RID: 11611
	public List<Vector3> vertices;

	// Token: 0x04002D5C RID: 11612
	public List<Vector3> normals;

	// Token: 0x04002D5D RID: 11613
	public List<Vector4> tangents;

	// Token: 0x04002D5E RID: 11614
	public List<Color32> colors32;

	// Token: 0x04002D5F RID: 11615
	public List<Vector2> uv;

	// Token: 0x04002D60 RID: 11616
	public List<Vector2> uv2;

	// Token: 0x04002D61 RID: 11617
	public List<Vector4> positions;
}
