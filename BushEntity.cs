using System;
using ConVar;
using UnityEngine;

// Token: 0x02000907 RID: 2311
public class BushEntity : global::BaseEntity, IPrefabPreProcess
{
	// Token: 0x06004D04 RID: 19716 RVA: 0x001BF650 File Offset: 0x001BD850
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			global::DecorComponent[] components = global::PrefabAttribute.server.FindAll<global::DecorComponent>(this.prefabID);
			base.transform.ApplyDecorComponentsScaleOnly(components);
		}
	}

	// Token: 0x06004D05 RID: 19717 RVA: 0x001BF688 File Offset: 0x001BD888
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.globalBillboard)
		{
			global::TreeManager.OnTreeSpawned(this);
		}
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x001BF6A0 File Offset: 0x001BD8A0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.globalBillboard)
		{
			global::TreeManager.OnTreeDestroyed(this);
		}
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x06004D07 RID: 19719 RVA: 0x001BF6B8 File Offset: 0x001BD8B8
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004D08 RID: 19720 RVA: 0x001BF6BC File Offset: 0x001BD8BC
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (serverside)
		{
			this.globalBroadcast = ConVar.Tree.global_broadcast;
		}
	}

	// Token: 0x04003A44 RID: 14916
	public global::GameObjectRef prefab;

	// Token: 0x04003A45 RID: 14917
	public bool globalBillboard = true;
}
