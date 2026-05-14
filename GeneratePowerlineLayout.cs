using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E2E RID: 3630
public class GeneratePowerlineLayout : global::ProceduralComponent
{
	// Token: 0x060063A6 RID: 25510 RVA: 0x00238148 File Offset: 0x00236348
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::TerrainMeta.Path.Powerlines.Clear();
			global::TerrainMeta.Path.Powerlines.AddRange(global::World.GetPaths("Powerline"));
			return;
		}
		if (!global::World.Config.Powerlines)
		{
			return;
		}
		List<global::PathList> list = new List<global::PathList>();
		List<global::MonumentInfo> monuments = global::TerrainMeta.Path.Monuments;
		int[,] array = global::TerrainPath.CreatePowerlineCostmap(ref seed);
		global::PathFinder pathFinder = new global::PathFinder(array, true, true);
		int length = array.GetLength(0);
		List<global::GeneratePowerlineLayout.PathSegment> list2 = new List<global::GeneratePowerlineLayout.PathSegment>();
		List<global::GeneratePowerlineLayout.PathNode> list3 = new List<global::GeneratePowerlineLayout.PathNode>();
		List<global::GeneratePowerlineLayout.PathNode> list4 = new List<global::GeneratePowerlineLayout.PathNode>();
		List<global::PathFinder.Point> list5 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list6 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list7 = new List<global::PathFinder.Point>();
		foreach (global::PathList pathList in global::TerrainMeta.Path.Roads)
		{
			if (pathList.ProcgenStartNode != null && pathList.ProcgenEndNode != null && pathList.Hierarchy == 0)
			{
				int num = 1;
				for (global::PathFinder.Node node = pathList.ProcgenStartNode; node != null; node = node.next)
				{
					if (num % 8 == 0)
					{
						list5.Add(node.point);
					}
					num++;
				}
			}
		}
		using (List<global::MonumentInfo>.Enumerator enumerator2 = monuments.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				global::MonumentInfo monumentInfo = enumerator2.Current;
				foreach (global::TerrainPathConnect terrainPathConnect in monumentInfo.GetComponentsInChildren<global::TerrainPathConnect>(true))
				{
					if (terrainPathConnect.Type == global::InfrastructureType.Power)
					{
						global::PathFinder.Point pathFinderPoint = terrainPathConnect.GetPathFinderPoint(length);
						global::PathFinder.Node node2 = pathFinder.FindClosestWalkable(pathFinderPoint, 100000);
						if (node2 != null)
						{
							list4.Add(new global::GeneratePowerlineLayout.PathNode
							{
								monument = monumentInfo,
								node = node2
							});
						}
					}
				}
			}
			goto IL_362;
		}
		IL_1B0:
		list7.Clear();
		list7.AddRange(from x in list4
		select x.node.point);
		list6.Clear();
		list6.AddRange(from x in list3
		select x.node.point);
		list6.AddRange(list5);
		global::PathFinder.Node node3 = pathFinder.FindPathUndirected(list6, list7, 100000);
		if (node3 == null)
		{
			global::GeneratePowerlineLayout.PathNode copy = list4[0];
			list3.AddRange(from x in list4
			where x.monument == copy.monument
			select x);
			list4.RemoveAll((global::GeneratePowerlineLayout.PathNode x) => x.monument == copy.monument);
		}
		else
		{
			global::GeneratePowerlineLayout.PathSegment segment = new global::GeneratePowerlineLayout.PathSegment();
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
			global::GeneratePowerlineLayout.PathNode copy = list4.Find((global::GeneratePowerlineLayout.PathNode x) => x.node.point == segment.start.point || x.node.point == segment.end.point);
			list3.AddRange(from x in list4
			where x.monument == copy.monument
			select x);
			list4.RemoveAll((global::GeneratePowerlineLayout.PathNode x) => x.monument == copy.monument);
			int num2 = 1;
			for (global::PathFinder.Node node5 = node3; node5 != null; node5 = node5.next)
			{
				if (num2 % 8 == 0)
				{
					list5.Add(node5.point);
				}
				num2++;
			}
		}
		IL_362:
		if (list4.Count == 0)
		{
			List<Vector3> list8 = new List<Vector3>();
			foreach (global::GeneratePowerlineLayout.PathSegment pathSegment in list2)
			{
				for (global::PathFinder.Node node6 = pathSegment.start; node6 != null; node6 = node6.next)
				{
					float num3 = ((float)node6.point.x + 0.5f) / (float)length;
					float num4 = ((float)node6.point.y + 0.5f) / (float)length;
					float height = global::TerrainMeta.HeightMap.GetHeight01(num3, num4);
					list8.Add(global::TerrainMeta.Denormalize(new Vector3(num3, height, num4)));
				}
				if (list8.Count != 0)
				{
					if (list8.Count >= 8)
					{
						list.Add(new global::PathList("Powerline " + (global::TerrainMeta.Path.Powerlines.Count + list.Count).ToString(), list8.ToArray())
						{
							Start = true,
							End = true,
							ProcgenStartNode = pathSegment.start,
							ProcgenEndNode = pathSegment.end
						});
					}
					list8.Clear();
				}
			}
			foreach (global::PathList pathList2 in list)
			{
				pathList2.Path.RecalculateTangents();
			}
			global::TerrainMeta.Path.Powerlines.AddRange(list);
			return;
		}
		goto IL_1B0;
	}

	// Token: 0x040051FE RID: 20990
	private const int MaxDepth = 100000;

	// Token: 0x02000E2F RID: 3631
	private class PathNode
	{
		// Token: 0x040051FF RID: 20991
		public global::MonumentInfo monument;

		// Token: 0x04005200 RID: 20992
		public global::PathFinder.Node node;
	}

	// Token: 0x02000E30 RID: 3632
	private class PathSegment
	{
		// Token: 0x04005201 RID: 20993
		public global::PathFinder.Node start;

		// Token: 0x04005202 RID: 20994
		public global::PathFinder.Node end;
	}
}
