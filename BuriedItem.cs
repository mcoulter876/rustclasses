using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200046B RID: 1131
public class BuriedItem : Pool.IPooled
{
	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x060038E5 RID: 14565 RVA: 0x001636C8 File Offset: 0x001618C8
	// (set) Token: 0x060038E6 RID: 14566 RVA: 0x001636D0 File Offset: 0x001618D0
	public int? ItemId { get; private set; }

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x060038E7 RID: 14567 RVA: 0x001636DC File Offset: 0x001618DC
	// (set) Token: 0x060038E8 RID: 14568 RVA: 0x001636E4 File Offset: 0x001618E4
	public ulong UID { get; private set; }

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x060038E9 RID: 14569 RVA: 0x001636F0 File Offset: 0x001618F0
	// (set) Token: 0x060038EA RID: 14570 RVA: 0x001636F8 File Offset: 0x001618F8
	public global::ItemOwnershipShare? OwnershipShare { get; private set; }

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x060038EB RID: 14571 RVA: 0x00163704 File Offset: 0x00161904
	// (set) Token: 0x060038EC RID: 14572 RVA: 0x0016370C File Offset: 0x0016190C
	public ulong? SkinId { get; private set; }

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x060038ED RID: 14573 RVA: 0x00163718 File Offset: 0x00161918
	// (set) Token: 0x060038EE RID: 14574 RVA: 0x00163720 File Offset: 0x00161920
	public long ExpiryTime { get; set; }

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x060038EF RID: 14575 RVA: 0x0016372C File Offset: 0x0016192C
	// (set) Token: 0x060038F0 RID: 14576 RVA: 0x00163734 File Offset: 0x00161934
	public Vector2 Location { get; private set; }

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x060038F1 RID: 14577 RVA: 0x00163740 File Offset: 0x00161940
	// (set) Token: 0x060038F2 RID: 14578 RVA: 0x00163748 File Offset: 0x00161948
	public float? Condition { get; private set; }

	// Token: 0x060038F3 RID: 14579 RVA: 0x00163754 File Offset: 0x00161954
	public static global::BuriedItem Create(global::Item item, Vector3 worldPosition, long expiryTime)
	{
		global::BuriedItem buriedItem = Pool.Get<global::BuriedItem>();
		if (buriedItem == null)
		{
			Debug.LogError("Failed to fetch buried item from the pool. Are we out of memory, or is the pool broken?");
			return null;
		}
		if (item.info == null || item.info == null)
		{
			string format = "Tried to create a buried item with an item that has no ItemDefinition! UID: {0}, ItemId: {1}";
			object arg = item.uid;
			global::ItemDefinition info = item.info;
			Debug.LogError(string.Format(format, arg, (info != null) ? new int?(info.itemid) : null));
			Pool.Free<global::BuriedItem>(ref buriedItem);
			return null;
		}
		buriedItem.ItemId = new int?(item.info.itemid);
		buriedItem.ExpiryTime = expiryTime;
		buriedItem.Location = new Vector2(worldPosition.x, worldPosition.z);
		buriedItem.Condition = (item.hasCondition ? new float?(item.condition) : null);
		buriedItem.UID = item.uid.Value;
		if (item.ownershipShares.Count > 0)
		{
			buriedItem.OwnershipShare = new global::ItemOwnershipShare?(item.ownershipShares[0]);
		}
		if (item.skin != 0UL)
		{
			buriedItem.SkinId = new ulong?(item.skin);
		}
		return buriedItem;
	}

	// Token: 0x060038F4 RID: 14580 RVA: 0x0016387C File Offset: 0x00161A7C
	public static global::BuriedItem Create(ProtoBuf.BuriedItems.StoredBuriedItem storedBuriedItem)
	{
		global::BuriedItem buriedItem = Pool.Get<global::BuriedItem>();
		buriedItem.ItemId = new int?(storedBuriedItem.itemId);
		buriedItem.SkinId = new ulong?(storedBuriedItem.skinId);
		buriedItem.Location = storedBuriedItem.location;
		buriedItem.ExpiryTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + storedBuriedItem.expiryTimeDiff;
		buriedItem.Condition = ((storedBuriedItem.condition < 0f) ? null : new float?(storedBuriedItem.condition));
		buriedItem.UID = storedBuriedItem.uid;
		if (storedBuriedItem.ownership != null)
		{
			buriedItem.OwnershipShare = new global::ItemOwnershipShare?(new global::ItemOwnershipShare
			{
				amount = storedBuriedItem.ownership.amount,
				reason = storedBuriedItem.ownership.reason,
				username = storedBuriedItem.ownership.username
			});
		}
		return buriedItem;
	}

	// Token: 0x060038F5 RID: 14581 RVA: 0x00163960 File Offset: 0x00161B60
	public void EnterPool()
	{
		this.ItemId = null;
		this.OwnershipShare = null;
		this.SkinId = null;
	}

	// Token: 0x060038F6 RID: 14582 RVA: 0x0016399C File Offset: 0x00161B9C
	public void LeavePool()
	{
	}
}
