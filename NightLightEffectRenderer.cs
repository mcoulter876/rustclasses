using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D23 RID: 3363
public class NightLightEffectRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::NightLightEffect>
{
	// Token: 0x06005EE3 RID: 24291 RVA: 0x002199E4 File Offset: 0x00217BE4
	public override void Init()
	{
		base.Init();
		this.nightlightShader = Shader.Find("Hidden/PostProcessing/NightLightShader");
	}

	// Token: 0x06005EE4 RID: 24292 RVA: 0x002199FC File Offset: 0x00217BFC
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("NightLight");
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.nightlightShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetFloat(this.distanceProperty, base.settings.distance.value);
		propertySheet.properties.SetFloat(this.fadeFractionProperty, base.settings.fadeFraction.value);
		propertySheet.properties.SetFloat(this.brightnessProperty, base.settings.brightness.value);
		command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("NightLight");
	}

	// Token: 0x04004DC7 RID: 19911
	private int distanceProperty = Shader.PropertyToID("_distance");

	// Token: 0x04004DC8 RID: 19912
	private int fadeFractionProperty = Shader.PropertyToID("_fadefraction");

	// Token: 0x04004DC9 RID: 19913
	private int brightnessProperty = Shader.PropertyToID("_brightness");

	// Token: 0x04004DCA RID: 19914
	private Shader nightlightShader;
}
