using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D87 RID: 3463
public class DungeonGridInfo : global::LandmarkInfo
{
	// Token: 0x1700078A RID: 1930
	// (get) Token: 0x06006086 RID: 24710 RVA: 0x00223F70 File Offset: 0x00222170
	public float MinDistance
	{
		get
		{
			return (float)this.CellSize * 2.5f;
		}
	}

	// Token: 0x06006087 RID: 24711 RVA: 0x00223F80 File Offset: 0x00222180
	public float Distance(Vector3 position)
	{
		return (base.transform.position - position).magnitude;
	}

	// Token: 0x06006088 RID: 24712 RVA: 0x00223FA8 File Offset: 0x002221A8
	public float SqrDistance(Vector3 position)
	{
		return (base.transform.position - position).sqrMagnitude;
	}

	// Token: 0x06006089 RID: 24713 RVA: 0x00223FD0 File Offset: 0x002221D0
	public bool IsValidSpawnPosition(Vector3 position)
	{
		OBB bounds = base.GetComponentInChildren<global::DungeonVolume>().GetBounds(position, Quaternion.identity);
		Vector3 b = WorldSpaceGrid.ClosestGridCell(bounds.position, global::TerrainMeta.Size.x, (float)this.CellSize, WorldSpaceGrid.RoundingMode.Down);
		Vector3 vector = bounds.position - b;
		return Mathf.Abs(vector.x) > 3f || Mathf.Abs(vector.z) > 3f;
	}

	// Token: 0x0600608A RID: 24714 RVA: 0x00224040 File Offset: 0x00222240
	public Vector3 SnapPosition(Vector3 pos)
	{
		pos.x = (float)Mathf.RoundToInt(pos.x / this.LinkRadius) * this.LinkRadius;
		pos.y = (float)Mathf.CeilToInt(pos.y / this.LinkHeight) * this.LinkHeight;
		pos.z = (float)Mathf.RoundToInt(pos.z / this.LinkRadius) * this.LinkRadius;
		return pos;
	}

	// Token: 0x0600608B RID: 24715 RVA: 0x002240B4 File Offset: 0x002222B4
	protected override void Awake()
	{
		base.Awake();
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.DungeonGridEntrances.Add(this);
		}
	}

	// Token: 0x0600608C RID: 24716 RVA: 0x002240D8 File Offset: 0x002222D8
	protected void Start()
	{
		global::World.TrackSpawnedPrefab("Dungeon", base.gameObject);
	}

	// Token: 0x04004FAC RID: 20396
	[Header("DungeonGridInfo")]
	public int CellSize = 216;

	// Token: 0x04004FAD RID: 20397
	public float LinkHeight = 1.5f;

	// Token: 0x04004FAE RID: 20398
	public float LinkRadius = 3f;

	// Token: 0x04004FAF RID: 20399
	internal List<GameObject> Links = new List<GameObject>();
}
