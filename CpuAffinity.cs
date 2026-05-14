using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch.Models;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000731 RID: 1841
public class CpuAffinity
{
	// Token: 0x060043B8 RID: 17336 RVA: 0x00196754 File Offset: 0x00194954
	public static void Apply()
	{
	}

	// Token: 0x060043B9 RID: 17337 RVA: 0x00196758 File Offset: 0x00194958
	private static void ApplyImpl(Facepunch.Models.Manifest manifest)
	{
		try
		{
			string cpuModel = SystemInfo.processorType;
			ValueTuple<string, int, int> valueTuple = global::CpuAffinity.ReadManifestCoreRanges(manifest).FirstOrDefault(([TupleElementNames(new string[]
			{
				"Cpu",
				"Min",
				"Max"
			})] ValueTuple<string, int, int> r) => cpuModel.Contains(r.Item1, StringComparison.OrdinalIgnoreCase));
			if (valueTuple.Item2 >= 0 && valueTuple.Item3 > valueTuple.Item2)
			{
				ulong num = 0UL;
				for (int i = valueTuple.Item2; i <= valueTuple.Item3; i++)
				{
					num |= 1UL << i;
				}
				if (ConVar.SystemCommands.SetCpuAffinity(num))
				{
					Debug.Log(string.Format("Automatically set CPU affinity to cores {0}-{1} ({2})", valueTuple.Item2, valueTuple.Item3, valueTuple.Item1));
				}
			}
		}
		catch (Exception arg)
		{
			Debug.LogWarning(string.Format("Failed to auto set CPU affinity: {0}", arg));
		}
	}

	// Token: 0x060043BA RID: 17338 RVA: 0x00196824 File Offset: 0x00194A24
	[return: TupleElementNames(new string[]
	{
		"Cpu",
		"Min",
		"Max"
	})]
	private static List<ValueTuple<string, int, int>> ReadManifestCoreRanges(Facepunch.Models.Manifest manifest)
	{
		List<ValueTuple<string, int, int>> list = new List<ValueTuple<string, int, int>>();
		JObject jobject = (manifest != null) ? manifest.Metadata : null;
		JArray jarray = ((jobject != null) ? jobject["PreferredCoreRanges"] : null) as JArray;
		if (jarray == null || jarray.Count <= 0)
		{
			return list;
		}
		foreach (JToken jtoken in jarray)
		{
			JObject jobject2 = jtoken as JObject;
			if (jobject2 != null)
			{
				JToken jtoken2 = jobject2["Cpu"];
				string text = (jtoken2 != null) ? jtoken2.Value<string>() : null;
				JToken jtoken3 = jobject2["Min"];
				int? num = (jtoken3 != null) ? new int?(jtoken3.Value<int>()) : null;
				JToken jtoken4 = jobject2["Max"];
				int? num2 = (jtoken4 != null) ? new int?(jtoken4.Value<int>()) : null;
				if (text != null && num != null && num2 != null)
				{
					list.Add(new ValueTuple<string, int, int>(text, num.Value, num2.Value));
				}
			}
		}
		return list;
	}

	// Token: 0x0400313D RID: 12605
	private static bool _appliedAutoCpuAffinity;
}
