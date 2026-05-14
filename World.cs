using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using ConVar;
using Development.Attributes;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000D66 RID: 3430
[Development.Attributes.ResetStaticFields]
public static class World
{
	// Token: 0x1700076F RID: 1903
	// (get) Token: 0x06005FF1 RID: 24561 RVA: 0x00221DE8 File Offset: 0x0021FFE8
	// (set) Token: 0x06005FF2 RID: 24562 RVA: 0x00221DF0 File Offset: 0x0021FFF0
	public static uint Seed { get; set; }

	// Token: 0x17000770 RID: 1904
	// (get) Token: 0x06005FF3 RID: 24563 RVA: 0x00221DF8 File Offset: 0x0021FFF8
	// (set) Token: 0x06005FF4 RID: 24564 RVA: 0x00221E00 File Offset: 0x00220000
	public static uint Salt { get; set; }

	// Token: 0x17000771 RID: 1905
	// (get) Token: 0x06005FF5 RID: 24565 RVA: 0x00221E08 File Offset: 0x00220008
	// (set) Token: 0x06005FF6 RID: 24566 RVA: 0x00221E10 File Offset: 0x00220010
	public static uint Size
	{
		get
		{
			return global::World._size;
		}
		set
		{
			global::World._size = value;
		}
	}

	// Token: 0x17000772 RID: 1906
	// (get) Token: 0x06005FF7 RID: 24567 RVA: 0x00221E18 File Offset: 0x00220018
	// (set) Token: 0x06005FF8 RID: 24568 RVA: 0x00221E20 File Offset: 0x00220020
	public static string Checksum { get; set; }

	// Token: 0x17000773 RID: 1907
	// (get) Token: 0x06005FF9 RID: 24569 RVA: 0x00221E28 File Offset: 0x00220028
	// (set) Token: 0x06005FFA RID: 24570 RVA: 0x00221E30 File Offset: 0x00220030
	public static long Timestamp { get; set; }

	// Token: 0x17000774 RID: 1908
	// (get) Token: 0x06005FFB RID: 24571 RVA: 0x00221E38 File Offset: 0x00220038
	// (set) Token: 0x06005FFC RID: 24572 RVA: 0x00221E40 File Offset: 0x00220040
	public static string Url { get; set; }

	// Token: 0x17000775 RID: 1909
	// (get) Token: 0x06005FFD RID: 24573 RVA: 0x00221E48 File Offset: 0x00220048
	// (set) Token: 0x06005FFE RID: 24574 RVA: 0x00221E50 File Offset: 0x00220050
	public static bool Procedural { get; set; }

	// Token: 0x17000776 RID: 1910
	// (get) Token: 0x06005FFF RID: 24575 RVA: 0x00221E58 File Offset: 0x00220058
	// (set) Token: 0x06006000 RID: 24576 RVA: 0x00221E60 File Offset: 0x00220060
	public static bool Cached { get; set; }

	// Token: 0x17000777 RID: 1911
	// (get) Token: 0x06006001 RID: 24577 RVA: 0x00221E68 File Offset: 0x00220068
	// (set) Token: 0x06006002 RID: 24578 RVA: 0x00221E70 File Offset: 0x00220070
	public static bool Networked { get; set; }

	// Token: 0x17000778 RID: 1912
	// (get) Token: 0x06006003 RID: 24579 RVA: 0x00221E78 File Offset: 0x00220078
	// (set) Token: 0x06006004 RID: 24580 RVA: 0x00221E80 File Offset: 0x00220080
	public static bool Receiving { get; set; }

	// Token: 0x17000779 RID: 1913
	// (get) Token: 0x06006005 RID: 24581 RVA: 0x00221E88 File Offset: 0x00220088
	// (set) Token: 0x06006006 RID: 24582 RVA: 0x00221E90 File Offset: 0x00220090
	public static bool Transfer { get; set; }

	// Token: 0x1700077A RID: 1914
	// (get) Token: 0x06006007 RID: 24583 RVA: 0x00221E98 File Offset: 0x00220098
	public static bool Nexus
	{
		get
		{
			return global::NexusServer.Started;
		}
	}

	// Token: 0x1700077B RID: 1915
	// (get) Token: 0x06006008 RID: 24584 RVA: 0x00221EA0 File Offset: 0x002200A0
	// (set) Token: 0x06006009 RID: 24585 RVA: 0x00221EA8 File Offset: 0x002200A8
	public static bool LoadedFromSave { get; set; }

