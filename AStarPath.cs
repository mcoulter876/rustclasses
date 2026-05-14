using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x0200182E RID: 6190
	public static class AStarPath
	{
		// Token: 0x06008F78 RID: 36728 RVA: 0x0032E718 File Offset: 0x0032C918
		private static float Heuristic(global::IAIPathNode from, global::IAIPathNode to)
		{
			return Vector3.Distance(from.Position, to.Position);
		}

		// Token: 0x06008F79 RID: 36729 RVA: 0x0032E72C File Offset: 0x0032C92C
		public static bool FindPath(global::IAIPathNode start, global::IAIPathNode goal, out Stack<global::IAIPathNode> path, out float pathCost)
		{
			path = null;
			pathCost = -1f;
			bool result = false;
			if (start == goal)
			{
				return false;
			}
			AStarNodeList astarNodeList = new AStarNodeList();
			HashSet<global::IAIPathNode> hashSet = new HashSet<global::IAIPathNode>();
			AStarNode item = new AStarNode(0f, AStarPath.Heuristic(start, goal), null, start);
			astarNodeList.Add(item);
			while (astarNodeList.Count > 0)
			{
				AStarNode astarNode = astarNodeList[0];
				astarNodeList.RemoveAt(0);
				hashSet.Add(astarNode.Node);
				if (astarNode.Satisfies(goal))
				{
					path = new Stack<global::IAIPathNode>();
					pathCost = 0f;
					while (astarNode.Parent != null)
					{
						pathCost += astarNode.F;
						path.Push(astarNode.Node);
						astarNode = astarNode.Parent;
					}
					if (astarNode != null)
					{
						path.Push(astarNode.Node);
					}
					result = true;
					break;
				}
				foreach (global::IAIPathNode iaipathNode in astarNode.Node.Linked)
				{
					if (!hashSet.Contains(iaipathNode))
					{
						float num = astarNode.G + AStarPath.Heuristic(astarNode.Node, iaipathNode);
						AStarNode astarNode2 = astarNodeList.GetAStarNodeOf(iaipathNode);
						if (astarNode2 == null)
						{
							astarNode2 = new AStarNode(num, AStarPath.Heuristic(iaipathNode, goal), astarNode, iaipathNode);
							astarNodeList.Add(astarNode2);
							astarNodeList.AStarNodeSort();
						}
						else if (num < astarNode2.G)
						{
							astarNode2.Update(num, astarNode2.H, astarNode, iaipathNode);
							astarNodeList.AStarNodeSort();
						}
					}
				}
			}
			return result;
		}
	}
}
