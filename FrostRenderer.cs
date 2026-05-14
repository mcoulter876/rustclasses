using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D16 RID: 3350
public class FrostRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::Frost>
{
	// Token: 0x06005ECF RID: 24271 RVA: 0x00218B08 File Offset: 0x00216D08
	public override void Init()
	{
		base.Init();
		this.frostShader = Shader.Find("Hidden/PostProcessing/Frost");
	}

	// Token: 0x06005ED0 RID: 24272 RVA: 0x00218B20 File Offset: 0x00216D20
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("Frost");
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.frostShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetFloat(this.scaleProperty, base.settings.scale.value);
		propertySheet.properties.SetFloat(this.sharpnessProperty, base.settings.sharpness.value * 0.01f);
		propertySheet.properties.SetFloat(this.darknessProperty, base.settings.darkness.value * 0.02f);
		command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, base.settings.enableVignette.value ? 1 : 0, false, null);
		command.EndSample("Frost");
	}

	// Token: 0x04004D98 RID: 19864
	private int scaleProperty = Shader.PropertyToID("_scale");

	// Token: 0x04004D99 RID: 19865
	private int sharpnessProperty = Shader.PropertyToID("_sharpness");

	// Token: 0x04004D9A RID: 19866
	private int darknessProperty = Shader.PropertyToID("_darkness");

	// Token: 0x04004D9B RID: 19867
	private Shader frostShader;
}
