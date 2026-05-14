using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Token: 0x020012E1 RID: 4833
public class PrefabPoolCollection
{
	// Token: 0x060070C8 RID: 28872 RVA: 0x0027F0A0 File Offset: 0x0027D2A0
	public PrefabPoolCollection(bool client)
	{
		this.isClient = client;
	}

	// Token: 0x060070C9 RID: 28873 RVA: 0x0027F0BC File Offset: 0x0027D2BC
	public void Push(GameObject instance)
	{
		global::Poolable component = instance.GetComponent<global::Poolable>();
		global::PrefabPool prefabPool;
		if (!this.storage.TryGetValue(component.prefabID, out prefabPool))
		{
			int targetCapacity = this.isClient ? component.ClientCount : component.ServerCount;
			prefabPool = new global::PrefabPool(component.prefabID, targetCapacity);
			this.storage.Add(component.prefabID, prefabPool);
		}
		prefabPool.Push(component);
	}

	// Token: 0x060070CA RID: 28874 RVA: 0x0027F124 File Offset: 0x0027D324
	public GameObject Pop(uint id, Vector3 pos = default(Vector3), Quaternion rot = default(Quaternion))
	{
		global::PrefabPool prefabPool;
		if (this.storage.TryGetValue(id, out prefabPool))
		{
			return prefabPool.Pop(pos, rot);
		}
		return null;
	}

	// Token: 0x060070CB RID: 28875 RVA: 0x0027F14C File Offset: 0x0027D34C
	public void Clear(string filter = null)
	{
		if (string.IsNullOrEmpty(filter))
		{
			using (Dictionary<uint, global::PrefabPool>.Enumerator enumerator = this.storage.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<uint, global::PrefabPool> keyValuePair = enumerator.Current;
					keyValuePair.Value.Clear();
				}
				return;
			}
		}
		foreach (KeyValuePair<uint, global::PrefabPool> keyValuePair2 in this.storage)
		{
			if (global::StringPool.Get(keyValuePair2.Key).Contains(filter, CompareOptions.IgnoreCase))
			{
				keyValuePair2.Value.Clear();
			}
		}
	}

	// Token: 0x04006935 RID: 26933
	public Dictionary<uint, global::PrefabPool> storage = new Dictionary<uint, global::PrefabPool>();

	// Token: 0x04006936 RID: 26934
	private bool isClient;
}
