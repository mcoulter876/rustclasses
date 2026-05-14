using System;

namespace UnityEngine.UI
{
	// Token: 0x020014F9 RID: 5369
	public class ScrollRectSettable : ScrollRect
	{
		// Token: 0x060078A2 RID: 30882 RVA: 0x002A6A64 File Offset: 0x002A4C64
		public void SetHorizNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 0);
		}

		// Token: 0x060078A3 RID: 30883 RVA: 0x002A6A70 File Offset: 0x002A4C70
		public void SetVertNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 1);
		}
	}
}
