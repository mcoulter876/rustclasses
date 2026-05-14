using System;
using ConVar;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x020008B7 RID: 2231
public class SupplyDrop : global::LootContainer
{
	// Token: 0x06004B7F RID: 19327 RVA: 0x001B8AF8 File Offset: 0x001B6CF8
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		}
		this.isLootable = false;
		base.Invoke(new Action(this.MakeLootable), 300f);
		base.InvokeRepeating(new Action(this.CheckNightLight), 0f, 30f);
	}

	// Token: 0x06004B80 RID: 19328 RVA: 0x001B8B5C File Offset: 0x001B6D5C
	public void RemoveParachute()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
	}

	// Token: 0x06004B81 RID: 19329 RVA: 0x001B8B6C File Offset: 0x001B6D6C
	public void MakeLootable()
	{
		this.isLootable = true;
	}

	// Token: 0x06004B82 RID: 19330 RVA: 0x001B8B78 File Offset: 0x001B6D78
	private void OnCollisionEnter(Collision collision)
	{
		bool flag = (1 << collision.collider.gameObject.layer & 1084293393) > 0;
		if ((1 << collision.collider.gameObject.layer & 134217728) > 0 && collision.GetEntity() is global::Tugboat)
		{
			flag = true;
		}
		if (flag)
		{
			this.RemoveParachute();
			this.MakeLootable();
		}
		Interface.CallHook("OnSupplyDropLanded", this);
	}

	// Token: 0x06004B83 RID: 19331 RVA: 0x001B8BF0 File Offset: 0x001B6DF0
	public void CheckNightLight()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, ConVar.Env.time > 20f || ConVar.Env.time < 7f, false, true);
	}

	// Token: 0x06004B84 RID: 19332 RVA: 0x001B8C1C File Offset: 0x001B6E1C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (this.ParachuteRoot != null)
		{
			this.ParachuteRoot.SetActive(next.HasFlag(global::BaseEntity.Flags.Reserved2));
		}
	}

	// Token: 0x0400380D RID: 14349
	public const global::BaseEntity.Flags FlagNightLight = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400380E RID: 14350
	private const global::BaseEntity.Flags ShowParachute = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400380F RID: 14351
	public GameObject ParachuteRoot;
}
