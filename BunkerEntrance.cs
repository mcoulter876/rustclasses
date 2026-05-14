using System;
using UnityEngine;

// Token: 0x02000428 RID: 1064
public class BunkerEntrance : global::BaseEntity, global::IMissionEntityListener
{
	// Token: 0x06003772 RID: 14194 RVA: 0x0015D258 File Offset: 0x0015B458
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.portalPrefab.isValid)
		{
			this.portalInstance = global::GameManager.server.CreateEntity(this.portalPrefab.resourcePath, this.portalSpawnPoint.position, this.portalSpawnPoint.rotation, true).GetComponent<global::BasePortal>();
			this.portalInstance.SetParent(this, true, false);
			this.portalInstance.Spawn();
		}
		if (this.doorPrefab.isValid)
		{
			this.doorInstance = global::GameManager.server.CreateEntity(this.doorPrefab.resourcePath, this.doorSpawnPoint.position, this.doorSpawnPoint.rotation, true).GetComponent<global::Door>();
			this.doorInstance.SetParent(this, true, false);
			this.doorInstance.Spawn();
		}
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x0015D328 File Offset: 0x0015B528
	public void MissionStarted(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x0015D32C File Offset: 0x0015B52C
	public void MissionEnded(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
	}

	// Token: 0x04002362 RID: 9058
	public global::GameObjectRef portalPrefab;

	// Token: 0x04002363 RID: 9059
	public global::GameObjectRef doorPrefab;

	// Token: 0x04002364 RID: 9060
	public Transform portalSpawnPoint;

	// Token: 0x04002365 RID: 9061
	public Transform doorSpawnPoint;

	// Token: 0x04002366 RID: 9062
	public global::Door doorInstance;

	// Token: 0x04002367 RID: 9063
	public global::BasePortal portalInstance;
}
