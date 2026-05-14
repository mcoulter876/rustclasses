using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000AD3 RID: 2771
public static class OnSendNetworkUpdateEx
{
	// Token: 0x06005594 RID: 21908 RVA: 0x001E7A4C File Offset: 0x001E5C4C
	public static void BroadcastOnSendNetworkUpdate(this GameObject go, global::BaseEntity entity)
	{
		List<global::IOnSendNetworkUpdate> list = Pool.Get<List<global::IOnSendNetworkUpdate>>();
		go.GetComponentsInChildren<global::IOnSendNetworkUpdate>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnSendNetworkUpdate(entity);
		}
		Pool.FreeUnmanaged<global::IOnSendNetworkUpdate>(ref list);
	}

	// Token: 0x06005595 RID: 21909 RVA: 0x001E7A8C File Offset: 0x001E5C8C
	public static void SendOnSendNetworkUpdate(this GameObject go, global::BaseEntity entity)
	{
		List<global::IOnSendNetworkUpdate> list = Pool.Get<List<global::IOnSendNetworkUpdate>>();
		go.GetComponents<global::IOnSendNetworkUpdate>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnSendNetworkUpdate(entity);
		}
		Pool.FreeUnmanaged<global::IOnSendNetworkUpdate>(ref list);
	}
}
