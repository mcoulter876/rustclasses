using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D35 RID: 3381
public class WiggleRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::Wiggle>
{
	// Token: 0x06005F12 RID: 24338 RVA: 0x0021A934 File Offset: 0x00218B34
	public override void Init()
	{
		base.Init();
		this.wiggleShader = Shader.Find("Hidden/PostProcessing/Wiggle");
	}

	// Token: 0x06005F13 RID: 24339 RVA: 0x0021A94C File Offset: 0x00218B4C
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("Wiggle");
		this.timer += base.settings.speed.value * Time.deltaTime;
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.wiggleShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetFloat(this.timerProperty, this.timer);
		propertySheet.properties.SetFloat(this.scaleProperty, base.settings.scale.value);
		context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("Wiggle");
	}

	// Token: 0x04004E09 RID: 19977
	private int timerProperty = Shader.PropertyToID("_timer");

	// Token: 0x04004E0A RID: 19978
	private int scaleProperty = Shader.PropertyToID("_scale");

	// Token: 0x04004E0B RID: 19979
	private Shader wiggleShader;

	// Token: 0x04004E0C RID: 19980
	private float timer;
}
