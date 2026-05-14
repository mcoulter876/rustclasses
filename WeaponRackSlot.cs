using System;
using ProtoBuf;
using Rust;

// Token: 0x020008C7 RID: 2247
public class WeaponRackSlot
{
	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x06004BBB RID: 19387 RVA: 0x001B9FC8 File Offset: 0x001B81C8
	// (set) Token: 0x06004BBC RID: 19388 RVA: 0x001B9FD0 File Offset: 0x001B81D0
	public bool Used { get; private set; }

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x06004BBD RID: 19389 RVA: 0x001B9FDC File Offset: 0x001B81DC
	// (set) Token: 0x06004BBE RID: 19390 RVA: 0x001B9FE4 File Offset: 0x001B81E4
	public global::ItemDefinition ItemDef { get; private set; }

	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x06004BBF RID: 19391 RVA: 0x001B9FF0 File Offset: 0x001B81F0
	// (set) Token: 0x06004BC0 RID: 19392 RVA: 0x001B9FF8 File Offset: 0x001B81F8
	public int ClientItemID { get; private set; }

	// Token: 0x170005A6 RID: 1446
	// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x001BA004 File Offset: 0x001B8204
	// (set) Token: 0x06004BC2 RID: 19394 RVA: 0x001BA00C File Offset: 0x001B820C
	public ulong ClientItemSkinID { get; private set; }

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x001BA018 File Offset: 0x001B8218
	// (set) Token: 0x06004BC4 RID: 19396 RVA: 0x001BA020 File Offset: 0x001B8220
	public global::ItemDefinition AmmoItemDef { get; private set; }

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x06004BC5 RID: 19397 RVA: 0x001BA02C File Offset: 0x001B822C
	// (set) Token: 0x06004BC6 RID: 19398 RVA: 0x001BA034 File Offset: 0x001B8234
	public int AmmoItemID { get; private set; }

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x06004BC7 RID: 19399 RVA: 0x001BA040 File Offset: 0x001B8240
	// (set) Token: 0x06004BC8 RID: 19400 RVA: 0x001BA048 File Offset: 0x001B8248
	public int AmmoCount { get; private set; }

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x06004BC9 RID: 19401 RVA: 0x001BA054 File Offset: 0x001B8254
	// (set) Token: 0x06004BCA RID: 19402 RVA: 0x001BA05C File Offset: 0x001B825C
	public int AmmoMax { get; private set; }

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x06004BCB RID: 19403 RVA: 0x001BA068 File Offset: 0x001B8268
	// (set) Token: 0x06004BCC RID: 19404 RVA: 0x001BA070 File Offset: 0x001B8270
	public float Condition { get; private set; }

	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x06004BCD RID: 19405 RVA: 0x001BA07C File Offset: 0x001B827C
	// (set) Token: 0x06004BCE RID: 19406 RVA: 0x001BA084 File Offset: 0x001B8284
	public int InventoryIndex { get; private set; }

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x06004BCF RID: 19407 RVA: 0x001BA090 File Offset: 0x001B8290
	// (set) Token: 0x06004BD0 RID: 19408 RVA: 0x001BA098 File Offset: 0x001B8298
	public int GridSlotIndex { get; private set; }

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x06004BD1 RID: 19409 RVA: 0x001BA0A4 File Offset: 0x001B82A4
	// (set) Token: 0x06004BD2 RID: 19410 RVA: 0x001BA0AC File Offset: 0x001B82AC
	public int Rotation { get; private set; }

	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x06004BD3 RID: 19411 RVA: 0x001BA0B8 File Offset: 0x001B82B8
	// (set) Token: 0x06004BD4 RID: 19412 RVA: 0x001BA0C0 File Offset: 0x001B82C0
	public float ReloadTime { get; private set; }

	// Token: 0x06004BD5 RID: 19413 RVA: 0x001BA0CC File Offset: 0x001B82CC
	public void SetUsed(bool flag)
	{
		this.Used = flag;
	}

