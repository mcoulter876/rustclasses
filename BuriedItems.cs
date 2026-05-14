using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using Spatial;
using UnityEngine;

// Token: 0x0200046C RID: 1132
public class BuriedItems : global::PointEntity
{
	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x060038F8 RID: 14584 RVA: 0x001639A8 File Offset: 0x00161BA8
	// (set) Token: 0x060038F9 RID: 14585 RVA: 0x001639B0 File Offset: 0x00161BB0
	public static global::BuriedItems Instance { get; private set; }

	// Token: 0x060038FA RID: 14586 RVA: 0x001639B8 File Offset: 0x00161BB8
	public override void ServerInit()
	{
		base.ServerInit();
		this.Clear();
		global::BuriedItems.Instance = this;
	}

	// Token: 0x060038FB RID: 14587 RVA: 0x001639CC File Offset: 0x00161BCC
	public void Register(global::Item item, Vector3 worldPosition)
	{
		if (item == null || !item.uid.IsValid)
		{
			return;
		}
		if (!item.info.allowBurying)
		{
			return;
		}
		if (global::BuriedItems.Random.NextDouble() > (double)global::BuriedItems.buryItemChance)
		{
			return;
		}
		if (this.itemExpiryTracking.Count >= global::BuriedItems.maxBuriedItems)
		{
			return;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)global::BuriedItems.expiryTime);
		long num = DateTimeOffset.UtcNow.Add(timeSpan).ToUnixTimeMilliseconds();
		global::BuriedItem buriedItem = global::BuriedItem.Create(item, worldPosition, num);
		if (buriedItem == null)
		{
			return;
		}
		this.Add(buriedItem);
	}

	// Token: 0x060038FC RID: 14588 RVA: 0x00163A5C File Offset: 0x00161C5C
	private void Add(global::BuriedItem buriedItem)
	{
		this.HandleDuplicateExpiryTimes(buriedItem);
		if (this.itemExpiryTracking.TryAdd(buriedItem.ExpiryTime, buriedItem))
		{
			this.grid.Add(buriedItem, buriedItem.Location.x, buriedItem.Location.y);
			this.uidItemMapping.Add(buriedItem.UID, buriedItem);
			return;
		}
		Debug.LogError(string.Format("Failed to add buried item with expiry time {0} to the expiry tracking list, retrying.", buriedItem.ExpiryTime));
		this.Add(buriedItem);
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x00163ADC File Offset: 0x00161CDC
	private void HandleDuplicateExpiryTimes(global::BuriedItem buriedItem)
	{
		long num = buriedItem.ExpiryTime;
		if (this.lastExpiryTime != null && this.lastExpiryTime.Value.Item1 == num)
		{
			long num2 = this.lastExpiryTime.Value.Item2 + 1L;
			while (this.itemExpiryTracking.ContainsKey(num2))
			{
				num2 += 1L;
			}
			this.lastExpiryTime = new ValueTuple<long, long>?(new ValueTuple<long, long>(num, num2));
			buriedItem.ExpiryTime = num2;
			return;
		}
		this.lastExpiryTime = new ValueTuple<long, long>?(new ValueTuple<long, long>(num, num));
	}

	// Token: 0x060038FE RID: 14590 RVA: 0x00163B68 File Offset: 0x00161D68
	private void PruneExpiredItems()
	{
		if (this.itemExpiryTracking.Count == 0)
		{
			return;
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (this.itemExpiryTracking.Values[0].ExpiryTime <= num)
		{
			using (PooledList<global::BuriedItem> pooledList = Pool.Get<PooledList<global::BuriedItem>>())
			{
				foreach (KeyValuePair<long, global::BuriedItem> keyValuePair in this.itemExpiryTracking)
				{
					long num2;
					global::BuriedItem buriedItem;
					keyValuePair.Deconstruct(out num2, out buriedItem);
					long num3 = num2;
					global::BuriedItem item = buriedItem;
					if (num3 > num)
					{
						break;
					}
					pooledList.Add(item);
				}
				if (pooledList.Count > 0)
				{
					if (pooledList.Count == this.itemExpiryTracking.Count)
					{
						this.itemExpiryTracking.Clear();
					}
					foreach (global::BuriedItem buriedItem2 in pooledList)
					{
						this.UnregisterItem(buriedItem2);
					}
				}
			}
		}
	}

	// Token: 0x060038FF RID: 14591 RVA: 0x00163C88 File Offset: 0x00161E88
	private void UnregisterItem(global::BuriedItem buriedItem)
	{
		this.grid.Remove(buriedItem);
		this.itemExpiryTracking.Remove(buriedItem.ExpiryTime);
		this.uidItemMapping.Remove(buriedItem.UID);
		Pool.Free<global::BuriedItem>(ref buriedItem);
	}

	// Token: 0x06003900 RID: 14592 RVA: 0x00163CC4 File Offset: 0x00161EC4
	public void UnregisterItem(ulong itemUid)
	{
		global::BuriedItem buriedItem;
		if (itemUid == 0UL || !this.uidItemMapping.TryGetValue(itemUid, out buriedItem))
		{
			Debug.LogError(string.Format("Couldn't find buried item with ID {0}", itemUid));
			return;
		}
		this.UnregisterItem(buriedItem);
	}

	// Token: 0x06003901 RID: 14593 RVA: 0x00163D04 File Offset: 0x00161F04
	public void Clear()
	{
		this.uidItemMapping.Clear();
		foreach (global::BuriedItem buriedItem in this.itemExpiryTracking.Values)
		{
			Pool.Free<global::BuriedItem>(ref buriedItem);
		}
		this.itemExpiryTracking.Clear();
		this.grid = new Grid<global::BuriedItem>(128, 8096f);
		this.lastExpiryTime = null;
	}

	// Token: 0x06003902 RID: 14594 RVA: 0x00163D90 File Offset: 0x00161F90
	public void DoUpdate()
	{
		this.PruneExpiredItems();
	}

	// Token: 0x06003903 RID: 14595 RVA: 0x00163D98 File Offset: 0x00161F98
	public void AddItems(List<global::DiggableEntityLoot.ItemEntry> items, Vector3 digWorldPos)
	{
		List<global::BuriedItem> list = Pool.Get<List<global::BuriedItem>>();
		this.grid.Query(digWorldPos.x, digWorldPos.z, 64f, list);
		foreach (global::BuriedItem buriedItem in list)
		{
			if (buriedItem.ItemId != null)
			{
				items.Add(new global::DiggableEntityLoot.ItemEntry
				{
					Item = global::ItemManager.FindItemDefinition(buriedItem.ItemId.Value),
					Skin = buriedItem.SkinId.GetValueOrDefault(),
					Min = 1,
					Max = 1,
					Weight = global::BuriedItems.buriedItemWeight,
					Condition = buriedItem.Condition,
					UID = new ulong?(buriedItem.UID),
					Owner = buriedItem.OwnershipShare
				});
			}
		}
		Pool.Free<global::BuriedItem>(ref list, false);
	}

	// Token: 0x06003904 RID: 14596 RVA: 0x00163EAC File Offset: 0x001620AC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			return;
		}
		ProtoBuf.BuriedItems buriedItems = Pool.Get<ProtoBuf.BuriedItems>();
		buriedItems.buriedItems = Pool.Get<List<ProtoBuf.BuriedItems.StoredBuriedItem>>();
		foreach (global::BuriedItem buriedItem in this.itemExpiryTracking.Values)
		{
			if (buriedItem.ItemId != null)
			{
				ProtoBuf.BuriedItems.StoredBuriedItem storedBuriedItem = Pool.Get<ProtoBuf.BuriedItems.StoredBuriedItem>();
				storedBuriedItem.itemId = buriedItem.ItemId.Value;
				storedBuriedItem.skinId = buriedItem.SkinId.GetValueOrDefault();
				storedBuriedItem.expiryTimeDiff = buriedItem.ExpiryTime - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				storedBuriedItem.location = buriedItem.Location;
				storedBuriedItem.condition = ((buriedItem.Condition != null) ? buriedItem.Condition.Value : -1f);
				storedBuriedItem.uid = buriedItem.UID;
				if (buriedItem.OwnershipShare != null)
				{
					ItemOwnershipAmount itemOwnershipAmount = Pool.Get<ItemOwnershipAmount>();
					itemOwnershipAmount.amount = buriedItem.OwnershipShare.Value.amount;
					itemOwnershipAmount.username = buriedItem.OwnershipShare.Value.username;
					itemOwnershipAmount.reason = buriedItem.OwnershipShare.Value.reason;
					storedBuriedItem.ownership = itemOwnershipAmount;
				}
				buriedItems.buriedItems.Add(storedBuriedItem);
			}
		}
		info.msg.buriedItemStorage = buriedItems;
	}

	// Token: 0x06003905 RID: 14597 RVA: 0x00164058 File Offset: 0x00162258
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (!info.fromDisk)
		{
			return;
		}
		if (info.msg.buriedItemStorage == null)
		{
			return;
		}
		this.Clear();
		foreach (ProtoBuf.BuriedItems.StoredBuriedItem storedBuriedItem in info.msg.buriedItemStorage.buriedItems)
		{
			if (storedBuriedItem.uid != 0UL)
			{
				global::BuriedItem buriedItem = global::BuriedItem.Create(storedBuriedItem);
				this.Add(buriedItem);
			}
		}
	}

	// Token: 0x040024CB RID: 9419
	[ServerVar(Help = "Time in seconds before an item expires.")]
	public static float expiryTime = 86400f;

	// Token: 0x040024CC RID: 9420
	private const int CellSize = 128;

	// Token: 0x040024CD RID: 9421
	private const float WorldSize = 8096f;

	// Token: 0x040024CE RID: 9422
	private const float QuerySize = 64f;

	// Token: 0x040024CF RID: 9423
	[ServerVar]
	public static int maxBuriedItems = 32;

	// Token: 0x040024D0 RID: 9424
	[ServerVar(Help = "Metal detector loot weight is 100.")]
	public static int buriedItemWeight = 100;

	// Token: 0x040024D1 RID: 9425
	[ServerVar(Help = "[0.0 to 1.0]")]
	public static float buryItemChance = 0.85f;

	// Token: 0x040024D2 RID: 9426
	private Grid<global::BuriedItem> grid = new Grid<global::BuriedItem>(128, 8096f);

	// Token: 0x040024D3 RID: 9427
	private readonly SortedList<long, global::BuriedItem> itemExpiryTracking = new SortedList<long, global::BuriedItem>(128);

	// Token: 0x040024D4 RID: 9428
	private readonly Dictionary<ulong, global::BuriedItem> uidItemMapping = new Dictionary<ulong, global::BuriedItem>(128);

	// Token: 0x040024D6 RID: 9430
	private static readonly System.Random Random = new System.Random();

	// Token: 0x040024D7 RID: 9431
	[TupleElementNames(new string[]
	{
		"lastExpiryTime",
		"modifiedExpiryTime"
	})]
	private ValueTuple<long, long>? lastExpiryTime;
}
