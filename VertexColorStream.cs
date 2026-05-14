using System;
using UnityEngine;

// Token: 0x02001388 RID: 5000
[ExecuteInEditMode]
public class VertexColorStream : MonoBehaviour
{
	// Token: 0x060072E0 RID: 29408 RVA: 0x002895C8 File Offset: 0x002877C8
	private void OnDidApplyAnimationProperties()
	{
	}

	// Token: 0x060072E1 RID: 29409 RVA: 0x002895CC File Offset: 0x002877CC
	public void init(Mesh origMesh, bool destroyOld)
	{
		this.originalMesh = origMesh;
		this.paintedMesh = UnityEngine.Object.Instantiate<Mesh>(origMesh);
		if (destroyOld)
		{
			UnityEngine.Object.DestroyImmediate(origMesh);
		}
		this.paintedMesh.hideFlags = HideFlags.None;
		this.paintedMesh.name = "vpp_" + base.gameObject.name;
		this.meshHold = new global::MeshHolder();
		this.meshHold._vertices = this.paintedMesh.vertices;
		this.meshHold._normals = this.paintedMesh.normals;
		this.meshHold._triangles = this.paintedMesh.triangles;
		this.meshHold._TrianglesOfSubs = new global::trisPerSubmesh[this.paintedMesh.subMeshCount];
		for (int i = 0; i < this.paintedMesh.subMeshCount; i++)
		{
			this.meshHold._TrianglesOfSubs[i] = new global::trisPerSubmesh();
			this.meshHold._TrianglesOfSubs[i].triangles = this.paintedMesh.GetTriangles(i);
		}
		this.meshHold._bindPoses = this.paintedMesh.bindposes;
		this.meshHold._boneWeights = this.paintedMesh.boneWeights;
		this.meshHold._bounds = this.paintedMesh.bounds;
		this.meshHold._subMeshCount = this.paintedMesh.subMeshCount;
		this.meshHold._tangents = this.paintedMesh.tangents;
		this.meshHold._uv = this.paintedMesh.uv;
		this.meshHold._uv2 = this.paintedMesh.uv2;
		this.meshHold._uv3 = this.paintedMesh.uv3;
		this.meshHold._colors = this.paintedMesh.colors;
		this.meshHold._uv4 = this.paintedMesh.uv4;
		base.GetComponent<MeshFilter>().sharedMesh = this.paintedMesh;
		if (base.GetComponent<MeshCollider>())
		{
			base.GetComponent<MeshCollider>().sharedMesh = this.paintedMesh;
		}
	}

	// Token: 0x060072E2 RID: 29410 RVA: 0x002897DC File Offset: 0x002879DC
	public void setWholeMesh(Mesh tmpMesh)
	{
		this.paintedMesh.vertices = tmpMesh.vertices;
		this.paintedMesh.triangles = tmpMesh.triangles;
		this.paintedMesh.normals = tmpMesh.normals;
		this.paintedMesh.colors = tmpMesh.colors;
		this.paintedMesh.uv = tmpMesh.uv;
		this.paintedMesh.uv2 = tmpMesh.uv2;
		this.paintedMesh.uv3 = tmpMesh.uv3;
		this.meshHold._vertices = tmpMesh.vertices;
		this.meshHold._triangles = tmpMesh.triangles;
		this.meshHold._normals = tmpMesh.normals;
		this.meshHold._colors = tmpMesh.colors;
		this.meshHold._uv = tmpMesh.uv;
		this.meshHold._uv2 = tmpMesh.uv2;
		this.meshHold._uv3 = tmpMesh.uv3;
	}

