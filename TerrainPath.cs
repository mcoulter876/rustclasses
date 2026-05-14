using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000DE8 RID: 3560
public class TerrainPath : global::TerrainExtension
{
	// Token: 0x060062D2 RID: 25298 RVA: 0x0022F4C8 File Offset: 0x0022D6C8
	public override void PostSetup()
	{
		foreach (global::PathList pathList in this.Roads)
		{
			pathList.ProcgenStartNode = null;
			pathList.ProcgenEndNode = null;
		}
		foreach (global::PathList pathList2 in this.Rails)
		{
			pathList2.ProcgenStartNode = null;
			pathList2.ProcgenEndNode = null;
		}
		foreach (global::PathList pathList3 in this.Rivers)
		{
			pathList3.ProcgenStartNode = null;
			pathList3.ProcgenEndNode = null;
		}
		foreach (global::PathList pathList4 in this.Powerlines)
		{
			pathList4.ProcgenStartNode = null;
			pathList4.ProcgenEndNode = null;
		}
	}

	// Token: 0x060062D3 RID: 25299 RVA: 0x0022F5F8 File Offset: 0x0022D7F8
	public void Clear()
	{
		this.Roads.Clear();
		this.Rails.Clear();
		this.Rivers.Clear();
		this.Powerlines.Clear();
	}

