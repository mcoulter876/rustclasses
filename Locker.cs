using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200022E RID: 558
public class Locker : global::StorageContainer
{
	// Token: 0x060024E0 RID: 9440 RVA: 0x000E58D0 File Offset: 0x000E3AD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Locker.OnRpcMessage", 0))
		{
			if (rpc == 1799659668U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Equip ");
				}
				using (TimeWarning.New("RPC_Equip", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1799659668U, "RPC_Equip", this, player, 3f))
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
							this.RPC_Equip(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Equip", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x000E5A84 File Offset: 0x000E3C84
	public bool IsEquipping()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x000E5A94 File Offset: 0x000E3C94
	public global::Locker.RowType GetRowType(int slot)
	{
		if (slot == -1)
		{
			return global::Locker.RowType.Clothing;
		}
		if (slot % 14 >= 8)
		{
			return global::Locker.RowType.Belt;
		}
		return global::Locker.RowType.Clothing;
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x000E5AA8 File Offset: 0x000E3CA8
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x000E5AC0 File Offset: 0x000E3CC0
	public void ClearEquipping()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x000E5AD0 File Offset: 0x000E3CD0
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		object obj = Interface.CallHook("CanLockerAcceptItem", this, item, targetSlot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (!base.ItemFilter(item, targetSlot))
		{
			return false;
		}
		bool flag = item.IsBackpack();
		bool flag2 = this.IsBackpackSlot(targetSlot);
		return flag == flag2 && (!this.isTransferringIndustrialItem || this.GetRowType(targetSlot) != global::Locker.RowType.Belt || item.info.category != global::ItemCategory.Attire) && (item.info.category == global::ItemCategory.Attire || this.GetRowType(targetSlot) == global::Locker.RowType.Belt);
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x000E5B5C File Offset: 0x000E3D5C
	public bool IsBackpackSlot(int slot)
	{
		return (slot - 7) % 14 == 0;
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x000E5B68 File Offset: 0x000E3D68
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Equip(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (num < 0 || num >= 3)
		{
			return;
		}
		if (Interface.CallHook("OnLockerSwap", this, num, msg.player) != null)
		{
			return;
		}
		if (this.IsEquipping())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player.IsDead())
		{
			return;
		}
		global::BaseLock @lock = base.GetLock();
		if (@lock != null && !@lock.OnTryToOpen(player))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return;
		}
		int startSlot = num * 14;
		if (global::Locker.SwapPlayerInventoryWithContainer(player, base.inventory, startSlot, this.GetDropPosition(), this.GetDropVelocity(), true, null))
		{
			global::Effect.server.Run(this.equipSound.resourcePath, player, global::StringPool.Get("spine3"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
			base.Invoke(new Action(this.ClearEquipping), 1.5f);
		}
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x000E5C5C File Offset: 0x000E3E5C
	public static bool SwapPlayerInventoryWithContainer(global::BasePlayer player, global::ItemContainer inventory, int startSlot, Vector3 dropPosition, Vector3 dropVelocity, bool doBelt, Func<global::Item, bool> filterItems = null)
	{
		bool result = false;
		for (int i = 0; i < global::Locker.clothingBuffer.Length; i++)
		{
			global::Item slot = player.inventory.containerWear.GetSlot(i);
			if (slot != null && (filterItems == null || filterItems(slot)))
			{
				slot.RemoveFromContainer();
				global::Locker.clothingBuffer[i] = slot;
			}
		}
		for (int j = 0; j < 8; j++)
		{
			int num = startSlot + j;
			global::Item slot2 = inventory.GetSlot(num);
			global::Item item = global::Locker.clothingBuffer[j];
			if (slot2 != null)
			{
				result = true;
				if (slot2.info.category != global::ItemCategory.Attire || !slot2.MoveToContainer(player.inventory.containerWear, j, true, false, null, true))
				{
					slot2.Drop(dropPosition, dropVelocity, default(Quaternion));
				}
			}
			if (item != null)
			{
				result = true;
				if (!item.MoveToContainer(inventory, num, true, false, null, true) && !item.MoveToContainer(player.inventory.containerWear, j, true, false, null, true))
				{
					item.Drop(dropPosition, dropVelocity, default(Quaternion));
				}
			}
			global::Locker.clothingBuffer[j] = null;
		}
		if (doBelt)
		{
			for (int k = 0; k < 6; k++)
			{
				int num2 = startSlot + k + 8;
				int iTargetPos = k;
				global::Item slot3 = inventory.GetSlot(num2);
				global::Item slot4 = player.inventory.containerBelt.GetSlot(k);
				if (slot4 != null)
				{
					slot4.RemoveFromContainer();
				}
				if (slot3 != null)
				{
					result = true;
					if (!slot3.MoveToContainer(player.inventory.containerBelt, iTargetPos, true, false, null, true))
					{
						slot3.Drop(dropPosition, dropVelocity, default(Quaternion));
					}
				}
				if (slot4 != null)
				{
					result = true;
					if (!slot4.MoveToContainer(inventory, num2, true, false, null, true))
					{
						slot4.Drop(dropPosition, dropVelocity, default(Quaternion));
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x000E5E1C File Offset: 0x000E401C
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		int i = 0;
		while (i < this.inventorySlots)
		{
			global::Locker.RowType rowType = this.GetRowType(i);
			if (item.info.category == global::ItemCategory.Attire)
			{
				if (rowType == global::Locker.RowType.Clothing)
				{
					goto IL_23;
				}
			}
			else if (rowType == global::Locker.RowType.Belt)
			{
				goto IL_23;
			}
			IL_41:
			i++;
			continue;
			IL_23:
			if (!base.inventory.SlotTaken(item, i) && (rowType != global::Locker.RowType.Clothing || !this.DoesWearableConflictWithRow(item, i)))
			{
				return i;
			}
			goto IL_41;
		}
		return int.MinValue;
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x000E5E7C File Offset: 0x000E407C
	public bool DoesWearableConflictWithRow(global::Item item, int pos)
	{
		int num = pos / 14 * 14;
		global::ItemModWearable itemModWearable = item.info.ItemModWearable;
		if (itemModWearable == null)
		{
			return false;
		}
		bool flag = item.IsBackpack();
		bool flag2 = this.IsBackpackSlot(pos);
		if (flag != flag2)
		{
			return true;
		}
		for (int i = num; i < num + 8; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				global::ItemModWearable itemModWearable2 = slot.info.ItemModWearable;
				if (!(itemModWearable2 == null) && !itemModWearable2.CanExistWith(itemModWearable))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x000E5F00 File Offset: 0x000E4100
	public Vector2i GetIndustrialSlotRange(Vector3 localPosition)
	{
		if (localPosition.x < -0.3f)
		{
			return new Vector2i(28, 41);
		}
		if (localPosition.x > 0.3f)
		{
			return new Vector2i(0, 13);
		}
		return new Vector2i(14, 27);
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x000E5F38 File Offset: 0x000E4138
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x000E5F3C File Offset: 0x000E413C
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (base.HasAttachedStorageAdaptor())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasAttachment, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x04001343 RID: 4931
	public global::GameObjectRef equipSound;

	// Token: 0x04001344 RID: 4932
	public const int maxGearSets = 3;

	// Token: 0x04001345 RID: 4933
	public const int attireSize = 8;

	// Token: 0x04001346 RID: 4934
	public const int beltSize = 6;

	// Token: 0x04001347 RID: 4935
	public const int columnSize = 2;

	// Token: 0x04001348 RID: 4936
	public const int backpackSlotIndex = 7;

	// Token: 0x04001349 RID: 4937
	public const int setSize = 14;

	// Token: 0x0400134A RID: 4938
	private static global::Item[] clothingBuffer = new global::Item[8];

	// Token: 0x0200022F RID: 559
	public enum RowType
	{
		// Token: 0x0400134C RID: 4940
		Clothing,
		// Token: 0x0400134D RID: 4941
		Belt
	}

	// Token: 0x02000230 RID: 560
	public static class LockerFlags
	{
		// Token: 0x0400134E RID: 4942
		public const global::BaseEntity.Flags IsEquipping = global::BaseEntity.Flags.Reserved1;
	}
}