	// Token: 0x060072E3 RID: 29411 RVA: 0x002898D8 File Offset: 0x00287AD8
	public Vector3[] setVertices(Vector3[] _deformedVertices)
	{
		this.paintedMesh.vertices = _deformedVertices;
		this.meshHold._vertices = _deformedVertices;
		this.paintedMesh.RecalculateNormals();
		this.paintedMesh.RecalculateBounds();
		this.meshHold._normals = this.paintedMesh.normals;
		this.meshHold._bounds = this.paintedMesh.bounds;
		base.GetComponent<MeshCollider>().sharedMesh = null;
		if (base.GetComponent<MeshCollider>())
		{
			base.GetComponent<MeshCollider>().sharedMesh = this.paintedMesh;
		}
		return this.meshHold._normals;
	}

	// Token: 0x060072E4 RID: 29412 RVA: 0x00289974 File Offset: 0x00287B74
	public Vector3[] getVertices()
	{
		return this.paintedMesh.vertices;
	}

	// Token: 0x060072E5 RID: 29413 RVA: 0x00289984 File Offset: 0x00287B84
	public Vector3[] getNormals()
	{
		return this.paintedMesh.normals;
	}

	// Token: 0x060072E6 RID: 29414 RVA: 0x00289994 File Offset: 0x00287B94
	public int[] getTriangles()
	{
		return this.paintedMesh.triangles;
	}

	// Token: 0x060072E7 RID: 29415 RVA: 0x002899A4 File Offset: 0x00287BA4
	public void setTangents(Vector4[] _meshTangents)
	{
		this.paintedMesh.tangents = _meshTangents;
		this.meshHold._tangents = _meshTangents;
	}

	// Token: 0x060072E8 RID: 29416 RVA: 0x002899C0 File Offset: 0x00287BC0
	public Vector4[] getTangents()
	{
		return this.paintedMesh.tangents;
	}

	// Token: 0x060072E9 RID: 29417 RVA: 0x002899D0 File Offset: 0x00287BD0
	public void setColors(Color[] _vertexColors)
	{
		this.paintedMesh.colors = _vertexColors;
		this.meshHold._colors = _vertexColors;
	}

	// Token: 0x060072EA RID: 29418 RVA: 0x002899EC File Offset: 0x00287BEC
	public Color[] getColors()
	{
		return this.paintedMesh.colors;
	}

	// Token: 0x060072EB RID: 29419 RVA: 0x002899FC File Offset: 0x00287BFC
	public Vector2[] getUVs()
	{
		return this.paintedMesh.uv;
	}

	// Token: 0x060072EC RID: 29420 RVA: 0x00289A0C File Offset: 0x00287C0C
	public void setUV4s(Vector2[] _uv4s)
	{
		this.paintedMesh.uv4 = _uv4s;
		this.meshHold._uv4 = _uv4s;
	}

	// Token: 0x060072ED RID: 29421 RVA: 0x00289A28 File Offset: 0x00287C28
	public Vector2[] getUV4s()
	{
		return this.paintedMesh.uv4;
	}

	// Token: 0x060072EE RID: 29422 RVA: 0x00289A38 File Offset: 0x00287C38
	public void unlink()
	{
		this.init(this.paintedMesh, false);
	}

