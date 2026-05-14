using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ConVar;
using UnityEngine;

// Token: 0x02000B47 RID: 2887
public abstract class SpawnPopulationBase : global::BaseScriptableObject
{
	// Token: 0x06005703 RID: 22275 RVA: 0x001EE3A4 File Offset: 0x001EC5A4
	public ICollection<global::Spawnable> GetSpawnables()
	{
		return this.spawnables;
	}

	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x06005704 RID: 22276 RVA: 0x001EE3AC File Offset: 0x001EC5AC
	// (set) Token: 0x06005705 RID: 22277 RVA: 0x001EE3B4 File Offset: 0x001EC5B4
	public int FailedFillsInARow { get; private set; }

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x06005706 RID: 22278 RVA: 0x001EE3C0 File Offset: 0x001EC5C0
	public int AvgSpawnCount
	{
		get
		{
			if (this.spawnCounts[0] == 0)
			{
				return 0;
			}
			int num = 0;
			int num2 = 0;
			while (num2 < this.spawnCounts.Length && this.spawnCounts[num2] != 0)
			{
				num += this.spawnCounts[num2];
				num2++;
			}
			return num / num2;
		}
	}

	// Token: 0x06005707 RID: 22279 RVA: 0x001EE408 File Offset: 0x001EC608
	public virtual bool Initialize()
	{
		if (this.Prefabs == null || this.Prefabs.Length == 0)
		{
			if (!string.IsNullOrEmpty(this.ResourceFolder))
			{
				this.Prefabs = global::Prefab.Load<global::Spawnable>("assets/bundled/prefabs/autospawn/" + this.ResourceFolder, global::GameManager.server, global::PrefabAttribute.server, false, true);
			}
			if (this.ResourceList != null && this.ResourceList.Length != 0)
			{
				List<string> list = new List<string>();
				foreach (global::GameObjectRef gameObjectRef in this.ResourceList)
				{
					string resourcePath = gameObjectRef.resourcePath;
					if (string.IsNullOrEmpty(resourcePath))
					{
						Debug.LogWarning(base.name + " resource list contains invalid resource path for GUID " + gameObjectRef.guid, this);
					}
					else
					{
						list.Add(resourcePath);
					}
				}
				this.Prefabs = global::Prefab.Load<global::Spawnable>(list.ToArray(), global::GameManager.server, global::PrefabAttribute.server);
			}
			if (this.Prefabs == null || this.Prefabs.Length == 0)
			{
				return false;
			}
			this.numToSpawn = new int[this.Prefabs.Length];
		}
		return true;
	}

	// Token: 0x06005708 RID: 22280 RVA: 0x001EE508 File Offset: 0x001EC708
	public float GetCurrentSpawnRate()
	{
		if (this.ScaleWithServerPopulation)
		{
			return this.SpawnRate * global::SpawnHandler.PlayerLerp(ConVar.Spawn.min_rate, ConVar.Spawn.max_rate);
		}
		return this.SpawnRate * ConVar.Spawn.max_rate;
	}

	// Token: 0x06005709 RID: 22281 RVA: 0x001EE538 File Offset: 0x001EC738
	public void Fill(global::SpawnHandler spawnHandler, global::SpawnDistribution distribution, int numToFill, bool initialSpawn)
	{
		if (this.GetTargetCount(distribution) == 0)
		{
			return;
		}
		if (!this.Initialize())
		{
			Debug.LogError("[Spawn] No prefabs to spawn: " + base.name, this);
			return;
		}
		if (ConVar.Global.developer > 1)
		{
			Debug.Log("[Spawn] Population " + base.name + " needs to spawn " + numToFill.ToString());
		}
		int count = distribution.Count;
		this.SubFill(spawnHandler, distribution, numToFill, initialSpawn);
		if (!initialSpawn)
		{
			if (distribution.Count - count != numToFill)
			{
				int failedFillsInARow = this.FailedFillsInARow;
				this.FailedFillsInARow = failedFillsInARow + 1;
				this.spawnCounts[this.spawnCountsIndex] = distribution.Count - count;
				this.spawnCountsIndex = (this.spawnCountsIndex + 1) % this.spawnCounts.Length;
				return;
			}
			this.FailedFillsInARow = 0;
			for (int i = 0; i < this.spawnCounts.Length; i++)
			{
				this.spawnCounts[i] = 0;
			}
			this.spawnCountsIndex = 0;
		}
	}

	// Token: 0x0600570A RID: 22282
	public abstract void SubFill(global::SpawnPopulationBase.ISpawnHandler spawnHandler, global::SpawnDistribution distribution, int numToFill, bool initialSpawn);

	// Token: 0x0600570B RID: 22283
	public abstract int EstimateMaxAttempts(int toSpawn);