	// Token: 0x06004BD6 RID: 19414 RVA: 0x001BA0D8 File Offset: 0x001B82D8
	public WeaponRackItem SaveToProto(global::Item item, WeaponRackItem proto)
	{
		proto.itemID = ((item != null) ? item.info.itemid : 0);
		proto.skinid = ((item != null) ? item.skin : 0UL);
		proto.inventorySlot = this.InventoryIndex;
		proto.gridSlotIndex = this.GridSlotIndex;
		proto.rotation = this.Rotation;
		proto.ammoCount = this.AmmoCount;
		proto.ammoMax = this.AmmoMax;
		proto.ammoID = this.AmmoItemID;
		proto.condition = this.Condition;
		proto.ammoTypes = (int)this.AmmoTypes;
		proto.reloadTime = this.ReloadTime;
		return proto;
	}

	// Token: 0x06004BD7 RID: 19415 RVA: 0x001BA17C File Offset: 0x001B837C
	public void InitFromProto(WeaponRackItem item)
	{
		this.ClientItemID = item.itemID;
		this.ClientItemSkinID = item.skinid;
		this.ItemDef = global::ItemManager.FindItemDefinition(this.ClientItemID);
		this.InventoryIndex = item.inventorySlot;
		this.GridSlotIndex = item.gridSlotIndex;
		this.AmmoCount = item.ammoCount;
		this.AmmoMax = item.ammoMax;
		this.AmmoItemID = item.ammoID;
		this.AmmoItemDef = ((this.AmmoItemID != 0) ? global::ItemManager.FindItemDefinition(this.AmmoItemID) : null);
		this.Condition = item.condition;
		this.Rotation = item.rotation;
		this.AmmoTypes = (AmmoTypes)item.ammoTypes;
		this.ReloadTime = item.reloadTime;
	}

	// Token: 0x06004BD8 RID: 19416 RVA: 0x001BA23C File Offset: 0x001B843C
	public void SetItem(global::Item item, global::ItemDefinition updatedItemDef, int gridCellIndex, int rotation)
	{
		this.InventoryIndex = item.position;
		this.GridSlotIndex = gridCellIndex;
		this.Condition = item.conditionNormalized;
		this.Rotation = rotation;
		this.SetAmmoDetails(item);
		this.ItemDef = updatedItemDef;
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x001BA274 File Offset: 0x001B8474
	public void SetAmmoDetails(global::Item item)
	{
		this.ClearAmmoDetails();
		global::BaseEntity heldEntity = item.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
		if (component == null)
		{
			return;
		}
		this.AmmoItemDef = component.primaryMagazine.ammoType;
		this.AmmoItemID = ((this.AmmoItemDef != null) ? this.AmmoItemDef.itemid : 0);
		this.AmmoCount = component.primaryMagazine.contents;
		this.AmmoMax = component.primaryMagazine.capacity;
		this.AmmoTypes = component.primaryMagazine.definition.ammoTypes;
		this.ReloadTime = component.GetReloadDuration();
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x001BA320 File Offset: 0x001B8520
	private void ClearAmmoDetails()
	{
		this.AmmoItemDef = null;
		this.AmmoTypes = (AmmoTypes)0;
		this.AmmoItemID = 0;
		this.AmmoCount = 0;
		this.AmmoMax = 0;
		this.ReloadTime = 0f;
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x001BA350 File Offset: 0x001B8550
	public bool CanBeReloadedAtWeaponRack()
	{
		if (this.ItemDef == null)
		{
			return false;
		}
		global::WorldModelRackMountConfig forItemDef = global::WorldModelRackMountConfig.GetForItemDef(this.ItemDef);
		return !(forItemDef == null) && forItemDef.CanReloadOnWeaponRack;
	}

	// Token: 0x0400386C RID: 14444
	[InspectorFlags]
	public AmmoTypes AmmoTypes;
}
