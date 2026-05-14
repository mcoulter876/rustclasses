using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x020006D4 RID: 1748
public static class SystemInfoEx
{
	// Token: 0x060042E4 RID: 17124
	[DllImport("RustNative")]
	private static extern ulong System_GetMemoryUsage();

	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x060042E5 RID: 17125 RVA: 0x001927E8 File Offset: 0x001909E8
	public static int systemMemoryUsed
	{
		get
		{
			return (int)(global::SystemInfoEx.System_GetMemoryUsage() / 1024UL / 1024UL);
		}
	}

	// Token: 0x060042E6 RID: 17126 RVA: 0x00192800 File Offset: 0x00190A00
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
	{
		if (global::SystemInfoEx.supportedRenderTextureFormats == null)
		{
			Array values = Enum.GetValues(typeof(RenderTextureFormat));
			int num = (int)values.GetValue(values.Length - 1);
			global::SystemInfoEx.supportedRenderTextureFormats = new bool[num + 1];
			for (int i = 0; i <= num; i++)
			{
				bool flag = Enum.IsDefined(typeof(RenderTextureFormat), i);
				global::SystemInfoEx.supportedRenderTextureFormats[i] = (flag && SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)i));
			}
		}
		return global::SystemInfoEx.supportedRenderTextureFormats[(int)format];
	}

	// Token: 0x04002FD8 RID: 12248
	private static bool[] supportedRenderTextureFormats;
}
