using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001576 RID: 5494
	[ExecuteAlways]
	[AddComponentMenu("Rendering/Post-process Debug", 1002)]
	public sealed class PostProcessDebug : MonoBehaviour
	{
		// Token: 0x06007AC9 RID: 31433 RVA: 0x002B5D40 File Offset: 0x002B3F40
		private void OnEnable()
		{
			this.m_CmdAfterEverything = new CommandBuffer
			{
				name = "Post-processing Debug Overlay"
			};
		}

		// Token: 0x06007ACA RID: 31434 RVA: 0x002B5D58 File Offset: 0x002B3F58
		private void OnDisable()
		{
			if (this.m_CurrentCamera != null)
			{
				this.m_CurrentCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
			}
			this.m_CurrentCamera = null;
			this.m_PreviousPostProcessLayer = null;
		}

		// Token: 0x06007ACB RID: 31435 RVA: 0x002B5D8C File Offset: 0x002B3F8C
		private void Update()
		{
			this.UpdateStates();
		}

		// Token: 0x06007ACC RID: 31436 RVA: 0x002B5D94 File Offset: 0x002B3F94
		private void Reset()
		{
			this.postProcessLayer = base.GetComponent<PostProcessLayer>();
		}

		// Token: 0x06007ACD RID: 31437 RVA: 0x002B5DA4 File Offset: 0x002B3FA4
		private void UpdateStates()
		{
			if (this.m_PreviousPostProcessLayer != this.postProcessLayer)
			{
				if (this.m_CurrentCamera != null)
				{
					this.m_CurrentCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
					this.m_CurrentCamera = null;
				}
				this.m_PreviousPostProcessLayer = this.postProcessLayer;
				if (this.postProcessLayer != null)
				{
					this.m_CurrentCamera = this.postProcessLayer.GetComponent<Camera>();
					this.m_CurrentCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
				}
			}
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled)
			{
				return;
			}
			if (this.lightMeter)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.LightMeter);
			}
			if (this.histogram)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Histogram);
			}
			if (this.waveform)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Waveform);
			}
			if (this.vectorscope)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Vectorscope);
			}
			this.postProcessLayer.debugLayer.RequestDebugOverlay(this.debugOverlay);
		}

		// Token: 0x06007ACE RID: 31438 RVA: 0x002B5EC0 File Offset: 0x002B40C0
		private void OnPostRender()
		{
			this.m_CmdAfterEverything.Clear();
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled || !this.postProcessLayer.debugLayer.debugOverlayActive)
			{
				return;
			}
			this.m_CmdAfterEverything.Blit(this.postProcessLayer.debugLayer.debugOverlayTarget, BuiltinRenderTextureType.CameraTarget);
		}

		// Token: 0x06007ACF RID: 31439 RVA: 0x002B5F28 File Offset: 0x002B4128
		private void OnGUI()
		{
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled)
			{
				return;
			}
			RenderTexture.active = null;
			Rect rect = new Rect(5f, 5f, 0f, 0f);
			PostProcessDebugLayer debugLayer = this.postProcessLayer.debugLayer;
			this.DrawMonitor(ref rect, debugLayer.lightMeter, this.lightMeter);
			this.DrawMonitor(ref rect, debugLayer.histogram, this.histogram);
			this.DrawMonitor(ref rect, debugLayer.waveform, this.waveform);
			this.DrawMonitor(ref rect, debugLayer.vectorscope, this.vectorscope);
		}

		// Token: 0x06007AD0 RID: 31440 RVA: 0x002B5FD0 File Offset: 0x002B41D0
		private void DrawMonitor(ref Rect rect, Monitor monitor, bool enabled)
		{
			if (!enabled || monitor.output == null)
			{
				return;
			}
			rect.width = (float)monitor.output.width;
			rect.height = (float)monitor.output.height;
			GUI.DrawTexture(rect, monitor.output);
			rect.x += (float)monitor.output.width + 5f;
		}

		// Token: 0x04007510 RID: 29968
		public PostProcessLayer postProcessLayer;

		// Token: 0x04007511 RID: 29969
		private PostProcessLayer m_PreviousPostProcessLayer;

		// Token: 0x04007512 RID: 29970
		public bool lightMeter;

		// Token: 0x04007513 RID: 29971
		public bool histogram;

		// Token: 0x04007514 RID: 29972
		public bool waveform;

		// Token: 0x04007515 RID: 29973
		public bool vectorscope;

		// Token: 0x04007516 RID: 29974
		public DebugOverlay debugOverlay;

		// Token: 0x04007517 RID: 29975
		private Camera m_CurrentCamera;

		// Token: 0x04007518 RID: 29976
		private CommandBuffer m_CmdAfterEverything;
	}
}
