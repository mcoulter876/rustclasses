using System;
using System.Collections.Generic;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200022C RID: 556
public class LiquidVessel : global::HeldEntity
{
	// Token: 0x060024C4 RID: 9412 RVA: 0x000E4B70 File Offset: 0x000E2D70
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("LiquidVessel.OnRpcMessage", 0))
		{
			if (rpc == 4034725537U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoEmpty ");
				}
				using (TimeWarning.New("DoEmpty", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4034725537U, "DoEmpty", this, player))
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
							this.DoEmpty(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoEmpty", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060024C5 RID: 9413 RVA: 0x000E4D1C File Offset: 0x000E2F1C
	public bool CanDrink()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return false;
		}
		if (!ownerPlayer.metabolism.CanConsume())
		{
			return false;
		}
		global::Item item = this.GetItem();
		return item != null && item.contents != null && item.contents.itemList != null && item.contents.itemList.Count != 0;
	}

	// Token: 0x060024C6 RID: 9414 RVA: 0x000E4D84 File Offset: 0x000E2F84
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void DoEmpty(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			return;
		}
		if (item.contents == null)
		{
			return;
		}
		if (!msg.player.metabolism.CanConsume())
		{
			return;
		}
		using (List<global::Item>.Enumerator enumerator = item.contents.itemList.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				enumerator.Current.UseItem(50);
			}
		}
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x000E4E14 File Offset: 0x000E3014
	public void AddLiquid(global::ItemDefinition liquidType, int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		global::Item item = this.GetItem();
		global::Item item2 = item.contents.GetSlot(0);
		global::ItemModContainer component = item.info.GetComponent<global::ItemModContainer>();
		if (item2 == null)
		{
			global::Item item3 = global::ItemManager.Create(liquidType, amount, 0UL, true);
			if (item3 != null)
			{
				item3.MoveToContainer(item.contents, -1, true, false, null, true);
				return;
			}
		}
		else
		{
			int num = Mathf.Clamp(item2.amount + amount, 0, component.maxStackSize);
			global::ItemDefinition itemDefinition = global::WaterResource.Merge(item2.info, liquidType);
			if (itemDefinition != item2.info)
			{
				item2.Remove(0f);
				item2 = global::ItemManager.Create(itemDefinition, num, 0UL, true);
				item2.MoveToContainer(item.contents, -1, true, false, null, true);
			}
			else
			{
				item2.amount = num;
			}
			item2.MarkDirty();
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x000E4EE0 File Offset: 0x000E30E0
	public bool CanFillHere(Vector3 pos)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		return ownerPlayer && (double)ownerPlayer.WaterFactor() > 0.05;
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x000E4F14 File Offset: 0x000E3114
	public int AmountHeld()
	{
		global::Item slot = this.GetItem().contents.GetSlot(0);
		if (slot == null)
		{
			return 0;
		}
		return slot.amount;
	}

	// Token: 0x060024CA RID: 9418 RVA: 0x000E4F40 File Offset: 0x000E3140
	public float HeldFraction()
	{
		return (float)this.AmountHeld() / (float)this.MaxHoldable();
	}

	// Token: 0x060024CB RID: 9419 RVA: 0x000E4F54 File Offset: 0x000E3154
	public bool IsFull()
	{
		return this.HeldFraction() >= 1f;
	}

	// Token: 0x060024CC RID: 9420 RVA: 0x000E4F68 File Offset: 0x000E3168
	public int MaxHoldable()
	{
		return this.GetItem().info.GetComponent<global::ItemModContainer>().maxStackSize;
	}
}
