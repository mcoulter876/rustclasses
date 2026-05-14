using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E51 RID: 3665
public class GenerateRoadLayout : global::ProceduralComponent
{
	// Token: 0x06006400 RID: 25600 RVA: 0x0023C7FC File Offset: 0x0023A9FC
	private global::PathList CreateSegment(int number, Vector3[] points)
	{
		global::PathList pathList = new global::PathList("Road " + number.ToString(), points);
		if (this.RoadType == global::InfrastructureType.Road)
		{
			pathList.Spline = true;
			pathList.Width = 10f;
			pathList.InnerPadding = 1f;
			pathList.OuterPadding = 1f;
			pathList.InnerFade = 1f;
			pathList.OuterFade = 8f;
			pathList.RandomScale = 0.75f;
			pathList.MeshOffset = 0f;
			pathList.TerrainOffset = -0.125f;
			pathList.Topology = 2048;
			pathList.Splat = 128;
			pathList.Hierarchy = 1;
		}
		else
		{
			float num = 0.4f;
			pathList.Spline = true;
			pathList.Width = 4f;
			pathList.InnerPadding = 1f * num;
			pathList.OuterPadding = 1f;
			pathList.InnerFade = 1f;
			pathList.OuterFade = 8f;
			pathList.RandomScale = 0.75f;
			pathList.MeshOffset = 0f;
			pathList.TerrainOffset = -0.125f;
			pathList.Topology = 2048;
			pathList.Splat = 1;
			pathList.Hierarchy = 2;
		}
		return pathList;
	}

