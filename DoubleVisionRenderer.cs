using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D12 RID: 3346
public class DoubleVisionRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::DoubleVision>
{
	// Token: 0x06005EC4 RID: 24260 RVA: 0x00218790 File Offset: 0x00216990
	public override void Init()
	{
		base.Init();
		this.doubleVisionShader = Shader.Find("Hidden/PostProcessing/DoubleVision");
	}

	// Token: 0x06005EC5 RID: 24261 RVA: 0x002187A8 File Offset: 0x002169A8
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("DoubleVision");
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.doubleVisionShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetVector(this.displaceProperty, base.settings.displace.value);
		propertySheet.properties.SetFloat(this.amountProperty, base.settings.amount.value);
		command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("DoubleVision");
	}

	// Token: 0x04004D8C RID: 19852
	private int displaceProperty = Shader.PropertyToID("_displace");

	// Token: 0x04004D8D RID: 19853
	private int amountProperty = Shader.PropertyToID("_amount");

	// Token: 0x04004D8E RID: 19854
	private Shader doubleVisionShader;
}
