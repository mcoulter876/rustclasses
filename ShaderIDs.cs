using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001597 RID: 5527
	internal static class ShaderIDs
	{
		// Token: 0x040075C4 RID: 30148
		internal static readonly int MainTex = Shader.PropertyToID("_MainTex");

		// Token: 0x040075C5 RID: 30149
		internal static readonly int Jitter = Shader.PropertyToID("_Jitter");

		// Token: 0x040075C6 RID: 30150
		internal static readonly int Sharpness = Shader.PropertyToID("_Sharpness");

		// Token: 0x040075C7 RID: 30151
		internal static readonly int FinalBlendParameters = Shader.PropertyToID("_FinalBlendParameters");

		// Token: 0x040075C8 RID: 30152
		internal static readonly int HistoryTex = Shader.PropertyToID("_HistoryTex");

		// Token: 0x040075C9 RID: 30153
		internal static readonly int SMAA_Flip = Shader.PropertyToID("_SMAA_Flip");

		// Token: 0x040075CA RID: 30154
		internal static readonly int SMAA_Flop = Shader.PropertyToID("_SMAA_Flop");

		// Token: 0x040075CB RID: 30155
		internal static readonly int AOParams = Shader.PropertyToID("_AOParams");

		// Token: 0x040075CC RID: 30156
		internal static readonly int AOColor = Shader.PropertyToID("_AOColor");

		// Token: 0x040075CD RID: 30157
		internal static readonly int OcclusionTexture1 = Shader.PropertyToID("_OcclusionTexture1");

		// Token: 0x040075CE RID: 30158
		internal static readonly int OcclusionTexture2 = Shader.PropertyToID("_OcclusionTexture2");

		// Token: 0x040075CF RID: 30159
		internal static readonly int SAOcclusionTexture = Shader.PropertyToID("_SAOcclusionTexture");

		// Token: 0x040075D0 RID: 30160
		internal static readonly int MSVOcclusionTexture = Shader.PropertyToID("_MSVOcclusionTexture");

		// Token: 0x040075D1 RID: 30161
		internal static readonly int DepthCopy = Shader.PropertyToID("DepthCopy");

		// Token: 0x040075D2 RID: 30162
		internal static readonly int LinearDepth = Shader.PropertyToID("LinearDepth");

		// Token: 0x040075D3 RID: 30163
		internal static readonly int LowDepth1 = Shader.PropertyToID("LowDepth1");

		// Token: 0x040075D4 RID: 30164
		internal static readonly int LowDepth2 = Shader.PropertyToID("LowDepth2");

		// Token: 0x040075D5 RID: 30165
		internal static readonly int LowDepth3 = Shader.PropertyToID("LowDepth3");

		// Token: 0x040075D6 RID: 30166
		internal static readonly int LowDepth4 = Shader.PropertyToID("LowDepth4");

		// Token: 0x040075D7 RID: 30167
		internal static readonly int TiledDepth1 = Shader.PropertyToID("TiledDepth1");

		// Token: 0x040075D8 RID: 30168
		internal static readonly int TiledDepth2 = Shader.PropertyToID("TiledDepth2");

		// Token: 0x040075D9 RID: 30169
		internal static readonly int TiledDepth3 = Shader.PropertyToID("TiledDepth3");

		// Token: 0x040075DA RID: 30170
		internal static readonly int TiledDepth4 = Shader.PropertyToID("TiledDepth4");

		// Token: 0x040075DB RID: 30171
		internal static readonly int Occlusion1 = Shader.PropertyToID("Occlusion1");

		// Token: 0x040075DC RID: 30172
		internal static readonly int Occlusion2 = Shader.PropertyToID("Occlusion2");

		// Token: 0x040075DD RID: 30173
		internal static readonly int Occlusion3 = Shader.PropertyToID("Occlusion3");

		// Token: 0x040075DE RID: 30174
		internal static readonly int Occlusion4 = Shader.PropertyToID("Occlusion4");

		// Token: 0x040075DF RID: 30175
		internal static readonly int Combined1 = Shader.PropertyToID("Combined1");

		// Token: 0x040075E0 RID: 30176
		internal static readonly int Combined2 = Shader.PropertyToID("Combined2");

		// Token: 0x040075E1 RID: 30177
		internal static readonly int Combined3 = Shader.PropertyToID("Combined3");

		// Token: 0x040075E2 RID: 30178
		internal static readonly int SSRResolveTemp = Shader.PropertyToID("_SSRResolveTemp");

		// Token: 0x040075E3 RID: 30179
		internal static readonly int Noise = Shader.PropertyToID("_Noise");

		// Token: 0x040075E4 RID: 30180
		internal static readonly int Test = Shader.PropertyToID("_Test");

		// Token: 0x040075E5 RID: 30181
		internal static readonly int Resolve = Shader.PropertyToID("_Resolve");

		// Token: 0x040075E6 RID: 30182
		internal static readonly int History = Shader.PropertyToID("_History");

		// Token: 0x040075E7 RID: 30183
		internal static readonly int ViewMatrix = Shader.PropertyToID("_ViewMatrix");

		// Token: 0x040075E8 RID: 30184
		internal static readonly int InverseViewMatrix = Shader.PropertyToID("_InverseViewMatrix");

		// Token: 0x040075E9 RID: 30185
		internal static readonly int InverseProjectionMatrix = Shader.PropertyToID("_InverseProjectionMatrix");

		// Token: 0x040075EA RID: 30186
		internal static readonly int ScreenSpaceProjectionMatrix = Shader.PropertyToID("_ScreenSpaceProjectionMatrix");

		// Token: 0x040075EB RID: 30187
		internal static readonly int Params2 = Shader.PropertyToID("_Params2");

		// Token: 0x040075EC RID: 30188
		internal static readonly int FogColor = Shader.PropertyToID("_FogColor");

		// Token: 0x040075ED RID: 30189
		internal static readonly int FogParams = Shader.PropertyToID("_FogParams");

		// Token: 0x040075EE RID: 30190
		internal static readonly int VelocityScale = Shader.PropertyToID("_VelocityScale");

		// Token: 0x040075EF RID: 30191
		internal static readonly int MaxBlurRadius = Shader.PropertyToID("_MaxBlurRadius");

		// Token: 0x040075F0 RID: 30192
		internal static readonly int RcpMaxBlurRadius = Shader.PropertyToID("_RcpMaxBlurRadius");

		// Token: 0x040075F1 RID: 30193
		internal static readonly int VelocityTex = Shader.PropertyToID("_VelocityTex");

		// Token: 0x040075F2 RID: 30194
		internal static readonly int Tile2RT = Shader.PropertyToID("_Tile2RT");

		// Token: 0x040075F3 RID: 30195
		internal static readonly int Tile4RT = Shader.PropertyToID("_Tile4RT");

		// Token: 0x040075F4 RID: 30196
		internal static readonly int Tile8RT = Shader.PropertyToID("_Tile8RT");

		// Token: 0x040075F5 RID: 30197
		internal static readonly int TileMaxOffs = Shader.PropertyToID("_TileMaxOffs");

		// Token: 0x040075F6 RID: 30198
		internal static readonly int TileMaxLoop = Shader.PropertyToID("_TileMaxLoop");

		// Token: 0x040075F7 RID: 30199
		internal static readonly int TileVRT = Shader.PropertyToID("_TileVRT");

		// Token: 0x040075F8 RID: 30200
		internal static readonly int NeighborMaxTex = Shader.PropertyToID("_NeighborMaxTex");

		// Token: 0x040075F9 RID: 30201
		internal static readonly int LoopCount = Shader.PropertyToID("_LoopCount");

		// Token: 0x040075FA RID: 30202
		internal static readonly int DepthOfFieldTemp = Shader.PropertyToID("_DepthOfFieldTemp");

		// Token: 0x040075FB RID: 30203
		internal static readonly int DepthOfFieldTex = Shader.PropertyToID("_DepthOfFieldTex");

		// Token: 0x040075FC RID: 30204
		internal static readonly int Distance = Shader.PropertyToID("_Distance");

		// Token: 0x040075FD RID: 30205
		internal static readonly int LensCoeff = Shader.PropertyToID("_LensCoeff");

		// Token: 0x040075FE RID: 30206
		internal static readonly int MaxCoC = Shader.PropertyToID("_MaxCoC");

		// Token: 0x040075FF RID: 30207
		internal static readonly int RcpMaxCoC = Shader.PropertyToID("_RcpMaxCoC");

		// Token: 0x04007600 RID: 30208
		internal static readonly int RcpAspect = Shader.PropertyToID("_RcpAspect");

		// Token: 0x04007601 RID: 30209
		internal static readonly int CoCTex = Shader.PropertyToID("_CoCTex");

		// Token: 0x04007602 RID: 30210
		internal static readonly int TaaParams = Shader.PropertyToID("_TaaParams");

		// Token: 0x04007603 RID: 30211
		internal static readonly int AutoExposureTex = Shader.PropertyToID("_AutoExposureTex");

		// Token: 0x04007604 RID: 30212
		internal static readonly int HistogramBuffer = Shader.PropertyToID("_HistogramBuffer");

		// Token: 0x04007605 RID: 30213
		internal static readonly int Params = Shader.PropertyToID("_Params");

		// Token: 0x04007606 RID: 30214
		internal static readonly int ScaleOffsetRes = Shader.PropertyToID("_ScaleOffsetRes");

		// Token: 0x04007607 RID: 30215
		internal static readonly int BloomTex = Shader.PropertyToID("_BloomTex");

		// Token: 0x04007608 RID: 30216
		internal static readonly int SampleScale = Shader.PropertyToID("_SampleScale");

		// Token: 0x04007609 RID: 30217
		internal static readonly int Threshold = Shader.PropertyToID("_Threshold");

		// Token: 0x0400760A RID: 30218
		internal static readonly int ColorIntensity = Shader.PropertyToID("_ColorIntensity");

		// Token: 0x0400760B RID: 30219
		internal static readonly int Bloom_DirtTex = Shader.PropertyToID("_Bloom_DirtTex");

		// Token: 0x0400760C RID: 30220
		internal static readonly int Bloom_Settings = Shader.PropertyToID("_Bloom_Settings");

		// Token: 0x0400760D RID: 30221
		internal static readonly int Bloom_Color = Shader.PropertyToID("_Bloom_Color");

		// Token: 0x0400760E RID: 30222
		internal static readonly int Bloom_DirtTileOffset = Shader.PropertyToID("_Bloom_DirtTileOffset");

		// Token: 0x0400760F RID: 30223
		internal static readonly int ChromaticAberration_Amount = Shader.PropertyToID("_ChromaticAberration_Amount");

		// Token: 0x04007610 RID: 30224
		internal static readonly int ChromaticAberration_SpectralLut = Shader.PropertyToID("_ChromaticAberration_SpectralLut");

		// Token: 0x04007611 RID: 30225
		internal static readonly int Distortion_CenterScale = Shader.PropertyToID("_Distortion_CenterScale");

		// Token: 0x04007612 RID: 30226
		internal static readonly int Distortion_Amount = Shader.PropertyToID("_Distortion_Amount");

		// Token: 0x04007613 RID: 30227
		internal static readonly int Lut2D = Shader.PropertyToID("_Lut2D");

		// Token: 0x04007614 RID: 30228
		internal static readonly int Lut3D = Shader.PropertyToID("_Lut3D");

		// Token: 0x04007615 RID: 30229
		internal static readonly int Lut3D_Params = Shader.PropertyToID("_Lut3D_Params");

		// Token: 0x04007616 RID: 30230
		internal static readonly int Lut2D_Params = Shader.PropertyToID("_Lut2D_Params");

		// Token: 0x04007617 RID: 30231
		internal static readonly int UserLut2D_Params = Shader.PropertyToID("_UserLut2D_Params");

		// Token: 0x04007618 RID: 30232
		internal static readonly int PostExposure = Shader.PropertyToID("_PostExposure");

		// Token: 0x04007619 RID: 30233
		internal static readonly int ColorBalance = Shader.PropertyToID("_ColorBalance");

		// Token: 0x0400761A RID: 30234
		internal static readonly int ColorFilter = Shader.PropertyToID("_ColorFilter");

		// Token: 0x0400761B RID: 30235
		internal static readonly int HueSatCon = Shader.PropertyToID("_HueSatCon");

		// Token: 0x0400761C RID: 30236
		internal static readonly int Brightness = Shader.PropertyToID("_Brightness");

		// Token: 0x0400761D RID: 30237
		internal static readonly int ChannelMixerRed = Shader.PropertyToID("_ChannelMixerRed");

		// Token: 0x0400761E RID: 30238
		internal static readonly int ChannelMixerGreen = Shader.PropertyToID("_ChannelMixerGreen");

		// Token: 0x0400761F RID: 30239
		internal static readonly int ChannelMixerBlue = Shader.PropertyToID("_ChannelMixerBlue");

		// Token: 0x04007620 RID: 30240
		internal static readonly int Lift = Shader.PropertyToID("_Lift");

		// Token: 0x04007621 RID: 30241
		internal static readonly int InvGamma = Shader.PropertyToID("_InvGamma");

		// Token: 0x04007622 RID: 30242
		internal static readonly int Gain = Shader.PropertyToID("_Gain");

		// Token: 0x04007623 RID: 30243
		internal static readonly int Curves = Shader.PropertyToID("_Curves");

		// Token: 0x04007624 RID: 30244
		internal static readonly int CustomToneCurve = Shader.PropertyToID("_CustomToneCurve");

		// Token: 0x04007625 RID: 30245
		internal static readonly int ToeSegmentA = Shader.PropertyToID("_ToeSegmentA");

		// Token: 0x04007626 RID: 30246
		internal static readonly int ToeSegmentB = Shader.PropertyToID("_ToeSegmentB");

		// Token: 0x04007627 RID: 30247
		internal static readonly int MidSegmentA = Shader.PropertyToID("_MidSegmentA");

		// Token: 0x04007628 RID: 30248
		internal static readonly int MidSegmentB = Shader.PropertyToID("_MidSegmentB");

		// Token: 0x04007629 RID: 30249
		internal static readonly int ShoSegmentA = Shader.PropertyToID("_ShoSegmentA");

		// Token: 0x0400762A RID: 30250
		internal static readonly int ShoSegmentB = Shader.PropertyToID("_ShoSegmentB");

		// Token: 0x0400762B RID: 30251
		internal static readonly int MaskMode = Shader.PropertyToID("_MaskMode");

		// Token: 0x0400762C RID: 30252
		internal static readonly int MaskIntensity = Shader.PropertyToID("_MaskIntensity");

		// Token: 0x0400762D RID: 30253
		internal static readonly int Vignette_Color = Shader.PropertyToID("_Vignette_Color");

		// Token: 0x0400762E RID: 30254
		internal static readonly int Vignette_Center = Shader.PropertyToID("_Vignette_Center");

		// Token: 0x0400762F RID: 30255
		internal static readonly int Vignette_Settings = Shader.PropertyToID("_Vignette_Settings");

		// Token: 0x04007630 RID: 30256
		internal static readonly int Vignette_Mask = Shader.PropertyToID("_Vignette_Mask");

		// Token: 0x04007631 RID: 30257
		internal static readonly int Vignette_Opacity = Shader.PropertyToID("_Vignette_Opacity");

		// Token: 0x04007632 RID: 30258
		internal static readonly int Vignette_Mode = Shader.PropertyToID("_Vignette_Mode");

		// Token: 0x04007633 RID: 30259
		internal static readonly int Grain_Params1 = Shader.PropertyToID("_Grain_Params1");

		// Token: 0x04007634 RID: 30260
		internal static readonly int Grain_Params2 = Shader.PropertyToID("_Grain_Params2");

		// Token: 0x04007635 RID: 30261
		internal static readonly int GrainTex = Shader.PropertyToID("_GrainTex");

		// Token: 0x04007636 RID: 30262
		internal static readonly int Phase = Shader.PropertyToID("_Phase");

		// Token: 0x04007637 RID: 30263
		internal static readonly int GrainNoiseParameters = Shader.PropertyToID("_NoiseParameters");

		// Token: 0x04007638 RID: 30264
		internal static readonly int LumaInAlpha = Shader.PropertyToID("_LumaInAlpha");

		// Token: 0x04007639 RID: 30265
		internal static readonly int DitheringTex = Shader.PropertyToID("_DitheringTex");

		// Token: 0x0400763A RID: 30266
		internal static readonly int Dithering_Coords = Shader.PropertyToID("_Dithering_Coords");

		// Token: 0x0400763B RID: 30267
		internal static readonly int From = Shader.PropertyToID("_From");

		// Token: 0x0400763C RID: 30268
		internal static readonly int To = Shader.PropertyToID("_To");

		// Token: 0x0400763D RID: 30269
		internal static readonly int Interp = Shader.PropertyToID("_Interp");

		// Token: 0x0400763E RID: 30270
		internal static readonly int TargetColor = Shader.PropertyToID("_TargetColor");

		// Token: 0x0400763F RID: 30271
		internal static readonly int HalfResFinalCopy = Shader.PropertyToID("_HalfResFinalCopy");

		// Token: 0x04007640 RID: 30272
		internal static readonly int WaveformSource = Shader.PropertyToID("_WaveformSource");

		// Token: 0x04007641 RID: 30273
		internal static readonly int WaveformBuffer = Shader.PropertyToID("_WaveformBuffer");

		// Token: 0x04007642 RID: 30274
		internal static readonly int VectorscopeBuffer = Shader.PropertyToID("_VectorscopeBuffer");

		// Token: 0x04007643 RID: 30275
		internal static readonly int RenderViewportScaleFactor = Shader.PropertyToID("_RenderViewportScaleFactor");

		// Token: 0x04007644 RID: 30276
		internal static readonly int UVTransform = Shader.PropertyToID("_UVTransform");

		// Token: 0x04007645 RID: 30277
		internal static readonly int DepthSlice = Shader.PropertyToID("_DepthSlice");

		// Token: 0x04007646 RID: 30278
		internal static readonly int UVScaleOffset = Shader.PropertyToID("_UVScaleOffset");

		// Token: 0x04007647 RID: 30279
		internal static readonly int PosScaleOffset = Shader.PropertyToID("_PosScaleOffset");
	}
}
