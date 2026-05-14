using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D27 RID: 3367
public class RadialBlurRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::RadialBlur>
{
	// Token: 0x06005EEB RID: 24299 RVA: 0x00219C9C File Offset: 0x00217E9C
	public override void Init()
	{
		base.Init();
		this.shader = Shader.Find("Hidden/PostProcessing/RadialBlur");
	}

	// Token: 0x06005EEC RID: 24300 RVA: 0x00219CB4 File Offset: 0x00217EB4
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("RadialBlur");
		if (Mathf.Approximately(base.settings.start, 1f) && Mathf.Approximately(base.settings.amount, 0f))
		{
			command.BlitFullscreenTriangle(context.source, context.destination, false, null);
		}
		else
		{
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.shader);
			propertySheet.properties.SetVector(this.paramsID, new Vector4(base.settings.center.value.x, base.settings.center.value.y, base.settings.start, base.settings.amount));
			int width = context.width >> base.settings.downsample;
			int height = context.height >> base.settings.downsample;
			int num = base.settings.iterations / 2;
			int num2 = base.settings.iterations % 2;
			command.GetTemporaryRT(this.rt1ID, width, height, 0, FilterMode.Bilinear, context.sourceFormat, RenderTextureReadWrite.Default);
			command.GetTemporaryRT(this.rt2ID, width, height, 0, FilterMode.Bilinear, context.sourceFormat, RenderTextureReadWrite.Default);
			command.BlitFullscreenTriangle(context.source, this.rt1ID, propertySheet, 0, false, null);
			if (base.settings.iterations > 1)
			{
				for (int i = 0; i < num; i++)
				{
					command.BlitFullscreenTriangle(this.rt1ID, this.rt2ID, propertySheet, 1, false, null);
					if (i == num - 1 && num2 == 0)
					{
						command.BlitFullscreenTriangle(this.rt2ID, context.destination, propertySheet, 1, false, null);
					}
					else
					{
						command.BlitFullscreenTriangle(this.rt2ID, this.rt1ID, propertySheet, 1, false, null);
					}
				}
			}
			if (num2 > 0)
			{
				command.BlitFullscreenTriangle(this.rt1ID, context.destination, propertySheet, 1, false, null);
			}
			command.ReleaseTemporaryRT(this.rt1ID);
			command.ReleaseTemporaryRT(this.rt2ID);
		}
		command.EndSample("RadialBlur");
	}

	// Token: 0x04004DD5 RID: 19925
	private Shader shader;

	// Token: 0x04004DD6 RID: 19926
	private int rt1ID = Shader.PropertyToID("_BlurRT1");

	// Token: 0x04004DD7 RID: 19927
	private int rt2ID = Shader.PropertyToID("_BlurRT2");

	// Token: 0x04004DD8 RID: 19928
	private int paramsID = Shader.PropertyToID("_Params");
}
