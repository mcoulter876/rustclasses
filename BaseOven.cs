using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x020000FB RID: 251
public class BaseOven : global::StorageContainer, global::ISplashable, global::IIndustrialStorage, global::IAlwaysOn
{
	// Token: 0x06001482 RID: 5250 RVA: 0x00070938 File Offset: 0x0006EB38
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseOven.OnRpcMessage", 0))
		{
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVSwitch ");
				}
				using (TimeWarning.New("SVSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4167839872U, "SVSwitch", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SVSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SVSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x00070AEC File Offset: 0x0006ECEC
	public override void PreInitShared()
	{
		base.PreInitShared();
		this._inputSlotIndex = this.fuelSlots;
		this._outputSlotIndex = this._inputSlotIndex + this.inputSlots;
		this._activeCookingSlot = this._inputSlotIndex;
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x00070B20 File Offset: 0x0006ED20
	public override void ServerInit()
	{
		this.inventorySlots = this.fuelSlots + this.inputSlots + this.outputSlots;
		base.ServerInit();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x00070B48 File Offset: 0x0006ED48
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x00070B58 File Offset: 0x0006ED58
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.IsOn())
		{
			this.StartCooking();
		}
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x00070B70 File Offset: 0x0006ED70
	public override void OnInventoryFirstCreated(global::ItemContainer container)
	{
		base.OnInventoryFirstCreated(container);
		if (this.startupContents == null)
		{
			return;
		}
		foreach (global::ItemAmount itemAmount in this.startupContents)
		{
			global::ItemManager.Create(itemAmount.itemDef, (int)itemAmount.amount, 0UL, true).MoveToContainer(container, -1, true, false, null, true);
		}
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x00070BC8 File Offset: 0x0006EDC8
	public override void OnItemAddedOrRemoved(global::Item item, bool bAdded)
	{
		base.OnItemAddedOrRemoved(item, bAdded);
		if (item != null)
		{
			global::ItemModCookable itemModCookable = item.info.ItemModCookable;
			if (itemModCookable != null)
			{
				item.cookTimeLeft = itemModCookable.cookTime;
			}
			if (item.HasFlag(global::Item.Flag.OnFire))
			{
				item.SetFlag(global::Item.Flag.OnFire, false);
				item.MarkDirty();
			}
			if (item.HasFlag(global::Item.Flag.Cooking))
			{
				item.SetFlag(global::Item.Flag.Cooking, false);
				item.MarkDirty();
			}
		}
		if (this.visualFood)
		{
			this.OnItemAddedOrRemovedVisualFood(item, bAdded);
		}
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x00070C44 File Offset: 0x0006EE44
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (!base.ItemFilter(item, targetSlot))
		{
			return false;
		}
		if (targetSlot == -1)
		{
			return false;
		}
		if (this.IsOutputItem(item) && item.GetEntityOwner() != this)
		{
			global::BaseEntity entityOwner = item.GetEntityOwner();
			if (entityOwner != this && entityOwner != null)
			{
				return false;
			}
		}
		global::BaseOven.MinMax? allowedSlots = this.GetAllowedSlots(item);
		return allowedSlots != null && targetSlot >= allowedSlots.Value.Min && targetSlot <= allowedSlots.Value.Max;
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x00070CCC File Offset: 0x0006EECC
	public global::BaseOven.MinMax? GetAllowedSlots(global::Item item)
	{
		int num = 0;
		int num2;
		if (this.IsBurnableItem(item))
		{
			num2 = this.fuelSlots;
		}
		else if (this.IsOutputItem(item))
		{
			num = this._outputSlotIndex;
			num2 = num + this.outputSlots;
		}
		else
		{
			if (!this.IsMaterialInput(item))
			{
				return null;
			}
			num = this._inputSlotIndex;
			num2 = num + this.inputSlots;
		}
		return new global::BaseOven.MinMax?(new global::BaseOven.MinMax(num, num2 - 1));
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x00070D40 File Offset: 0x0006EF40
	public global::BaseOven.MinMax GetOutputSlotRange()
	{
		return new global::BaseOven.MinMax(this._outputSlotIndex, this._outputSlotIndex + this.outputSlots - 1);
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x00070D5C File Offset: 0x0006EF5C
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		global::BaseOven.MinMax? allowedSlots = this.GetAllowedSlots(item);
		if (allowedSlots == null)
		{
			return -1;
		}
		for (int i = allowedSlots.Value.Min; i <= allowedSlots.Value.Max; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot == null || (slot.CanStack(item) && slot.amount < slot.MaxStackable()))
			{
				return i;
			}
		}
		return base.GetIdealSlot(player, container, item);
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x00070DD0 File Offset: 0x0006EFD0
	public virtual void OvenFull()
	{
		this.StopCooking();
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x00070DD8 File Offset: 0x0006EFD8
	public int GetFuelRate()
	{
		return 1;
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x00070DDC File Offset: 0x0006EFDC
	public int GetCharcoalRate()
	{
		return 1;
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06001490 RID: 5264 RVA: 0x00070DE0 File Offset: 0x0006EFE0
	public virtual bool CanRunWithNoFuel
	{
		get
		{
			return this.IsAlwaysOn();
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x00070DF0 File Offset: 0x0006EFF0
	public void Cook(float deltaTime)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			return;
		}
		global::Item item = this.FindBurnable();
		if (Interface.CallHook("OnOvenCook", this, item) != null)
		{
			return;
		}
		if (item == null && !this.CanRunWithNoFuel)
		{
			this.StopCooking();
			return;
		}
		foreach (global::Item item2 in base.inventory.itemList)
		{
			if (item2.position >= this._inputSlotIndex && item2.position < this._inputSlotIndex + this.inputSlots && !item2.HasFlag(global::Item.Flag.Cooking))
			{
				item2.SetFlag(global::Item.Flag.Cooking, true);
				item2.MarkDirty();
			}
		}
		this.IncreaseCookTime(deltaTime * this.GetSmeltingSpeed());
		global::BaseEntity slot = base.GetSlot(global::BaseEntity.Slot.FireMod);
		if (slot)
		{
			slot.SendMessage("Cook", deltaTime, SendMessageOptions.DontRequireReceiver);
		}
		if (item != null)
		{
			global::ItemModBurnable itemModBurnable = item.info.ItemModBurnable;
			item.fuel -= deltaTime * (this.cookingTemperature / 200f);
			if (!item.HasFlag(global::Item.Flag.OnFire))
			{
				item.SetFlag(global::Item.Flag.OnFire, true);
				item.MarkDirty();
			}
			if (item.fuel <= 0f)
			{
				this.ConsumeFuel(item, itemModBurnable);
			}
		}
		this.OnCooked();
		Interface.CallHook("OnOvenCooked", this, item, slot);
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x00070F50 File Offset: 0x0006F150
	protected virtual void OnCooked()
	{
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x00070F54 File Offset: 0x0006F154
	public void ConsumeFuel(global::Item fuel, global::ItemModBurnable burnable)
	{
		if (Interface.CallHook("OnFuelConsume", this, fuel, burnable) != null)
		{
			return;
		}
		if (this.allowByproductCreation && burnable.byproductItem != null && UnityEngine.Random.Range(0f, 1f) > burnable.byproductChance)
		{
			int num = burnable.byproductAmount * this.GetCharcoalRate();
			bool flag = false;
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item.info == burnable.byproductItem && item.amount + num < item.info.stackable)
				{
					item.amount += num;
					item.MarkDirty();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				global::Item item2 = global::ItemManager.Create(burnable.byproductItem, num, 0UL, true);
				if (!item2.MoveToContainer(base.inventory, -1, true, false, null, true))
				{
					this.OvenFull();
					item2.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
				}
			}
		}
		if (fuel.amount <= this.GetFuelRate())
		{
			fuel.Remove(0f);
			return;
		}
		int fuelRate = this.GetFuelRate();
		fuel.fuel = burnable.fuelAmount;
		fuel.UseItem(fuelRate);
		Interface.CallHook("OnFuelConsumed", this, fuel, burnable);
		Facepunch.Rust.Analytics.Azure.AddPendingItems(this, fuel.info.shortname, fuelRate, "smelt", true, false);
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x000710F4 File Offset: 0x0006F2F4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	protected virtual void SVSwitch(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (Interface.CallHook("OnOvenToggle", this, msg.player) != null)
		{
			return;
		}
		if (flag == base.IsOn())
		{
			return;
		}
		if (this.needsBuildingPrivilegeToUse && !msg.player.CanBuild())
		{
			return;
		}
		if (flag)
		{
			this.StartCooking();
			if (msg.player != null)
			{
				msg.player.ProcessMissionEvent(global::BaseMission.MissionEventType.STARTOVEN, new global::BaseMission.MissionEventPayload
				{
					UintIdentifier = this.prefabID,
					NetworkIdentifier = this.net.ID
				}, 1f);
				return;
			}
		}
		else
		{
			this.StopCooking();
		}
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x0007119C File Offset: 0x0006F39C
	public float GetTemperature(int slot)
	{
		object obj = Interface.CallHook("OnOvenTemperature", this, slot);
		if (obj is float)
		{
			return (float)obj;
		}
		if (!base.HasFlag(global::BaseEntity.Flags.On))
		{
			return 15f;
		}
		return this.cookingTemperature;
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x000711E0 File Offset: 0x0006F3E0
	public void UpdateAttachmentTemperature()
	{
		global::BaseEntity slot = base.GetSlot(global::BaseEntity.Slot.FireMod);
		if (slot)
		{
			slot.SendMessage("ParentTemperatureUpdate", base.inventory.temperature, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x0007121C File Offset: 0x0006F41C
	public virtual void StartCooking()
	{
		if (Interface.CallHook("OnOvenStart", this) != null)
		{
			return;
		}
		if (this.FindBurnable() == null && !this.CanRunWithNoFuel)
		{
			return;
		}
		base.inventory.temperature = this.cookingTemperature;
		this.UpdateAttachmentTemperature();
		global::BaseOven.cookQueue.Add(this);
		this.lastCookUpdate = 0f;
		this.lastCookVisualsUpdate = 0f;
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		Interface.CallHook("OnOvenStarted", this);
		if (this.hasOpenFlame)
		{
			SingletonComponent<global::NpcFireManager>.Instance.Add(this);
		}
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x000712B4 File Offset: 0x0006F4B4
	public virtual void StopCooking()
	{
		this.UpdateAttachmentTemperature();
		if (base.inventory != null)
		{
			base.inventory.temperature = 15f;
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item.HasFlag(global::Item.Flag.OnFire))
				{
					item.SetFlag(global::Item.Flag.OnFire, false);
					item.MarkDirty();
				}
				else if (item.HasFlag(global::Item.Flag.Cooking))
				{
					item.SetFlag(global::Item.Flag.Cooking, false);
					item.MarkDirty();
				}
			}
		}
		global::BaseOven.cookQueue.Remove(this);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (this.hasOpenFlame)
		{
			SingletonComponent<global::NpcFireManager>.Instance.Remove(this);
		}
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x00071380 File Offset: 0x0006F580
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsDestroyed && base.IsOn() && this.disabledBySplash;
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x0007139C File Offset: 0x0006F59C
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		this.StopCooking();
		return Mathf.Min(200, amount);
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x000713B0 File Offset: 0x0006F5B0
	public global::Item FindBurnable()
	{
		object obj = Interface.CallHook("OnFindBurnable", this);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		global::Item result;
		using (TimeWarning.New("FindBurnable", 0))
		{
			if (base.inventory == null)
			{
				result = null;
			}
			else
			{
				foreach (global::Item item in base.inventory.itemList)
				{
					if (this.IsBurnableItem(item))
					{
						return item;
					}
				}
				result = null;
			}
		}
		return result;
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x00071460 File Offset: 0x0006F660
	public void IncreaseCookTime(float amount)
	{
		using (TimeWarning.New("IncreaseCookTime", 0))
		{
			List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item.HasFlag(global::Item.Flag.Cooking))
				{
					list.Add(item);
				}
			}
			float delta = amount / (float)list.Count;
			foreach (global::Item item2 in list)
			{
				item2.OnCycle(delta);
			}
			Facepunch.Pool.Free<global::Item>(ref list, false);
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x0600149D RID: 5277 RVA: 0x0007153C File Offset: 0x0006F73C
	public global::ItemContainer Container
	{
		get
		{
			return base.inventory;
		}
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x00071544 File Offset: 0x0006F744
	public Vector2i InputSlotRange(int slotIndex)
	{
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.LargeFurnace)
		{
			return new Vector2i(0, 6);
		}
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.OilRefinery)
		{
			return new Vector2i(0, 1);
		}
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.ElectricFurnace)
		{
			return new Vector2i(0, 1);
		}
		return new Vector2i(0, 2);
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x00071580 File Offset: 0x0006F780
	public Vector2i OutputSlotRange(int slotIndex)
	{
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.LargeFurnace)
		{
			return new Vector2i(7, 16);
		}
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.OilRefinery)
		{
			return new Vector2i(2, 4);
		}
		if (this.IndustrialMode == global::BaseOven.IndustrialSlotMode.ElectricFurnace)
		{
			return new Vector2i(2, 4);
		}
		return new Vector2i(3, 5);
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x000715C0 File Offset: 0x0006F7C0
	public void OnStorageItemTransferBegin()
	{
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x000715C4 File Offset: 0x0006F7C4
	public void OnStorageItemTransferEnd()
	{
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000715C8 File Offset: 0x0006F7C8
	public global::BaseEntity IndustrialEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x000715CC File Offset: 0x0006F7CC
	public float GetSmeltingSpeed()
	{
		if (base.isServer)
		{
			return (float)this.smeltSpeed;
		}
		throw new Exception("No way it should be able to get here?");
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060014A4 RID: 5284 RVA: 0x000715E8 File Offset: 0x0006F7E8
	public float cookingTemperature
	{
		get
		{
			switch (this.temperature)
			{
			case global::BaseOven.TemperatureType.Warming:
				return 50f;
			case global::BaseOven.TemperatureType.Cooking:
				return 200f;
			case global::BaseOven.TemperatureType.Smelting:
				return 1000f;
			case global::BaseOven.TemperatureType.Fractioning:
				return 1500f;
			default:
				return 15f;
			}
		}
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x00071634 File Offset: 0x0006F834
	public bool IsBurnableItem(global::Item item)
	{
		return item.info.ItemModBurnable && (this.fuelType == null || item.info == this.fuelType);
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x0007166C File Offset: 0x0006F86C
	public bool IsBurnableByproduct(global::Item item)
	{
		global::ItemDefinition itemDefinition = this.fuelType;
		global::ItemModBurnable itemModBurnable = (itemDefinition != null) ? itemDefinition.ItemModBurnable : null;
		return !(itemModBurnable == null) && item.info == itemModBurnable.byproductItem;
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x000716A8 File Offset: 0x0006F8A8
	public bool IsMaterialInput(global::Item item)
	{
		global::ItemModCookable itemModCookable = item.info.ItemModCookable;
		return !(itemModCookable == null) && (float)itemModCookable.lowTemp <= this.cookingTemperature && (float)itemModCookable.highTemp >= this.cookingTemperature;
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x000716EC File Offset: 0x0006F8EC
	public bool IsMaterialOutput(global::Item item)
	{
		if (global::BaseOven._materialOutputCache == null)
		{
			this.BuildMaterialOutputCache();
		}
		HashSet<global::ItemDefinition> hashSet;
		if (!global::BaseOven._materialOutputCache.TryGetValue(this.cookingTemperature, out hashSet))
		{
			Debug.LogError("Can't find smeltable item list for oven");
			return true;
		}
		return hashSet.Contains(item.info);
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x00071734 File Offset: 0x0006F934
	public bool IsOutputItem(global::Item item)
	{
		return this.IsMaterialOutput(item) || this.IsBurnableByproduct(item);
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x00071748 File Offset: 0x0006F948
	private void BuildMaterialOutputCache()
	{
		global::BaseOven._materialOutputCache = new Dictionary<float, HashSet<global::ItemDefinition>>();
		foreach (float key in (from x in global::GameManager.server.preProcessed.prefabList.Values
		select x.GetComponent<global::BaseOven>() into x
		where x != null
		select x.cookingTemperature).Distinct<float>().ToArray<float>())
		{
			HashSet<global::ItemDefinition> hashSet = new HashSet<global::ItemDefinition>();
			global::BaseOven._materialOutputCache[key] = hashSet;
			foreach (global::ItemDefinition itemDefinition in global::ItemManager.itemList)
			{
				global::ItemModCookable itemModCookable = itemDefinition.ItemModCookable;
				if (!(itemModCookable == null) && itemModCookable.CanBeCookedByAtTemperature(key))
				{
					hashSet.Add(itemModCookable.becomeOnCooked);
				}
			}
		}
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x00071878 File Offset: 0x0006FA78
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return (this.hasFireDeploySlot && slot == global::BaseEntity.Slot.FireMod) || base.HasSlot(slot);
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x00071890 File Offset: 0x0006FA90
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.baseOven = Facepunch.Pool.Get<ProtoBuf.BaseOven>();
			info.msg.baseOven.cookSpeed = this.GetSmeltingSpeed();
			if (this.visualFood)
			{
				this.SaveVisualFood(info);
			}
		}
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x000718E4 File Offset: 0x0006FAE4
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x000718E8 File Offset: 0x0006FAE8
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (!this.CanPickupOven())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasAttachment, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x0007191C File Offset: 0x0006FB1C
	protected virtual bool CanPickupOven()
	{
		return this.children.Count == 0;
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x0007192C File Offset: 0x0006FB2C
	public virtual void SetAlwaysOn(bool flag)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved9, flag, false, true);
		this.AlwaysOnToggled(flag);
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00071944 File Offset: 0x0006FB44
	public void AlwaysOnToggled(bool flag)
	{
		if (!flag)
		{
			this.StopCooking();
			return;
		}
		if (base.IsOn())
		{
			return;
		}
		this.StartCooking();
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00071960 File Offset: 0x0006FB60
	public virtual bool IsAlwaysOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved9) && ConVar.Creative.alwaysOnEnabled;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00071978 File Offset: 0x0006FB78
	private void OnItemAddedOrRemovedVisualFood(global::Item item, bool bAdded)
	{
		if (bAdded)
		{
			for (int i = this._inputSlotIndex; i <= this._inputSlotIndex + this.inputSlots - 1; i++)
			{
				if (base.inventory.GetSlot(i) == item)
				{
					this.AddVisualFood(item, i - this._inputSlotIndex);
					break;
				}
			}
		}
		if (!bAdded)
		{
			if (item.uid.Value != 0UL)
			{
				this.TryRemoveVisualFood(item);
			}
			this.RemoveFinishedVisualFood(item);
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x000719E8 File Offset: 0x0006FBE8
	public override void OnItemPositionChanged(global::Item item, int from, int to)
	{
		base.OnItemPositionChanged(item, from, to);
		if (from < this._inputSlotIndex || to > this._inputSlotIndex + this.inputSlots)
		{
			return;
		}
		using (List<global::BaseOven.CookingItem>.Enumerator enumerator = this.cookingItems.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.itemInstanceID.Value == item.uid.Value)
				{
					this.MoveVisualFood(item, to);
				}
			}
		}
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00071A78 File Offset: 0x0006FC78
	public override void OnItemAddedToStack(global::Item item, int amount)
	{
		this.UpdateVisualFoodAmount(item);
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00071A84 File Offset: 0x0006FC84
	public override void OnItemRemovedFromStack(global::Item item, int amount)
	{
		this.UpdateVisualFoodAmount(item);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00071A90 File Offset: 0x0006FC90
	private void UpdateVisualFoodAmount(global::Item item)
	{
		foreach (global::BaseOven.CookingItem cookingItem in this.cookingItems)
		{
			if (cookingItem.itemInstanceID.Value == item.uid.Value)
			{
				cookingItem.cookingProgress = 0f;
				cookingItem.initialStackSize = item.amount;
			}
		}
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00071B0C File Offset: 0x0006FD0C
	private void MoveVisualFood(global::Item item, int to)
	{
		foreach (global::BaseOven.CookingItem cookingItem in this.cookingItems)
		{
			if (cookingItem.itemInstanceID.Value == item.uid.Value)
			{
				cookingItem.slotIndex = to - this._inputSlotIndex;
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00071B88 File Offset: 0x0006FD88
	public void AddVisualFood(global::Item item, int slot)
	{
		if (!this.visualFood)
		{
			return;
		}
		global::BaseOven.CookingItem cookingItem = this.cookingItems.Find((global::BaseOven.CookingItem x) => x.slotIndex == slot);
		if (cookingItem != null)
		{
			if (cookingItem.cookingProgress != 1f)
			{
				return;
			}
			this.TryRemoveVisualFood(cookingItem.itemInstanceID);
		}
		if (item != null)
		{
			global::BaseOven.CookingItem item2 = new global::BaseOven.CookingItem
			{
				itemInstanceID = item.uid,
				itemID = item.info.itemid,
				byproductItemID = item.info.ItemModCookable.becomeOnCooked.itemid,
				slotIndex = slot,
				initialStackSize = item.amount,
				cookingProgress = 0f
			};
			this.cookingItems.Add(item2);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00071C5C File Offset: 0x0006FE5C
	public void TryRemoveVisualFood(global::Item item)
	{
		this.TryRemoveVisualFood(item.uid);
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00071C6C File Offset: 0x0006FE6C
	public void TryRemoveVisualFood(ItemId itemId)
	{
		for (int i = this.cookingItems.Count - 1; i >= 0; i--)
		{
			if (this.cookingItems[i].itemInstanceID == itemId)
			{
				this.cookingItems.RemoveAt(i);
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00071CC0 File Offset: 0x0006FEC0
	private void RemoveFinishedVisualFood(global::Item cookedItem)
	{
		for (int i = this.cookingItems.Count - 1; i >= 0; i--)
		{
			if (this.cookingItems[i].cookingProgress == 1f && this.cookingItems[i].byproductItemID == cookedItem.info.itemid)
			{
				bool flag = true;
				for (int j = this._outputSlotIndex; j <= this._outputSlotIndex + this.outputSlots - 1; j++)
				{
					global::Item slot = base.inventory.GetSlot(j);
					if (slot != null && slot.info.itemid == cookedItem.info.itemid)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					this.cookingItems.RemoveAt(i);
				}
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00071D84 File Offset: 0x0006FF84
	private void SaveVisualFood(global::BaseNetworkable.SaveInfo info)
	{
		info.msg.baseOven.cookingItems = Facepunch.Pool.Get<List<ProtoBuf.BaseOven.CookingItem>>();
		foreach (global::BaseOven.CookingItem cookingItem in this.cookingItems)
		{
			ProtoBuf.BaseOven.CookingItem cookingItem2 = Facepunch.Pool.Get<ProtoBuf.BaseOven.CookingItem>();
			cookingItem2.itemID = cookingItem.itemID;
			cookingItem2.slotIndex = cookingItem.slotIndex;
			cookingItem2.initialStackSize = cookingItem.initialStackSize;
			cookingItem2.cookingProgress = cookingItem.cookingProgress;
			info.msg.baseOven.cookingItems.Add(cookingItem2);
		}
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00071E34 File Offset: 0x00070034
	private void CookVisuals()
	{
		foreach (global::BaseOven.CookingItem cookingItem in this.cookingItems)
		{
			if (base.inventory != null && cookingItem != null && cookingItem.cookingProgress != 1f)
			{
				global::Item slot = base.inventory.GetSlot(cookingItem.slotIndex + this._inputSlotIndex);
				if (slot == null)
				{
					cookingItem.cookingProgress = 1f;
				}
				else
				{
					float cookTime = slot.info.ItemModCookable.cookTime;
					float cookingProgress = ((float)(cookingItem.initialStackSize - slot.amount) + (1f - slot.cookTimeLeft / cookTime)) / (float)cookingItem.initialStackSize;
					cookingItem.cookingProgress = cookingProgress;
				}
			}
		}
	}

	// Token: 0x04000726 RID: 1830
	private static Dictionary<float, HashSet<global::ItemDefinition>> _materialOutputCache;

	// Token: 0x04000727 RID: 1831
	[Header("Base Oven Settings")]
	public global::BaseOven.TemperatureType temperature;

	// Token: 0x04000728 RID: 1832
	public global::BaseEntity.Menu.Option switchOnMenu;

	// Token: 0x04000729 RID: 1833
	public global::BaseEntity.Menu.Option switchOffMenu;

	// Token: 0x0400072A RID: 1834
	public global::ItemAmount[] startupContents;

	// Token: 0x0400072B RID: 1835
	public bool allowByproductCreation = true;

	// Token: 0x0400072C RID: 1836
	public global::ItemDefinition fuelType;

	// Token: 0x0400072D RID: 1837
	[FormerlySerializedAs("canModFire")]
	public bool hasFireDeploySlot;

	// Token: 0x0400072E RID: 1838
	public bool hasOpenFlame;

	// Token: 0x0400072F RID: 1839
	public bool disabledBySplash = true;

	// Token: 0x04000730 RID: 1840
	public int smeltSpeed = 1;

	// Token: 0x04000731 RID: 1841
	public int fuelSlots = 1;

	// Token: 0x04000732 RID: 1842
	public int inputSlots = 1;

	// Token: 0x04000733 RID: 1843
	public int outputSlots = 1;

	// Token: 0x04000734 RID: 1844
	public global::BaseOven.IndustrialSlotMode IndustrialMode;

	// Token: 0x04000735 RID: 1845
	public const global::BaseEntity.Flags Flag_CookingPaused = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000736 RID: 1846
	public const global::BaseEntity.Flags AlwaysOn = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04000737 RID: 1847
	public int _activeCookingSlot = -1;

	// Token: 0x04000738 RID: 1848
	public int _inputSlotIndex;

	// Token: 0x04000739 RID: 1849
	public int _outputSlotIndex;

	// Token: 0x0400073A RID: 1850
	public static global::BaseOven.BaseOvenWorkQueue cookQueue = new global::BaseOven.BaseOvenWorkQueue();

	// Token: 0x0400073B RID: 1851
	private TimeSince lastCookUpdate;

	// Token: 0x0400073C RID: 1852
	private TimeSince lastCookVisualsUpdate;

	// Token: 0x0400073D RID: 1853
	public const float UpdateRate = 0.5f;

	// Token: 0x0400073E RID: 1854
	private const float VisualUpdateRate = 0.05f;

	// Token: 0x0400073F RID: 1855
	private List<global::BaseOven.CookingItem> cookingItems = new List<global::BaseOven.CookingItem>();

	// Token: 0x04000740 RID: 1856
	public bool visualFood;

	// Token: 0x04000741 RID: 1857
	public global::SoundDefinition sizzlingSoundDef;

	// Token: 0x04000742 RID: 1858
	private global::Sound sizzlingSound;

	// Token: 0x020000FC RID: 252
	public enum TemperatureType
	{
		// Token: 0x04000744 RID: 1860
		Normal,
		// Token: 0x04000745 RID: 1861
		Warming,
		// Token: 0x04000746 RID: 1862
		Cooking,
		// Token: 0x04000747 RID: 1863
		Smelting,
		// Token: 0x04000748 RID: 1864
		Fractioning
	}

	// Token: 0x020000FD RID: 253
	public enum IndustrialSlotMode
	{
		// Token: 0x0400074A RID: 1866
		Furnace,
		// Token: 0x0400074B RID: 1867
		LargeFurnace,
		// Token: 0x0400074C RID: 1868
		OilRefinery,
		// Token: 0x0400074D RID: 1869
		ElectricFurnace
	}

	// Token: 0x020000FE RID: 254
	public class BaseOvenWorkQueue : PersistentObjectWorkQueue<global::BaseOven>
	{
		// Token: 0x060014C1 RID: 5313 RVA: 0x00071F64 File Offset: 0x00070164
		protected override void RunJob(global::BaseOven oven)
		{
			if (oven.lastCookUpdate > 0.5f)
			{
				oven.lastCookUpdate -= 0.5f;
				oven.Cook(0.5f);
				oven.lastCookUpdate = 0f;
			}
			if (oven.visualFood && oven.lastCookVisualsUpdate > 0.05f)
			{
				oven.lastCookVisualsUpdate = 0f;
				oven.CookVisuals();
			}
		}
	}

	// Token: 0x020000FF RID: 255
	public struct MinMax
	{
		// Token: 0x060014C3 RID: 5315 RVA: 0x00071FF4 File Offset: 0x000701F4
		public MinMax(int min, int max)
		{
			this.Min = min;
			this.Max = max;
		}

		// Token: 0x0400074E RID: 1870
		public int Min;

		// Token: 0x0400074F RID: 1871
		public int Max;
	}

	// Token: 0x02000100 RID: 256
	public enum OvenItemType
	{
		// Token: 0x04000751 RID: 1873
		Burnable,
		// Token: 0x04000752 RID: 1874
		Byproduct,
		// Token: 0x04000753 RID: 1875
		MaterialInput,
		// Token: 0x04000754 RID: 1876
		MaterialOutput
	}

	// Token: 0x02000101 RID: 257
	public class CookingItem
	{
		// Token: 0x04000755 RID: 1877
		public ItemId itemInstanceID;

		// Token: 0x04000756 RID: 1878
		public int slotIndex;

		// Token: 0x04000757 RID: 1879
		public float cookingProgress;

		// Token: 0x04000758 RID: 1880
		public int itemID;

		// Token: 0x04000759 RID: 1881
		public int byproductItemID;

		// Token: 0x0400075A RID: 1882
		public int initialStackSize;
	}
}
