using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Facepunch;
using UnityEngine;

// Token: 0x02000CCD RID: 3277
[CreateAssetMenu(menuName = "Rust/Missions/WorldPositionGenerator")]
public class WorldPositionGenerator : ScriptableObject
{
	// Token: 0x06005DCD RID: 24013 RVA: 0x00212A28 File Offset: 0x00210C28
	public bool TrySample(Vector3 origin, float minDist, float maxDist, float minDist_2x, float maxDist_2x, bool checkBlockedPoints, out Vector3 position)
	{
		global::WorldPositionGenerator.<>c__DisplayClass10_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		bool result;
		using (TimeWarning.New("WorldPositionGenerator.TrySample", 0))
		{
			if (this._quadtree == null)
			{
				this.PrecalculatePositions();
			}
			CS$<>8__locals1.inclusion = new Rect(origin.x - maxDist, origin.z - maxDist, maxDist_2x, maxDist_2x);
			CS$<>8__locals1.exclusion = new Rect(origin.x - minDist, origin.z - minDist, minDist_2x, minDist_2x);
			CS$<>8__locals1.blockedRects = Pool.Get<BufferList<Rect>>();
			if (checkBlockedPoints)
			{
				foreach (ListHashSet<Vector3> listHashSet in global::BaseMission.blockedPoints.Values)
				{
					for (int i = 0; i < listHashSet.Count; i++)
					{
						Vector3 vector = listHashSet[i];
						Rect element = new Rect(vector.x - 10f, vector.z - 10f, 20f, 20f);
						CS$<>8__locals1.blockedRects.Add(element);
					}
				}
			}
			CS$<>8__locals1.candidates = Pool.Get<BufferList<global::ByteQuadtree.Element>>();
			CS$<>8__locals1.candidates.Add(this._quadtree.Root);
			for (int j = 0; j < CS$<>8__locals1.candidates.Count; j++)
			{
				global::ByteQuadtree.Element element2 = CS$<>8__locals1.candidates[j];
				if (!element2.IsLeaf)
				{
					CS$<>8__locals1.candidates.RemoveUnordered(j--);
					this.<TrySample>g__EvaluateCandidate|10_0(element2.Child1, ref CS$<>8__locals1);
					this.<TrySample>g__EvaluateCandidate|10_0(element2.Child2, ref CS$<>8__locals1);
					this.<TrySample>g__EvaluateCandidate|10_0(element2.Child3, ref CS$<>8__locals1);
					this.<TrySample>g__EvaluateCandidate|10_0(element2.Child4, ref CS$<>8__locals1);
				}
			}
			if (CS$<>8__locals1.candidates.Count == 0)
			{
				position = origin;
				Pool.FreeUnmanaged<global::ByteQuadtree.Element>(ref CS$<>8__locals1.candidates);
				Pool.FreeUnmanaged<Rect>(ref CS$<>8__locals1.blockedRects);
				result = false;
			}
			else
			{
				Vector3 vector3;
				if (this.CheckSphereRadius > 1E-45f)
				{
					while (CS$<>8__locals1.candidates.Count != 0)
					{
						int index = UnityEngine.Random.Range(0, CS$<>8__locals1.candidates.Count);
						global::ByteQuadtree.Element element3 = CS$<>8__locals1.candidates[index];
						Vector3 vector2 = this.<TrySample>g__GetElementRect|10_1(element3, ref CS$<>8__locals1).center.XZ3D();
						vector2.y = global::TerrainMeta.HeightMap.GetHeight(vector2);
						if (!Physics.CheckSphere(vector2, this.CheckSphereRadius, this.CheckSphereMask.value))
						{
							vector3 = vector2;
							goto IL_2E1;
						}
						CS$<>8__locals1.candidates.RemoveAt(index);
					}
					position = Vector3.zero;
					return false;
				}
				global::ByteQuadtree.Element element4 = CS$<>8__locals1.candidates[UnityEngine.Random.Range(0, CS$<>8__locals1.candidates.Count)];
				Rect rect = this.<TrySample>g__GetElementRect|10_1(element4, ref CS$<>8__locals1);
				vector3 = (rect.min + rect.size * new Vector2(UnityEngine.Random.value, UnityEngine.Random.value)).XZ3D();
				IL_2E1:
				position = vector3.WithY(this.aboveWater ? global::WaterLevel.GetWaterOrTerrainSurface(vector3, false, false, null) : global::TerrainMeta.HeightMap.GetHeight(vector3));
				Pool.FreeUnmanaged<global::ByteQuadtree.Element>(ref CS$<>8__locals1.candidates);
				Pool.FreeUnmanaged<Rect>(ref CS$<>8__locals1.blockedRects);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06005DCE RID: 24014 RVA: 0x00212DA0 File Offset: 0x00210FA0
	public void PrecalculatePositions()
	{
		int res = Mathf.NextPowerOfTwo((int)(global::World.Size * 0.25f));
		byte[] map = new byte[res * res];
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float normX = ((float)i + 0.5f) / (float)res;
				float normZ = ((float)z + 0.5f) / (float)res;
				float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
				if (factor > 0f && this.MaxSlopeRadius > 0f)
				{
					global::TerrainMeta.HeightMap.ForEach(normX, normZ, this.MaxSlopeRadius / (float)res, delegate(int slopeX, int slopeZ)
					{
						if (global::TerrainMeta.HeightMap.GetSlope(slopeX, slopeZ) > this.MaxSlopeDegrees)
						{
							factor = 0f;
						}
					});
				}
				map[z * res + i] = (byte)((factor >= this.FilterCutoff) ? (255f * factor) : 0f);
			}
		});
		this._origin = global::TerrainMeta.Position;
		this._area = global::TerrainMeta.Size;
		this._quadtree = new global::ByteQuadtree();
		this._quadtree.UpdateValues(map);
	}

