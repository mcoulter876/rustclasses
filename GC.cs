using System;
using UnityEngine;

namespace Rust
{
	// Token: 0x020017DD RID: 6109
	public class GC : MonoBehaviour, IClientComponent
	{
		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06008E3E RID: 36414 RVA: 0x00329AAC File Offset: 0x00327CAC
		public static bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06008E3F RID: 36415 RVA: 0x00329AB0 File Offset: 0x00327CB0
		public static void Collect()
		{
			GC.Collect();
		}

		// Token: 0x06008E40 RID: 36416 RVA: 0x00329AB8 File Offset: 0x00327CB8
		public static int GetSafeGCValue(int val)
		{
			return Mathf.Clamp(val, GC.gcLowerBounds, Mathf.Min(4096, SystemInfo.systemMemorySize / 8));
		}

		// Token: 0x06008E41 RID: 36417 RVA: 0x00329AD8 File Offset: 0x00327CD8
		public static long GetTotalMemory()
		{
			return GC.GetTotalMemory(false) / 1048576L;
		}

		// Token: 0x06008E42 RID: 36418 RVA: 0x00329AE8 File Offset: 0x00327CE8
		public static int CollectionCount()
		{
			return GC.CollectionCount(0);
		}

		// Token: 0x04008803 RID: 34819
		public static int gcLowerBounds = 64;

		// Token: 0x04008804 RID: 34820
		public static int gcDefaultValue = 256;

		// Token: 0x04008805 RID: 34821
		public static int gcEditorDefaultValue = 4096;
	}
}
