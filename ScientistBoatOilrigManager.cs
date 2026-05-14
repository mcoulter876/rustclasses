using System;
using System.Collections.Generic;
using Facepunch;

// Token: 0x02000CE3 RID: 3299
public class ScientistBoatOilrigManager : global::BaseEntity
{
	// Token: 0x06005E16 RID: 24086 RVA: 0x002149C8 File Offset: 0x00212BC8
	public void AIDestroyed(global::RHIB rhib)
	{
		this._spawnedBoats.Remove(rhib);
	}

	// Token: 0x06005E17 RID: 24087 RVA: 0x002149D8 File Offset: 0x00212BD8
	public void OnPuzzleReset()
	{
		if (this._spawnedBoats == null)
		{
			this._spawnedBoats = new HashSet<global::RHIB>();
		}
		if (this._spawnedBoats.Count > 0)
		{
			using (PooledList<global::RHIB> pooledList = Pool.Get<PooledList<global::RHIB>>())
			{
				pooledList.AddRange(this._spawnedBoats);
				foreach (global::RHIB rhib in pooledList)
				{
					if (rhib != null && !rhib.IsDestroyed)
					{
						rhib.AdminKillNoLoot(true);
					}
				}
				this._spawnedBoats.Clear();
			}
		}
		if (this._spawner == null)
		{
			this._spawner = base.GetComponent<global::BoatGroupSpawner>();
		}
		this._spawner.SpawnBoatGroup(this._spawnedBoats, global::BoatAI.AILoadMode.KillBoat, false, this);
	}

	// Token: 0x04004CDD RID: 19677
	private global::BoatGroupSpawner _spawner;

	// Token: 0x04004CDE RID: 19678
	private HashSet<global::RHIB> _spawnedBoats = new HashSet<global::RHIB>();
}
