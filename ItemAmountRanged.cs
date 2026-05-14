using System;
using UnityEngine;

// Token: 0x02000C6F RID: 3183
[Serializable]
public class ItemAmountRanged : global::ItemAmount
{
	// Token: 0x06005C35 RID: 23605 RVA: 0x0020A274 File Offset: 0x00208474
	public override void OnAfterDeserialize()
	{
		base.OnAfterDeserialize();
	}

	// Token: 0x06005C36 RID: 23606 RVA: 0x0020A27C File Offset: 0x0020847C
	public ItemAmountRanged(global::ItemDefinition item = null, float amt = 0f, float max = -1f) : base(item, amt)
	{
		this.maxAmount = max;
	}

	// Token: 0x06005C37 RID: 23607 RVA: 0x0020A298 File Offset: 0x00208498
	public override float GetAmount()
	{
		if (this.maxAmount > 0f && this.maxAmount > this.amount)
		{
			return UnityEngine.Random.Range(this.amount, this.maxAmount);
		}
		return this.amount;
	}

	// Token: 0x04004A9C RID: 19100
	public float maxAmount = -1f;
}
