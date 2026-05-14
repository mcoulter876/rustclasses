using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000274 RID: 628
public class PlayerLoot : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x06002917 RID: 10519 RVA: 0x00104040 File Offset: 0x00102240
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerLoot.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002918 RID: 10520 RVA: 0x00104080 File Offset: 0x00102280
	public bool IsLooting()
	{
		return this.containers.Count > 0;
	}

	// Token: 0x06002919 RID: 10521 RVA: 0x00104090 File Offset: 0x00102290
	public float GetRadsInPlayerLoot()
	{
		float num = 0f;
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			num += itemContainer.GetRadioactiveMaterialInContainer();
		}
		return num;
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x001040EC File Offset: 0x001022EC
	public void Clear()
	{
		if (!this.IsLooting())
		{
			return;
		}
		Interface.CallHook("OnPlayerLootEnd", this);
		base.baseEntity.HasClosedLoot();
		this.MarkDirty();
		if (this.entitySource)
		{
			this.entitySource.SendMessage("PlayerStoppedLooting", base.baseEntity, SendMessageOptions.DontRequireReceiver);
		}
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			if (itemContainer != null)
			{
				itemContainer.onDirty -= this.MarkDirty;
			}
		}
		this.ClearContainers();
		this.entitySource = null;
		this.itemSource = null;
	}

	// Token: 0x0600291B RID: 10523 RVA: 0x001041AC File Offset: 0x001023AC
	public global::ItemContainer FindContainer(ItemContainerId id)
	{
		this.Check();
		if (!this.IsLooting())
		{
			return null;
		}
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			global::ItemContainer itemContainer2 = itemContainer.FindContainer(id);
			if (itemContainer2 != null)
			{
				return itemContainer2;
			}
		}
		return null;
	}

	// Token: 0x0600291C RID: 10524 RVA: 0x00104218 File Offset: 0x00102418
	public global::Item FindItem(ItemId id)
	{
		this.Check();
		if (!this.IsLooting())
		{
			return null;
		}
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			global::Item item = itemContainer.FindItemByUID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x0600291D RID: 10525 RVA: 0x0010428C File Offset: 0x0010248C
	public void Check()
	{
		if (!this.IsLooting())
		{
			return;
		}
		if (!base.baseEntity.isServer)
		{
			return;
		}
		if (this.entitySource == null)
		{
			base.baseEntity.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.LootableDoesntExist, false, Array.Empty<string>());
			this.Clear();
			return;
		}
		if (!this.entitySource.CanBeLooted(base.baseEntity) || this.entitySource.IsTransferring())
		{
			this.Clear();
			return;
		}
		if (this.PositionChecks)
		{
			float num = this.entitySource.Distance(base.baseEntity.eyes.position);
			if (num > 3f)
			{
				global::LootDistanceOverride component = this.entitySource.GetComponent<global::LootDistanceOverride>();
				if (component == null || num > component.amount)
				{
					this.Clear();
					return;
				}
			}
		}
	}

	// Token: 0x0600291E RID: 10526 RVA: 0x00104354 File Offset: 0x00102554
	public void MarkDirty()
	{
		if (!this.isInvokingSendUpdate)
		{
			this.isInvokingSendUpdate = true;
			base.Invoke(new Action(this.SendUpdate), 0.1f);
		}
	}

	// Token: 0x0600291F RID: 10527 RVA: 0x0010437C File Offset: 0x0010257C
	public void SendImmediate()
	{
		if (this.isInvokingSendUpdate)
		{
			this.isInvokingSendUpdate = false;
			base.CancelInvoke(new Action(this.SendUpdate));
		}
		this.SendUpdate();
	}

	// Token: 0x06002920 RID: 10528 RVA: 0x001043A8 File Offset: 0x001025A8
	private void SendUpdate()
	{
		this.isInvokingSendUpdate = false;
		if (!base.baseEntity.IsValid())
		{
			return;
		}
		if (Interface.CallHook("OnLootNetworkUpdate", this) != null)
		{
			return;
		}
		using (PlayerUpdateLoot playerUpdateLoot = Pool.Get<PlayerUpdateLoot>())
		{
			if (this.entitySource && this.entitySource.net != null)
			{
				playerUpdateLoot.entityID = this.entitySource.net.ID;
			}
			if (this.itemSource != null)
			{
				playerUpdateLoot.itemID = this.itemSource.uid;
			}
			if (this.containers.Count > 0)
			{
				playerUpdateLoot.containers = Pool.Get<List<ProtoBuf.ItemContainer>>();
				foreach (global::ItemContainer itemContainer in this.containers)
				{
					playerUpdateLoot.containers.Add(itemContainer.Save(true));
				}
			}
			base.baseEntity.ClientRPC(global::RpcTarget.Player("UpdateLoot", base.baseEntity), playerUpdateLoot);
		}
	}

	// Token: 0x06002921 RID: 10529 RVA: 0x001044C8 File Offset: 0x001026C8
	public bool StartLootingEntity(global::BaseEntity targetEntity, bool doPositionChecks = true)
	{
		this.Clear();
		if (!targetEntity)
		{
			return false;
		}
		if (!targetEntity.OnStartBeingLooted(base.baseEntity))
		{
			return false;
		}
		Assert.IsTrue(targetEntity.isServer, "Assure is server");
		this.PositionChecks = doPositionChecks;
		this.entitySource = targetEntity;
		this.itemSource = null;
		Interface.CallHook("OnLootEntity", this.GetComponent<global::BasePlayer>(), targetEntity);
		this.MarkDirty();
		global::ILootableEntity lootableEntity = targetEntity as global::ILootableEntity;
		if (lootableEntity != null)
		{
			lootableEntity.LastLootedBy = base.baseEntity.userID;
			lootableEntity.LastLootedByPlayer = base.baseEntity;
		}
		return true;
	}

	// Token: 0x06002922 RID: 10530 RVA: 0x00104560 File Offset: 0x00102760
	public void AddContainer(global::ItemContainer container)
	{
		if (container == null)
		{
			return;
		}
		this.containers.Add(container);
		container.onDirty += this.MarkDirty;
		if (container.entityOwner != null)
		{
			base.baseEntity.ProcessMissionEvent(global::BaseMission.MissionEventType.OPEN_STORAGE, new global::BaseMission.MissionEventPayload
			{
				UintIdentifier = container.entityOwner.prefabID,
				NetworkIdentifier = container.entityOwner.net.ID,
				WorldPosition = container.entityOwner.transform.position
			}, 0f);
		}
	}

	// Token: 0x06002923 RID: 10531 RVA: 0x001045F8 File Offset: 0x001027F8
	public void RemoveContainer(global::ItemContainer container)
	{
		if (container == null)
		{
			return;
		}
		container.onDirty -= this.MarkDirty;
		this.containers.Remove(container);
	}

	// Token: 0x06002924 RID: 10532 RVA: 0x00104620 File Offset: 0x00102820
	public bool RemoveContainerAt(int index)
	{
		if (index < 0 || index >= this.containers.Count)
		{
			return false;
		}
		if (this.containers[index] != null)
		{
			this.containers[index].onDirty -= this.MarkDirty;
		}
		this.containers.RemoveAt(index);
		return true;
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x0010467C File Offset: 0x0010287C
	public void StartLootingItem(global::Item item)
	{
		this.Clear();
		if (item == null)
		{
			return;
		}
		if (item.contents == null)
		{
			return;
		}
		this.PositionChecks = true;
		this.containers.Add(item.contents);
		item.contents.onDirty += this.MarkDirty;
		this.itemSource = item;
		this.entitySource = item.GetWorldEntity();
		Interface.CallHook("OnLootItem", this.GetComponent<global::BasePlayer>(), item);
		this.MarkDirty();
	}

	// Token: 0x06002926 RID: 10534 RVA: 0x001046F8 File Offset: 0x001028F8
	private void ClearContainers()
	{
		this.containers.Clear();
	}

	// Token: 0x04001674 RID: 5748
	public global::BaseEntity entitySource;

	// Token: 0x04001675 RID: 5749
	public global::Item itemSource;

	// Token: 0x04001676 RID: 5750
	public List<global::ItemContainer> containers = new List<global::ItemContainer>();

	// Token: 0x04001677 RID: 5751
	public bool PositionChecks = true;

	// Token: 0x04001678 RID: 5752
	private bool isInvokingSendUpdate;
}
