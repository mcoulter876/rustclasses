using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001A3 RID: 419
public class CollectibleEntity : global::BaseEntity, IPrefabPreProcess
{
	// Token: 0x06001DE0 RID: 7648 RVA: 0x000B960C File Offset: 0x000B780C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CollectibleEntity.OnRpcMessage", 0))
		{
			if (rpc == 2778075470U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Pickup ");
				}
				using (TimeWarning.New("Pickup", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2778075470U, "Pickup", this, player, 3f, false))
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
							this.Pickup(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Pickup", true);
					}
				}
				return true;
			}
			if (rpc == 3528769075U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PickupEat ");
				}
				using (TimeWarning.New("PickupEat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3528769075U, "PickupEat", this, player, 3f, false))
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
							this.PickupEat(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in PickupEat", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x000B9928 File Offset: 0x000B7B28
	public bool IsFood(bool checkConsumeMod = false)
	{
		for (int i = 0; i < this.itemList.Length; i++)
		{
			if (this.itemList[i].itemDef.category == global::ItemCategory.Food && (!checkConsumeMod || this.itemList[i].itemDef.GetComponent<global::ItemModConsume>() != null))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000B9980 File Offset: 0x000B7B80
	public void DoPickup(global::BasePlayer reciever, bool eat = false)
	{
		if (this.itemList == null)
		{
			return;
		}
		if (Interface.CallHook("OnCollectiblePickup", this, reciever, eat) != null)
		{
			return;
		}
		float num = (reciever.modifiers != null) ? reciever.modifiers.GetValue(global::Modifier.ModifierType.Collectible_DoubleYield, 0f) : 0f;
		bool flag = num != 0f && UnityEngine.Random.value < num;
		foreach (global::ItemAmount itemAmount in this.itemList)
		{
			if (!(reciever != null) || !reciever.IsInTutorial || !itemAmount.ignoreInTutorial)
			{
				global::Item item = global::ItemManager.Create(itemAmount.itemDef, flag ? ((int)itemAmount.amount * 2) : ((int)itemAmount.amount), 0UL, true);
				if (item != null)
				{
					item.SetItemOwnership(reciever, global::ItemOwnershipPhrases.GatheredPhrase);
					if (eat && item.info.category == global::ItemCategory.Food && reciever != null)
					{
						global::ItemModConsume component = item.info.GetComponent<global::ItemModConsume>();
						if (component != null)
						{
							component.DoAction(item, reciever);
							goto IL_17D;
						}
					}
					if (reciever)
					{
						Facepunch.Rust.Analytics.Azure.OnGatherItem(item.info.shortname, item.amount, this, reciever, null);
						Interface.CallHook("OnCollectiblePickedup", this, reciever, item);
						reciever.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
					}
					else
					{
						item.Drop(base.transform.position + Vector3.up * 0.5f, Vector3.up, default(Quaternion));
					}
				}
			}
			IL_17D:;
		}
		this.itemList = null;
		if (this.pickupEffect.isValid)
		{
			global::Effect.server.Run(this.pickupEffect.resourcePath, base.transform.position, base.transform.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		global::RandomItemDispenser randomItemDispenser = global::PrefabAttribute.server.Find<global::RandomItemDispenser>(this.prefabID);
		if (randomItemDispenser != null)
		{
			randomItemDispenser.DistributeItems(reciever, base.transform.position);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000B9B8C File Offset: 0x000B7D8C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void Pickup(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		this.DoPickup(msg.player, false);
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000B9BAC File Offset: 0x000B7DAC
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void PickupEat(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		this.DoPickup(msg.player, true);
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x000B9BCC File Offset: 0x000B7DCC
	public bool HasItem(global::ItemDefinition def)
	{
		global::ItemAmount[] array = this.itemList;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].itemDef == def)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000B9C04 File Offset: 0x000B7E04
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x000B9C08 File Offset: 0x000B7E08
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (serverside)
		{
			preProcess.RemoveComponent(base.GetComponent<Collider>());
		}
	}

	// Token: 0x04000E6D RID: 3693
	public static readonly Translate.Phrase EatTitle = new Translate.Phrase("eat", "Eat");

	// Token: 0x04000E6E RID: 3694
	public Translate.Phrase itemName;

	// Token: 0x04000E6F RID: 3695
	public global::ItemAmount[] itemList;

	// Token: 0x04000E70 RID: 3696
	public global::GameObjectRef pickupEffect;

	// Token: 0x04000E71 RID: 3697
	public float xpScale = 1f;
}
