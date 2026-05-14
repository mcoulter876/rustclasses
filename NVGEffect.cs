using System;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x02000334 RID: 820
[AddComponentMenu("Image Effects/NVG Effect")]
[ExecuteInEditMode]
public class NVGEffect : PostEffectsBase, IImageEffect
{
	// Token: 0x0600339A RID: 13210 RVA: 0x0014C888 File Offset: 0x0014AA88
	private void Awake()
	{
		this.updateTexturesOnStartup = true;
	}

	// Token: 0x0600339B RID: 13211 RVA: 0x0014C894 File Offset: 0x0014AA94
	private void OnDestroy()
	{
		if (this.rgbChannelTex1 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.rgbChannelTex1);
			this.rgbChannelTex1 = null;
		}
		if (this.rgbChannelTex2 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.rgbChannelTex2);
			this.rgbChannelTex2 = null;
		}
		if (this.material != null)
		{
			UnityEngine.Object.DestroyImmediate(this.material);
			this.material = null;
		}
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x0014C904 File Offset: 0x0014AB04
	private void UpdateColorCorrectionTexture(global::NVGEffect.ColorCorrectionParams param, ref Texture2D tex)
	{
		if (param.redChannel != null && param.greenChannel != null && param.blueChannel != null)
		{
			for (float num = 0f; num <= 1f; num += 0.003921569f)
			{
				float num2 = Mathf.Clamp(param.redChannel.Evaluate(num), 0f, 1f);
				float num3 = Mathf.Clamp(param.greenChannel.Evaluate(num), 0f, 1f);
				float num4 = Mathf.Clamp(param.blueChannel.Evaluate(num), 0f, 1f);
				tex.SetPixel((int)Mathf.Floor(num * 255f), 0, new Color(num2, num2, num2));
				tex.SetPixel((int)Mathf.Floor(num * 255f), 1, new Color(num3, num3, num3));
				tex.SetPixel((int)Mathf.Floor(num * 255f), 2, new Color(num4, num4, num4));
			}
			tex.Apply();
		}
	}

	// Token: 0x0600339D RID: 13213 RVA: 0x0014CA04 File Offset: 0x0014AC04
	public void UpdateTextures()
	{
		this.CheckResources();
		this.UpdateColorCorrectionTexture(this.ColorCorrection1, ref this.rgbChannelTex1);
		this.UpdateColorCorrectionTexture(this.ColorCorrection2, ref this.rgbChannelTex2);
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x0014CA34 File Offset: 0x0014AC34
	public override bool CheckResources()
	{
		base.CheckSupport(false);
		this.material = base.CheckShaderAndCreateMaterial(this.Shader, this.material);
		if (this.rgbChannelTex1 == null || this.rgbChannelTex2 == null)
		{
			this.rgbChannelTex1 = new Texture2D(256, 4, TextureFormat.ARGB32, false, true)
			{
				hideFlags = HideFlags.DontSave,
				wrapMode = TextureWrapMode.Clamp
			};
			this.rgbChannelTex2 = new Texture2D(256, 4, TextureFormat.ARGB32, false, true)
			{
				hideFlags = HideFlags.DontSave,
				wrapMode = TextureWrapMode.Clamp
			};
		}
		if (!this.isSupported)
		{
			base.ReportAutoDisable();
		}
		return this.isSupported;
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x0014CAD8 File Offset: 0x0014ACD8
	public bool IsActive()
	{
		return base.enabled && this.CheckResources() && this.NoiseTexture != null;
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x0014CAF8 File Offset: 0x0014ACF8
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.CheckResources())
		{
			Graphics.Blit(source, destination);
			if (this.NoiseTexture == null)
			{
				Debug.LogWarning("[NVGEffect] Noise & Grain effect failing as noise texture is not assigned. please assign.", base.transform);
			}
			return;
		}
		if (this.updateTexturesOnStartup)
		{
			this.UpdateTextures();
			this.updateTexturesOnStartup = false;
		}
		this.material.SetTexture("_MainTex", source);
		this.material.SetTexture("_RgbTex1", this.rgbChannelTex1);
		this.material.SetFloat("_Saturation1", this.ColorCorrection1.saturation);
		this.material.SetTexture("_RgbTex2", this.rgbChannelTex2);
		this.material.SetFloat("_Saturation2", this.ColorCorrection2.saturation);
		this.material.SetTexture("_NoiseTex", this.NoiseTexture);
		this.material.SetVector("_NoisePerChannel", this.NoiseAndGrain.monochrome ? Vector3.one : this.NoiseAndGrain.intensities);
		this.material.SetVector("_NoiseTilingPerChannel", this.NoiseAndGrain.monochrome ? (Vector3.one * this.NoiseAndGrain.monochromeTiling) : this.NoiseAndGrain.tiling);
		this.material.SetVector("_MidGrey", new Vector3(this.NoiseAndGrain.midGrey, 1f / (1f - this.NoiseAndGrain.midGrey), -1f / this.NoiseAndGrain.midGrey));
		this.material.SetVector("_NoiseAmount", new Vector3(this.NoiseAndGrain.generalIntensity, this.NoiseAndGrain.blackIntensity, this.NoiseAndGrain.whiteIntensity) * this.NoiseAndGrain.intensityMultiplier);
		if (this.NoiseTexture)
		{
			this.NoiseTexture.wrapMode = TextureWrapMode.Repeat;
			this.NoiseTexture.filterMode = this.NoiseAndGrain.filterMode;
		}
		RenderTexture.active = destination;
		float num = (float)this.NoiseTexture.width * 1f;
		float num2 = 1f * (float)source.width / global::NVGEffect.NOISE_TILE_AMOUNT;
		GL.PushMatrix();
		GL.LoadOrtho();
		float num3 = 1f * (float)source.width / (1f * (float)source.height);
		float num4 = 1f / num2;
		float num5 = num4 * num3;
		float num6 = num / ((float)this.NoiseTexture.width * 1f);
		this.material.SetPass(0);
		GL.Begin(7);
		for (float num7 = 0f; num7 < 1f; num7 += num4)
		{
			for (float num8 = 0f; num8 < 1f; num8 += num5)
			{
				float num9 = UnityEngine.Random.Range(0f, 1f);
				float num10 = UnityEngine.Random.Range(0f, 1f);
				num9 = Mathf.Floor(num9 * num) / num;
				num10 = Mathf.Floor(num10 * num) / num;
				float num11 = 1f / num;
				GL.MultiTexCoord2(0, num9, num10);
				GL.MultiTexCoord2(1, 0f, 0f);
				GL.Vertex3(num7, num8, 0.1f);
				GL.MultiTexCoord2(0, num9 + num6 * num11, num10);
				GL.MultiTexCoord2(1, 1f, 0f);
				GL.Vertex3(num7 + num4, num8, 0.1f);
				GL.MultiTexCoord2(0, num9 + num6 * num11, num10 + num6 * num11);
				GL.MultiTexCoord2(1, 1f, 1f);
				GL.Vertex3(num7 + num4, num8 + num5, 0.1f);
				GL.MultiTexCoord2(0, num9, num10 + num6 * num11);
				GL.MultiTexCoord2(1, 0f, 1f);
				GL.Vertex3(num7, num8 + num5, 0.1f);
			}
		}
		GL.End();
		GL.PopMatrix();
	}

	// Token: 0x04001E93 RID: 7827
	public global::NVGEffect.ColorCorrectionParams ColorCorrection1 = new global::NVGEffect.ColorCorrectionParams
	{
		saturation = 1f,
		redChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}),
		greenChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}),
		blueChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		})
	};

	// Token: 0x04001E94 RID: 7828
	public global::NVGEffect.ColorCorrectionParams ColorCorrection2 = new global::NVGEffect.ColorCorrectionParams
	{
		saturation = 1f,
		redChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}),
		greenChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}),
		blueChannel = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		})
	};

	// Token: 0x04001E95 RID: 7829
	public global::NVGEffect.NoiseAndGrainParams NoiseAndGrain = new global::NVGEffect.NoiseAndGrainParams
	{
		intensityMultiplier = 1.5f,
		generalIntensity = 1f,
		blackIntensity = 1f,
		whiteIntensity = 1f,
		midGrey = 0.182f,
		monochrome = true,
		intensities = new Vector3(1f, 1f, 1f),
		tiling = new Vector3(60f, 70f, 80f),
		monochromeTiling = 55f,
		filterMode = FilterMode.Point
	};

	// Token: 0x04001E96 RID: 7830
	private Texture2D rgbChannelTex1;

	// Token: 0x04001E97 RID: 7831
	private Texture2D rgbChannelTex2;

	// Token: 0x04001E98 RID: 7832
	private bool updateTexturesOnStartup = true;

	// Token: 0x04001E99 RID: 7833
	public Texture2D NoiseTexture;

	// Token: 0x04001E9A RID: 7834
	private static float NOISE_TILE_AMOUNT = 64f;

	// Token: 0x04001E9B RID: 7835
	public Shader Shader;

	// Token: 0x04001E9C RID: 7836
	private Material material;

	// Token: 0x02000335 RID: 821
	[Serializable]
	public struct ColorCorrectionParams
	{
		// Token: 0x04001E9D RID: 7837
		public float saturation;

		// Token: 0x04001E9E RID: 7838
		public AnimationCurve redChannel;

		// Token: 0x04001E9F RID: 7839
		public AnimationCurve greenChannel;

		// Token: 0x04001EA0 RID: 7840
		public AnimationCurve blueChannel;
	}

	// Token: 0x02000336 RID: 822
	[Serializable]
	public struct NoiseAndGrainParams
	{
		// Token: 0x04001EA1 RID: 7841
		public float intensityMultiplier;

		// Token: 0x04001EA2 RID: 7842
		public float generalIntensity;

		// Token: 0x04001EA3 RID: 7843
		public float blackIntensity;

		// Token: 0x04001EA4 RID: 7844
		public float whiteIntensity;

		// Token: 0x04001EA5 RID: 7845
		public float midGrey;

		// Token: 0x04001EA6 RID: 7846
		public bool monochrome;

		// Token: 0x04001EA7 RID: 7847
		public Vector3 intensities;

		// Token: 0x04001EA8 RID: 7848
		public Vector3 tiling;

		// Token: 0x04001EA9 RID: 7849
		public float monochromeTiling;

		// Token: 0x04001EAA RID: 7850
		public FilterMode filterMode;
	}
}
