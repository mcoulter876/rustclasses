using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000B14 RID: 2836
public class Prefab : IComparable<global::Prefab>
{
	// Token: 0x06005608 RID: 22024 RVA: 0x001E8E18 File Offset: 0x001E7018
	public Prefab(string name, GameObject prefab, global::GameManager manager, global::PrefabAttribute.Library attribute)
	{
		this.ID = global::StringPool.Get(name);
		this.Name = name;
		this.Folder = (string.IsNullOrWhiteSpace(name) ? "" : Path.GetDirectoryName(name));
		this.Object = prefab;
		this.Manager = manager;
		this.Attribute = attribute;
		this.Parameters = (prefab ? prefab.GetComponent<global::PrefabParameters>() : null);
		this.Weight = ((attribute != null) ? attribute.Find<global::PrefabWeight>(this.ID) : null);
	}

	// Token: 0x06005609 RID: 22025 RVA: 0x001E8EA0 File Offset: 0x001E70A0
	public static implicit operator GameObject(global::Prefab prefab)
	{
		return prefab.Object;
	}

	// Token: 0x0600560A RID: 22026 RVA: 0x001E8EA8 File Offset: 0x001E70A8
	public int CompareTo(global::Prefab that)
	{
		if (that == null)
		{
			return 1;
		}
		return that.PriorityCompare(this);
	}

	// Token: 0x0600560B RID: 22027 RVA: 0x001E8EB8 File Offset: 0x001E70B8
	private int PriorityCompare(global::Prefab that)
	{
		int num = (int)((this.Parameters != null) ? this.Parameters.Priority : global::PrefabPriority.Default);
		int num2 = (int)((that.Parameters != null) ? that.Parameters.Priority : global::PrefabPriority.Default);
		if (num == num2)
		{
			int spawnedCount = this.SpawnedCount;
			int spawnedCount2 = that.SpawnedCount;
			if (spawnedCount == spawnedCount2)
			{
				return 0;
			}
			if (spawnedCount >= spawnedCount2)
			{
				return -1;
			}
			return 1;
		}
		else
		{
			if (num <= num2)
			{
				return -1;
			}
			return 1;
		}
	}

	// Token: 0x0600560C RID: 22028 RVA: 0x001E8F28 File Offset: 0x001E7128
	public bool ApplyTerrainAnchors(ref Vector3 pos, Quaternion rot, Vector3 scale, global::TerrainAnchorMode mode, global::SpawnFilter filter = null)
	{
		if (this.cachedTerrainAnchors == null)
		{
			this.cachedTerrainAnchors = this.Attribute.FindAll<global::TerrainAnchor>(this.ID);
		}
		return this.Object.transform.ApplyTerrainAnchors(this.cachedTerrainAnchors, ref pos, rot, scale, mode, filter);
	}

	// Token: 0x0600560D RID: 22029 RVA: 0x001E8F68 File Offset: 0x001E7168
	public bool ApplyTerrainAnchors(ref Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter filter = null)
	{
		if (this.cachedTerrainAnchors == null)
		{
			this.cachedTerrainAnchors = this.Attribute.FindAll<global::TerrainAnchor>(this.ID);
		}
		return this.Object.transform.ApplyTerrainAnchors(this.cachedTerrainAnchors, ref pos, rot, scale, filter);
	}

	// Token: 0x0600560E RID: 22030 RVA: 0x001E8FA4 File Offset: 0x001E71A4
	public bool ApplyTerrainChecks(Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter filter = null)
	{
		if (this.cachedTerrainChecks == null)
		{
			this.cachedTerrainChecks = this.Attribute.FindAll<global::TerrainCheck>(this.ID);
		}
		return this.Object.transform.ApplyTerrainChecks(this.cachedTerrainChecks, pos, rot, scale, filter);
	}

	// Token: 0x0600560F RID: 22031 RVA: 0x001E8FE0 File Offset: 0x001E71E0
	public bool ApplyTerrainFilters(Vector3 pos, Quaternion rot, Vector3 scale, global::SpawnFilter filter = null)
	{
		if (this.cachedTerrainFilters == null)
		{
			this.cachedTerrainFilters = this.Attribute.FindAll<global::TerrainFilter>(this.ID);
		}
		return this.Object.transform.ApplyTerrainFilters(this.cachedTerrainFilters, pos, rot, scale, filter);
	}

