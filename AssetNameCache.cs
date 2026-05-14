using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000FAC RID: 4012
public static class AssetNameCache
{
	// Token: 0x0600693D RID: 26941 RVA: 0x00265740 File Offset: 0x00263940
	private static string LookupName(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string name;
		if (!global::AssetNameCache.mixed.TryGetValue(obj, out name))
		{
			name = obj.name;
			global::AssetNameCache.mixed.Add(obj, name);
		}
		return name;
	}

	// Token: 0x0600693E RID: 26942 RVA: 0x00265780 File Offset: 0x00263980
	private static string LookupNameLower(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string text;
		if (!global::AssetNameCache.lower.TryGetValue(obj, out text))
		{
			text = obj.name.ToLower();
			global::AssetNameCache.lower.Add(obj, text);
		}
		return text;
	}

	// Token: 0x0600693F RID: 26943 RVA: 0x002657C4 File Offset: 0x002639C4
	private static string LookupNameUpper(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string text;
		if (!global::AssetNameCache.upper.TryGetValue(obj, out text))
		{
			text = obj.name.ToUpper();
			global::AssetNameCache.upper.Add(obj, text);
		}
		return text;
	}

	// Token: 0x06006940 RID: 26944 RVA: 0x00265808 File Offset: 0x00263A08
	public static string GetName(this PhysicMaterial mat)
	{
		return global::AssetNameCache.LookupName(mat);
	}

	// Token: 0x06006941 RID: 26945 RVA: 0x00265810 File Offset: 0x00263A10
	public static string GetNameLower(this PhysicMaterial mat)
	{
		return global::AssetNameCache.LookupNameLower(mat);
	}

	// Token: 0x06006942 RID: 26946 RVA: 0x00265818 File Offset: 0x00263A18
	public static string GetNameUpper(this PhysicMaterial mat)
	{
		return global::AssetNameCache.LookupNameUpper(mat);
	}

	// Token: 0x06006943 RID: 26947 RVA: 0x00265820 File Offset: 0x00263A20
	public static string GetName(this Material mat)
	{
		return global::AssetNameCache.LookupName(mat);
	}

	// Token: 0x06006944 RID: 26948 RVA: 0x00265828 File Offset: 0x00263A28
	public static string GetNameLower(this Material mat)
	{
		return global::AssetNameCache.LookupNameLower(mat);
	}

	// Token: 0x06006945 RID: 26949 RVA: 0x00265830 File Offset: 0x00263A30
	public static string GetNameUpper(this Material mat)
	{
		return global::AssetNameCache.LookupNameUpper(mat);
	}

	// Token: 0x04005918 RID: 22808
	private static Dictionary<UnityEngine.Object, string> mixed = new Dictionary<UnityEngine.Object, string>();

	// Token: 0x04005919 RID: 22809
	private static Dictionary<UnityEngine.Object, string> lower = new Dictionary<UnityEngine.Object, string>();

	// Token: 0x0400591A RID: 22810
	private static Dictionary<UnityEngine.Object, string> upper = new Dictionary<UnityEngine.Object, string>();
}
