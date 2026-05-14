using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using UnityEngine;

// Token: 0x0200087C RID: 2172
public class BoatGroupSpawner : global::BaseMonoBehaviour
{
	// Token: 0x060049FA RID: 18938 RVA: 0x001AFF9C File Offset: 0x001AE19C
	public void SpawnBoatGroup(global::BoatAI.AILoadMode loadMode = global::BoatAI.AILoadMode.LoadAi)
	{
		using (PooledHashSet<global::RHIB> pooledHashSet = Pool.Get<PooledHashSet<global::RHIB>>())
		{
			this.SpawnBoatGroup(pooledHashSet, loadMode, true, null);
		}
	}

	// Token: 0x060049FB RID: 18939 RVA: 0x001AFFD8 File Offset: 0x001AE1D8
	public void SpawnBoatGroup(HashSet<global::RHIB> list, global::BoatAI.AILoadMode loadMode = global::BoatAI.AILoadMode.LoadAi, bool spawnsPT = true, global::ScientistBoatOilrigManager manager = null)
	{
		Vector2 vector = new Vector2(base.transform.position.x, base.transform.position.z);
		Vector2 vector2;
		if (global::BoatAI.FindBoatSpawnPositionInRadius(vector, this.radius, out vector2))
		{
			Vector3 forward = (vector - vector2).normalized;
			bool flag = false;
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
			{
				flag = global::DeepSeaManager.IsInsideDeepSea(vector);
			}
			forward.y = 0f;
			Quaternion quaternion = Quaternion.LookRotation(forward);
			if (Interface.CallHook("OnBoatGroupSpawn", this, vector2, quaternion, list, flag, spawnsPT) != null)
			{
				return;
			}
			global::BoatAI.SpawnBoatGroup(vector2, quaternion, list, flag, spawnsPT);
			foreach (global::RHIB rhib in list)
			{
				global::BoatAI componentInChildren = rhib.GetComponentInChildren<global::BoatAI>();
				componentInChildren.MoveTo(base.transform.position, 80f, null);
				componentInChildren.SetProtectionArea(base.transform.position, this.protectionAreaRadius);
				componentInChildren.LoadMode = loadMode;
				componentInChildren.SetOilRigManager(manager);
			}
			Interface.CallHook("OnBoatGroupSpawned", this, vector2, quaternion, list, flag, spawnsPT);
		}
	}

	// Token: 0x04003652 RID: 13906
	public float radius = 30f;

	// Token: 0x04003653 RID: 13907
	public float protectionAreaRadius = 80f;
}
