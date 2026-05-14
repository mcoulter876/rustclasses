using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001580 RID: 5504
	internal struct PostProcessEventComparer : IEqualityComparer<PostProcessEvent>
	{
		// Token: 0x06007AFB RID: 31483 RVA: 0x002B696C File Offset: 0x002B4B6C
		public bool Equals(PostProcessEvent x, PostProcessEvent y)
		{
			return x == y;
		}

		// Token: 0x06007AFC RID: 31484 RVA: 0x002B6974 File Offset: 0x002B4B74
		public int GetHashCode(PostProcessEvent obj)
		{
			return (int)obj;
		}
	}
}
