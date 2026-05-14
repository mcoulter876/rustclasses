using System;
using System.Linq;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001818 RID: 6168
	public class EngineStorage : global::StorageContainer
	{
		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06008F0B RID: 36619 RVA: 0x0032CFF8 File Offset: 0x0032B1F8
		// (set) Token: 0x06008F0C RID: 36620 RVA: 0x0032D000 File Offset: 0x0032B200
		public bool isUsable { get; set; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06008F0D RID: 36621 RVA: 0x0032D00C File Offset: 0x0032B20C
		// (set) Token: 0x06008F0E RID: 36622 RVA: 0x0032D014 File Offset: 0x0032B214
		public float accelerationBoostPercent { get; set; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06008F0F RID: 36623 RVA: 0x0032D020 File Offset: 0x0032B220
		// (set) Token: 0x06008F10 RID: 36624 RVA: 0x0032D028 File Offset: 0x0032B228
		public float topSpeedBoostPercent { get; set; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06008F11 RID: 36625 RVA: 0x0032D034 File Offset: 0x0032B234
		// (set) Token: 0x06008F12 RID: 36626 RVA: 0x0032D03C File Offset: 0x0032B23C
		public float fuelEconomyBoostPercent { get; set; }

		// Token: 0x06008F13 RID: 36627 RVA: 0x0032D048 File Offset: 0x0032B248
		public global::VehicleModuleEngine GetEngineModule()
		{
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (parentEntity != null)
			{
				return parentEntity.GetComponent<global::VehicleModuleEngine>();
			}
			return null;
		}

		// Token: 0x06008F14 RID: 36628 RVA: 0x0032D070 File Offset: 0x0032B270
		public float GetAveragedLoadoutPercent()
		{
			return (this.accelerationBoostPercent + this.topSpeedBoostPercent + this.fuelEconomyBoostPercent) / 3f;
		}

		// Token: 0x06008F15 RID: 36629 RVA: 0x0032D08C File Offset: 0x0032B28C
		public override void Load(global::BaseNetworkable.LoadInfo info)
		{
			base.Load(info);
			if (info.msg.engineStorage != null)
			{
				this.isUsable = info.msg.engineStorage.isUsable;
				this.accelerationBoostPercent = info.msg.engineStorage.accelerationBoost;
				this.topSpeedBoostPercent = info.msg.engineStorage.topSpeedBoost;
				this.fuelEconomyBoostPercent = info.msg.engineStorage.fuelEconomyBoost;
			}
			global::VehicleModuleEngine engineModule = this.GetEngineModule();
			if (engineModule == null)
			{
				return;
			}
			engineModule.RefreshPerformanceStats(this);
		}

		// Token: 0x06008F16 RID: 36630 RVA: 0x0032D118 File Offset: 0x0032B318
		public override bool CanBeLooted(global::BasePlayer player)
		{
			global::VehicleModuleEngine engineModule = this.GetEngineModule();
			return engineModule != null && engineModule.CanBeLooted(player);
		}

		// Token: 0x06008F17 RID: 36631 RVA: 0x0032D140 File Offset: 0x0032B340
		public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
		{
			return this.GetValidSlot(item);
		}

		// Token: 0x06008F18 RID: 36632 RVA: 0x0032D14C File Offset: 0x0032B34C
		public int GetValidSlot(global::Item item)
		{
			ItemModEngineItem component = item.info.GetComponent<ItemModEngineItem>();
			if (component == null)
			{
				return -1;
			}
			EngineStorage.EngineItemTypes engineItemType = component.engineItemType;
			for (int i = 0; i < this.inventorySlots; i++)
			{
				if (engineItemType == this.slotTypes[i] && !base.inventory.SlotTaken(item, i))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06008F19 RID: 36633 RVA: 0x0032D1A8 File Offset: 0x0032B3A8
		public override void OnInventoryFirstCreated(global::ItemContainer container)
		{
			this.RefreshLoadoutData();
		}

		// Token: 0x06008F1A RID: 36634 RVA: 0x0032D1B0 File Offset: 0x0032B3B0
		public override void OnItemAddedOrRemoved(global::Item item, bool added)
		{
			this.RefreshLoadoutData();
		}

		// Token: 0x06008F1B RID: 36635 RVA: 0x0032D1B8 File Offset: 0x0032B3B8
		public override bool ItemFilter(global::Item item, int targetSlot)
		{
			if (!base.ItemFilter(item, targetSlot))
			{
				return false;
			}
			if (targetSlot < 0 || targetSlot >= this.slotTypes.Length)
			{
				return false;
			}
			ItemModEngineItem component = item.info.GetComponent<ItemModEngineItem>();
			return component != null && component.engineItemType == this.slotTypes[targetSlot];
		}

		// Token: 0x06008F1C RID: 36636 RVA: 0x0032D20C File Offset: 0x0032B40C
		public void RefreshLoadoutData()
		{
			if (Interface.CallHook("OnEngineLoadoutRefresh", this) != null)
			{
				return;
			}
			bool isUsable;
			if (base.inventory.IsFull(false))
			{
				isUsable = base.inventory.itemList.All((global::Item item) => !item.isBroken);
			}
			else
			{
				isUsable = false;
			}
			this.isUsable = isUsable;
			this.accelerationBoostPercent = this.GetContainerItemsValueFor(new Func<EngineStorage.EngineItemTypes, bool>(EngineItemTypeEx.BoostsAcceleration)) / (float)this.accelerationBoostSlots;
			this.topSpeedBoostPercent = this.GetContainerItemsValueFor(new Func<EngineStorage.EngineItemTypes, bool>(EngineItemTypeEx.BoostsTopSpeed)) / (float)this.topSpeedBoostSlots;
			this.fuelEconomyBoostPercent = this.GetContainerItemsValueFor(new Func<EngineStorage.EngineItemTypes, bool>(EngineItemTypeEx.BoostsFuelEconomy)) / (float)this.fuelEconomyBoostSlots;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			global::VehicleModuleEngine engineModule = this.GetEngineModule();
			if (engineModule == null)
			{
				return;
			}
			engineModule.RefreshPerformanceStats(this);
		}

		// Token: 0x06008F1D RID: 36637 RVA: 0x0032D2E8 File Offset: 0x0032B4E8
		public override void Save(global::BaseNetworkable.SaveInfo info)
		{
			base.Save(info);
			info.msg.engineStorage = Pool.Get<EngineStorage>();
			info.msg.engineStorage.isUsable = this.isUsable;
			info.msg.engineStorage.accelerationBoost = this.accelerationBoostPercent;
			info.msg.engineStorage.topSpeedBoost = this.topSpeedBoostPercent;
			info.msg.engineStorage.fuelEconomyBoost = this.fuelEconomyBoostPercent;
		}

		// Token: 0x06008F1E RID: 36638 RVA: 0x0032D364 File Offset: 0x0032B564
		public void OnModuleDamaged(float damageTaken)
		{
			if (damageTaken <= 0f)
			{
				return;
			}
			damageTaken *= this.internalDamageMultiplier;
			float[] array = new float[base.inventory.capacity];
			float num = 0f;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = UnityEngine.Random.value;
				num += array[i];
			}
			float num2 = damageTaken / num;
			for (int j = 0; j < array.Length; j++)
			{
				global::Item slot = base.inventory.GetSlot(j);
				if (slot != null)
				{
					slot.condition -= array[j] * num2;
				}
			}
			this.RefreshLoadoutData();
		}

		// Token: 0x06008F1F RID: 36639 RVA: 0x0032D3FC File Offset: 0x0032B5FC
		public void AdminAddParts(int tier)
		{
			if (base.inventory == null)
			{
				Debug.LogWarning(base.GetType().Name + ": Null inventory on " + base.name);
				return;
			}
			for (int i = 0; i < base.inventory.capacity; i++)
			{
				global::Item slot = base.inventory.GetSlot(i);
				if (slot != null)
				{
					slot.RemoveFromContainer();
					slot.Remove(0f);
				}
			}
			for (int j = 0; j < base.inventory.capacity; j++)
			{
				ItemModEngineItem itemModEngineItem;
				if (base.inventory.GetSlot(j) == null && this.allEngineItems.TryGetItem(tier, this.slotTypes[j], out itemModEngineItem))
				{
					global::ItemDefinition component = itemModEngineItem.GetComponent<global::ItemDefinition>();
					global::Item item = global::ItemManager.Create(component, 1, 0UL, true);
					if (item != null)
					{
						item.condition = component.condition.max;
						item.MoveToContainer(base.inventory, j, false, false, null, true);
					}
					else
					{
						Debug.LogError(base.GetType().Name + ": Failed to create engine storage item.");
					}
				}
			}
		}

		// Token: 0x06008F20 RID: 36640 RVA: 0x0032D508 File Offset: 0x0032B708
		public float GetContainerItemsValueFor(Func<EngineStorage.EngineItemTypes, bool> boostConditional)
		{
			float num = 0f;
			foreach (global::Item item in base.inventory.itemList)
			{
				ItemModEngineItem component = item.info.GetComponent<ItemModEngineItem>();
				if (component != null && boostConditional(component.engineItemType) && !item.isBroken)
				{
					num += (float)item.amount * this.GetTierValue(component.tier);
				}
			}
			return num;
		}

		// Token: 0x06008F21 RID: 36641 RVA: 0x0032D5A4 File Offset: 0x0032B7A4
		public float GetTierValue(int tier)
		{
			switch (tier)
			{
			case 1:
				return 0.6f;
			case 2:
				return 0.8f;
			case 3:
				return 1f;
			default:
				Debug.LogError(base.GetType().Name + ": Unrecognised item tier: " + tier.ToString());
				return 0f;
			}
		}

		// Token: 0x040088F1 RID: 35057
		[Header("Engine Storage")]
		public Sprite engineIcon;

		// Token: 0x040088F2 RID: 35058
		public float internalDamageMultiplier = 0.5f;

		// Token: 0x040088F3 RID: 35059
		public EngineStorage.EngineItemTypes[] slotTypes;

		// Token: 0x040088F4 RID: 35060
		[SerializeField]
		public VehicleModuleEngineItems allEngineItems;

		// Token: 0x040088F5 RID: 35061
		[ReadOnly]
		[SerializeField]
		public int accelerationBoostSlots;

		// Token: 0x040088F6 RID: 35062
		[SerializeField]
		[ReadOnly]
		public int topSpeedBoostSlots;

		// Token: 0x040088F7 RID: 35063
		[SerializeField]
		[ReadOnly]
		public int fuelEconomyBoostSlots;

		// Token: 0x02001819 RID: 6169
		public enum EngineItemTypes
		{
			// Token: 0x040088FD RID: 35069
			Crankshaft,
			// Token: 0x040088FE RID: 35070
			Carburetor,
			// Token: 0x040088FF RID: 35071
			SparkPlug,
			// Token: 0x04008900 RID: 35072
			Piston,
			// Token: 0x04008901 RID: 35073
			Valve
		}
	}
}
