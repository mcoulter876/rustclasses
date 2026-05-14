using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B3E RID: 2878
public class ConvarControlledSpawnPointPopulation : global::ConvarControlledSpawnPopulation
{
	// Token: 0x060056CC RID: 22220 RVA: 0x001ECF24 File Offset: 0x001EB124
	protected override bool Initialize()
	{
		this.TryGetSpawnPoints(out this.spawnPoints);
		return base.Initialize();
	}

	// Token: 0x060056CD RID: 22221 RVA: 0x001ECF3C File Offset: 0x001EB13C
	public override bool GetSpawnPosOverride(global::Prefab<global::Spawnable> prefab, ref Vector3 newPos, ref Quaternion newRot)
	{
		if (this.spawnPoints == null || this.spawnPoints.Count == 0)
		{
			return false;
		}
		int num = UnityEngine.Random.Range(0, this.spawnPoints.Count);
		for (int i = 0; i < this.spawnPoints.Count; i++)
		{
			num++;
			if (num >= this.spawnPoints.Count)
			{
				num = 0;
			}
			global::BaseSpawnPoint baseSpawnPoint = this.spawnPoints[num];
			prefab = this.Prefabs[UnityEngine.Random.Range(0, this.Prefabs.Length)];
			if (baseSpawnPoint != null && baseSpawnPoint.IsAvailableTo(prefab.Object))
			{
				baseSpawnPoint.GetLocation(out newPos, out newRot);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060056CE RID: 22222 RVA: 0x001ECFE4 File Offset: 0x001EB1E4
	private bool TryGetSpawnPoints(out List<global::BaseSpawnPoint> result)
	{
		return global::BaseSpawnPoint.spawnPoints.TryGetValue(this.spawnPointType, out result);
	}

	// Token: 0x040044FA RID: 17658
	public global::BaseSpawnPoint.SpawnPointType spawnPointType;

	// Token: 0x040044FB RID: 17659
	[NonSerialized]
	private List<global::BaseSpawnPoint> spawnPoints;
}
