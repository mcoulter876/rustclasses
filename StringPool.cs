using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000FED RID: 4077
public class StringPool
{
	// Token: 0x060069F6 RID: 27126 RVA: 0x00268D38 File Offset: 0x00266F38
	private static void Init()
	{
		if (global::StringPool.initialized)
		{
			return;
		}
		global::StringPool.toString = new Dictionary<uint, string>();
		global::StringPool.toNumber = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
		global::GameManifest gameManifest = FileSystem.Load<global::GameManifest>("Assets/manifest.asset", true);
		uint num = 0U;
		while ((ulong)num < (ulong)((long)gameManifest.pooledStrings.Length))
		{
			string str = gameManifest.pooledStrings[(int)num].str;
			uint hash = gameManifest.pooledStrings[(int)num].hash;
			string text;
			if (global::StringPool.toString.TryGetValue(hash, out text))
			{
				if (str != text)
				{
					Debug.LogWarning(string.Format("Hash collision: {0} already exists in string pool. `{1}` and `{2}` have the same hash.", hash, str, text));
				}
			}
			else
			{
				global::StringPool.toString.Add(hash, str);
				global::StringPool.toNumber.Add(str, hash);
			}
			num += 1U;
		}
		global::StringPool.initialized = true;
		global::StringPool.closest = global::StringPool.Get("closest");
	}

	// Token: 0x060069F7 RID: 27127 RVA: 0x00268E0C File Offset: 0x0026700C
	public static string Get(uint i)
	{
		if (i == 0U)
		{
			return string.Empty;
		}
		global::StringPool.Init();
		string result;
		if (global::StringPool.toString.TryGetValue(i, out result))
		{
			return result;
		}
		Debug.LogWarning("StringPool.GetString - no string for ID" + i.ToString());
		return "";
	}

	// Token: 0x060069F8 RID: 27128 RVA: 0x00268E54 File Offset: 0x00267054
	public static uint Get(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return 0U;
		}
		global::StringPool.Init();
		uint result;
		if (global::StringPool.toNumber.TryGetValue(str, out result))
		{
			return result;
		}
		Debug.LogWarning("StringPool.GetNumber - no number for string " + str);
		return 0U;
	}

	// Token: 0x060069F9 RID: 27129 RVA: 0x00268E94 File Offset: 0x00267094
	public static uint Add(string str)
	{
		uint num = 0U;
		if (!global::StringPool.toNumber.TryGetValue(str, out num))
		{
			num = str.ManifestHash();
			global::StringPool.toString.Add(num, str);
			global::StringPool.toNumber.Add(str, num);
		}
		return num;
	}

	// Token: 0x04005A9A RID: 23194
	public static Dictionary<uint, string> toString;

	// Token: 0x04005A9B RID: 23195
	public static Dictionary<string, uint> toNumber;

	// Token: 0x04005A9C RID: 23196
	private static bool initialized;

	// Token: 0x04005A9D RID: 23197
	public static uint closest;
}
