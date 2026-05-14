using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200157B RID: 5499
	public abstract class PostProcessEffectRenderer
	{
		// Token: 0x06007AE5 RID: 31461 RVA: 0x002B66D0 File Offset: 0x002B48D0
		public virtual void Init()
		{
		}

		// Token: 0x06007AE6 RID: 31462 RVA: 0x002B66D4 File Offset: 0x002B48D4
		public virtual DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.None;
		}

		// Token: 0x06007AE7 RID: 31463 RVA: 0x002B66D8 File Offset: 0x002B48D8
		public virtual void ResetHistory()
		{
			this.m_ResetHistory = true;
		}

		// Token: 0x06007AE8 RID: 31464 RVA: 0x002B66E4 File Offset: 0x002B48E4
		public virtual void Release()
		{
			this.ResetHistory();
		}

		// Token: 0x06007AE9 RID: 31465
		public abstract void Render(PostProcessRenderContext context);

		// Token: 0x06007AEA RID: 31466
		internal abstract void SetSettings(PostProcessEffectSettings settings);

		// Token: 0x04007539 RID: 30009
		protected bool m_ResetHistory = true;
	}
}
