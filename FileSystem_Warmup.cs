using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000735 RID: 1845
public class FileSystem_Warmup : MonoBehaviour
{
	// Token: 0x060043D5 RID: 17365 RVA: 0x0019709C File Offset: 0x0019529C
	public static IEnumerable<ValueTuple<string, TimeSpan>> GetWarmupTimes()
	{
		return global::FileSystem_Warmup.warmupTimes;
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x001970A4 File Offset: 0x001952A4
	public static void Run()
	{
		if (!global::FileSystem_Warmup.run)
		{
			return;
		}
		AssetBundleBackend assetBundleBackend = FileSystem.Backend as AssetBundleBackend;
		if (assetBundleBackend != null && assetBundleBackend.GetAssetSceneProgress() < 1f)
		{
			UnityEngine.Debug.LogError("Cannot run synchronous asset warmup until all asset scenes are finished loading");
			return;
		}
		List<string> assetList = global::FileSystem_Warmup.GetAssetList();
		for (int i = 0; i < assetList.Count; i++)
		{
			global::FileSystem_Warmup.PrefabWarmup(assetList[i]);
		}
		global::FileSystem_Warmup.run = false;
	}

	// Token: 0x060043D7 RID: 17367 RVA: 0x00197108 File Offset: 0x00195308
	public static IEnumerator Run(Action<string> statusFunction, string format = null, CancellationToken ct = default(CancellationToken))
	{
		if (!global::FileSystem_Warmup.run)
		{
			yield break;
		}
		FileSystemBackend backend = FileSystem.Backend;
		AssetBundleBackend assetBundleBackend = backend as AssetBundleBackend;
		if (assetBundleBackend != null)
		{
			float lastProgress = 0f;
			while (!ct.IsCancellationRequested)
			{
				float assetSceneProgress = assetBundleBackend.GetAssetSceneProgress();
				if (assetSceneProgress >= 1f)
				{
					break;
				}
				if (!Mathf.Approximately(assetSceneProgress, lastProgress))
				{
					lastProgress = assetSceneProgress;
					if (statusFunction != null)
					{
						statusFunction(string.Format("Loading Game Prefabs {0:0.0}%", assetSceneProgress * 100f));
					}
				}
				yield return null;
			}
		}
		global::Timing timer = new global::Timing("asset_warmup");
		List<string> assetList = global::FileSystem_Warmup.GetAssetList();
		yield return global::FileSystem_Warmup.RunForAssets(assetList, statusFunction, format, ct);
		timer.End();
		global::FileSystem_Warmup.run = false;
		yield break;
	}

	// Token: 0x060043D8 RID: 17368 RVA: 0x00197128 File Offset: 0x00195328
	public static IEnumerator RunForAssets(List<string> assetList, Action<string> statusFunction, string format = null, CancellationToken ct = default(CancellationToken))
	{
		if (assetList.Count == 0)
		{
			yield break;
		}
		Stopwatch sw = Stopwatch.StartNew();
		int i = 0;
		while (i < assetList.Count && !ct.IsCancellationRequested)
		{
			if (sw.Elapsed.TotalSeconds > (double)global::FileSystem_Warmup.CalculateFrameBudget() || i == 0 || i == assetList.Count - 1)
			{
				if (statusFunction != null)
				{
					statusFunction(string.Format((format != null) ? format : "{0}/{1}", i + 1, assetList.Count));
				}
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				sw.Restart();
			}
			global::FileSystem_Warmup.PrefabWarmup(assetList[i]);
			int num = i;
			i = num + 1;
		}
		yield break;
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x0019714C File Offset: 0x0019534C
	private static float CalculateFrameBudget()
	{
		return 2f;
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x00197154 File Offset: 0x00195354
	private static bool ShouldIgnore(string path)
	{
		for (int i = 0; i < global::FileSystem_Warmup.ExcludeFilter.Length; i++)
		{
			if (path.Contains(global::FileSystem_Warmup.ExcludeFilter[i], CompareOptions.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060043DB RID: 17371 RVA: 0x0019718C File Offset: 0x0019538C
	private static List<string> GetAssetList()
	{
		AssetBundleBackend assetBundleBackend = FileSystem.Backend as AssetBundleBackend;
		if (assetBundleBackend == null)
		{
			return new List<string>();
		}
		return (from t in assetBundleBackend.GetAssetScenePrefabs(AssetSceneManifest.Current.AutoLoadScenes)
		where !global::FileSystem_Warmup.ShouldIgnore(t.Item1)
		select t.Item1).ToList<string>();
	}

	// Token: 0x060043DC RID: 17372 RVA: 0x0019720C File Offset: 0x0019540C
	private static void PrefabWarmup(string path)
	{
		global::FileSystem_Warmup.warmupTimer.Restart();
		global::GameManager.server.FindPrefab(path);
		global::FileSystem_Warmup.warmupTimer.Stop();
		global::FileSystem_Warmup.warmupTimes.Add(ValueTuple.Create<string, TimeSpan>(path, global::FileSystem_Warmup.warmupTimer.Elapsed));
	}

	// Token: 0x0400314B RID: 12619
	private static List<ValueTuple<string, TimeSpan>> warmupTimes = new List<ValueTuple<string, TimeSpan>>();

	// Token: 0x0400314C RID: 12620
	private static bool run = true;

	// Token: 0x0400314D RID: 12621
	private static string[] ExcludeFilter = new string[]
	{
		"/bundled/prefabs/autospawn/monument",
		"/bundled/prefabs/autospawn/mountain",
		"/bundled/prefabs/autospawn/canyon",
		"/bundled/prefabs/autospawn/decor",
		"/bundled/prefabs/autospawn/tunnel",
		"/bundled/prefabs/remapped",
		"/bundled/prefabs/navmesh",
		"/content/ui/",
		"/prefabs/ui/",
		"/prefabs/world/",
		"/prefabs/system/",
		"/standard assets/",
		"/third party/"
	};

	// Token: 0x0400314E RID: 12622
	private static Stopwatch warmupTimer = new Stopwatch();
}
