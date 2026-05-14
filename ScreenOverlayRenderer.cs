using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D2F RID: 3375
public class ScreenOverlayRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::ScreenOverlay>
{
	// Token: 0x06005F07 RID: 24327 RVA: 0x0021A588 File Offset: 0x00218788
	public override void Init()
	{
		base.Init();
		this.overlayShader = Shader.Find("Hidden/PostProcessing/ScreenOverlay");
	}

	// Token: 0x06005F08 RID: 24328 RVA: 0x0021A5A0 File Offset: 0x002187A0
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
	}

	// Token: 0x04004DF5 RID: 19957
	private Shader overlayShader;
}
