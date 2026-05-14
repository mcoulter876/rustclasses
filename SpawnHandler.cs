using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ConVar;
using UnityEngine;

// Token: 0x02000B5E RID: 2910
public class SpawnHandler : SingletonComponent<global::SpawnHandler>, global::SpawnPopulationBase.ISpawnHandler
{
	// Token: 0x0600578C RID: 22412 RVA: 0x001F02D0 File Offset: 0x001EE4D0
	protected void OnEnable()
	{
		this.AllSpawnPopulations = this.SpawnPopulations.Concat(this.ConvarSpawnPopulations).ToArray<global::SpawnPopulationBase>();
		base.StartCoroutine(this.SpawnTick());
		base.StartCoroutine(this.SpawnGroupTick());
		base.StartCoroutine(this.SpawnIndividualTick());
	}

	// Token: 0x0600578D RID: 22413 RVA: 0x001F0320 File Offset: 0x001EE520
	public static global::BasePlayer.SpawnPoint GetSpawnPoint()
	{
		if (SingletonComponent<global::SpawnHandler>.Instance == null || SingletonComponent<global::SpawnHandler>.Instance.CharDistribution == null)
		{
			return null;
		}
		global::BasePlayer.SpawnPoint spawnPoint = new global::BasePlayer.SpawnPoint();
		if (!((global::WaterSystem.OceanLevel < 0.5f) ? global::SpawnHandler.GetSpawnPointStandard(spawnPoint) : global::FloodedSpawnHandler.GetSpawnPoint(spawnPoint, global::WaterSystem.OceanLevel + 1f)))
		{
			return null;
		}
		return spawnPoint;
	}

	// Token: 0x0600578E RID: 22414 RVA: 0x001F0378 File Offset: 0x001EE578
	public static global::BasePlayer.SpawnPoint GetSpawnPointForTeam(ulong teamId)
	{
		if (teamId == 0UL)
		{
			return null;
		}
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(teamId);
		if (playerTeam == null)
		{
			return null;
		}
		if (!playerTeam.usePartySpawn)
		{
			return null;
		}
		if (playerTeam.firstSpawnLocation == default(Vector3))
		{
			return null;
		}
		float num = 100000f;
		global::BasePlayer.SpawnPoint spawnPoint = null;
		for (int i = 0; i < ConVar.party.maxpartyspawnattempts; i++)
		{
			global::BasePlayer.SpawnPoint spawnPoint2 = global::SpawnHandler.GetSpawnPoint();
			float num2 = Vector3Ex.Distance2D(spawnPoint2.pos, playerTeam.firstSpawnLocation);
			if (num2 < num || spawnPoint == null)
			{
				spawnPoint = spawnPoint2;
				num = num2;
			}
			if (num2 < (float)ConVar.party.maxpartyspawndistance)
			{
				return spawnPoint2;
			}
		}
		return spawnPoint;
	}

