using System;
using System.Threading.Tasks;
using ConVar;
using Facepunch;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000B41 RID: 2881
[CreateAssetMenu(menuName = "Rust/Density Spawn Population")]
public class DensitySpawnPopulation : global::SpawnPopulationBase
{
	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x060056D9 RID: 22233 RVA: 0x001ED470 File Offset: 0x001EB670
	public virtual float TargetDensity
	{
		get
		{
			return this._targetDensity;
		}
	}

	// Token: 0x060056DA RID: 22234 RVA: 0x001ED478 File Offset: 0x001EB678
	public override void SubFill(global::SpawnPopulationBase.ISpawnHandler spawnHandler, global::SpawnDistribution distribution, int numToFill, bool initialSpawn)
	{
		float num = Mathf.Max((float)this.ClusterSizeMax, distribution.GetGridCellArea() * this.GetMaximumSpawnDensity());
		this.UpdateWeights(distribution, this.GetTargetCount(distribution));
		int num2 = initialSpawn ? (numToFill * this.SpawnAttemptsInitial) : (numToFill * this.SpawnAttemptsRepeating);
		while (numToFill >= this.ClusterSizeMax && num2 > 0 && this.sumToSpawn > 0)
		{
			global::ByteQuadtree.Element node = distribution.SampleNode();
			int num3 = UnityEngine.Random.Range(this.ClusterSizeMin, this.ClusterSizeMax + 1);
			num3 = Mathx.Min(num2, numToFill, num3, this.sumToSpawn);
			for (int i = 0; i < num3; i++)
			{
				Vector3 vector;
				Quaternion rot;
				bool flag = distribution.Sample(out vector, out rot, node, this.AlignToNormal, (float)this.ClusterDithering, 0f, this.Filter, this.FilterCutoff);
				if (flag && this.FilterOutTutorialIslands && global::TutorialIsland.WorldBoundsMinusTutorialIslands.size != Vector3.zero)
				{
					flag = global::TutorialIsland.WorldBoundsMinusTutorialIslands.Contains(vector);
				}
				if (flag && this.FilterRadius > 0f)
				{
					flag = (this.Filter.GetFactor(vector + Vector3.forward * this.FilterRadius, true, 0f) > 0f && this.Filter.GetFactor(vector - Vector3.forward * this.FilterRadius, true, 0f) > 0f && this.Filter.GetFactor(vector + Vector3.right * this.FilterRadius, true, 0f) > 0f && this.Filter.GetFactor(vector - Vector3.right * this.FilterRadius, true, 0f) > 0f);
				}
				if (flag && this.NpcRadiusCheckDistance > 0f)
				{
					using (PooledList<Rust.Ai.Gen2.BaseNPC2> pooledList = Facepunch.Pool.Get<PooledList<Rust.Ai.Gen2.BaseNPC2>>())
					{
						global::BaseEntity.Query.Server.GetBrainsInSphere<Rust.Ai.Gen2.BaseNPC2>(vector, this.NpcRadiusCheckDistance, pooledList, true);
						flag = (pooledList.Count == 0);
					}
				}
				if (flag && this.FilterOutMonuments != null && this.FilterOutMonuments.Length != 0)
				{
					flag = (global::TerrainMeta.Path.FindMonumentWithBoundsOverlap(vector, this.FilterOutMonuments) == null);
				}
				if (flag)
				{
					global::Prefab<global::Spawnable> prefab;
					if (this.TryTakeRandomPrefab(out prefab))
					{
						global::SpawnPopulationBase.Status status = global::SpawnPopulationBase.Status.Success;
						if (!this.GetSpawnPosOverride(prefab, ref vector, ref rot))
						{
							status = global::SpawnPopulationBase.Status.InvalidSpawnPosOverride;
						}
						if (status == global::SpawnPopulationBase.Status.Success && (float)distribution.GetCount(vector) >= num)
						{
							status = global::SpawnPopulationBase.Status.DensityOverflow;
						}
						if (status == global::SpawnPopulationBase.Status.Success)
						{
							GameObject gameObject;
							status = spawnHandler.TrySpawn(this, prefab, vector, rot, out gameObject);
						}
						if (status == global::SpawnPopulationBase.Status.Success)
						{
							numToFill--;
						}
						else
						{
							this.ReturnPrefab(prefab);
						}
						spawnHandler.ReportAttempt(status, vector);
					}
					else
					{
						spawnHandler.ReportAttempt(global::SpawnPopulationBase.Status.PrefabPickFailed, vector);
					}
				}
				else
				{
					spawnHandler.ReportAttempt(global::SpawnPopulationBase.Status.InvalidSample, vector);
				}
				num2--;
			}
		}
	}

