using System;
using UnityEngine;

namespace UnityStandardAssets.CinematicEffects
{
	// Token: 0x020014AC RID: 5292
	[ExecuteInEditMode]
	[AddComponentMenu("Image Effects/Cinematic/Tonemapping and Color Grading")]
	[ImageEffectAllowedInSceneView]
	public class TonemappingColorGrading : MonoBehaviour
	{
		// Token: 0x040071AC RID: 29100
		[TonemappingColorGrading.SettingsGroup]
		[SerializeField]
		private TonemappingColorGrading.EyeAdaptationSettings m_EyeAdaptation = TonemappingColorGrading.EyeAdaptationSettings.defaultSettings;

		// Token: 0x040071AD RID: 29101
		[TonemappingColorGrading.SettingsGroup]
		[SerializeField]
		private TonemappingColorGrading.TonemappingSettings m_Tonemapping = TonemappingColorGrading.TonemappingSettings.defaultSettings;

		// Token: 0x040071AE RID: 29102
		[TonemappingColorGrading.SettingsGroup]
		[SerializeField]
		private TonemappingColorGrading.ColorGradingSettings m_ColorGrading = TonemappingColorGrading.ColorGradingSettings.defaultSettings;

		// Token: 0x040071AF RID: 29103
		[SerializeField]
		[TonemappingColorGrading.SettingsGroup]
		private TonemappingColorGrading.LUTSettings m_Lut = TonemappingColorGrading.LUTSettings.defaultSettings;

		// Token: 0x040071B0 RID: 29104
		[SerializeField]
		private Shader m_Shader;

		// Token: 0x020014AD RID: 5293
		[AttributeUsage(AttributeTargets.Field)]
		public class SettingsGroup : Attribute
		{
		}

		// Token: 0x020014AE RID: 5294
		public class IndentedGroup : PropertyAttribute
		{
		}

		// Token: 0x020014AF RID: 5295
		public class ChannelMixer : PropertyAttribute
		{
		}

		// Token: 0x020014B0 RID: 5296
		public class ColorWheelGroup : PropertyAttribute
		{
			// Token: 0x0600776E RID: 30574 RVA: 0x002A152C File Offset: 0x0029F72C
			public ColorWheelGroup()
			{
			}

			// Token: 0x0600776F RID: 30575 RVA: 0x002A1548 File Offset: 0x0029F748
			public ColorWheelGroup(int minSizePerWheel, int maxSizePerWheel)
			{
				this.minSizePerWheel = minSizePerWheel;
				this.maxSizePerWheel = maxSizePerWheel;
			}

			// Token: 0x040071B1 RID: 29105
			public int minSizePerWheel = 60;

			// Token: 0x040071B2 RID: 29106
			public int maxSizePerWheel = 150;
		}

		// Token: 0x020014B1 RID: 5297
		public class Curve : PropertyAttribute
		{
			// Token: 0x06007770 RID: 30576 RVA: 0x002A1574 File Offset: 0x0029F774
			public Curve()
			{
			}

			// Token: 0x06007771 RID: 30577 RVA: 0x002A1588 File Offset: 0x0029F788
			public Curve(float r, float g, float b, float a)
			{
				this.color = new Color(r, g, b, a);
			}

			// Token: 0x040071B3 RID: 29107
			public Color color = Color.white;
		}

		// Token: 0x020014B2 RID: 5298
		[Serializable]
		public struct EyeAdaptationSettings
		{
			// Token: 0x1700098C RID: 2444
			// (get) Token: 0x06007772 RID: 30578 RVA: 0x002A15AC File Offset: 0x0029F7AC
			public static TonemappingColorGrading.EyeAdaptationSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.EyeAdaptationSettings
					{
						enabled = false,
						showDebug = false,
						middleGrey = 0.5f,
						min = -3f,
						max = 3f,
						speed = 1.5f
					};
				}
			}

			// Token: 0x040071B4 RID: 29108
			public bool enabled;

			// Token: 0x040071B5 RID: 29109
			[Min(0f)]
			[Tooltip("Midpoint Adjustment.")]
			public float middleGrey;

			// Token: 0x040071B6 RID: 29110
			[Tooltip("The lowest possible exposure value; adjust this value to modify the brightest areas of your level.")]
			public float min;