	// Token: 0x06005DD0 RID: 24016 RVA: 0x00212E58 File Offset: 0x00211058
	[CompilerGenerated]
	private void <TrySample>g__EvaluateCandidate|10_0(global::ByteQuadtree.Element child, ref global::WorldPositionGenerator.<>c__DisplayClass10_0 A_2)
	{
		if (child.Value == 0U)
		{
			return;
		}
		Rect rect = this.<TrySample>g__GetElementRect|10_1(child, ref A_2);
		if (!rect.Overlaps(A_2.inclusion))
		{
			return;
		}
		if (A_2.exclusion.Contains(rect.min) && A_2.exclusion.Contains(rect.max))
		{
			return;
		}
		if (A_2.blockedRects.Count > 0)
		{
			for (int i = 0; i < A_2.blockedRects.Count; i++)
			{
				Rect rect2 = A_2.blockedRects[i];
				if (rect2.Contains(rect.min) && rect2.Contains(rect.max))
				{
					return;
				}
			}
		}
		A_2.candidates.Add(child);
	}

	// Token: 0x06005DD1 RID: 24017 RVA: 0x00212F10 File Offset: 0x00211110
	[CompilerGenerated]
	private Rect <TrySample>g__GetElementRect|10_1(global::ByteQuadtree.Element element, ref global::WorldPositionGenerator.<>c__DisplayClass10_0 A_2)
	{
		int num = 1 << element.Depth;
		float num2 = 1f / (float)num;
		Vector2 vector = element.Coords * num2;
		return new Rect(this._origin.x + vector.x * this._area.x, this._origin.z + vector.y * this._area.z, this._area.x * num2, this._area.z * num2);
	}

	// Token: 0x04004C6E RID: 19566
	public global::SpawnFilter Filter = new global::SpawnFilter();

	// Token: 0x04004C6F RID: 19567
	public float FilterCutoff;

	// Token: 0x04004C70 RID: 19568
	public bool aboveWater;

	// Token: 0x04004C71 RID: 19569
	public float MaxSlopeRadius;

	// Token: 0x04004C72 RID: 19570
	public float MaxSlopeDegrees = 90f;

	// Token: 0x04004C73 RID: 19571
	public float CheckSphereRadius;

	// Token: 0x04004C74 RID: 19572
	public LayerMask CheckSphereMask;

	// Token: 0x04004C75 RID: 19573
	private Vector3 _origin;

	// Token: 0x04004C76 RID: 19574
	private Vector3 _area;

	// Token: 0x04004C77 RID: 19575
	private global::ByteQuadtree _quadtree;
}
