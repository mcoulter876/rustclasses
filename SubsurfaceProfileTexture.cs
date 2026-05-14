using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000EE8 RID: 3816
public class SubsurfaceProfileTexture
{
	// Token: 0x170007DF RID: 2015
	// (get) Token: 0x060065B2 RID: 26034 RVA: 0x00249F54 File Offset: 0x00248154
	public Texture2D Texture
	{
		get
		{
			if (this.texture == null)
			{
				this.CreateResources();
			}
			return this.texture;
		}
	}

	// Token: 0x170007E0 RID: 2016
	// (get) Token: 0x060065B3 RID: 26035 RVA: 0x00249F70 File Offset: 0x00248170
	public Vector4[] TransmissionTints
	{
		get
		{
			if (this.texture == null)
			{
				this.CreateResources();
			}
			return this.transmissionTints;
		}
	}

	// Token: 0x060065B4 RID: 26036 RVA: 0x00249F8C File Offset: 0x0024818C
	public void AddProfile(global::SubsurfaceProfile profile)
	{
		this.entries.Add(profile);
		if (this.entries.Count > 15)
		{
			Debug.LogWarning(string.Format("[SubsurfaceScattering] Maximum number of supported Subsurface Profiles has been reached ({0}/{1}). Please remove some.", this.entries.Count, 15));
		}
		this.ReleaseResources();
	}

	// Token: 0x060065B5 RID: 26037 RVA: 0x00249FE4 File Offset: 0x002481E4
	public static Color Clamp(Color color, float min = 0f, float max = 1f)
	{
		Color result;
		result.r = Mathf.Clamp(color.r, min, max);
		result.g = Mathf.Clamp(color.g, min, max);
		result.b = Mathf.Clamp(color.b, min, max);
		result.a = Mathf.Clamp(color.a, min, max);
		return result;
	}

	// Token: 0x060065B6 RID: 26038 RVA: 0x0024A044 File Offset: 0x00248244
	private void WriteKernel(ref Color[] pixels, ref Color[] kernel, int id, int y, in global::SubsurfaceProfileData data)
	{
		Color color = global::SubsurfaceProfileTexture.Clamp(data.SubsurfaceColor, 0f, 1f);
		Color falloffColor = global::SubsurfaceProfileTexture.Clamp(data.FalloffColor, 0.009f, 1f);
		this.transmissionTints[id] = data.TransmissionTint;
		kernel[0] = color;
		kernel[0].a = data.ScatterRadius;
		global::SeparableSSS.CalculateKernel(kernel, 1, 24, color, falloffColor);
		global::SeparableSSS.CalculateKernel(kernel, 25, 16, color, falloffColor);
		global::SeparableSSS.CalculateKernel(kernel, 41, 8, color, falloffColor);
		int num = 49 * y;
		for (int i = 0; i < 49; i++)
		{
			Color color2 = kernel[i];
			color2.a *= ((i > 0) ? (data.ScatterRadius / 1024f) : 1f);
			pixels[num + i] = color2;
		}
	}

	// Token: 0x060065B7 RID: 26039 RVA: 0x0024A128 File Offset: 0x00248328
	private void CreateResources()
	{
		if (this.entries.Count > 0)
		{
			int num = Mathf.Min(this.entries.Count, 15) + 1;
			this.ReleaseResources();
			this.texture = new Texture2D(49, num, TextureFormat.RGBAHalf, false, true);
			this.texture.name = "SubsurfaceProfiles";
			this.texture.wrapMode = TextureWrapMode.Clamp;
			this.texture.filterMode = FilterMode.Bilinear;
			Color[] pixels = this.texture.GetPixels(0);
			Color[] array = new Color[49];
			int num2 = num - 1;
			int id = 0;
			int id2 = id++;
			int y = num2--;
			global::SubsurfaceProfileData @default = global::SubsurfaceProfileData.Default;
			this.WriteKernel(ref pixels, ref array, id2, y, @default);
			foreach (global::SubsurfaceProfile subsurfaceProfile in this.entries)
			{
				subsurfaceProfile.Id = id;
				this.WriteKernel(ref pixels, ref array, id++, num2--, subsurfaceProfile.Data);
				if (num2 < 0)
				{
					break;
				}
			}
			this.texture.SetPixels(pixels, 0);
			this.texture.Apply(false, false);
		}
	}

	// Token: 0x060065B8 RID: 26040 RVA: 0x0024A260 File Offset: 0x00248460
	public void ReleaseResources()
	{
		if (this.texture != null)
		{
			UnityEngine.Object.DestroyImmediate(this.texture);
			this.texture = null;
		}
		if (this.transmissionTints != null)
		{
			for (int i = 0; i < this.transmissionTints.Length; i++)
			{
				this.transmissionTints[i] = global::SubsurfaceProfileData.Default.TransmissionTint.linear;
			}
		}
	}

	// Token: 0x040054DF RID: 21727
	public const int SUBSURFACE_PROFILE_COUNT = 16;

	// Token: 0x040054E0 RID: 21728
	public const int MAX_SUBSURFACE_PROFILES = 15;

	// Token: 0x040054E1 RID: 21729
	public const int SUBSURFACE_RADIUS_SCALE = 1024;

	// Token: 0x040054E2 RID: 21730
	public const int SUBSURFACE_KERNEL_SIZE = 3;

	// Token: 0x040054E3 RID: 21731
	private HashSet<global::SubsurfaceProfile> entries = new HashSet<global::SubsurfaceProfile>();

	// Token: 0x040054E4 RID: 21732
	private Texture2D texture;

	// Token: 0x040054E5 RID: 21733
	private Vector4[] transmissionTints = new Vector4[16];

	// Token: 0x040054E6 RID: 21734
	private const int KernelSize0 = 24;

	// Token: 0x040054E7 RID: 21735
	private const int KernelSize1 = 16;

	// Token: 0x040054E8 RID: 21736
	private const int KernelSize2 = 8;

	// Token: 0x040054E9 RID: 21737
	private const int KernelTotalSize = 49;

	// Token: 0x040054EA RID: 21738
	private const int Width = 49;

	// Token: 0x02000EE9 RID: 3817
	private struct SubsurfaceProfileEntry
	{
		// Token: 0x060065BA RID: 26042 RVA: 0x0024A2EC File Offset: 0x002484EC
		public SubsurfaceProfileEntry(global::SubsurfaceProfileData data, global::SubsurfaceProfile profile)
		{
			this.data = data;
			this.profile = profile;
		}

		// Token: 0x040054EB RID: 21739
		public global::SubsurfaceProfileData data;

		// Token: 0x040054EC RID: 21740
		public global::SubsurfaceProfile profile;
	}
}
