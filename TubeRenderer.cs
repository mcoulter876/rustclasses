using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000BA4 RID: 2980
public class TubeRenderer : FacepunchBehaviour
{
	// Token: 0x06005908 RID: 22792 RVA: 0x001F7984 File Offset: 0x001F5B84
	public void ClearPositions()
	{
		this.points.Clear();
	}

	// Token: 0x06005909 RID: 22793 RVA: 0x001F7994 File Offset: 0x001F5B94
	public void SetPosition(int index, Vector3 position)
	{
		if (index < 0 || index >= this.points.Count)
		{
			return;
		}
		this.points[index] = position;
	}

	// Token: 0x0600590A RID: 22794 RVA: 0x001F79B8 File Offset: 0x001F5BB8
	public void SetPositions(List<Vector3> positions)
	{
		this.points.Clear();
		this.points.AddRange(positions);
	}

	// Token: 0x0600590B RID: 22795 RVA: 0x001F79D4 File Offset: 0x001F5BD4
	public void UpdateRenderer()
	{
		this.GenerateTube(this.points, this.Radius, this.Segments, this.HemisphereRings);
	}

	// Token: 0x0600590C RID: 22796 RVA: 0x001F79F4 File Offset: 0x001F5BF4
	private void SetupMesh()
	{
		this.mesh = new Mesh
		{
			name = "Tube Mesh"
		};
		this.mesh.MarkDynamic();
		MeshFilter meshFilter = base.GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		meshFilter.mesh = this.mesh;
		if (base.GetComponent<MeshRenderer>() == null)
		{
			base.gameObject.AddComponent<MeshRenderer>();
		}
	}

	// Token: 0x0600590D RID: 22797 RVA: 0x001F7A64 File Offset: 0x001F5C64
	private void GenerateTube(List<Vector3> points, float radius, int segments, int rings)
	{
		if (points == null || points.Count < 2)
		{
			return;
		}
		using (TimeWarning.New("TubeRenderer.GenerateTube", 0))
		{
			if (this.mesh == null)
			{
				this.SetupMesh();
			}
			List<Vector3> list = Pool.Get<List<Vector3>>();
			List<int> list2 = Pool.Get<List<int>>();
			List<Vector2> list3 = Pool.Get<List<Vector2>>();
			List<Quaternion> list4 = Pool.Get<List<Quaternion>>();
			List<float> list5 = Pool.Get<List<float>>();
			int num = 0;
			this.ComputeParallelTransportFrames(points, list4);
			list5.Add(0f);
			float num2 = 0f;
			for (int i = 1; i < points.Count; i++)
			{
				float num3 = Vector3.Distance(points[i - 1], points[i]);
				num2 += num3;
				list5.Add(num2);
			}
			for (int j = 0; j < points.Count; j++)
			{
				Vector3 center = this.useLocalPositions ? points[j] : base.transform.InverseTransformPoint(points[j]);
				float v = (num2 > 0f) ? (list5[j] / num2) : 0f;
				this.AppendRing(list, list3, list4[j], center, radius, segments, v);
				if (j > 0)
				{
					this.BridgeLastTwoRings(list2, num, segments);
				}
				num += segments + 1;
			}
			if (this.EnableCaps)
			{
				this.AppendHemisphereCap(list, list2, list3, ref num, points[0], list4[0], radius, segments, rings, -1);
				List<Vector3> verts = list;
				List<int> tris = list2;
				List<Vector2> uvs = list3;
				Vector3 position = points[points.Count - 1];
				List<Quaternion> list6 = list4;
				this.AppendHemisphereCap(verts, tris, uvs, ref num, position, list6[list6.Count - 1], radius, segments, rings, 1);
			}
			else
			{
				this.AppendFlatCap(list, list2, list3, ref num, points[0], list4[0], radius, segments, -1);
				List<Vector3> verts2 = list;
				List<int> tris2 = list2;
				List<Vector2> uvs2 = list3;
				Vector3 position2 = points[points.Count - 1];
				List<Quaternion> list7 = list4;
				this.AppendFlatCap(verts2, tris2, uvs2, ref num, position2, list7[list7.Count - 1], radius, segments, 1);
			}
			this.mesh.Clear();
			this.mesh.SetVertices(list);
			this.mesh.SetUVs(0, list3);
			this.mesh.SetTriangles(list2, 0);
			this.mesh.RecalculateNormals();
			this.mesh.RecalculateBounds();
			Pool.FreeUnmanaged<Vector3>(ref list);
			Pool.FreeUnmanaged<int>(ref list2);
			Pool.FreeUnmanaged<Quaternion>(ref list4);
			Pool.FreeUnmanaged<Vector2>(ref list3);
			Pool.FreeUnmanaged<float>(ref list5);
		}
	}

