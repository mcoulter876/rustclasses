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

// Token: 0x02000312 RID: 786
public class WeaponRack : global::StorageContainer
{
	// Token: 0x06003266 RID: 12902 RVA: 0x001433D8 File Offset: 0x001415D8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WeaponRack.OnRpcMessage", 0))
		{
			if (rpc == 1682065633U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LoadWeaponAmmo ");
				}
				using (TimeWarning.New("LoadWeaponAmmo", 0))
				{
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
							this.LoadWeaponAmmo(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in LoadWeaponAmmo", true);
					}
				}
				return true;
			}
			if (rpc == 879556270U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqMountBackSlot ");
				}
				using (TimeWarning.New("ReqMountBackSlot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(879556270U, "ReqMountBackSlot", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(879556270U, "ReqMountBackSlot", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqMountBackSlot(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ReqMountBackSlot", true);
					}
				}
				return true;
			}
			if (rpc == 2640584497U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqMountWeapon ");
				}
				using (TimeWarning.New("ReqMountWeapon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2640584497U, "ReqMountWeapon", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2640584497U, "ReqMountWeapon", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqMountWeapon(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in ReqMountWeapon", true);
					}
				}
				return true;
			}
			if (rpc == 2753286621U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqSwapWeapon ");
				}
				using (TimeWarning.New("ReqSwapWeapon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2753286621U, "ReqSwapWeapon", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2753286621U, "ReqSwapWeapon", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqSwapWeapon(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in ReqSwapWeapon", true);
					}
				}
				return true;
			}
			if (rpc == 3761066327U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqTakeAll ");
				}
				using (TimeWarning.New("ReqTakeAll", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3761066327U, "ReqTakeAll", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3761066327U, "ReqTakeAll", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqTakeAll(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in ReqTakeAll", true);
					}
				}
				return true;
			}
			if (rpc == 1987971716U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqTakeWeapon ");
				}
				using (TimeWarning.New("ReqTakeWeapon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1987971716U, "ReqTakeWeapon", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1987971716U, "ReqTakeWeapon", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqTakeWeapon(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in ReqTakeWeapon", true);
					}
				}
				return true;
			}
			if (rpc == 3314206579U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReqUnloadWeapon ");
				}
				using (TimeWarning.New("ReqUnloadWeapon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3314206579U, "ReqUnloadWeapon", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3314206579U, "ReqUnloadWeapon", this, player, 2f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ReqUnloadWeapon(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in ReqUnloadWeapon", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x00143E7C File Offset: 0x0014207C
	public override void InitShared()
	{
		base.InitShared();
		if (this.SetGridCellSizeFromCollision)
		{
			this.GridCellSize = this.Collision.size.x / (float)this.GridCellCountX;
		}
		this.gridSlots = new global::WeaponRackSlot[this.Capacity];
		for (int i = 0; i < this.gridSlots.Length; i++)
		{
			this.gridSlots[i] = new global::WeaponRackSlot();
		}
		this.ClearGridCellContentsRefs();
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x00143EEC File Offset: 0x001420EC
	private void ClearGridCellContentsRefs()
	{
		if (this.gridCellSlotReferences == null)
		{
			this.gridCellSlotReferences = new global::WeaponRackSlot[this.GridCellCountX * this.GridCellCountY];
			return;
		}
		for (int i = 0; i < this.gridCellSlotReferences.Length; i++)
		{
			this.gridCellSlotReferences[i] = null;
		}
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x00143F38 File Offset: 0x00142138
	private void SetupSlot(global::WeaponRackSlot slot)
	{
		if (slot == null || slot.ItemDef == null)
		{
			return;
		}
		this.SetGridCellContents(slot, false);
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x00143F54 File Offset: 0x00142154
	private void ClearSlot(global::WeaponRackSlot slot)
	{
		if (slot == null || !slot.Used)
		{
			return;
		}
		this.SetGridCellContents(slot, true);
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x00143F6C File Offset: 0x0014216C
	public void SetGridCellContents(global::WeaponRackSlot slot, bool clear)
	{
		if (slot == null)
		{
			return;
		}
		global::WorldModelRackMountConfig forItemDef = global::WorldModelRackMountConfig.GetForItemDef(slot.ItemDef);
		if (forItemDef == null)
		{
			return;
		}
		Vector2Int xyforIndex = this.GetXYForIndex(slot.GridSlotIndex);
		Vector2Int weaponSize = this.GetWeaponSize(forItemDef, slot.Rotation);
		Vector2Int weaponStart = this.GetWeaponStart(xyforIndex, weaponSize, false);
		if (weaponStart.x < 0 || weaponStart.y < 0)
		{
			return;
		}
		if (weaponStart.x + weaponSize.x > this.GridCellCountX || weaponStart.y + weaponSize.y > this.GridCellCountY)
		{
			return;
		}
		for (int i = weaponStart.y; i < weaponStart.y + weaponSize.y; i++)
		{
			for (int j = weaponStart.x; j < weaponStart.x + weaponSize.x; j++)
			{
				this.gridCellSlotReferences[this.GetGridCellIndex(j, i)] = (clear ? null : slot);
			}
		}
		slot.SetUsed(!clear);
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x00144068 File Offset: 0x00142268
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		global::WeaponRack.usedSlots.Clear();
		this.ClearGridCellContentsRefs();
		if (info.msg.weaponRack == null)
		{
			return;
		}
		foreach (WeaponRackItem weaponRackItem in info.msg.weaponRack.items)
		{
			global::WeaponRack.usedSlots.Add(weaponRackItem.inventorySlot);
			this.gridSlots[weaponRackItem.inventorySlot].InitFromProto(weaponRackItem);
		}
		for (int i = 0; i < this.Capacity; i++)
		{
			if (global::WeaponRack.usedSlots.Contains(i))
			{
				this.SetupSlot(this.gridSlots[i]);
			}
			else
			{
				this.ClearSlot(this.gridSlots[i]);
			}
		}
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x00144144 File Offset: 0x00142344
	public global::WeaponRackSlot GetWeaponAtIndex(int gridIndex)
	{
		if (gridIndex < 0)
		{
			return null;
		}
		if (gridIndex >= this.gridCellSlotReferences.Length)
		{
			return null;
		}
		return this.gridCellSlotReferences[gridIndex];
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x00144164 File Offset: 0x00142364
	public Vector2Int GetXYForIndex(int index)
	{
		return new Vector2Int(index % this.GridCellCountX, index / this.GridCellCountX);
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x0014417C File Offset: 0x0014237C
	private Vector2Int GetWeaponSize(global::WorldModelRackMountConfig config, int rotation)
	{
		int num = (this.Type == global::WeaponRack.RackType.Board) ? config.XSize : config.ZSize;
		int num2 = (this.Type == global::WeaponRack.RackType.Board) ? config.YSize : config.XSize;
		if (rotation != 0 && this.Type == global::WeaponRack.RackType.Board)
		{
			return new Vector2Int(num2, num);
		}
		return new Vector2Int(num, num2);
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x001441D4 File Offset: 0x001423D4
	private Vector2Int GetWeaponStart(Vector2Int targetXY, Vector2Int size, bool clamp)
	{
		if (this.Type == global::WeaponRack.RackType.Board)
		{
			targetXY.x -= size.x / 2;
			targetXY.y -= size.y / 2;
		}
		if (clamp)
		{
			targetXY.x = Mathf.Max(targetXY.x, 0);
			targetXY.y = Mathf.Max(targetXY.y, 0);
		}
		return targetXY;
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x00144244 File Offset: 0x00142444
	public bool CanAcceptWeaponType(global::WorldModelRackMountConfig weaponConfig)
	{
		return !(weaponConfig == null) && !weaponConfig.ExcludedRackTypes.Contains(this.Type) && (this.CustomRackType == global::WeaponRack.SpecialRackType.None || weaponConfig.FindCustomRackPosition(this.CustomRackType) != null);
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x00144280 File Offset: 0x00142480
	public int GetBestPlacementCellIndex(Vector2Int targetXY, global::WorldModelRackMountConfig config, int rotation, global::WeaponRackSlot ignoreSlot)
	{
		if (this.Type == global::WeaponRack.RackType.Stand)
		{
			targetXY.y = 0;
		}
		int gridCellIndex = this.GetGridCellIndex(targetXY.x, targetXY.y);
		if (this.GridCellsFree(config, gridCellIndex, rotation, ignoreSlot))
		{
			return gridCellIndex;
		}
		float num = float.MaxValue;
		int result = -1;
		Vector2Int weaponSize = this.GetWeaponSize(config, rotation);
		Vector2Int weaponStart = this.GetWeaponStart(targetXY, weaponSize, true);
		Vector2Int b = default(Vector2Int);
		for (int i = weaponStart.y; i < weaponStart.y + weaponSize.y + 1; i++)
		{
			if (this.Type != global::WeaponRack.RackType.Stand || i == 0)
			{
				for (int j = weaponStart.x; j < weaponStart.x + weaponSize.x + 1; j++)
				{
					gridCellIndex = this.GetGridCellIndex(j, i);
					if (this.GridCellsFree(config, gridCellIndex, rotation, ignoreSlot))
					{
						b.x = j;
						b.y = i;
						float num2 = Vector2Int.Distance(targetXY, b);
						if (num2 < num)
						{
							result = gridCellIndex;
							num = num2;
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x00144384 File Offset: 0x00142584
	public int GetGridIndexAtPosition(Vector3 pos)
	{
		float num = this.Collision.size.x - (pos.x + this.Collision.size.x / 2f);
		float num2 = pos.y + this.Collision.size.y / 2f;
		int num3 = (int)(num / this.GridCellSize);
		return (int)(num2 / this.GridCellSize) * this.GridCellCountX + num3;
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x001443F8 File Offset: 0x001425F8
	private bool GridCellsFree(global::WorldModelRackMountConfig config, int gridIndex, int rotation, global::WeaponRackSlot ignoreGridSlot)
	{
		if (gridIndex == -1)
		{
			return false;
		}
		Vector2Int xyforIndex = this.GetXYForIndex(gridIndex);
		Vector2Int weaponSize = this.GetWeaponSize(config, rotation);
		Vector2Int weaponStart = this.GetWeaponStart(xyforIndex, weaponSize, false);
		if (weaponStart.x < 0 || weaponStart.y < 0)
		{
			return false;
		}
		for (int i = weaponStart.y; i < weaponStart.y + weaponSize.y; i++)
		{
			for (int j = weaponStart.x; j < weaponStart.x + weaponSize.x; j++)
			{
				int gridCellIndex = this.GetGridCellIndex(j, i);
				if (gridCellIndex == -1 || !this.GridCellFree(gridCellIndex, ignoreGridSlot))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x001444A0 File Offset: 0x001426A0
	private int GetGridCellIndex(int x, int y)
	{
		if (x < 0 || x >= this.GridCellCountX || y < 0 || y >= this.GridCellCountY)
		{
			return -1;
		}
		return y * this.GridCellCountX + x;
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x001444C8 File Offset: 0x001426C8
	private bool GridCellFree(int index, global::WeaponRackSlot ignoreSlot)
	{
		return this.gridCellSlotReferences[index] == null || (ignoreSlot != null && this.gridCellSlotReferences[index] == ignoreSlot);
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x001444E8 File Offset: 0x001426E8
	private static bool ItemIsRackMountable(global::Item item)
	{
		return global::WorldModelRackMountConfig.GetForItemDef(item.info) != null;
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x001444FC File Offset: 0x001426FC
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.InventoryItemFilter));
		this.SpawnLightSubEntities();
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x00144554 File Offset: 0x00142754
	private void SpawnLightSubEntities()
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (this.LightPrefab == null)
		{
			return;
		}
		if (this.LightPoints == null)
		{
			return;
		}
		foreach (Transform transform in this.LightPoints)
		{
			global::SimpleLight simpleLight = global::GameManager.server.CreateEntity(this.LightPrefab.resourcePath, transform.position, transform.rotation, true) as global::SimpleLight;
			if (simpleLight)
			{
				simpleLight.enableSaving = true;
				simpleLight.SetParent(this, true, false);
				simpleLight.Spawn();
			}
		}
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x001445DC File Offset: 0x001427DC
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		bool flag = false;
		if (!added)
		{
			foreach (global::WeaponRackSlot weaponRackSlot in this.gridSlots)
			{
				if (weaponRackSlot != null && weaponRackSlot.Used)
				{
					global::ItemDefinition itemDef = weaponRackSlot.ItemDef;
					if (itemDef == null || !itemDef.IsAllowed(EraRestriction.Default))
					{
						this.ClearSlot(weaponRackSlot);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x0600327B RID: 12923 RVA: 0x00144648 File Offset: 0x00142848
	private bool InventoryItemFilter(global::Item item, int targetSlot)
	{
		return item != null && global::WeaponRack.ItemIsRackMountable(item);
	}

	// Token: 0x0600327C RID: 12924 RVA: 0x00144658 File Offset: 0x00142858
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.weaponRack = Facepunch.Pool.Get<ProtoBuf.WeaponRack>();
		info.msg.weaponRack.items = Facepunch.Pool.Get<List<WeaponRackItem>>();
		foreach (global::WeaponRackSlot weaponRackSlot in this.gridSlots)
		{
			if (weaponRackSlot.Used)
			{
				global::Item slot = base.inventory.GetSlot(weaponRackSlot.InventoryIndex);
				WeaponRackItem proto = Facepunch.Pool.Get<WeaponRackItem>();
				info.msg.weaponRack.items.Add(weaponRackSlot.SaveToProto(slot, proto));
			}
		}
	}

	// Token: 0x0600327D RID: 12925 RVA: 0x001446EC File Offset: 0x001428EC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	private void ReqSwapWeapon(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		int rotation = msg.read.Int32();
		global::HeldEntity heldEntity = msg.player.GetHeldEntity();
		global::Item item = (heldEntity != null) ? heldEntity.GetItem() : null;
		if (item == null)
		{
			return;
		}
		this.SwapPlayerWeapon(msg.player, num, item.position, rotation);
	}

	// Token: 0x0600327E RID: 12926 RVA: 0x00144748 File Offset: 0x00142948
	private void SwapPlayerWeapon(global::BasePlayer player, int gridCellIndex, int takeFromBeltIndex, int rotation)
	{
		global::HeldEntity heldEntity = player.GetHeldEntity();
		global::Item item = (heldEntity != null) ? heldEntity.GetItem() : null;
		if (item == null)
		{
			return;
		}
		global::WorldModelRackMountConfig forItemDef = global::WorldModelRackMountConfig.GetForItemDef(item.info);
		if (forItemDef == null)
		{
			return;
		}
		global::WeaponRackSlot weaponAtIndex = this.GetWeaponAtIndex(gridCellIndex);
		if (weaponAtIndex == null)
		{
			return;
		}
		int mountSlotIndex = gridCellIndex;
		if (this.CustomRackType != global::WeaponRack.SpecialRackType.None)
		{
			gridCellIndex = 0;
		}
		int bestPlacementCellIndex = this.GetBestPlacementCellIndex(this.GetXYForIndex(gridCellIndex), forItemDef, rotation, weaponAtIndex);
		if (bestPlacementCellIndex == -1)
		{
			return;
		}
		if (Interface.CallHook("OnRackedWeaponSwap", item, weaponAtIndex, player, this) != null)
		{
			return;
		}
		item.RemoveFromContainer();
		this.GivePlayerWeapon(player, mountSlotIndex, takeFromBeltIndex, false, true);
		this.MountWeapon(item, player, bestPlacementCellIndex, rotation, false);
		global::ItemManager.DoRemoves(false);
		base.SendNetworkUpdateImmediate();
		Interface.CallHook("OnRackedWeaponSwapped", item, weaponAtIndex, player, this);
	}

	// Token: 0x0600327F RID: 12927 RVA: 0x00144800 File Offset: 0x00142A00
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void ReqTakeWeapon(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		this.GivePlayerWeapon(msg.player, num, -1, true, true);
	}

	// Token: 0x06003280 RID: 12928 RVA: 0x00144830 File Offset: 0x00142A30
	private void GivePlayerWeapon(global::BasePlayer player, int mountSlotIndex, int playerBeltIndex = -1, bool tryHold = true, bool sendUpdate = true)
	{
		if (player == null)
		{
			return;
		}
		global::WeaponRackSlot weaponAtIndex = this.GetWeaponAtIndex(mountSlotIndex);
		if (weaponAtIndex == null)
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(weaponAtIndex.InventoryIndex);
		if (slot == null)
		{
			return;
		}
		if (Interface.CallHook("OnRackedWeaponTake", slot, player, this) != null)
		{
			return;
		}
		this.ClearSlot(weaponAtIndex);
		bool flag = false;
		bool flag2 = true;
		if (slot.IsBackpack())
		{
			flag2 = false;
			if (slot.info.GetComponent<global::ItemModBackpack>() != null && player.inventory.GetAnyBackpack() == null)
			{
				flag = slot.MoveToContainer(player.inventory.containerWear, -1, true, false, null, true);
			}
		}
		if (!flag)
		{
			flag = slot.MoveToContainer(player.inventory.containerBelt, playerBeltIndex, true, false, null, true);
		}
		if (flag)
		{
			if (flag2 && ((tryHold && player.GetHeldEntity() == null) || playerBeltIndex != -1))
			{
				base.ClientRPC(global::RpcTarget.Player("SetActiveBeltSlot", player), slot.position, slot.uid);
			}
			base.ClientRPC(global::RpcTarget.Player("PlayGrabSound", player), slot.info.itemid);
		}
		else if (!slot.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
		{
			slot.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
		}
		if (sendUpdate)
		{
			global::ItemManager.DoRemoves(false);
			base.SendNetworkUpdateImmediate();
		}
		Interface.CallHook("OnRackedWeaponTaken", slot, player, this);
	}

	// Token: 0x06003281 RID: 12929 RVA: 0x00144994 File Offset: 0x00142B94
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ReqTakeAll(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		this.GivePlayerAllWeapons(msg.player, num);
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x001449C0 File Offset: 0x00142BC0
	private void GivePlayerAllWeapons(global::BasePlayer player, int mountSlotIndex)
	{
		if (player == null)
		{
			return;
		}
		global::WeaponRackSlot weaponAtIndex = this.GetWeaponAtIndex(mountSlotIndex);
		if (weaponAtIndex != null)
		{
			this.GivePlayerWeapon(player, weaponAtIndex.GridSlotIndex, -1, true, true);
		}
		for (int i = this.gridSlots.Length - 1; i >= 0; i--)
		{
			global::WeaponRackSlot weaponRackSlot = this.gridSlots[i];
			if (weaponRackSlot.Used)
			{
				this.GivePlayerWeapon(player, weaponRackSlot.GridSlotIndex, -1, false, true);
			}
		}
		global::ItemManager.DoRemoves(false);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06003283 RID: 12931 RVA: 0x00144A34 File Offset: 0x00142C34
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void ReqUnloadWeapon(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		this.UnloadWeapon(msg.player, num);
	}

	// Token: 0x06003284 RID: 12932 RVA: 0x00144A60 File Offset: 0x00142C60
	private void UnloadWeapon(global::BasePlayer player, int mountSlotIndex)
	{
		if (player == null)
		{
			return;
		}
		global::WeaponRackSlot weaponAtIndex = this.GetWeaponAtIndex(mountSlotIndex);
		if (weaponAtIndex == null)
		{
			return;
		}
		if (!weaponAtIndex.CanBeReloadedAtWeaponRack())
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(weaponAtIndex.InventoryIndex);
		if (slot == null)
		{
			return;
		}
		if (Interface.CallHook("OnRackedWeaponUnload", slot, player, this) != null)
		{
			return;
		}
		global::BaseEntity heldEntity = slot.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
		if (component == null)
		{
			return;
		}
		global::ItemDefinition ammoType = component.primaryMagazine.ammoType;
		component.UnloadAmmo(slot, player);
		this.SetSlotAmmoDetails(weaponAtIndex, slot);
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.Player("PlayAmmoSound", player), ammoType.itemid, 1);
		Interface.CallHook("OnRackedWeaponUnloaded", slot, player, this);
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x00144B20 File Offset: 0x00142D20
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ReqMountWeapon(global::BaseEntity.RPCMessage msg)
	{
		if (base.inventory.itemList.Count == base.inventory.capacity)
		{
			return;
		}
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		int rotation = msg.read.Int32();
		this.MountWeapon(msg.player, num, rotation);
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x00144B78 File Offset: 0x00142D78
	private void MountWeapon(global::BasePlayer player, int gridCellIndex, int rotation)
	{
		if (player == null)
		{
			return;
		}
		global::HeldEntity heldEntity = player.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::Item item = heldEntity.GetItem();
		if (item == null)
		{
			return;
		}
		this.MountWeapon(item, player, gridCellIndex, rotation, true);
	}

	// Token: 0x06003287 RID: 12935 RVA: 0x00144BB8 File Offset: 0x00142DB8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(2f)]
	private void ReqMountBackSlot(global::BaseEntity.RPCMessage msg)
	{
		if (base.inventory.itemList.Count == base.inventory.capacity)
		{
			return;
		}
		int num = msg.read.Int32();
		if (num == -1)
		{
			return;
		}
		int rotation = msg.read.Int32();
		this.MountBackSlot(msg.player, num, rotation);
	}

	// Token: 0x06003288 RID: 12936 RVA: 0x00144C10 File Offset: 0x00142E10
	private void MountBackSlot(global::BasePlayer player, int gridCellIndex, int rotation)
	{
		if (player == null)
		{
			return;
		}
		global::Item anyBackpack = player.inventory.GetAnyBackpack();
		if (anyBackpack == null)
		{
			return;
		}
		if (anyBackpack.info.GetComponent<global::ItemModBackpack>() != null && anyBackpack.contents != null && anyBackpack.contents.itemList != null && anyBackpack.contents.itemList.Count > 0)
		{
			return;
		}
		this.MountWeapon(anyBackpack, player, gridCellIndex, rotation, true);
	}

	// Token: 0x06003289 RID: 12937 RVA: 0x00144C80 File Offset: 0x00142E80
	private void SetSlotItem(global::WeaponRackSlot slot, global::Item item, int gridCellIndex, int rotation)
	{
		global::Item slot2 = base.inventory.GetSlot(item.position);
		slot.SetItem(item, (slot2 != null) ? slot2.info : null, gridCellIndex, rotation);
	}

	// Token: 0x0600328A RID: 12938 RVA: 0x00144CAC File Offset: 0x00142EAC
	private void SetSlotAmmoDetails(global::WeaponRackSlot slot, global::Item item)
	{
		if (slot == null)
		{
			return;
		}
		slot.SetAmmoDetails(item);
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x00144CBC File Offset: 0x00142EBC
	private bool MountWeapon(global::Item item, global::BasePlayer player, int gridCellIndex, int rotation, bool sendUpdate = true)
	{
		if (item == null)
		{
			return false;
		}
		if (player == null)
		{
			return false;
		}
		object obj = Interface.CallHook("OnRackedWeaponMount", item, player, this);
		if (obj != null)
		{
			return obj is bool && (bool)obj;
		}
		int itemid = item.info.itemid;
		global::WorldModelRackMountConfig forItemDef = global::WorldModelRackMountConfig.GetForItemDef(item.info);
		if (forItemDef == null)
		{
			Debug.LogWarning("no rackmount config");
			return false;
		}
		if (!this.CanAcceptWeaponType(forItemDef))
		{
			return false;
		}
		if (!this.GridCellsFree(forItemDef, gridCellIndex, rotation, null))
		{
			return false;
		}
		if (item.MoveToContainer(base.inventory, -1, false, false, null, true) && item.position >= 0 && item.position < this.gridSlots.Length)
		{
			global::WeaponRackSlot slot = this.gridSlots[item.position];
			this.SetSlotItem(slot, item, gridCellIndex, rotation);
			this.SetupSlot(slot);
			if (player != null)
			{
				base.ClientRPC(global::RpcTarget.Player("PlayMountSound", player), itemid);
			}
		}
		if (sendUpdate)
		{
			global::ItemManager.DoRemoves(false);
			base.SendNetworkUpdateImmediate();
		}
		Interface.CallHook("OnRackedWeaponMounted", item, player, this);
		return true;
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x00144DCC File Offset: 0x00142FCC
	private void PlayMountSound(int itemID)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("PlayMountSound"), itemID);
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x00144DE0 File Offset: 0x00142FE0
	[global::BaseEntity.RPC_Server]
	private void LoadWeaponAmmo(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player)
		{
			return;
		}
		int gridIndex = msg.read.Int32();
		int num = msg.read.Int32();
		global::WeaponRackSlot weaponAtIndex = this.GetWeaponAtIndex(gridIndex);
		if (weaponAtIndex == null)
		{
			return;
		}
		if (!weaponAtIndex.CanBeReloadedAtWeaponRack())
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(weaponAtIndex.InventoryIndex);
		if (slot == null)
		{
			return;
		}
		global::BaseEntity heldEntity = slot.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
		if (component == null)
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(num);
		if (itemDefinition == null)
		{
			return;
		}
		if (Interface.CallHook("OnRackedWeaponLoad", slot, itemDefinition, player, this) != null)
		{
			return;
		}
		if (itemDefinition == global::SnowballGun.SnowballInventoryItem)
		{
			itemDefinition = global::SnowballGun.SnowballAmmoItem;
			if (!(itemDefinition != null))
			{
				return;
			}
			num = itemDefinition.itemid;
		}
		if (itemDefinition == null)
		{
			return;
		}
		global::ItemModProjectile component2 = itemDefinition.GetComponent<global::ItemModProjectile>();
		if (component2 == null || !component2.IsAmmo(component.primaryMagazine.definition.ammoTypes))
		{
			return;
		}
		if (num != component.primaryMagazine.ammoType.itemid && component.primaryMagazine.contents > 0)
		{
			player.GiveItem(global::ItemManager.CreateByItemID(component.primaryMagazine.ammoType.itemid, component.primaryMagazine.contents, 0UL), global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			component.SetAmmoCount(0);
		}
		component.primaryMagazine.ammoType = itemDefinition;
		component.TryReloadMagazine(player.inventory, -1);
		this.SetSlotAmmoDetails(weaponAtIndex, slot);
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.Player("PlayAmmoSound", player), itemDefinition.itemid, 0);
		Interface.CallHook("OnRackedWeaponLoaded", slot, itemDefinition, player, this);
	}

	// Token: 0x04001D7E RID: 7550
	[Header("Text")]
	public Translate.Phrase textLoadAmmos;

	// Token: 0x04001D7F RID: 7551
	public global::WeaponRack.RackType Type;

	// Token: 0x04001D80 RID: 7552
	public float GridCellSize = 0.15f;

	// Token: 0x04001D81 RID: 7553
	public bool SetGridCellSizeFromCollision = true;

	// Token: 0x04001D82 RID: 7554
	public int Capacity = 30;

	// Token: 0x04001D83 RID: 7555
	public bool UseColliders;

	// Token: 0x04001D84 RID: 7556
	public int GridCellCountX = 10;

	// Token: 0x04001D85 RID: 7557
	public int GridCellCountY = 10;

	// Token: 0x04001D86 RID: 7558
	public BoxCollider Collision;

	// Token: 0x04001D87 RID: 7559
	public Transform Anchor;

	// Token: 0x04001D88 RID: 7560
	public Transform SmallPegPrefab;

	// Token: 0x04001D89 RID: 7561
	public Transform LargePegPrefab;

	// Token: 0x04001D8A RID: 7562
	[Header("Lights")]
	public global::GameObjectRef LightPrefab;

	// Token: 0x04001D8B RID: 7563
	public Transform[] LightPoints;

	// Token: 0x04001D8C RID: 7564
	public global::WeaponRackSlot[] gridSlots;

	// Token: 0x04001D8D RID: 7565
	private global::WeaponRackSlot[] gridCellSlotReferences;

	// Token: 0x04001D8E RID: 7566
	public int ForceItemRotation = -1;

	// Token: 0x04001D8F RID: 7567
	public bool CreatePegs = true;

	// Token: 0x04001D90 RID: 7568
	[Header("Custom Rack")]
	public global::WeaponRack.SpecialRackType CustomRackType;

	// Token: 0x04001D91 RID: 7569
	public Transform CustomCenter;

	// Token: 0x04001D92 RID: 7570
	private static HashSet<int> usedSlots = new HashSet<int>();

	// Token: 0x02000313 RID: 787
	[Serializable]
	public enum RackType
	{
		// Token: 0x04001D94 RID: 7572
		Board,
		// Token: 0x04001D95 RID: 7573
		Stand
	}

	// Token: 0x02000314 RID: 788
	public enum SpecialRackType
	{
		// Token: 0x04001D97 RID: 7575
		None,
		// Token: 0x04001D98 RID: 7576
		WesternDLC
	}
}
