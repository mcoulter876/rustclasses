using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000912 RID: 2322
public class VineSwingingTreeStump : global::BaseEntity
{
	// Token: 0x06004D33 RID: 19763 RVA: 0x001C0320 File Offset: 0x001BE520
	public void InitializeTree(global::VineSwingingTree fromTree)
	{
		this.treeRespawnTime = UnityEngine.Random.Range(this.MinTreeRespawnTime, this.MaxTreeRespawnTime);
		base.Invoke(new Action(this.RespawnTreeInvoke), this.treeRespawnTime);
		this.treeToRespawn = 0;
		for (int i = 0; i < this.TreePrefabs.Length; i++)
		{
			if (this.TreePrefabs[i].resourceID == fromTree.prefabID)
			{
				this.treeToRespawn = i;
				return;
			}
		}
	}

	// Token: 0x06004D34 RID: 19764 RVA: 0x001C03A0 File Offset: 0x001BE5A0
	private void RespawnTreeInvoke()
	{
		this.RespawnTree();
	}

	// Token: 0x06004D35 RID: 19765 RVA: 0x001C03AC File Offset: 0x001BE5AC
	public bool RespawnTree()
	{
		global::GameObjectRef gameObjectRef = this.TreePrefabs[Mathf.Clamp(this.treeToRespawn, 0, this.TreePrefabs.Length)];
		if (!gameObjectRef.isValid)
		{
			return false;
		}
		if (!this.IsTreeRespawnClear())
		{
			base.Invoke(new Action(this.RespawnTreeInvoke), 10f);
			return false;
		}
		global::VineSwingingTree vineSwingingTree = base.gameManager.CreateEntity(gameObjectRef.resourcePath, base.transform.position, base.transform.rotation, true) as global::VineSwingingTree;
		vineSwingingTree.Spawn();
		vineSwingingTree.NotifyNearbyTreesSpawned();
		base.Kill(global::BaseNetworkable.DestroyMode.None);
		return true;
	}

	// Token: 0x06004D36 RID: 19766 RVA: 0x001C0440 File Offset: 0x001BE640
	private bool IsTreeRespawnClear()
	{
		bool result;
		using (PooledList<Collider> pooledList = Pool.Get<PooledList<Collider>>())
		{
			this.PreventBuildingVolume.GetComponents<Collider>(pooledList);
			foreach (Collider collider in pooledList)
			{
				BoxCollider boxCollider = collider as BoxCollider;
				if (boxCollider != null)
				{
					if (global::GamePhysics.CheckOBB(new OBB(this.PreventBuildingVolume.transform, new Bounds(boxCollider.center, boxCollider.size)), 131072, QueryTriggerInteraction.UseGlobal))
					{
						return false;
					}
				}
				else
				{
					CapsuleCollider capsuleCollider = collider as CapsuleCollider;
					if (capsuleCollider != null)
					{
						Vector3 b = new Vector3(0f, capsuleCollider.height * 0.5f, 0f);
						if (global::GamePhysics.CheckCapsule(collider.transform.TransformPoint(capsuleCollider.center + b), collider.transform.TransformPoint(capsuleCollider.center - b), capsuleCollider.radius, 131072, QueryTriggerInteraction.UseGlobal))
						{
							return false;
						}
					}
				}
			}
			result = true;
		}
		return result;
	}

	// Token: 0x06004D37 RID: 19767 RVA: 0x001C0574 File Offset: 0x001BE774
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.treeRespawn = Pool.Get<TreeRespawn>();
			info.msg.treeRespawn.timeToRespawn = this.treeRespawnTime;
			info.msg.treeRespawn.treeIndex = this.treeToRespawn;
		}
	}

	// Token: 0x06004D38 RID: 19768 RVA: 0x001C05D4 File Offset: 0x001BE7D4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.treeRespawn != null)
		{
			this.treeRespawnTime = info.msg.treeRespawn.timeToRespawn;
			this.treeToRespawn = info.msg.treeRespawn.treeIndex;
			base.Invoke(new Action(this.RespawnTreeInvoke), this.treeRespawnTime);
		}
	}

	// Token: 0x04003A6D RID: 14957
	public global::GameObjectRef[] TreePrefabs;

	// Token: 0x04003A6E RID: 14958
	public float MaxTreeRespawnTime = 5f;

	// Token: 0x04003A6F RID: 14959
	public float MinTreeRespawnTime = 10f;

	// Token: 0x04003A70 RID: 14960
	public GameObject PreventBuildingVolume;

	// Token: 0x04003A71 RID: 14961
	private TimeUntil treeRespawnTime;

	// Token: 0x04003A72 RID: 14962
	private int treeToRespawn;
}