	// Token: 0x1700077C RID: 1916
	// (get) Token: 0x0600600A RID: 24586 RVA: 0x00221EB0 File Offset: 0x002200B0
	// (set) Token: 0x0600600B RID: 24587 RVA: 0x00221EB8 File Offset: 0x002200B8
	public static int SpawnIndex { get; set; }

	// Token: 0x1700077D RID: 1917
	// (get) Token: 0x0600600C RID: 24588 RVA: 0x00221EC0 File Offset: 0x002200C0
	// (set) Token: 0x0600600D RID: 24589 RVA: 0x00221EC8 File Offset: 0x002200C8
	public static WorldSerialization Serialization { get; set; }

	// Token: 0x1700077E RID: 1918
	// (get) Token: 0x0600600E RID: 24590 RVA: 0x00221ED0 File Offset: 0x002200D0
	// (set) Token: 0x0600600F RID: 24591 RVA: 0x00221ED8 File Offset: 0x002200D8
	public static global::WorldConfig Config { get; set; }

	// Token: 0x1700077F RID: 1919
	// (get) Token: 0x06006010 RID: 24592 RVA: 0x00221EE0 File Offset: 0x002200E0
	public static string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (global::MapUploader.IsUploaded)
			{
				return global::MapUploader.OriginalName;
			}
			if (global::World.CanLoadFromUrl())
			{
				return Path.GetFileNameWithoutExtension(WWW.UnEscapeURL(global::World.Url));
			}
			return Application.loadedLevelName;
		}
	}

	// Token: 0x06006011 RID: 24593 RVA: 0x00221F0C File Offset: 0x0022010C
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetServerBrowserMapName()
	{
		if (global::MapUploader.IsUploaded)
		{
			return global::World.Name;
		}
		if (!global::World.CanLoadFromUrl())
		{
			return global::World.Name;
		}
		if (global::World.Name.StartsWith("proceduralmap."))
		{
			return "Procedural Map";
		}
		return "Custom Map";
	}

	// Token: 0x06006012 RID: 24594 RVA: 0x00221F44 File Offset: 0x00220144
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CanLoadFromUrl()
	{
		return !string.IsNullOrEmpty(global::World.Url);
	}

	// Token: 0x06006013 RID: 24595 RVA: 0x00221F54 File Offset: 0x00220154
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CanLoadFromDisk()
	{
		return File.Exists(global::World.MapFolderName + "/" + global::World.MapFileName);
	}

	// Token: 0x06006014 RID: 24596 RVA: 0x00221F70 File Offset: 0x00220170
	public static void CleanupOldFiles()
	{
		if (!Directory.Exists(global::World.MapFolderName))
		{
			return;
		}
		Regex regex1 = new Regex("proceduralmap\\.[0-9]+\\.[0-9]+\\.[0-9]+(_occlusion)*\\.(map|dat)");
		Regex regex2 = new Regex("\\.[0-9]+\\.[0-9]+\\." + 281.ToString() + "+(_occlusion)*\\.(map|dat)");
		Func<string, bool> <>9__1;
		string path;
		using (IEnumerator<string> enumerator = new string[]
		{
			"*.map",
			"*.dat"
		}.SelectMany(delegate(string ext)
		{
			IEnumerable<string> files = Directory.GetFiles(global::World.MapFolderName, ext);
			Func<string, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((string path) => regex1.IsMatch(path) && !regex2.IsMatch(path)));
			}
			return files.Where(predicate);
		}).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				path = enumerator.Current;
				try
				{
					File.Delete(path);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(ex.Message);
				}
			}
		}
	}

	// Token: 0x17000780 RID: 1920
	// (get) Token: 0x06006015 RID: 24597 RVA: 0x00222044 File Offset: 0x00220244
	public static string MapFileName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (global::MapUploader.IsUploaded)
			{
				return global::MapUploader.OriginalMapFileName;
			}
			if (global::World.CanLoadFromUrl())
			{
				return string.Format("{0}_{1}.map", global::World.Name, global::World.Url.MurmurHashUnsigned());
			}
			return string.Concat(new string[]
			{
				global::World.Name.Replace(" ", "").ToLower(),
				".",
				global::World.Size.ToString(),
				".",
				global::World.Seed.ToString(),
				".",
				281.ToString(),
				".map"
			});
		}
	}

	// Token: 0x17000781 RID: 1921
	// (get) Token: 0x06006016 RID: 24598 RVA: 0x002220FC File Offset: 0x002202FC
	public static string MapFolderName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ConVar.Server.rootFolder;
		}
	}

	// Token: 0x17000782 RID: 1922
	// (get) Token: 0x06006017 RID: 24599 RVA: 0x00222104 File Offset: 0x00220304
	public static string SaveFileName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (global::MapUploader.IsUploaded)
			{
				return global::MapUploader.OriginalSaveFileName;
			}
			if (global::World.CanLoadFromUrl())
			{
				return global::World.Name + "." + 281.ToString() + ".sav";
			}
			return string.Concat(new string[]
			{
				global::World.Name.Replace(" ", "").ToLower(),
				".",
				global::World.Size.ToString(),
				".",
				global::World.Seed.ToString(),
				".",
				281.ToString(),
				".sav"
			});
		}
	}

	// Token: 0x17000783 RID: 1923
	// (get) Token: 0x06006018 RID: 24600 RVA: 0x002221C0 File Offset: 0x002203C0
	public static string SaveFolderName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ConVar.Server.rootFolder;
		}
	}

	// Token: 0x06006019 RID: 24601 RVA: 0x002221C8 File Offset: 0x002203C8
	public static void InitSeed(int seed)
	{
		global::World.InitSeed((uint)seed);
	}

	// Token: 0x0600601A RID: 24602 RVA: 0x002221D0 File Offset: 0x002203D0
	public static void InitSeed(uint seed)
	{
		if (seed == 0U)
		{
			seed = global::World.SeedIdentifier().MurmurHashUnsigned() % 2147483647U;
		}
		if (seed == 0U)
		{
			seed = 123456U;
		}
		global::World.Seed = seed;
		ConVar.Server.seed = (int)seed;
	}

	// Token: 0x0600601B RID: 24603 RVA: 0x00222200 File Offset: 0x00220400
	private static string SeedIdentifier()
	{
		return string.Concat(new string[]
		{
			SystemInfo.deviceUniqueIdentifier,
			"_",
			281.ToString(),
			"_",
			ConVar.Server.identity
		});
	}

	// Token: 0x0600601C RID: 24604 RVA: 0x00222248 File Offset: 0x00220448
	public static void InitSalt(int salt)
	{
		global::World.InitSalt((uint)salt);
	}

	// Token: 0x0600601D RID: 24605 RVA: 0x00222250 File Offset: 0x00220450
	public static void InitSalt(uint salt)
	{
		if (salt == 0U)
		{
			salt = global::World.SaltIdentifier().MurmurHashUnsigned() % 2147483647U;
		}
		if (salt == 0U)
		{
			salt = 654321U;
		}
		global::World.Salt = salt;
		ConVar.Server.salt = (int)salt;
	}

	// Token: 0x0600601E RID: 24606 RVA: 0x00222280 File Offset: 0x00220480
	private static string SaltIdentifier()
	{
		return SystemInfo.deviceUniqueIdentifier + "_salt";
	}

	// Token: 0x0600601F RID: 24607 RVA: 0x00222294 File Offset: 0x00220494
	public static void InitSize(int size)
	{
		global::World.InitSize((uint)size);
	}

	// Token: 0x06006020 RID: 24608 RVA: 0x0022229C File Offset: 0x0022049C
	public static void InitSize(uint size)
	{
		if (size == 0U)
		{
			size = 4500U;
		}
		if (size < 1000U)
		{
			size = 1000U;
		}
		if (size > 6000U)
		{
			size = 6000U;
		}
		global::World.Size = size;
		ConVar.Server.worldsize = (int)size;
	}

	// Token: 0x06006021 RID: 24609 RVA: 0x002222D4 File Offset: 0x002204D4
	public static byte[] GetMap(string name)
	{
		MapData map = global::World.Serialization.GetMap(name);
		if (map == null)
		{
			return null;
		}
		return map.data;
	}

	// Token: 0x06006022 RID: 24610 RVA: 0x002222F8 File Offset: 0x002204F8
	public static int GetCachedHeightMapResolution()
	{
		return Mathf.RoundToInt(Mathf.Sqrt((float)(global::World.GetMap("height").Length / 2)));
	}

	// Token: 0x06006023 RID: 24611 RVA: 0x00222314 File Offset: 0x00220514
	public static int GetCachedSplatMapResolution()
	{
		return Mathf.RoundToInt(Mathf.Sqrt((float)(global::World.GetMap("splat").Length / 8)));
	}

	// Token: 0x06006024 RID: 24612 RVA: 0x00222330 File Offset: 0x00220530
	public static void AddMap(string name, byte[] data)
	{
		global::World.Serialization.AddMap(name, data);
	}

	// Token: 0x06006025 RID: 24613 RVA: 0x00222340 File Offset: 0x00220540
	public static void AddPrefab(string category, global::Prefab prefab, Vector3 position, Quaternion rotation, Vector3 scale)
	{
		global::World.Serialization.AddPrefab(category, prefab.ID, position, rotation, scale);
		if (!global::World.Cached)
		{
			rotation = Quaternion.Euler(rotation.eulerAngles);
			global::World.SpawnPrefab(category, prefab, position, rotation, scale);
		}
	}

	// Token: 0x06006026 RID: 24614 RVA: 0x00222378 File Offset: 0x00220578
	public static PathData PathListToPathData(global::PathList src)
	{
		return new PathData
		{
			name = src.Name,
			spline = src.Spline,
			start = src.Start,
			end = src.End,
			width = src.Width,
			innerPadding = src.InnerPadding,
			outerPadding = src.OuterPadding,
			innerFade = src.InnerFade,
			outerFade = src.OuterFade,
			randomScale = src.RandomScale,
			meshOffset = src.MeshOffset,
			terrainOffset = src.TerrainOffset,
			splat = src.Splat,
			topology = src.Topology,
			hierarchy = src.Hierarchy,
			nodes = global::World.VectorArrayToList(src.Path.Points)
		};
	}

	// Token: 0x06006027 RID: 24615 RVA: 0x00222454 File Offset: 0x00220654
	public static global::PathList PathDataToPathList(PathData src)
	{
		global::PathList pathList = new global::PathList(src.name, global::World.VectorListToArray(src.nodes));
		pathList.Spline = src.spline;
		pathList.Start = src.start;
		pathList.End = src.end;
		pathList.Width = src.width;
		pathList.InnerPadding = src.innerPadding;
		pathList.OuterPadding = src.outerPadding;
		pathList.InnerFade = src.innerFade;
		pathList.OuterFade = src.outerFade;
		pathList.RandomScale = src.randomScale;
		pathList.MeshOffset = src.meshOffset;
		pathList.TerrainOffset = src.terrainOffset;
		pathList.Splat = src.splat;
		pathList.Topology = src.topology;
		pathList.Hierarchy = src.hierarchy;
		pathList.Path.RecalculateTangents();
		return pathList;
	}

	// Token: 0x06006028 RID: 24616 RVA: 0x0022252C File Offset: 0x0022072C
	public static Vector3[] VectorListToArray(List<VectorData> src)
	{
		Vector3[] array = new Vector3[src.Count];
		for (int i = 0; i < array.Length; i++)
		{
			VectorData vectorData = src[i];
			array[i] = new Vector3
			{
				x = vectorData.x,
				y = vectorData.y,
				z = vectorData.z
			};
		}
		return array;
	}

	// Token: 0x06006029 RID: 24617 RVA: 0x00222594 File Offset: 0x00220794
	public static List<VectorData> VectorArrayToList(Vector3[] src)
	{
		List<VectorData> list = new List<VectorData>(src.Length);
		foreach (Vector3 vector in src)
		{
			list.Add(new VectorData
			{
				x = vector.x,
				y = vector.y,
				z = vector.z
			});
		}
		return list;
	}

	// Token: 0x0600602A RID: 24618 RVA: 0x002225F8 File Offset: 0x002207F8
	public static IEnumerable<global::PathList> GetPaths(string name)
	{
		return from p in global::World.Serialization.GetPaths(name)
		select global::World.PathDataToPathList(p);
	}

	// Token: 0x0600602B RID: 24619 RVA: 0x0022262C File Offset: 0x0022082C
	public static void AddPaths(IEnumerable<global::PathList> paths)
	{
		foreach (global::PathList path in paths)
		{
			global::World.AddPath(path);
		}
	}

	// Token: 0x0600602C RID: 24620 RVA: 0x00222674 File Offset: 0x00220874
	public static void AddPath(global::PathList path)
	{
		global::World.Serialization.AddPath(global::World.PathListToPathData(path));
	}

	// Token: 0x0600602D RID: 24621 RVA: 0x00222688 File Offset: 0x00220888
	public static IEnumerator Spawn(float deltaTime, Action<string> statusFunction = null, CancellationToken ct = default(CancellationToken))
	{
		FileSystemBackend backend = FileSystem.Backend;
		AssetBundleBackend assetBundleBackend = backend as AssetBundleBackend;
		if (assetBundleBackend != null)
		{
			HashSet<string> prefabPaths = (from p in global::World.Serialization.world.prefabs
			select global::StringPool.Get(p.id)).ToHashSet(StringComparer.OrdinalIgnoreCase);
			List<string> requiredAssetScenes = assetBundleBackend.GetRequiredAssetScenesForPrefabs(prefabPaths);
			IEnumerator loading = assetBundleBackend.LoadAssetScenes(requiredAssetScenes);
			bool wantsCancel = false;
			float lastProgress = 0f;
			while (loading.MoveNext())
			{
				if (!wantsCancel && ct.IsCancellationRequested)
				{
					wantsCancel = true;
					UnityEngine.Debug.LogWarning("Cancel was requested but must wait for asset scenes to finish loading");
				}
				float assetSceneProgress = assetBundleBackend.GetAssetSceneProgress(requiredAssetScenes);
				if (!Mathf.Approximately(assetSceneProgress, lastProgress))
				{
					lastProgress = assetSceneProgress;
					global::World.Status(statusFunction, string.Format("Loading World Prefabs {0:0.0}%", assetSceneProgress * 100f), Array.Empty<object>());
				}
				yield return loading.Current;
			}
			requiredAssetScenes = null;
			loading = null;
		}
		Stopwatch sw = Stopwatch.StartNew();
		int num;
		for (int i = 0; i < global::World.Serialization.world.prefabs.Count; i = num + 1)
		{
			if (ct.IsCancellationRequested)
			{
				yield break;
			}
			if (sw.Elapsed.TotalSeconds > (double)deltaTime || i == 0 || i == global::World.Serialization.world.prefabs.Count - 1)
			{
				global::World.Status(statusFunction, "Spawning World ({0}/{1})", i + 1, global::World.Serialization.world.prefabs.Count);
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				sw.Reset();
				sw.Start();
			}
			global::World.SpawnPrefabData(global::World.Serialization.world.prefabs[i]);
			num = i;
		}
		yield break;
	}

	// Token: 0x0600602E RID: 24622 RVA: 0x002226A8 File Offset: 0x002208A8
	public static void Spawn(Bounds? prefabBounds)
	{
		for (int i = 0; i < global::World.Serialization.world.prefabs.Count; i++)
		{
			PrefabData prefabData = global::World.Serialization.world.prefabs[i];
			if (prefabBounds == null || prefabBounds.Value.Contains(prefabData.position))
			{
				global::World.SpawnPrefabData(prefabData);
			}
		}
	}

	// Token: 0x0600602F RID: 24623 RVA: 0x00222718 File Offset: 0x00220918
	public static void Spawn(string category, string folder = null)
	{
		for (int i = global::World.SpawnIndex; i < global::World.Serialization.world.prefabs.Count; i++)
		{
			PrefabData prefabData = global::World.Serialization.world.prefabs[i];
			if (prefabData.category != category)
			{
				break;
			}
			string text = global::StringPool.Get(prefabData.id);
			if (!string.IsNullOrEmpty(folder) && !text.StartsWith(folder))
			{
				break;
			}
			global::World.SpawnPrefabData(prefabData);
			global::World.SpawnIndex++;
		}
	}

	// Token: 0x06006030 RID: 24624 RVA: 0x0022279C File Offset: 0x0022099C
	public static void Spawn(string category, string[] folders)
	{
		for (int i = global::World.SpawnIndex; i < global::World.Serialization.world.prefabs.Count; i++)
		{
			PrefabData prefabData = global::World.Serialization.world.prefabs[i];
			if (prefabData.category != category)
			{
				break;
			}
			string str = global::StringPool.Get(prefabData.id);
			if (folders != null && !str.StartsWithAny(folders))
			{
				break;
			}
			global::World.SpawnPrefabData(prefabData);
			global::World.SpawnIndex++;
		}
	}

	// Token: 0x06006031 RID: 24625 RVA: 0x0022281C File Offset: 0x00220A1C
	private static void SpawnPrefabData(PrefabData prefab)
	{
		global::StringPool.Get(prefab.id);
		uint id = prefab.id;
		global::World.SpawnPrefab(prefab.category, global::Prefab.Load(id, null, null), prefab.position, prefab.rotation, prefab.scale);
	}

	// Token: 0x06006032 RID: 24626 RVA: 0x00222870 File Offset: 0x00220A70
	private static void SpawnPrefab(string category, global::Prefab prefab, Vector3 position, Quaternion rotation, Vector3 scale)
	{
		if (prefab == null || !prefab.Object)
		{
			return;
		}
		global::World.spawnTimer.Restart();
		if (!global::World.Cached)
		{
			prefab.ApplyTerrainPlacements(position, rotation, scale);
			prefab.ApplyTerrainModifiers(position, rotation, scale);
		}
		GameObject gameObject = prefab.Spawn(position, rotation, scale, true);
		global::World.TrackSpawnedPrefab(category, gameObject);
		Interface.CallHook("OnWorldPrefabSpawned", gameObject, category);
		global::World.spawnTimer.Stop();
		global::World.spawnTimings.Add(new global::World.SpawnTiming
		{
			category = category,
			prefab = prefab,
			position = position,
			rotation = rotation,
			scale = scale,
			time = global::World.spawnTimer.Elapsed
		});
	}

	// Token: 0x06006033 RID: 24627 RVA: 0x0022292C File Offset: 0x00220B2C
	public static void TrackSpawnedPrefab(string category, GameObject instance)
	{
		if (string.IsNullOrEmpty(category) || instance == null)
		{
			return;
		}
		HashSet<GameObject> hashSet;
		if (!global::World.SpawnedPrefabs.TryGetValue(category, out hashSet))
		{
			hashSet = new HashSet<GameObject>();
			global::World.SpawnedPrefabs[category] = hashSet;
		}
		hashSet.Add(instance);
	}

	// Token: 0x06006034 RID: 24628 RVA: 0x00222974 File Offset: 0x00220B74
	private static void Status(Action<string> statusFunction, string status, object obj1)
	{
		if (statusFunction != null)
		{
			statusFunction(string.Format(status, obj1));
		}
	}

	// Token: 0x06006035 RID: 24629 RVA: 0x00222988 File Offset: 0x00220B88
	private static void Status(Action<string> statusFunction, string status, object obj1, object obj2)
	{
		if (statusFunction != null)
		{
			statusFunction(string.Format(status, obj1, obj2));
		}
	}

	// Token: 0x06006036 RID: 24630 RVA: 0x0022299C File Offset: 0x00220B9C
	private static void Status(Action<string> statusFunction, string status, object obj1, object obj2, object obj3)
	{
		if (statusFunction != null)
		{
			statusFunction(string.Format(status, obj1, obj2, obj3));
		}
	}

	// Token: 0x06006037 RID: 24631 RVA: 0x002229B4 File Offset: 0x00220BB4
	private static void Status(Action<string> statusFunction, string status, params object[] objs)
	{
		if (statusFunction != null)
		{
			statusFunction(string.Format(status, objs));
		}
	}

	// Token: 0x06006038 RID: 24632 RVA: 0x002229C8 File Offset: 0x00220BC8
	public static IEnumerable<global::World.SpawnTiming> GetSpawnTimings()
	{
		return global::World.spawnTimings;
	}

	// Token: 0x06006039 RID: 24633 RVA: 0x002229D0 File Offset: 0x00220BD0
	public static void ResetTiming()
	{
		global::World.spawnTimings.Clear();
	}

	// Token: 0x04004F1F RID: 20255
	private static uint _size;

	// Token: 0x04004F2C RID: 20268
	public static readonly Dictionary<string, HashSet<GameObject>> SpawnedPrefabs = new Dictionary<string, HashSet<GameObject>>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04004F2D RID: 20269
	private static Stopwatch spawnTimer = new Stopwatch();

	// Token: 0x04004F2E RID: 20270
	private static List<global::World.SpawnTiming> spawnTimings = new List<global::World.SpawnTiming>();

	// Token: 0x02000D67 RID: 3431
	public struct SpawnTiming
	{
		// Token: 0x04004F2F RID: 20271
		public string category;

		// Token: 0x04004F30 RID: 20272
		public global::Prefab prefab;

		// Token: 0x04004F31 RID: 20273
		public Vector3 position;

		// Token: 0x04004F32 RID: 20274
		public Quaternion rotation;

		// Token: 0x04004F33 RID: 20275
		public Vector3 scale;

		// Token: 0x04004F34 RID: 20276
		public TimeSpan time;
	}
}
