using System;
using System.Collections.Generic;

namespace Rust.Interpolation
{
	// Token: 0x02001827 RID: 6183
	public interface IGenericLerpTarget<T> where T : ISnapshot<T>, new()
	{
		// Token: 0x06008F52 RID: 36690
		float GetInterpolationDelay(global::ILerpInfo.LerpType lerpType);

		// Token: 0x06008F53 RID: 36691
		float GetInterpolationSmoothing();

		// Token: 0x06008F54 RID: 36692
		void SetFrom(T snapshot);

		// Token: 0x06008F55 RID: 36693
		T GetCurrentState();

		// Token: 0x06008F56 RID: 36694
		void DebugInterpolationState(Interpolator<T>.Segment segment, List<T> entries);
	}
}
