using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000285 RID: 645
public class Recycler : global::StorageContainer
{
	// Token: 0x06002A03 RID: 10755 RVA: 0x00109700 File Offset: 0x00107900
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Recycler.OnRpcMessage", 0))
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

	// Token: 0x06002A04 RID: 10756 RVA: 0x001098B4 File Offset: 0x00107AB4
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06002A05 RID: 10757 RVA: 0x001098BC File Offset: 0x00107ABC
	private bool CanBeRecycled(global::Item item)
	{
		object obj = Interface.CallHook("CanBeRecycled", item, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return item != null && item.info.Blueprint != null;
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x001098FC File Offset: 0x00107AFC
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.RecyclerItemFilter));
		this.UpdateInSafeZone();
	}

	// Token: 0x06002A07 RID: 10759 RVA: 0x00109934 File Offset: 0x00107B34
	public bool RecyclerItemFilter(global::Item item, int targetSlot)
	{
		int num = Mathf.CeilToInt((float)base.inventory.capacity * 0.5f);
		if (targetSlot == -1)
		{
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (!base.inventory.SlotTaken(item, i))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return targetSlot >= num || this.CanBeRecycled(item);
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x00109990 File Offset: 0x00107B90
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void SVSwitch(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (flag == base.IsOn())
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		if (Interface.CallHook("OnRecyclerToggle", this, msg.player) != null)
		{
			return;
		}
		if (!flag && this.onlyOneUser && msg.player.inventory.loot.entitySource != this)
		{
			return;
		}
		if (flag && !this.HasRecyclable())
		{
			return;
		}
		if (flag)
		{
			foreach (global::Item item in base.inventory.itemList)
			{
				item.CollectedForCrafting(msg.player);
			}
			this.StartRecycling();
			return;
		}
		this.StopRecycling();
	}

	// Token: 0x06002A09 RID: 10761 RVA: 0x00109A6C File Offset: 0x00107C6C
	public bool MoveItemToOutput(global::Item newItem)
	{
		int num = -1;
		for (int i = 6; i < 12; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot == null)
			{
				num = i;
				break;
			}
			if (slot.CanStack(newItem))
			{
				if (slot.amount + newItem.amount <= slot.MaxStackable())
				{
					num = i;
					break;
				}
				int num2 = Mathf.Min(slot.MaxStackable() - slot.amount, newItem.amount);
				newItem.UseItem(num2);
				slot.amount += num2;
				slot.MarkDirty();
				newItem.MarkDirty();
			}
			if (newItem.amount <= 0)
			{
				return true;
			}
		}
		if (num != -1 && newItem.MoveToContainer(base.inventory, num, true, false, null, true))
		{
			return true;
		}
		newItem.Drop(base.transform.position + new Vector3(0f, 2f, 0f), this.GetInheritedDropVelocity() + base.transform.forward * 2f, default(Quaternion));
		return false;
	}

	// Token: 0x06002A0A RID: 10762 RVA: 0x00109B78 File Offset: 0x00107D78
	public bool HasRecyclable()
	{
		for (int i = 0; i < 6; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				object obj = Interface.CallHook("CanRecycle", this, slot);
				if (obj is bool)
				{
					return (bool)obj;
				}
				if (slot.info.Blueprint != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002A0B RID: 10763 RVA: 0x00109BD4 File Offset: 0x00107DD4
	public void RecycleThink()
	{
		bool flag = false;
		float num = this.IsSafezoneRecycler() ? this.safezoneRecycleEfficiency : this.radtownRecycleEfficiency;
		for (int i = 0; i < 6; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (this.CanBeRecycled(slot))
			{
				if (Interface.CallHook("OnItemRecycle", slot, this) != null)
				{
					if (!this.HasRecyclable())
					{
						this.StopRecycling();
						return;
					}
					return;
				}
				else
				{
					if (slot.hasCondition)
					{
						num = Mathf.Clamp01(num * Mathf.Clamp(slot.conditionNormalized * slot.maxConditionNormalized, 0.1f, 1f));
					}
					int num2 = 1;
					if (slot.amount > 1)
					{
						num2 = Mathf.CeilToInt(Mathf.Min((float)slot.amount, (float)slot.MaxStackable() * 0.1f));
					}
					object obj = Interface.CallHook("OnItemRecycleAmount", slot, num2, this);
					if (obj is int)
					{
						num2 = (int)obj;
					}
					if (slot.info.Blueprint.scrapFromRecycle > 0)
					{
						float num3 = (float)(slot.info.Blueprint.scrapFromRecycle * num2);
						if (slot.MaxStackable() == 1 && slot.hasCondition)
						{
							num3 *= slot.conditionNormalized;
						}
						float num4 = num / 0.5f;
						num3 *= num4;
						int num5 = Mathf.FloorToInt(num3);
						float num6 = num3 - (float)num5;
						this.scrapRemainder += num6;
						if (this.scrapRemainder >= 1f)
						{
							int num7 = Mathf.FloorToInt(this.scrapRemainder);
							this.scrapRemainder -= (float)num7;
							num5 += num7;
						}
						if (num5 >= 1)
						{
							global::Item item = global::ItemManager.CreateByName("scrap", num5, 0UL);
							if (base.LastLootedByPlayer != null)
							{
								item.SetItemOwnership(base.LastLootedByPlayer, global::ItemOwnershipPhrases.Recycler);
							}
							Facepunch.Rust.Analytics.Azure.OnRecyclerItemProduced(item.info.shortname, item.amount, this, slot);
							this.MoveItemToOutput(item);
						}
					}
					if (!string.IsNullOrEmpty(slot.info.Blueprint.RecycleStat))
					{
						List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
						global::Vis.Entities<global::BasePlayer>(base.transform.position, 3f, list, 131072, QueryTriggerInteraction.Collide);
						foreach (global::BasePlayer basePlayer in list)
						{
							if (basePlayer.IsAlive() && !basePlayer.IsSleeping() && basePlayer.inventory.loot.entitySource == this)
							{
								basePlayer.stats.Add(slot.info.Blueprint.RecycleStat, num2, (global::Stats)5);
								basePlayer.stats.Save(false);
							}
						}
						Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
					}
					Facepunch.Rust.Analytics.Azure.OnItemRecycled(slot.info.shortname, num2, this);
					slot.UseItem(num2);
					using (List<global::ItemAmount>.Enumerator enumerator2 = slot.info.Blueprint.GetIngredients().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							global::ItemAmount itemAmount = enumerator2.Current;
							if (!(itemAmount.itemDef.shortname == "scrap"))
							{
								float num8 = itemAmount.amount / (float)slot.info.Blueprint.amountToCreate * num * (float)num2;
								int num9 = Mathf.FloorToInt(num8);
								float num10 = num8 - (float)num9;
								if (num10 > 1E-45f && UnityEngine.Random.Range(0f, 1f) <= num10)
								{
									num9++;
								}
								if (num9 > 0)
								{
									int num11 = Mathf.CeilToInt((float)num9 / (float)itemAmount.itemDef.stackable);
									for (int j = 0; j < num11; j++)
									{
										if (itemAmount.itemDef.IsAllowed(EraRestriction.Recycle))
										{
											int num12 = (num9 > itemAmount.itemDef.stackable) ? itemAmount.itemDef.stackable : num9;
											global::Item item2 = global::ItemManager.Create(itemAmount.itemDef, num12, 0UL, true);
											if (base.LastLootedByPlayer != null)
											{
												item2.SetItemOwnership(base.LastLootedByPlayer, global::ItemOwnershipPhrases.Recycler);
											}
											Facepunch.Rust.Analytics.Azure.OnRecyclerItemProduced(item2.info.shortname, item2.amount, this, slot);
											if (!this.MoveItemToOutput(item2))
											{
												flag = true;
											}
											num9 -= num12;
											if (num9 <= 0)
											{
												break;
											}
										}
									}
								}
							}
						}
						break;
					}
				}
			}
		}
		if (flag || !this.HasRecyclable())
		{
			this.StopRecycling();
			return;
		}
	}

	// Token: 0x06002A0C RID: 10764 RVA: 0x0010A070 File Offset: 0x00108270
	public float GetRecycleThinkDuration()
	{
		if (this.IsSafezoneRecycler())
		{
			return 8f;
		}
		return 5f;
	}

	// Token: 0x06002A0D RID: 10765 RVA: 0x0010A088 File Offset: 0x00108288
	public void StartRecycling()
	{
		if (base.IsOn())
		{
			return;
		}
		base.InvokeRepeating(new Action(this.RecycleThink), this.GetRecycleThinkDuration(), this.GetRecycleThinkDuration());
		global::Effect.server.Run(this.startSound.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002A0E RID: 10766 RVA: 0x0010A0F0 File Offset: 0x001082F0
	public void StopRecycling()
	{
		base.CancelInvoke(new Action(this.RecycleThink));
		if (!base.IsOn())
		{
			return;
		}
		global::Effect.server.Run(this.stopSound.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002A0F RID: 10767 RVA: 0x0010A14C File Offset: 0x0010834C
	public void UpdateInSafeZone()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(base.isServer);
		if (activeGameMode != null && !activeGameMode.safeZone)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
			return;
		}
		bool b = false;
		List<global::TriggerBase> list = Facepunch.Pool.Get<List<global::TriggerBase>>();
		global::GamePhysics.OverlapSphere<global::TriggerBase>(base.transform.position, 1f, list, 262144, QueryTriggerInteraction.Collide);
		foreach (global::TriggerBase triggerBase in list)
		{
			if (triggerBase != null && triggerBase.GetComponent<global::TriggerSafeZone>())
			{
				b = true;
				break;
			}
		}
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, b, false, true);
		}
		Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref list);
	}

	// Token: 0x06002A10 RID: 10768 RVA: 0x0010A220 File Offset: 0x00108420
	public bool IsSafezoneRecycler()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved9);
	}

	// Token: 0x06002A11 RID: 10769 RVA: 0x0010A230 File Offset: 0x00108430
	public void PlayAnim()
	{
	}

	// Token: 0x06002A12 RID: 10770 RVA: 0x0010A234 File Offset: 0x00108434
	public void StopAnim()
	{
	}

	// Token: 0x06002A13 RID: 10771 RVA: 0x0010A238 File Offset: 0x00108438
	private void ToggleAnim(bool toggle)
	{
	}

	// Token: 0x04001706 RID: 5894
	private static readonly int Param_On = Animator.StringToHash("on");

	// Token: 0x04001707 RID: 5895
	public Animator Animator;

	// Token: 0x04001708 RID: 5896
	[Tooltip("Depreciated")]
	public float recycleEfficiency = 0.6f;

	// Token: 0x04001709 RID: 5897
	public float safezoneRecycleEfficiency = 0.4f;

	// Token: 0x0400170A RID: 5898
	public float radtownRecycleEfficiency = 0.6f;

	// Token: 0x0400170B RID: 5899
	public global::SoundDefinition grindingLoopDef;

	// Token: 0x0400170C RID: 5900
	public global::SoundDefinition grindingLoopDef_Slow;

	// Token: 0x0400170D RID: 5901
	public global::GameObjectRef startSound;

	// Token: 0x0400170E RID: 5902
	public global::GameObjectRef stopSound;

	// Token: 0x0400170F RID: 5903
	public const global::BaseEntity.Flags SafeZone = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001710 RID: 5904
	public float scrapRemainder;
}
