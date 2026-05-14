using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D25 RID: 3365
public class PhotoFilterRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::PhotoFilter>
{
	// Token: 0x06005EE7 RID: 24295 RVA: 0x00219B30 File Offset: 0x00217D30
	public override void Init()
	{
		base.Init();
		this.greyScaleShader = Shader.Find("Hidden/PostProcessing/PhotoFilter");
	}

	// Token: 0x06005EE8 RID: 24296 RVA: 0x00219B48 File Offset: 0x00217D48
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("PhotoFilter");
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.greyScaleShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetColor(this.rgbProperty, base.settings.color.value);
		propertySheet.properties.SetFloat(this.densityProperty, base.settings.density.value);
		command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("PhotoFilter");
	}

	// Token: 0x04004DCD RID: 19917
	private int rgbProperty = Shader.PropertyToID("_rgb");

	// Token: 0x04004DCE RID: 19918
	private int densityProperty = Shader.PropertyToID("_density");

	// Token: 0x04004DCF RID: 19919
	private Shader greyScaleShader;
}
