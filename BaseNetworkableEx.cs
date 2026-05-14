using System;
using UnityEngine;

// Token: 0x020007D3 RID: 2003
public static class BaseNetworkableEx
{
	// Token: 0x060046F4 RID: 18164 RVA: 0x001A28C8 File Offset: 0x001A0AC8
	public static bool IsValid(this global::BaseNetworkable ent)
	{
		return !(ent == null) && ent.net != null;
	}

	// Token: 0x060046F5 RID: 18165 RVA: 0x001A28E0 File Offset: 0x001A0AE0
	public static bool Is<T>(this UnityEngine.Object unityObject, out T castedUnityObject) where T : UnityEngine.Object
	{
		castedUnityObject = default(T);
		if (unityObject == null)
		{
			return false;
		}
		castedUnityObject = (unityObject as T);
		return !(castedUnityObject == null);
	}

	// Token: 0x060046F6 RID: 18166 RVA: 0x001A291C File Offset: 0x001A0B1C
	public static bool IsRealNull(this global::BaseNetworkable ent)
	{
		return ent == null;
	}
}
