using System;
using System.Runtime.CompilerServices;
using ConVar;
using Network;
using UnityEngine;

// Token: 0x020001FE RID: 510
public class HelicopterFlares : global::StorageContainer
{
	// Token: 0x060022DC RID: 8924 RVA: 0x000D7608 File Offset: 0x000D5808
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HelicopterFlares.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x060022DD RID: 8925 RVA: 0x000D7648 File Offset: 0x000D5848
	// (set) Token: 0x060022DE RID: 8926 RVA: 0x000D7650 File Offset: 0x000D5850
	[global::Sync]
	public bool HasFlares
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_HasFlares;
		}
		[CompilerGenerated]
		private set
		{
			if (this.IsSyncVarEqual<bool>(this.__sync_HasFlares, value))
			{
				return;
			}
			this.__sync_HasFlares = value;
			byte nameID = this.__GetWeaverID("HasFlares");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x060022DF RID: 8927 RVA: 0x000D7694 File Offset: 0x000D5894
	public bool CanFireFlare
	{
		get
		{
			return this.timeSinceFlareFired >= this.timeBetweenFlares && this.HasFlareAmmo();
		}
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000D76B4 File Offset: 0x000D58B4
	public bool HasFlareAmmo()
	{
		if (base.isServer)
		{
			this.HasFlares = base.inventory.HasAny(this.flareItemDef);
			return this.HasFlares;
		}
		return false;
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000D76E0 File Offset: 0x000D58E0
	private void ResetFiringTimes()
	{
		this.timeSinceFlareFired = 9999f;
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000D76F4 File Offset: 0x000D58F4
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return !this.owner.flareEntity.IsOn() && base.CanBeLooted(player);
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x000D7714 File Offset: 0x000D5914
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.HasFlares = this.HasFlareAmmo();
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x000D772C File Offset: 0x000D592C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.HasFlares = this.HasFlareAmmo();
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x000D7744 File Offset: 0x000D5944
	public bool TryFireFlare()
	{
		if (!this.CanFireFlare)
		{
			return false;
		}
		if (this.owner == null)
		{
			return false;
		}
		global::Item item;
		if (!base.inventory.TryTakeOne(this.flareItemDef.itemid, out item))
		{
			return false;
		}
		item.Remove(0f);
		this.timeSinceFlareFired = 0f;
		this.LaunchFlare();
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPCFlareFired"), this.HasFlareAmmo());
		return true;
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x000D77BC File Offset: 0x000D59BC
	public void LaunchFlare()
	{
		global::Effect.server.Run(this.flareFireFX.resourcePath, this.owner.flareEntity, global::StringPool.Get("FlareLaunchPos"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		global::GameManager.server.CreatePrefab(this.serverFlarePrefab.resourcePath, this.leftFlareLaunchPos.position, Quaternion.identity, true).GetComponent<global::HeliPilotFlare>().Init(-this.owner.flareEntity.transform.right * this.flareLaunchVel);
		global::GameManager.server.CreatePrefab(this.serverFlarePrefab.resourcePath, this.rightFlareLaunchPos.position, Quaternion.identity, true).GetComponent<global::HeliPilotFlare>().Init(this.owner.flareEntity.transform.right * this.flareLaunchVel);
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x000D78A4 File Offset: 0x000D5AA4
	public void RefillFlares()
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("flare");
		int amount = itemDefinition.stackable * 2;
		base.inventory.AddItem(itemDefinition, amount, 0UL, global::ItemContainer.LimitStack.All);
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x000D78D8 File Offset: 0x000D5AD8
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: HasFlares for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<bool>(writer, this.__sync_HasFlares);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x000D7930 File Offset: 0x000D5B30
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				bool _sync_HasFlares = this.__sync_HasFlares;
				bool _sync_HasFlares2 = reader.Bool();
				this.__sync_HasFlares = _sync_HasFlares2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x000D7980 File Offset: 0x000D5B80
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "HasFlares")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x000D7998 File Offset: 0x000D5B98
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x000D79A4 File Offset: 0x000D5BA4
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x000D79B0 File Offset: 0x000D5BB0
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		return true;
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x000D79BC File Offset: 0x000D5BBC
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		return true;
	}

	// Token: 0x060022EF RID: 8943 RVA: 0x000D79C8 File Offset: 0x000D5BC8
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_HasFlares = false;
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x000D79D8 File Offset: 0x000D5BD8
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x040011AD RID: 4525
	[Header("Helicopter Flares")]
	[SerializeField]
	private global::ItemDefinition flareItemDef;

	// Token: 0x040011AE RID: 4526
	[SerializeField]
	private float timeBetweenFlares = 30f;

	// Token: 0x040011AF RID: 4527
	[SerializeField]
	private float flareLaunchVel = 10f;

	// Token: 0x040011B0 RID: 4528
	[SerializeField]
	private global::GameObjectRef flareFireFX;

	// Token: 0x040011B1 RID: 4529
	[SerializeField]
	private global::GameObjectRef serverFlarePrefab;

	// Token: 0x040011B2 RID: 4530
	[SerializeField]
	private Transform leftFlareLaunchPos;

	// Token: 0x040011B3 RID: 4531
	[SerializeField]
	private Transform rightFlareLaunchPos;

	// Token: 0x040011B4 RID: 4532
	[HideInInspector]
	public global::ICanFireHelicopterFlares owner;

	// Token: 0x040011B6 RID: 4534
	private TimeSince timeSinceFlareFired;

	// Token: 0x040011B7 RID: 4535
	private bool __sync_HasFlares;
}
