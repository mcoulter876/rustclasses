using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000C1C RID: 3100
public abstract class ItemModAssociatedEntity<T> : global::ItemMod where T : global::BaseEntity
{
	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x06005B34 RID: 23348 RVA: 0x002056A0 File Offset: 0x002038A0
	protected virtual bool AllowNullParenting
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x06005B35 RID: 23349 RVA: 0x002056A4 File Offset: 0x002038A4
	protected virtual bool AllowHeldEntityParenting
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x06005B36 RID: 23350 RVA: 0x002056A8 File Offset: 0x002038A8
	protected virtual bool ShouldAutoCreateEntity
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x06005B37 RID: 23351 RVA: 0x002056AC File Offset: 0x002038AC
	protected virtual bool OwnedByParentPlayer
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06005B38 RID: 23352 RVA: 0x002056B0 File Offset: 0x002038B0
	public override void OnItemCreated(global::Item item)
	{
		base.OnItemCreated(item);
		if (this.ShouldAutoCreateEntity)
		{
			this.CreateAssociatedEntity(item);
		}
	}

	// Token: 0x06005B39 RID: 23353 RVA: 0x002056CC File Offset: 0x002038CC
	public T CreateAssociatedEntity(global::Item item)
	{
		if (item.instanceData != null)
		{
			return default(T);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityPrefab.resourcePath, Vector3.zero, default(Quaternion), true);
		T component = baseEntity.GetComponent<T>();
		this.OnAssociatedItemCreated(component);
		baseEntity.Spawn();
		item.instanceData = new ProtoBuf.Item.InstanceData();
		item.instanceData.ShouldPool = false;
		item.instanceData.subEntity = baseEntity.net.ID;
		item.MarkDirty();
		return component;
	}

	// Token: 0x06005B3A RID: 23354 RVA: 0x00205758 File Offset: 0x00203958
	protected virtual void OnAssociatedItemCreated(T ent)
	{
	}

	// Token: 0x06005B3B RID: 23355 RVA: 0x0020575C File Offset: 0x0020395C
	public override void OnRemove(global::Item item)
	{
		base.OnRemove(item);
		T associatedEntity = global::ItemModAssociatedEntity<T>.GetAssociatedEntity(item, true);
		if (associatedEntity)
		{
			associatedEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06005B3C RID: 23356 RVA: 0x00205794 File Offset: 0x00203994
	public override void OnMovedToWorld(global::Item item)
	{
		this.UpdateParent(item);
		base.OnMovedToWorld(item);
	}

	// Token: 0x06005B3D RID: 23357 RVA: 0x002057A4 File Offset: 0x002039A4
	public override void OnRemovedFromWorld(global::Item item)
	{
		this.UpdateParent(item);
		base.OnRemovedFromWorld(item);
	}

	// Token: 0x06005B3E RID: 23358 RVA: 0x002057B4 File Offset: 0x002039B4
	public void UpdateParent(global::Item item)
	{
		T associatedEntity = global::ItemModAssociatedEntity<T>.GetAssociatedEntity(item, true);
		if (associatedEntity == null)
		{
			return;
		}
		global::BaseEntity entityForParenting = this.GetEntityForParenting(item);
		if (entityForParenting == null)
		{
			if (this.AllowNullParenting)
			{
				associatedEntity.SetParent(null, false, true);
			}
			if (this.OwnedByParentPlayer)
			{
				associatedEntity.OwnerID = 0UL;
			}
			return;
		}
		if (!entityForParenting.isServer)
		{
			return;
		}
		if (!entityForParenting.IsFullySpawned())
		{
			return;
		}
		associatedEntity.SetParent(entityForParenting, false, true);
		if (this.OwnedByParentPlayer)
		{
			global::BasePlayer basePlayer = entityForParenting as global::BasePlayer;
			if (basePlayer != null)
			{
				associatedEntity.OwnerID = basePlayer.userID;
			}
		}
	}

	// Token: 0x06005B3F RID: 23359 RVA: 0x00205860 File Offset: 0x00203A60
	public override void OnParentChanged(global::Item item)
	{
		base.OnParentChanged(item);
		this.UpdateParent(item);
	}

	// Token: 0x06005B40 RID: 23360 RVA: 0x00205870 File Offset: 0x00203A70
	public global::BaseEntity GetEntityForParenting(global::Item item = null)
	{
		if (item == null)
		{
			return null;
		}
		global::Item item2 = item;
		global::Item parentItem = item.parentItem;
		if (parentItem != null && parentItem.IsBackpack())
		{
			item2 = item.parentItem;
		}
		global::BasePlayer ownerPlayer = item2.GetOwnerPlayer();
		if (ownerPlayer)
		{
			return ownerPlayer;
		}
		global::BaseEntity baseEntity = (item2.parent == null) ? null : item2.parent.entityOwner;
		if (baseEntity != null)
		{
			return baseEntity;
		}
		global::BaseEntity worldEntity = item2.GetWorldEntity();
		if (worldEntity)
		{
			return worldEntity;
		}
		if (this.AllowHeldEntityParenting && item.parentItem != null && item.parentItem.GetHeldEntity() != null)
		{
			return item.parentItem.GetHeldEntity();
		}
		return null;
	}

	// Token: 0x06005B41 RID: 23361 RVA: 0x00205918 File Offset: 0x00203B18
	public static bool GetAssociatedEntity(global::Item item, out T result, bool isServer = true)
	{
		result = global::ItemModAssociatedEntity<T>.GetAssociatedEntity(item, isServer);
		return result != null;
	}

	// Token: 0x06005B42 RID: 23362 RVA: 0x00205938 File Offset: 0x00203B38
	public static T GetAssociatedEntity(global::Item item, bool isServer = true)
	{
		if (((item != null) ? item.instanceData : null) == null)
		{
			return default(T);
		}
		global::BaseNetworkable baseNetworkable = null;
		if (isServer)
		{
			baseNetworkable = global::BaseNetworkable.serverEntities.Find(item.instanceData.subEntity);
		}
		if (baseNetworkable)
		{
			return baseNetworkable.GetComponent<T>();
		}
		return default(T);
	}

	// Token: 0x0400495D RID: 18781
	public global::GameObjectRef entityPrefab;
}
