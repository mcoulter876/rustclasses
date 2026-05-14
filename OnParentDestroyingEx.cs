using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000ACD RID: 2765
public static class OnParentDestroyingEx
{
	// Token: 0x0600558B RID: 21899 RVA: 0x001E78CC File Offset: 0x001E5ACC
	public static void BroadcastOnParentDestroying(this GameObject go)
	{
		List<global::IOnParentDestroying> list = Pool.Get<List<global::IOnParentDestroying>>();
		go.GetComponentsInChildren<global::IOnParentDestroying>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnParentDestroying();
		}
		Pool.FreeUnmanaged<global::IOnParentDestroying>(ref list);
	}

	// Token: 0x0600558C RID: 21900 RVA: 0x001E790C File Offset: 0x001E5B0C
	public static void SendOnParentDestroying(this GameObject go)
	{
		List<global::IOnParentDestroying> list = Pool.Get<List<global::IOnParentDestroying>>();
		go.GetComponents<global::IOnParentDestroying>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnParentDestroying();
		}
		Pool.FreeUnmanaged<global::IOnParentDestroying>(ref list);
	}
}
