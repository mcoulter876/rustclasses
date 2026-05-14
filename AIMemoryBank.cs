using System;
using UnityEngine;

// Token: 0x02000765 RID: 1893
public class AIMemoryBank<T>
{
	// Token: 0x0600448D RID: 17549 RVA: 0x0019A8EC File Offset: 0x00198AEC
	public AIMemoryBank(global::MemoryBankType type, int slots)
	{
		this.Init(type, slots);
	}

	// Token: 0x0600448E RID: 17550 RVA: 0x0019A8FC File Offset: 0x00198AFC
	public void Init(global::MemoryBankType type, int slots)
	{
		this.type = type;
		this.slotCount = slots;
		this.slots = new T[this.slotCount];
		this.slotSetTimestamps = new float[this.slotCount];
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x0019A930 File Offset: 0x00198B30
	public void Set(T item, int index)
	{
		if (index < 0 || index >= this.slotCount)
		{
			return;
		}
		this.slots[index] = item;
		this.slotSetTimestamps[index] = Time.realtimeSinceStartup;
	}

	// Token: 0x06004490 RID: 17552 RVA: 0x0019A95C File Offset: 0x00198B5C
	public T Get(int index)
	{
		if (index < 0 || index >= this.slotCount)
		{
			return default(T);
		}
		return this.slots[index];
	}

	// Token: 0x06004491 RID: 17553 RVA: 0x0019A98C File Offset: 0x00198B8C
	public float GetTimeSinceSet(int index)
	{
		if (index < 0 || index >= this.slotCount)
		{
			return 0f;
		}
		return Time.realtimeSinceStartup - this.slotSetTimestamps[index];
	}

	// Token: 0x06004492 RID: 17554 RVA: 0x0019A9B0 File Offset: 0x00198BB0
	public void Remove(int index)
	{
		if (index < 0 || index >= this.slotCount)
		{
			return;
		}
		this.slots[index] = default(T);
	}

	// Token: 0x06004493 RID: 17555 RVA: 0x0019A9E0 File Offset: 0x00198BE0
	public void Clear()
	{
		for (int i = 0; i < 4; i++)
		{
			this.Remove(i);
		}
	}

	// Token: 0x04003218 RID: 12824
	private global::MemoryBankType type;

	// Token: 0x04003219 RID: 12825
	private T[] slots;

	// Token: 0x0400321A RID: 12826
	private float[] slotSetTimestamps;

	// Token: 0x0400321B RID: 12827
	private int slotCount;
}
