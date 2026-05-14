using System;
using System.Collections.Generic;

namespace Rust.Ai
{
	// Token: 0x02001830 RID: 6192
	public class AStarNodeList : List<AStarNode>
	{
		// Token: 0x06008F80 RID: 36736 RVA: 0x0032E94C File Offset: 0x0032CB4C
		public bool Contains(global::IAIPathNode n)
		{
			for (int i = 0; i < base.Count; i++)
			{
				AStarNode astarNode = base[i];
				if (astarNode != null && astarNode.Node.Equals(n))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008F81 RID: 36737 RVA: 0x0032E988 File Offset: 0x0032CB88
		public AStarNode GetAStarNodeOf(global::IAIPathNode n)
		{
			for (int i = 0; i < base.Count; i++)
			{
				AStarNode astarNode = base[i];
				if (astarNode != null && astarNode.Node.Equals(n))
				{
					return astarNode;
				}
			}
			return null;
		}

		// Token: 0x06008F82 RID: 36738 RVA: 0x0032E9C4 File Offset: 0x0032CBC4
		public void AStarNodeSort()
		{
			base.Sort(this.comparer);
		}

		// Token: 0x04008957 RID: 35159
		private readonly AStarNodeList.AStarNodeComparer comparer = new AStarNodeList.AStarNodeComparer();

		// Token: 0x02001831 RID: 6193
		private class AStarNodeComparer : IComparer<AStarNode>
		{
			// Token: 0x06008F84 RID: 36740 RVA: 0x0032E9E8 File Offset: 0x0032CBE8
			int IComparer<AStarNode>.Compare(AStarNode lhs, AStarNode rhs)
			{
				if (lhs < rhs)
				{
					return -1;
				}
				if (lhs > rhs)
				{
					return 1;
				}
				return 0;
			}
		}
	}
}
