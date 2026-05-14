using System;

namespace Rust.Ai
{
	// Token: 0x0200182F RID: 6191
	public class AStarNode
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06008F7A RID: 36730 RVA: 0x0032E8C8 File Offset: 0x0032CAC8
		public float F
		{
			get
			{
				return this.G + this.H;
			}
		}

		// Token: 0x06008F7B RID: 36731 RVA: 0x0032E8D8 File Offset: 0x0032CAD8
		public AStarNode(float g, float h, AStarNode parent, global::IAIPathNode node)
		{
			this.G = g;
			this.H = h;
			this.Parent = parent;
			this.Node = node;
		}

		// Token: 0x06008F7C RID: 36732 RVA: 0x0032E900 File Offset: 0x0032CB00
		public void Update(float g, float h, AStarNode parent, global::IAIPathNode node)
		{
			this.G = g;
			this.H = h;
			this.Parent = parent;
			this.Node = node;
		}

		// Token: 0x06008F7D RID: 36733 RVA: 0x0032E920 File Offset: 0x0032CB20
		public bool Satisfies(global::IAIPathNode node)
		{
			return this.Node == node;
		}

		// Token: 0x06008F7E RID: 36734 RVA: 0x0032E92C File Offset: 0x0032CB2C
		public static bool operator <(AStarNode lhs, AStarNode rhs)
		{
			return lhs.F < rhs.F;
		}

		// Token: 0x06008F7F RID: 36735 RVA: 0x0032E93C File Offset: 0x0032CB3C
		public static bool operator >(AStarNode lhs, AStarNode rhs)
		{
			return lhs.F > rhs.F;
		}

		// Token: 0x04008953 RID: 35155
		public AStarNode Parent;

		// Token: 0x04008954 RID: 35156
		public float G;

		// Token: 0x04008955 RID: 35157
		public float H;

		// Token: 0x04008956 RID: 35158
		public global::IAIPathNode Node;
	}
}
