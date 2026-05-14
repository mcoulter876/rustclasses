using System;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020003F2 RID: 1010
public class FlagTogglePhotoFrame : global::PhotoFrame, global::IFlagNotify
{
	// Token: 0x060036AB RID: 13995 RVA: 0x00159740 File Offset: 0x00157940
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.simpleUID != null)
		{
			this.spawnedIo.uid = info.msg.simpleUID.uid;
		}
	}

	// Token: 0x060036AC RID: 13996 RVA: 0x00159774 File Offset: 0x00157974
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnIOEnt();
		}
	}

	// Token: 0x060036AD RID: 13997 RVA: 0x0015978C File Offset: 0x0015798C
	public void OnFlagToggled(bool state)
	{
		base.SetFlag(this.flagsToToggle, state, false, true);
	}

	// Token: 0x060036AE RID: 13998 RVA: 0x001597A0 File Offset: 0x001579A0
	private void SpawnIOEnt()
	{
		if (this.IoEntity.isValid && this.IoEntityAnchor != null)
		{
			global::IOEntity ioentity = global::GameManager.server.CreateEntity(this.IoEntity.resourcePath, this.IoEntityAnchor.position, this.IoEntityAnchor.rotation, true) as global::IOEntity;
			ioentity.SetParent(this, true, false);
			this.spawnedIo.Set(ioentity);
			ioentity.Spawn();
		}
	}

	// Token: 0x060036AF RID: 13999 RVA: 0x00159818 File Offset: 0x00157A18
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.simpleUID == null)
		{
			info.msg.simpleUID = Pool.Get<SimpleUID>();
		}
		info.msg.simpleUID.uid = this.spawnedIo.uid;
	}

	// Token: 0x04002259 RID: 8793
	public global::GameObjectRef IoEntity;

	// Token: 0x0400225A RID: 8794
	public Transform IoEntityAnchor;

	// Token: 0x0400225B RID: 8795
	[Tooltip("Flags to toggle on the PhotoFrame entity when child IOEntity's flag changes.")]
	public global::BaseEntity.Flags flagsToToggle;

	// Token: 0x0400225C RID: 8796
	private global::EntityRef<global::IOEntity> spawnedIo;
}
