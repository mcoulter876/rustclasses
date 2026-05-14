using System;
using System.Collections;
using System.Collections.Generic;

namespace TinyJSON
{
	// Token: 0x020013BF RID: 5055
	public sealed class ProxyArray : Variant, IEnumerable<Variant>, IEnumerable
	{
		// Token: 0x0600740D RID: 29709 RVA: 0x0028F9E0 File Offset: 0x0028DBE0
		public ProxyArray()
		{
			this.list = new List<Variant>();
		}

		// Token: 0x0600740E RID: 29710 RVA: 0x0028F9F4 File Offset: 0x0028DBF4
		IEnumerator<Variant> IEnumerable<Variant>.GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x0600740F RID: 29711 RVA: 0x0028FA08 File Offset: 0x0028DC08
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x06007410 RID: 29712 RVA: 0x0028FA1C File Offset: 0x0028DC1C
		public void Add(Variant item)
		{
			this.list.Add(item);
		}

		// Token: 0x1700092D RID: 2349
		public override Variant this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				this.list[index] = value;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06007413 RID: 29715 RVA: 0x0028FA4C File Offset: 0x0028DC4C
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x06007414 RID: 29716 RVA: 0x0028FA5C File Offset: 0x0028DC5C
		internal bool CanBeMultiRankArray(int[] rankLengths)
		{
			return this.CanBeMultiRankArray(0, rankLengths);
		}

		// Token: 0x06007415 RID: 29717 RVA: 0x0028FA68 File Offset: 0x0028DC68
		private bool CanBeMultiRankArray(int rank, int[] rankLengths)
		{
			int count = this.list.Count;
			rankLengths[rank] = count;
			if (rank == rankLengths.Length - 1)
			{
				return true;
			}
			ProxyArray proxyArray = this.list[0] as ProxyArray;
			if (proxyArray == null)
			{
				return false;
			}
			int count2 = proxyArray.Count;
			for (int i = 1; i < count; i++)
			{
				ProxyArray proxyArray2 = this.list[i] as ProxyArray;
				if (proxyArray2 == null)
				{
					return false;
				}
				if (proxyArray2.Count != count2)
				{
					return false;
				}
				if (!proxyArray2.CanBeMultiRankArray(rank + 1, rankLengths))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04006DC8 RID: 28104
		private readonly List<Variant> list;
	}
}
