using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200157C RID: 5500
	public abstract class PostProcessEffectRenderer<T> : PostProcessEffectRenderer where T : PostProcessEffectSettings
	{
		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06007AEC RID: 31468 RVA: 0x002B66FC File Offset: 0x002B48FC
		// (set) Token: 0x06007AED RID: 31469 RVA: 0x002B6704 File Offset: 0x002B4904
		public T settings { get; internal set; }

		// Token: 0x06007AEE RID: 31470 RVA: 0x002B6710 File Offset: 0x002B4910
		internal override void SetSettings(PostProcessEffectSettings settings)
		{
			this.settings = (T)((object)settings);
		}
	}
}
