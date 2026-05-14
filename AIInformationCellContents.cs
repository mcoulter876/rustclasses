using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F0 RID: 1264
public class AIInformationCellContents<T> where T : global::AIPoint
{
	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x06003BB8 RID: 15288 RVA: 0x0016E104 File Offset: 0x0016C304
	public int Count
	{
		get
		{
			return this.Items.Count;
		}
	}

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x0016E114 File Offset: 0x0016C314
	public bool Empty
	{
		get
		{
			return this.Items.Count == 0;
		}
	}

	// Token: 0x06003BBA RID: 15290 RVA: 0x0016E124 File Offset: 0x0016C324
	public void Init(Bounds cellBounds, GameObject root)
	{
		this.Clear();
		foreach (T t in root.GetComponentsInChildren<T>(true))
		{
			if (cellBounds.Contains(t.gameObject.transform.position))
			{
				this.Add(t);
			}
		}
	}

	// Token: 0x06003BBB RID: 15291 RVA: 0x0016E17C File Offset: 0x0016C37C
	public void Clear()
	{
		this.Items.Clear();
	}

	// Token: 0x06003BBC RID: 15292 RVA: 0x0016E18C File Offset: 0x0016C38C
	public void Add(T item)
	{
		this.Items.Add(item);
	}

	// Token: 0x06003BBD RID: 15293 RVA: 0x0016E19C File Offset: 0x0016C39C
	public void Remove(T item)
	{
		this.Items.Remove(item);
	}

	// Token: 0x040026BA RID: 9914
	public HashSet<T> Items = new HashSet<T>();
}
