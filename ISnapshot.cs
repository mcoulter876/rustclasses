using System;

namespace Rust.Interpolation
{
	// Token: 0x02001829 RID: 6185
	public interface ISnapshot<T>
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06008F62 RID: 36706
		// (set) Token: 0x06008F63 RID: 36707
		float Time { get; set; }

		// Token: 0x06008F64 RID: 36708
		void MatchValuesTo(T entry);

		// Token: 0x06008F65 RID: 36709
		void Lerp(T prev, T next, float delta);

		// Token: 0x06008F66 RID: 36710
		T GetNew();
	}
}
