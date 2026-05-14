using System;

namespace Instancing
{
	// Token: 0x02001459 RID: 5209
	public struct CellId
	{
		// Token: 0x0600767B RID: 30331 RVA: 0x0029AE0C File Offset: 0x0029900C
		public CellId(int index)
		{
			this.Index = index;
		}

		// Token: 0x0600767C RID: 30332 RVA: 0x0029AE18 File Offset: 0x00299018
		public override string ToString()
		{
			return this.Index.ToString();
		}

		// Token: 0x04007000 RID: 28672
		public int Index;
	}
}
