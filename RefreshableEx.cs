using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000AEC RID: 2796
internal static class RefreshableEx
{
	// Token: 0x060055C2 RID: 21954 RVA: 0x001E843C File Offset: 0x001E663C
	public static void BroadcastRefresh(this GameObject go)
	{
		List<global::IRefreshable> list = Pool.Get<List<global::IRefreshable>>();
		go.GetComponentsInChildren<global::IRefreshable>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Refresh();
		}
		Pool.FreeUnmanaged<global::IRefreshable>(ref list);
	}
}
