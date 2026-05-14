using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001529 RID: 5417
	[Preserve]
	internal sealed class AmbientOcclusionRenderer : PostProcessEffectRenderer<AmbientOcclusion>
	{
		// Token: 0x060079E8 RID: 31208 RVA: 0x002AE56C File Offset: 0x002AC76C
		public override void Init()
		{
			if (this.m_Methods == null)
			{
				this.m_Methods = new IAmbientOcclusionMethod[]
				{
					new ScalableAO(base.settings),
					new MultiScaleVO(base.settings)
				};
			}
		}

		// Token: 0x060079E9 RID: 31209 RVA: 0x002AE5A0 File Offset: 0x002AC7A0
		public bool IsAmbientOnly(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			return base.settings.ambientOnly.value && camera.actualRenderingPath == RenderingPath.DeferredShading && camera.allowHDR;
		}

		// Token: 0x060079EA RID: 31210 RVA: 0x002AE5D8 File Offset: 0x002AC7D8
		public IAmbientOcclusionMethod Get()
		{
			return this.m_Methods[(int)base.settings.mode.value];
		}

		// Token: 0x060079EB RID: 31211 RVA: 0x002AE5F4 File Offset: 0x002AC7F4
		public override DepthTextureMode GetCameraFlags()
		{
			return this.Get().GetCameraFlags();
		}

		// Token: 0x060079EC RID: 31212 RVA: 0x002AE604 File Offset: 0x002AC804
		public override void Release()
		{
			IAmbientOcclusionMethod[] methods = this.m_Methods;
			for (int i = 0; i < methods.Length; i++)
			{
				methods[i].Release();
			}
		}

		// Token: 0x060079ED RID: 31213 RVA: 0x002AE630 File Offset: 0x002AC830
		public ScalableAO GetScalableAO()
		{
			return (ScalableAO)this.m_Methods[0];
		}

		// Token: 0x060079EE RID: 31214 RVA: 0x002AE640 File Offset: 0x002AC840
		public MultiScaleVO GetMultiScaleVO()
		{
			return (MultiScaleVO)this.m_Methods[1];
		}

		// Token: 0x060079EF RID: 31215 RVA: 0x002AE650 File Offset: 0x002AC850
		public override void Render(PostProcessRenderContext context)
		{
		}

		// Token: 0x040073D6 RID: 29654
		private IAmbientOcclusionMethod[] m_Methods;
	}
}
