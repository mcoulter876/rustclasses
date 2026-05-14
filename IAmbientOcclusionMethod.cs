using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001528 RID: 5416
	internal interface IAmbientOcclusionMethod
	{
		// Token: 0x060079E3 RID: 31203
		DepthTextureMode GetCameraFlags();

		// Token: 0x060079E4 RID: 31204
		void RenderAfterOpaque(PostProcessRenderContext context);

		// Token: 0x060079E5 RID: 31205
		void RenderAmbientOnly(PostProcessRenderContext context);

		// Token: 0x060079E6 RID: 31206
		void CompositeAmbientOnly(PostProcessRenderContext context);

		// Token: 0x060079E7 RID: 31207
		void Release();
	}
}
