using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000633 RID: 1587
public static class MeshCache
{
	// Token: 0x0600406F RID: 16495 RVA: 0x00185F5C File Offset: 0x0018415C
	public static global::MeshCache.Data Get(Mesh mesh)
	{
		global::MeshCache.Data data;
		if (!global::MeshCache.dictionary.TryGetValue(mesh, out data))
		{
			data = new global::MeshCache.Data();
			data.mesh = mesh;
			data.vertices = mesh.vertices;
			data.normals = mesh.normals;
			data.tangents = mesh.tangents;
			data.colors32 = mesh.colors32;
			data.triangles = mesh.triangles;
			data.uv = mesh.uv;
			data.uv2 = mesh.uv2;
			data.uv3 = mesh.uv3;
			data.uv4 = mesh.uv4;
			data.bounds = mesh.bounds;
			global::MeshCache.dictionary.Add(mesh, data);
		}
		return data;
	}

	// Token: 0x04002D3B RID: 11579
	public static Dictionary<Mesh, global::MeshCache.Data> dictionary = new Dictionary<Mesh, global::MeshCache.Data>();

	// Token: 0x02000634 RID: 1588
	[Serializable]
	public class Data
	{
		// Token: 0x04002D3C RID: 11580
		public Mesh mesh;

		// Token: 0x04002D3D RID: 11581
		public Vector3[] vertices;

		// Token: 0x04002D3E RID: 11582
		public Vector3[] normals;

		// Token: 0x04002D3F RID: 11583
		public Vector4[] tangents;

		// Token: 0x04002D40 RID: 11584
		public Color32[] colors32;

		// Token: 0x04002D41 RID: 11585
		public int[] triangles;

		// Token: 0x04002D42 RID: 11586
		public Vector2[] uv;

		// Token: 0x04002D43 RID: 11587
		public Vector2[] uv2;

		// Token: 0x04002D44 RID: 11588
		public Vector2[] uv3;

		// Token: 0x04002D45 RID: 11589
		public Vector2[] uv4;

		// Token: 0x04002D46 RID: 11590
		public Bounds bounds;
	}
}