	// Token: 0x06005610 RID: 22032 RVA: 0x001E901C File Offset: 0x001E721C
	public void ApplyTerrainModifiers(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (this.cachedTerrainModifiers == null)
		{
			this.cachedTerrainModifiers = this.Attribute.FindAll<global::TerrainModifier>(this.ID);
		}
		this.Object.transform.ApplyTerrainModifiers(this.cachedTerrainModifiers, pos, rot, scale);
	}

	// Token: 0x06005611 RID: 22033 RVA: 0x001E9058 File Offset: 0x001E7258
	public void ApplyTerrainPlacements(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (this.cachedTerrainPlacements == null)
		{
			this.cachedTerrainPlacements = this.Attribute.FindAll<global::TerrainPlacement>(this.ID);
		}
		this.Object.transform.ApplyTerrainPlacements(this.cachedTerrainPlacements, pos, rot, scale);
	}

	// Token: 0x06005612 RID: 22034 RVA: 0x001E9094 File Offset: 0x001E7294
	public bool ApplyWaterChecks(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (this.cachedWaterChecks == null)
		{
			this.cachedWaterChecks = this.Attribute.FindAll<global::WaterCheck>(this.ID);
		}
		return this.Object.transform.ApplyWaterChecks(this.cachedWaterChecks, pos, rot, scale);
	}

	// Token: 0x06005613 RID: 22035 RVA: 0x001E90D0 File Offset: 0x001E72D0
	public bool ApplyBoundsChecks(Vector3 pos, Quaternion rot, Vector3 scale, LayerMask rejectOnLayer)
	{
		if (this.cachedBoundsChecks == null)
		{
			this.cachedBoundsChecks = this.Attribute.FindAll<global::BoundsCheck>(this.ID);
		}
		global::BaseEntity component = this.Object.GetComponent<global::BaseEntity>();
		return !(component != null) || component.ApplyBoundsChecks(this.cachedBoundsChecks, pos, rot, scale, rejectOnLayer);
	}

	// Token: 0x06005614 RID: 22036 RVA: 0x001E9124 File Offset: 0x001E7324
	public void ApplyDecorComponents(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		if (this.cachedDecorComponents == null)
		{
			this.cachedDecorComponents = this.Attribute.FindAll<global::DecorComponent>(this.ID);
		}
		this.Object.transform.ApplyDecorComponents(this.cachedDecorComponents, ref pos, ref rot, ref scale);
	}

	// Token: 0x06005615 RID: 22037 RVA: 0x001E9160 File Offset: 0x001E7360
	public bool ApplyEnvironmentVolumeChecks(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (this.cachedEnvironmentVolumeChecks == null)
		{
			this.cachedEnvironmentVolumeChecks = this.Attribute.FindAll<global::EnvironmentVolumeCheck>(this.ID);
		}
		return this.Object.transform.ApplyEnvironmentVolumeChecks(this.cachedEnvironmentVolumeChecks, pos, rot, scale);
	}

	// Token: 0x06005616 RID: 22038 RVA: 0x001E919C File Offset: 0x001E739C
	public bool CheckEnvironmentVolumes(Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType type)
	{
		return this.Object.transform.CheckEnvironmentVolumes(pos, rot, scale, type);
	}

	// Token: 0x06005617 RID: 22039 RVA: 0x001E91B4 File Offset: 0x001E73B4
	public bool CheckEnvironmentVolumesInsideTerrain(Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float padding = 0f)
	{
		return this.Object.transform.CheckEnvironmentVolumesInsideTerrain(pos, rot, scale, typeRequire, typeIgnore, padding);
	}

	// Token: 0x06005618 RID: 22040 RVA: 0x001E91D0 File Offset: 0x001E73D0
	public bool CheckEnvironmentVolumesOutsideTerrain(Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float padding = 0f)
	{
		return this.Object.transform.CheckEnvironmentVolumesOutsideTerrain(pos, rot, scale, typeRequire, typeIgnore, padding);
	}

	// Token: 0x06005619 RID: 22041 RVA: 0x001E91EC File Offset: 0x001E73EC
	public bool CheckEnvironmentVolumesAboveAltitude(Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float altitude = 0f)
	{
		return this.Object.transform.CheckEnvironmentVolumesAboveAltitude(pos, rot, scale, typeRequire, typeIgnore, altitude);
	}

	// Token: 0x0600561A RID: 22042 RVA: 0x001E9208 File Offset: 0x001E7408
	public bool CheckEnvironmentVolumesBelowAltitude(Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float altitude = 0f)
	{
		return this.Object.transform.CheckEnvironmentVolumesBelowAltitude(pos, rot, scale, typeRequire, typeIgnore, altitude);
	}

