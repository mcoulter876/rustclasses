using System;
using UnityEngine;

// Token: 0x02001385 RID: 4997
[Serializable]
public class MeshHolder
{
	// Token: 0x060072D5 RID: 29397 RVA: 0x00289224 File Offset: 0x00287424
	public void setAnimationData(Mesh mesh)
	{
		this._colors = mesh.colors;
	}

	// Token: 0x04006C68 RID: 27752
	[HideInInspector]
	public Vector3[] _vertices;

	// Token: 0x04006C69 RID: 27753
	[HideInInspector]
	public Vector3[] _normals;

	// Token: 0x04006C6A RID: 27754
	[HideInInspector]
	public int[] _triangles;

	// Token: 0x04006C6B RID: 27755
	[HideInInspector]
	public global::trisPerSubmesh[] _TrianglesOfSubs;

	// Token: 0x04006C6C RID: 27756
	[HideInInspector]
	public Matrix4x4[] _bindPoses;

	// Token: 0x04006C6D RID: 27757
	[HideInInspector]
	public BoneWeight[] _boneWeights;

	// Token: 0x04006C6E RID: 27758
	[HideInInspector]
	public Bounds _bounds;

	// Token: 0x04006C6F RID: 27759
	[HideInInspector]
	public int _subMeshCount;

	// Token: 0x04006C70 RID: 27760
	[HideInInspector]
	public Vector4[] _tangents;

	// Token: 0x04006C71 RID: 27761
	[HideInInspector]
	public Vector2[] _uv;

	// Token: 0x04006C72 RID: 27762
	[HideInInspector]
	public Vector2[] _uv2;

	// Token: 0x04006C73 RID: 27763
	[HideInInspector]
	public Vector2[] _uv3;

	// Token: 0x04006C74 RID: 27764
	[HideInInspector]
	public Color[] _colors;

	// Token: 0x04006C75 RID: 27765
	[HideInInspector]
	public Vector2[] _uv4;
}
