using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001579 RID: 5497
	[Serializable]
	public sealed class PostProcessDebugLayer
	{
		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06007AD2 RID: 31442 RVA: 0x002B604C File Offset: 0x002B424C
		// (set) Token: 0x06007AD3 RID: 31443 RVA: 0x002B6054 File Offset: 0x002B4254
		public RenderTexture debugOverlayTarget { get; private set; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06007AD4 RID: 31444 RVA: 0x002B6060 File Offset: 0x002B4260
		// (set) Token: 0x06007AD5 RID: 31445 RVA: 0x002B6068 File Offset: 0x002B4268
		public bool debugOverlayActive { get; private set; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06007AD6 RID: 31446 RVA: 0x002B6074 File Offset: 0x002B4274
		// (set) Token: 0x06007AD7 RID: 31447 RVA: 0x002B607C File Offset: 0x002B427C
		public DebugOverlay debugOverlay { get; private set; }

		// Token: 0x06007AD8 RID: 31448 RVA: 0x002B6088 File Offset: 0x002B4288
		internal void OnEnable()
		{
			RuntimeUtilities.CreateIfNull<LightMeterMonitor>(ref this.lightMeter);
			RuntimeUtilities.CreateIfNull<HistogramMonitor>(ref this.histogram);
			RuntimeUtilities.CreateIfNull<WaveformMonitor>(ref this.waveform);
			RuntimeUtilities.CreateIfNull<VectorscopeMonitor>(ref this.vectorscope);
			RuntimeUtilities.CreateIfNull<PostProcessDebugLayer.OverlaySettings>(ref this.overlaySettings);
			this.m_Monitors = new Dictionary<MonitorType, Monitor>
			{
				{
					MonitorType.LightMeter,
					this.lightMeter
				},
				{
					MonitorType.Histogram,
					this.histogram
				},
				{
					MonitorType.Waveform,
					this.waveform
				},
				{
					MonitorType.Vectorscope,
					this.vectorscope
				}
			};
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.OnEnable();
			}
		}

		// Token: 0x06007AD9 RID: 31449 RVA: 0x002B6158 File Offset: 0x002B4358
		internal void OnDisable()
		{
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.OnDisable();
			}
			this.DestroyDebugOverlayTarget();
		}

		// Token: 0x06007ADA RID: 31450 RVA: 0x002B61B8 File Offset: 0x002B43B8
		private void DestroyDebugOverlayTarget()
		{
			RuntimeUtilities.Destroy(this.debugOverlayTarget);
			this.debugOverlayTarget = null;
		}

		// Token: 0x06007ADB RID: 31451 RVA: 0x002B61CC File Offset: 0x002B43CC
		public void RequestMonitorPass(MonitorType monitor)
		{
			this.m_Monitors[monitor].requested = true;
		}

		// Token: 0x06007ADC RID: 31452 RVA: 0x002B61E0 File Offset: 0x002B43E0
		public void RequestDebugOverlay(DebugOverlay mode)
		{
			this.debugOverlay = mode;
		}

		// Token: 0x06007ADD RID: 31453 RVA: 0x002B61EC File Offset: 0x002B43EC
		internal void SetFrameSize(int width, int height)
		{
			this.frameWidth = width;
			this.frameHeight = height;
			this.debugOverlayActive = false;
		}

		// Token: 0x06007ADE RID: 31454 RVA: 0x002B6204 File Offset: 0x002B4404
		public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass)
		{
			if (this.debugOverlayTarget == null || !this.debugOverlayTarget.IsCreated() || this.debugOverlayTarget.width != this.frameWidth || this.debugOverlayTarget.height != this.frameHeight)
			{
				RuntimeUtilities.Destroy(this.debugOverlayTarget);
				this.debugOverlayTarget = new RenderTexture(this.frameWidth, this.frameHeight, 0, RenderTextureFormat.ARGB32)
				{
					name = "Debug Overlay Target",
					anisoLevel = 1,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.HideAndDontSave
				};
				this.debugOverlayTarget.Create();
			}
			cmd.BlitFullscreenTriangle(source, this.debugOverlayTarget, sheet, pass, false, null);
			this.debugOverlayActive = true;
		}

		// Token: 0x06007ADF RID: 31455 RVA: 0x002B62D0 File Offset: 0x002B44D0
		internal DepthTextureMode GetCameraFlags()
		{
			if (this.debugOverlay == DebugOverlay.Depth)
			{
				return DepthTextureMode.Depth;
			}
			if (this.debugOverlay == DebugOverlay.Normals)
			{
				return DepthTextureMode.DepthNormals;
			}
			if (this.debugOverlay == DebugOverlay.MotionVectors)
			{
				return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
			}
			return DepthTextureMode.None;
		}

		// Token: 0x06007AE0 RID: 31456 RVA: 0x002B62F4 File Offset: 0x002B44F4
		internal void RenderMonitors(PostProcessRenderContext context)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				bool flag3 = keyValuePair.Value.IsRequestedAndSupported(context);
				flag = (flag || flag3);
				flag2 |= (flag3 && keyValuePair.Value.NeedsHalfRes());
			}
			if (!flag)
			{
				return;
			}
			CommandBuffer command = context.command;
			command.BeginSample("Monitors");
			if (flag2)
			{
				command.GetTemporaryRT(ShaderIDs.HalfResFinalCopy, context.width / 2, context.height / 2, 0, FilterMode.Bilinear, context.sourceFormat);
				command.Blit(context.destination, ShaderIDs.HalfResFinalCopy);
			}
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair2 in this.m_Monitors)
			{
				Monitor value = keyValuePair2.Value;
				if (value.requested)
				{
					value.Render(context);
				}
			}
			if (flag2)
			{
				command.ReleaseTemporaryRT(ShaderIDs.HalfResFinalCopy);
			}
			command.EndSample("Monitors");
		}

		// Token: 0x06007AE1 RID: 31457 RVA: 0x002B6430 File Offset: 0x002B4630
		internal void RenderSpecialOverlays(PostProcessRenderContext context)
		{
			if (this.debugOverlay == DebugOverlay.Depth)
			{
				PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4(this.overlaySettings.linearDepth ? 1f : 0f, 0f, 0f, 0f));
				this.PushDebugOverlay(context.command, BuiltinRenderTextureType.None, propertySheet, 0);
				return;
			}
			if (this.debugOverlay == DebugOverlay.Normals)
			{
				PropertySheet propertySheet2 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet2.ClearKeywords();
				if (context.camera.actualRenderingPath == RenderingPath.DeferredLighting)
				{
					propertySheet2.EnableKeyword("SOURCE_GBUFFER");
				}
				this.PushDebugOverlay(context.command, BuiltinRenderTextureType.None, propertySheet2, 1);
				return;
			}
			if (this.debugOverlay == DebugOverlay.MotionVectors)
			{
				PropertySheet propertySheet3 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet3.properties.SetVector(ShaderIDs.Params, new Vector4(this.overlaySettings.motionColorIntensity, (float)this.overlaySettings.motionGridSize, 0f, 0f));
				this.PushDebugOverlay(context.command, context.source, propertySheet3, 2);
				return;
			}
			if (this.debugOverlay == DebugOverlay.NANTracker)
			{
				PropertySheet sheet = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				this.PushDebugOverlay(context.command, context.source, sheet, 3);
				return;
			}
			if (this.debugOverlay == DebugOverlay.ColorBlindnessSimulation)
			{
				PropertySheet propertySheet4 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet4.properties.SetVector(ShaderIDs.Params, new Vector4(this.overlaySettings.colorBlindnessStrength, 0f, 0f, 0f));
				this.PushDebugOverlay(context.command, context.source, propertySheet4, (int)(4 + this.overlaySettings.colorBlindnessType));
			}
		}

		// Token: 0x06007AE2 RID: 31458 RVA: 0x002B6630 File Offset: 0x002B4830
		internal void EndFrame()
		{
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.requested = false;
			}
			if (!this.debugOverlayActive)
			{
				this.DestroyDebugOverlayTarget();
			}
			this.debugOverlay = DebugOverlay.None;
		}

		// Token: 0x04007529 RID: 29993
		public LightMeterMonitor lightMeter;

		// Token: 0x0400752A RID: 29994
		public HistogramMonitor histogram;

		// Token: 0x0400752B RID: 29995
		public WaveformMonitor waveform;

		// Token: 0x0400752C RID: 29996
		public VectorscopeMonitor vectorscope;

		// Token: 0x0400752D RID: 29997
		private Dictionary<MonitorType, Monitor> m_Monitors;

		// Token: 0x0400752E RID: 29998
		private int frameWidth;

		// Token: 0x0400752F RID: 29999
		private int frameHeight;

		// Token: 0x04007533 RID: 30003
		public PostProcessDebugLayer.OverlaySettings overlaySettings;

		// Token: 0x0200157A RID: 5498
		[Serializable]
		public class OverlaySettings
		{
			// Token: 0x04007534 RID: 30004
			public bool linearDepth;

			// Token: 0x04007535 RID: 30005
			[Range(0f, 16f)]
			public float motionColorIntensity = 4f;

			// Token: 0x04007536 RID: 30006
			[Range(4f, 128f)]
			public int motionGridSize = 64;

			// Token: 0x04007537 RID: 30007
			public ColorBlindnessType colorBlindnessType;

			// Token: 0x04007538 RID: 30008
			[Range(0f, 1f)]
			public float colorBlindnessStrength = 1f;
		}
	}
}
