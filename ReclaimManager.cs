using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000AB7 RID: 2743
public class ReclaimManager : global::BaseEntity
{
	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x06005536 RID: 21814 RVA: 0x001E58F0 File Offset: 0x001E3AF0
	public static global::ReclaimManager instance
	{
		get
		{
			return global::ReclaimManager._instance;
		}
	}

	// Token: 0x06005537 RID: 21815 RVA: 0x001E58F8 File Offset: 0x001E3AF8
	public int AddPlayerReclaim(ulong victimID, List<global::Item> belt, List<global::Item> wear, List<global::Item> main, List<global::Item> backpack)
	{
		global::ReclaimManager.PlayerReclaimEntry orCreateReclaim = this.GetOrCreateReclaim(victimID);
		if (belt != null)
		{
			foreach (global::Item item in belt)
			{
				item.MoveToContainer(orCreateReclaim.beltInventory, -1, true, false, null, true);
			}
		}
		if (wear != null)
		{
			foreach (global::Item item2 in wear)
			{
				item2.MoveToContainer(orCreateReclaim.wearInventory, -1, true, false, null, true);
			}
		}
		if (main != null)
		{
			foreach (global::Item item3 in main)
			{
				item3.MoveToContainer(orCreateReclaim.mainInventory, -1, true, false, null, true);
			}
		}
		if (backpack != null)
		{
			foreach (global::Item item4 in backpack)
			{
				item4.MoveToContainer(orCreateReclaim.backpackInventory, -1, true, false, null, true);
			}
		}
		this.lastReclaimID++;
		orCreateReclaim.victimID = victimID;
		orCreateReclaim.id = this.lastReclaimID;
		orCreateReclaim.timeAlive = 0f;
		return orCreateReclaim.id;
	}

	// Token: 0x06005538 RID: 21816 RVA: 0x001E5A6C File Offset: 0x001E3C6C
	public void DoCleanup()
	{
		List<global::ReclaimManager.PlayerReclaimEntry> list = Pool.Get<List<global::ReclaimManager.PlayerReclaimEntry>>();
		foreach (global::ReclaimManager.PlayerReclaimEntry playerReclaimEntry in this.entries.Values)
		{
			if (!playerReclaimEntry.HasItems() || playerReclaimEntry.timeAlive / 60f > global::ReclaimManager.reclaim_expire_minutes)
			{
				list.Add(playerReclaimEntry);
			}
		}
		foreach (global::ReclaimManager.PlayerReclaimEntry entry in list)
		{
			this.RemoveEntry(entry);
		}
		Pool.Free<global::ReclaimManager.PlayerReclaimEntry>(ref list, false);
	}

	// Token: 0x06005539 RID: 21817 RVA: 0x001E5B2C File Offset: 0x001E3D2C
	public void TickEntries()
	{
		float num = Time.realtimeSinceStartup - this.lastTickTime;
		foreach (global::ReclaimManager.PlayerReclaimEntry playerReclaimEntry in this.entries.Values)
		{
			playerReclaimEntry.timeAlive += num;
		}
		this.lastTickTime = Time.realtimeSinceStartup;
		this.DoCleanup();
	}

	// Token: 0x0600553A RID: 21818 RVA: 0x001E5BA8 File Offset: 0x001E3DA8
	public bool HasReclaims(ulong playerID)
	{
		return this.entries.ContainsKey(playerID);
	}

	// Token: 0x0600553B RID: 21819 RVA: 0x001E5BB8 File Offset: 0x001E3DB8
	public global::ReclaimManager.PlayerReclaimEntry GetReclaim(ulong victimId)
	{
		global::ReclaimManager.PlayerReclaimEntry result;
		this.entries.TryGetValue(victimId, out result);
		return result;
	}

	// Token: 0x0600553C RID: 21820 RVA: 0x001E5BD8 File Offset: 0x001E3DD8
	public global::ReclaimManager.PlayerReclaimEntry GetOrCreateReclaim(ulong victimId)
	{
		global::ReclaimManager.PlayerReclaimEntry playerReclaimEntry = this.GetReclaim(victimId);
		if (playerReclaimEntry == null)
		{
			playerReclaimEntry = Pool.Get<global::ReclaimManager.PlayerReclaimEntry>();
			playerReclaimEntry.victimID = victimId;
			this.entries.Add(victimId, playerReclaimEntry);
		}
		return playerReclaimEntry;
	}

