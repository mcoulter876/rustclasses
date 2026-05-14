using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001585 RID: 5509
	public sealed class PostProcessResources : ScriptableObject
	{
		// Token: 0x04007552 RID: 30034
		public Texture2D[] blueNoise64;

		// Token: 0x04007553 RID: 30035
		public Texture2D[] blueNoise256;

		// Token: 0x04007554 RID: 30036
		public PostProcessResources.SMAALuts smaaLuts;

		// Token: 0x04007555 RID: 30037
		public PostProcessResources.Shaders shaders;

		// Token: 0x04007556 RID: 30038
		public PostProcessResources.ComputeShaders computeShaders;

		// Token: 0x02001586 RID: 5510
		[Serializable]
		public sealed class Shaders
		{
			// Token: 0x06007B22 RID: 31522 RVA: 0x002B75C0 File Offset: 0x002B57C0
			public PostProcessResources.Shaders Clone()
			{
				return (PostProcessResources.Shaders)base.MemberwiseClone();
			}

			// Token: 0x04007557 RID: 30039
			public Shader bloom;

			// Token: 0x04007558 RID: 30040
			public Shader copy;

			// Token: 0x04007559 RID: 30041
			public Shader copyStd;

			// Token: 0x0400755A RID: 30042
			public Shader copyStdFromTexArray;

			// Token: 0x0400755B RID: 30043
			public Shader copyStdFromDoubleWide;

			// Token: 0x0400755C RID: 30044
			public Shader discardAlpha;

			// Token: 0x0400755D RID: 30045
			public Shader depthOfField;

			// Token: 0x0400755E RID: 30046
			public Shader finalPass;

			// Token: 0x0400755F RID: 30047
			public Shader grainBaker;

			// Token: 0x04007560 RID: 30048
			public Shader motionBlur;

			// Token: 0x04007561 RID: 30049
			public Shader temporalAntialiasing;

			// Token: 0x04007562 RID: 30050
			public Shader subpixelMorphologicalAntialiasing;

			// Token: 0x04007563 RID: 30051
			public Shader texture2dLerp;

			// Token: 0x04007564 RID: 30052
			public Shader uber;

			// Token: 0x04007565 RID: 30053
			public Shader lut2DBaker;

			// Token: 0x04007566 RID: 30054
			public Shader lightMeter;

			// Token: 0x04007567 RID: 30055
			public Shader gammaHistogram;

			// Token: 0x04007568 RID: 30056
			public Shader waveform;

			// Token: 0x04007569 RID: 30057
			public Shader vectorscope;

			// Token: 0x0400756A RID: 30058
			public Shader debugOverlays;

			// Token: 0x0400756B RID: 30059
			public Shader deferredFog;

			// Token: 0x0400756C RID: 30060
			public Shader scalableAO;

			// Token: 0x0400756D RID: 30061
			public Shader multiScaleAO;

			// Token: 0x0400756E RID: 30062
			public Shader screenSpaceReflections;
		}

		// Token: 0x02001587 RID: 5511
		[Serializable]
		public sealed class ComputeShaders
		{
			// Token: 0x06007B24 RID: 31524 RVA: 0x002B75D8 File Offset: 0x002B57D8
			public PostProcessResources.ComputeShaders Clone()
			{
				return (PostProcessResources.ComputeShaders)base.MemberwiseClone();
			}

			// Token: 0x0400756F RID: 30063
			public ComputeShader autoExposure;

			// Token: 0x04007570 RID: 30064
			public ComputeShader exposureHistogram;

			// Token: 0x04007571 RID: 30065
			public ComputeShader lut3DBaker;

			// Token: 0x04007572 RID: 30066
			public ComputeShader texture3dLerp;

			// Token: 0x04007573 RID: 30067
			public ComputeShader gammaHistogram;

			// Token: 0x04007574 RID: 30068
			public ComputeShader waveform;

			// Token: 0x04007575 RID: 30069
			public ComputeShader vectorscope;

			// Token: 0x04007576 RID: 30070
			public ComputeShader multiScaleAODownsample1;

			// Token: 0x04007577 RID: 30071
			public ComputeShader multiScaleAODownsample2;

			// Token: 0x04007578 RID: 30072
			public ComputeShader multiScaleAORender;

			// Token: 0x04007579 RID: 30073
			public ComputeShader multiScaleAOUpsample;

			// Token: 0x0400757A RID: 30074
			public ComputeShader gaussianDownsample;
		}

		// Token: 0x02001588 RID: 5512
		[Serializable]
		public sealed class SMAALuts
		{
			// Token: 0x0400757B RID: 30075
			public Texture2D area;

			// Token: 0x0400757C RID: 30076
			public Texture2D search;
		}
	}
}