			// Token: 0x040071B7 RID: 29111
			[Tooltip("The highest possible exposure value; adjust this value to modify the darkest areas of your level.")]
			public float max;

			// Token: 0x040071B8 RID: 29112
			[Min(0f)]
			[Tooltip("Speed of linear adaptation. Higher is faster.")]
			public float speed;

			// Token: 0x040071B9 RID: 29113
			[Tooltip("Displays a luminosity helper in the GameView.")]
			public bool showDebug;
		}

		// Token: 0x020014B3 RID: 5299
		public enum Tonemapper
		{
			// Token: 0x040071BB RID: 29115
			ACES,
			// Token: 0x040071BC RID: 29116
			Curve,
			// Token: 0x040071BD RID: 29117
			Hable,
			// Token: 0x040071BE RID: 29118
			HejlDawson,
			// Token: 0x040071BF RID: 29119
			Photographic,
			// Token: 0x040071C0 RID: 29120
			Reinhard,
			// Token: 0x040071C1 RID: 29121
			Neutral
		}

		// Token: 0x020014B4 RID: 5300
		[Serializable]
		public struct TonemappingSettings
		{
			// Token: 0x1700098D RID: 2445
			// (get) Token: 0x06007773 RID: 30579 RVA: 0x002A1604 File Offset: 0x0029F804
			public static TonemappingColorGrading.TonemappingSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.TonemappingSettings
					{
						enabled = false,
						tonemapper = TonemappingColorGrading.Tonemapper.Neutral,
						exposure = 1f,
						curve = TonemappingColorGrading.CurvesSettings.defaultCurve,
						neutralBlackIn = 0.02f,
						neutralWhiteIn = 10f,
						neutralBlackOut = 0f,
						neutralWhiteOut = 10f,
						neutralWhiteLevel = 5.3f,
						neutralWhiteClip = 10f
					};
				}
			}

			// Token: 0x040071C2 RID: 29122
			public bool enabled;

			// Token: 0x040071C3 RID: 29123
			[Tooltip("Tonemapping technique to use. ACES is the recommended one.")]
			public TonemappingColorGrading.Tonemapper tonemapper;

			// Token: 0x040071C4 RID: 29124
			[Min(0f)]
			[Tooltip("Adjusts the overall exposure of the scene.")]
			public float exposure;

			// Token: 0x040071C5 RID: 29125
			[Tooltip("Custom tonemapping curve.")]
			public AnimationCurve curve;

			// Token: 0x040071C6 RID: 29126
			[Range(-0.1f, 0.1f)]
			public float neutralBlackIn;

			// Token: 0x040071C7 RID: 29127
			[Range(1f, 20f)]
			public float neutralWhiteIn;

			// Token: 0x040071C8 RID: 29128
			[Range(-0.09f, 0.1f)]
			public float neutralBlackOut;

			// Token: 0x040071C9 RID: 29129
			[Range(1f, 19f)]
			public float neutralWhiteOut;

			// Token: 0x040071CA RID: 29130
			[Range(0.1f, 20f)]
			public float neutralWhiteLevel;

			// Token: 0x040071CB RID: 29131
			[Range(1f, 10f)]
			public float neutralWhiteClip;
		}

		// Token: 0x020014B5 RID: 5301
		[Serializable]
		public struct LUTSettings
		{
			// Token: 0x1700098E RID: 2446
			// (get) Token: 0x06007774 RID: 30580 RVA: 0x002A168C File Offset: 0x0029F88C
			public static TonemappingColorGrading.LUTSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.LUTSettings
					{
						enabled = false,
						texture = null,
						contribution = 1f
					};
				}
			}

			// Token: 0x040071CC RID: 29132
			public bool enabled;

			// Token: 0x040071CD RID: 29133
			[Tooltip("Custom lookup texture (strip format, e.g. 256x16).")]
			public Texture texture;

			// Token: 0x040071CE RID: 29134
			[Range(0f, 1f)]
			[Tooltip("Blending factor.")]
			public float contribution;
		}

		// Token: 0x020014B6 RID: 5302
		[Serializable]
		public struct ColorWheelsSettings
		{
			// Token: 0x1700098F RID: 2447
			// (get) Token: 0x06007775 RID: 30581 RVA: 0x002A16C0 File Offset: 0x0029F8C0
			public static TonemappingColorGrading.ColorWheelsSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.ColorWheelsSettings
					{
						shadows = Color.white,
						midtones = Color.white,
						highlights = Color.white
					};
				}
			}

			// Token: 0x040071CF RID: 29135
			[ColorUsage(false)]
			public Color shadows;

			// Token: 0x040071D0 RID: 29136
			[ColorUsage(false)]
			public Color midtones;

			// Token: 0x040071D1 RID: 29137
			[ColorUsage(false)]
			public Color highlights;
		}

		// Token: 0x020014B7 RID: 5303
		[Serializable]
		public struct BasicsSettings
		{
			// Token: 0x17000990 RID: 2448
			// (get) Token: 0x06007776 RID: 30582 RVA: 0x002A16FC File Offset: 0x0029F8FC
			public static TonemappingColorGrading.BasicsSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.BasicsSettings
					{
						temperatureShift = 0f,
						tint = 0f,
						contrast = 1f,
						hue = 0f,
						saturation = 1f,
						value = 1f,
						vibrance = 0f,
						gain = 1f,
						gamma = 1f
					};
				}
			}

			// Token: 0x040071D2 RID: 29138
			[Range(-2f, 2f)]
			[Tooltip("Sets the white balance to a custom color temperature.")]
			public float temperatureShift;

			// Token: 0x040071D3 RID: 29139
			[Range(-2f, 2f)]
			[Tooltip("Sets the white balance to compensate for a green or magenta tint.")]
			public float tint;

			// Token: 0x040071D4 RID: 29140
			[Tooltip("Shift the hue of all colors.")]
			[Range(-0.5f, 0.5f)]
			[Space]
			public float hue;

			// Token: 0x040071D5 RID: 29141
			[Range(0f, 2f)]
			[Tooltip("Pushes the intensity of all colors.")]
			public float saturation;

			// Token: 0x040071D6 RID: 29142
			[Range(-1f, 1f)]
			[Tooltip("Adjusts the saturation so that clipping is minimized as colors approach full saturation.")]
			public float vibrance;

			// Token: 0x040071D7 RID: 29143
			[Tooltip("Brightens or darkens all colors.")]
			[Range(0f, 10f)]
			public float value;

			// Token: 0x040071D8 RID: 29144
			[Range(0f, 2f)]
			[Space]
			[Tooltip("Expands or shrinks the overall range of tonal values.")]
			public float contrast;

			// Token: 0x040071D9 RID: 29145
			[Range(0.01f, 5f)]
			[Tooltip("Contrast gain curve. Controls the steepness of the curve.")]
			public float gain;

			// Token: 0x040071DA RID: 29146
			[Tooltip("Applies a pow function to the source.")]
			[Range(0.01f, 5f)]
			public float gamma;
		}

		// Token: 0x020014B8 RID: 5304
		[Serializable]
		public struct ChannelMixerSettings
		{
			// Token: 0x17000991 RID: 2449
			// (get) Token: 0x06007777 RID: 30583 RVA: 0x002A1780 File Offset: 0x0029F980
			public static TonemappingColorGrading.ChannelMixerSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.ChannelMixerSettings
					{
						currentChannel = 0,
						channels = new Vector3[]
						{
							new Vector3(1f, 0f, 0f),
							new Vector3(0f, 1f, 0f),
							new Vector3(0f, 0f, 1f)
						}
					};
				}
			}

			// Token: 0x040071DB RID: 29147
			public int currentChannel;

			// Token: 0x040071DC RID: 29148
			public Vector3[] channels;
		}

		// Token: 0x020014B9 RID: 5305
		[Serializable]
		public struct CurvesSettings
		{
			// Token: 0x17000992 RID: 2450
			// (get) Token: 0x06007778 RID: 30584 RVA: 0x002A17FC File Offset: 0x0029F9FC
			public static TonemappingColorGrading.CurvesSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.CurvesSettings
					{
						master = TonemappingColorGrading.CurvesSettings.defaultCurve,
						red = TonemappingColorGrading.CurvesSettings.defaultCurve,
						green = TonemappingColorGrading.CurvesSettings.defaultCurve,
						blue = TonemappingColorGrading.CurvesSettings.defaultCurve
					};
				}
			}

			// Token: 0x17000993 RID: 2451
			// (get) Token: 0x06007779 RID: 30585 RVA: 0x002A1844 File Offset: 0x0029FA44
			public static AnimationCurve defaultCurve
			{
				get
				{
					return new AnimationCurve(new Keyframe[]
					{
						new Keyframe(0f, 0f, 1f, 1f),
						new Keyframe(1f, 1f, 1f, 1f)
					});
				}
			}

			// Token: 0x040071DD RID: 29149
			[TonemappingColorGrading.Curve]
			public AnimationCurve master;

			// Token: 0x040071DE RID: 29150
			[TonemappingColorGrading.Curve(1f, 0f, 0f, 1f)]
			public AnimationCurve red;

			// Token: 0x040071DF RID: 29151
			[TonemappingColorGrading.Curve(0f, 1f, 0f, 1f)]
			public AnimationCurve green;

			// Token: 0x040071E0 RID: 29152
			[TonemappingColorGrading.Curve(0f, 1f, 1f, 1f)]
			public AnimationCurve blue;
		}

		// Token: 0x020014BA RID: 5306
		public enum ColorGradingPrecision
		{
			// Token: 0x040071E2 RID: 29154
			Normal = 16,
			// Token: 0x040071E3 RID: 29155
			High = 32
		}

		// Token: 0x020014BB RID: 5307
		[Serializable]
		public struct ColorGradingSettings
		{
			// Token: 0x17000994 RID: 2452
			// (get) Token: 0x0600777A RID: 30586 RVA: 0x002A189C File Offset: 0x0029FA9C
			public static TonemappingColorGrading.ColorGradingSettings defaultSettings
			{
				get
				{
					return new TonemappingColorGrading.ColorGradingSettings
					{
						enabled = false,
						useDithering = false,
						showDebug = false,
						precision = TonemappingColorGrading.ColorGradingPrecision.Normal,
						colorWheels = TonemappingColorGrading.ColorWheelsSettings.defaultSettings,
						basics = TonemappingColorGrading.BasicsSettings.defaultSettings,
						channelMixer = TonemappingColorGrading.ChannelMixerSettings.defaultSettings,
						curves = TonemappingColorGrading.CurvesSettings.defaultSettings
					};
				}
			}

			// Token: 0x0600777B RID: 30587 RVA: 0x002A1904 File Offset: 0x0029FB04
			internal void Reset()
			{
				this.curves = TonemappingColorGrading.CurvesSettings.defaultSettings;
			}

			// Token: 0x040071E4 RID: 29156
			public bool enabled;

			// Token: 0x040071E5 RID: 29157
			[Tooltip("Internal LUT precision. \"Normal\" is 256x16, \"High\" is 1024x32. Prefer \"Normal\" on mobile devices.")]
			public TonemappingColorGrading.ColorGradingPrecision precision;

			// Token: 0x040071E6 RID: 29158
			[TonemappingColorGrading.ColorWheelGroup]
			[Space]
			public TonemappingColorGrading.ColorWheelsSettings colorWheels;

			// Token: 0x040071E7 RID: 29159
			[Space]
			[TonemappingColorGrading.IndentedGroup]
			public TonemappingColorGrading.BasicsSettings basics;

			// Token: 0x040071E8 RID: 29160
			[Space]
			[TonemappingColorGrading.ChannelMixer]
			public TonemappingColorGrading.ChannelMixerSettings channelMixer;

			// Token: 0x040071E9 RID: 29161
			[Space]
			[TonemappingColorGrading.IndentedGroup]
			public TonemappingColorGrading.CurvesSettings curves;

			// Token: 0x040071EA RID: 29162
			[Space]
			[Tooltip("Use dithering to try and minimize color banding in dark areas.")]
			public bool useDithering;

			// Token: 0x040071EB RID: 29163
			[Tooltip("Displays the generated LUT in the top left corner of the GameView.")]
			public bool showDebug;
		}
	}
}
