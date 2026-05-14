using System;
using System.Collections.Generic;
using System.IO;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200075D RID: 1885
public static class AIDesigns
{
	// Token: 0x0600447E RID: 17534 RVA: 0x0019A440 File Offset: 0x00198640
	public static ProtoBuf.AIDesign GetByNameOrInstance(string designName, ProtoBuf.AIDesign entityDesign)
	{
		if (entityDesign != null)
		{
			return entityDesign;
		}
		ProtoBuf.AIDesign byName = global::AIDesigns.GetByName(designName + "_custom");
		if (byName != null)
		{
			return byName;
		}
		return global::AIDesigns.GetByName(designName);
	}

	// Token: 0x0600447F RID: 17535 RVA: 0x0019A470 File Offset: 0x00198670
	public static void RefreshCache(string designName, ProtoBuf.AIDesign design)
	{
		if (!global::AIDesigns.designs.ContainsKey(designName))
		{
			return;
		}
		global::AIDesigns.designs[designName] = design;
	}

	// Token: 0x06004480 RID: 17536 RVA: 0x0019A48C File Offset: 0x0019868C
	private static ProtoBuf.AIDesign GetByName(string designName)
	{
		ProtoBuf.AIDesign aidesign;
		global::AIDesigns.designs.TryGetValue(designName, out aidesign);
		if (aidesign != null)
		{
			return aidesign;
		}
		string text = "cfg/ai/" + designName;
		if (!File.Exists(text))
		{
			return null;
		}
		try
		{
			using (FileStream fileStream = File.Open(text, FileMode.Open))
			{
				aidesign = Pool.Get<ProtoBuf.AIDesign>();
				aidesign.ReadFromStream(fileStream, false, 1048576);
				if (aidesign == null)
				{
					return null;
				}
				global::AIDesigns.designs.Add(designName, aidesign);
			}
		}
		catch (Exception)
		{
			Debug.LogWarning("Error trying to find AI design by name: " + text);
			return null;
		}
		return aidesign;
	}

	// Token: 0x040031E0 RID: 12768
	public const string DesignFolderPath = "cfg/ai/";

	// Token: 0x040031E1 RID: 12769
	private static Dictionary<string, ProtoBuf.AIDesign> designs = new Dictionary<string, ProtoBuf.AIDesign>();
}
