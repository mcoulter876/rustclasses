using System;
using UnityEngine;

// Token: 0x02000B0F RID: 2831
public class MonumentInfo : global::LandmarkInfo, IPrefabPreProcess
{
	// Token: 0x060055E9 RID: 21993 RVA: 0x001E87B0 File Offset: 0x001E69B0
	protected override void Awake()
	{
		base.Awake();
		this.obbBounds = new OBB(base.transform.position, base.transform.rotation, this.Bounds);
		if (global::TerrainMeta.Path && !global::DeepSeaManager.IsInsideDeepSea(base.transform.position))
		{
			global::TerrainMeta.Path.Monuments.Add(this);
		}
	}

	// Token: 0x060055EA RID: 21994 RVA: 0x001E8818 File Offset: 0x001E6A18
	private void Start()
	{
	}

	// Token: 0x060055EB RID: 21995 RVA: 0x001E881C File Offset: 0x001E6A1C
	public bool CheckPlacement(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		OBB obb = new OBB(pos, scale, rot, this.Bounds);
		Vector3 point = obb.GetPoint(-1f, 0f, -1f);
		Vector3 point2 = obb.GetPoint(-1f, 0f, 1f);
		Vector3 point3 = obb.GetPoint(1f, 0f, -1f);
		Vector3 point4 = obb.GetPoint(1f, 0f, 1f);
		int topology = global::TerrainMeta.TopologyMap.GetTopology(point);
		int topology2 = global::TerrainMeta.TopologyMap.GetTopology(point2);
		int topology3 = global::TerrainMeta.TopologyMap.GetTopology(point3);
		int topology4 = global::TerrainMeta.TopologyMap.GetTopology(point4);
		int num = global::MonumentInfo.TierToMask(this.Tier);
		int num2 = 0;
		if ((num & topology) != 0)
		{
			num2++;
		}
		if ((num & topology2) != 0)
		{
			num2++;
		}
		if ((num & topology3) != 0)
		{
			num2++;
		}
		if ((num & topology4) != 0)
		{
			num2++;
		}
		if (num2 < 3)
		{
			return false;
		}
		global::WaterBody componentInChildren = base.GetComponentInChildren<global::WaterBody>();
		return componentInChildren == null || componentInChildren.Type != global::WaterBodyType.Lake || pos.y + componentInChildren.MinWaterLevel() >= 1f;
	}

	// Token: 0x060055EC RID: 21996 RVA: 0x001E8948 File Offset: 0x001E6B48
	public float Distance(Vector3 position)
	{
		return this.obbBounds.Distance(position);
	}

	// Token: 0x060055ED RID: 21997 RVA: 0x001E8958 File Offset: 0x001E6B58
	public float SqrDistance(Vector3 position)
	{
		return this.obbBounds.SqrDistance(position);
	}

	// Token: 0x060055EE RID: 21998 RVA: 0x001E8968 File Offset: 0x001E6B68
	public float Distance(OBB obb)
	{
		return this.obbBounds.Distance(obb);
	}

	// Token: 0x060055EF RID: 21999 RVA: 0x001E8978 File Offset: 0x001E6B78
	public float SqrDistance(OBB obb)
	{
		return this.obbBounds.SqrDistance(obb);
	}

	// Token: 0x060055F0 RID: 22000 RVA: 0x001E8988 File Offset: 0x001E6B88
	public bool IsInBounds(Vector3 position)
	{
		return this.obbBounds.Contains(position);
	}

	// Token: 0x060055F1 RID: 22001 RVA: 0x001E8998 File Offset: 0x001E6B98
	public Vector3 ClosestPointOnBounds(Vector3 position)
	{
		return this.obbBounds.ClosestPoint(position);
	}

	// Token: 0x060055F2 RID: 22002 RVA: 0x001E89A8 File Offset: 0x001E6BA8
	public global::PathFinder.Point GetPathFinderPoint(int res)
	{
		Vector3 position = base.transform.position;
		float num = global::TerrainMeta.NormalizeX(position.x);
		float num2 = global::TerrainMeta.NormalizeZ(position.z);
		return new global::PathFinder.Point
		{
			x = Mathf.Clamp((int)(num * (float)res), 0, res - 1),
			y = Mathf.Clamp((int)(num2 * (float)res), 0, res - 1)
		};
	}

	// Token: 0x060055F3 RID: 22003 RVA: 0x001E8A0C File Offset: 0x001E6C0C
	public int GetPathFinderRadius(int res)
	{
		float a = this.Bounds.extents.x * global::TerrainMeta.OneOverSize.x;
		float b = this.Bounds.extents.z * global::TerrainMeta.OneOverSize.z;
		return Mathf.CeilToInt(Mathf.Max(a, b) * (float)res);
	}

