using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001566 RID: 5478
	public abstract class Monitor
	{
		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06007A81 RID: 31361 RVA: 0x002B503C File Offset: 0x002B323C
		// (set) Token: 0x06007A82 RID: 31362 RVA: 0x002B5044 File Offset: 0x002B3244
		public RenderTexture output { get; protected set; }

		// Token: 0x06007A83 RID: 31363 RVA: 0x002B5050 File Offset: 0x002B3250
		public bool IsRequestedAndSupported(PostProcessRenderContext context)
		{
			return this.requested && SystemInfo.supportsComputeShaders && !RuntimeUtilities.isAndroidOpenGL && this.ShaderResourcesAvailable(context);
		}

		// Token: 0x06007A84 RID: 31364
		internal abstract bool ShaderResourcesAvailable(PostProcessRenderContext context);

		// Token: 0x06007A85 RID: 31365 RVA: 0x002B5074 File Offset: 0x002B3274
		internal virtual bool NeedsHalfRes()
		{
			return false;
		}

		// Token: 0x06007A86 RID: 31366 RVA: 0x002B5078 File Offset: 0x002B3278
		protected void CheckOutput(int width, int height)
		{
			if (this.output == null || !this.output.IsCreated() || this.output.width != width || this.output.height != height)
			{
				RuntimeUtilities.Destroy(this.output);
				this.output = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
				{
					anisoLevel = 0,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					useMipMap = false
				};
			}
		}

		// Token: 0x06007A87 RID: 31367 RVA: 0x002B50F4 File Offset: 0x002B32F4
		internal virtual void OnEnable()
		{
		}

		// Token: 0x06007A88 RID: 31368 RVA: 0x002B50F8 File Offset: 0x002B32F8
		internal virtual void OnDisable()
		{
			RuntimeUtilities.Destroy(this.output);
		}

		// Token: 0x06007A89 RID: 31369
		internal abstract void Render(PostProcessRenderContext context);

		// Token: 0x040074F8 RID: 29944
		internal bool requested;
	}
}
