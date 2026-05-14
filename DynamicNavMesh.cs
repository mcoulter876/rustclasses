using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Rust;
using Rust.Ai;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200050F RID: 1295
public class DynamicNavMesh : SingletonComponent<global::DynamicNavMesh>, IServerComponent
{
	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x06003CAF RID: 15535 RVA: 0x001737B0 File Offset: 0x001719B0
	public bool IsBuilding
	{
		get
		{
			return !this.HasBuildOperationStarted || this.BuildingOperation != null;
		}
	}

	// Token: 0x06003CB0 RID: 15536 RVA: 0x001737C8 File Offset: 0x001719C8
	private void OnEnable()
	{
		this.agentTypeId = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex).agentTypeID;
		this.NavMeshData = new NavMeshData(this.agentTypeId);
		this.sources = new List<NavMeshBuildSource>();
		this.defaultArea = NavMesh.GetAreaFromName(this.DefaultAreaName);
		base.InvokeRepeating(new Action(this.FinishBuildingNavmesh), 0f, 1f);
	}

	// Token: 0x06003CB1 RID: 15537 RVA: 0x00173838 File Offset: 0x00171A38
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		base.CancelInvoke(new Action(this.FinishBuildingNavmesh));
		this.NavMeshDataInstance.Remove();
	}

	// Token: 0x06003CB2 RID: 15538 RVA: 0x00173860 File Offset: 0x00171A60
	[ContextMenu("Update Nav Mesh")]
	public void UpdateNavMeshAsync()
	{
		if (this.HasBuildOperationStarted)
		{
			return;
		}
		if (Rust.Ai.AiManager.nav_disable)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		UnityEngine.Debug.Log("Starting Navmesh Build with " + this.sources.Count.ToString() + " sources");
		NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex);
		settingsByIndex.overrideVoxelSize = true;
		settingsByIndex.voxelSize *= 2f;
		this.BuildingOperation = NavMeshBuilder.UpdateNavMeshDataAsync(this.NavMeshData, settingsByIndex, this.sources, this.Bounds);
		this.BuildTimer.Reset();
		this.BuildTimer.Start();
		this.HasBuildOperationStarted = true;
		float num = Time.realtimeSinceStartup - realtimeSinceStartup;
		if (num > 0.1f)
		{
			UnityEngine.Debug.LogWarning("Calling UpdateNavMesh took " + num.ToString());
		}
	}

	// Token: 0x06003CB3 RID: 15539 RVA: 0x00173934 File Offset: 0x00171B34
	public IEnumerator UpdateNavMeshAndWait()
	{
		if (this.HasBuildOperationStarted)
		{
			yield break;
		}
		if (Rust.Ai.AiManager.nav_disable)
		{
			yield break;
		}
		this.HasBuildOperationStarted = false;
		this.Bounds.size = global::TerrainMeta.Size;
		NavMesh.pathfindingIterationsPerFrame = Rust.Ai.AiManager.pathfindingIterationsPerFrame;
		IEnumerator enumerator = global::NavMeshTools.CollectSourcesAsync(this.Bounds, this.LayerMask, this.NavMeshCollectGeometry, this.defaultArea, global::DynamicNavMesh.use_baked_terrain_mesh, this.AsyncTerrainNavMeshBakeCellSize, this.sources, new Action<List<NavMeshBuildSource>>(this.AppendModifierVolumes), new Action(this.UpdateNavMeshAsync), null, this.IgnoreRoots);
		if (Rust.Ai.AiManager.nav_wait)
		{
			yield return enumerator;
		}
		else
		{
			base.StartCoroutine(enumerator);
		}
		if (!Rust.Ai.AiManager.nav_wait)
		{
			UnityEngine.Debug.Log("nav_wait is false, so we're not waiting for the navmesh to finish generating. This might cause your server to sputter while it's generating.");
			yield break;
		}
		int lastPct = 0;
		while (!this.HasBuildOperationStarted)
		{
			yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.25f);
		}
		while (this.BuildingOperation != null)
		{
			int num = (int)(this.BuildingOperation.progress * 100f);
			if (lastPct != num)
			{
				UnityEngine.Debug.LogFormat("{0}%", new object[]
				{
					num
				});
				lastPct = num;
			}
			yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.25f);
			this.FinishBuildingNavmesh();
		}
		yield break;
	}

	// Token: 0x06003CB4 RID: 15540 RVA: 0x00173944 File Offset: 0x00171B44
	private void AppendModifierVolumes(List<NavMeshBuildSource> sources)
	{
		foreach (NavMeshModifierVolume navMeshModifierVolume in NavMeshModifierVolume.activeModifiers)
		{
			if ((this.LayerMask & 1 << navMeshModifierVolume.gameObject.layer) != 0 && navMeshModifierVolume.AffectsAgentType(this.agentTypeId))
			{
				Vector3 pos = navMeshModifierVolume.transform.TransformPoint(navMeshModifierVolume.center);
				Vector3 lossyScale = navMeshModifierVolume.transform.lossyScale;
				Vector3 size = new Vector3(navMeshModifierVolume.size.x * Mathf.Abs(lossyScale.x), navMeshModifierVolume.size.y * Mathf.Abs(lossyScale.y), navMeshModifierVolume.size.z * Mathf.Abs(lossyScale.z));
				sources.Add(new NavMeshBuildSource
				{
					shape = NavMeshBuildSourceShape.ModifierBox,
					transform = Matrix4x4.TRS(pos, navMeshModifierVolume.transform.rotation, Vector3.one),
					size = size,
					area = navMeshModifierVolume.area
				});
			}
		}
	}

	// Token: 0x06003CB5 RID: 15541 RVA: 0x00173A88 File Offset: 0x00171C88
	public void FinishBuildingNavmesh()
	{
		if (this.BuildingOperation == null)
		{
			return;
		}
		if (!this.BuildingOperation.isDone)
		{
			return;
		}
		if (!this.NavMeshDataInstance.valid)
		{
			this.NavMeshDataInstance = NavMesh.AddNavMeshData(this.NavMeshData);
		}
		UnityEngine.Debug.Log(string.Format("Navmesh Build took {0:0.00} seconds", this.BuildTimer.Elapsed.TotalSeconds));
		this.BuildingOperation = null;
	}

	// Token: 0x040027B4 RID: 10164
	public int NavMeshAgentTypeIndex;

	// Token: 0x040027B5 RID: 10165
	[Tooltip("The default area associated with the NavMeshAgent index.")]
	public string DefaultAreaName = "Walkable";

	// Token: 0x040027B6 RID: 10166
	public int AsyncTerrainNavMeshBakeCellSize = 80;

	// Token: 0x040027B7 RID: 10167
	public int AsyncTerrainNavMeshBakeCellHeight = 100;

	// Token: 0x040027B8 RID: 10168
	public Bounds Bounds;

	// Token: 0x040027B9 RID: 10169
	public NavMeshData NavMeshData;

	// Token: 0x040027BA RID: 10170
	public NavMeshDataInstance NavMeshDataInstance;

	// Token: 0x040027BB RID: 10171
	public LayerMask LayerMask;

	// Token: 0x040027BC RID: 10172
	public NavMeshCollectGeometry NavMeshCollectGeometry;

	// Token: 0x040027BD RID: 10173
	[ServerVar]
	public static bool use_baked_terrain_mesh;

	// Token: 0x040027BE RID: 10174
	private List<NavMeshBuildSource> sources;

	// Token: 0x040027BF RID: 10175
	private AsyncOperation BuildingOperation;

	// Token: 0x040027C0 RID: 10176
	private bool HasBuildOperationStarted;

	// Token: 0x040027C1 RID: 10177
	private Stopwatch BuildTimer = new Stopwatch();

	// Token: 0x040027C2 RID: 10178
	private int defaultArea;

	// Token: 0x040027C3 RID: 10179
	private int agentTypeId;

	// Token: 0x040027C4 RID: 10180
	public HashSet<Transform> IgnoreRoots = new HashSet<Transform>();
}