	// Token: 0x0600561B RID: 22043 RVA: 0x001E9224 File Offset: 0x001E7424
	public void ApplySequenceReplacement(List<global::Prefab> sequence, ref global::Prefab replacement, global::Prefab[] possibleReplacements, int pathLength, int pathIndex, Vector3 position)
	{
		global::PathSequence pathSequence = this.Attribute.Find<global::PathSequence>(this.ID);
		if (pathSequence != null)
		{
			pathSequence.ApplySequenceReplacement(sequence, ref replacement, possibleReplacements, pathLength, pathIndex, position);
		}
	}

	// Token: 0x0600561C RID: 22044 RVA: 0x001E925C File Offset: 0x001E745C
	public GameObject Spawn(Transform transform, bool active = true)
	{
		return this.Manager.CreatePrefab(this.Name, transform, active, true);
	}

	// Token: 0x0600561D RID: 22045 RVA: 0x001E9274 File Offset: 0x001E7474
	public GameObject Spawn(Vector3 pos, Quaternion rot, bool active = true)
	{
		return this.Manager.CreatePrefab(this.Name, pos, rot, active);
	}

	// Token: 0x0600561E RID: 22046 RVA: 0x001E928C File Offset: 0x001E748C
	public GameObject Spawn(Vector3 pos, Quaternion rot, Vector3 scale, bool active = true)
	{
		return this.Manager.CreatePrefab(this.Name, pos, rot, scale, active);
	}

	// Token: 0x0600561F RID: 22047 RVA: 0x001E92A4 File Offset: 0x001E74A4
	public global::BaseEntity SpawnEntity(Vector3 pos, Quaternion rot, bool active = true)
	{
		return this.Manager.CreateEntity(this.Name, pos, rot, active);
	}

	// Token: 0x06005620 RID: 22048 RVA: 0x001E92BC File Offset: 0x001E74BC
	public static global::Prefab<T> Load<T>(uint id, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null) where T : Component
	{
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		string text = global::StringPool.Get(id);
		if (string.IsNullOrWhiteSpace(text))
		{
			Debug.LogWarning(string.Format("Could not find path for prefab ID {0}", id));
			return null;
		}
		GameObject gameObject = manager.FindPrefab(text);
		T component = gameObject.GetComponent<T>();
		return new global::Prefab<T>(text, gameObject, component, manager, attribute);
	}

	// Token: 0x06005621 RID: 22049 RVA: 0x001E931C File Offset: 0x001E751C
	public static global::Prefab Load(uint id, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null)
	{
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		string text = global::StringPool.Get(id);
		if (string.IsNullOrWhiteSpace(text))
		{
			Debug.LogWarning(string.Format("Could not find path for prefab ID {0}", id));
			return null;
		}
		GameObject prefab = manager.FindPrefab(text);
		return new global::Prefab(text, prefab, manager, attribute);
	}

