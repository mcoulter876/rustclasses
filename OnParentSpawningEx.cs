using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000ACF RID: 2767
public static class OnParentSpawningEx
{
	// Token: 0x0600558E RID: 21902 RVA: 0x001E794C File Offset: 0x001E5B4C
	public static void BroadcastOnParentSpawning(this GameObject go)
	{
		List<global::IOnParentSpawning> list = Pool.Get<List<global::IOnParentSpawning>>();
		go.GetComponentsInChildren<global::IOnParentSpawning>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnParentSpawning();
		}
		Pool.FreeUnmanaged<global::IOnParentSpawning>(ref list);
	}

	// Token: 0x0600558F RID: 21903 RVA: 0x001E798C File Offset: 0x001E5B8C
	public static void SendOnParentSpawning(this GameObject go)
	{
		List<global::IOnParentSpawning> list = Pool.Get<List<global::IOnParentSpawning>>();
		go.GetComponents<global::IOnParentSpawning>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnParentSpawning();
		}
		Pool.FreeUnmanaged<global::IOnParentSpawning>(ref list);
	}
}
