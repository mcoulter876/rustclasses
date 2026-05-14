using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B46 RID: 2886
[CreateAssetMenu(menuName = "Rust/Spawn Point Spawn Population")]
public class SpawnPointSpawnPopulation : global::SpawnPopulationBase
{
	// Token: 0x060056FC RID: 22268 RVA: 0x001EE270 File Offset: 0x001EC470
	public override void SubFill(global::SpawnPopulationBase.ISpawnHandler spawnHandler, global::SpawnDistribution distribution, int numToFill, bool initialSpawn)
	{
		if (numToFill == 0)
		{
			return;
		}
		List<global::BaseSpawnPoint> list;
		if (!this.TryGetSpawnPoints(out list))
		{
			Debug.LogWarning(base.name + " couldn't find any spawn points of type: " + this.spawnPointType.ToString(), this);
			return;
		}
		foreach (global::BaseSpawnPoint baseSpawnPoint in list)
		{
			global::Prefab<global::Spawnable> prefab = this.Prefabs[UnityEngine.Random.Range(0, this.Prefabs.Length)];
			if (baseSpawnPoint != null && baseSpawnPoint.IsAvailableTo(prefab.Object))
			{
				Vector3 pos;
				Quaternion rot;
				baseSpawnPoint.GetLocation(out pos, out rot);
				GameObject gameObject;
				global::SpawnPopulationBase.Status status = spawnHandler.TrySpawn(this, prefab, pos, rot, out gameObject);
				spawnHandler.ReportAttempt(status, pos);
				numToFill--;
				if (numToFill == 0)
				{
					break;
				}
			}
		}
	}

	// Token: 0x060056FD RID: 22269 RVA: 0x001EE348 File Offset: 0x001EC548
	public override int EstimateMaxAttempts(int toSpawn)
	{
		return toSpawn;
	}

	// Token: 0x060056FE RID: 22270 RVA: 0x001EE34C File Offset: 0x001EC54C
	public override byte[] GetBaseMapValues(int populationRes)
	{
		return new byte[0];
	}

	// Token: 0x060056FF RID: 22271 RVA: 0x001EE354 File Offset: 0x001EC554
	public override global::SpawnFilter GetSpawnFilter()
	{
		return this.Filter;
	}

	// Token: 0x06005700 RID: 22272 RVA: 0x001EE35C File Offset: 0x001EC55C
	public override int GetTargetCount(global::SpawnDistribution distribution)
	{
		List<global::BaseSpawnPoint> list;
		if (this.TryGetSpawnPoints(out list))
		{
			return list.Count;
		}
		return 0;
	}

	// Token: 0x06005701 RID: 22273 RVA: 0x001EE37C File Offset: 0x001EC57C
	private bool TryGetSpawnPoints(out List<global::BaseSpawnPoint> result)
	{
		return global::BaseSpawnPoint.spawnPoints.TryGetValue(this.spawnPointType, out result);
	}

	// Token: 0x04004525 RID: 17701
	[SerializeField]
	private global::BaseSpawnPoint.SpawnPointType spawnPointType;

	// Token: 0x04004526 RID: 17702
	private global::SpawnFilter Filter = new global::SpawnFilter();
}
