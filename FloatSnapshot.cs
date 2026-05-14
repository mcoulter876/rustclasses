using System;
using UnityEngine;

namespace Rust.Interpolation
{
	// Token: 0x0200182D RID: 6189
	public struct FloatSnapshot : ISnapshot<FloatSnapshot>
	{
		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06008F72 RID: 36722 RVA: 0x0032E6B0 File Offset: 0x0032C8B0
		// (set) Token: 0x06008F73 RID: 36723 RVA: 0x0032E6B8 File Offset: 0x0032C8B8
		public float Time { readonly get; set; }

		// Token: 0x06008F74 RID: 36724 RVA: 0x0032E6C4 File Offset: 0x0032C8C4
		public FloatSnapshot(float time, float value)
		{
			this.Time = time;
			this.value = value;
		}

		// Token: 0x06008F75 RID: 36725 RVA: 0x0032E6D4 File Offset: 0x0032C8D4
		public void MatchValuesTo(FloatSnapshot entry)
		{
			this.value = entry.value;
		}

		// Token: 0x06008F76 RID: 36726 RVA: 0x0032E6E4 File Offset: 0x0032C8E4
		public void Lerp(FloatSnapshot prev, FloatSnapshot next, float delta)
		{
			this.value = Mathf.Lerp(prev.value, next.value, delta);
		}

		// Token: 0x06008F77 RID: 36727 RVA: 0x0032E700 File Offset: 0x0032C900
		public FloatSnapshot GetNew()
		{
			return default(FloatSnapshot);
		}

		// Token: 0x04008952 RID: 35154
		public float value;
	}
}