	// Token: 0x0600590E RID: 22798 RVA: 0x001F7CD8 File Offset: 0x001F5ED8
	private void ComputeParallelTransportFrames(List<Vector3> points, List<Quaternion> rotations)
	{
		rotations.Clear();
		if (points.Count < 2)
		{
			return;
		}
		Vector3 vector = (points[1] - points[0]).normalized;
		Vector3 rhs = (Mathf.Abs(Vector3.Dot(vector, Vector3.up)) < 0.99f) ? Vector3.up : Vector3.right;
		Vector3 vector2 = Vector3.Cross(vector, rhs).normalized;
		Vector3 normalized = Vector3.Cross(vector, vector2).normalized;
		rotations.Add(Quaternion.LookRotation(vector, normalized));
		for (int i = 1; i < points.Count; i++)
		{
			Vector3 normalized2 = (points[i] - points[i - 1]).normalized;
			Vector3 vector3 = Quaternion.FromToRotation(vector, normalized2) * vector2;
			Vector3 normalized3 = Vector3.Cross(normalized2, vector3).normalized;
			rotations.Add(Quaternion.LookRotation(normalized2, normalized3));
			vector = normalized2;
			vector2 = vector3;
		}
	}

	// Token: 0x0600590F RID: 22799 RVA: 0x001F7DD8 File Offset: 0x001F5FD8
	private void AppendRing(List<Vector3> verts, List<Vector2> uvs, Quaternion rotation, Vector3 center, float radius, int segments, float v)
	{
		Vector3 a = rotation * Vector3.right;
		Vector3 a2 = rotation * Vector3.up;
		for (int i = 0; i <= segments; i++)
		{
			float f = (float)i / (float)segments * 3.1415927f * 2f;
			Vector3 a3 = Mathf.Cos(f) * a + Mathf.Sin(f) * a2;
			verts.Add(center + a3 * radius);
			uvs.Add(new Vector2((float)i / (float)segments, v));
		}
	}

	// Token: 0x06005910 RID: 22800 RVA: 0x001F7E68 File Offset: 0x001F6068
	private void BridgeLastTwoRings(List<int> tris, int vertOffset, int segments)
	{
		int num = vertOffset - (segments + 1);
		for (int i = 0; i < segments; i++)
		{
			int item = num + i;
			int item2 = num + i + 1;
			int item3 = vertOffset + i;
			int item4 = vertOffset + i + 1;
			tris.Add(item);
			tris.Add(item2);
			tris.Add(item3);
			tris.Add(item2);
			tris.Add(item4);
			tris.Add(item3);
		}
	}

