using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012B8 RID: 4792
public class PathFinder
{
	// Token: 0x06006FCD RID: 28621 RVA: 0x0027A460 File Offset: 0x00278660
	public PathFinder(int[,] costmap, bool diagonals = true, bool directional = true)
	{
		this.costmap = costmap;
		this.neighbors = (diagonals ? global::PathFinder.mooreNeighbors : global::PathFinder.neumannNeighbors);
		this.diagonals = diagonals;
		this.directional = directional;
	}

	// Token: 0x06006FCE RID: 28622 RVA: 0x0027A4B4 File Offset: 0x002786B4
	public int GetResolution(int index)
	{
		return this.costmap.GetLength(index);
	}

	// Token: 0x06006FCF RID: 28623 RVA: 0x0027A4C4 File Offset: 0x002786C4
	public global::PathFinder.Node FindPath(global::PathFinder.Point start, global::PathFinder.Point end, int depth = 2147483647)
	{
		return this.FindPathReversed(end, start, depth);
	}

	// Token: 0x06006FD0 RID: 28624 RVA: 0x0027A4D0 File Offset: 0x002786D0
	private global::PathFinder.Node FindPathReversed(global::PathFinder.Point start, global::PathFinder.Point end, int depth = 2147483647)
	{
		if (this.visited == null)
		{
			this.visited = new int[this.costmap.GetLength(0), this.costmap.GetLength(1)];
		}
		else
		{
			Array.Clear(this.visited, 0, this.visited.Length);
		}
		int num = 0;
		int num2 = this.costmap.GetLength(0) - 1;
		int num3 = 0;
		int num4 = this.costmap.GetLength(1) - 1;
		IntrusiveMinHeap<global::PathFinder.Node> intrusiveMinHeap = default(IntrusiveMinHeap<global::PathFinder.Node>);
		int num5 = this.Cost(start);
		if (num5 != 2147483647)
		{
			int heuristic = this.Heuristic(start, end);
			intrusiveMinHeap.Add(new global::PathFinder.Node(start, num5, heuristic, null));
		}
		this.visited[start.x, start.y] = num5;
		while (!intrusiveMinHeap.Empty && depth-- > 0)
		{
			global::PathFinder.Node node = intrusiveMinHeap.Pop();
			if (node.heuristic == 0)
			{
				return node;
			}
			for (int i = 0; i < this.neighbors.Length; i++)
			{
				global::PathFinder.Point point = node.point + this.neighbors[i];
				if (point.x >= num && point.x <= num2 && point.y >= num3 && point.y <= num4)
				{
					int num6 = this.Cost(point, node);
					if (num6 != 2147483647)
					{
						int num7 = this.visited[point.x, point.y];
						if (num7 == 0 || num6 < num7)
						{
							int cost = node.cost + num6;
							int heuristic2 = this.Heuristic(point, end);
							intrusiveMinHeap.Add(new global::PathFinder.Node(point, cost, heuristic2, node));
							this.visited[point.x, point.y] = num6;
						}
					}
					else
					{
						this.visited[point.x, point.y] = -1;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06006FD1 RID: 28625 RVA: 0x0027A6CC File Offset: 0x002788CC
	public global::PathFinder.Node FindPathDirected(List<global::PathFinder.Point> startList, List<global::PathFinder.Point> endList, int depth = 2147483647)
	{
		if (startList.Count == 0 || endList.Count == 0)
		{
			return null;
		}
		return this.FindPathReversed(endList, startList, depth);
	}

	// Token: 0x06006FD2 RID: 28626 RVA: 0x0027A6EC File Offset: 0x002788EC
	public global::PathFinder.Node FindPathUndirected(List<global::PathFinder.Point> startList, List<global::PathFinder.Point> endList, int depth = 2147483647)
	{
		if (startList.Count == 0 || endList.Count == 0)
		{
			return null;
		}
		if (startList.Count > endList.Count)
		{
			return this.FindPathReversed(endList, startList, depth);
		}
		return this.FindPathReversed(startList, endList, depth);
	}

	// Token: 0x06006FD3 RID: 28627 RVA: 0x0027A724 File Offset: 0x00278924
	private global::PathFinder.Node FindPathReversed(List<global::PathFinder.Point> startList, List<global::PathFinder.Point> endList, int depth = 2147483647)
	{
		if (this.visited == null)
		{
			this.visited = new int[this.costmap.GetLength(0), this.costmap.GetLength(1)];
		}
		else
		{
			Array.Clear(this.visited, 0, this.visited.Length);
		}
		int num = 0;
		int num2 = this.costmap.GetLength(0) - 1;
		int num3 = 0;
		int num4 = this.costmap.GetLength(1) - 1;
		IntrusiveMinHeap<global::PathFinder.Node> intrusiveMinHeap = default(IntrusiveMinHeap<global::PathFinder.Node>);
		using (List<global::PathFinder.Point>.Enumerator enumerator = startList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::PathFinder.Point point = enumerator.Current;
				int num5 = this.Cost(point);
				if (num5 != 2147483647)
				{
					int heuristic = this.Heuristic(point, endList);
					intrusiveMinHeap.Add(new global::PathFinder.Node(point, num5, heuristic, null));
				}
				this.visited[point.x, point.y] = num5;
			}
			goto IL_206;
		}
		IL_E9:
		global::PathFinder.Node node = intrusiveMinHeap.Pop();
		if (node.heuristic == 0)
		{
			return node;
		}
		for (int i = 0; i < this.neighbors.Length; i++)
		{
			global::PathFinder.Point point2 = node.point + this.neighbors[i];
			if (point2.x >= num && point2.x <= num2 && point2.y >= num3 && point2.y <= num4)
			{
				int num6 = this.Cost(point2, node);
				if (num6 != 2147483647)
				{
					int num7 = this.visited[point2.x, point2.y];
					if (num7 == 0 || num6 < num7)
					{
						int cost = node.cost + num6;
						int heuristic2 = this.Heuristic(point2, endList);
						intrusiveMinHeap.Add(new global::PathFinder.Node(point2, cost, heuristic2, node));
						this.visited[point2.x, point2.y] = num6;
					}
				}
				else
				{
					this.visited[point2.x, point2.y] = -1;
				}
			}
		}
		IL_206:
		if (intrusiveMinHeap.Empty || depth-- <= 0)
		{
			return null;
		}
		goto IL_E9;
	}

	// Token: 0x06006FD4 RID: 28628 RVA: 0x0027A960 File Offset: 0x00278B60
	public global::PathFinder.Node FindClosestWalkable(global::PathFinder.Point start, int depth = 2147483647)
	{
		if (this.visited == null)
		{
			this.visited = new int[this.costmap.GetLength(0), this.costmap.GetLength(1)];
		}
		else
		{
			Array.Clear(this.visited, 0, this.visited.Length);
		}
		int num = 0;
		int num2 = this.costmap.GetLength(0) - 1;
		int num3 = 0;
		int num4 = this.costmap.GetLength(1) - 1;
		if (start.x < num)
		{
			return null;
		}
		if (start.x > num2)
		{
			return null;
		}
		if (start.y < num3)
		{
			return null;
		}
		if (start.y > num4)
		{
			return null;
		}
		IntrusiveMinHeap<global::PathFinder.Node> intrusiveMinHeap = default(IntrusiveMinHeap<global::PathFinder.Node>);
		int num5 = 1;
		int heuristic = this.Heuristic(start);
		intrusiveMinHeap.Add(new global::PathFinder.Node(start, num5, heuristic, null));
		this.visited[start.x, start.y] = num5;
		while (!intrusiveMinHeap.Empty && depth-- > 0)
		{
			global::PathFinder.Node node = intrusiveMinHeap.Pop();
			if (node.heuristic == 0)
			{
				return node;
			}
			for (int i = 0; i < this.neighbors.Length; i++)
			{
				global::PathFinder.Point point = node.point + this.neighbors[i];
				if (point.x >= num && point.x <= num2 && point.y >= num3 && point.y <= num4)
				{
					int num6 = 1;
					if (this.visited[point.x, point.y] == 0)
					{
						int cost = node.cost + num6;
						int heuristic2 = this.Heuristic(point);
						intrusiveMinHeap.Add(new global::PathFinder.Node(point, cost, heuristic2, node));
						this.visited[point.x, point.y] = num6;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06006FD5 RID: 28629 RVA: 0x0027AB34 File Offset: 0x00278D34
	public bool IsWalkable(global::PathFinder.Point point)
	{
		return this.costmap[point.x, point.y] != int.MaxValue;
	}

	// Token: 0x06006FD6 RID: 28630 RVA: 0x0027AB58 File Offset: 0x00278D58
	public bool IsWalkableWithNeighbours(global::PathFinder.Point point)
	{
		if (this.costmap[point.x, point.y] == 2147483647)
		{
			return false;
		}
		for (int i = 0; i < this.neighbors.Length; i++)
		{
			global::PathFinder.Point point2 = point + this.neighbors[i];
			if (this.costmap[point2.x, point2.y] == 2147483647)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06006FD7 RID: 28631 RVA: 0x0027ABCC File Offset: 0x00278DCC
	public global::PathFinder.Node Reverse(global::PathFinder.Node start)
	{
		global::PathFinder.Node node = null;
		global::PathFinder.Node next = null;
		for (global::PathFinder.Node node2 = start; node2 != null; node2 = node2.next)
		{
			if (node != null)
			{
				node.next = next;
			}
			next = node;
			node = node2;
		}
		if (node != null)
		{
			node.next = next;
		}
		return node;
	}

	// Token: 0x06006FD8 RID: 28632 RVA: 0x0027AC04 File Offset: 0x00278E04
	public global::PathFinder.Node FindEnd(global::PathFinder.Node start)
	{
		for (global::PathFinder.Node node = start; node != null; node = node.next)
		{
			if (node.next == null)
			{
				return node;
			}
		}
		return start;
	}

	// Token: 0x06006FD9 RID: 28633 RVA: 0x0027AC2C File Offset: 0x00278E2C
	public int Cost(global::PathFinder.Point a)
	{
		int num = this.costmap[a.x, a.y];
		int num2 = 0;
		if (this.BlockedPointsAdditional.Contains(a))
		{
			num = int.MaxValue;
		}
		if (num == 2147483647)
		{
			return num;
		}
		if (this.PushMultiplier > 0)
		{
			int num3 = (this.PushRadius > 0) ? Mathf.Max(0, this.Heuristic(a, this.PushPoint) - this.PushRadius) : (this.PushDistance * 2);
			for (int i = 0; i < this.PushPointsAdditional.Count; i++)
			{
				num3 = Mathf.Min(num3, this.Heuristic(a, this.PushPointsAdditional[i]));
			}
			float num4 = Mathf.Max(0f, (float)(this.PushDistance - num3)) / (float)this.PushDistance;
			if (this.PushMultiplier == 2147483647)
			{
				num2 = ((num4 > 0f) ? int.MaxValue : 0);
			}
			else
			{
				num2 = Mathf.CeilToInt((float)this.PushMultiplier * num4);
			}
		}
		if (num2 == 2147483647)
		{
			return num2;
		}
		return num + num2;
	}

	// Token: 0x06006FDA RID: 28634 RVA: 0x0027AD38 File Offset: 0x00278F38
	public int Cost(global::PathFinder.Point a, global::PathFinder.Node prev)
	{
		int num = this.Cost(a);
		int num2 = 0;
		if (num != 2147483647 && this.directional && prev != null && prev.next != null && this.Heuristic(a, prev.next.point) <= 1)
		{
			num2 = 10000;
		}
		return num + num2;
	}

	// Token: 0x06006FDB RID: 28635 RVA: 0x0027AD88 File Offset: 0x00278F88
	public int Heuristic(global::PathFinder.Point a)
	{
		if (this.costmap[a.x, a.y] != 2147483647)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06006FDC RID: 28636 RVA: 0x0027ADAC File Offset: 0x00278FAC
	public int Heuristic(global::PathFinder.Point a, global::PathFinder.Point b)
	{
		int num = Mathf.Abs(a.x - b.x);
		int num2 = Mathf.Abs(a.y - b.y);
		if (this.diagonals)
		{
			return Mathf.Max(num, num2);
		}
		return num + num2;
	}

	// Token: 0x06006FDD RID: 28637 RVA: 0x0027ADF4 File Offset: 0x00278FF4
	public int Heuristic(global::PathFinder.Point a, List<global::PathFinder.Point> b)
	{
		int num = int.MaxValue;
		for (int i = 0; i < b.Count; i++)
		{
			num = Mathf.Min(num, this.Heuristic(a, b[i]));
		}
		return num;
	}

	// Token: 0x06006FDE RID: 28638 RVA: 0x0027AE30 File Offset: 0x00279030
	public float Distance(global::PathFinder.Point a, global::PathFinder.Point b)
	{
		int num = a.x - b.x;
		int num2 = a.y - b.y;
		return Mathf.Sqrt((float)(num * num + num2 * num2));
	}

	// Token: 0x06006FDF RID: 28639 RVA: 0x0027AE64 File Offset: 0x00279064
	public static global::PathFinder.Point GetPoint(Vector3 worldPos, int res)
	{
		float num = global::TerrainMeta.NormalizeX(worldPos.x);
		float num2 = global::TerrainMeta.NormalizeZ(worldPos.z);
		return new global::PathFinder.Point
		{
			x = Mathf.Clamp((int)(num * (float)res), 0, res - 1),
			y = Mathf.Clamp((int)(num2 * (float)res), 0, res - 1)
		};
	}

	// Token: 0x04006899 RID: 26777
	private int[,] costmap;

	// Token: 0x0400689A RID: 26778
	private int[,] visited;

	// Token: 0x0400689B RID: 26779
	private global::PathFinder.Point[] neighbors;

	// Token: 0x0400689C RID: 26780
	private bool diagonals;

	// Token: 0x0400689D RID: 26781
	private bool directional;

	// Token: 0x0400689E RID: 26782
	public global::PathFinder.Point PushPoint;

	// Token: 0x0400689F RID: 26783
	public int PushRadius;

	// Token: 0x040068A0 RID: 26784
	public int PushDistance;

	// Token: 0x040068A1 RID: 26785
	public int PushMultiplier;

	// Token: 0x040068A2 RID: 26786
	public List<global::PathFinder.Point> PushPointsAdditional = new List<global::PathFinder.Point>();

	// Token: 0x040068A3 RID: 26787
	public HashSet<global::PathFinder.Point> BlockedPointsAdditional = new HashSet<global::PathFinder.Point>();

	// Token: 0x040068A4 RID: 26788
	private static global::PathFinder.Point[] mooreNeighbors = new global::PathFinder.Point[]
	{
		new global::PathFinder.Point(0, 1),
		new global::PathFinder.Point(-1, 0),
		new global::PathFinder.Point(1, 0),
		new global::PathFinder.Point(0, -1),
		new global::PathFinder.Point(-1, 1),
		new global::PathFinder.Point(1, 1),
		new global::PathFinder.Point(-1, -1),
		new global::PathFinder.Point(1, -1)
	};

	// Token: 0x040068A5 RID: 26789
	private static global::PathFinder.Point[] neumannNeighbors = new global::PathFinder.Point[]
	{
		new global::PathFinder.Point(0, 1),
		new global::PathFinder.Point(-1, 0),
		new global::PathFinder.Point(1, 0),
		new global::PathFinder.Point(0, -1)
	};

	// Token: 0x020012B9 RID: 4793
	public struct Point : IEquatable<global::PathFinder.Point>
	{
		// Token: 0x06006FE1 RID: 28641 RVA: 0x0027AF88 File Offset: 0x00279188
		public Point(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06006FE2 RID: 28642 RVA: 0x0027AF98 File Offset: 0x00279198
		public static global::PathFinder.Point operator +(global::PathFinder.Point a, global::PathFinder.Point b)
		{
			return new global::PathFinder.Point(a.x + b.x, a.y + b.y);
		}

		// Token: 0x06006FE3 RID: 28643 RVA: 0x0027AFBC File Offset: 0x002791BC
		public static global::PathFinder.Point operator -(global::PathFinder.Point a, global::PathFinder.Point b)
		{
			return new global::PathFinder.Point(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06006FE4 RID: 28644 RVA: 0x0027AFE0 File Offset: 0x002791E0
		public static global::PathFinder.Point operator *(global::PathFinder.Point p, int i)
		{
			return new global::PathFinder.Point(p.x * i, p.y * i);
		}

		// Token: 0x06006FE5 RID: 28645 RVA: 0x0027AFF8 File Offset: 0x002791F8
		public static global::PathFinder.Point operator /(global::PathFinder.Point p, int i)
		{
			return new global::PathFinder.Point(p.x / i, p.y / i);
		}

		// Token: 0x06006FE6 RID: 28646 RVA: 0x0027B010 File Offset: 0x00279210
		public static bool operator ==(global::PathFinder.Point a, global::PathFinder.Point b)
		{
			return a.Equals(b);
		}

		// Token: 0x06006FE7 RID: 28647 RVA: 0x0027B01C File Offset: 0x0027921C
		public static bool operator !=(global::PathFinder.Point a, global::PathFinder.Point b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06006FE8 RID: 28648 RVA: 0x0027B02C File Offset: 0x0027922C
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ this.y.GetHashCode();
		}

		// Token: 0x06006FE9 RID: 28649 RVA: 0x0027B048 File Offset: 0x00279248
		public override bool Equals(object other)
		{
			return other is global::PathFinder.Point && this.Equals((global::PathFinder.Point)other);
		}

		// Token: 0x06006FEA RID: 28650 RVA: 0x0027B060 File Offset: 0x00279260
		public bool Equals(global::PathFinder.Point other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x040068A6 RID: 26790
		public int x;

		// Token: 0x040068A7 RID: 26791
		public int y;
	}

	// Token: 0x020012BA RID: 4794
	public class Node : IMinHeapNode<global::PathFinder.Node>, ILinkedListNode<global::PathFinder.Node>
	{
		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06006FEB RID: 28651 RVA: 0x0027B080 File Offset: 0x00279280
		// (set) Token: 0x06006FEC RID: 28652 RVA: 0x0027B088 File Offset: 0x00279288
		public global::PathFinder.Node next { get; set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06006FED RID: 28653 RVA: 0x0027B094 File Offset: 0x00279294
		// (set) Token: 0x06006FEE RID: 28654 RVA: 0x0027B09C File Offset: 0x0027929C
		public global::PathFinder.Node child { get; set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06006FEF RID: 28655 RVA: 0x0027B0A8 File Offset: 0x002792A8
		public int order
		{
			get
			{
				return this.cost + this.heuristic;
			}
		}

		// Token: 0x06006FF0 RID: 28656 RVA: 0x0027B0B8 File Offset: 0x002792B8
		public Node(global::PathFinder.Point point, int cost, int heuristic, global::PathFinder.Node next = null)
		{
			this.point = point;
			this.cost = cost;
			this.heuristic = heuristic;
			this.next = next;
		}

		// Token: 0x040068A8 RID: 26792
		public global::PathFinder.Point point;

		// Token: 0x040068A9 RID: 26793
		public int cost;

		// Token: 0x040068AA RID: 26794
		public int heuristic;
	}
}