	// Token: 0x060062D4 RID: 25300 RVA: 0x0022F628 File Offset: 0x0022D828
	public T FindClosest<T>(List<T> list, Vector3 pos) where T : MonoBehaviour
	{
		T result = default(T);
		float num = float.MaxValue;
		foreach (T t in list)
		{
			if (!(t == null))
			{
				float num2 = Vector3Ex.Distance2D(t.transform.position, pos);
				if (num2 < num)
				{
					result = t;
					num = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x060062D5 RID: 25301 RVA: 0x0022F6B0 File Offset: 0x0022D8B0
	public static int[,] CreatePowerlineCostmap(ref uint seed)
	{
		float radius = 5f;
		int num = (int)(global::World.Size / 7.5f);
		global::TerrainPlacementMap placementMap = global::TerrainMeta.PlacementMap;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		int[,] array = new int[num, num];
		for (int i = 0; i < num; i++)
		{
			float normZ = ((float)i + 0.5f) / (float)num;
			for (int j = 0; j < num; j++)
			{
				float normX = ((float)j + 0.5f) / (float)num;
				float slope = heightMap.GetSlope(normX, normZ);
				int topology = topologyMap.GetTopology(normX, normZ, radius);
				int num2 = 10683780;
				int num3 = 1628160;
				int num4 = 514;
				if ((topology & num2) != 0)
				{
					array[j, i] = int.MaxValue;
				}
				else if ((topology & num3) != 0 || placementMap.GetBlocked(normX, normZ, radius))
				{
					array[j, i] = 2500;
				}
				else if ((topology & num4) != 0)
				{
					array[j, i] = 1000;
				}
				else
				{
					array[j, i] = 1 + (int)(slope * slope * 10f);
				}
			}
		}
		return array;
	}

	// Token: 0x060062D6 RID: 25302 RVA: 0x0022F7D8 File Offset: 0x0022D9D8
	public static int[,] CreateRoadCostmap(ref uint seed, bool trail = false)
	{
		float radius = 5f;
		float radius2 = 15f;
		int num = (int)(global::World.Size / 7.5f);
		global::TerrainPlacementMap placementMap = global::TerrainMeta.PlacementMap;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		int[,] array = new int[num, num];
		for (int i = 0; i < num; i++)
		{
			float normZ = ((float)i + 0.5f) / (float)num;
			for (int j = 0; j < num; j++)
			{
				float normX = ((float)j + 0.5f) / (float)num;
				int num2 = SeedRandom.Range(ref seed, 100, 200);
				float slope = heightMap.GetSlope(normX, normZ);
				int topology = topologyMap.GetTopology(normX, normZ, radius);
				int topology2 = topologyMap.GetTopology(normX, normZ, radius2);
				int num3 = 196996;
				int num4 = 10487296;
				int num5 = 2;
				int num6 = 49152;
				if (slope > 20f || (topology & num3) != 0 || (topology2 & num4) != 0)
				{
					array[j, i] = int.MaxValue;
				}
				else if ((topology & num6) != 0)
				{
					array[j, i] = (trail ? int.MaxValue : 5000);
				}
				else if ((topology & num5) != 0 || placementMap.GetBlocked(normX, normZ, radius))
				{
					array[j, i] = 5000;
				}
				else
				{
					array[j, i] = 1 + (int)(slope * slope * 10f) + num2;
				}
			}
		}
		return array;
	}

	// Token: 0x060062D7 RID: 25303 RVA: 0x0022F948 File Offset: 0x0022DB48
	public static int[,] CreateRailCostmap(ref uint seed)
	{
		float radius = 5f;
		float radius2 = 25f;
		int num = (int)(global::World.Size / 7.5f);
		global::TerrainPlacementMap placementMap = global::TerrainMeta.PlacementMap;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		int[,] array = new int[num, num];
		for (int i = 0; i < num; i++)
		{
			float normZ = ((float)i + 0.5f) / (float)num;
			for (int j = 0; j < num; j++)
			{
				float normX = ((float)j + 0.5f) / (float)num;
				float slope = heightMap.GetSlope(normX, normZ);
				int topology = topologyMap.GetTopology(normX, normZ, radius);
				int topology2 = topologyMap.GetTopology(normX, normZ, radius2);
				int num2 = 196996;
				int num3 = 10487296;
				int num4 = 2;
				int num5 = 49152;
				if (slope > 30f || (topology & num2) != 0 || (topology2 & num3) != 0)
				{
					array[j, i] = int.MaxValue;
				}
				else if ((topology & num5) != 0)
				{
					array[j, i] = 5000;
				}
				else if (slope > 20f || (topology & num4) != 0 || placementMap.GetBlocked(normX, normZ, radius))
				{
					array[j, i] = 5000;
				}
				else if (slope > 10f)
				{
					array[j, i] = 1500;
				}
				else
				{
					array[j, i] = 1000;
				}
			}
		}
		return array;
	}

	// Token: 0x060062D8 RID: 25304 RVA: 0x0022FAB4 File Offset: 0x0022DCB4
	public static int[,] CreateBoatCostmap(float depth)
	{
		int num = (int)(global::World.Size / 7.5f);
		int[,] array = new int[num, num];
		for (int i = 0; i < num; i++)
		{
			float normZ = ((float)i + 0.5f) / (float)num;
			for (int j = 0; j < num; j++)
			{
				float normX = ((float)j + 0.5f) / (float)num;
				if (global::WaterLevel.GetOverallWaterDepth(new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ)), false, false, null) < depth)
				{
					array[j, i] = int.MaxValue;
				}
				else
				{
					array[j, i] = 1;
				}
			}
		}
		return array;
	}

	// Token: 0x060062D9 RID: 25305 RVA: 0x0022FB4C File Offset: 0x0022DD4C
	public void AddWire(global::PowerlineNode node)
	{
		string name = node.transform.root.name;
		if (!this.wires.ContainsKey(name))
		{
			this.wires.Add(name, new List<global::PowerlineNode>());
		}
		this.wires[name].Add(node);
	}

	// Token: 0x060062DA RID: 25306 RVA: 0x0022FB9C File Offset: 0x0022DD9C
	public void CreateWires()
	{
		List<GameObject> list = new List<GameObject>();
		int num = 0;
		global::GameObjectRef gameObjectRef = null;
		foreach (KeyValuePair<string, List<global::PowerlineNode>> wire in this.wires)
		{
			global::TerrainPath.<>c__DisplayClass26_0 CS$<>8__locals1;
			CS$<>8__locals1.wire = wire;
			global::TerrainPath.<>c__DisplayClass26_1 CS$<>8__locals2;
			CS$<>8__locals2.rootGO = null;
			foreach (global::PowerlineNode powerlineNode in CS$<>8__locals1.wire.Value)
			{
				global::PowerLineWireConnectionHelper component = powerlineNode.GetComponent<global::PowerLineWireConnectionHelper>();
				if (component)
				{
					if (list.Count == 0)
					{
						gameObjectRef = powerlineNode.WirePrefab;
						num = component.connections.Count;
					}
					else
					{
						GameObject gameObject = list[list.Count - 1];
						if (powerlineNode.WirePrefab.guid != ((gameObjectRef != null) ? gameObjectRef.guid : null) || component.connections.Count != num || (gameObject.transform.position - powerlineNode.transform.position).sqrMagnitude > powerlineNode.MaxDistance * powerlineNode.MaxDistance)
						{
							global::TerrainPath.<CreateWires>g__CreateWire|26_0(list, gameObjectRef, ref CS$<>8__locals1, ref CS$<>8__locals2);
							list.Clear();
						}
					}
					list.Add(powerlineNode.gameObject);
				}
			}
			global::TerrainPath.<CreateWires>g__CreateWire|26_0(list, gameObjectRef, ref CS$<>8__locals1, ref CS$<>8__locals2);
			list.Clear();
		}
	}

	// Token: 0x060062DB RID: 25307 RVA: 0x0022FD44 File Offset: 0x0022DF44
	public global::MonumentInfo FindMonumentWithBoundsOverlap(Vector3 position, global::MonumentType[] types = null)
	{
		foreach (global::MonumentInfo monumentInfo in this.Monuments)
		{
			if (monumentInfo != null && (types == null || Array.IndexOf<global::MonumentType>(types, monumentInfo.Type) != -1) && monumentInfo.IsInBounds(position))
			{
				return monumentInfo;
			}
		}
		return null;
	}

	// Token: 0x060062DC RID: 25308 RVA: 0x0022FDBC File Offset: 0x0022DFBC
	public void AddRoad(List<global::PathList> newRoadList, bool addToMaster = true)
	{
		foreach (global::PathList newRoad in newRoadList)
		{
			this.AddRoad(newRoad, addToMaster);
		}
	}

	// Token: 0x060062DD RID: 25309 RVA: 0x0022FE0C File Offset: 0x0022E00C
	public void AddRoad(global::PathList newRoad, bool addToMaster = true)
	{
		int? num = (newRoad != null) ? new int?(newRoad.Hierarchy) : null;
		if (num != null)
		{
			switch (num.GetValueOrDefault())
			{
			case 0:
				this.MainRoads.Add(newRoad);
				goto IL_75;
			case 1:
				this.SideRoads.Add(newRoad);
				goto IL_75;
			case 2:
				this.TrailRoads.Add(newRoad);
				goto IL_75;
			}
		}
		this.MainRoads.Add(newRoad);
		IL_75:
		if (addToMaster && newRoad != null)
		{
			this.Roads.Add(newRoad);
		}
	}

	// Token: 0x060062DF RID: 25311 RVA: 0x0022FF7C File Offset: 0x0022E17C
	[CompilerGenerated]
	internal static void <CreateWires>g__CreateWire|26_0(List<GameObject> objects, global::GameObjectRef wirePrefab, ref global::TerrainPath.<>c__DisplayClass26_0 A_2, ref global::TerrainPath.<>c__DisplayClass26_1 A_3)
	{
		if (objects.Count < 3 || wirePrefab == null || !wirePrefab.isValid)
		{
			return;
		}
		global::PowerLineWire powerLineWire = global::PowerLineWire.Create(null, objects, wirePrefab, "Powerline Wires", null, 1f, 0.1f);
		if (powerLineWire)
		{
			powerLineWire.enabled = false;
			if (A_3.rootGO == null)
			{
				A_3.rootGO = new GameObject(A_2.wire.Key);
			}
			powerLineWire.transform.SetParent(A_3.rootGO.transform, true);
		}
	}

	// Token: 0x04005118 RID: 20760
	public List<global::PathList> Roads = new List<global::PathList>();

	// Token: 0x04005119 RID: 20761
	public List<global::PathList> MainRoads = new List<global::PathList>();

	// Token: 0x0400511A RID: 20762
	public List<global::PathList> SideRoads = new List<global::PathList>();

	// Token: 0x0400511B RID: 20763
	public List<global::PathList> TrailRoads = new List<global::PathList>();

	// Token: 0x0400511C RID: 20764
	public List<global::PathList> Rails = new List<global::PathList>();

	// Token: 0x0400511D RID: 20765
	public List<global::PathList> Rivers = new List<global::PathList>();

	// Token: 0x0400511E RID: 20766
	public List<global::PathList> Powerlines = new List<global::PathList>();

	// Token: 0x0400511F RID: 20767
	public List<global::LandmarkInfo> Landmarks = new List<global::LandmarkInfo>();

	// Token: 0x04005120 RID: 20768
	public List<global::MonumentInfo> Monuments = new List<global::MonumentInfo>();

	// Token: 0x04005121 RID: 20769
	public List<global::RiverInfo> RiverObjs = new List<global::RiverInfo>();

	// Token: 0x04005122 RID: 20770
	public List<global::LakeInfo> LakeObjs = new List<global::LakeInfo>();

	// Token: 0x04005123 RID: 20771
	public List<global::DungeonGridInfo> DungeonGridEntrances = new List<global::DungeonGridInfo>();

	// Token: 0x04005124 RID: 20772
	public List<global::DungeonGridCell> DungeonGridCells = new List<global::DungeonGridCell>();

	// Token: 0x04005125 RID: 20773
	public List<global::DungeonBaseInfo> DungeonBaseEntrances = new List<global::DungeonBaseInfo>();

	// Token: 0x04005126 RID: 20774
	public List<global::DungeonBaseLink> DungeonBaseLinks = new List<global::DungeonBaseLink>();

	// Token: 0x04005127 RID: 20775
	public List<Vector3> OceanPatrolClose = new List<Vector3>();

	// Token: 0x04005128 RID: 20776
	public List<Vector3> OceanPatrolFar = new List<Vector3>();

	// Token: 0x04005129 RID: 20777
	public Dictionary<string, List<global::PowerlineNode>> wires = new Dictionary<string, List<global::PowerlineNode>>();
}
