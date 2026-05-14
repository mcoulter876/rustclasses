using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000AD1 RID: 2769
public static class OnPostNetworkUpdateEx
{
	// Token: 0x06005591 RID: 21905 RVA: 0x001E79CC File Offset: 0x001E5BCC
	public static void BroadcastOnPostNetworkUpdate(this GameObject go, global::BaseEntity entity)
	{
		List<global::IOnPostNetworkUpdate> list = Pool.Get<List<global::IOnPostNetworkUpdate>>();
		go.GetComponentsInChildren<global::IOnPostNetworkUpdate>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnPostNetworkUpdate(entity);
		}
		Pool.FreeUnmanaged<global::IOnPostNetworkUpdate>(ref list);
	}

	// Token: 0x06005592 RID: 21906 RVA: 0x001E7A0C File Offset: 0x001E5C0C
	public static void SendOnPostNetworkUpdate(this GameObject go, global::BaseEntity entity)
	{
		List<global::IOnPostNetworkUpdate> list = Pool.Get<List<global::IOnPostNetworkUpdate>>();
		go.GetComponents<global::IOnPostNetworkUpdate>(list);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].OnPostNetworkUpdate(entity);
		}
		Pool.FreeUnmanaged<global::IOnPostNetworkUpdate>(ref list);
	}
}
