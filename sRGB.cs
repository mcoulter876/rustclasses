using System;
using UnityEngine;

// Token: 0x0200129C RID: 4764
public class sRGB
{
	// Token: 0x06006F53 RID: 28499 RVA: 0x00278300 File Offset: 0x00276500
	static sRGB()
	{
		global::sRGB.to_linear = new byte[256];
		global::sRGB.to_srgb = new byte[256];
		for (int i = 0; i < 256; i++)
		{
			global::sRGB.to_linear[i] = (byte)(global::sRGB.srgb_to_linear((float)i * 0.003921569f) * 255f + 0.5f);
		}
		for (int j = 0; j < 256; j++)
		{
			global::sRGB.to_srgb[j] = (byte)(global::sRGB.linear_to_srgb((float)j * 0.003921569f) * 255f + 0.5f);
		}
	}

	// Token: 0x06006F54 RID: 28500 RVA: 0x002783AC File Offset: 0x002765AC
	public static float linear_to_srgb(float linear)
	{
		if (float.IsNaN(linear))
		{
			return 0f;
		}
		if (linear > 1f)
		{
			return 1f;
		}
		if (linear < 0f)
		{
			return 0f;
		}
		if (linear < 0.0031308f)
		{
			return 12.92f * linear;
		}
		return 1.055f * Mathf.Pow(linear, 0.41666f) - 0.055f;
	}

	// Token: 0x06006F55 RID: 28501 RVA: 0x0027840C File Offset: 0x0027660C
	public static float srgb_to_linear(float srgb)
	{
		if (srgb <= 0.04045f)
		{
			return srgb / 12.92f;
		}
		return Mathf.Pow((srgb + 0.055f) / 1.055f, 2.4f);
	}

	// Token: 0x04006863 RID: 26723
	public static byte[] to_linear = new byte[256];

	// Token: 0x04006864 RID: 26724
	public static byte[] to_srgb = new byte[256];
}
