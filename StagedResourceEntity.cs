using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x020002CB RID: 715
public class StagedResourceEntity : global::ResourceEntity
{
	// Token: 0x06002E68 RID: 11880 RVA: 0x00127D14 File Offset: 0x00125F14
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StagedResourceEntity.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x00127D54 File Offset: 0x00125F54
	public int GetStage()
	{
		return this.stage;
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x00127D5C File Offset: 0x00125F5C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.resource == null)
		{
			return;
		}
		int num = info.msg.resource.stage;
		if (info.fromDisk && base.isServer)
		{
			this.health = this.startHealth;
			num = 0;
		}
		if (num != this.stage)
		{
			this.stage = num;
			this.UpdateStage();
		}
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x00127DC8 File Offset: 0x00125FC8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.resource == null)
		{
			info.msg.resource = Pool.Get<BaseResource>();
		}
		info.msg.resource.health = this.Health();
		info.msg.resource.stage = this.stage;
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x00127E28 File Offset: 0x00126028
	protected override void OnHealthChanged()
	{
		base.Invoke(new Action(this.UpdateNetworkStage), 0.1f);
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x00127E44 File Offset: 0x00126044
	public virtual void UpdateNetworkStage()
	{
		if (this.FindBestStage() != this.stage)
		{
			this.stage = this.FindBestStage();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.UpdateStage();
		}
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x00127E70 File Offset: 0x00126070
	private int FindBestStage()
	{
		float num = Mathf.InverseLerp(0f, this.MaxHealth(), this.Health());
		global::StagedResourceEntityInfo.ResourceStage[] array = this.GetInfo().Stages;
		for (int i = 0; i < array.Length; i++)
		{
			if (num >= array[i].Health)
			{
				return i;
			}
		}
		return array.Length - 1;
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x00127EC0 File Offset: 0x001260C0
	private global::StagedResourceEntityInfo GetInfo()
	{
		if (this.cachedInfo != null)
		{
			return this.cachedInfo;
		}
		if (base.isServer)
		{
			this.cachedInfo = global::PrefabAttribute.server.Find<global::StagedResourceEntityInfo>(this.prefabID);
		}
		return this.cachedInfo;
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x00127EFC File Offset: 0x001260FC
	private void UpdateStage()
	{
		if (this.GetInfo().Stages.Length == 0)
		{
			return;
		}
		this.ResourceMeshCollider.sharedMesh = this.cachedInfo.GetCollisionMesh(this.stage);
		global::GroundWatch.PhysicsChanged(base.gameObject);
	}

	// Token: 0x04001A2D RID: 6701
	public List<global::StagedResourceEntity.ResourceStage> stages = new List<global::StagedResourceEntity.ResourceStage>();

	// Token: 0x04001A2E RID: 6702
	protected int stage;

	// Token: 0x04001A2F RID: 6703
	public global::GameObjectRef changeStageEffect;

	// Token: 0x04001A30 RID: 6704
	public global::MeshLOD ResourceMeshLod;

	// Token: 0x04001A31 RID: 6705
	public MeshCollider ResourceMeshCollider;

	// Token: 0x04001A32 RID: 6706
	public GameObject gibSourceTest;

	// Token: 0x04001A33 RID: 6707
	private global::StagedResourceEntityInfo cachedInfo;

	// Token: 0x020002CC RID: 716
	[Serializable]
	public class ResourceStage
	{
		// Token: 0x04001A34 RID: 6708
		public float health;

		// Token: 0x04001A35 RID: 6709
		public GameObject instance;
	}
}
