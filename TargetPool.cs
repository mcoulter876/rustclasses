using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001599 RID: 5529
	internal class TargetPool
	{
		// Token: 0x06007BB3 RID: 31667 RVA: 0x002BA38C File Offset: 0x002B858C
		internal TargetPool()
		{
			this.m_Pool = new List<int>();
			this.Get();
		}

		// Token: 0x06007BB4 RID: 31668 RVA: 0x002BA3A8 File Offset: 0x002B85A8
		internal int Get()
		{
			int result = this.Get(this.m_Current);
			this.m_Current++;
			return result;
		}

		// Token: 0x06007BB5 RID: 31669 RVA: 0x002BA3C4 File Offset: 0x002B85C4
		private int Get(int i)
		{
			int result;
			if (this.m_Pool.Count > i)
			{
				result = this.m_Pool[i];
			}
			else
			{
				while (this.m_Pool.Count <= i)
				{
					this.m_Pool.Add(Shader.PropertyToID("_TargetPool" + i.ToString()));
				}
				result = this.m_Pool[i];
			}
			return result;
		}

		// Token: 0x06007BB6 RID: 31670 RVA: 0x002BA42C File Offset: 0x002B862C
		internal void Reset()
		{
			this.m_Current = 0;
		}

		// Token: 0x04007651 RID: 30289
		private readonly List<int> m_Pool;

		// Token: 0x04007652 RID: 30290
		private int m_Current;
	}
}