	// Token: 0x060055F4 RID: 22004 RVA: 0x001E8A60 File Offset: 0x001E6C60
	public float GetWidest2DBound()
	{
		float x = this.Bounds.size.x;
		float z = this.Bounds.size.z;
		return Mathf.Max(x, z);
	}

	// Token: 0x060055F5 RID: 22005 RVA: 0x001E8A94 File Offset: 0x001E6C94
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0.7f, 1f, 0.1f);
		Gizmos.DrawCube(this.Bounds.center, this.Bounds.size);
		Gizmos.color = new Color(0f, 0.7f, 1f, 1f);
		Gizmos.DrawWireCube(this.Bounds.center, this.Bounds.size);
	}

	// Token: 0x060055F6 RID: 22006 RVA: 0x001E8B24 File Offset: 0x001E6D24
	public global::MonumentNavMesh GetMonumentNavMesh()
	{
		return base.GetComponent<global::MonumentNavMesh>();
	}

	// Token: 0x060055F7 RID: 22007 RVA: 0x001E8B2C File Offset: 0x001E6D2C
	public static int TierToMask(global::MonumentTier tier)
	{
		int num = 0;
		if ((tier & global::MonumentTier.Tier0) != (global::MonumentTier)0)
		{
			num |= 67108864;
		}
		if ((tier & global::MonumentTier.Tier1) != (global::MonumentTier)0)
		{
			num |= 134217728;
		}
		if ((tier & global::MonumentTier.Tier2) != (global::MonumentTier)0)
		{
			num |= 268435456;
		}
		return num;
	}

	// Token: 0x170006B5 RID: 1717
	// (get) Token: 0x060055F8 RID: 22008 RVA: 0x001E8B64 File Offset: 0x001E6D64
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060055F9 RID: 22009 RVA: 0x001E8B68 File Offset: 0x001E6D68
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.HasDungeonLink = this.DetermineHasDungeonLink();
		this.WantsDungeonLink = this.DetermineWantsDungeonLink();
		this.DungeonEntrance = this.FindDungeonEntrance();
	}

	// Token: 0x060055FA RID: 22010 RVA: 0x001E8B90 File Offset: 0x001E6D90
	private global::DungeonGridInfo FindDungeonEntrance()
	{
		return base.GetComponentInChildren<global::DungeonGridInfo>();
	}

	// Token: 0x060055FB RID: 22011 RVA: 0x001E8B98 File Offset: 0x001E6D98
	private bool DetermineHasDungeonLink()
	{
		return base.GetComponentInChildren<global::DungeonGridLink>() != null;
	}

	// Token: 0x060055FC RID: 22012 RVA: 0x001E8BA8 File Offset: 0x001E6DA8
	private bool DetermineWantsDungeonLink()
	{
		return this.Type != global::MonumentType.WaterWell && (this.Type != global::MonumentType.Building || !this.displayPhrase.token.StartsWith("mining_quarry")) && (this.Type != global::MonumentType.Radtown || !this.displayPhrase.token.StartsWith("swamp"));
	}

	// Token: 0x060055FD RID: 22013 RVA: 0x001E8C08 File Offset: 0x001E6E08
	public bool IsOilRig()
	{
		return this.displayPhrase.IsValid() && this.displayPhrase.english.ToLower().Contains("oil rig");
	}

	// Token: 0x04004430 RID: 17456
	[Header("MonumentInfo")]
	public global::MonumentType Type = global::MonumentType.Building;

	// Token: 0x04004431 RID: 17457
	[InspectorFlags]
	public global::MonumentTier Tier = (global::MonumentTier)-1;

	// Token: 0x04004432 RID: 17458
	public int MinWorldSize;

	// Token: 0x04004433 RID: 17459
	public Bounds Bounds = new Bounds(Vector3.zero, Vector3.zero);

	// Token: 0x04004434 RID: 17460
	public bool HasNavmesh;

	// Token: 0x04004435 RID: 17461
	public bool IsSafeZone;

	// Token: 0x04004436 RID: 17462
	public bool AllowPatrolHeliCrash;

	// Token: 0x04004437 RID: 17463
	[HideInInspector]
	public bool WantsDungeonLink;

	// Token: 0x04004438 RID: 17464
	[HideInInspector]
	public bool HasDungeonLink;

	// Token: 0x04004439 RID: 17465
	[HideInInspector]
	public global::DungeonGridInfo DungeonEntrance;

	// Token: 0x0400443A RID: 17466
	private OBB obbBounds;
}