	// Token: 0x060056DB RID: 22235 RVA: 0x001ED760 File Offset: 0x001EB960
	public override int EstimateMaxAttempts(int toSpawn)
	{
		return toSpawn * this.SpawnAttemptsRepeating;
	}

	// Token: 0x060056DC RID: 22236 RVA: 0x001ED76C File Offset: 0x001EB96C
	public void UpdateWeights(global::SpawnDistribution distribution, int targetCount)
	{
		float num = 0f;
		for (int i = 0; i < this.Prefabs.Length; i++)
		{
			global::Prefab<global::Spawnable> prefab = this.Prefabs[i];
			float prefabWeight = this.GetPrefabWeight(prefab);
			num += prefabWeight;
		}
		int num2 = Mathf.CeilToInt((float)targetCount / num);
		this.sumToSpawn = 0;
		for (int j = 0; j < this.Prefabs.Length; j++)
		{
			global::Prefab<global::Spawnable> prefab2 = this.Prefabs[j];
			float num3 = this.GetPrefabWeight(prefab2);
			if (prefab2.Weight != null && prefab2.Weight.IsActiveInEra())
			{
				num3 *= prefab2.Weight.Scale;
			}
			int count = distribution.GetCount(prefab2.ID);
			int num4 = Mathf.Max(Mathf.FloorToInt(num3 * (float)num2 - (float)count), 0);
			this.numToSpawn[j] = num4;
			this.sumToSpawn += num4;
		}
	}

	// Token: 0x060056DD RID: 22237 RVA: 0x001ED85C File Offset: 0x001EBA5C
	protected virtual float GetPrefabWeight(global::Prefab<global::Spawnable> prefab)
	{
		if (!prefab.Parameters)
		{
			return 1f;
		}
		return prefab.Parameters.Count;
	}

	// Token: 0x060056DE RID: 22238 RVA: 0x001ED87C File Offset: 0x001EBA7C
	public bool TryTakeRandomPrefab(out global::Prefab<global::Spawnable> result)
	{
		int num = UnityEngine.Random.Range(0, this.sumToSpawn);
		for (int i = 0; i < this.Prefabs.Length; i++)
		{
			if ((num -= this.numToSpawn[i]) < 0)
			{
				this.numToSpawn[i]--;
				this.sumToSpawn--;
				result = this.Prefabs[i];
				return true;
			}
		}
		result = null;
		return false;
	}

	// Token: 0x060056DF RID: 22239 RVA: 0x001ED8E8 File Offset: 0x001EBAE8
	public void ReturnPrefab(global::Prefab<global::Spawnable> prefab)
	{
		if (prefab == null)
		{
			return;
		}
		for (int i = 0; i < this.Prefabs.Length; i++)
		{
			if (this.Prefabs[i] == prefab)
			{
				this.numToSpawn[i]++;
				this.sumToSpawn++;
			}
		}
	}

	// Token: 0x060056E0 RID: 22240 RVA: 0x001ED938 File Offset: 0x001EBB38
	public float GetCurrentSpawnDensity()
	{
		if (this.ScaleWithServerPopulation)
		{
			return this.TargetDensity * global::SpawnHandler.PlayerLerp(ConVar.Spawn.min_density, ConVar.Spawn.max_density) * 1E-06f;
		}
		return this.TargetDensity * ConVar.Spawn.max_density * 1E-06f;
	}

	// Token: 0x060056E1 RID: 22241 RVA: 0x001ED974 File Offset: 0x001EBB74
	public float GetMaximumSpawnDensity()
	{
		if (this.ScaleWithServerPopulation)
		{
			return 2f * this.TargetDensity * global::SpawnHandler.PlayerLerp(ConVar.Spawn.min_density, ConVar.Spawn.max_density) * 1E-06f;
		}
		return 2f * this.TargetDensity * ConVar.Spawn.max_density * 1E-06f;
	}