	// Token: 0x0600578F RID: 22415 RVA: 0x001F0410 File Offset: 0x001EE610
	private static bool GetSpawnPointStandard(global::BasePlayer.SpawnPoint spawnPoint)
	{
		for (int i = 0; i < 60; i++)
		{
			if (SingletonComponent<global::SpawnHandler>.Instance.CharDistribution.Sample(out spawnPoint.pos, out spawnPoint.rot, false, 0f, 0.5f, SingletonComponent<global::SpawnHandler>.Instance.CharacterSpawn, SingletonComponent<global::SpawnHandler>.Instance.CharacterSpawnCutoff))
			{
				bool flag = true;
				if (global::TerrainMeta.Path != null)
				{
					using (List<global::MonumentInfo>.Enumerator enumerator = global::TerrainMeta.Path.Monuments.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Distance(spawnPoint.pos) < 50f)
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005790 RID: 22416 RVA: 0x001F04DC File Offset: 0x001EE6DC
	public void UpdateDistributions()
	{
		if (global::World.Size == 0U)
		{
			return;
		}
		this.SpawnDistributions = new global::SpawnDistribution[this.AllSpawnPopulations.Length];
		this.population2distribution = new Dictionary<global::SpawnPopulationBase, global::SpawnDistribution>();
		Vector3 size = global::TerrainMeta.Size;
		Vector3 position = global::TerrainMeta.Position;
		int populationRes = Mathf.NextPowerOfTwo((int)(global::World.Size * 0.25f));
		for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
		{
			global::SpawnPopulationBase spawnPopulationBase = this.AllSpawnPopulations[i];
			if (spawnPopulationBase == null)
			{
				Debug.LogError("Spawn handler contains null spawn population.");
			}
			else
			{
				byte[] baseMapValues = spawnPopulationBase.GetBaseMapValues(populationRes);
				global::SpawnDistribution value = this.SpawnDistributions[i] = new global::SpawnDistribution(this, baseMapValues, position, size);
				this.population2distribution.Add(spawnPopulationBase, value);
			}
		}
		int char_res = Mathf.NextPowerOfTwo((int)(global::World.Size * 0.5f));
		byte[] map = new byte[char_res * char_res];
		global::SpawnFilter filter = this.CharacterSpawn;
		float cutoff = this.CharacterSpawnCutoff;
		Parallel.For(0, char_res, delegate(int z)
		{
			for (int j = 0; j < char_res; j++)
			{
				float normX = ((float)j + 0.5f) / (float)char_res;
				float normZ = ((float)z + 0.5f) / (float)char_res;
				float factor = filter.GetFactor(normX, normZ, true, 0f);
				map[z * char_res + j] = (byte)((factor > cutoff) ? (255f * factor) : 0f);
			}
		});
		this.CharDistribution = new global::SpawnDistribution(this, map, position, size);
	}

	// Token: 0x06005791 RID: 22417 RVA: 0x001F0618 File Offset: 0x001EE818
	public void FillPopulations()
	{
		if (this.SpawnDistributions == null)
		{
			return;
		}
		for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
		{
			if (!(this.AllSpawnPopulations[i] == null))
			{
				this.SpawnInitial(this.AllSpawnPopulations[i], this.SpawnDistributions[i]);
			}
		}
	}

	// Token: 0x06005792 RID: 22418 RVA: 0x001F0668 File Offset: 0x001EE868
	public void DeletePopulation(string name)
	{
		foreach (global::SpawnPopulationBase spawnPopulationBase in this.AllSpawnPopulations)
		{
			if (spawnPopulationBase.name == name)
			{
				spawnPopulationBase.DeleteEntities();
				return;
			}
		}
	}

	// Token: 0x06005793 RID: 22419 RVA: 0x001F06A4 File Offset: 0x001EE8A4
	public void DeleteAllPopulations()
	{
		global::SpawnPopulationBase[] allSpawnPopulations = this.AllSpawnPopulations;
		for (int i = 0; i < allSpawnPopulations.Length; i++)
		{
			allSpawnPopulations[i].DeleteEntities();
		}
	}

	// Token: 0x06005794 RID: 22420 RVA: 0x001F06D0 File Offset: 0x001EE8D0
	public void FillGroups()
	{
		for (int i = 0; i < this.SpawnGroups.Count; i++)
		{
			this.SpawnGroups[i].Fill();
		}
	}

	// Token: 0x06005795 RID: 22421 RVA: 0x001F0704 File Offset: 0x001EE904
	public void FillIndividuals()
	{
		for (int i = 0; i < this.SpawnIndividuals.Count; i++)
		{
			global::SpawnIndividual spawnIndividual = this.SpawnIndividuals[i];
			this.Spawn(global::Prefab.Load<global::Spawnable>(spawnIndividual.PrefabID, null, null), spawnIndividual.Position, spawnIndividual.Rotation);
		}
	}

	// Token: 0x06005796 RID: 22422 RVA: 0x001F0754 File Offset: 0x001EE954
	public void InitialSpawn()
	{
		if (ConVar.Spawn.respawn_populations && this.SpawnDistributions != null)
		{
			for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
			{
				if (!(this.AllSpawnPopulations[i] == null))
				{
					this.SpawnInitial(this.AllSpawnPopulations[i], this.SpawnDistributions[i]);
				}
			}
		}
		if (ConVar.Spawn.respawn_groups)
		{
			for (int j = 0; j < this.SpawnGroups.Count; j++)
			{
				this.SpawnGroups[j].SpawnInitial();
			}
		}
	}

	// Token: 0x06005797 RID: 22423 RVA: 0x001F07D8 File Offset: 0x001EE9D8
	public void StartSpawnTick()
	{
		this.spawnTick = true;
	}

	// Token: 0x06005798 RID: 22424 RVA: 0x001F07E4 File Offset: 0x001EE9E4
	private IEnumerator SpawnTick()
	{
		for (;;)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			if (this.spawnTick && ConVar.Spawn.respawn_populations)
			{
				yield return UnityEngine.CoroutineEx.waitForSeconds(ConVar.Spawn.tick_populations);
				int num;
				for (int i = 0; i < this.AllSpawnPopulations.Length; i = num + 1)
				{
					global::SpawnPopulationBase spawnPopulationBase = this.AllSpawnPopulations[i];
					if (!(spawnPopulationBase == null))
					{
						global::SpawnDistribution spawnDistribution = this.SpawnDistributions[i];
						if (spawnDistribution != null)
						{
							try
							{
								if (this.SpawnDistributions != null)
								{
									this.SpawnRepeating(spawnPopulationBase, spawnDistribution);
								}
							}
							catch (Exception message)
							{
								Debug.LogError(message);
							}
							yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
						}
					}
					num = i;
				}
			}
		}
		yield break;
	}

	// Token: 0x06005799 RID: 22425 RVA: 0x001F07F4 File Offset: 0x001EE9F4
	private IEnumerator SpawnGroupTick()
	{
		for (;;)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			if (this.spawnTick && ConVar.Spawn.respawn_groups)
			{
				yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
				int num;
				for (int i = 0; i < this.SpawnGroups.Count; i = num + 1)
				{
					global::ISpawnGroup spawnGroup = this.SpawnGroups[i];
					if (spawnGroup != null)
					{
						try
						{
							spawnGroup.SpawnRepeating();
						}
						catch (Exception message)
						{
							Debug.LogError(message);
						}
						yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
					}
					num = i;
				}
			}
		}
		yield break;
	}

	// Token: 0x0600579A RID: 22426 RVA: 0x001F0804 File Offset: 0x001EEA04
	private IEnumerator SpawnIndividualTick()
	{
		for (;;)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			if (this.spawnTick && ConVar.Spawn.respawn_individuals)
			{
				yield return UnityEngine.CoroutineEx.waitForSeconds(ConVar.Spawn.tick_individuals);
				int num;
				for (int i = 0; i < this.SpawnIndividuals.Count; i = num + 1)
				{
					global::SpawnIndividual spawnIndividual = this.SpawnIndividuals[i];
					try
					{
						this.Spawn(global::Prefab.Load<global::Spawnable>(spawnIndividual.PrefabID, null, null), spawnIndividual.Position, spawnIndividual.Rotation);
					}
					catch (Exception message)
					{
						Debug.LogError(message);
					}
					yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
					num = i;
				}
			}
		}
		yield break;
	}

	// Token: 0x0600579B RID: 22427 RVA: 0x001F0814 File Offset: 0x001EEA14
	public void SpawnInitial(global::SpawnPopulationBase population, global::SpawnDistribution distribution)
	{
		int targetCount = population.GetTargetCount(distribution);
		int count = distribution.Count;
		int numToFill = targetCount - count;
		population.Fill(this, distribution, numToFill, true);
	}

	// Token: 0x0600579C RID: 22428 RVA: 0x001F083C File Offset: 0x001EEA3C
	public void SpawnRepeating(global::SpawnPopulationBase population, global::SpawnDistribution distribution)
	{
		int targetCount = population.GetTargetCount(distribution);
		int count = distribution.Count;
		int num = targetCount - count;
		num = Mathf.RoundToInt((float)num * population.GetCurrentSpawnRate());
		num = UnityEngine.Random.Range(Mathf.Min(num, this.MinSpawnsPerTick), Mathf.Min(num, this.MaxSpawnsPerTick));
		population.Fill(this, distribution, num, false);
	}

	// Token: 0x0600579D RID: 22429 RVA: 0x001F0894 File Offset: 0x001EEA94
	public int EstimateMaxPopToSpawn(int toSpawn, global::SpawnPopulationBase pop)
	{
		toSpawn = Mathf.RoundToInt((float)toSpawn * pop.GetCurrentSpawnRate());
		return Mathf.Min(toSpawn, this.MaxSpawnsPerTick);
	}

	// Token: 0x0600579E RID: 22430 RVA: 0x001F08B4 File Offset: 0x001EEAB4
	public bool Validate(global::SpawnPopulationBase population, global::Prefab<global::Spawnable> prefab, Vector3 pos, Quaternion rot)
	{
		if (prefab == null)
		{
			return false;
		}
		if (prefab.Component == null)
		{
			Debug.LogError("[Spawn] Missing component 'Spawnable' on " + prefab.Name);
			return false;
		}
		Vector3 one = Vector3.one;
		global::DecorComponent[] components = global::PrefabAttribute.server.FindAll<global::DecorComponent>(prefab.ID);
		prefab.Object.transform.ApplyDecorComponents(components, ref pos, ref rot, ref one);
		return prefab.ApplyTerrainFilters(pos, rot, one, null) && prefab.ApplyTerrainAnchors(ref pos, rot, one, global::TerrainAnchorMode.MinimizeMovement, population.GetSpawnFilter()) && prefab.ApplyTerrainChecks(pos, rot, one, population.GetSpawnFilter()) && prefab.ApplyWaterChecks(pos, rot, one) && prefab.ApplyEnvironmentVolumeChecks(pos, rot, one) && prefab.ApplyBoundsChecks(pos, rot, one, this.BoundsCheckMask);
	}

	// Token: 0x0600579F RID: 22431 RVA: 0x001F0984 File Offset: 0x001EEB84
	void global::SpawnPopulationBase.ISpawnHandler.ReportAttempt(global::SpawnPopulationBase.Status status, Vector3 pos)
	{
	}

	// Token: 0x060057A0 RID: 22432 RVA: 0x001F0988 File Offset: 0x001EEB88
	global::SpawnPopulationBase.Status global::SpawnPopulationBase.ISpawnHandler.TrySpawn(global::SpawnPopulationBase population, global::Prefab<global::Spawnable> prefab, Vector3 pos, Quaternion rot, out GameObject spawned)
	{
		spawned = null;
		if (!this.Validate(population, prefab, pos, rot))
		{
			return global::SpawnPopulationBase.Status.PrefabRejected;
		}
		if (ConVar.Global.developer > 1)
		{
			Debug.Log("[Spawn] Spawning " + prefab.Name);
		}
		global::BaseEntity baseEntity = prefab.SpawnEntity(pos, rot, false);
		if (baseEntity == null)
		{
			Debug.LogWarning("[Spawn] Couldn't create prefab as entity - " + prefab.Name);
			return global::SpawnPopulationBase.Status.InvalidEntity;
		}
		global::Spawnable component = baseEntity.GetComponent<global::Spawnable>();
		if (component.Population != population)
		{
			component.Population = population;
		}
		baseEntity.gameObject.AwakeFromInstantiate();
		baseEntity.Spawn();
		spawned = baseEntity.gameObject;
		return global::SpawnPopulationBase.Status.Success;
	}

	// Token: 0x060057A1 RID: 22433 RVA: 0x001F0A28 File Offset: 0x001EEC28
	private GameObject Spawn(global::Prefab<global::Spawnable> prefab, Vector3 pos, Quaternion rot)
	{
		if (!this.CheckBounds(prefab.Object, pos, rot, Vector3.one))
		{
			return null;
		}
		global::BaseEntity baseEntity = prefab.SpawnEntity(pos, rot, true);
		if (baseEntity == null)
		{
			Debug.LogWarning("[Spawn] Couldn't create prefab as entity - " + prefab.Name);
			return null;
		}
		baseEntity.Spawn();
		return baseEntity.gameObject;
	}

	// Token: 0x060057A2 RID: 22434 RVA: 0x001F0A84 File Offset: 0x001EEC84
	public bool CheckBounds(GameObject gameObject, Vector3 pos, Quaternion rot, Vector3 scale)
	{
		return global::SpawnHandler.CheckBounds(gameObject, pos, rot, scale, this.BoundsCheckMask);
	}

	// Token: 0x060057A3 RID: 22435 RVA: 0x001F0A98 File Offset: 0x001EEC98
	public static bool CheckBounds(GameObject gameObject, Vector3 pos, Quaternion rot, Vector3 scale, LayerMask mask)
	{
		if (gameObject == null)
		{
			return true;
		}
		if (mask != 0)
		{
			global::BaseEntity component = gameObject.GetComponent<global::BaseEntity>();
			if (component != null && UnityEngine.Physics.CheckBox(pos + rot * Vector3.Scale(component.bounds.center, scale), Vector3.Scale(component.bounds.extents, scale), rot, mask))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060057A4 RID: 22436 RVA: 0x001F0B0C File Offset: 0x001EED0C
	public void EnforceLimits(bool forceAll = false)
	{
		if (this.SpawnDistributions == null)
		{
			return;
		}
		for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
		{
			if (!(this.AllSpawnPopulations[i] == null))
			{
				global::SpawnPopulationBase spawnPopulationBase = this.AllSpawnPopulations[i];
				global::SpawnDistribution distribution = this.SpawnDistributions[i];
				if (forceAll || spawnPopulationBase.EnforcePopulationLimits)
				{
					this.EnforceLimits(spawnPopulationBase, distribution);
				}
			}
		}
	}

	// Token: 0x060057A5 RID: 22437 RVA: 0x001F0B6C File Offset: 0x001EED6C
	public void EnforceLimits(global::SpawnPopulationBase population, global::SpawnDistribution distribution)
	{
		int targetCount = population.GetTargetCount(distribution);
		global::Spawnable[] array = this.FindAll(population);
		if (array.Length <= targetCount)
		{
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			(population != null) ? population.ToString() : null,
			" has ",
			array.Length.ToString(),
			" objects, but max allowed is ",
			targetCount.ToString()
		}));
		int count = array.Length - targetCount;
		Debug.Log(" - deleting " + count.ToString() + " objects");
		foreach (global::Spawnable spawnable in array.Take(count))
		{
			global::BaseEntity baseEntity = spawnable.gameObject.ToBaseEntity(false);
			if (baseEntity.IsValid())
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			else
			{
				global::GameManager.Destroy(spawnable.gameObject, 0f);
			}
		}
	}

	// Token: 0x060057A6 RID: 22438 RVA: 0x001F0C6C File Offset: 0x001EEE6C
	public global::Spawnable[] FindAll(global::SpawnPopulationBase population)
	{
		return (from x in UnityEngine.Object.FindObjectsOfType<global::Spawnable>()
		where x.gameObject.activeInHierarchy && x.Population == population
		select x).ToArray<global::Spawnable>();
	}

	// Token: 0x060057A7 RID: 22439 RVA: 0x001F0CA4 File Offset: 0x001EEEA4
	public void AddRespawn(global::SpawnIndividual individual)
	{
		this.SpawnIndividuals.Add(individual);
	}

	// Token: 0x060057A8 RID: 22440 RVA: 0x001F0CB4 File Offset: 0x001EEEB4
	public void AddInstance(global::Spawnable spawnable)
	{
		if (spawnable.Population != null)
		{
			spawnable.Population.AddInstance(spawnable);
			global::SpawnDistribution spawnDistribution;
			if (!this.population2distribution.TryGetValue(spawnable.Population, out spawnDistribution))
			{
				string str = "[SpawnHandler] trying to add instance to invalid population: ";
				global::SpawnPopulationBase population = spawnable.Population;
				Debug.LogWarning(str + ((population != null) ? population.ToString() : null));
				return;
			}
			spawnDistribution.AddInstance(spawnable);
		}
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x001F0D1C File Offset: 0x001EEF1C
	public void RemoveInstance(global::Spawnable spawnable)
	{
		if (spawnable.Population != null)
		{
			spawnable.Population.RemoveInstance(spawnable);
			global::SpawnDistribution spawnDistribution;
			if (!this.population2distribution.TryGetValue(spawnable.Population, out spawnDistribution))
			{
				string str = "[SpawnHandler] trying to remove instance from invalid population: ";
				global::SpawnPopulationBase population = spawnable.Population;
				Debug.LogWarning(str + ((population != null) ? population.ToString() : null));
				return;
			}
			spawnDistribution.RemoveInstance(spawnable);
		}
	}

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x060057AA RID: 22442 RVA: 0x001F0D84 File Offset: 0x001EEF84
	private static int PlayerCount
	{
		get
		{
			if (ConVar.Spawn.loot_population_test <= 0)
			{
				return global::BasePlayer.activePlayerList.Count;
			}
			return ConVar.Spawn.loot_population_test;
		}
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x001F0DA0 File Offset: 0x001EEFA0
	public static float PlayerFraction()
	{
		float num = (float)Mathf.Max(ConVar.Server.maxplayers, 1);
		if (ConVar.Spawn.population_cap_rate > 0 && ConVar.Server.maxplayers > ConVar.Spawn.population_cap_rate)
		{
			num = (float)ConVar.Spawn.population_cap_rate;
		}
		return Mathf.Clamp01((float)global::SpawnHandler.PlayerCount / num);
	}

	// Token: 0x060057AC RID: 22444 RVA: 0x001F0DE4 File Offset: 0x001EEFE4
	public static float PlayerLerp(float min, float max)
	{
		return Mathf.Lerp(min, max, global::SpawnHandler.PlayerFraction());
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x001F0DF4 File Offset: 0x001EEFF4
	public static float PlayerExcess()
	{
		float num = Mathf.Max(ConVar.Spawn.player_base, 1f);
		float num2 = (float)global::SpawnHandler.PlayerCount;
		if (num2 > (float)ConVar.Spawn.population_cap_rate && ConVar.Spawn.population_cap_rate > 0)
		{
			num2 = (float)ConVar.Spawn.population_cap_rate;
		}
		if (num2 <= num)
		{
			return 0f;
		}
		return (num2 - num) / num;
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x001F0E40 File Offset: 0x001EF040
	public static float PlayerScale(float scalar)
	{
		return Mathf.Max(1f, global::SpawnHandler.PlayerExcess() * scalar);
	}

	// Token: 0x060057AF RID: 22447 RVA: 0x001F0E54 File Offset: 0x001EF054
	public void DumpReport(string filename)
	{
		File.AppendAllText(filename, "\r\n\r\nSpawnHandler Report:\r\n\r\n" + this.GetReport(true, null));
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x001F0E70 File Offset: 0x001EF070
	public string GetReport(bool detailed = true, string filter = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.AllSpawnPopulations == null)
		{
			stringBuilder.AppendLine("Spawn population array is null.");
		}
		if (this.SpawnDistributions == null)
		{
			stringBuilder.AppendLine("Spawn distribution array is null.");
		}
		if (this.AllSpawnPopulations != null && this.SpawnDistributions != null)
		{
			for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
			{
				if (!(this.AllSpawnPopulations[i] == null))
				{
					global::SpawnPopulationBase spawnPopulationBase = this.AllSpawnPopulations[i];
					global::SpawnDistribution spawnDistribution = this.SpawnDistributions[i];
					if (filter == null || spawnPopulationBase.name.Contains(filter))
					{
						if (spawnPopulationBase != null)
						{
							spawnPopulationBase.GetReportString(stringBuilder, detailed);
							if (spawnDistribution != null)
							{
								int count = spawnDistribution.Count;
								int targetCount = spawnPopulationBase.GetTargetCount(spawnDistribution);
								stringBuilder.AppendLine("\tPopulation: " + count.ToString() + "/" + targetCount.ToString());
								int num = targetCount - count;
								num = this.EstimateMaxPopToSpawn(num, spawnPopulationBase);
								num = spawnPopulationBase.EstimateMaxAttempts(num);
								stringBuilder.Append("\tMax attempts for next tick: ");
								stringBuilder.Append(num);
								stringBuilder.AppendLine();
								int failedFillsInARow = spawnPopulationBase.FailedFillsInARow;
								if (failedFillsInARow > 0)
								{
									stringBuilder.Append("\tFailed to reach target population in a row: ");
									stringBuilder.Append(failedFillsInARow);
									stringBuilder.Append("(Recent average spawns: ");
									stringBuilder.Append(spawnPopulationBase.AvgSpawnCount);
									stringBuilder.AppendLine(")");
								}
							}
							else
							{
								stringBuilder.AppendLine("\tDistribution #" + i.ToString() + " is not set.");
							}
						}
						else
						{
							stringBuilder.AppendLine("Population #" + i.ToString() + " is not set.");
						}
						stringBuilder.AppendLine();
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x001F102C File Offset: 0x001EF22C
	public void GenerateDebugMaps(string name, int simCount, out int spawned, out int attempts)
	{
		spawned = 0;
		attempts = 0;
		global::SpawnPopulationBase spawnPopulationBase = null;
		global::SpawnDistribution distribution = null;
		for (int i = 0; i < this.AllSpawnPopulations.Length; i++)
		{
			global::SpawnPopulationBase spawnPopulationBase2 = this.AllSpawnPopulations[i];
			if (spawnPopulationBase2.name == name)
			{
				spawnPopulationBase = spawnPopulationBase2;
				distribution = this.SpawnDistributions[i];
				break;
			}
		}
		if (spawnPopulationBase == null)
		{
			return;
		}
		int num = Mathf.NextPowerOfTwo((int)(global::World.Size * 0.25f));
		global::SpawnHandler.<GenerateDebugMaps>g__ExportToPNG|60_0(spawnPopulationBase.GetBaseMapValues(num), num, TextureFormat.R8, spawnPopulationBase.name + ".png");
		byte[] array = new byte[global::World.Size * global::World.Size * 3U];
		List<ValueTuple<Vector3, global::SpawnPopulationBase.Status>> list = new List<ValueTuple<Vector3, global::SpawnPopulationBase.Status>>(simCount);
		global::SpawnHandler.DebugSpawner spawnHandler = new global::SpawnHandler.DebugSpawner(this, list);
		spawnPopulationBase.SubFill(spawnHandler, distribution, simCount, false);
		attempts = list.Count;
		foreach (ValueTuple<Vector3, global::SpawnPopulationBase.Status> valueTuple in list)
		{
			Vector3 item = valueTuple.Item1;
			global::SpawnPopulationBase.Status item2 = valueTuple.Item2;
			Vector2i vector2i = (Vector2i)(item.XZ2D() + new Vector2(global::World.Size / 2U, global::World.Size / 2U));
			long num2 = ((long)vector2i.y * (long)((ulong)global::World.Size) + (long)vector2i.x) * 3L;
			Color color;
			switch (item2)
			{
			case global::SpawnPopulationBase.Status.Success:
				color = Color.green;
				spawned++;
				break;
			case global::SpawnPopulationBase.Status.InvalidSample:
				color = Color.red;
				break;
			case global::SpawnPopulationBase.Status.PrefabPickFailed:
				color = Color.blue;
				break;
			case global::SpawnPopulationBase.Status.PrefabRejected:
				color = Color.yellow;
				break;
			case global::SpawnPopulationBase.Status.InvalidSpawnPosOverride:
				color = new Color(1f, 0.41f, 0f);
				break;
			case global::SpawnPopulationBase.Status.DensityOverflow:
				color = new Color(1f, 0f, 0.91f);
				break;
			case global::SpawnPopulationBase.Status.InvalidEntity:
				color = Color.cyan;
				break;
			default:
				color = Color.magenta;
				break;
			}
			array[(int)(checked((IntPtr)num2))] = (byte)(color.r * 255f);
			array[(int)(checked((IntPtr)(unchecked(num2 + 1L))))] = (byte)(color.g * 255f);
			array[(int)(checked((IntPtr)(unchecked(num2 + 2L))))] = (byte)(color.b * 255f);
		}
		global::SpawnHandler.<GenerateDebugMaps>g__ExportToPNG|60_0(array, (int)global::World.Size, TextureFormat.RGB24, spawnPopulationBase.name + "-samples.png");
	}

	// Token: 0x060057B3 RID: 22451 RVA: 0x001F12E4 File Offset: 0x001EF4E4
	[CompilerGenerated]
	internal static void <GenerateDebugMaps>g__ExportToPNG|60_0(byte[] data, int size, TextureFormat format, string filename)
	{
		Texture2D texture2D = new Texture2D(size, size, format, false);
		texture2D.SetPixelData<byte>(data, 0, 0);
		texture2D.Apply();
		byte[] bytes = texture2D.EncodeToPNG();
		if (!Directory.Exists(ConVar.Server.rootFolder + "/debug"))
		{
			Directory.CreateDirectory(ConVar.Server.rootFolder + "/debug");
		}
		File.WriteAllBytes(ConVar.Server.rootFolder + "/debug/" + filename, bytes);
	}

	// Token: 0x04004596 RID: 17814
	public float TickInterval = 60f;

	// Token: 0x04004597 RID: 17815
	public int MinSpawnsPerTick = 100;

	// Token: 0x04004598 RID: 17816
	public int MaxSpawnsPerTick = 100;

	// Token: 0x04004599 RID: 17817
	public LayerMask PlacementMask;

	// Token: 0x0400459A RID: 17818
	public LayerMask PlacementCheckMask;

	// Token: 0x0400459B RID: 17819
	public float PlacementCheckHeight = 25f;

	// Token: 0x0400459C RID: 17820
	public LayerMask RadiusCheckMask;

	// Token: 0x0400459D RID: 17821
	public float RadiusCheckDistance = 5f;

	// Token: 0x0400459E RID: 17822
	public LayerMask BoundsCheckMask;

	// Token: 0x0400459F RID: 17823
	public global::SpawnFilter CharacterSpawn;

	// Token: 0x040045A0 RID: 17824
	public float CharacterSpawnCutoff;

	// Token: 0x040045A1 RID: 17825
	public global::SpawnPopulationBase[] SpawnPopulations;

	// Token: 0x040045A2 RID: 17826
	public global::SpawnDistribution[] SpawnDistributions;

	// Token: 0x040045A3 RID: 17827
	public global::SpawnDistribution CharDistribution;

	// Token: 0x040045A4 RID: 17828
	public ListHashSet<global::ISpawnGroup> SpawnGroups = new ListHashSet<global::ISpawnGroup>();

	// Token: 0x040045A5 RID: 17829
	internal List<global::SpawnIndividual> SpawnIndividuals = new List<global::SpawnIndividual>();

	// Token: 0x040045A6 RID: 17830
	[Header("Scientist Outfits")]
	public global::PlayerInventoryProperties[] JungleLoadouts;

	// Token: 0x040045A7 RID: 17831
	[ReadOnly]
	public global::SpawnPopulationBase[] ConvarSpawnPopulations;

	// Token: 0x040045A8 RID: 17832
	public Dictionary<global::SpawnPopulationBase, global::SpawnDistribution> population2distribution;

	// Token: 0x040045A9 RID: 17833
	private bool spawnTick;

	// Token: 0x040045AA RID: 17834
	public global::SpawnPopulationBase[] AllSpawnPopulations;

	// Token: 0x02000B5F RID: 2911
	private class DebugSpawner : global::SpawnPopulationBase.ISpawnHandler
	{
		// Token: 0x060057B4 RID: 22452 RVA: 0x001F1350 File Offset: 0x001EF550
		public DebugSpawner(global::SpawnHandler handler, List<ValueTuple<Vector3, global::SpawnPopulationBase.Status>> samples)
		{
			this.handler = handler;
			this.samples = samples;
		}

		// Token: 0x060057B5 RID: 22453 RVA: 0x001F1368 File Offset: 0x001EF568
		global::SpawnPopulationBase.Status global::SpawnPopulationBase.ISpawnHandler.TrySpawn(global::SpawnPopulationBase pop, global::Prefab<global::Spawnable> prefab, Vector3 pos, Quaternion rot, out GameObject spawned)
		{
			spawned = null;
			if (!this.handler.Validate(pop, prefab, pos, rot))
			{
				return global::SpawnPopulationBase.Status.PrefabRejected;
			}
			if (prefab.Component.GetComponent<global::BaseEntity>() == null || prefab.Component.CompareTag("CannotBeCreated"))
			{
				return global::SpawnPopulationBase.Status.InvalidEntity;
			}
			return global::SpawnPopulationBase.Status.Success;
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x001F13B8 File Offset: 0x001EF5B8
		void global::SpawnPopulationBase.ISpawnHandler.ReportAttempt(global::SpawnPopulationBase.Status status, Vector3 pos)
		{
			this.samples.Add(new ValueTuple<Vector3, global::SpawnPopulationBase.Status>(pos, status));
		}

		// Token: 0x040045AB RID: 17835
		private global::SpawnHandler handler;

		// Token: 0x040045AC RID: 17836
		private List<ValueTuple<Vector3, global::SpawnPopulationBase.Status>> samples;
	}
}
