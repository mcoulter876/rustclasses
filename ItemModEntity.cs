using System;
using UnityEngine;

// Token: 0x02000C3D RID: 3133
public class ItemModEntity : global::ItemMod
{
	// Token: 0x06005BAA RID: 23466 RVA: 0x00207698 File Offset: 0x00205898
	public override void OnChanged(global::Item item)
	{
		global::HeldEntity heldEntity = item.GetHeldEntity() as global::HeldEntity;
		if (heldEntity != null)
		{
			heldEntity.OnItemChanged(item);
		}
		base.OnChanged(item);
	}

	// Token: 0x06005BAB RID: 23467 RVA: 0x002076C8 File Offset: 0x002058C8
	public override void OnItemCreated(global::Item item)
	{
		if (item.GetHeldEntity() == null && !this.playerOnlyEntity)
		{
			this.CreateEntity(item);
		}
	}

	// Token: 0x06005BAC RID: 23468 RVA: 0x002076E8 File Offset: 0x002058E8
	private void CreateEntity(global::Item item)
	{
		if (this.destroyEntityWhenBroken && item.isBroken)
		{
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityPrefab.resourcePath, default(Vector3), default(Quaternion), true);
		if (baseEntity == null)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				"Couldn't create item entity ",
				item.info.displayName.english,
				" (",
				this.entityPrefab.resourcePath,
				")"
			}));
			return;
		}
		baseEntity.skinID = item.skin;
		baseEntity.limitNetworking = true;
		baseEntity.Spawn();
		item.SetHeldEntity(baseEntity);
	}

	// Token: 0x06005BAD RID: 23469 RVA: 0x002077A4 File Offset: 0x002059A4
	public override void OnRemove(global::Item item)
	{
		global::BaseEntity heldEntity = item.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		heldEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		item.SetHeldEntity(null);
	}

	// Token: 0x06005BAE RID: 23470 RVA: 0x002077D0 File Offset: 0x002059D0
	private bool ParentToParent(global::Item item, global::BaseEntity ourEntity)
	{
		global::Item parentItem = item.parentItem;
		if (parentItem == null)
		{
			return false;
		}
		if (parentItem.IsBackpack())
		{
			return false;
		}
		global::BaseEntity baseEntity = parentItem.GetWorldEntity();
		if (baseEntity == null)
		{
			baseEntity = item.parentItem.GetHeldEntity();
		}
		ourEntity.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		ourEntity.limitNetworking = false;
		ourEntity.SetParent(baseEntity, this.defaultBone, false, false);
		return true;
	}

	// Token: 0x06005BAF RID: 23471 RVA: 0x00207834 File Offset: 0x00205A34
	private bool ParentToPlayer(global::Item item, global::BaseEntity ourEntity)
	{
		global::HeldEntity heldEntity = ourEntity as global::HeldEntity;
		if (heldEntity == null)
		{
			return false;
		}
		global::ItemContainer rootContainer = item.GetRootContainer();
		global::BasePlayer basePlayer = (rootContainer != null) ? rootContainer.GetOwnerPlayer() : null;
		if (basePlayer)
		{
			heldEntity.SetOwnerPlayer(basePlayer);
			return true;
		}
		heldEntity.ClearOwnerPlayer();
		return true;
	}

	// Token: 0x06005BB0 RID: 23472 RVA: 0x00207880 File Offset: 0x00205A80
	public override void OnParentChanged(global::Item item)
	{
		global::BaseEntity baseEntity = item.GetHeldEntity();
		if (this.playerOnlyEntity)
		{
			global::BasePlayer ownerPlayer = item.GetOwnerPlayer();
			if (ownerPlayer == null && baseEntity != null)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				baseEntity = null;
				item.SetHeldEntity(null);
			}
			else if (ownerPlayer != null && baseEntity == null)
			{
				this.CreateEntity(item);
				baseEntity = item.GetHeldEntity();
			}
		}
		if (baseEntity == null)
		{
			return;
		}
		if (this.ParentToParent(item, baseEntity))
		{
			return;
		}
		if (this.ParentToPlayer(item, baseEntity))
		{
			return;
		}
		baseEntity.SetParent(null, false, false);
		baseEntity.limitNetworking = true;
		baseEntity.SetFlag(global::BaseEntity.Flags.Disabled, true, false, true);
	}

	// Token: 0x06005BB1 RID: 23473 RVA: 0x00207924 File Offset: 0x00205B24
	public override void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
		global::BaseEntity heldEntity = item.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::HeldEntity heldEntity2 = heldEntity as global::HeldEntity;
		if (heldEntity2 == null)
		{
			return;
		}
		heldEntity2.CollectedForCrafting(item, crafter);
	}

	// Token: 0x06005BB2 RID: 23474 RVA: 0x0020795C File Offset: 0x00205B5C
	public override void ReturnedFromCancelledCraft(global::Item item, global::BasePlayer crafter)
	{
		global::BaseEntity heldEntity = item.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::HeldEntity heldEntity2 = heldEntity as global::HeldEntity;
		if (heldEntity2 == null)
		{
			return;
		}
		heldEntity2.ReturnedFromCancelledCraft(item, crafter);
	}

	// Token: 0x040049C3 RID: 18883
	public global::GameObjectRef entityPrefab = new global::GameObjectRef();

	// Token: 0x040049C4 RID: 18884
	public string defaultBone;

	// Token: 0x040049C5 RID: 18885
	public bool playerOnlyEntity;

	// Token: 0x040049C6 RID: 18886
	public bool destroyEntityWhenBroken;
}