	// Token: 0x06006401 RID: 25601 RVA: 0x0023C930 File Offset: 0x0023AB30
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::TerrainMeta.Path.Roads.Clear();
			global::TerrainMeta.Path.Roads.AddRange(global::World.GetPaths("Road"));
			global::TerrainMeta.Path.AddRoad(global::TerrainMeta.Path.Roads, false);
			foreach (global::PathList pathList in global::TerrainMeta.Path.Roads)
			{
				Vector3[] points = pathList.Path.Points;
				for (int i = 1; i < points.Length - 1; i++)
				{
					Vector3 vector = points[i];
					vector.y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(vector), 1f);
					points[i] = vector;
				}
				pathList.Path.Smoothen(16, new Vector3(0f, 1f, 0f), null);
				pathList.Path.RecalculateTangents();
			}
			return;
		}
		if (this.RoadType == global::InfrastructureType.Road && !global::World.Config.SideRoads)
		{
			return;
		}
		if (this.RoadType == global::InfrastructureType.Trail && !global::World.Config.Trails)
		{
			return;
		}
		List<global::PathList> list = new List<global::PathList>();
		int[,] array = global::TerrainPath.CreateRoadCostmap(ref seed, this.RoadType == global::InfrastructureType.Trail);
		global::PathFinder pathFinder = new global::PathFinder(array, true, true);
		int length = array.GetLength(0);
		List<global::GenerateRoadLayout.PathSegment> list2 = new List<global::GenerateRoadLayout.PathSegment>();
		List<global::GenerateRoadLayout.PathNode> list3 = new List<global::GenerateRoadLayout.PathNode>();
		List<global::GenerateRoadLayout.PathNode> list4 = new List<global::GenerateRoadLayout.PathNode>();
		List<global::GenerateRoadLayout.PathNode> list5 = new List<global::GenerateRoadLayout.PathNode>();
		List<global::PathFinder.Point> list6 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list7 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list8 = new List<global::PathFinder.Point>();
		foreach (global::PathList pathList2 in global::TerrainMeta.Path.Roads)
		{
			if (pathList2.ProcgenStartNode != null && pathList2.ProcgenEndNode != null)
			{
				int num = 1;
				for (global::PathFinder.Node node8 = pathList2.ProcgenStartNode; node8 != null; node8 = node8.next)
				{
					if (num % 8 == 0)
					{
						list6.Add(node8.point);
					}
					num++;
				}
			}
		}
		using (List<global::MonumentInfo>.Enumerator enumerator2 = global::TerrainMeta.Path.Monuments.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				global::MonumentInfo monumentInfo = enumerator2.Current;
				if (monumentInfo.Type != global::MonumentType.Roadside)
				{
					foreach (global::TerrainPathConnect terrainPathConnect in monumentInfo.GetComponentsInChildren<global::TerrainPathConnect>(true))
					{
						if (terrainPathConnect.Type == this.RoadType)
						{
							global::PathFinder.Point pathFinderPoint = terrainPathConnect.GetPathFinderPoint(length);
							global::PathFinder.Node node2 = pathFinder.FindClosestWalkable(pathFinderPoint, 100000);
							if (node2 != null)
							{
								list4.Add(new global::GenerateRoadLayout.PathNode
								{
									monument = monumentInfo,
									target = terrainPathConnect,
									node = node2
								});
							}
						}
					}
				}
			}
			goto IL_5A5;
		}
		IL_2C8:
		if (list4.Count == 0)
		{
			global::GenerateRoadLayout.PathNode node = list5[0];
			list4.AddRange(from x in list5
			where x.monument == node.monument
			select x);
			list5.RemoveAll((global::GenerateRoadLayout.PathNode x) => x.monument == node.monument);
			pathFinder.PushPoint = node.monument.GetPathFinderPoint(length);
			pathFinder.PushRadius = (pathFinder.PushDistance = node.monument.GetPathFinderRadius(length));
			pathFinder.PushMultiplier = 50000;
		}
		list8.Clear();
		list8.AddRange(from x in list4
		select x.node.point);
		list7.Clear();
		list7.AddRange(from x in list3
		select x.node.point);
		list7.AddRange(from x in list5
		select x.node.point);
		list7.AddRange(list6);
		global::PathFinder.Node node3 = pathFinder.FindPathUndirected(list7, list8, 100000);
		if (node3 == null)
		{
			global::GenerateRoadLayout.PathNode node = list4[0];
			list5.AddRange(from x in list4
			where x.monument == node.monument
			select x);
			list4.RemoveAll((global::GenerateRoadLayout.PathNode x) => x.monument == node.monument);
			list5.Remove(node);
			list3.Add(node);
		}
		else
		{
			global::GenerateRoadLayout.PathSegment segment = new global::GenerateRoadLayout.PathSegment();
			for (global::PathFinder.Node node4 = node3; node4 != null; node4 = node4.next)
			{
				if (node4 == node3)
				{
					segment.start = node4;
				}
				if (node4.next == null)
				{
					segment.end = node4;
				}
			}
			list2.Add(segment);
			global::GenerateRoadLayout.PathNode node = list4.Find((global::GenerateRoadLayout.PathNode x) => x.node.point == segment.start.point || x.node.point == segment.end.point);
			list5.AddRange(from x in list4
			where x.monument == node.monument
			select x);
			list4.RemoveAll((global::GenerateRoadLayout.PathNode x) => x.monument == node.monument);
			list5.Remove(node);
			list3.Add(node);
			global::GenerateRoadLayout.PathNode pathNode = list5.Find((global::GenerateRoadLayout.PathNode x) => x.node.point == segment.start.point || x.node.point == segment.end.point);
			if (pathNode != null)
			{
				list5.Remove(pathNode);
				list3.Add(pathNode);
			}
			int num2 = 1;
			for (global::PathFinder.Node node5 = node3; node5 != null; node5 = node5.next)
			{
				if (num2 % 8 == 0)
				{
					list6.Add(node5.point);
				}
				num2++;
			}
		}
		IL_5A5:
		if (list4.Count == 0 && list5.Count == 0)
		{
			using (List<global::GenerateRoadLayout.PathNode>.Enumerator enumerator3 = list3.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					global::GenerateRoadLayout.PathNode target = enumerator3.Current;
					global::GenerateRoadLayout.PathSegment pathSegment = list2.Find((global::GenerateRoadLayout.PathSegment x) => x.start.point == target.node.point || x.end.point == target.node.point);
					if (pathSegment != null)
					{
						if (pathSegment.start.point == target.node.point)
						{
							global::PathFinder.Node node6 = target.node;
							global::PathFinder.Node start = pathFinder.Reverse(target.node);
							node6.next = pathSegment.start;
							pathSegment.start = start;
							pathSegment.origin = target.target;
						}
						else if (pathSegment.end.point == target.node.point)
						{
							pathSegment.end.next = target.node;
							pathSegment.end = pathFinder.FindEnd(target.node);
							pathSegment.target = target.target;
						}
					}
				}
			}
			List<Vector3> list9 = new List<Vector3>();
			foreach (global::GenerateRoadLayout.PathSegment pathSegment2 in list2)
			{
				bool start2 = false;
				bool end = false;
				for (global::PathFinder.Node node7 = pathSegment2.start; node7 != null; node7 = node7.next)
				{
					float normX = ((float)node7.point.x + 0.5f) / (float)length;
					float normZ = ((float)node7.point.y + 0.5f) / (float)length;
					if (pathSegment2.start == node7 && pathSegment2.origin != null)
					{
						start2 = true;
						normX = global::TerrainMeta.NormalizeX(pathSegment2.origin.transform.position.x);
						normZ = global::TerrainMeta.NormalizeZ(pathSegment2.origin.transform.position.z);
					}
					else if (pathSegment2.end == node7 && pathSegment2.target != null)
					{
						end = true;
						normX = global::TerrainMeta.NormalizeX(pathSegment2.target.transform.position.x);
						normZ = global::TerrainMeta.NormalizeZ(pathSegment2.target.transform.position.z);
					}
					float x2 = global::TerrainMeta.DenormalizeX(normX);
					float z = global::TerrainMeta.DenormalizeZ(normZ);
					float y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(normX, normZ), 1f);
					list9.Add(new Vector3(x2, y, z));
				}
				if (list9.Count != 0)
				{
					if (list9.Count >= 2)
					{
						int number = global::TerrainMeta.Path.Roads.Count + list.Count;
						global::PathList pathList3 = this.CreateSegment(number, list9.ToArray());
						pathList3.Start = start2;
						pathList3.End = end;
						pathList3.ProcgenStartNode = pathSegment2.start;
						pathList3.ProcgenEndNode = pathSegment2.end;
						list.Add(pathList3);
					}
					list9.Clear();
				}
			}
			foreach (global::PathList pathList4 in list)
			{
				pathList4.Path.Smoothen(4, new Vector3(1f, 0f, 1f), null);
				pathList4.Path.Smoothen(16, new Vector3(0f, 1f, 0f), null);
				pathList4.Path.Resample(7.5f);
				pathList4.Path.RecalculateTangents();
				pathList4.AdjustPlacementMap(20f);
			}
			global::TerrainMeta.Path.AddRoad(list, true);
			return;
		}
		goto IL_2C8;
	}

	// Token: 0x0400527A RID: 21114
	public global::InfrastructureType RoadType;

	// Token: 0x0400527B RID: 21115
	public const float RoadWidth = 10f;

	// Token: 0x0400527C RID: 21116
	public const float TrailWidth = 4f;

	// Token: 0x0400527D RID: 21117
	public const float InnerPadding = 1f;

	// Token: 0x0400527E RID: 21118
	public const float OuterPadding = 1f;

	// Token: 0x0400527F RID: 21119
	public const float InnerFade = 1f;

	// Token: 0x04005280 RID: 21120
	public const float OuterFade = 8f;

	// Token: 0x04005281 RID: 21121
	public const float RandomScale = 0.75f;

	// Token: 0x04005282 RID: 21122
	public const float MeshOffset = 0f;

	// Token: 0x04005283 RID: 21123
	public const float TerrainOffset = -0.125f;

	// Token: 0x04005284 RID: 21124
	private const int MaxDepth = 100000;

	// Token: 0x02000E52 RID: 3666
	private class PathNode
	{
		// Token: 0x04005285 RID: 21125
		public global::MonumentInfo monument;

		// Token: 0x04005286 RID: 21126
		public global::TerrainPathConnect target;

		// Token: 0x04005287 RID: 21127
		public global::PathFinder.Node node;
	}

	// Token: 0x02000E53 RID: 3667
	private class PathSegment
	{
		// Token: 0x04005288 RID: 21128
		public global::PathFinder.Node start;

		// Token: 0x04005289 RID: 21129
		public global::PathFinder.Node end;

		// Token: 0x0400528A RID: 21130
		public global::TerrainPathConnect origin;

		// Token: 0x0400528B RID: 21131
		public global::TerrainPathConnect target;
	}
}