	// Token: 0x06005911 RID: 22801 RVA: 0x001F7ECC File Offset: 0x001F60CC
	private void AppendFlatCap(List<Vector3> verts, List<int> tris, List<Vector2> uvs, ref int vertOffset, Vector3 position, Quaternion rotation, float radius, int segments, int direction)
	{
		position = (this.useLocalPositions ? position : base.transform.InverseTransformPoint(position));
		Vector3 a = rotation * Vector3.right;
		Vector3 a2 = rotation * Vector3.up;
		int count = verts.Count;
		verts.Add(position);
		uvs.Add(new Vector2(0.5f, 0.5f));
		for (int i = 0; i <= segments; i++)
		{
			float f = (float)i / (float)segments * 3.1415927f * 2f;
			Vector3 a3 = Mathf.Cos(f) * a + Mathf.Sin(f) * a2;
			verts.Add(position + a3 * radius);
			float x = Mathf.Cos(f) * 0.5f + 0.5f;
			float y = Mathf.Sin(f) * 0.5f + 0.5f;
			uvs.Add(new Vector2(x, y));
		}
		for (int j = 0; j < segments; j++)
		{
			int item = count + j + 1;
			int item2 = count + j + 2;
			if (direction == 1)
			{
				tris.Add(count);
				tris.Add(item);
				tris.Add(item2);
			}
			else
			{
				tris.Add(count);
				tris.Add(item2);
				tris.Add(item);
			}
		}
		vertOffset += segments + 2;
	}

	// Token: 0x06005912 RID: 22802 RVA: 0x001F802C File Offset: 0x001F622C
	private void AppendHemisphereCap(List<Vector3> verts, List<int> tris, List<Vector2> uvs, ref int vertOffset, Vector3 position, Quaternion rotation, float radius, int segments, int rings, int direction)
	{
		position = (this.useLocalPositions ? position : base.transform.InverseTransformPoint(position));
		List<Vector3> list = Pool.Get<List<Vector3>>();
		List<Vector2> list2 = Pool.Get<List<Vector2>>();
		for (int i = 0; i <= rings; i++)
		{
			float f = (float)i / (float)rings * 3.1415927f / 2f;
			for (int j = 0; j <= segments; j++)
			{
				float f2 = (float)j / (float)segments * 3.1415927f * 2f;
				float num = Mathf.Sin(f);
				Vector3 a = new Vector3(Mathf.Cos(f2) * num, Mathf.Sin(f2) * num, Mathf.Cos(f) * (float)direction);
				Vector3 item = rotation * (a * radius) + position;
				list.Add(item);
				float x = Mathf.Cos(f2) * num * 0.5f + 0.5f;
				float y = Mathf.Sin(f2) * num * 0.5f + 0.5f;
				list2.Add(new Vector2(x, y));
			}
		}
		int count = verts.Count;
		verts.AddRange(list);
		uvs.AddRange(list2);
		for (int k = 0; k < rings; k++)
		{
			for (int l = 0; l < segments; l++)
			{
				int num2 = count + k * (segments + 1) + l;
				int item2 = num2 + 1;
				int num3 = num2 + (segments + 1);
				int item3 = num3 + 1;
				if (direction == 0)
				{
					tris.Add(num2);
					tris.Add(item2);
					tris.Add(num3);
					tris.Add(item2);
					tris.Add(item3);
					tris.Add(num3);
				}
				else
				{
					tris.Add(num2);
					tris.Add(num3);
					tris.Add(item2);
					tris.Add(item2);
					tris.Add(num3);
					tris.Add(item3);
				}
			}
		}
		vertOffset += list.Count;
		Pool.FreeUnmanaged<Vector3>(ref list);
		Pool.FreeUnmanaged<Vector2>(ref list2);
	}

	// Token: 0x040046A7 RID: 18087
	[Range(3f, 64f)]
	[Header("Settings")]
	public int Segments = 12;

	// Token: 0x040046A8 RID: 18088
	public float Radius = 0.1f;

	// Token: 0x040046A9 RID: 18089
	public bool useLocalPositions;

	// Token: 0x040046AA RID: 18090
	[Header("Caps")]
	public bool EnableCaps = true;

	// Token: 0x040046AB RID: 18091
	[Range(1f, 8f)]
	public int HemisphereRings = 4;

	// Token: 0x040046AC RID: 18092
	[NonSerialized]
	public List<Vector3> points = new List<Vector3>();

	// Token: 0x040046AD RID: 18093
	private Mesh mesh;
}