	// Token: 0x0600570C RID: 22284 RVA: 0x001EE620 File Offset: 0x001EC820
	public void DeleteEntities()
	{
		foreach (global::Spawnable spawnable in this.GetSpawnables().ToArray<global::Spawnable>())
		{
			if (spawnable.gameObject == null)
			{
				Debug.LogWarning("Trying to delete spawnable that has already been destroyed: " + base.name);
			}
			else
			{
				global::BaseEntity baseEntity = spawnable.gameObject.ToBaseEntity(false);
				if (!baseEntity.IsValid())
				{
					Debug.LogWarning("Trying to delete spawnable that is invalid: " + base.name);
				}
				else
				{
					baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}
	}

	// Token: 0x0600570D RID: 22285
	public abstract byte[] GetBaseMapValues(int populationRes);

	// Token: 0x0600570E RID: 22286
	public abstract int GetTargetCount(global::SpawnDistribution distribution);

	// Token: 0x0600570F RID: 22287
	public abstract global::SpawnFilter GetSpawnFilter();

	// Token: 0x06005710 RID: 22288 RVA: 0x001EE6A4 File Offset: 0x001EC8A4
	public void GetReportString(StringBuilder sb, bool detailed)
	{
		if (!string.IsNullOrEmpty(this.ResourceFolder))
		{
			sb.AppendLine(base.name + " (autospawn/" + this.ResourceFolder + ")");
		}
		else
		{
			sb.AppendLine(base.name);
		}
		if (detailed)
		{
			sb.AppendLine("\tPrefabs:");
			if (this.Prefabs != null)
			{
				global::Prefab<global::Spawnable>[] prefabs = this.Prefabs;
				for (int i = 0; i < prefabs.Length; i++)
				{
					global::Prefab<global::Spawnable> prefab = prefabs[i];
					int num = this.spawnables.Count(delegate(global::Spawnable x)
					{
						global::BaseNetworkable component = x.GetComponent<global::BaseNetworkable>();
						return ((component != null) ? component.prefabID : 0U) == prefab.ID;
					});
					sb.AppendLine(string.Format("\t\t{0} : {1}", Path.GetFileNameWithoutExtension(prefab.Name), num));
				}
				return;
			}
			sb.AppendLine("\t\tN/A");
		}
	}

	// Token: 0x06005711 RID: 22289 RVA: 0x001EE77C File Offset: 0x001EC97C
	public void AddInstance(global::Spawnable spawnable)
	{
		this.spawnables.Add(spawnable);
	}

	// Token: 0x06005712 RID: 22290 RVA: 0x001EE78C File Offset: 0x001EC98C
	public void RemoveInstance(global::Spawnable spawnable)
	{
		this.spawnables.Remove(spawnable);
	}

	// Token: 0x04004527 RID: 17703
	public string ResourceFolder = string.Empty;

	// Token: 0x04004528 RID: 17704
	public global::GameObjectRef[] ResourceList;

	// Token: 0x04004529 RID: 17705
	public bool EnforcePopulationLimits = true;

	// Token: 0x0400452A RID: 17706
	public float SpawnRate = 1f;

	// Token: 0x0400452B RID: 17707
	public bool ScaleWithServerPopulation;

	// Token: 0x0400452C RID: 17708
	public global::Prefab<global::Spawnable>[] Prefabs;

	// Token: 0x0400452D RID: 17709
	public int[] numToSpawn;

	// Token: 0x0400452E RID: 17710
	private HashSet<global::Spawnable> spawnables = new HashSet<global::Spawnable>();

	// Token: 0x04004530 RID: 17712
	private int[] spawnCounts = new int[10];

	// Token: 0x04004531 RID: 17713
	private int spawnCountsIndex;

	// Token: 0x02000B48 RID: 2888
	public enum Status
	{
		// Token: 0x04004533 RID: 17715
		Success,
		// Token: 0x04004534 RID: 17716
		InvalidSample,
		// Token: 0x04004535 RID: 17717
		PrefabPickFailed,
		// Token: 0x04004536 RID: 17718
		PrefabRejected,
		// Token: 0x04004537 RID: 17719
		InvalidSpawnPosOverride,
		// Token: 0x04004538 RID: 17720
		DensityOverflow,
		// Token: 0x04004539 RID: 17721
		InvalidEntity
	}

	// Token: 0x02000B49 RID: 2889
	public interface ISpawnHandler
	{
		// Token: 0x06005714 RID: 22292
		global::SpawnPopulationBase.Status TrySpawn(global::SpawnPopulationBase pop, global::Prefab<global::Spawnable> prefab, Vector3 pos, Quaternion rot, out GameObject spawned);

		// Token: 0x06005715 RID: 22293
		void ReportAttempt(global::SpawnPopulationBase.Status status, Vector3 pos);
	}
}
