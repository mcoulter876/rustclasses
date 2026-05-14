using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using Rust.Ai;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000516 RID: 1302
public static class NavMeshTools
{
	// Token: 0x06003CD6 RID: 15574 RVA: 0x001745E4 File Offset: 0x001727E4
	public static IEnumerator CollectSourcesAsync(Bounds bounds, int mask, NavMeshCollectGeometry geometry, int area, bool useBakedTerrainMesh, int cellSize, List<NavMeshBuildSource> sources, Action<List<NavMeshBuildSource>> append, Action callback, Transform customNavMeshDataRoot, HashSet<Transform> ignoreRoots = null)
	{
		global::NavMeshTools.<CollectSourcesAsync>d__0 <CollectSourcesAsync>d__ = new global::NavMeshTools.<CollectSourcesAsync>d__0(0);
		<CollectSourcesAsync>d__.bounds = bounds;
		<CollectSourcesAsync>d__.mask = mask;
		<CollectSourcesAsync>d__.geometry = geometry;
		<CollectSourcesAsync>d__.area = area;
		<CollectSourcesAsync>d__.useBakedTerrainMesh = useBakedTerrainMesh;
		<CollectSourcesAsync>d__.cellSize = cellSize;
		<CollectSourcesAsync>d__.sources = sources;
		<CollectSourcesAsync>d__.append = append;
		<CollectSourcesAsync>d__.callback = callback;
		<CollectSourcesAsync>d__.customNavMeshDataRoot = customNavMeshDataRoot;
		<CollectSourcesAsync>d__.ignoreRoots = ignoreRoots;
		return <CollectSourcesAsync>d__;
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x0017464C File Offset: 0x0017284C
	public static IEnumerator CollectSourcesAsync(IEnumerable<GameObject> roots, int mask, NavMeshCollectGeometry geometry, int area, List<NavMeshBuildSource> sources, Action<List<NavMeshBuildSource>> append, Action callback)
	{
		while (!ConVar.AI.move && !Rust.Ai.AiManager.nav_wait)
		{
			yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		Debug.Log("Starting Navmesh Source Collecting");
		List<NavMeshBuildMarkup> markups = new List<NavMeshBuildMarkup>();
		List<NavMeshBuildSource> list = new List<NavMeshBuildSource>();
		foreach (GameObject gameObject in roots)
		{
			if (!(gameObject == null))
			{
				NavMeshBuilder.CollectSources(gameObject.transform, mask, geometry, area, markups, list);
				foreach (NavMeshBuildSource item in list)
				{
					sources.Add(item);
				}
			}
		}
		if (append != null)
		{
			append(sources);
		}
		Debug.Log(string.Format("Navmesh Source Collecting took {0:0.00} seconds", UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup));
		if (callback != null)
		{
			callback();
		}
		yield break;
	}
}
