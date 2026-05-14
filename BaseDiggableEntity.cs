using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x020000B0 RID: 176
public class BaseDiggableEntity : global::BaseCombatEntity
{
	// Token: 0x060010DB RID: 4315 RVA: 0x0005BDF4 File Offset: 0x00059FF4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseDiggableEntity.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x0005BE34 File Offset: 0x0005A034
	public override void ServerInit()
	{
		base.ServerInit();
		this.digsRemaining = this.RequiredDigCount;
		this._maxHealth = (float)this.RequiredDigCount;
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x0005BE58 File Offset: 0x0005A058
	public override void Hurt(global::HitInfo info)
	{
		if (info.InitiatorPlayer == null)
		{
			return;
		}
		if (this.RequiresShovel)
		{
			if (info.Weapon == null)
			{
				return;
			}
			if (!(info.Weapon is global::Shovel))
			{
				return;
			}
		}
		if (!info.damageTypes.IsMeleeType())
		{
			return;
		}
		this.Dig(info.InitiatorPlayer);
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x0005BEB4 File Offset: 0x0005A0B4
	public virtual void Dig(global::BasePlayer player)
	{
		if (Interface.CallHook("OnPlayerDig", player, this) != null)
		{
			return;
		}
		if (this.digsRemaining == this.RequiredDigCount)
		{
			this.OnFirstDig(player);
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_OnDig"), this.RequiredDigCount - this.digsRemaining, this.RequiredDigCount);
		this.digsRemaining--;
		base.health = (float)this.digsRemaining;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.OnSingleDig(player);
		if (this.digsRemaining <= 0)
		{
			this.OnFullyDug(player);
			if (this.DestroyOnDug)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0005BF54 File Offset: 0x0005A154
	public virtual void OnFirstDig(global::BasePlayer player)
	{
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x0005BF58 File Offset: 0x0005A158
	public virtual void OnSingleDig(global::BasePlayer player)
	{
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x0005BF5C File Offset: 0x0005A15C
	public virtual void OnFullyDug(global::BasePlayer player)
	{
		this.SpawnLootListItem(player);
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x0005BF68 File Offset: 0x0005A168
	public global::BaseEntity SpawnLootListItem(global::BasePlayer player)
	{
		global::DiggableEntityLoot.ItemEntry? item = this.GetItem(base.transform.position);
		if (item == null || item == null)
		{
			return null;
		}
		global::Item item2 = global::ItemManager.Create(item.Value.Item, UnityEngine.Random.Range(item.Value.Min, item.Value.Max + 1), item.Value.Skin, true);
		global::DiggableEntityLoot.ItemEntry value = item.Value;
		if (value.Owner != null)
		{
			value = item.Value;
			global::ItemOwnershipShare value2 = value.Owner.Value;
			item2.AddItemOwnership(value2.username, value2.reason, value2.amount);
		}
		item2.AddItemOwnership(player, global::ItemOwnershipPhrases.MetalDetector);
		value = item.Value;
		if (value.Condition != null)
		{
			global::Item item3 = item2;
			value = item.Value;
			item3.condition = value.Condition.Value;
		}
		global::DroppedItem droppedItem = null;
		if (item2 != null)
		{
			if (item2.hasCondition)
			{
				value = item.Value;
				if (value.Condition == null)
				{
					item2.condition = UnityEngine.Random.Range(item2.info.condition.foundCondition.fractionMin, item2.info.condition.foundCondition.fractionMax) * item2.info.condition.max;
				}
			}
			droppedItem = (item2.Drop(base.transform.position + this.DropOffset, this.DropVelocity, default(Quaternion)) as global::DroppedItem);
			if (droppedItem != null)
			{
				droppedItem.NeverCombine = true;
				droppedItem.SetAngularVelocity(new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)) * 720f);
			}
			value = item.Value;
			if (value.UID != null)
			{
				global::BuriedItems instance = global::BuriedItems.Instance;
				value = item.Value;
				instance.UnregisterItem(value.UID.Value);
			}
		}
		return droppedItem;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x0005C184 File Offset: 0x0005A384
	private global::DiggableEntityLoot.ItemEntry? GetItem(Vector3 digWorldPos)
	{
		if (this.LootLists == null)
		{
			return null;
		}
		List<global::DiggableEntityLoot.ItemEntry> list = Pool.Get<List<global::DiggableEntityLoot.ItemEntry>>();
		list.Clear();
		foreach (global::DiggableEntityLoot diggableEntityLoot in this.LootLists)
		{
			if (diggableEntityLoot.VerifyLootListForWorldPosition(digWorldPos))
			{
				list.AddRange(diggableEntityLoot.GetItems());
			}
		}
		if (global::BuriedItems.Instance)
		{
			global::BuriedItems.Instance.AddItems(list, digWorldPos);
		}
		global::DiggableEntityLoot.ItemEntry? result = null;
		if (list.Count != 0)
		{
			int num = list.Sum((global::DiggableEntityLoot.ItemEntry x) => x.Weight);
			int num2 = UnityEngine.Random.Range(0, num);
			for (int i = 0; i < list.Count; i++)
			{
				result = new global::DiggableEntityLoot.ItemEntry?(list[i]);
				if (result != null)
				{
					num -= result.Value.Weight;
					if (num2 >= num)
					{
						break;
					}
				}
			}
		}
		Pool.FreeUnmanaged<global::DiggableEntityLoot.ItemEntry>(ref list);
		return result;
	}

	// Token: 0x0400047A RID: 1146
	public bool RequiresShovel;

	// Token: 0x0400047B RID: 1147
	public Vector3 DropOffset;

	// Token: 0x0400047C RID: 1148
	public Vector3 DropVelocity;

	// Token: 0x0400047D RID: 1149
	public int RequiredDigCount = 3;

	// Token: 0x0400047E RID: 1150
	public bool DestroyOnDug = true;

	// Token: 0x0400047F RID: 1151
	[Header("Loot")]
	public List<global::DiggableEntityLoot> LootLists = new List<global::DiggableEntityLoot>();

	// Token: 0x04000480 RID: 1152
	public int digsRemaining;
}
