using System;
using UnityEngine;

namespace Rust.Interpolation
{
	// Token: 0x0200182C RID: 6188
	public struct TransformSnapshot : ISnapshot<TransformSnapshot>
	{
		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06008F6C RID: 36716 RVA: 0x0032E61C File Offset: 0x0032C81C
		// (set) Token: 0x06008F6D RID: 36717 RVA: 0x0032E624 File Offset: 0x0032C824
		public float Time { readonly get; set; }

		// Token: 0x06008F6E RID: 36718 RVA: 0x0032E630 File Offset: 0x0032C830
		public TransformSnapshot(float time, Vector3 pos, Quaternion rot)
		{
			this.Time = time;
			this.pos = pos;
			this.rot = rot;
		}

		// Token: 0x06008F6F RID: 36719 RVA: 0x0032E648 File Offset: 0x0032C848
		public void MatchValuesTo(TransformSnapshot entry)
		{
			this.pos = entry.pos;
			this.rot = entry.rot;
		}

		// Token: 0x06008F70 RID: 36720 RVA: 0x0032E664 File Offset: 0x0032C864
		public void Lerp(TransformSnapshot prev, TransformSnapshot next, float delta)
		{
			this.pos = Vector3.LerpUnclamped(prev.pos, next.pos, delta);
			this.rot = Quaternion.SlerpUnclamped(prev.rot, next.rot, delta);
		}

		// Token: 0x06008F71 RID: 36721 RVA: 0x0032E698 File Offset: 0x0032C898
		public TransformSnapshot GetNew()
		{
			return default(TransformSnapshot);
		}

		// Token: 0x0400894F RID: 35151
		public Vector3 pos;

		// Token: 0x04008950 RID: 35152
		public Quaternion rot;
	}
}
