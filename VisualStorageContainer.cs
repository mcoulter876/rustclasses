using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x020008C1 RID: 2241
public class VisualStorageContainer : global::LootContainer
{
	// Token: 0x06004BA8 RID: 19368 RVA: 0x001B9880 File Offset: 0x001B7A80
	public override void ServerInit()
	{
		base.ServerInit();
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x001B9888 File Offset: 0x001B7A88
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
	}

	// Token: 0x06004BAA RID: 19370 RVA: 0x001B9894 File Offset: 0x001B7A94
	public override void PopulateLoot()
	{
		base.PopulateLoot();
		for (int i = 0; i < this.inventorySlots; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				global::DroppedItem component = slot.Drop(this.displayNodes[i].transform.position + new Vector3(0f, 0.25f, 0f), Vector3.zero, this.displayNodes[i].transform.rotation).GetComponent<global::DroppedItem>();
				if (component)
				{
					base.ReceiveCollisionMessages(false);
					base.CancelInvoke(new Action(component.IdleDestroy));
					Rigidbody componentInChildren = component.GetComponentInChildren<Rigidbody>();
					if (componentInChildren)
					{
						componentInChildren.constraints = (RigidbodyConstraints)10;
					}
				}
			}
		}
	}

	// Token: 0x06004BAB RID: 19371 RVA: 0x001B9958 File Offset: 0x001B7B58
	public void ClearRigidBodies()
	{
		if (this.displayModels == null)
		{
			return;
		}
		foreach (global::VisualStorageContainer.DisplayModel displayModel in this.displayModels)
		{
			if (displayModel != null)
			{
				UnityEngine.Object.Destroy(displayModel.displayModel.GetComponentInChildren<Rigidbody>());
			}
		}
	}

	// Token: 0x06004BAC RID: 19372 RVA: 0x001B999C File Offset: 0x001B7B9C
	public void SetItemsVisible(bool vis)
	{
		if (this.displayModels == null)
		{
			return;
		}
		foreach (global::VisualStorageContainer.DisplayModel displayModel in this.displayModels)
		{
			if (displayModel != null)
			{
				LODGroup componentInChildren = displayModel.displayModel.GetComponentInChildren<LODGroup>();
				if (componentInChildren)
				{
					componentInChildren.localReferencePoint = (vis ? Vector3.zero : new Vector3(10000f, 10000f, 10000f));
				}
				else
				{
					Debug.Log("VisualStorageContainer item missing LODGroup" + displayModel.displayModel.gameObject.name);
				}
			}
		}
	}

	// Token: 0x06004BAD RID: 19373 RVA: 0x001B9A28 File Offset: 0x001B7C28
	public void ItemUpdateComplete()
	{
		this.ClearRigidBodies();
		this.SetItemsVisible(true);
	}

	// Token: 0x06004BAE RID: 19374 RVA: 0x001B9A38 File Offset: 0x001B7C38
	public void UpdateVisibleItems(ProtoBuf.ItemContainer msg)
	{
		for (int i = 0; i < this.displayModels.Length; i++)
		{
			global::VisualStorageContainer.DisplayModel displayModel = this.displayModels[i];
			if (displayModel != null)
			{
				UnityEngine.Object.Destroy(displayModel.displayModel);
				this.displayModels[i] = null;
			}
		}
		if (msg == null)
		{
			return;
		}
		foreach (ProtoBuf.Item item in msg.contents)
		{
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(item.itemid);
			GameObject gameObject;
			if (itemDefinition.GetWorldModel(item.amount) != null && itemDefinition.GetWorldModel(item.amount).isValid)
			{
				gameObject = itemDefinition.GetWorldModel(item.amount).Instantiate(null);
			}
			else
			{
				gameObject = UnityEngine.Object.Instantiate<GameObject>(this.defaultDisplayModel);
			}
			if (gameObject)
			{
				gameObject.transform.SetPositionAndRotation(this.displayNodes[item.slot].transform.position + new Vector3(0f, 0.25f, 0f), this.displayNodes[item.slot].transform.rotation);
				Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
				rigidbody.mass = 1f;
				rigidbody.drag = 0.1f;
				rigidbody.angularDrag = 0.1f;
				rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
				rigidbody.constraints = (RigidbodyConstraints)10;
				this.displayModels[item.slot].displayModel = gameObject;
				this.displayModels[item.slot].slot = item.slot;
				this.displayModels[item.slot].def = itemDefinition;
				gameObject.SetActive(true);
			}
		}
		this.SetItemsVisible(false);
		base.CancelInvoke(new Action(this.ItemUpdateComplete));
		base.Invoke(new Action(this.ItemUpdateComplete), 1f);
	}

	// Token: 0x04003851 RID: 14417
	public global::VisualStorageContainerNode[] displayNodes;

	// Token: 0x04003852 RID: 14418
	public global::VisualStorageContainer.DisplayModel[] displayModels;

	// Token: 0x04003853 RID: 14419
	public Transform nodeParent;

	// Token: 0x04003854 RID: 14420
	public GameObject defaultDisplayModel;

	// Token: 0x020008C2 RID: 2242
	[Serializable]
	public class DisplayModel
	{
		// Token: 0x04003855 RID: 14421
		public GameObject displayModel;

		// Token: 0x04003856 RID: 14422
		public global::ItemDefinition def;

		// Token: 0x04003857 RID: 14423
		public int slot;
	}
}
