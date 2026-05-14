using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D2A RID: 3370
public sealed class RustTemporalAntialiasingRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::RustTemporalAntialiasing>
{
	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06005EFA RID: 24314 RVA: 0x0021A248 File Offset: 0x00218448
	// (set) Token: 0x06005EFB RID: 24315 RVA: 0x0021A250 File Offset: 0x00218450
	public static global::RustTemporalAntialiasingRenderer Instance { get; private set; }

	// Token: 0x06005EFC RID: 24316 RVA: 0x0021A258 File Offset: 0x00218458
	public override void Init()
	{
		if (global::RustTemporalAntialiasingRenderer.Instance == null)
		{
			global::RustTemporalAntialiasingRenderer.Instance = this;
		}
		this.postProcessShader = Shader.Find("Hidden/PostProcessing/RustTemporalAntialiasing");
		if (this.postProcessShader == null)
		{
			Debug.LogError("Failed to initialize RustTemporalAntialiasing as the shader couldn't be found!");
		}
	}

	// Token: 0x06005EFD RID: 24317 RVA: 0x0021A294 File Offset: 0x00218494
	private bool IsValid()
	{
		return this.postProcessShader != null;
	}

	// Token: 0x06005EFE RID: 24318 RVA: 0x0021A2A4 File Offset: 0x002184A4
	private RenderTexture ConvertTextureToMatchCamera(RenderTexture texture, UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		if (texture == null || texture.width != context.width || texture.height != context.height)
		{
			if (texture != null)
			{
				texture.Release();
			}
			texture = new RenderTexture(context.width, context.height, 0, context.sourceFormat);
		}
		return texture;
	}

	// Token: 0x06005EFF RID: 24319 RVA: 0x0021A2FC File Offset: 0x002184FC
	private void RecreateRenderTexturesIfNeeded(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		for (int i = 0; i < this.historyTextures.Length; i++)
		{
			this.historyTextures[i] = this.ConvertTextureToMatchCamera(this.historyTextures[i], context);
		}
	}

	// Token: 0x06005F00 RID: 24320 RVA: 0x0021A334 File Offset: 0x00218534
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		if (!this.IsValid())
		{
			context.command.BlitFullscreenTriangle(context.source, context.destination, false, null);
			return;
		}
		context.camera.depthTextureMode |= (DepthTextureMode.Depth | DepthTextureMode.MotionVectors);
		this.JitterSettings.ConfigureCameraJitter(context);
		this.RecreateRenderTexturesIfNeeded(context);
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.postProcessShader);
		CommandBuffer command = context.command;
		RenderTexture[] array = this.historyTextures;
		int num = this.pingPongValue;
		this.pingPongValue = num + 1;
		RenderTexture tex = array[num % 2];
		RenderTexture[] array2 = this.historyTextures;
		num = this.pingPongValue;
		this.pingPongValue = num + 1;
		RenderTexture tex2 = array2[num % 2];
		this.pingPongValue++;
		this.multipleRenderTargets[0] = context.destination;
		this.multipleRenderTargets[1] = tex;
		command.BeginSample("RustTemporalAntiAliasing");
		command.SetGlobalVector(global::RustTemporalAntialiasingRenderer.jitterTexelOffsetId, this.JitterSettings.TexelOffset);
		command.SetGlobalTexture(global::RustTemporalAntialiasingRenderer.historyTextureId, tex2);
		command.BlitFullscreenTriangle(context.source, this.multipleRenderTargets, BuiltinRenderTextureType.None, propertySheet, 0, false, null);
		command.EndSample("RustTemporalAntiAliasing");
	}

	// Token: 0x06005F01 RID: 24321 RVA: 0x0021A47C File Offset: 0x0021867C
	public override void Release()
	{
		for (int i = 0; i < this.historyTextures.Length; i++)
		{
			RenderTexture renderTexture = this.historyTextures[i];
			if (renderTexture != null)
			{
				renderTexture.Release();
			}
			this.historyTextures[i] = null;
		}
	}

	// Token: 0x04004DDF RID: 19935
	private const string BUFFER_NAME = "RustTemporalAntiAliasing";

	// Token: 0x04004DE0 RID: 19936
	private static readonly int historyTextureId = Shader.PropertyToID("_HistoryTex");

	// Token: 0x04004DE1 RID: 19937
	private static readonly int jitterTexelOffsetId = Shader.PropertyToID("_JitterTexelOffset");

	// Token: 0x04004DE2 RID: 19938
	public readonly global::Jitter JitterSettings = new global::Jitter();

	// Token: 0x04004DE3 RID: 19939
	private RenderTexture[] historyTextures = new RenderTexture[2];

	// Token: 0x04004DE4 RID: 19940
	private readonly RenderTargetIdentifier[] multipleRenderTargets = new RenderTargetIdentifier[2];

	// Token: 0x04004DE5 RID: 19941
	private int pingPongValue;

	// Token: 0x04004DE6 RID: 19942
	private Shader postProcessShader;
}
