using System;
using UnityEngine;

// Token: 0x0200135F RID: 4959
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("KriptoFX/Explosion_Bloom")]
[ImageEffectAllowedInSceneView]
public class Explosion_Bloom : MonoBehaviour
{
	// Token: 0x170008D3 RID: 2259
	// (get) Token: 0x060071E4 RID: 29156 RVA: 0x00283678 File Offset: 0x00281878
	public Shader shader
	{
		get
		{
			if (this.m_Shader == null)
			{
				this.m_Shader = Shader.Find("Hidden/KriptoFX/PostEffects/Explosion_Bloom");
			}
			return this.m_Shader;
		}
	}

	// Token: 0x170008D4 RID: 2260
	// (get) Token: 0x060071E5 RID: 29157 RVA: 0x002836A0 File Offset: 0x002818A0
	public Material material
	{
		get
		{
			if (this.m_Material == null)
			{
				this.m_Material = global::Explosion_Bloom.CheckShaderAndCreateMaterial(this.shader);
			}
			return this.m_Material;
		}
	}

	// Token: 0x060071E6 RID: 29158 RVA: 0x002836C8 File Offset: 0x002818C8
	public static bool IsSupported(Shader s, bool needDepth, bool needHdr, MonoBehaviour effect)
	{
		if (s == null || !s.isSupported)
		{
			Debug.LogWarningFormat("Missing shader for image effect {0}", new object[]
			{
				effect
			});
			return false;
		}
		if (!SystemInfo.supportsImageEffects)
		{
			Debug.LogWarningFormat("Image effects aren't supported on this device ({0})", new object[]
			{
				effect
			});
			return false;
		}
		if (needDepth && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
		{
			Debug.LogWarningFormat("Depth textures aren't supported on this device ({0})", new object[]
			{
				effect
			});
			return false;
		}
		if (needHdr && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
		{
			Debug.LogWarningFormat("Floating point textures aren't supported on this device ({0})", new object[]
			{
				effect
			});
			return false;
		}
		return true;
	}

	// Token: 0x060071E7 RID: 29159 RVA: 0x0028375C File Offset: 0x0028195C
	public static Material CheckShaderAndCreateMaterial(Shader s)
	{
		if (s == null || !s.isSupported)
		{
			return null;
		}
		return new Material(s)
		{
			hideFlags = HideFlags.DontSave
		};
	}

	// Token: 0x170008D5 RID: 2261
	// (get) Token: 0x060071E8 RID: 29160 RVA: 0x00283780 File Offset: 0x00281980
	public static bool supportsDX11
	{
		get
		{
			return SystemInfo.graphicsShaderLevel >= 50 && SystemInfo.supportsComputeShaders;
		}
	}

	// Token: 0x060071E9 RID: 29161 RVA: 0x00283794 File Offset: 0x00281994
	private void Awake()
	{
		this.m_Threshold = Shader.PropertyToID("_Threshold");
		this.m_Curve = Shader.PropertyToID("_Curve");
		this.m_PrefilterOffs = Shader.PropertyToID("_PrefilterOffs");
		this.m_SampleScale = Shader.PropertyToID("_SampleScale");
		this.m_Intensity = Shader.PropertyToID("_Intensity");
		this.m_BaseTex = Shader.PropertyToID("_BaseTex");
	}

	// Token: 0x060071EA RID: 29162 RVA: 0x00283804 File Offset: 0x00281A04
	private void OnEnable()
	{
		if (!global::Explosion_Bloom.IsSupported(this.shader, true, false, this))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060071EB RID: 29163 RVA: 0x00283820 File Offset: 0x00281A20
	private void OnDisable()
	{
		if (this.m_Material != null)
		{
			UnityEngine.Object.DestroyImmediate(this.m_Material);
		}
		this.m_Material = null;
	}

	// Token: 0x060071EC RID: 29164 RVA: 0x00283844 File Offset: 0x00281A44
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool isMobilePlatform = Application.isMobilePlatform;
		int num = source.width;
		int num2 = source.height;
		if (!this.settings.highQuality)
		{
			num /= 2;
			num2 /= 2;
		}
		RenderTextureFormat format = isMobilePlatform ? RenderTextureFormat.Default : RenderTextureFormat.DefaultHDR;
		float num3 = Mathf.Log((float)num2, 2f) + this.settings.radius - 8f;
		int num4 = (int)num3;
		int num5 = Mathf.Clamp(num4, 1, 16);
		float thresholdLinear = this.settings.thresholdLinear;
		this.material.SetFloat(this.m_Threshold, thresholdLinear);
		float num6 = thresholdLinear * this.settings.softKnee + 1E-05f;
		Vector3 v = new Vector3(thresholdLinear - num6, num6 * 2f, 0.25f / num6);
		this.material.SetVector(this.m_Curve, v);
		bool flag = !this.settings.highQuality && this.settings.antiFlicker;
		this.material.SetFloat(this.m_PrefilterOffs, flag ? -0.5f : 0f);
		this.material.SetFloat(this.m_SampleScale, 0.5f + num3 - (float)num4);
		this.material.SetFloat(this.m_Intensity, Mathf.Max(0f, this.settings.intensity));
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, format);
		Graphics.Blit(source, temporary, this.material, this.settings.antiFlicker ? 1 : 0);
		RenderTexture renderTexture = temporary;
		for (int i = 0; i < num5; i++)
		{
			this.m_blurBuffer1[i] = RenderTexture.GetTemporary(renderTexture.width / 2, renderTexture.height / 2, 0, format);
			Graphics.Blit(renderTexture, this.m_blurBuffer1[i], this.material, (i == 0) ? (this.settings.antiFlicker ? 3 : 2) : 4);
			renderTexture = this.m_blurBuffer1[i];
		}
		for (int j = num5 - 2; j >= 0; j--)
		{
			RenderTexture renderTexture2 = this.m_blurBuffer1[j];
			this.material.SetTexture(this.m_BaseTex, renderTexture2);
			this.m_blurBuffer2[j] = RenderTexture.GetTemporary(renderTexture2.width, renderTexture2.height, 0, format);
			Graphics.Blit(renderTexture, this.m_blurBuffer2[j], this.material, this.settings.highQuality ? 6 : 5);
			renderTexture = this.m_blurBuffer2[j];
		}
		int num7 = 7;
		num7 += (this.settings.highQuality ? 1 : 0);
		this.material.SetTexture(this.m_BaseTex, source);
		Graphics.Blit(renderTexture, destination, this.material, num7);
		for (int k = 0; k < 16; k++)
		{
			if (this.m_blurBuffer1[k] != null)
			{
				RenderTexture.ReleaseTemporary(this.m_blurBuffer1[k]);
			}
			if (this.m_blurBuffer2[k] != null)
			{
				RenderTexture.ReleaseTemporary(this.m_blurBuffer2[k]);
			}
			this.m_blurBuffer1[k] = null;
			this.m_blurBuffer2[k] = null;
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x04006B44 RID: 27460
	[SerializeField]
	public global::Explosion_Bloom.Settings settings = global::Explosion_Bloom.Settings.defaultSettings;

	// Token: 0x04006B45 RID: 27461
	[HideInInspector]
	[SerializeField]
	private Shader m_Shader;

	// Token: 0x04006B46 RID: 27462
	private Material m_Material;

	// Token: 0x04006B47 RID: 27463
	private const int kMaxIterations = 16;

	// Token: 0x04006B48 RID: 27464
	private RenderTexture[] m_blurBuffer1 = new RenderTexture[16];

	// Token: 0x04006B49 RID: 27465
	private RenderTexture[] m_blurBuffer2 = new RenderTexture[16];

	// Token: 0x04006B4A RID: 27466
	private int m_Threshold;

	// Token: 0x04006B4B RID: 27467
	private int m_Curve;

	// Token: 0x04006B4C RID: 27468
	private int m_PrefilterOffs;

	// Token: 0x04006B4D RID: 27469
	private int m_SampleScale;

	// Token: 0x04006B4E RID: 27470
	private int m_Intensity;

	// Token: 0x04006B4F RID: 27471
	private int m_BaseTex;

	// Token: 0x02001360 RID: 4960
	[Serializable]
	public struct Settings
	{
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060071EF RID: 29167 RVA: 0x00283B98 File Offset: 0x00281D98
		// (set) Token: 0x060071EE RID: 29166 RVA: 0x00283B8C File Offset: 0x00281D8C
		public float thresholdGamma
		{
			get
			{
				return Mathf.Max(0f, this.threshold);
			}
			set
			{
				this.threshold = value;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060071F1 RID: 29169 RVA: 0x00283BBC File Offset: 0x00281DBC
		// (set) Token: 0x060071F0 RID: 29168 RVA: 0x00283BAC File Offset: 0x00281DAC
		public float thresholdLinear
		{
			get
			{
				return Mathf.GammaToLinearSpace(this.thresholdGamma);
			}
			set
			{
				this.threshold = Mathf.LinearToGammaSpace(value);
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060071F2 RID: 29170 RVA: 0x00283BCC File Offset: 0x00281DCC
		public static global::Explosion_Bloom.Settings defaultSettings
		{
			get
			{
				return new global::Explosion_Bloom.Settings
				{
					threshold = 2f,
					softKnee = 0f,
					radius = 7f,
					intensity = 0.7f,
					highQuality = true,
					antiFlicker = true
				};
			}
		}

		// Token: 0x04006B50 RID: 27472
		[SerializeField]
		[Tooltip("Filters out pixels under this level of brightness.")]
		public float threshold;

		// Token: 0x04006B51 RID: 27473
		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("Makes transition between under/over-threshold gradual.")]
		public float softKnee;

		// Token: 0x04006B52 RID: 27474
		[Range(1f, 7f)]
		[SerializeField]
		[Tooltip("Changes extent of veiling effects in a screen resolution-independent fashion.")]
		public float radius;

		// Token: 0x04006B53 RID: 27475
		[SerializeField]
		[Tooltip("Blend factor of the result image.")]
		public float intensity;

		// Token: 0x04006B54 RID: 27476
		[Tooltip("Controls filter quality and buffer resolution.")]
		[SerializeField]
		public bool highQuality;

		// Token: 0x04006B55 RID: 27477
		[SerializeField]
		[Tooltip("Reduces flashing noise with an additional filter.")]
		public bool antiFlicker;
	}
}
