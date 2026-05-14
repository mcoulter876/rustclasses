using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012E0 RID: 4832
public class PrefabPool
{
	// Token: 0x170008BB RID: 2235
	// (get) Token: 0x060070B8 RID: 28856 RVA: 0x0027EEE0 File Offset: 0x0027D0E0
	// (set) Token: 0x060070B9 RID: 28857 RVA: 0x0027EEE8 File Offset: 0x0027D0E8
	public string PrefabName { get; private set; }

	// Token: 0x170008BC RID: 2236
	// (get) Token: 0x060070BA RID: 28858 RVA: 0x0027EEF4 File Offset: 0x0027D0F4
	// (set) Token: 0x060070BB RID: 28859 RVA: 0x0027EEFC File Offset: 0x0027D0FC
	public int Missed { get; private set; }

	// Token: 0x170008BD RID: 2237
	// (get) Token: 0x060070BC RID: 28860 RVA: 0x0027EF08 File Offset: 0x0027D108
	// (set) Token: 0x060070BD RID: 28861 RVA: 0x0027EF10 File Offset: 0x0027D110
	public int Pushed { get; private set; }

	// Token: 0x170008BE RID: 2238
	// (get) Token: 0x060070BE RID: 28862 RVA: 0x0027EF1C File Offset: 0x0027D11C
	// (set) Token: 0x060070BF RID: 28863 RVA: 0x0027EF24 File Offset: 0x0027D124
	public int Popped { get; private set; }

	// Token: 0x060070C0 RID: 28864 RVA: 0x0027EF30 File Offset: 0x0027D130
	public PrefabPool(uint prefabId, int targetCapacity)
	{
		this.PrefabName = global::StringPool.Get(prefabId);
		this.TargetCapacity = targetCapacity;
	}

	// Token: 0x170008BF RID: 2239
	// (get) Token: 0x060070C1 RID: 28865 RVA: 0x0027EF58 File Offset: 0x0027D158
	public int Count
	{
		get
		{
			return this.stack.Count;
		}
	}

	// Token: 0x170008C0 RID: 2240
	// (get) Token: 0x060070C2 RID: 28866 RVA: 0x0027EF68 File Offset: 0x0027D168
	// (set) Token: 0x060070C3 RID: 28867 RVA: 0x0027EF70 File Offset: 0x0027D170
	public int TargetCapacity { get; private set; }

	// Token: 0x060070C4 RID: 28868 RVA: 0x0027EF7C File Offset: 0x0027D17C
	public void Push(global::Poolable info)
	{
		int pushed = this.Pushed;
		this.Pushed = pushed + 1;
		this.stack.Push(info);
		info.EnterPool();
	}

	// Token: 0x060070C5 RID: 28869 RVA: 0x0027EFAC File Offset: 0x0027D1AC
	public void Push(GameObject instance)
	{
		global::Poolable component = instance.GetComponent<global::Poolable>();
		this.Push(component);
	}

	// Token: 0x060070C6 RID: 28870 RVA: 0x0027EFC8 File Offset: 0x0027D1C8
	public GameObject Pop(Vector3 pos = default(Vector3), Quaternion rot = default(Quaternion))
	{
		int num;
		while (this.stack.Count > 0)
		{
			global::Poolable poolable = this.stack.Pop();
			num = this.Popped;
			this.Popped = num + 1;
			if (poolable)
			{
				poolable.transform.SetPositionAndRotation(pos, rot);
				poolable.LeavePool();
				return poolable.gameObject;
			}
		}
		num = this.Missed;
		this.Missed = num + 1;
		return null;
	}

	// Token: 0x060070C7 RID: 28871 RVA: 0x0027F034 File Offset: 0x0027D234
	public void Clear()
	{
		foreach (global::Poolable poolable in this.stack)
		{
			if (poolable)
			{
				UnityEngine.Object.Destroy(poolable.gameObject);
			}
		}
		this.stack.Clear();
	}

	// Token: 0x0400692F RID: 26927
	public Stack<global::Poolable> stack = new Stack<global::Poolable>();
}
