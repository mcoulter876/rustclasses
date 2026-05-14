using System;
using UnityEngine;

// Token: 0x0200045F RID: 1119
public class NaturalBeehive : global::LootContainer
{
	// Token: 0x060038C2 RID: 14530 RVA: 0x00162A78 File Offset: 0x00160C78
	public override void OnDied(global::HitInfo info)
	{
		this.SpawnSwarm();
		base.OnDied(info);
	}

	// Token: 0x060038C3 RID: 14531 RVA: 0x00162A88 File Offset: 0x00160C88
	private void SpawnSwarm()
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.beeSwarmPrefab.resourcePath, base.transform.position, Quaternion.identity, true);
		global::BeeSwarmAI beeSwarmAI = baseEntity as global::BeeSwarmAI;
		if (beeSwarmAI)
		{
			beeSwarmAI.SetHasCameFromAHive(true);
		}
		baseEntity.Spawn();
	}

	// Token: 0x060038C4 RID: 14532 RVA: 0x00162AD8 File Offset: 0x00160CD8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && base.isServer)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x060038C5 RID: 14533 RVA: 0x00162AF8 File Offset: 0x00160CF8
	public override float AntiHackPadding()
	{
		return 1f;
	}

	// Token: 0x04002497 RID: 9367
	public global::GameObjectRef beeSwarmPrefab;
}