	// Token: 0x0600553D RID: 21821 RVA: 0x001E5C0C File Offset: 0x001E3E0C
	public void RemoveEntry(global::ReclaimManager.PlayerReclaimEntry entry)
	{
		this.entries.Remove(entry.victimID);
		Pool.Free<global::ReclaimManager.PlayerReclaimEntry>(ref entry);
	}

	// Token: 0x0600553E RID: 21822 RVA: 0x001E5C28 File Offset: 0x001E3E28
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.reclaimManager != null)
		{
			this.lastReclaimID = info.msg.reclaimManager.lastReclaimID;
			foreach (ProtoBuf.ReclaimManager.ReclaimInfo reclaimInfo in info.msg.reclaimManager.reclaimEntries)
			{
				global::ReclaimManager.PlayerReclaimEntry orCreateReclaim = this.GetOrCreateReclaim(reclaimInfo.victimID);
				orCreateReclaim.victimID = reclaimInfo.victimID;
				orCreateReclaim.id = reclaimInfo.reclaimId;
				orCreateReclaim.mainInventory.Load(reclaimInfo.mainInventory);
				orCreateReclaim.wearInventory.Load(reclaimInfo.wearInventory);
				orCreateReclaim.beltInventory.Load(reclaimInfo.beltInventory);
				orCreateReclaim.backpackInventory.Load(reclaimInfo.backpackInventory);
			}
		}
	}

	// Token: 0x0600553F RID: 21823 RVA: 0x001E5D20 File Offset: 0x001E3F20
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.reclaimManager = Pool.Get<ProtoBuf.ReclaimManager>();
			info.msg.reclaimManager.reclaimEntries = Pool.Get<List<ProtoBuf.ReclaimManager.ReclaimInfo>>();
			info.msg.reclaimManager.lastReclaimID = this.lastReclaimID;
			foreach (global::ReclaimManager.PlayerReclaimEntry playerReclaimEntry in this.entries.Values)
			{
				ProtoBuf.ReclaimManager.ReclaimInfo reclaimInfo = Pool.Get<ProtoBuf.ReclaimManager.ReclaimInfo>();
				reclaimInfo.victimID = playerReclaimEntry.victimID;
				reclaimInfo.reclaimId = playerReclaimEntry.id;
				reclaimInfo.mainInventory = playerReclaimEntry.mainInventory.Save(true);
				reclaimInfo.wearInventory = playerReclaimEntry.wearInventory.Save(true);
				reclaimInfo.beltInventory = playerReclaimEntry.beltInventory.Save(true);
				reclaimInfo.backpackInventory = playerReclaimEntry.backpackInventory.Save(true);
				info.msg.reclaimManager.reclaimEntries.Add(reclaimInfo);
			}
		}
	}

	// Token: 0x06005540 RID: 21824 RVA: 0x001E5E40 File Offset: 0x001E4040
	public override void ServerInit()
	{
		global::ReclaimManager._instance = this;
		base.ServerInit();
		base.InvokeRepeating(new Action(this.TickEntries), 1f, 60f);
	}

	// Token: 0x06005541 RID: 21825 RVA: 0x001E5E6C File Offset: 0x001E406C
	internal override void DoServerDestroy()
	{
		global::ReclaimManager._instance = null;
		base.DoServerDestroy();
	}

	// Token: 0x040042FE RID: 17150
	private const int defaultReclaims = 128;

	// Token: 0x040042FF RID: 17151
	private const int reclaimSlotCount = 40;

	// Token: 0x04004300 RID: 17152
	public static string ReclaimCorpsePrefab = "assets/prefabs/misc/item drop/item_drop_backpack.prefab";

	// Token: 0x04004301 RID: 17153
	private int lastReclaimID;

	// Token: 0x04004302 RID: 17154
	[ServerVar]
	public static float reclaim_expire_minutes = 120f;

	// Token: 0x04004303 RID: 17155
	private static global::ReclaimManager _instance;

	// Token: 0x04004304 RID: 17156
	private Dictionary<ulong, global::ReclaimManager.PlayerReclaimEntry> entries = new Dictionary<ulong, global::ReclaimManager.PlayerReclaimEntry>();

	// Token: 0x04004305 RID: 17157
	private float lastTickTime;

	// Token: 0x02000AB8 RID: 2744
	public class PlayerReclaimEntry : Pool.IPooled
	{
		// Token: 0x06005544 RID: 21828 RVA: 0x001E5EA8 File Offset: 0x001E40A8
		public bool HasItems()
		{
			return (this.mainInventory != null && this.mainInventory.itemList.Count > 0) || (this.wearInventory != null && this.wearInventory.itemList.Count > 0) || (this.beltInventory != null && this.beltInventory.itemList.Count > 0) || (this.backpackInventory != null && this.backpackInventory.itemList.Count > 0);
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x001E5F28 File Offset: 0x001E4128
		private global::ItemContainer CreateContainer()
		{
			global::ItemContainer itemContainer = Pool.Get<global::ItemContainer>();
			itemContainer.entityOwner = global::ReclaimManager.instance;
			itemContainer.allowedContents = global::ItemContainer.ContentsType.Generic;
			itemContainer.SetOnlyAllowedItem(null);
			itemContainer.maxStackSize = 0;
			itemContainer.containerVolume = 10;
			itemContainer.ServerInitialize(null, 40);
			itemContainer.canAcceptItem = null;
			itemContainer.GiveUID();
			return itemContainer;
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x001E5F78 File Offset: 0x001E4178
		void Pool.IPooled.LeavePool()
		{
			this.mainInventory = this.CreateContainer();
			this.wearInventory = this.CreateContainer();
			this.beltInventory = this.CreateContainer();
			this.backpackInventory = this.CreateContainer();
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x001E5FAC File Offset: 0x001E41AC
		void Pool.IPooled.EnterPool()
		{
			this.timeAlive = 0f;
			this.id = -2;
			Pool.Free<global::ItemContainer>(ref this.mainInventory);
			Pool.Free<global::ItemContainer>(ref this.wearInventory);
			Pool.Free<global::ItemContainer>(ref this.beltInventory);
			Pool.Free<global::ItemContainer>(ref this.backpackInventory);
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x001E5FF8 File Offset: 0x001E41F8
		public void GiveToPlayer(global::BasePlayer player)
		{
			this.wearInventory.MoveAllItems(player.inventory.containerWear);
			this.beltInventory.MoveAllItems(player.inventory.containerBelt);
			this.mainInventory.MoveAllItems(player.inventory.containerMain);
			if (this.backpackInventory.itemList.Count > 0)
			{
				global::Item backpackWithInventory = player.inventory.GetBackpackWithInventory();
				if (backpackWithInventory != null)
				{
					this.backpackInventory.MoveAllItems(backpackWithInventory.contents);
				}
				if (this.backpackInventory.itemList.Count > 0)
				{
					this.backpackInventory.MoveAllItems(player.inventory.containerMain);
				}
				if (this.backpackInventory.itemList.Count > 0)
				{
					this.backpackInventory.MoveAllItems(player.inventory.containerBelt);
				}
			}
			if (this.wearInventory.itemList.Count + this.beltInventory.itemList.Count + this.mainInventory.itemList.Count + this.backpackInventory.itemList.Count > 0)
			{
				global::ItemContainer.Drop("assets/prefabs/misc/item drop/item_drop_backpack.prefab", player.GetDropPosition(), default(Quaternion), new global::ItemContainer[]
				{
					this.wearInventory,
					this.beltInventory,
					this.mainInventory,
					this.backpackInventory
				});
			}
		}

		// Token: 0x04004306 RID: 17158
		public float timeAlive;

		// Token: 0x04004307 RID: 17159
		public int id;

		// Token: 0x04004308 RID: 17160
		public ulong victimID;

		// Token: 0x04004309 RID: 17161
		public global::ItemContainer mainInventory;

		// Token: 0x0400430A RID: 17162
		public global::ItemContainer wearInventory;

		// Token: 0x0400430B RID: 17163
		public global::ItemContainer beltInventory;

		// Token: 0x0400430C RID: 17164
		public global::ItemContainer backpackInventory;
	}
}
