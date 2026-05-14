using System;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000813 RID: 2067
public class ElectricOven : global::BaseOven
{
	// Token: 0x06004846 RID: 18502 RVA: 0x001AA090 File Offset: 0x001A8290
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnIOEnt();
		}
	}

	// Token: 0x06004847 RID: 18503 RVA: 0x001AA0A8 File Offset: 0x001A82A8
	public void SpawnIOEnt()
	{
		if (this.IoEntity.isValid && this.IoEntityAnchor != null)
		{
			global::IOEntity ioentity = global::GameManager.server.CreateEntity(this.IoEntity.resourcePath, this.IoEntityAnchor.position, this.IoEntityAnchor.rotation, true) as global::IOEntity;
			ioentity.SetParent(this, true, false);
			this.spawnedIo.Set(ioentity);
			ioentity.Spawn();
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x06004848 RID: 18504 RVA: 0x001AA120 File Offset: 0x001A8320
	public override bool CanRunWithNoFuel
	{
		get
		{
			return this.spawnedIo.IsValid(true) && this.spawnedIo.Get(true).IsPowered();
		}
	}

	// Token: 0x06004849 RID: 18505 RVA: 0x001AA144 File Offset: 0x001A8344
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.simpleUID == null)
		{
			info.msg.simpleUID = Pool.Get<SimpleUID>();
		}
		info.msg.simpleUID.uid = this.spawnedIo.uid;
	}

	// Token: 0x0600484A RID: 18506 RVA: 0x001AA190 File Offset: 0x001A8390
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.simpleUID != null)
		{
			this.spawnedIo.uid = info.msg.simpleUID.uid;
		}
	}

	// Token: 0x0600484B RID: 18507 RVA: 0x001AA1C4 File Offset: 0x001A83C4
	public override void OvenFull()
	{
		base.Invoke(new Action(this.PauseCooking), 0f);
	}

	// Token: 0x0600484C RID: 18508 RVA: 0x001AA1E0 File Offset: 0x001A83E0
	private void PauseCooking()
	{
		base.UpdateAttachmentTemperature();
		if (base.inventory != null)
		{
			base.inventory.temperature = 15f;
			foreach (global::Item item in base.inventory.itemList)
			{
				if (item.HasFlag(global::Item.Flag.OnFire))
				{
					item.SetFlag(global::Item.Flag.OnFire, false);
					item.MarkDirty();
				}
				if (item.HasFlag(global::Item.Flag.Cooking))
				{
					item.SetFlag(global::Item.Flag.Cooking, false);
					item.MarkDirty();
				}
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
	}

	// Token: 0x0600484D RID: 18509 RVA: 0x001AA290 File Offset: 0x001A8490
	public override void OnItemAddedOrRemoved(global::Item item, bool bAdded)
	{
		base.OnItemAddedOrRemoved(item, bAdded);
		if (item == null)
		{
			return;
		}
		if (!bAdded && base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		}
	}

	// Token: 0x0600484E RID: 18510 RVA: 0x001AA2BC File Offset: 0x001A84BC
	protected override bool CanPickupOven()
	{
		return this.children.Count == 1;
	}

	// Token: 0x040034BE RID: 13502
	public global::GameObjectRef IoEntity;

	// Token: 0x040034BF RID: 13503
	public Transform IoEntityAnchor;

	// Token: 0x040034C0 RID: 13504
	public global::EntityRef<global::IOEntity> spawnedIo;
}
