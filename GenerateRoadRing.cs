using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000E5B RID: 3675
public class GenerateRoadRing : global::ProceduralComponent
{
	// Token: 0x0600641B RID: 25627 RVA: 0x0023D708 File Offset: 0x0023B908
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			return;
		}
		if ((ulong)global::World.Size < (ulong)((long)this.MinWorldSize))
		{
			return;
		}
		if (!global::World.Config.MainRoads)
		{
			return;
		}
		int[,] array = global::TerrainPath.CreateRoadCostmap(ref seed, false);
		global::PathFinder pathFinder = new global::PathFinder(array, true, true);
		int length = array.GetLength(0);
		int num = length / 4;
		int num2 = 1;
		int stepcount = num / num2;
		int num3 = length / 2;
		int pos_x = num;
		int pos_x2 = length - num;
		int pos_y = num;
		int pos_y2 = length - num;
		int num4 = 0;
		int dir_x = -num2;
		int dir_x2 = num2;
		int dir_y = -num2;
		int dir_y2 = num2;
		List<global::GenerateRoadRing.RingNode> list2;
		if (global::World.Size < 5000U)
		{
			List<global::GenerateRoadRing.RingNode> list = new List<global::GenerateRoadRing.RingNode>();
			list.Add(new global::GenerateRoadRing.RingNode(pos_x2, pos_y2, dir_x, dir_y, stepcount));
			list.Add(new global::GenerateRoadRing.RingNode(pos_x2, pos_y, dir_x, dir_y2, stepcount));
			list.Add(new global::GenerateRoadRing.RingNode(pos_x, pos_y, dir_x2, dir_y2, stepcount));
			list2 = list;
			list.Add(new global::GenerateRoadRing.RingNode(pos_x, pos_y2, dir_x2, dir_y, stepcount));
		}
		else
		{
			List<global::GenerateRoadRing.RingNode> list3 = new List<global::GenerateRoadRing.RingNode>();
			list3.Add(new global::GenerateRoadRing.RingNode(num3, pos_y2, num4, dir_y, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x2, pos_y2, dir_x, dir_y, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x2, num3, dir_x, num4, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x2, pos_y, dir_x, dir_y2, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(num3, pos_y, num4, dir_y2, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x, pos_y, dir_x2, dir_y2, stepcount));
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x, num3, dir_x2, num4, stepcount));
			list2 = list3;
			list3.Add(new global::GenerateRoadRing.RingNode(pos_x, pos_y2, dir_x2, dir_y, stepcount));
		}
		List<global::GenerateRoadRing.RingNode> list4 = list2;
		for (int i = 0; i < list4.Count; i++)
		{
			global::GenerateRoadRing.RingNode ringNode = list4[i];
			global::GenerateRoadRing.RingNode next = list4[(i + 1) % list4.Count];
			global::GenerateRoadRing.RingNode prev = list4[(i - 1 + list4.Count) % list4.Count];
			ringNode.next = next;
			ringNode.prev = prev;
			while (!pathFinder.IsWalkable(ringNode.position))
			{
				if (ringNode.attempts <= 0)
				{
					return;
				}
				ringNode.position += ringNode.direction;
				ringNode.attempts--;
			}
		}
		foreach (global::GenerateRoadRing.RingNode ringNode2 in list4)
		{
			ringNode2.path = pathFinder.FindPath(ringNode2.position, ringNode2.next.position, 250000);
		}
		bool flag = false;
		IL_424:
		while (!flag)
		{
			flag = true;
			global::PathFinder.Point point = new global::PathFinder.Point(0, 0);
			foreach (global::GenerateRoadRing.RingNode ringNode3 in list4)
			{
				point += ringNode3.position;
			}
			point /= list4.Count;
			float num5 = float.MinValue;
			global::GenerateRoadRing.RingNode ringNode4 = null;
			foreach (global::GenerateRoadRing.RingNode ringNode5 in list4)
			{
				if (ringNode5.path == null)
				{
					float num6 = new Vector2((float)(ringNode5.position.x - point.x), (float)(ringNode5.position.y - point.y)).magnitude;
					if (ringNode5.prev.path == null)
					{
						num6 *= 1.5f;
					}
					if (num6 > num5)
					{
						num5 = num6;
						ringNode4 = ringNode5;
					}
				}
			}
			if (ringNode4 != null)
			{
				while (ringNode4.attempts > 0)
				{
					ringNode4.position += ringNode4.direction;
					ringNode4.attempts--;
					if (pathFinder.IsWalkable(ringNode4.position))
					{
						ringNode4.path = pathFinder.FindPath(ringNode4.position, ringNode4.next.position, 250000);
						ringNode4.prev.path = pathFinder.FindPath(ringNode4.prev.position, ringNode4.position, 250000);
						flag = false;
						goto IL_424;
					}
				}
				return;
			}
		}
		if (flag)
		{
			for (int j = 0; j < list4.Count; j++)
			{
				global::GenerateRoadRing.RingNode ringNode6 = list4[j];
				global::GenerateRoadRing.RingNode ringNode7 = list4[(j + 1) % list4.Count];
				global::PathFinder.Node node = null;
				global::PathFinder.Node node2 = null;
				for (global::PathFinder.Node node3 = ringNode6.path; node3 != null; node3 = node3.next)
				{
					for (global::PathFinder.Node node4 = ringNode7.path; node4 != null; node4 = node4.next)
					{
						int num7 = Mathf.Abs(node3.point.x - node4.point.x);
						int num8 = Mathf.Abs(node3.point.y - node4.point.y);
						if (num7 <= 15 && num8 <= 15)
						{
							if (node == null || node3.cost > node.cost)
							{
								node = node3;
							}
							if (node2 == null || node4.cost < node2.cost)
							{
								node2 = node4;
							}
						}
					}
				}
				if (node != null && node2 != null)
				{
					global::PathFinder.Node node5 = pathFinder.FindPath(node.point, node2.point, 250000);
					if (node5 != null && node5.next != null)
					{
						node.next = node5.next;
						ringNode7.path = node2;
					}
				}
			}
			for (int k = 0; k < list4.Count; k++)
			{
				global::GenerateRoadRing.RingNode ringNode8 = list4[k];
				global::GenerateRoadRing.RingNode ringNode9 = list4[(k + 1) % list4.Count];
				global::PathFinder.Node node6 = null;
				global::PathFinder.Node node7 = null;
				for (global::PathFinder.Node node8 = ringNode8.path; node8 != null; node8 = node8.next)
				{
					for (global::PathFinder.Node node9 = ringNode9.path; node9 != null; node9 = node9.next)
					{
						int num9 = Mathf.Abs(node8.point.x - node9.point.x);
						int num10 = Mathf.Abs(node8.point.y - node9.point.y);
						if (num9 <= 1 && num10 <= 1)
						{
							if (node6 == null || node8.cost > node6.cost)
							{
								node6 = node8;
							}
							if (node7 == null || node9.cost < node7.cost)
							{
								node7 = node9;
							}
						}
					}
				}
				if (node6 != null && node7 != null)
				{
					node6.next = null;
					ringNode9.path = node7;
				}
			}
			global::PathFinder.Node node10 = null;
			global::PathFinder.Node node11 = null;
			foreach (global::GenerateRoadRing.RingNode ringNode10 in list4)
			{
				if (node10 == null)
				{
					node10 = ringNode10.path;
					node11 = ringNode10.path;
				}
				else
				{
					node11.next = ringNode10.path;
				}
				while (node11.next != null)
				{
					node11 = node11.next;
				}
			}
			node11.next = new global::PathFinder.Node(node10.point, node10.cost, node10.heuristic, null);
			List<Vector3> list5 = new List<Vector3>();
			for (global::PathFinder.Node node12 = node10; node12 != null; node12 = node12.next)
			{
				float normX = ((float)node12.point.x + 0.5f) / (float)length;
				float normZ = ((float)node12.point.y + 0.5f) / (float)length;
				float x = global::TerrainMeta.DenormalizeX(normX);
				float z = global::TerrainMeta.DenormalizeZ(normZ);
				float y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(normX, normZ), 1f);
				list5.Add(new Vector3(x, y, z));
			}
			if (list5.Count >= 2)
			{
				global::PathList pathList = new global::PathList("Road " + global::TerrainMeta.Path.Roads.Count.ToString(), list5.ToArray());
				pathList.Spline = true;
				pathList.Width = 12f;
				pathList.InnerPadding = 1f;
				pathList.OuterPadding = 1f;
				pathList.InnerFade = 1f;
				pathList.OuterFade = 8f;
				pathList.RandomScale = 0.75f;
				pathList.MeshOffset = 0f;
				pathList.TerrainOffset = -0.125f;
				pathList.Topology = 2048;
				pathList.Splat = 128;
				pathList.Start = false;
				pathList.End = false;
				pathList.ProcgenStartNode = node10;
				pathList.ProcgenEndNode = node11;
				pathList.Path.Smoothen(4, new Vector3(1f, 0f, 1f), null);
				pathList.Path.Smoothen(16, new Vector3(0f, 1f, 0f), null);
				pathList.Path.Resample(7.5f);
				pathList.Path.RecalculateTangents();
				pathList.AdjustPlacementMap(24f);
				global::TerrainMeta.Path.AddRoad(pathList, true);
			}
		}
	}

	// Token: 0x0400529C RID: 21148
	public const float Width = 12f;

	// Token: 0x0400529D RID: 21149
	public const float InnerPadding = 1f;

	// Token: 0x0400529E RID: 21150
	public const float OuterPadding = 1f;

	// Token: 0x0400529F RID: 21151
	public const float InnerFade = 1f;

	// Token: 0x040052A0 RID: 21152
	public const float OuterFade = 8f;

	// Token: 0x040052A1 RID: 21153
	public const float RandomScale = 0.75f;

	// Token: 0x040052A2 RID: 21154
	public const float MeshOffset = 0f;

	// Token: 0x040052A3 RID: 21155
	public const float TerrainOffset = -0.125f;

	// Token: 0x040052A4 RID: 21156
	private const int MaxDepth = 250000;

	// Token: 0x040052A5 RID: 21157
	public int MinWorldSize;

	// Token: 0x02000E5C RID: 3676
	private class RingNode
	{
		// Token: 0x0600641D RID: 25629 RVA: 0x0023E034 File Offset: 0x0023C234
		public RingNode(int pos_x, int pos_y, int dir_x, int dir_y, int stepcount)
		{
			this.position = new global::PathFinder.Point(pos_x, pos_y);
			this.direction = new global::PathFinder.Point(dir_x, dir_y);
			this.attempts = stepcount;
		}

		// Token: 0x040052A6 RID: 21158
		public int attempts;

		// Token: 0x040052A7 RID: 21159
		public global::PathFinder.Point position;

		// Token: 0x040052A8 RID: 21160
		public global::PathFinder.Point direction;

		// Token: 0x040052A9 RID: 21161
		public global::GenerateRoadRing.RingNode next;

		// Token: 0x040052AA RID: 21162
		public global::GenerateRoadRing.RingNode prev;

		// Token: 0x040052AB RID: 21163
		public global::PathFinder.Node path;
	}
}
