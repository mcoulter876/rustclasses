using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000D64 RID: 3428
public class AsyncTerrainNavMeshBake : CustomYieldInstruction
{
	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x06005FD9 RID: 24537 RVA: 0x00221420 File Offset: 0x0021F620
	public override bool keepWaiting
	{
		get
		{
			return this.worker != null;
		}
	}

	// Token: 0x1700076D RID: 1901
	// (get) Token: 0x06005FDA RID: 24538 RVA: 0x0022142C File Offset: 0x0021F62C
	public bool isDone
	{
		get
		{
			return this.worker == null;
		}
	}

	// Token: 0x06005FDB RID: 24539 RVA: 0x00221438 File Offset: 0x0021F638
	public NavMeshBuildSource CreateNavMeshBuildSource()
	{
		return new NavMeshBuildSource
		{
			transform = Matrix4x4.TRS(this.pivot, Quaternion.identity, Vector3.one),
			shape = NavMeshBuildSourceShape.Mesh,
			sourceObject = this.mesh
		};
	}

	// Token: 0x06005FDC RID: 24540 RVA: 0x00221480 File Offset: 0x0021F680
	public NavMeshBuildSource CreateNavMeshBuildSource(int area)
	{
		NavMeshBuildSource result = this.CreateNavMeshBuildSource();
		result.area = area;
		return result;
	}

	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06005FDD RID: 24541 RVA: 0x002214A0 File Offset: 0x0021F6A0
	public Mesh mesh
	{
		get
		{
			Mesh mesh = new Mesh();
			if (this.vertices != null)
			{
				mesh.SetVertices(this.vertices);
				Pool.FreeUnmanaged<Vector3>(ref this.vertices);
			}
			if (this.normals != null)
			{
				mesh.SetNormals(this.normals);
				Pool.FreeUnmanaged<Vector3>(ref this.normals);
			}
			if (this.triangles != null)
			{
				mesh.SetTriangles(this.triangles, 0);
				Pool.FreeUnmanaged<int>(ref this.triangles);
			}
			if (this.indices != null)
			{
				Pool.FreeUnmanaged<int>(ref this.indices);
			}
			return mesh;
		}
	}

	// Token: 0x06005FDE RID: 24542 RVA: 0x00221528 File Offset: 0x0021F728
	public AsyncTerrainNavMeshBake(Vector3 pivot, int width, int height, bool normal, bool alpha)
	{
		this.pivot = pivot;
		this.width = width;
		this.height = height;
		this.normal = normal;
		this.alpha = alpha;
		this.indices = Pool.Get<List<int>>();
		this.vertices = Pool.Get<List<Vector3>>();
		this.normals = (normal ? Pool.Get<List<Vector3>>() : null);
		this.triangles = Pool.Get<List<int>>();
		this.Invoke();
	}

	// Token: 0x06005FDF RID: 24543 RVA: 0x0022159C File Offset: 0x0021F79C
	private void DoWork()
	{
		Vector3 vector = new Vector3((float)(this.width / 2), 0f, (float)(this.height / 2));
		Vector3 b = new Vector3(this.pivot.x - vector.x, 0f, this.pivot.z - vector.z);
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainAlphaMap alphaMap = global::TerrainMeta.AlphaMap;
		int num = 0;
		for (int i = 0; i <= this.height; i++)
		{
			int j = 0;
			while (j <= this.width)
			{
				Vector3 worldPos = new Vector3((float)j, 0f, (float)i) + b;
				Vector3 item = new Vector3((float)j, 0f, (float)i) - vector;
				float num2 = heightMap.GetHeight(worldPos);
				if (num2 < -1f)
				{
					this.indices.Add(-1);
				}
				else if (this.alpha && alphaMap.GetAlpha(worldPos) < 0.1f)
				{
					this.indices.Add(-1);
				}
				else
				{
					if (this.normal)
					{
						Vector3 item2 = heightMap.GetNormal(worldPos);
						this.normals.Add(item2);
					}
					worldPos.y = (item.y = num2 - this.pivot.y);
					this.indices.Add(this.vertices.Count);
					this.vertices.Add(item);
				}
				j++;
				num++;
			}
		}
		int num3 = 0;
		int k = 0;
		while (k < this.height)
		{
			int l = 0;
			while (l < this.width)
			{
				int num4 = this.indices[num3];
				int num5 = this.indices[num3 + this.width + 1];
				int num6 = this.indices[num3 + 1];
				int num7 = this.indices[num3 + 1];
				int num8 = this.indices[num3 + this.width + 1];
				int num9 = this.indices[num3 + this.width + 2];
				if (num4 != -1 && num5 != -1 && num6 != -1)
				{
					this.triangles.Add(num4);
					this.triangles.Add(num5);
					this.triangles.Add(num6);
				}
				if (num7 != -1 && num8 != -1 && num9 != -1)
				{
					this.triangles.Add(num7);
					this.triangles.Add(num8);
					this.triangles.Add(num9);
				}
				l++;
				num3++;
			}
			k++;
			num3++;
		}
	}

	// Token: 0x06005FE0 RID: 24544 RVA: 0x00221848 File Offset: 0x0021FA48
	private void Invoke()
	{
		this.worker = new Action(this.DoWork);
		this.worker.BeginInvoke(new AsyncCallback(this.Callback), null);
	}

	// Token: 0x06005FE1 RID: 24545 RVA: 0x00221878 File Offset: 0x0021FA78
	private void Callback(IAsyncResult result)
	{
		this.worker.EndInvoke(result);
		this.worker = null;
	}

	// Token: 0x04004F10 RID: 20240
	private List<int> indices;

	// Token: 0x04004F11 RID: 20241
	private List<Vector3> vertices;

	// Token: 0x04004F12 RID: 20242
	private List<Vector3> normals;

	// Token: 0x04004F13 RID: 20243
	private List<int> triangles;

	// Token: 0x04004F14 RID: 20244
	private Vector3 pivot;

	// Token: 0x04004F15 RID: 20245
	private int width;

	// Token: 0x04004F16 RID: 20246
	private int height;

	// Token: 0x04004F17 RID: 20247
	private bool normal;

	// Token: 0x04004F18 RID: 20248
	private bool alpha;

	// Token: 0x04004F19 RID: 20249
	private Action worker;
}
