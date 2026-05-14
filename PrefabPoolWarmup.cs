using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x020012E2 RID: 4834
public class PrefabPoolWarmup
{
	// Token: 0x060070CC RID: 28876 RVA: 0x0027F208 File Offset: 0x0027D408
	public static void Run(string filter = null, int countOverride = 0)
	{
		if (Rust.Application.isLoadingPrefabs)
		{
			return;
		}
		Rust.Application.isLoadingPrefabs = true;
		string[] assetList = global::PrefabPoolWarmup.GetAssetList();
		if (string.IsNullOrEmpty(filter))
		{
			for (int i = 0; i < assetList.Length; i++)
			{
				global::PrefabPoolWarmup.PrefabWarmup(assetList[i], countOverride);
			}
		}
		else
		{
			foreach (string text in assetList)
			{
				if (text.Contains(filter, CompareOptions.IgnoreCase))
				{
					global::PrefabPoolWarmup.PrefabWarmup(text, countOverride);
				}
			}
		}
		Rust.Application.isLoadingPrefabs = false;
	}

	// Token: 0x060070CD RID: 28877 RVA: 0x0027F274 File Offset: 0x0027D474
	public static IEnumerator Run(float deltaTime, Action<string> statusFunction = null, string format = null, CancellationToken ct = default(CancellationToken))
	{
		if (UnityEngine.Application.isEditor)
		{
			yield break;
		}
		if (Rust.Application.isLoadingPrefabs)
		{
			yield break;
		}
		if (!ConVar.Pool.prewarm)
		{
			yield break;
		}
		Rust.Application.isLoadingPrefabs = true;
		string[] prewarmAssets = global::PrefabPoolWarmup.GetAssetList();
		global::Timing timer = new global::Timing("prefab_warmup");
		Stopwatch sw = Stopwatch.StartNew();
		int num;
		for (int i = 0; i < prewarmAssets.Length; i = num + 1)
		{
			if (ct.IsCancellationRequested)
			{
				Rust.Application.isLoadingPrefabs = false;
				yield break;
			}
			if (sw.Elapsed.TotalSeconds > (double)deltaTime || i == 0 || i == prewarmAssets.Length - 1)
			{
				if (statusFunction != null)
				{
					statusFunction(string.Format((format != null) ? format : "{0}/{1}", i + 1, prewarmAssets.Length));
				}
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
				sw.Reset();
				sw.Start();
			}
			global::PrefabPoolWarmup.PrefabWarmup(prewarmAssets[i], 0);
			num = i;
		}
		timer.End();
		Rust.Application.isLoadingPrefabs = false;
		yield break;
	}

	// Token: 0x060070CE RID: 28878 RVA: 0x0027F298 File Offset: 0x0027D498
	public static string[] GetAssetList()
	{
		return (from x in global::GameManifest.Current.prefabProperties
		where x.pool && FileSystem.HasAsset(x.name)
		select x.name).ToArray<string>();
	}

	// Token: 0x060070CF RID: 28879 RVA: 0x0027F2FC File Offset: 0x0027D4FC
	private static void PrefabWarmup(string path, int countOverride = 0)
	{
		if (!string.IsNullOrEmpty(path))
		{
			GameObject gameObject = global::GameManager.server.FindPrefab(path);
			if (gameObject != null && gameObject.SupportsPooling())
			{
				int num = gameObject.GetComponent<global::Poolable>().ServerCount;
				List<GameObject> list = new List<GameObject>();
				if (num > 0 && countOverride > 0)
				{
					num = countOverride;
				}
				for (int i = 0; i < num; i++)
				{
					list.Add(global::GameManager.server.CreatePrefab(path, true));
				}
				for (int j = 0; j < num; j++)
				{
					global::GameManager.server.Retire(list[j]);
				}
			}
		}
	}
}