	// Token: 0x06005622 RID: 22050 RVA: 0x001E9374 File Offset: 0x001E7574
	public static global::Prefab[] Load(string folder, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null, bool useProbabilities = true, bool useWorldConfig = true)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		string[] array = global::Prefab.FindPrefabNames(folder, useProbabilities, useWorldConfig);
		global::Prefab[] array2 = new global::Prefab[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array[i];
			GameObject prefab = manager.FindPrefab(text);
			array2[i] = new global::Prefab(text, prefab, manager, attribute);
		}
		return array2;
	}

	// Token: 0x06005623 RID: 22051 RVA: 0x001E93DC File Offset: 0x001E75DC
	public static global::Prefab<T>[] Load<T>(string folder, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null, bool useProbabilities = true, bool useWorldConfig = true) where T : Component
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		return global::Prefab.Load<T>(global::Prefab.FindPrefabNames(folder, useProbabilities, useWorldConfig), manager, attribute);
	}

	// Token: 0x06005624 RID: 22052 RVA: 0x001E93F8 File Offset: 0x001E75F8
	public static global::Prefab<T>[] Load<T>(string[] names, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null) where T : Component
	{
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		global::Prefab<T>[] array = new global::Prefab<T>[names.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text = names[i];
			GameObject gameObject = manager.FindPrefab(text);
			if (gameObject == null)
			{
				Debug.LogError("Can't find prefab '" + text + "'");
			}
			T component = gameObject.GetComponent<T>();
			array[i] = new global::Prefab<T>(text, gameObject, component, manager, attribute);
		}
		return array;
	}

	// Token: 0x06005625 RID: 22053 RVA: 0x001E9474 File Offset: 0x001E7674
	public static global::Prefab LoadRandom(string folder, ref uint seed, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null, bool useProbabilities = true)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		string[] array = global::Prefab.FindPrefabNames(folder, useProbabilities, false);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[SeedRandom.Range(ref seed, 0, array.Length)];
		GameObject prefab = manager.FindPrefab(text);
		return new global::Prefab(text, prefab, manager, attribute);
	}

	// Token: 0x06005626 RID: 22054 RVA: 0x001E94D0 File Offset: 0x001E76D0
	public static global::Prefab<T> LoadRandom<T>(string folder, ref uint seed, global::GameManager manager = null, global::PrefabAttribute.Library attribute = null, bool useProbabilities = true) where T : Component
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = global::Prefab.DefaultManager;
		}
		if (attribute == null)
		{
			attribute = global::Prefab.DefaultAttribute;
		}
		string[] array = global::Prefab.FindPrefabNames(folder, useProbabilities, false);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[SeedRandom.Range(ref seed, 0, array.Length)];
		GameObject gameObject = manager.FindPrefab(text);
		T component = gameObject.GetComponent<T>();
		return new global::Prefab<T>(text, gameObject, component, manager, attribute);
	}

	// Token: 0x170006B6 RID: 1718
	// (get) Token: 0x06005627 RID: 22055 RVA: 0x001E9534 File Offset: 0x001E7734
	public static global::PrefabAttribute.Library DefaultAttribute
	{
		get
		{
			return global::PrefabAttribute.server;
		}
	}

	// Token: 0x170006B7 RID: 1719
	// (get) Token: 0x06005628 RID: 22056 RVA: 0x001E953C File Offset: 0x001E773C
	public static global::GameManager DefaultManager
	{
		get
		{
			return global::GameManager.server;
		}
	}

	// Token: 0x06005629 RID: 22057 RVA: 0x001E9544 File Offset: 0x001E7744
	private static string[] FindPrefabNames(string strPrefab, bool useProbabilities = false, bool useWorldConfig = false)
	{
		strPrefab = strPrefab.TrimEnd('/').ToLower();
		GameObject[] array = FileSystem.LoadPrefabs(strPrefab + "/");
		List<string> list = new List<string>(array.Length);
		foreach (GameObject gameObject in array)
		{
			string text = strPrefab + "/" + gameObject.name.ToLower() + ".prefab";
			if (!useWorldConfig || global::World.Config.IsPrefabAllowed(text))
			{
				if (!useProbabilities)
				{
					list.Add(text);
				}
				else
				{
					global::PrefabParameters component = gameObject.GetComponent<global::PrefabParameters>();
					float num = component ? component.Count : 1f;
					int num2 = 0;
					while ((float)num2 < num)
					{
						list.Add(text);
						num2++;
					}
				}
			}
		}
		list.Sort();
		return list.ToArray();
	}

	// Token: 0x0400444E RID: 17486
	public uint ID;

	// Token: 0x0400444F RID: 17487
	public string Name;

	// Token: 0x04004450 RID: 17488
	public string Folder;

	// Token: 0x04004451 RID: 17489
	public GameObject Object;

	// Token: 0x04004452 RID: 17490
	public global::GameManager Manager;

	// Token: 0x04004453 RID: 17491
	public global::PrefabAttribute.Library Attribute;

	// Token: 0x04004454 RID: 17492
	public global::PrefabParameters Parameters;

	// Token: 0x04004455 RID: 17493
	public global::PrefabWeight Weight;

	// Token: 0x04004456 RID: 17494
	public int SpawnedCount;

	// Token: 0x04004457 RID: 17495
	private global::TerrainAnchor[] cachedTerrainAnchors;

	// Token: 0x04004458 RID: 17496
	private global::TerrainCheck[] cachedTerrainChecks;

	// Token: 0x04004459 RID: 17497
	private global::TerrainFilter[] cachedTerrainFilters;

	// Token: 0x0400445A RID: 17498
	private global::TerrainModifier[] cachedTerrainModifiers;

	// Token: 0x0400445B RID: 17499
	private global::TerrainPlacement[] cachedTerrainPlacements;

	// Token: 0x0400445C RID: 17500
	private global::WaterCheck[] cachedWaterChecks;

	// Token: 0x0400445D RID: 17501
	private global::BoundsCheck[] cachedBoundsChecks;

	// Token: 0x0400445E RID: 17502
	private global::DecorComponent[] cachedDecorComponents;

	// Token: 0x0400445F RID: 17503
	private global::EnvironmentVolumeCheck[] cachedEnvironmentVolumeChecks;
}
