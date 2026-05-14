using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D1E RID: 3358
public class GreyScaleRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::GreyScale>
{
	// Token: 0x06005EDB RID: 24283 RVA: 0x00219348 File Offset: 0x00217548
	public override void Init()
	{
		base.Init();
		this.greyScaleShader = Shader.Find("Hidden/PostProcessing/GreyScale");
	}

	// Token: 0x06005EDC RID: 24284 RVA: 0x00219360 File Offset: 0x00217560
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("GreyScale");
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.greyScaleShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetVector(this.dataProperty, new Vector4(base.settings.redLuminance.value, base.settings.greenLuminance.value, base.settings.blueLuminance.value, base.settings.amount.value));
		propertySheet.properties.SetColor(this.colorProperty, base.settings.color.value);
		context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("GreyScale");
	}

	// Token: 0x04004DB4 RID: 19892
	private int dataProperty = Shader.PropertyToID("_data");

	// Token: 0x04004DB5 RID: 19893
	private int colorProperty = Shader.PropertyToID("_color");

	// Token: 0x04004DB6 RID: 19894
	private Shader greyScaleShader;
}