	// Token: 0x060072EF RID: 29423 RVA: 0x00289A48 File Offset: 0x00287C48
	public void rebuild()
	{
		if (!base.GetComponent<MeshFilter>())
		{
			return;
		}
		this.paintedMesh = new Mesh();
		this.paintedMesh.hideFlags = HideFlags.HideAndDontSave;
		this.paintedMesh.name = "vpp_" + base.gameObject.name;
		if (this.meshHold == null || this.meshHold._vertices.Length == 0 || this.meshHold._TrianglesOfSubs.Length == 0)
		{
			this.paintedMesh.subMeshCount = this._subMeshCount;
			this.paintedMesh.vertices = this._vertices;
			this.paintedMesh.normals = this._normals;
			this.paintedMesh.triangles = this._triangles;
			this.meshHold._TrianglesOfSubs = new global::trisPerSubmesh[this.paintedMesh.subMeshCount];
			for (int i = 0; i < this.paintedMesh.subMeshCount; i++)
			{
				this.meshHold._TrianglesOfSubs[i] = new global::trisPerSubmesh();
				this.meshHold._TrianglesOfSubs[i].triangles = this.paintedMesh.GetTriangles(i);
			}
			this.paintedMesh.bindposes = this._bindPoses;
			this.paintedMesh.boneWeights = this._boneWeights;
			this.paintedMesh.bounds = this._bounds;
			this.paintedMesh.tangents = this._tangents;
			this.paintedMesh.uv = this._uv;
			this.paintedMesh.uv2 = this._uv2;
			this.paintedMesh.uv3 = this._uv3;
			this.paintedMesh.colors = this._colors;
			this.paintedMesh.uv4 = this._uv4;
			this.init(this.paintedMesh, true);
			return;
		}
		this.paintedMesh.subMeshCount = this.meshHold._subMeshCount;
		this.paintedMesh.vertices = this.meshHold._vertices;
		this.paintedMesh.normals = this.meshHold._normals;
		for (int j = 0; j < this.meshHold._subMeshCount; j++)
		{
			this.paintedMesh.SetTriangles(this.meshHold._TrianglesOfSubs[j].triangles, j);
		}
		this.paintedMesh.bindposes = this.meshHold._bindPoses;
		this.paintedMesh.boneWeights = this.meshHold._boneWeights;
		this.paintedMesh.bounds = this.meshHold._bounds;
		this.paintedMesh.tangents = this.meshHold._tangents;
		this.paintedMesh.uv = this.meshHold._uv;
		this.paintedMesh.uv2 = this.meshHold._uv2;
		this.paintedMesh.uv3 = this.meshHold._uv3;
		this.paintedMesh.colors = this.meshHold._colors;
		this.paintedMesh.uv4 = this.meshHold._uv4;
		this.init(this.paintedMesh, true);
	}

	// Token: 0x060072F0 RID: 29424 RVA: 0x00289D58 File Offset: 0x00287F58
	private void Start()
	{
		if (!this.paintedMesh || this.meshHold == null)
		{
			this.rebuild();
		}
	}

	// Token: 0x04006C7C RID: 27772
	[HideInInspector]
	public Mesh originalMesh;

	// Token: 0x04006C7D RID: 27773
	[HideInInspector]
	public Mesh paintedMesh;

	// Token: 0x04006C7E RID: 27774
	[HideInInspector]
	public global::MeshHolder meshHold;

	// Token: 0x04006C7F RID: 27775
	[HideInInspector]
	public Vector3[] _vertices;

	// Token: 0x04006C80 RID: 27776
	[HideInInspector]
	public Vector3[] _normals;

	// Token: 0x04006C81 RID: 27777
	[HideInInspector]
	public int[] _triangles;

	// Token: 0x04006C82 RID: 27778
	[HideInInspector]
	public int[][] _Subtriangles;

	// Token: 0x04006C83 RID: 27779
	[HideInInspector]
	public Matrix4x4[] _bindPoses;

	// Token: 0x04006C84 RID: 27780
	[HideInInspector]
	public BoneWeight[] _boneWeights;

	// Token: 0x04006C85 RID: 27781
	[HideInInspector]
	public Bounds _bounds;

	// Token: 0x04006C86 RID: 27782
	[HideInInspector]
	public int _subMeshCount;

	// Token: 0x04006C87 RID: 27783
	[HideInInspector]
	public Vector4[] _tangents;

	// Token: 0x04006C88 RID: 27784
	[HideInInspector]
	public Vector2[] _uv;

	// Token: 0x04006C89 RID: 27785
	[HideInInspector]
	public Vector2[] _uv2;

	// Token: 0x04006C8A RID: 27786
	[HideInInspector]
	public Vector2[] _uv3;

	// Token: 0x04006C8B RID: 27787
	[HideInInspector]
	public Color[] _colors;

	// Token: 0x04006C8C RID: 27788
	[HideInInspector]
	public Vector2[] _uv4;
}
