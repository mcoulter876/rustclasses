using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B44 RID: 2884
public class SpawnDistribution
{
	// Token: 0x060056F1 RID: 22257 RVA: 0x001EDD84 File Offset: 0x001EBF84
	public SpawnDistribution(global::SpawnHandler handler, byte[] baseValues, Vector3 origin, Vector3 area)
	{
		this.Handler = handler;
		this.quadtree.UpdateValues(baseValues);
		this.origin = origin;
		float num = 0f;
		for (int i = 0; i < baseValues.Length; i++)
		{
			num += (float)baseValues[i];
		}
		this.Density = num / (float)(255 * baseValues.Length);
		this.Count = 0;
		this.area = new Vector3(area.x / (float)this.quadtree.Size, area.y, area.z / (float)this.quadtree.Size);
		this.grid = new WorldSpaceGrid<int>(area.x, 20f, WorldSpaceGrid.RoundingMode.Up);
	}

	// Token: 0x060056F2 RID: 22258 RVA: 0x001EDE50 File Offset: 0x001EC050
	public bool Sample(out Vector3 spawnPos, out Quaternion spawnRot, bool alignToNormal = false, float dithering = 0f, float radius = 0f, global::SpawnFilter filter = null, float cutoff = 0f)
	{
		return this.Sample(out spawnPos, out spawnRot, this.SampleNode(), alignToNormal, dithering, radius, filter, cutoff);
	}

	// Token: 0x060056F3 RID: 22259 RVA: 0x001EDE74 File Offset: 0x001EC074
	public bool Sample(out Vector3 spawnPos, out Quaternion spawnRot, global::ByteQuadtree.Element node, bool alignToNormal = false, float dithering = 0f, float radius = 0f, global::SpawnFilter filter = null, float cutoff = 0f)
	{
		if (this.Handler == null || global::TerrainMeta.HeightMap == null)
		{
			spawnPos = Vector3.zero;
			spawnRot = Quaternion.identity;
			return false;
		}
		LayerMask placementMask = this.Handler.PlacementMask;
		LayerMask placementCheckMask = this.Handler.PlacementCheckMask;
		float placementCheckHeight = this.Handler.PlacementCheckHeight;
		LayerMask radiusCheckMask = this.Handler.RadiusCheckMask;
		float radiusCheckDistance = this.Handler.RadiusCheckDistance;
		for (int i = 0; i < 15; i++)
		{
			spawnPos = this.origin;
			spawnPos.x += node.Coords.x * this.area.x;
			spawnPos.z += node.Coords.y * this.area.z;
			spawnPos.x += UnityEngine.Random.value * this.area.x;
			spawnPos.z += UnityEngine.Random.value * this.area.z;
			spawnPos.x += UnityEngine.Random.Range(-dithering, dithering);
			spawnPos.z += UnityEngine.Random.Range(-dithering, dithering);
			Vector3 vector = new Vector3(spawnPos.x, global::TerrainMeta.HeightMap.GetHeight(spawnPos), spawnPos.z);
			if (vector.y > spawnPos.y && (filter == null || filter.GetFactor(spawnPos, true, 0f) > cutoff))
			{
				if (placementCheckMask != 0)
				{
					RaycastHit raycastHit;
					bool flag;
					if (radius == 0f)
					{
						flag = Physics.Raycast(vector + Vector3.up * placementCheckHeight, Vector3.down, out raycastHit, placementCheckHeight, placementCheckMask);
					}
					else
					{
						flag = Physics.SphereCast(vector + Vector3.up * placementCheckHeight, radius, Vector3.down, out raycastHit, placementCheckHeight, placementCheckMask);
					}
					if (flag)
					{
						if ((1 << raycastHit.transform.gameObject.layer & placementMask) == 0)
						{
							goto IL_29F;
						}
						vector.y = raycastHit.point.y;
					}
				}
				if (radiusCheckMask == 0 || !Physics.CheckSphere(vector, radiusCheckDistance, radiusCheckMask))
				{
					spawnPos.y = vector.y;
					spawnRot = Quaternion.Euler(new Vector3(0f, UnityEngine.Random.Range(0f, 360f), 0f));
					if (alignToNormal)
					{
						Vector3 normal = global::TerrainMeta.HeightMap.GetNormal(spawnPos);
						spawnRot = UnityEngine.QuaternionEx.LookRotationForcedUp(spawnRot * Vector3.forward, normal);
					}
					return true;
				}
			}
			IL_29F:;
		}
		spawnPos = Vector3.zero;
		spawnRot = Quaternion.identity;
		return false;
	}

	// Token: 0x060056F4 RID: 22260 RVA: 0x001EE148 File Offset: 0x001EC348
	public global::ByteQuadtree.Element SampleNode()
	{
		global::ByteQuadtree.Element result = this.quadtree.Root;
		while (!result.IsLeaf)
		{
			result = result.RandChild;
		}
		return result;
	}

	// Token: 0x060056F5 RID: 22261 RVA: 0x001EE178 File Offset: 0x001EC378
	public void AddInstance(global::Spawnable spawnable)
	{
		this.UpdateCount(spawnable, 1);
	}

	// Token: 0x060056F6 RID: 22262 RVA: 0x001EE184 File Offset: 0x001EC384
	public void RemoveInstance(global::Spawnable spawnable)
	{
		this.UpdateCount(spawnable, -1);
	}

	// Token: 0x060056F7 RID: 22263 RVA: 0x001EE190 File Offset: 0x001EC390
	private void UpdateCount(global::Spawnable spawnable, int delta)
	{
		this.Count += delta;
		WorldSpaceGrid<int> worldSpaceGrid = this.grid;
		Vector3 spawnPosition = spawnable.SpawnPosition;
		worldSpaceGrid[spawnPosition] += delta;
		global::BaseEntity component = spawnable.GetComponent<global::BaseEntity>();
		if (component)
		{
			int num;
			if (this.dict.TryGetValue(component.prefabID, out num))
			{
				this.dict[component.prefabID] = num + delta;
				return;
			}
			num = delta;
			this.dict.Add(component.prefabID, num);
		}
	}

	// Token: 0x060056F8 RID: 22264 RVA: 0x001EE218 File Offset: 0x001EC418
	public int GetCount(uint prefabID)
	{
		int result;
		this.dict.TryGetValue(prefabID, out result);
		return result;
	}

	// Token: 0x060056F9 RID: 22265 RVA: 0x001EE238 File Offset: 0x001EC438
	public int GetCount(Vector3 position)
	{
		return this.grid[position];
	}

	// Token: 0x060056FA RID: 22266 RVA: 0x001EE248 File Offset: 0x001EC448
	public float GetGridCellArea()
	{
		return this.grid.CellArea;
	}

	// Token: 0x0400451A RID: 17690
	internal global::SpawnHandler Handler;

	// Token: 0x0400451B RID: 17691
	public float Density;

	// Token: 0x0400451C RID: 17692
	public int Count;

	// Token: 0x0400451D RID: 17693
	private WorldSpaceGrid<int> grid;

	// Token: 0x0400451E RID: 17694
	private Dictionary<uint, int> dict = new Dictionary<uint, int>();

	// Token: 0x0400451F RID: 17695
	private global::ByteQuadtree quadtree = new global::ByteQuadtree();

	// Token: 0x04004520 RID: 17696
	private Vector3 origin;

	// Token: 0x04004521 RID: 17697
	private Vector3 area;
}
