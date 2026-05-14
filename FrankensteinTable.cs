using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001E9 RID: 489
public class FrankensteinTable : global::StorageContainer
{
	// Token: 0x06002192 RID: 8594 RVA: 0x000D00F0 File Offset: 0x000CE2F0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FrankensteinTable.OnRpcMessage", 0))
		{
			if (rpc == 629197370U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CreateFrankenstein ");
				}
				using (TimeWarning.New("CreateFrankenstein", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(629197370U, "CreateFrankenstein", this, player, 3f, false))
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
							this.CreateFrankenstein(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in CreateFrankenstein", true);
					}
				}
				return true;
			}
			if (rpc == 4797457U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestSleepFrankenstein ");
				}
				using (TimeWarning.New("RequestSleepFrankenstein", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4797457U, "RequestSleepFrankenstein", this, player, 3f, false))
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
							this.RequestSleepFrankenstein(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RequestSleepFrankenstein", true);
					}
				}
				return true;
			}
			if (rpc == 3804893505U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestWakeFrankenstein ");
				}
				using (TimeWarning.New("RequestWakeFrankenstein", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3804893505U, "RequestWakeFrankenstein", this, player, 3f, false))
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
							this.RequestWakeFrankenstein(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RequestWakeFrankenstein", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002193 RID: 8595 RVA: 0x000D0574 File Offset: 0x000CE774
	public bool IsHeadItem(global::ItemDefinition itemDef)
	{
		return this.HeadItems.Contains(itemDef);
	}

	// Token: 0x06002194 RID: 8596 RVA: 0x000D0584 File Offset: 0x000CE784
	public bool IsTorsoItem(global::ItemDefinition itemDef)
	{
		return this.TorsoItems.Contains(itemDef);
	}

	// Token: 0x06002195 RID: 8597 RVA: 0x000D0594 File Offset: 0x000CE794
	public bool IsLegsItem(global::ItemDefinition itemDef)
	{
		return this.LegItems.Contains(itemDef);
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x000D05A4 File Offset: 0x000CE7A4
	public bool HasValidItems(global::ItemContainer container)
	{
		return this.GetValidItems(container) != null;
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x000D05B0 File Offset: 0x000CE7B0
	public List<global::ItemDefinition> GetValidItems(global::ItemContainer container)
	{
		if (container == null)
		{
			return null;
		}
		if (container.itemList == null)
		{
			return null;
		}
		if (container.itemList.Count == 0)
		{
			return null;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		List<global::ItemDefinition> list = new List<global::ItemDefinition>();
		for (int i = 0; i < container.capacity; i++)
		{
			global::Item slot = container.GetSlot(i);
			if (slot != null)
			{
				this.CheckItem(slot.info, list, this.HeadItems, ref flag);
				this.CheckItem(slot.info, list, this.TorsoItems, ref flag2);
				this.CheckItem(slot.info, list, this.LegItems, ref flag3);
				if (flag && flag2 && flag3)
				{
					return list;
				}
			}
		}
		return null;
	}

	// Token: 0x06002198 RID: 8600 RVA: 0x000D0658 File Offset: 0x000CE858
	public bool HasAllValidItems(List<global::ItemDefinition> items)
	{
		if (items == null)
		{
			return false;
		}
		if (items.Count < 3)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (global::ItemDefinition itemDefinition in items)
		{
			if (itemDefinition == null)
			{
				return false;
			}
			this.CheckItem(itemDefinition, null, this.HeadItems, ref flag);
			this.CheckItem(itemDefinition, null, this.TorsoItems, ref flag2);
			this.CheckItem(itemDefinition, null, this.LegItems, ref flag3);
		}
		return flag && flag2 && flag3;
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x000D0700 File Offset: 0x000CE900
	private void CheckItem(global::ItemDefinition item, List<global::ItemDefinition> itemList, List<global::ItemDefinition> validItems, ref bool set)
	{
		if (set)
		{
			return;
		}
		if (validItems.Contains(item))
		{
			set = true;
			if (itemList != null)
			{
				itemList.Add(item);
			}
		}
	}

	// Token: 0x0600219A RID: 8602 RVA: 0x000D0720 File Offset: 0x000CE920
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
	}

	// Token: 0x0600219B RID: 8603 RVA: 0x000D0774 File Offset: 0x000CE974
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x000D0784 File Offset: 0x000CE984
	private bool CanAcceptItem(global::Item item, int targetSlot)
	{
		return item != null && ((this.HeadItems != null && this.IsHeadItem(item.info)) || (this.TorsoItems != null && this.IsTorsoItem(item.info)) || (this.LegItems != null && this.IsLegsItem(item.info)));
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x000D07E0 File Offset: 0x000CE9E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void CreateFrankenstein(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x0600219E RID: 8606 RVA: 0x000D07E4 File Offset: 0x000CE9E4
	private bool CanStartCreating(global::BasePlayer player)
	{
		return !this.waking && !(player == null) && !(player.PetEntity != null) && this.HasValidItems(base.inventory);
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x000D081C File Offset: 0x000CEA1C
	private bool IsInventoryEmpty()
	{
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			if (base.inventory.GetSlot(i) != null)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x000D0850 File Offset: 0x000CEA50
	private void ConsumeInventory()
	{
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				slot.UseItem(slot.amount);
			}
		}
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x000D0898 File Offset: 0x000CEA98
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RequestWakeFrankenstein(global::BaseEntity.RPCMessage msg)
	{
		this.WakeFrankenstein(msg.player);
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x000D08A8 File Offset: 0x000CEAA8
	private void WakeFrankenstein(global::BasePlayer owner)
	{
		if (owner == null)
		{
			return;
		}
		if (!this.CanStartCreating(owner))
		{
			return;
		}
		if (Interface.CallHook("OnFrankensteinPetWake", this, owner) != null)
		{
			return;
		}
		this.waking = true;
		base.inventory.SetLocked(true, false);
		base.SendNetworkUpdateImmediate();
		base.StartCoroutine(this.DelayWakeFrankenstein(owner));
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_WakeFrankenstein"));
	}

	// Token: 0x060021A3 RID: 8611 RVA: 0x000D0914 File Offset: 0x000CEB14
	private IEnumerator DelayWakeFrankenstein(global::BasePlayer owner)
	{
		yield return new WaitForSeconds(1.5f);
		yield return new WaitForSeconds(this.TableDownDuration);
		if (owner != null && owner.PetEntity != null)
		{
			base.inventory.SetLocked(false, false);
			base.SendNetworkUpdateImmediate();
			this.waking = false;
			yield break;
		}
		this.ItemsToUse = this.GetValidItems(base.inventory);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.FrankensteinPrefab.resourcePath, this.SpawnLocation.position, this.SpawnLocation.rotation, false);
		baseEntity.enableSaving = false;
		baseEntity.gameObject.AwakeFromInstantiate();
		baseEntity.Spawn();
		this.EquipFrankenstein(baseEntity as global::FrankensteinPet);
		this.ConsumeInventory();
		base.inventory.SetLocked(false, false);
		base.SendNetworkUpdateImmediate();
		base.StartCoroutine(this.WaitForFrankensteinBrainInit(baseEntity as global::BasePet, owner));
		this.waking = false;
		yield return null;
		yield break;
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x000D092C File Offset: 0x000CEB2C
	private void EquipFrankenstein(global::FrankensteinPet frank)
	{
		if (this.ItemsToUse == null)
		{
			return;
		}
		if (frank == null)
		{
			return;
		}
		if (frank.inventory == null)
		{
			return;
		}
		foreach (global::ItemDefinition template in this.ItemsToUse)
		{
			frank.inventory.GiveItem(global::ItemManager.Create(template, 1, 0UL, true), frank.inventory.containerWear, global::GiveItemOptions.None);
		}
		if (this.WeaponItem != null)
		{
			base.StartCoroutine(frank.DelayEquipWeapon(this.WeaponItem, 1.5f));
		}
		this.ItemsToUse.Clear();
	}

	// Token: 0x060021A5 RID: 8613 RVA: 0x000D09F0 File Offset: 0x000CEBF0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RequestSleepFrankenstein(global::BaseEntity.RPCMessage msg)
	{
		this.SleepFrankenstein(msg.player);
	}

	// Token: 0x060021A6 RID: 8614 RVA: 0x000D0A00 File Offset: 0x000CEC00
	private void SleepFrankenstein(global::BasePlayer owner)
	{
		if (!this.IsInventoryEmpty())
		{
			return;
		}
		if (owner == null)
		{
			return;
		}
		if (owner.PetEntity == null)
		{
			return;
		}
		global::FrankensteinPet frankensteinPet = owner.PetEntity as global::FrankensteinPet;
		if (frankensteinPet == null)
		{
			return;
		}
		if (Vector3.Distance(base.transform.position, frankensteinPet.transform.position) >= 5f)
		{
			return;
		}
		if (Interface.CallHook("OnFrankensteinPetSleep", frankensteinPet, this, owner) != null)
		{
			return;
		}
		this.ReturnFrankensteinItems(frankensteinPet);
		global::ItemManager.DoRemoves(false);
		base.SendNetworkUpdateImmediate();
		frankensteinPet.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060021A7 RID: 8615 RVA: 0x000D0A94 File Offset: 0x000CEC94
	private void ReturnFrankensteinItems(global::FrankensteinPet frank)
	{
		if (frank == null)
		{
			return;
		}
		if (frank.inventory == null)
		{
			return;
		}
		if (frank.inventory.containerWear == null)
		{
			return;
		}
		for (int i = 0; i < frank.inventory.containerWear.capacity; i++)
		{
			global::Item slot = frank.inventory.containerWear.GetSlot(i);
			if (slot != null)
			{
				slot.MoveToContainer(base.inventory, -1, true, false, null, true);
			}
		}
	}

	// Token: 0x060021A8 RID: 8616 RVA: 0x000D0B0C File Offset: 0x000CED0C
	private IEnumerator WaitForFrankensteinBrainInit(global::BasePet frankenstein, global::BasePlayer player)
	{
		yield return new WaitForEndOfFrame();
		frankenstein.ApplyPetStatModifiers();
		frankenstein.Brain.SetOwningPlayer(player);
		frankenstein.CreateMapMarker();
		player.SendClientPetLink();
		yield break;
	}

	// Token: 0x060021A9 RID: 8617 RVA: 0x000D0B24 File Offset: 0x000CED24
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			return;
		}
		info.msg.FrankensteinTable = Facepunch.Pool.Get<ProtoBuf.FrankensteinTable>();
		info.msg.FrankensteinTable.itemIds = new List<int>();
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				info.msg.FrankensteinTable.itemIds.Add(slot.info.itemid);
			}
		}
	}

	// Token: 0x060021AA RID: 8618 RVA: 0x000D0BAC File Offset: 0x000CEDAC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x040010F3 RID: 4339
	public global::GameObjectRef FrankensteinPrefab;

	// Token: 0x040010F4 RID: 4340
	public Transform SpawnLocation;

	// Token: 0x040010F5 RID: 4341
	public global::ItemDefinition WeaponItem;

	// Token: 0x040010F6 RID: 4342
	public List<global::ItemDefinition> HeadItems;

	// Token: 0x040010F7 RID: 4343
	public List<global::ItemDefinition> TorsoItems;

	// Token: 0x040010F8 RID: 4344
	public List<global::ItemDefinition> LegItems;

	// Token: 0x040010F9 RID: 4345
	[HideInInspector]
	public List<global::ItemDefinition> ItemsToUse;

	// Token: 0x040010FA RID: 4346
	public global::FrankensteinTableVisuals TableVisuals;

	// Token: 0x040010FB RID: 4347
	[Header("Timings")]
	public float TableDownDuration = 0.9f;

	// Token: 0x040010FC RID: 4348
	private bool waking;
}
