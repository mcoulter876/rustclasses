using System;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200139C RID: 5020
	public static class Noise3D
	{
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06007342 RID: 29506 RVA: 0x0028BCC0 File Offset: 0x00289EC0
		public static bool isSupported
		{
			get
			{
				if (!Noise3D.ms_IsSupportedChecked)
				{
					Noise3D.ms_IsSupported = (SystemInfo.graphicsShaderLevel >= 35);
					if (!Noise3D.ms_IsSupported)
					{
						Debug.LogWarning(Noise3D.isNotSupportedString);
					}
					Noise3D.ms_IsSupportedChecked = true;
				}
				return Noise3D.ms_IsSupported;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06007343 RID: 29507 RVA: 0x0028BCF8 File Offset: 0x00289EF8
		public static bool isProperlyLoaded
		{
			get
			{
				return Noise3D.ms_NoiseTexture != null;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06007344 RID: 29508 RVA: 0x0028BD08 File Offset: 0x00289F08
		public static string isNotSupportedString
		{
			get
			{
				return string.Format("3D Noise requires higher shader capabilities (Shader Model 3.5 / OpenGL ES 3.0), which are not available on the current platform: graphicsShaderLevel (current/required) = {0} / {1}", SystemInfo.graphicsShaderLevel, 35);
			}
		}

		// Token: 0x06007345 RID: 29509 RVA: 0x0028BD28 File Offset: 0x00289F28
		[RuntimeInitializeOnLoadMethod]
		private static void OnStartUp()
		{
			Noise3D.LoadIfNeeded();
		}

		// Token: 0x06007346 RID: 29510 RVA: 0x0028BD30 File Offset: 0x00289F30
		public static void LoadIfNeeded()
		{
			if (!Noise3D.isSupported)
			{
				return;
			}
			if (Noise3D.ms_NoiseTexture == null)
			{
				Noise3D.ms_NoiseTexture = Noise3D.LoadTexture3D(Config.Instance.noise3DData, Config.Instance.noise3DSize);
				if (Noise3D.ms_NoiseTexture)
				{
					Noise3D.ms_NoiseTexture.hideFlags = HideFlags.HideAndDontSave;
				}
			}
			Shader.SetGlobalTexture("_VLB_NoiseTex3D", Noise3D.ms_NoiseTexture);
			Shader.SetGlobalVector("_VLB_NoiseGlobal", Config.Instance.globalNoiseParam);
		}

		// Token: 0x06007347 RID: 29511 RVA: 0x0028BDAC File Offset: 0x00289FAC
		private static Texture3D LoadTexture3D(TextAsset textData, int size)
		{
			if (textData == null)
			{
				Debug.LogErrorFormat("Fail to open Noise 3D Data", Array.Empty<object>());
				return null;
			}
			byte[] bytes = textData.bytes;
			Debug.Assert(bytes != null);
			int num = Mathf.Max(0, size * size * size);
			if (bytes.Length != num)
			{
				Debug.LogErrorFormat("Noise 3D Data file has not the proper size {0}x{0}x{0}", new object[]
				{
					size
				});
				return null;
			}
			Texture3D texture3D = new Texture3D(size, size, size, TextureFormat.Alpha8, false);
			Color[] array = new Color[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new Color32(0, 0, 0, bytes[i]);
			}
			texture3D.SetPixels(array);
			texture3D.Apply();
			return texture3D;
		}

		// Token: 0x04006D1B RID: 27931
		private static bool ms_IsSupportedChecked;

		// Token: 0x04006D1C RID: 27932
		private static bool ms_IsSupported;

		// Token: 0x04006D1D RID: 27933
		private static Texture3D ms_NoiseTexture;

		// Token: 0x04006D1E RID: 27934
		private const HideFlags kHideFlags = HideFlags.HideAndDontSave;

		// Token: 0x04006D1F RID: 27935
		private const int kMinShaderLevel = 35;
	}
}
