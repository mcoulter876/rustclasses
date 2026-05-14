using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000BFA RID: 3066
public class Item : Facepunch.Pool.IPooled
{
	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x06005A19 RID: 23065 RVA: 0x001FF6C4 File Offset: 0x001FD8C4
	// (set) Token: 0x06005A18 RID: 23064 RVA: 0x001FF67C File Offset: 0x001FD87C
	public float condition
	{
		get
		{
			return this._condition;
		}
		set
		{
			float condition = this._condition;
			this._condition = Mathf.Clamp(value, 0f, this.maxCondition);
			if (this.isServer && Mathf.Ceil(value) != Mathf.Ceil(condition))
			{
				this.MarkDirty();
			}
		}
	}

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x06005A1B RID: 23067 RVA: 0x001FF700 File Offset: 0x001FD900
	// (set) Token: 0x06005A1A RID: 23066 RVA: 0x001FF6CC File Offset: 0x001FD8CC
	public float maxCondition
	{
		get
		{
			return this._maxCondition;
		}
		set
		{
			this._maxCondition = Mathf.Clamp(value, 0f, this.info.condition.max);
			if (this.isServer)
			{
				this.MarkDirty();
			}
		}
	}

	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x06005A1C RID: 23068 RVA: 0x001FF708 File Offset: 0x001FD908
	public float maxConditionNormalized
	{
		get
		{
			return this._maxCondition / this.info.condition.max;
		}
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x06005A1D RID: 23069 RVA: 0x001FF724 File Offset: 0x001FD924
	// (set) Token: 0x06005A1E RID: 23070 RVA: 0x001FF744 File Offset: 0x001FD944
	public float conditionNormalized
	{
		get
		{
			if (!this.hasCondition)
			{
				return 1f;
			}
			return this.condition / this.maxCondition;
		}
		set
		{
			if (!this.hasCondition)
			{
				return;
			}
			this.condition = value * this.maxCondition;
		}
	}

	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x06005A1F RID: 23071 RVA: 0x001FF760 File Offset: 0x001FD960
	public bool hasCondition
	{
		get
		{
			return this.info != null && this.info.condition.enabled && this.info.condition.max > 0f;
		}
	}

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x06005A20 RID: 23072 RVA: 0x001FF79C File Offset: 0x001FD99C
	public bool isBroken
	{
		get
		{
			return this.hasCondition && this.condition <= 0f;
		}
	}

	// Token: 0x06005A21 RID: 23073 RVA: 0x001FF7B8 File Offset: 0x001FD9B8
	public void LoseCondition(float amount)
	{
		if (!this.hasCondition)
		{
			return;
		}
		if (ConVar.Debugging.disablecondition)
		{
			return;
		}
		if (Interface.CallHook("IOnLoseCondition", this, amount) != null)
		{
			return;
		}
		float condition = this.condition;
		this.condition -= amount;
		if (ConVar.Global.developer > 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				this.info.shortname,
				" was damaged by: ",
				amount.ToString(),
				"cond is: ",
				this.condition.ToString(),
				"/",
				this.maxCondition.ToString()
			}));
		}
		if (this.condition <= 0f && this.condition < condition)
		{
			this.OnBroken();
		}
	}

	// Token: 0x06005A22 RID: 23074 RVA: 0x001FF888 File Offset: 0x001FDA88
	public void RepairCondition(float amount)
	{
		if (!this.hasCondition)
		{
			return;
		}
		this.condition += amount;
	}

	// Token: 0x06005A23 RID: 23075 RVA: 0x001FF8A4 File Offset: 0x001FDAA4
	public void DoRepair(float maxLossFraction)
	{
		if (!this.hasCondition)
		{
			return;
		}
		if (this.info.condition.maintainMaxCondition)
		{
			maxLossFraction = 0f;
		}
		float num = 1f - this.condition / this.maxCondition;
		maxLossFraction = Mathf.Clamp(maxLossFraction, 0f, this.info.condition.max);
		this.maxCondition *= 1f - maxLossFraction * num;
		this.condition = this.maxCondition;
		global::BaseEntity baseEntity = this.GetHeldEntity();
		if (baseEntity != null)
		{
			baseEntity.SetFlag(global::BaseEntity.Flags.Broken, false, false, true);
		}
		if (ConVar.Global.developer > 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				this.info.shortname,
				" was repaired! new cond is: ",
				this.condition.ToString(),
				"/",
				this.maxCondition.ToString()
			}));
		}
	}

	// Token: 0x06005A24 RID: 23076 RVA: 0x001FF99C File Offset: 0x001FDB9C
	public global::ItemContainer GetRootContainer()
	{
		global::ItemContainer itemContainer = this.parent;
		int num = 0;
		while (itemContainer != null && num <= 8 && itemContainer.parent != null && itemContainer.parent.parent != null)
		{
			itemContainer = itemContainer.parent.parent;
			num++;
		}
		if (num == 8)
		{
			Debug.LogWarning("GetRootContainer failed with 8 iterations");
		}
		return itemContainer;
	}

	// Token: 0x06005A25 RID: 23077 RVA: 0x001FF9F0 File Offset: 0x001FDBF0
	public virtual void OnBroken()
	{
		if (!this.hasCondition)
		{
			return;
		}
		global::BaseEntity baseEntity = this.GetHeldEntity();
		if (baseEntity != null)
		{
			baseEntity.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
		}
		global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
		if (ownerPlayer)
		{
			if (ownerPlayer.GetActiveItem() == this)
			{
				global::Effect.server.Run("assets/bundled/prefabs/fx/item_break.prefab", ownerPlayer, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ActiveItemBroken, false, Array.Empty<string>());
			}
			global::ItemModWearable itemModWearable;
			if (this.info.TryGetComponent<global::ItemModWearable>(out itemModWearable) && ownerPlayer.inventory.containerWear.itemList.Contains(this))
			{
				if (itemModWearable.breakEffect.isValid)
				{
					global::Effect.server.Run(itemModWearable.breakEffect.resourcePath, ownerPlayer, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				}
				else
				{
					global::Effect.server.Run("assets/bundled/prefabs/fx/armor_break.prefab", ownerPlayer, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
		if (this.info.condition.breakEffect != null && this.info.condition.breakEffect.isValid)
		{
			global::BasePlayer playerOwner = this.GetRootContainer().playerOwner;
			if (playerOwner != null)
			{
				global::Effect.server.Run(this.info.condition.breakEffect.resourcePath, playerOwner, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		if ((!this.info.condition.repairable && !this.info.GetComponent<global::ItemModRepair>()) || this.maxCondition <= 5f)
		{
			this.UnloadAmmo();
			this.Remove(0f);
		}
		else if (this.parent != null && this.parent.HasFlag(global::ItemContainer.Flag.NoBrokenItems))
		{
			global::ItemContainer rootContainer = this.GetRootContainer();
			if (rootContainer.HasFlag(global::ItemContainer.Flag.NoBrokenItems))
			{
				this.Remove(0f);
			}
			else
			{
				global::BasePlayer playerOwner2 = rootContainer.playerOwner;
				if (playerOwner2 != null && !this.MoveToContainer(playerOwner2.inventory.containerMain, -1, true, false, null, true))
				{
					this.Drop(playerOwner2.transform.position, playerOwner2.eyes.BodyForward() * 1.5f, default(Quaternion));
				}
			}
		}
		global::ItemModEntity itemModEntity;
		if (this.info.TryGetComponent<global::ItemModEntity>(out itemModEntity) && itemModEntity.destroyEntityWhenBroken)
		{
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
		this.MarkDirty();
	}

	// Token: 0x06005A26 RID: 23078 RVA: 0x001FFC50 File Offset: 0x001FDE50
	void Facepunch.Pool.IPooled.EnterPool()
	{
		this.info = null;
		this.uid = default(ItemId);
		this.dirty = false;
		this.amount = 1;
		this.position = 0;
		this.busyTime = 0f;
		this.removeTime = 0f;
		this.fuel = 0f;
		this.isServer = false;
		this.instanceData = null;
		this.skin = 0UL;
		this.name = null;
		this.streamerName = null;
		this.text = null;
		this.cookTimeLeft = 0f;
		this.radioactivity = 0f;
		this.flags = global::Item.Flag.None;
		if (this.contents != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.contents);
		}
		this.parent = null;
		this.heldEntity = default(global::EntityRef);
		this.worldEnt = default(global::EntityRef);
		this.onCycle = null;
		this.OnDirty = null;
		this._condition = 0f;
		this._maxCondition = 100f;
		if (this.ownershipShares != null)
		{
			Facepunch.Pool.FreeUnmanaged<global::ItemOwnershipShare>(ref this.ownershipShares);
		}
		this.ownershipShares = null;
		this.iconImageId = 0U;
	}

	// Token: 0x06005A27 RID: 23079 RVA: 0x001FFD68 File Offset: 0x001FDF68
	void Facepunch.Pool.IPooled.LeavePool()
	{
	}

	// Token: 0x06005A28 RID: 23080 RVA: 0x001FFD6C File Offset: 0x001FDF6C
	public string GetName(bool? streamerModeOverride = null)
	{
		if (streamerModeOverride == null)
		{
			return this.name;
		}
		if (!streamerModeOverride.Value)
		{
			return this.name;
		}
		return this.streamerName ?? this.name;
	}

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x06005A29 RID: 23081 RVA: 0x001FFDA0 File Offset: 0x001FDFA0
	public int despawnMultiplier
	{
		get
		{
			Rarity rarity = this.info.despawnRarity;
			if (rarity == Rarity.None)
			{
				rarity = this.info.rarity;
			}
			if (!(this.info != null))
			{
				return 1;
			}
			return Mathf.Clamp((rarity - Rarity.Common) * 4, 1, 100);
		}
	}

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x06005A2A RID: 23082 RVA: 0x001FFDE8 File Offset: 0x001FDFE8
	public global::ItemDefinition blueprintTargetDef
	{
		get
		{
			if (!this.IsBlueprint())
			{
				return null;
			}
			return global::ItemManager.FindItemDefinition(this.blueprintTarget);
		}
	}

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x06005A2B RID: 23083 RVA: 0x001FFE00 File Offset: 0x001FE000
	// (set) Token: 0x06005A2C RID: 23084 RVA: 0x001FFE18 File Offset: 0x001FE018
	public int blueprintTarget
	{
		get
		{
			if (this.instanceData == null)
			{
				return 0;
			}
			return this.instanceData.blueprintTarget;
		}
		set
		{
			if (this.instanceData == null)
			{
				this.instanceData = new ProtoBuf.Item.InstanceData();
			}
			this.instanceData.ShouldPool = false;
			this.instanceData.blueprintTarget = value;
		}
	}

	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x06005A2D RID: 23085 RVA: 0x001FFE48 File Offset: 0x001FE048
	// (set) Token: 0x06005A2E RID: 23086 RVA: 0x001FFE50 File Offset: 0x001FE050
	public int blueprintAmount
	{
		get
		{
			return this.amount;
		}
		set
		{
			this.amount = value;
		}
	}

	// Token: 0x06005A2F RID: 23087 RVA: 0x001FFE5C File Offset: 0x001FE05C
	public bool IsBlueprint()
	{
		return this.blueprintTarget != 0;
	}

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06005A30 RID: 23088 RVA: 0x001FFE68 File Offset: 0x001FE068
	// (remove) Token: 0x06005A31 RID: 23089 RVA: 0x001FFEA0 File Offset: 0x001FE0A0
	public event Action<global::Item> OnDirty;

	// Token: 0x06005A32 RID: 23090 RVA: 0x001FFED8 File Offset: 0x001FE0D8
	public bool HasFlag(global::Item.Flag f)
	{
		return (this.flags & f) == f;
	}

	// Token: 0x06005A33 RID: 23091 RVA: 0x001FFEE8 File Offset: 0x001FE0E8
	public void SetFlag(global::Item.Flag f, bool b)
	{
		if (b)
		{
			this.flags |= f;
			return;
		}
		this.flags &= ~f;
	}

	// Token: 0x06005A34 RID: 23092 RVA: 0x001FFF0C File Offset: 0x001FE10C
	public bool IsOn()
	{
		return this.HasFlag(global::Item.Flag.IsOn);
	}

	// Token: 0x06005A35 RID: 23093 RVA: 0x001FFF18 File Offset: 0x001FE118
	public bool IsOnFire()
	{
		return this.HasFlag(global::Item.Flag.OnFire);
	}

	// Token: 0x06005A36 RID: 23094 RVA: 0x001FFF24 File Offset: 0x001FE124
	public bool IsCooking()
	{
		return this.HasFlag(global::Item.Flag.Cooking);
	}

	// Token: 0x06005A37 RID: 23095 RVA: 0x001FFF30 File Offset: 0x001FE130
	public bool IsLocked()
	{
		return this.HasFlag(global::Item.Flag.IsLocked) || (this.parent != null && this.parent.IsLocked());
	}

	// Token: 0x06005A38 RID: 23096 RVA: 0x001FFF54 File Offset: 0x001FE154
	public bool IsRadioactive()
	{
		return this.HasFlag(global::Item.Flag.Radioactive);
	}

	// Token: 0x06005A39 RID: 23097 RVA: 0x001FFF60 File Offset: 0x001FE160
	public bool IsRefrigerated()
	{
		return this.HasFlag(global::Item.Flag.Refrigerated);
	}

	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x06005A3A RID: 23098 RVA: 0x001FFF6C File Offset: 0x001FE16C
	public global::Item parentItem
	{
		get
		{
			if (this.parent == null)
			{
				return null;
			}
			return this.parent.parent;
		}
	}

	// Token: 0x06005A3B RID: 23099 RVA: 0x001FFF84 File Offset: 0x001FE184
	public void MarkDirty()
	{
		this.OnChanged();
		this.dirty = true;
		if (this.parent != null)
		{
			this.parent.MarkDirty();
		}
		if (this.OnDirty != null)
		{
			this.OnDirty(this);
		}
	}

	// Token: 0x06005A3C RID: 23100 RVA: 0x001FFFBC File Offset: 0x001FE1BC
	public void OnChanged()
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnChanged(this);
		}
		if (this.contents != null)
		{
			this.contents.OnChanged();
		}
	}

	// Token: 0x06005A3D RID: 23101 RVA: 0x00200000 File Offset: 0x001FE200
	public void CollectedForCrafting(global::BasePlayer crafter)
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].CollectedForCrafting(this, crafter);
		}
	}

	// Token: 0x06005A3E RID: 23102 RVA: 0x00200034 File Offset: 0x001FE234
	public void ReturnedFromCancelledCraft(global::BasePlayer crafter)
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].ReturnedFromCancelledCraft(this, crafter);
		}
	}

	// Token: 0x06005A3F RID: 23103 RVA: 0x00200068 File Offset: 0x001FE268
	public void Initialize(global::ItemDefinition template)
	{
		this.uid = new ItemId(Network.Net.sv.TakeUID());
		this.condition = (this.maxCondition = this.info.condition.max);
		this.SetRadioactivity(template);
		this.InitializeItemOwnership();
		this.OnItemCreated();
	}

	// Token: 0x06005A40 RID: 23104 RVA: 0x002000BC File Offset: 0x001FE2BC
	public void OnItemCreated()
	{
		this.onCycle = null;
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnItemCreated(this);
		}
	}

	// Token: 0x06005A41 RID: 23105 RVA: 0x002000F4 File Offset: 0x001FE2F4
	public void OnVirginSpawn(global::BasePlayer creatingPlayer = null)
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnVirginItem(this, creatingPlayer);
		}
	}

	// Token: 0x06005A42 RID: 23106 RVA: 0x00200128 File Offset: 0x001FE328
	public float GetDespawnDuration()
	{
		if (this.info.quickDespawn)
		{
			return ConVar.Server.itemdespawn_quick;
		}
		int num = 0;
		if (this.contents != null && this.contents.itemList != null)
		{
			foreach (global::Item item in this.contents.itemList)
			{
				num += item.despawnMultiplier;
			}
		}
		return (float)Mathf.Min(Mathf.Max(this.despawnMultiplier, num), ConVar.Server.itemdespawn_container_max_multiplier) * ConVar.Server.itemdespawn;
	}

	// Token: 0x06005A43 RID: 23107 RVA: 0x002001CC File Offset: 0x001FE3CC
	public void RemoveFromWorld()
	{
		global::BaseEntity worldEntity = this.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		this.SetWorldEntity(null);
		this.OnRemovedFromWorld();
		if (this.contents != null)
		{
			this.contents.OnRemovedFromWorld();
		}
		if (!worldEntity.IsValid())
		{
			return;
		}
		global::WorldItem worldItem = worldEntity as global::WorldItem;
		if (worldItem != null)
		{
			worldItem.RemoveItem();
		}
		worldEntity.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06005A44 RID: 23108 RVA: 0x0020022C File Offset: 0x001FE42C
	public void OnRemovedFromWorld()
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnRemovedFromWorld(this);
		}
	}

	// Token: 0x06005A45 RID: 23109 RVA: 0x0020025C File Offset: 0x001FE45C
	public void RemoveFromContainer()
	{
		if (this.parent == null)
		{
			return;
		}
		this.SetParent(null);
	}

	// Token: 0x06005A46 RID: 23110 RVA: 0x00200270 File Offset: 0x001FE470
	public bool DoItemSlotsConflict(global::Item other)
	{
		return (this.info.occupySlots & other.info.occupySlots) > (global::ItemSlot)0;
	}

	// Token: 0x06005A47 RID: 23111 RVA: 0x0020028C File Offset: 0x001FE48C
	public void AddItemOwnership(string username, string reason, int shareAmount)
	{
		if (this.ownershipShares == null)
		{
			return;
		}
		if (this.ownershipShares.Count > 0)
		{
			for (int i = 0; i < this.ownershipShares.Count; i++)
			{
				global::ItemOwnershipShare itemOwnershipShare = this.ownershipShares[i];
				if (itemOwnershipShare.username == username && itemOwnershipShare.reason == reason)
				{
					itemOwnershipShare.amount += shareAmount;
					this.ownershipShares[i] = itemOwnershipShare;
					shareAmount = 0;
					break;
				}
			}
		}
		if (shareAmount > 0)
		{
			global::ItemOwnershipShare item = new global::ItemOwnershipShare
			{
				username = username,
				reason = reason,
				amount = shareAmount
			};
			this.ownershipShares.Add(item);
		}
		this.MarkDirty();
	}

	// Token: 0x06005A48 RID: 23112 RVA: 0x00200348 File Offset: 0x001FE548
	public void MigrateItemOwnership(global::Item targetItem, int amount)
	{
		if (this.ownershipShares == null || targetItem.ownershipShares == null)
		{
			return;
		}
		this.TransferOwnership(targetItem, amount);
	}

	// Token: 0x06005A49 RID: 23113 RVA: 0x00200364 File Offset: 0x001FE564
	public global::ItemOwnershipShare TakeOwnershipShare()
	{
		if (!this.HasItemOwnership())
		{
			return default(global::ItemOwnershipShare);
		}
		global::ItemOwnershipShare itemOwnershipShare = this.ownershipShares[0];
		itemOwnershipShare.amount--;
		this.ownershipShares[0] = itemOwnershipShare;
		if (itemOwnershipShare.amount <= 0)
		{
			this.ownershipShares.RemoveAt(0);
		}
		return itemOwnershipShare;
	}

	// Token: 0x06005A4A RID: 23114 RVA: 0x002003C0 File Offset: 0x001FE5C0
	public void ReduceItemOwnership(int amount)
	{
		if (this.ownershipShares == null)
		{
			return;
		}
		this.TransferOwnership(null, amount);
	}

	// Token: 0x06005A4B RID: 23115 RVA: 0x002003D4 File Offset: 0x001FE5D4
	private void TransferOwnership(global::Item targetItem, int amount)
	{
		for (int i = this.ownershipShares.Count - 1; i >= 0; i--)
		{
			if (amount <= 0)
			{
				return;
			}
			global::ItemOwnershipShare itemOwnershipShare = this.ownershipShares[i];
			int num = Mathf.Min(itemOwnershipShare.amount, amount);
			if (targetItem != null)
			{
				targetItem.AddItemOwnership(itemOwnershipShare.username, itemOwnershipShare.reason, num);
			}
			amount -= num;
			itemOwnershipShare.amount -= num;
			if (itemOwnershipShare.amount == 0)
			{
				this.ownershipShares.RemoveAt(i);
			}
			else
			{
				this.ownershipShares[i] = itemOwnershipShare;
			}
		}
		this.MarkDirty();
	}

	// Token: 0x06005A4C RID: 23116 RVA: 0x00200468 File Offset: 0x001FE668
	public bool HasItemOwnership()
	{
		return this.ownershipShares != null && this.ownershipShares.Count > 0;
	}

	// Token: 0x06005A4D RID: 23117 RVA: 0x00200484 File Offset: 0x001FE684
	public void AddItemOwnership(global::BasePlayer player, Translate.Phrase reason)
	{
		this.AddItemOwnership((player != null && !player.IsDestroyed) ? player.displayName : "", reason.token, this.amount);
	}

	// Token: 0x06005A4E RID: 23118 RVA: 0x002004B8 File Offset: 0x001FE6B8
	public global::Item SetItemOwnership(global::BasePlayer player, Translate.Phrase reason)
	{
		return this.SetItemOwnership((player != null && !player.IsDestroyed) ? player.displayName : "", reason.token);
	}

	// Token: 0x06005A4F RID: 23119 RVA: 0x002004E4 File Offset: 0x001FE6E4
	public global::Item SetItemOwnership(global::ItemOwnershipShare ownership)
	{
		return this.SetItemOwnership(ownership.username, ownership.reason);
	}

	// Token: 0x06005A50 RID: 23120 RVA: 0x002004F8 File Offset: 0x001FE6F8
	public global::Item SetItemOwnership(global::BasePlayer player, string reason)
	{
		return this.SetItemOwnership((player != null && !player.IsDestroyed) ? player.displayName : "", reason);
	}

	// Token: 0x06005A51 RID: 23121 RVA: 0x00200520 File Offset: 0x001FE720
	public global::Item SetItemOwnership(string username, Translate.Phrase reason)
	{
		return this.SetItemOwnership(username, ((reason != null) ? reason.token : null) ?? "");
	}

	// Token: 0x06005A52 RID: 23122 RVA: 0x00200540 File Offset: 0x001FE740
	public global::Item SetItemOwnership(string username, string reason)
	{
		if (this.ownershipShares == null)
		{
			return this;
		}
		List<global::ItemOwnershipShare> list = this.ownershipShares;
		if (list != null)
		{
			list.Clear();
		}
		this.AddItemOwnership(username, reason, this.amount);
		return this;
	}

	// Token: 0x06005A53 RID: 23123 RVA: 0x0020056C File Offset: 0x001FE76C
	public void InitializeItemOwnership()
	{
		if (this.info == null)
		{
			return;
		}
		if (this.info.SupportsItemOwnership() && this.ownershipShares == null)
		{
			this.ownershipShares = Facepunch.Pool.Get<List<global::ItemOwnershipShare>>();
		}
	}

	// Token: 0x06005A54 RID: 23124 RVA: 0x002005A0 File Offset: 0x001FE7A0
	public void SetParent(global::ItemContainer target)
	{
		if (target == this.parent)
		{
			return;
		}
		if (this.parent != null)
		{
			this.parent.Remove(this);
			this.parent = null;
		}
		if (target == null)
		{
			this.position = 0;
		}
		else
		{
			this.parent = target;
			if (!this.parent.Insert(this))
			{
				this.Remove(0f);
				Debug.LogError("Item.SetParent caused remove - this shouldn't ever happen");
			}
		}
		this.MarkDirty();
		this.RecalulateParentEntity(false);
		if (this.parent != null)
		{
			global::ItemContainer itemContainer = this.parent;
			global::BasePlayer ownerPlayer;
			do
			{
				ownerPlayer = itemContainer.GetOwnerPlayer();
				global::ItemContainer itemContainer2;
				if (itemContainer == null)
				{
					itemContainer2 = null;
				}
				else
				{
					global::Item item = itemContainer.parent;
					itemContainer2 = ((item != null) ? item.parent : null);
				}
				itemContainer = itemContainer2;
			}
			while (itemContainer != null && ownerPlayer == null);
			if (ownerPlayer != null)
			{
				if (!ownerPlayer.enableSaving)
				{
					this.ForbidHeldEntitySaving();
					return;
				}
				this.RestoreHeldEntitySaving();
				return;
			}
		}
		else
		{
			this.RestoreHeldEntitySaving();
		}
	}

	// Token: 0x06005A55 RID: 23125 RVA: 0x00200678 File Offset: 0x001FE878
	public void RecalulateParentEntity(bool children)
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnParentChanged(this);
		}
		if (children && this.contents != null)
		{
			foreach (global::Item item in this.contents.itemList)
			{
				item.RecalulateParentEntity(false);
			}
		}
	}

	// Token: 0x06005A56 RID: 23126 RVA: 0x002006FC File Offset: 0x001FE8FC
	private void ForbidHeldEntitySaving()
	{
		if (this.heldEntity.IsValid(true))
		{
			this.heldEntity.Get(true).EnableSaving(false);
		}
		if (this.contents != null)
		{
			foreach (global::Item item in this.contents.itemList)
			{
				item.ForbidHeldEntitySaving();
			}
		}
	}

	// Token: 0x06005A57 RID: 23127 RVA: 0x0020077C File Offset: 0x001FE97C
	private void RestoreHeldEntitySaving()
	{
		if (this.heldEntity.IsValid(true))
		{
			this.heldEntity.Get(true).RestoreCanSave();
		}
		if (this.contents != null)
		{
			foreach (global::Item item in this.contents.itemList)
			{
				item.RestoreHeldEntitySaving();
			}
		}
	}

	// Token: 0x06005A58 RID: 23128 RVA: 0x002007F8 File Offset: 0x001FE9F8
	public void OnAttacked(global::HitInfo hitInfo)
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnAttacked(this, hitInfo);
		}
	}

	// Token: 0x06005A59 RID: 23129 RVA: 0x0020082C File Offset: 0x001FEA2C
	public global::BaseEntity GetEntityOwner()
	{
		global::ItemContainer itemContainer = this.parent;
		if (itemContainer == null)
		{
			return null;
		}
		return itemContainer.GetEntityOwner(false);
	}

	// Token: 0x06005A5A RID: 23130 RVA: 0x00200840 File Offset: 0x001FEA40
	public bool IsChildContainer(global::ItemContainer c)
	{
		if (this.contents == null)
		{
			return false;
		}
		if (this.contents == c)
		{
			return true;
		}
		using (List<global::Item>.Enumerator enumerator = this.contents.itemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsChildContainer(c))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005A5B RID: 23131 RVA: 0x002008B4 File Offset: 0x001FEAB4
	public bool CanMoveTo(global::ItemContainer newcontainer, int iTargetPos = -1)
	{
		return !this.IsChildContainer(newcontainer) && newcontainer.CanAcceptItem(this, iTargetPos) == global::ItemContainer.CanAcceptResult.CanAccept && iTargetPos < newcontainer.capacity && (this.parent == null || newcontainer != this.parent || iTargetPos != this.position);
	}

	// Token: 0x06005A5C RID: 23132 RVA: 0x00200900 File Offset: 0x001FEB00
	public bool MoveToContainer(global::ItemContainer newcontainer, int iTargetPos = -1, bool allowStack = true, bool ignoreStackLimit = false, global::BasePlayer sourcePlayer = null, bool allowSwap = true)
	{
		bool result;
		using (TimeWarning.New("MoveToContainer", 0))
		{
			global::BasePlayer playerOwner = newcontainer.playerOwner;
			if (playerOwner != null && playerOwner.IsDead() && this.parent != null)
			{
				result = false;
			}
			else
			{
				bool flag = iTargetPos == -1;
				global::ItemContainer itemContainer = this.parent;
				if (iTargetPos == -1)
				{
					if (allowStack && this.info.stackable > 1)
					{
						BufferList<global::Item> bufferList = Facepunch.Pool.Get<BufferList<global::Item>>();
						newcontainer.FindItemsByItemID(this.info.itemid, bufferList);
						foreach (global::Item item in bufferList)
						{
							if (item.position > iTargetPos && item.CanStack(this) && (ignoreStackLimit || item.amount < item.MaxStackable()))
							{
								iTargetPos = item.position;
							}
						}
						Facepunch.Pool.Free<global::Item>(ref bufferList, false);
					}
					if (iTargetPos == -1)
					{
						global::IIdealSlotEntity idealSlotEntity = newcontainer.GetEntityOwner(true) as global::IIdealSlotEntity;
						if (idealSlotEntity != null)
						{
							iTargetPos = idealSlotEntity.GetIdealSlot(sourcePlayer, newcontainer, this);
							if (iTargetPos == -2147483648)
							{
								return false;
							}
						}
					}
					if (iTargetPos == -1)
					{
						if (newcontainer == this.parent)
						{
							return false;
						}
						bool flag2 = newcontainer.HasFlag(global::ItemContainer.Flag.Clothing) && this.info.isWearable;
						global::ItemModWearable itemModWearable = this.info.ItemModWearable;
						for (int i = 0; i < newcontainer.capacity; i++)
						{
							global::Item slot = newcontainer.GetSlot(i);
							if (slot == null)
							{
								if (this.CanMoveTo(newcontainer, i))
								{
									iTargetPos = i;
									break;
								}
							}
							else
							{
								if (flag2 && slot != null && !slot.info.ItemModWearable.CanExistWith(itemModWearable))
								{
									iTargetPos = i;
									break;
								}
								if (newcontainer.HasAvailableSlotsDefined && this.DoItemSlotsConflict(slot))
								{
									iTargetPos = i;
									break;
								}
							}
						}
						if (flag2 && iTargetPos == -1)
						{
							iTargetPos = newcontainer.capacity - 1;
						}
					}
				}
				if (iTargetPos == -1)
				{
					result = false;
				}
				else if (!this.CanMoveTo(newcontainer, iTargetPos))
				{
					result = false;
				}
				else if (iTargetPos >= 0 && newcontainer.SlotTaken(this, iTargetPos))
				{
					global::Item slot2 = newcontainer.GetSlot(iTargetPos);
					if (slot2 == this)
					{
						result = false;
					}
					else
					{
						if (allowStack && slot2 != null)
						{
							int num = slot2.MaxStackable();
							if (slot2.CanStack(this))
							{
								if (ignoreStackLimit)
								{
									num = int.MaxValue;
								}
								if (slot2.amount >= num)
								{
									return false;
								}
								int num2 = Mathf.Min(num - slot2.amount, this.amount);
								slot2.amount += num2;
								if (slot2.instanceData != null && this.instanceData != null && this.info.GetComponent<global::ItemModFoodSpoiling>())
								{
									slot2.instanceData.dataFloat = Mathf.Min(slot2.instanceData.dataFloat, this.instanceData.dataFloat);
								}
								Action<global::Item, int> onItemAddedToStack = newcontainer.onItemAddedToStack;
								if (onItemAddedToStack != null)
								{
									onItemAddedToStack(slot2, num2);
								}
								this.amount -= num2;
								slot2.MarkDirty();
								Interface.CallHook("OnItemStacked", slot2, this, newcontainer, num2);
								this.MarkDirty();
								this.MigrateItemOwnership(slot2, num2);
								if (this.amount <= 0)
								{
									this.RemoveFromWorld();
									this.RemoveFromContainer();
									this.Remove(0f);
									return true;
								}
								if (flag)
								{
									return this.MoveToContainer(newcontainer, -1, allowStack, ignoreStackLimit, sourcePlayer, true);
								}
								return false;
							}
						}
						if (this.parent != null && allowSwap && slot2 != null)
						{
							global::ItemContainer itemContainer2 = this.parent;
							int iTargetPos2 = this.position;
							global::ItemContainer newcontainer2 = slot2.parent;
							int num3 = slot2.position;
							if (!slot2.CanMoveTo(itemContainer2, iTargetPos2))
							{
								result = false;
							}
							else
							{
								if (itemContainer2.maxStackSize > 0 && slot2.amount > itemContainer2.maxStackSize)
								{
									global::Item item2 = slot2.SplitItem(slot2.amount - itemContainer2.maxStackSize);
									if (item2 == null || !item2.MoveToContainer(newcontainer2, -1, false, false, sourcePlayer, false))
									{
										slot2.amount += item2.amount;
										item2.MigrateItemOwnership(slot2, item2.amount);
										item2.Remove(0f);
										return false;
									}
								}
								global::BaseEntity entityOwner = this.GetEntityOwner();
								global::BaseEntity entityOwner2 = slot2.GetEntityOwner();
								this.RemoveFromContainer();
								slot2.RemoveFromContainer();
								this.RemoveConflictingSlots(newcontainer, entityOwner, sourcePlayer);
								slot2.RemoveConflictingSlots(itemContainer2, entityOwner2, sourcePlayer);
								if (!slot2.MoveToContainer(itemContainer2, iTargetPos2, true, false, sourcePlayer, true) || !this.MoveToContainer(newcontainer, iTargetPos, true, false, sourcePlayer, true))
								{
									this.RemoveFromContainer();
									slot2.RemoveFromContainer();
									this.SetParent(itemContainer2);
									this.position = iTargetPos2;
									slot2.SetParent(newcontainer2);
									slot2.position = num3;
									result = true;
								}
								else
								{
									result = true;
								}
							}
						}
						else
						{
							result = false;
						}
					}
				}
				else if (this.parent == newcontainer)
				{
					if (iTargetPos >= 0 && iTargetPos != this.position && !this.parent.SlotTaken(this, iTargetPos))
					{
						Action<global::Item, int, int> onItemPositionChanged = newcontainer.onItemPositionChanged;
						if (onItemPositionChanged != null)
						{
							onItemPositionChanged(this, this.position, iTargetPos);
						}
						this.position = iTargetPos;
						this.MarkDirty();
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else if (newcontainer.maxStackSize > 0 && newcontainer.maxStackSize < this.amount)
				{
					global::Item item3 = this.SplitItem(newcontainer.maxStackSize);
					if (item3 != null && !item3.MoveToContainer(newcontainer, iTargetPos, false, false, sourcePlayer, true) && (itemContainer == null || !item3.MoveToContainer(itemContainer, -1, true, false, sourcePlayer, true)))
					{
						global::DroppedItem droppedItem = item3.Drop(newcontainer.dropPosition, newcontainer.dropVelocity, default(Quaternion)) as global::DroppedItem;
						if (droppedItem != null)
						{
							droppedItem.DroppedBy = ((sourcePlayer != null) ? sourcePlayer.userID : 0UL);
						}
					}
					Interface.CallHook("OnItemStacked", item3, this, newcontainer);
					result = true;
				}
				else if (!newcontainer.CanAccept(this))
				{
					result = false;
				}
				else
				{
					global::BaseEntity entityOwner3 = this.GetEntityOwner();
					this.RemoveFromContainer();
					this.RemoveFromWorld();
					this.RemoveConflictingSlots(newcontainer, entityOwner3, sourcePlayer);
					this.position = iTargetPos;
					this.SetParent(newcontainer);
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x06005A5D RID: 23133 RVA: 0x00200F70 File Offset: 0x001FF170
	private void RemoveConflictingSlots(global::ItemContainer container, global::BaseEntity entityOwner, global::BasePlayer sourcePlayer)
	{
		if (this.isServer && container.HasAvailableSlotsDefined)
		{
			List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
			list.AddRange(container.itemList);
			foreach (global::Item item in list)
			{
				if (item.DoItemSlotsConflict(this))
				{
					item.RemoveFromContainer();
					global::BasePlayer basePlayer = entityOwner as global::BasePlayer;
					if (basePlayer != null)
					{
						basePlayer.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
					}
					else
					{
						global::IItemContainerEntity itemContainerEntity = entityOwner as global::IItemContainerEntity;
						if (itemContainerEntity != null)
						{
							item.MoveToContainer(itemContainerEntity.inventory, -1, true, false, sourcePlayer, true);
						}
					}
				}
			}
			Facepunch.Pool.Free<global::Item>(ref list, false);
		}
	}

	// Token: 0x06005A5E RID: 23134 RVA: 0x0020102C File Offset: 0x001FF22C
	public global::BaseEntity CreateWorldObject(Vector3 pos, Quaternion rotation = default(Quaternion), global::BaseEntity parentEnt = null, uint parentBone = 0U)
	{
		global::BaseEntity baseEntity = this.GetWorldEntity();
		if (baseEntity != null)
		{
			return baseEntity;
		}
		baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/misc/burlap sack/generic_world.prefab", pos, rotation, true);
		if (baseEntity == null)
		{
			Debug.LogWarning("Couldn't create world object for prefab: items/generic_world");
			return null;
		}
		global::WorldItem worldItem = baseEntity as global::WorldItem;
		if (worldItem != null)
		{
			worldItem.InitializeItem(this);
		}
		if (parentEnt != null)
		{
			baseEntity.SetParent(parentEnt, parentBone, false, false);
		}
		baseEntity.Spawn();
		this.SetWorldEntity(baseEntity);
		return this.GetWorldEntity();
	}

	// Token: 0x06005A5F RID: 23135 RVA: 0x002010B4 File Offset: 0x001FF2B4
	public global::BaseEntity Drop(Vector3 vPos, Vector3 vVelocity, Quaternion rotation = default(Quaternion))
	{
		global::ItemContainer rootContainer = this.GetRootContainer();
		global::EncryptedValue<ulong>? encryptedValue;
		if (rootContainer == null)
		{
			encryptedValue = null;
		}
		else
		{
			global::BasePlayer playerOwner = rootContainer.playerOwner;
			encryptedValue = ((playerOwner != null) ? new global::EncryptedValue<ulong>?(playerOwner.userID) : null);
		}
		ulong droppedBy = encryptedValue ?? 0UL;
		this.RemoveFromWorld();
		if (this.info.AlignWorldModelOnDrop)
		{
			rotation = Quaternion.Euler(0f, Quaternion.LookRotation(vVelocity.normalized, Vector3.up).eulerAngles.y, 0f);
			rotation = Quaternion.Euler(this.info.WorldModelDropOffset) * rotation;
		}
		global::BaseEntity baseEntity = null;
		if (vPos != Vector3.zero && !this.info.HasFlag(global::ItemDefinition.Flag.NoDropping))
		{
			baseEntity = this.CreateWorldObject(vPos, rotation, null, 0U);
			if (baseEntity)
			{
				baseEntity.SetVelocity(vVelocity);
			}
			global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
			if (droppedItem != null)
			{
				droppedItem.DroppedBy = droppedBy;
				if (this.info.AdjustCenterOfMassOnDrop)
				{
					droppedItem.Rigidbody.centerOfMass = this.info.DropCenterOfMass;
				}
			}
		}
		else
		{
			this.Remove(0f);
		}
		Interface.CallHook("OnItemDropped", this, baseEntity);
		this.RemoveFromContainer();
		return baseEntity;
	}

	// Token: 0x06005A60 RID: 23136 RVA: 0x00201200 File Offset: 0x001FF400
	public global::BaseEntity DropAndTossUpwards(Vector3 vPos, float force = 2f)
	{
		float f = UnityEngine.Random.value * 3.1415927f * 2f;
		Vector3 a = new Vector3(Mathf.Sin(f), 1f, Mathf.Cos(f));
		return this.Drop(vPos + Vector3.up * 0.1f, a * force, default(Quaternion));
	}

	// Token: 0x06005A61 RID: 23137 RVA: 0x00201264 File Offset: 0x001FF464
	public bool IsBusy()
	{
		return this.busyTime > UnityEngine.Time.time;
	}

	// Token: 0x06005A62 RID: 23138 RVA: 0x00201278 File Offset: 0x001FF478
	public void BusyFor(float fTime)
	{
		this.busyTime = UnityEngine.Time.time + fTime;
	}

	// Token: 0x06005A63 RID: 23139 RVA: 0x00201288 File Offset: 0x001FF488
	public bool IsRemoved()
	{
		return this.removeTime > 0f;
	}

	// Token: 0x06005A64 RID: 23140 RVA: 0x00201298 File Offset: 0x001FF498
	public void Remove(float fTime = 0f)
	{
		if (this.removeTime > 0f)
		{
			return;
		}
		if (Interface.CallHook("OnItemRemove", this) != null)
		{
			return;
		}
		if (this.isServer)
		{
			global::ItemMod[] itemMods = this.info.itemMods;
			for (int i = 0; i < itemMods.Length; i++)
			{
				itemMods[i].OnRemove(this);
			}
		}
		this.removeTime = UnityEngine.Time.time + fTime;
		this.OnDirty = null;
		this.position = -1;
		global::ItemManager.RemoveItem(this, fTime);
	}

	// Token: 0x06005A65 RID: 23141 RVA: 0x00201310 File Offset: 0x001FF510
	public void DoRemove()
	{
		this.OnDirty = null;
		if (this.isServer && this.uid.IsValid && Network.Net.sv != null)
		{
			Network.Net.sv.ReturnUID(this.uid.Value);
			this.uid = default(ItemId);
		}
		if (this.contents != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.contents);
		}
		if (this.isServer)
		{
			this.RemoveFromWorld();
			this.RemoveFromContainer();
			this.onCycle = null;
		}
		global::BaseEntity baseEntity = this.GetHeldEntity();
		if (baseEntity.IsValid())
		{
			string str = "Item's Held Entity not removed!";
			string english = this.info.displayName.english;
			string str2 = " -> ";
			global::BaseEntity baseEntity2 = baseEntity;
			Debug.LogWarning(str + english + str2 + ((baseEntity2 != null) ? baseEntity2.ToString() : null), baseEntity);
		}
	}

	// Token: 0x06005A66 RID: 23142 RVA: 0x002013D0 File Offset: 0x001FF5D0
	public void SwitchOnOff(bool bNewState)
	{
		if (this.HasFlag(global::Item.Flag.IsOn) == bNewState)
		{
			return;
		}
		this.SetFlag(global::Item.Flag.IsOn, bNewState);
		this.MarkDirty();
	}

	// Token: 0x06005A67 RID: 23143 RVA: 0x002013EC File Offset: 0x001FF5EC
	public void LockUnlock(bool bNewState)
	{
		if (this.HasFlag(global::Item.Flag.IsLocked) == bNewState)
		{
			return;
		}
		if (bNewState && Interface.CallHook("OnItemLock", this) != null)
		{
			return;
		}
		if (!bNewState && Interface.CallHook("OnItemUnlock", this) != null)
		{
			return;
		}
		this.SetFlag(global::Item.Flag.IsLocked, bNewState);
		this.MarkDirty();
	}

	// Token: 0x1700070B RID: 1803
	// (get) Token: 0x06005A68 RID: 23144 RVA: 0x0020142C File Offset: 0x001FF62C
	public float temperature
	{
		get
		{
			if (this.parent != null)
			{
				return this.parent.GetTemperature(this.position);
			}
			return 15f;
		}
	}

	// Token: 0x06005A69 RID: 23145 RVA: 0x00201450 File Offset: 0x001FF650
	public global::BasePlayer GetOwnerPlayer()
	{
		if (this.parent == null)
		{
			return null;
		}
		return this.parent.GetOwnerPlayer();
	}

	// Token: 0x06005A6A RID: 23146 RVA: 0x00201468 File Offset: 0x001FF668
	public bool IsBackpack()
	{
		return this.info != null && (this.info.flags & global::ItemDefinition.Flag.Backpack) > (global::ItemDefinition.Flag)0;
	}

	// Token: 0x06005A6B RID: 23147 RVA: 0x0020148C File Offset: 0x001FF68C
	public int GetChildItemCount()
	{
		global::ItemContainer itemContainer = this.contents;
		int? num;
		if (itemContainer == null)
		{
			num = null;
		}
		else
		{
			List<global::Item> itemList = itemContainer.itemList;
			num = ((itemList != null) ? new int?(itemList.Count) : null);
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	// Token: 0x06005A6C RID: 23148 RVA: 0x002014D4 File Offset: 0x001FF6D4
	public int GetItemVolume()
	{
		if (this.IsBackpack())
		{
			global::ItemContainer itemContainer = this.contents;
			int? num;
			if (itemContainer == null)
			{
				num = null;
			}
			else
			{
				List<global::Item> itemList = itemContainer.itemList;
				num = ((itemList != null) ? new int?(itemList.Count) : null);
			}
			int? num2 = num;
			if (num2.GetValueOrDefault() > 0)
			{
				global::ItemModBackpack component = this.info.GetComponent<global::ItemModBackpack>();
				if (component != null)
				{
					return component.containerVolumeWhenFilled;
				}
			}
		}
		return this.info.volume;
	}

	// Token: 0x06005A6D RID: 23149 RVA: 0x00201550 File Offset: 0x001FF750
	public global::Item SplitItem(int split_Amount)
	{
		Assert.IsTrue(split_Amount > 0, "split_Amount <= 0");
		if (split_Amount <= 0)
		{
			return null;
		}
		if (split_Amount >= this.amount)
		{
			return null;
		}
		object obj = Interface.CallHook("OnItemSplit", this, split_Amount);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		this.amount -= split_Amount;
		global::Item item = global::ItemManager.CreateByItemID(this.info.itemid, 1, 0UL);
		item.amount = split_Amount;
		item.skin = this.skin;
		this.MigrateItemOwnership(item, split_Amount);
		if (this.IsBlueprint())
		{
			item.blueprintTarget = this.blueprintTarget;
		}
		if (this.info.amountType == global::ItemDefinition.AmountType.Genetics && this.instanceData != null && this.instanceData.dataInt != 0)
		{
			item.instanceData = new ProtoBuf.Item.InstanceData();
			item.instanceData.dataInt = this.instanceData.dataInt;
			item.instanceData.ShouldPool = false;
		}
		if (this.instanceData != null && this.instanceData.dataInt > 0 && this.info != null && this.info.Blueprint != null && this.info.Blueprint.GetWorkbenchLevel() == 3)
		{
			item.instanceData = new ProtoBuf.Item.InstanceData();
			item.instanceData.dataInt = this.instanceData.dataInt;
			item.instanceData.ShouldPool = false;
			item.SetFlag(global::Item.Flag.IsOn, this.IsOn());
		}
		if (this.instanceData != null && this.info.GetComponent<global::ItemModFoodSpoiling>())
		{
			item.instanceData = new ProtoBuf.Item.InstanceData();
			item.instanceData.dataFloat = this.instanceData.dataFloat;
			item.instanceData.ShouldPool = false;
		}
		this.MarkDirty();
		return item;
	}

	// Token: 0x06005A6E RID: 23150 RVA: 0x00201714 File Offset: 0x001FF914
	public void UnloadAmmo()
	{
		global::BaseProjectile baseProjectile = this.GetHeldEntity() as global::BaseProjectile;
		if (baseProjectile == null)
		{
			return;
		}
		while (baseProjectile.primaryMagazine.contents > 0)
		{
			int num = Mathf.Min(baseProjectile.primaryMagazine.contents, baseProjectile.primaryMagazine.ammoType.stackable);
			baseProjectile.primaryMagazine.contents -= num;
			global::Item item = global::ItemManager.Create(baseProjectile.primaryMagazine.ammoType, num, 0UL, true);
			global::ItemContainer rootContainer = this.GetRootContainer();
			global::BasePlayer basePlayer = (rootContainer != null) ? rootContainer.playerOwner : null;
			if (basePlayer != null)
			{
				basePlayer.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			}
			else if (!item.MoveToContainer(this.parent, -1, true, false, null, true) && item.Drop(this.parent.dropPosition, this.parent.dropVelocity, default(Quaternion)) == null)
			{
				item.Remove(0f);
			}
		}
	}

	// Token: 0x06005A6F RID: 23151 RVA: 0x00201808 File Offset: 0x001FFA08
	public bool CanBeHeld()
	{
		return !this.isBroken && !(this.info.GetComponent<global::ItemModShield>() != null);
	}

	// Token: 0x06005A70 RID: 23152 RVA: 0x0020182C File Offset: 0x001FFA2C
	public bool CanStack(global::Item item)
	{
		object obj = Interface.CallHook("CanStackItem", this, item);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (item == this)
		{
			return false;
		}
		if (this.MaxStackable() <= 1)
		{
			return false;
		}
		if (item.info.stackable <= 1)
		{
			return false;
		}
		if (item.info.itemid != this.info.itemid)
		{
			return false;
		}
		if (this.hasCondition && this.condition != item.info.condition.max)
		{
			return false;
		}
		if (item.hasCondition && item.condition != item.info.condition.max)
		{
			return false;
		}
		if (!this.IsValid())
		{
			return false;
		}
		if (this.IsBlueprint() && this.blueprintTarget != item.blueprintTarget)
		{
			return false;
		}
		if (item.skin != this.skin)
		{
			return false;
		}
		if (item.info.amountType == global::ItemDefinition.AmountType.Genetics || this.info.amountType == global::ItemDefinition.AmountType.Genetics)
		{
			int num = (item.instanceData != null) ? item.instanceData.dataInt : -1;
			int num2 = (this.instanceData != null) ? this.instanceData.dataInt : -1;
			if (num != num2)
			{
				return false;
			}
		}
		return (item.instanceData == null || this.instanceData == null || (item.IsOn() == this.IsOn() && (item.instanceData.dataInt == this.instanceData.dataInt || !(item.info.Blueprint != null) || item.info.Blueprint.GetWorkbenchLevel() != 3))) && (this.instanceData == null || !this.instanceData.subEntity.IsValid || !this.info.GetComponent<global::ItemModSign>()) && (item.instanceData == null || !item.instanceData.subEntity.IsValid || !item.info.GetComponent<global::ItemModSign>()) && !global::Item.BlockStackFoodItem(item, this);
	}

	// Token: 0x06005A71 RID: 23153 RVA: 0x00201A1C File Offset: 0x001FFC1C
	public static bool BlockStackFoodItem(global::Item a, global::Item b)
	{
		global::ItemModFoodSpoiling itemModFoodSpoiling;
		if (a.instanceData != null && b.instanceData != null && a.info.TryGetComponent<global::ItemModFoodSpoiling>(out itemModFoodSpoiling))
		{
			bool flag = false;
			float dataFloat = a.instanceData.dataFloat;
			float dataFloat2 = b.instanceData.dataFloat;
			if (Mathf.Abs(dataFloat - dataFloat2) < ConVar.Server.maxFoodSpoilTimeDiffForItemStack)
			{
				flag = true;
			}
			if (!flag)
			{
				float num = itemModFoodSpoiling.TotalSpoilTimeHours * 60f * 60f;
				float num2 = a.instanceData.dataFloat / num;
				float num3 = b.instanceData.dataFloat / num;
				if (num2 > ConVar.Server.normalisedFoodSpoilTimeStackThreshold && num3 > ConVar.Server.normalisedFoodSpoilTimeStackThreshold)
				{
					flag = true;
				}
			}
			if (!flag && b.parent != null && b.parent.entityOwner != null && b.parent.entityOwner is global::CookingWorkbench)
			{
				flag = true;
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005A72 RID: 23154 RVA: 0x00201AF8 File Offset: 0x001FFCF8
	public bool IsValid()
	{
		return this.removeTime <= 0f;
	}

	// Token: 0x06005A73 RID: 23155 RVA: 0x00201B0C File Offset: 0x001FFD0C
	public bool IsDroppedInWorld(bool serverside)
	{
		return this.worldEnt.IsValid(serverside);
	}

	// Token: 0x06005A74 RID: 23156 RVA: 0x00201B1C File Offset: 0x001FFD1C
	public void SetWorldEntity(global::BaseEntity ent)
	{
		if (!ent.IsValid())
		{
			this.worldEnt.Set(null);
			this.MarkDirty();
			return;
		}
		if (this.worldEnt.uid == ent.net.ID)
		{
			return;
		}
		this.worldEnt.Set(ent);
		this.MarkDirty();
		this.OnMovedToWorld();
		if (this.contents != null)
		{
			this.contents.OnMovedToWorld();
		}
	}

	// Token: 0x06005A75 RID: 23157 RVA: 0x00201B90 File Offset: 0x001FFD90
	public void OnMovedToWorld()
	{
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].OnMovedToWorld(this);
		}
	}

	// Token: 0x06005A76 RID: 23158 RVA: 0x00201BC0 File Offset: 0x001FFDC0
	public global::BaseEntity GetWorldEntity()
	{
		return this.worldEnt.Get(this.isServer);
	}

	// Token: 0x06005A77 RID: 23159 RVA: 0x00201BD4 File Offset: 0x001FFDD4
	public void SetHeldEntity(global::BaseEntity ent)
	{
		if (!ent.IsValid())
		{
			this.heldEntity.Set(null);
			this.MarkDirty();
			return;
		}
		if (this.heldEntity.uid == ent.net.ID)
		{
			return;
		}
		this.heldEntity.Set(ent);
		this.MarkDirty();
		if (ent.IsValid())
		{
			global::HeldEntity heldEntity = ent as global::HeldEntity;
			if (heldEntity != null)
			{
				heldEntity.SetupHeldEntity(this);
			}
		}
	}

	// Token: 0x06005A78 RID: 23160 RVA: 0x00201C4C File Offset: 0x001FFE4C
	public global::BaseEntity GetHeldEntity()
	{
		return this.heldEntity.Get(this.isServer);
	}

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06005A79 RID: 23161 RVA: 0x00201C60 File Offset: 0x001FFE60
	// (remove) Token: 0x06005A7A RID: 23162 RVA: 0x00201C98 File Offset: 0x001FFE98
	public event Action<global::Item, float> onCycle;

	// Token: 0x1700070C RID: 1804
	// (get) Token: 0x06005A7B RID: 23163 RVA: 0x00201CD0 File Offset: 0x001FFED0
	public bool HasOnCycle
	{
		get
		{
			return this.onCycle != null;
		}
	}

	// Token: 0x06005A7C RID: 23164 RVA: 0x00201CDC File Offset: 0x001FFEDC
	public void OnCycle(float delta)
	{
		if (this.onCycle != null)
		{
			this.onCycle(this, delta);
		}
	}

	// Token: 0x06005A7D RID: 23165 RVA: 0x00201CF4 File Offset: 0x001FFEF4
	public void ServerCommand(string command, global::BasePlayer player)
	{
		global::HeldEntity heldEntity = this.GetHeldEntity() as global::HeldEntity;
		if (heldEntity != null)
		{
			heldEntity.ServerCommand(this, command, player);
		}
		global::ItemMod[] itemMods = this.info.itemMods;
		for (int i = 0; i < itemMods.Length; i++)
		{
			itemMods[i].ServerCommand(this, command, player);
		}
	}

	// Token: 0x06005A7E RID: 23166 RVA: 0x00201D44 File Offset: 0x001FFF44
	public void UseItem(int amountToConsume = 1)
	{
		if (amountToConsume <= 0)
		{
			return;
		}
		object obj = Interface.CallHook("OnItemUse", this, amountToConsume);
		if (obj is int)
		{
			amountToConsume = (int)obj;
		}
		this.amount -= amountToConsume;
		this.ReduceItemOwnership(amountToConsume);
		if (this.amount <= 0)
		{
			this.amount = 0;
			this.Remove(0f);
			return;
		}
		this.MarkDirty();
	}

	// Token: 0x06005A7F RID: 23167 RVA: 0x00201DB4 File Offset: 0x001FFFB4
	public bool HasAmmo(AmmoTypes ammoType)
	{
		global::ItemModProjectile itemModProjectile;
		global::ItemModContainer itemModContainer;
		return (this.info.TryGetComponent<global::ItemModProjectile>(out itemModProjectile) && itemModProjectile.IsAmmo(ammoType)) || (this.contents != null && (!(this.info != null) || !this.info.TryGetComponent<global::ItemModContainer>(out itemModContainer) || !itemModContainer.blockAmmoSource) && this.contents.HasAmmo(ammoType));
	}

	// Token: 0x06005A80 RID: 23168 RVA: 0x00201E18 File Offset: 0x00200018
	public global::Item FindAmmo(AmmoTypes ammoType)
	{
		global::ItemModProjectile itemModProjectile;
		if (this.info.TryGetComponent<global::ItemModProjectile>(out itemModProjectile) && itemModProjectile.IsAmmo(ammoType))
		{
			return this;
		}
		if (this.contents != null)
		{
			return this.contents.FindAmmo(ammoType);
		}
		return null;
	}

	// Token: 0x06005A81 RID: 23169 RVA: 0x00201E58 File Offset: 0x00200058
	public void FindAmmo(List<global::Item> list, AmmoTypes ammoType)
	{
		global::ItemModProjectile itemModProjectile;
		if (this.info.TryGetComponent<global::ItemModProjectile>(out itemModProjectile) && itemModProjectile.IsAmmo(ammoType))
		{
			list.Add(this);
			return;
		}
		if (this.contents != null)
		{
			this.contents.FindAmmo(list, ammoType);
		}
	}

	// Token: 0x06005A82 RID: 23170 RVA: 0x00201E9C File Offset: 0x0020009C
	public int GetAmmoAmount(AmmoTypes ammoType)
	{
		int num = 0;
		global::ItemModProjectile itemModProjectile;
		if (this.info.TryGetComponent<global::ItemModProjectile>(out itemModProjectile) && itemModProjectile.IsAmmo(ammoType))
		{
			num += this.amount;
		}
		if (this.contents != null)
		{
			num += this.contents.GetAmmoAmount(ammoType);
		}
		return num;
	}

	// Token: 0x06005A83 RID: 23171 RVA: 0x00201EE4 File Offset: 0x002000E4
	public int GetAmmoAmount(List<AmmoTypes> ammoTypes)
	{
		int num = 0;
		global::ItemModProjectile itemModProjectile;
		if (this.info.TryGetComponent<global::ItemModProjectile>(out itemModProjectile))
		{
			foreach (AmmoTypes ammo in ammoTypes)
			{
				if (itemModProjectile.IsAmmo(ammo))
				{
					num += this.amount;
				}
			}
		}
		if (this.contents != null)
		{
			foreach (AmmoTypes ammoType in ammoTypes)
			{
				num += this.contents.GetAmmoAmount(ammoType);
			}
		}
		return num;
	}

	// Token: 0x06005A84 RID: 23172 RVA: 0x00201FA0 File Offset: 0x002001A0
	public override string ToString()
	{
		string[] array = new string[6];
		array[0] = "Item.";
		array[1] = this.info.shortname;
		array[2] = "x";
		array[3] = this.amount.ToString();
		array[4] = ".";
		int num = 5;
		ItemId itemId = this.uid;
		array[num] = itemId.ToString();
		return string.Concat(array);
	}

	// Token: 0x06005A85 RID: 23173 RVA: 0x00202004 File Offset: 0x00200204
	public global::Item FindItem(ItemId iUID)
	{
		if (this.uid == iUID)
		{
			return this;
		}
		if (this.contents == null)
		{
			return null;
		}
		return this.contents.FindItemByUID(iUID);
	}

	// Token: 0x06005A86 RID: 23174 RVA: 0x0020202C File Offset: 0x0020022C
	public int MaxStackable()
	{
		int num = this.info.stackable;
		if (this.parent != null && this.parent.maxStackSize > 0)
		{
			num = Mathf.Min(this.parent.maxStackSize, num);
		}
		object obj = Interface.CallHook("OnMaxStackable", this);
		if (obj is int)
		{
			return (int)obj;
		}
		return num;
	}

	// Token: 0x06005A87 RID: 23175 RVA: 0x0020208C File Offset: 0x0020028C
	private void SetRadioactivity(global::ItemDefinition template)
	{
		if (template == null)
		{
			return;
		}
		this.radioactivity = template.baseRadioactivity;
		if (this.radioactivity > 0f)
		{
			this.SetFlag(global::Item.Flag.Radioactive, true);
		}
	}

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x06005A88 RID: 23176 RVA: 0x002020BC File Offset: 0x002002BC
	public global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return this.info.Traits;
		}
	}

	// Token: 0x06005A89 RID: 23177 RVA: 0x002020CC File Offset: 0x002002CC
	public global::GameObjectRef GetWorldModel()
	{
		return this.info.GetWorldModel(this.amount);
	}

	// Token: 0x06005A8A RID: 23178 RVA: 0x002020E0 File Offset: 0x002002E0
	public virtual ProtoBuf.Item Save(bool bIncludeContainer = false, bool bIncludeOwners = true)
	{
		this.dirty = false;
		ProtoBuf.Item item = Facepunch.Pool.Get<ProtoBuf.Item>();
		item.UID = this.uid;
		item.itemid = this.info.itemid;
		item.slot = this.position;
		item.amount = this.amount;
		item.flags = (int)this.flags;
		item.removetime = this.removeTime;
		item.locktime = this.busyTime;
		item.instanceData = this.instanceData;
		item.worldEntity = this.worldEnt.uid;
		item.heldEntity = this.heldEntity.uid;
		item.skinid = this.skin;
		item.name = this.name;
		item.streamerName = this.streamerName;
		item.text = this.text;
		item.cooktime = this.cookTimeLeft;
		item.iconImageId = this.iconImageId;
		if (this.ownershipShares != null)
		{
			item.ownership = Facepunch.Pool.Get<List<ItemOwnershipAmount>>();
			foreach (global::ItemOwnershipShare itemOwnershipShare in this.ownershipShares)
			{
				ItemOwnershipAmount itemOwnershipAmount = Facepunch.Pool.Get<ItemOwnershipAmount>();
				itemOwnershipAmount.username = itemOwnershipShare.username;
				itemOwnershipAmount.reason = itemOwnershipShare.reason;
				itemOwnershipAmount.amount = itemOwnershipShare.amount;
				item.ownership.Add(itemOwnershipAmount);
			}
		}
		item.ammoCount = 0;
		if (this.heldEntity.uid.IsValid)
		{
			global::BaseEntity baseEntity = this.GetHeldEntity();
			global::BaseProjectile baseProjectile = baseEntity as global::BaseProjectile;
			if (baseProjectile != null)
			{
				item.ammoCount = baseProjectile.primaryMagazine.contents + 1;
			}
			else
			{
				global::Chainsaw chainsaw = baseEntity as global::Chainsaw;
				if (chainsaw != null)
				{
					item.ammoCount = chainsaw.ammo + 1;
				}
				else
				{
					global::FlameThrower flameThrower = baseEntity as global::FlameThrower;
					if (flameThrower != null)
					{
						item.ammoCount = flameThrower.ammo + 1;
					}
				}
			}
		}
		if (this.hasCondition)
		{
			item.conditionData = Facepunch.Pool.Get<ProtoBuf.Item.ConditionData>();
			item.conditionData.maxCondition = this._maxCondition;
			item.conditionData.condition = this._condition;
		}
		if (this.contents != null && bIncludeContainer)
		{
			item.contents = this.contents.Save(bIncludeContainer);
		}
		return item;
	}

	// Token: 0x06005A8B RID: 23179 RVA: 0x00202328 File Offset: 0x00200528
	public virtual void Load(ProtoBuf.Item load)
	{
		if (this.info == null || this.info.itemid != load.itemid)
		{
			this.info = global::ItemManager.FindItemDefinition(load.itemid);
		}
		if (this.info == null)
		{
			Debug.LogError(string.Format("Load invalid item id {0} from item {1} (no ItemDefinition found)", load.itemid, load.UID));
			return;
		}
		this.uid = load.UID;
		this.name = load.name;
		this.streamerName = load.streamerName;
		this.text = load.text;
		this.cookTimeLeft = load.cooktime;
		this.amount = load.amount;
		this.position = load.slot;
		this.busyTime = load.locktime;
		this.removeTime = load.removetime;
		this.flags = (global::Item.Flag)load.flags;
		this.worldEnt.uid = load.worldEntity;
		this.heldEntity.uid = load.heldEntity;
		this.iconImageId = load.iconImageId;
		if (load.ownership != null && load.ownership.Count > 0)
		{
			if (this.ownershipShares == null)
			{
				this.ownershipShares = Facepunch.Pool.Get<List<global::ItemOwnershipShare>>();
			}
			else
			{
				this.ownershipShares.Clear();
			}
			using (List<ItemOwnershipAmount>.Enumerator enumerator = load.ownership.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemOwnershipAmount itemOwnershipAmount = enumerator.Current;
					global::ItemOwnershipShare item = new global::ItemOwnershipShare
					{
						username = itemOwnershipAmount.username,
						reason = itemOwnershipAmount.reason,
						amount = itemOwnershipAmount.amount
					};
					this.ownershipShares.Add(item);
				}
				goto IL_1C7;
			}
		}
		if (this.ownershipShares != null)
		{
			Facepunch.Pool.FreeUnmanaged<global::ItemOwnershipShare>(ref this.ownershipShares);
		}
		IL_1C7:
		this.SetRadioactivity(this.info);
		this.InitializeItemOwnership();
		if (this.isServer)
		{
			Network.Net.sv.RegisterUID(this.uid.Value);
		}
		if (this.instanceData != null && load.instanceData != this.instanceData)
		{
			this.instanceData.ShouldPool = true;
			this.instanceData.ResetToPool();
			this.instanceData = null;
		}
		this.instanceData = load.instanceData;
		if (this.instanceData != null)
		{
			this.instanceData.ShouldPool = false;
		}
		this.skin = load.skinid;
		this._condition = 0f;
		this._maxCondition = 0f;
		if (load.conditionData != null)
		{
			this._condition = load.conditionData.condition;
			this._maxCondition = load.conditionData.maxCondition;
		}
		else if (this.info.condition.enabled)
		{
			this._condition = this.info.condition.max;
			this._maxCondition = this.info.condition.max;
		}
		if (load.contents != null)
		{
			if (this.contents == null)
			{
				this.contents = Facepunch.Pool.Get<global::ItemContainer>();
				if (this.isServer)
				{
					this.contents.ServerInitialize(this, load.contents.slots);
				}
			}
			this.contents.Load(load.contents);
		}
		if (this.isServer)
		{
			this.removeTime = 0f;
			this.OnItemCreated();
		}
	}

	// Token: 0x04004844 RID: 18500
	private const string DefaultArmourBreakEffectPath = "assets/bundled/prefabs/fx/armor_break.prefab";

	// Token: 0x04004845 RID: 18501
	public float _condition;

	// Token: 0x04004846 RID: 18502
	public float _maxCondition = 100f;

	// Token: 0x04004847 RID: 18503
	public global::ItemDefinition info;

	// Token: 0x04004848 RID: 18504
	public ItemId uid;

	// Token: 0x04004849 RID: 18505
	public bool dirty;

	// Token: 0x0400484A RID: 18506
	public int amount = 1;

	// Token: 0x0400484B RID: 18507
	public int position;

	// Token: 0x0400484C RID: 18508
	public float busyTime;

	// Token: 0x0400484D RID: 18509
	public float removeTime;

	// Token: 0x0400484E RID: 18510
	public float fuel;

	// Token: 0x0400484F RID: 18511
	public bool isServer;

	// Token: 0x04004850 RID: 18512
	public ProtoBuf.Item.InstanceData instanceData;

	// Token: 0x04004851 RID: 18513
	public ulong skin;

	// Token: 0x04004852 RID: 18514
	public string name;

	// Token: 0x04004853 RID: 18515
	public string streamerName;

	// Token: 0x04004854 RID: 18516
	public string text;

	// Token: 0x04004855 RID: 18517
	public float cookTimeLeft;

	// Token: 0x04004856 RID: 18518
	public float radioactivity;

	// Token: 0x04004857 RID: 18519
	public List<global::ItemOwnershipShare> ownershipShares;

	// Token: 0x04004858 RID: 18520
	public uint iconImageId;

	// Token: 0x0400485A RID: 18522
	public global::Item.Flag flags;

	// Token: 0x0400485B RID: 18523
	public global::ItemContainer contents;

	// Token: 0x0400485C RID: 18524
	public global::ItemContainer parent;

	// Token: 0x0400485D RID: 18525
	private global::EntityRef worldEnt;

	// Token: 0x0400485E RID: 18526
	private global::EntityRef heldEntity;

	// Token: 0x02000BFB RID: 3067
	[Flags]
	public enum Flag
	{
		// Token: 0x04004861 RID: 18529
		None = 0,
		// Token: 0x04004862 RID: 18530
		Placeholder = 1,
		// Token: 0x04004863 RID: 18531
		IsOn = 2,
		// Token: 0x04004864 RID: 18532
		OnFire = 4,
		// Token: 0x04004865 RID: 18533
		IsLocked = 8,
		// Token: 0x04004866 RID: 18534
		Cooking = 16,
		// Token: 0x04004867 RID: 18535
		Radioactive = 32,
		// Token: 0x04004868 RID: 18536
		Refrigerated = 64
	}
}
