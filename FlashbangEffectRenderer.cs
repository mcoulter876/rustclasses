using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D14 RID: 3348
public class FlashbangEffectRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::FlashbangEffect>
{
	// Token: 0x06005EC8 RID: 24264 RVA: 0x002188B0 File Offset: 0x00216AB0
	public override void Init()
	{
		base.Init();
		this.flashbangEffectShader = Shader.Find("Hidden/PostProcessing/FlashbangEffect");
	}

	// Token: 0x06005EC9 RID: 24265 RVA: 0x002188C8 File Offset: 0x00216AC8
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		if (!Application.isPlaying)
		{
			context.command.BlitFullscreenTriangle(context.source, context.destination, false, null);
			return;
		}
		CommandBuffer command = context.command;
		global::FlashbangEffectRenderer.CheckCreateRenderTexture(ref this.screenRT, "Flashbang", context.width, context.height, context.sourceFormat);
		command.BeginSample("FlashbangEffect");
		if (global::FlashbangEffectRenderer.needsCapture)
		{
			command.CopyTexture(context.source, this.screenRT);
			global::FlashbangEffectRenderer.needsCapture = false;
		}
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.flashbangEffectShader);
		propertySheet.properties.Clear();
		propertySheet.properties.SetFloat("_BurnIntensity", base.settings.burnIntensity.value);
		propertySheet.properties.SetFloat("_WhiteoutIntensity", base.settings.whiteoutIntensity.value);
		if (this.screenRT)
		{
			propertySheet.properties.SetTexture("_BurnOverlay", this.screenRT);
		}
		context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		command.EndSample("FlashbangEffect");
	}

	// Token: 0x06005ECA RID: 24266 RVA: 0x00218A04 File Offset: 0x00216C04
	public override void Release()
	{
		base.Release();
		global::FlashbangEffectRenderer.SafeDestroyRenderTexture(ref this.screenRT);
	}

	// Token: 0x06005ECB RID: 24267 RVA: 0x00218A18 File Offset: 0x00216C18
	private static void CheckCreateRenderTexture(ref RenderTexture rt, string name, int width, int height, RenderTextureFormat format)
	{
		if (rt == null || rt.width != width || rt.height != height)
		{
			global::FlashbangEffectRenderer.SafeDestroyRenderTexture(ref rt);
			rt = new RenderTexture(width, height, 0, format)
			{
				hideFlags = HideFlags.DontSave
			};
			rt.name = name;
			rt.wrapMode = TextureWrapMode.Clamp;
			rt.Create();
		}
	}

	// Token: 0x06005ECC RID: 24268 RVA: 0x00218A78 File Offset: 0x00216C78
	private static void SafeDestroyRenderTexture(ref RenderTexture rt)
	{
		if (rt != null)
		{
			rt.Release();
			UnityEngine.Object.DestroyImmediate(rt);
			rt = null;
		}
	}

	// Token: 0x04004D91 RID: 19857
	public static bool needsCapture;

	// Token: 0x04004D92 RID: 19858
	private Shader flashbangEffectShader;

	// Token: 0x04004D93 RID: 19859
	private RenderTexture screenRT;
}
