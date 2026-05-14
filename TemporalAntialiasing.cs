using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200155C RID: 5468
	[Preserve]
	[Serializable]
	public sealed class TemporalAntialiasing
	{
		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06007A60 RID: 31328 RVA: 0x002B430C File Offset: 0x002B250C
		// (set) Token: 0x06007A61 RID: 31329 RVA: 0x002B4314 File Offset: 0x002B2514
		public Vector2 jitter { get; private set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06007A62 RID: 31330 RVA: 0x002B4320 File Offset: 0x002B2520
		// (set) Token: 0x06007A63 RID: 31331 RVA: 0x002B4328 File Offset: 0x002B2528
		public Vector2 jitterRaw { get; private set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06007A64 RID: 31332 RVA: 0x002B4334 File Offset: 0x002B2534
		// (set) Token: 0x06007A65 RID: 31333 RVA: 0x002B433C File Offset: 0x002B253C
		public int sampleIndex { get; private set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06007A66 RID: 31334 RVA: 0x002B4348 File Offset: 0x002B2548
		// (set) Token: 0x06007A67 RID: 31335 RVA: 0x002B4350 File Offset: 0x002B2550
		public int sampleCount { get; set; }

		// Token: 0x06007A68 RID: 31336 RVA: 0x002B435C File Offset: 0x002B255C
		public bool IsSupported()
		{
			return SystemInfo.supportedRenderTargetCount >= 2 && SystemInfo.supportsMotionVectors && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
		}

		// Token: 0x06007A69 RID: 31337 RVA: 0x002B437C File Offset: 0x002B257C
		internal DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
		}

		// Token: 0x06007A6A RID: 31338 RVA: 0x002B4380 File Offset: 0x002B2580
		internal void ResetHistory()
		{
			this.m_ResetHistory = true;
		}

		// Token: 0x06007A6B RID: 31339 RVA: 0x002B438C File Offset: 0x002B258C
		private Vector2 GenerateRandomOffset()
		{
			Vector2 result = new Vector2(HaltonSeq.Get((this.sampleIndex & 1023) + 1, 2) - 0.5f, HaltonSeq.Get((this.sampleIndex & 1023) + 1, 3) - 0.5f);
			int num = this.sampleIndex + 1;
			this.sampleIndex = num;
			if (num >= this.sampleCount)
			{
				this.sampleIndex = 0;
			}
			return result;
		}

		// Token: 0x06007A6C RID: 31340 RVA: 0x002B43F4 File Offset: 0x002B25F4
		public Matrix4x4 GetJitteredProjectionMatrix(Camera camera)
		{
			this.jitter = this.GenerateRandomOffset();
			Matrix4x4 result;
			if (this.jitteredMatrixFunc != null)
			{
				result = this.jitteredMatrixFunc(camera, this.jitter);
			}
			else
			{
				result = (camera.orthographic ? RuntimeUtilities.GetJitteredOrthographicProjectionMatrix(camera, this.jitter) : RuntimeUtilities.GetJitteredPerspectiveProjectionMatrix(camera, this.jitter));
			}
			this.jitterRaw = this.jitter;
			this.jitter = new Vector2(this.jitter.x / (float)camera.pixelWidth, this.jitter.y / (float)camera.pixelHeight);
			return result;
		}

		// Token: 0x06007A6D RID: 31341 RVA: 0x002B448C File Offset: 0x002B268C
		public void ConfigureJitteredProjectionMatrix(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			camera.nonJitteredProjectionMatrix = camera.projectionMatrix;
			camera.projectionMatrix = this.GetJitteredProjectionMatrix(camera);
			camera.useJitteredProjectionMatrixForTransparentRendering = true;
		}

		// Token: 0x06007A6E RID: 31342 RVA: 0x002B44C0 File Offset: 0x002B26C0
		public void ConfigureStereoJitteredProjectionMatrices(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			this.jitter = this.GenerateRandomOffset();
			for (Camera.StereoscopicEye stereoscopicEye = Camera.StereoscopicEye.Left; stereoscopicEye <= Camera.StereoscopicEye.Right; stereoscopicEye++)
			{
				context.camera.CopyStereoDeviceProjectionMatrixToNonJittered(stereoscopicEye);
				Matrix4x4 stereoNonJitteredProjectionMatrix = context.camera.GetStereoNonJitteredProjectionMatrix(stereoscopicEye);
				Matrix4x4 matrix = RuntimeUtilities.GenerateJitteredProjectionMatrixFromOriginal(context, stereoNonJitteredProjectionMatrix, this.jitter);
				context.camera.SetStereoProjectionMatrix(stereoscopicEye, matrix);
			}
			this.jitter = new Vector2(this.jitter.x / (float)context.screenWidth, this.jitter.y / (float)context.screenHeight);
			camera.useJitteredProjectionMatrixForTransparentRendering = true;
		}

		// Token: 0x06007A6F RID: 31343 RVA: 0x002B4558 File Offset: 0x002B2758
		private void GenerateHistoryName(RenderTexture rt, int id, PostProcessRenderContext context)
		{
			rt.name = "Temporal Anti-aliasing History id #" + id.ToString();
			if (context.stereoActive)
			{
				rt.name = rt.name + " for eye " + context.xrActiveEye.ToString();
			}
		}

		// Token: 0x06007A70 RID: 31344 RVA: 0x002B45A8 File Offset: 0x002B27A8
		private RenderTexture CheckHistory(int id, PostProcessRenderContext context)
		{
			int xrActiveEye = context.xrActiveEye;
			if (this.m_HistoryTextures[xrActiveEye] == null)
			{
				this.m_HistoryTextures[xrActiveEye] = new RenderTexture[2];
			}
			RenderTexture renderTexture = this.m_HistoryTextures[xrActiveEye][id];
			if (this.m_ResetHistory || renderTexture == null || !renderTexture.IsCreated())
			{
				RenderTexture.ReleaseTemporary(renderTexture);
				renderTexture = context.GetScreenSpaceTemporaryRT(0, context.sourceFormat, RenderTextureReadWrite.Default, 0, 0);
				this.GenerateHistoryName(renderTexture, id, context);
				renderTexture.filterMode = FilterMode.Bilinear;
				this.m_HistoryTextures[xrActiveEye][id] = renderTexture;
				context.command.BlitFullscreenTriangle(context.source, renderTexture, false, null);
			}
			else if (renderTexture.width != context.width || renderTexture.height != context.height)
			{
				RenderTexture screenSpaceTemporaryRT = context.GetScreenSpaceTemporaryRT(0, context.sourceFormat, RenderTextureReadWrite.Default, 0, 0);
				this.GenerateHistoryName(screenSpaceTemporaryRT, id, context);
				screenSpaceTemporaryRT.filterMode = FilterMode.Bilinear;
				this.m_HistoryTextures[xrActiveEye][id] = screenSpaceTemporaryRT;
				context.command.BlitFullscreenTriangle(renderTexture, screenSpaceTemporaryRT, false, null);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			return this.m_HistoryTextures[xrActiveEye][id];
		}

		// Token: 0x06007A71 RID: 31345 RVA: 0x002B46C8 File Offset: 0x002B28C8
		internal void Render(PostProcessRenderContext context)
		{
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.temporalAntialiasing);
			CommandBuffer command = context.command;
			command.BeginSample("TemporalAntialiasing");
			int num = this.m_HistoryPingPong[context.xrActiveEye];
			RenderTexture value = this.CheckHistory(++num % 2, context);
			RenderTexture tex = this.CheckHistory(++num % 2, context);
			this.m_HistoryPingPong[context.xrActiveEye] = (num + 1) % 2;
			propertySheet.properties.SetVector(ShaderIDs.Jitter, this.jitter);
			propertySheet.properties.SetFloat(ShaderIDs.Sharpness, this.sharpness);
			propertySheet.properties.SetVector(ShaderIDs.FinalBlendParameters, new Vector4(this.stationaryBlending, this.motionBlending, 6000f, 0f));
			propertySheet.properties.SetTexture(ShaderIDs.HistoryTex, value);
			int pass = context.camera.orthographic ? 1 : 0;
			this.m_Mrt[0] = context.destination;
			this.m_Mrt[1] = tex;
			command.BlitFullscreenTriangle(context.source, this.m_Mrt, context.source, propertySheet, pass, false, null);
			command.EndSample("TemporalAntialiasing");
			this.m_ResetHistory = false;
		}

		// Token: 0x06007A72 RID: 31346 RVA: 0x002B4820 File Offset: 0x002B2A20
		internal void Release()
		{
			if (this.m_HistoryTextures != null)
			{
				for (int i = 0; i < this.m_HistoryTextures.Length; i++)
				{
					if (this.m_HistoryTextures[i] != null)
					{
						for (int j = 0; j < this.m_HistoryTextures[i].Length; j++)
						{
							RenderTexture.ReleaseTemporary(this.m_HistoryTextures[i][j]);
							this.m_HistoryTextures[i][j] = null;
						}
						this.m_HistoryTextures[i] = null;
					}
				}
			}
			this.sampleIndex = 0;
			this.m_HistoryPingPong[0] = 0;
			this.m_HistoryPingPong[1] = 0;
			this.ResetHistory();
		}

		// Token: 0x040074C5 RID: 29893
		[Range(0.1f, 1f)]
		[Tooltip("The diameter (in texels) inside which jitter samples are spread. Smaller values result in crisper but more aliased output, while larger values result in more stable, but blurrier, output.")]
		public float jitterSpread = 0.75f;

		// Token: 0x040074C6 RID: 29894
		[Tooltip("Controls the amount of sharpening applied to the color buffer. High values may introduce dark-border artifacts.")]
		[Range(0f, 3f)]
		public float sharpness = 0.25f;

		// Token: 0x040074C7 RID: 29895
		[Tooltip("The blend coefficient for a stationary fragment. Controls the percentage of history sample blended into the final color.")]
		[Range(0f, 0.99f)]
		public float stationaryBlending = 0.95f;

		// Token: 0x040074C8 RID: 29896
		[Tooltip("The blend coefficient for a fragment with significant motion. Controls the percentage of history sample blended into the final color.")]
		[Range(0f, 0.99f)]
		public float motionBlending = 0.85f;

		// Token: 0x040074C9 RID: 29897
		public Func<Camera, Vector2, Matrix4x4> jitteredMatrixFunc;

		// Token: 0x040074CC RID: 29900
		private readonly RenderTargetIdentifier[] m_Mrt = new RenderTargetIdentifier[2];

		// Token: 0x040074CD RID: 29901
		private bool m_ResetHistory = true;

		// Token: 0x040074D0 RID: 29904
		private const int k_NumEyes = 2;

		// Token: 0x040074D1 RID: 29905
		private const int k_NumHistoryTextures = 2;

		// Token: 0x040074D2 RID: 29906
		private readonly RenderTexture[][] m_HistoryTextures = new RenderTexture[2][];

		// Token: 0x040074D3 RID: 29907
		private readonly int[] m_HistoryPingPong = new int[2];

		// Token: 0x0200155D RID: 5469
		private enum Pass
		{
			// Token: 0x040074D5 RID: 29909
			SolverDilate,
			// Token: 0x040074D6 RID: 29910
			SolverNoDilate
		}
	}
}