	// Token: 0x060056E2 RID: 22242 RVA: 0x001ED9C4 File Offset: 0x001EBBC4
	public virtual bool GetSpawnPosOverride(global::Prefab<global::Spawnable> prefab, ref Vector3 newPos, ref Quaternion newRot)
	{
		return true;
	}

	// Token: 0x060056E3 RID: 22243 RVA: 0x001ED9C8 File Offset: 0x001EBBC8
	public override byte[] GetBaseMapValues(int populationRes)
	{
		byte[] baseValues = new byte[populationRes * populationRes];
		global::SpawnFilter filter = this.Filter;
		float cutoff = this.FilterCutoff;
		Parallel.For(0, populationRes, delegate(int z)
		{
			for (int i = 0; i < populationRes; i++)
			{
				float normX = ((float)i + 0.5f) / (float)populationRes;
				float normZ = ((float)z + 0.5f) / (float)populationRes;
				float factor = filter.GetFactor(normX, normZ, true, 0f);
				baseValues[z * populationRes + i] = (byte)((factor > cutoff) ? (255f * factor) : 0f);
			}
		});
		return baseValues;
	}

	// Token: 0x060056E4 RID: 22244 RVA: 0x001EDA34 File Offset: 0x001EBC34
	public override int GetTargetCount(global::SpawnDistribution distribution)
	{
		float num = global::TerrainMeta.Size.x * global::TerrainMeta.Size.z;
		float num2 = this.GetCurrentSpawnDensity();
		if (!this.ScaleWithLargeMaps)
		{
			num = Mathf.Min(num, 16000000f);
		}
		if (this.ScaleWithSpawnFilter)
		{
			num2 *= distribution.Density;
		}
		float num3 = 1f;
		if (this.Prefabs != null && this.Prefabs.Length != 0)
		{
			float num4 = 0f;
			foreach (global::Prefab<global::Spawnable> prefab in this.Prefabs)
			{
				if (prefab != null && prefab.Weight != null && prefab.Weight.IsActiveInEra())
				{
					num4 += prefab.Weight.Scale;
				}
				else
				{
					num4 += 1f;
				}
			}
			num3 = num4 / (float)this.Prefabs.Length;
		}
		return Mathf.RoundToInt(num * num2 * num3);
	}

	// Token: 0x060056E5 RID: 22245 RVA: 0x001EDB14 File Offset: 0x001EBD14
	public override global::SpawnFilter GetSpawnFilter()
	{
		return this.Filter;
	}

	// Token: 0x04004500 RID: 17664
	[Header("Spawn Info")]
	[Tooltip("Usually per square km")]
	[FormerlySerializedAs("TargetDensity")]
	[SerializeField]
	public float _targetDensity = 1f;

	// Token: 0x04004501 RID: 17665
	public int ClusterSizeMin = 1;

	// Token: 0x04004502 RID: 17666
	public int ClusterSizeMax = 1;

	// Token: 0x04004503 RID: 17667
	public int ClusterDithering;

	// Token: 0x04004504 RID: 17668
	public int SpawnAttemptsInitial = 20;

	// Token: 0x04004505 RID: 17669
	public int SpawnAttemptsRepeating = 10;

	// Token: 0x04004506 RID: 17670
	public bool ScaleWithLargeMaps = true;

	// Token: 0x04004507 RID: 17671
	public bool ScaleWithSpawnFilter = true;

	// Token: 0x04004508 RID: 17672
	public bool AlignToNormal;

	// Token: 0x04004509 RID: 17673
	public global::SpawnFilter Filter = new global::SpawnFilter();

	// Token: 0x0400450A RID: 17674
	public float FilterCutoff;

	// Token: 0x0400450B RID: 17675
	public float FilterRadius;

	// Token: 0x0400450C RID: 17676
	public bool FilterOutTutorialIslands;

	// Token: 0x0400450D RID: 17677
	public global::MonumentType[] FilterOutMonuments;

	// Token: 0x0400450E RID: 17678
	public float NpcRadiusCheckDistance;

	// Token: 0x0400450F RID: 17679
	private int sumToSpawn;
}
