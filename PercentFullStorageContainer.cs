using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000817 RID: 2071
public class PercentFullStorageContainer : global::StorageContainer
{
	// Token: 0x06004858 RID: 18520 RVA: 0x001AA344 File Offset: 0x001A8544
	public bool IsFull()
	{
		return this.GetPercentFull() == 1f;
	}

	// Token: 0x06004859 RID: 18521 RVA: 0x001AA354 File Offset: 0x001A8554
	public bool IsEmpty()
	{
		return this.GetPercentFull() == 0f;
	}

	// Token: 0x0600485A RID: 18522 RVA: 0x001AA364 File Offset: 0x001A8564
	protected virtual void OnPercentFullChanged(float newPercentFull)
	{
	}

	// Token: 0x0600485B RID: 18523 RVA: 0x001AA368 File Offset: 0x001A8568
	public float GetPercentFull()
	{
		if (base.isServer)
		{
			float num = 0f;
			if (base.inventory != null)
			{
				foreach (global::Item item in base.inventory.itemList)
				{
					num += (float)item.amount / (float)item.MaxStackable();
				}
				num /= (float)base.inventory.capacity;
			}
			return num;
		}
		return 0f;
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x001AA3F8 File Offset: 0x001A85F8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		SimpleInt simpleInt = info.msg.simpleInt;
	}

	// Token: 0x0600485D RID: 18525 RVA: 0x001AA410 File Offset: 0x001A8610
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.simpleInt = Pool.Get<SimpleInt>();
		info.msg.simpleInt.value = Mathf.CeilToInt(this.GetPercentFull() * 100f);
	}

	// Token: 0x0600485E RID: 18526 RVA: 0x001AA44C File Offset: 0x001A864C
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		float percentFull = this.GetPercentFull();
		if (percentFull != this.prevPercentFull)
		{
			this.OnPercentFullChanged(percentFull);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.prevPercentFull = percentFull;
		}
	}

	// Token: 0x040034C1 RID: 13505
	private float prevPercentFull = -1f;
}
