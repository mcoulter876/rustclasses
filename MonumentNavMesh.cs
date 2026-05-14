using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Rust;
using Rust.Ai;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000514 RID: 1300
public class MonumentNavMesh : FacepunchBehaviour, IServerComponent
{
	// Token: 0x06003CC5 RID: 15557 RVA: 0x00173F58 File Offset: 0x00172158
	public Bounds GetBounds()
	{
		Bounds result = new Bounds(this.Bounds.center, this.Bounds.size);
		if (this.offsetBoundsByCenterPoint)
		{
			result.center = base.transform.TransformPoint(this.Bounds.center);
		}
		else
		{
			result.center = base.transform.position;
		}
		return result;
	}

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x00173FBC File Offset: 0x001721BC
	public bool IsBuilding
	{
		get
		{
			return !this.HasBuildOperationStarted || this.BuildingOperation != null;
		}
	}

	// Token: 0x06003CC7 RID: 15559 RVA: 0x00173FD4 File Offset: 0x001721D4
	private void OnEnable()
	{
		this.agentTypeId = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex).agentTypeID;
		this.NavMeshData = new NavMeshData(this.agentTypeId);
		this.sources = new List<NavMeshBuildSource>();
		this.defaultArea = NavMesh.GetAreaFromName(this.DefaultAreaName);
		base.InvokeRepeating(new Action(this.FinishBuildingNavmesh), 0f, 1f);
	}

	// Token: 0x06003CC8 RID: 15560 RVA: 0x00174044 File Offset: 0x00172244
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		base.CancelInvoke(new Action(this.FinishBuildingNavmesh));
		this.NavMeshDataInstance.Remove();
	}

	// Token: 0x06003CC9 RID: 15561 RVA: 0x0017406C File Offset: 0x0017226C
	[ContextMenu("Update Monument Nav Mesh")]
	public void UpdateNavMeshAsync()
	{
		if (this.HasBuildOperationStarted)
		{
			return;
		}
		if (Rust.Ai.AiManager.nav_disable || !ConVar.AI.npc_enable)
		{
			return;
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		UnityEngine.Debug.Log("Starting Monument Navmesh Build with " + this.sources.Count.ToString() + " sources");
		NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex);
		settingsByIndex.overrideVoxelSize = true;
		settingsByIndex.voxelSize *= this.NavmeshResolutionModifier;
		this.BuildingOperation = NavMeshBuilder.UpdateNavMeshDataAsync(this.NavMeshData, settingsByIndex, this.sources, this.GetBounds());
		this.BuildTimer.Reset();
		this.BuildTimer.Start();
		this.HasBuildOperationStarted = true;
		float num = UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup;
		if (num > 0.1f)
		{
			UnityEngine.Debug.LogWarning("Calling UpdateNavMesh took " + num.ToString());
		}
		if (this.shouldNotifyAIZones)
		{
			this.NotifyInformationZonesOfCompletion();
		}
	}

	// Token: 0x06003CCA RID: 15562 RVA: 0x00174158 File Offset: 0x00172358
	public IEnumerator UpdateNavMeshAndWait()
	{
		if (this.HasBuildOperationStarted)
		{
			yield break;
		}
		if (Rust.Ai.AiManager.nav_disable || !ConVar.AI.npc_enable)
		{
			yield break;
		}
		this.HasBuildOperationStarted = false;
		if (!this.overrideAutoBounds)
		{
			this.Bounds.size = new Vector3((float)(this.CellSize * this.CellCount), (float)this.Height, (float)(this.CellSize * this.CellCount));
		}
		IEnumerator enumerator = global::NavMeshTools.CollectSourcesAsync(this.GetBounds(), this.LayerMask, this.NavMeshCollectGeometry, this.defaultArea, global::MonumentNavMesh.use_baked_terrain_mesh && !this.forceCollectTerrain && !this.IgnoreTerrain, this.CellSize, this.sources, new Action<List<NavMeshBuildSource>>(this.AppendModifierVolumes), new Action(this.UpdateNavMeshAsync), this.CustomNavMeshRoot, null);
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

	// Token: 0x06003CCB RID: 15563 RVA: 0x00174168 File Offset: 0x00172368
	public void NotifyInformationZonesOfCompletion()
	{
		foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
		{
			aiinformationZone.NavmeshBuildingComplete();
		}
	}

	// Token: 0x06003CCC RID: 15564 RVA: 0x001741B8 File Offset: 0x001723B8
	private void AppendModifierVolumes(List<NavMeshBuildSource> sources)
	{
		foreach (NavMeshModifierVolume navMeshModifierVolume in NavMeshModifierVolume.activeModifiers)
		{
			if ((this.LayerMask & 1 << navMeshModifierVolume.gameObject.layer) != 0 && navMeshModifierVolume.AffectsAgentType(this.agentTypeId))
			{
				Vector3 vector = navMeshModifierVolume.transform.TransformPoint(navMeshModifierVolume.center);
				if (this.GetBounds().Contains(vector))
				{
					Vector3 lossyScale = navMeshModifierVolume.transform.lossyScale;
					Vector3 size = new Vector3(navMeshModifierVolume.size.x * Mathf.Abs(lossyScale.x), navMeshModifierVolume.size.y * Mathf.Abs(lossyScale.y), navMeshModifierVolume.size.z * Mathf.Abs(lossyScale.z));
					sources.Add(new NavMeshBuildSource
					{
						shape = NavMeshBuildSourceShape.ModifierBox,
						transform = Matrix4x4.TRS(vector, navMeshModifierVolume.transform.rotation, Vector3.one),
						size = size,
						area = navMeshModifierVolume.area
					});
				}
			}
		}
	}

	// Token: 0x06003CCD RID: 15565 RVA: 0x00174314 File Offset: 0x00172514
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
		UnityEngine.Debug.Log(string.Format("Monument Navmesh Build took {0:0.00} seconds", this.BuildTimer.Elapsed.TotalSeconds));
		this.BuildingOperation = null;
	}

	// Token: 0x040027CB RID: 10187
	public int NavMeshAgentTypeIndex;

	// Token: 0x040027CC RID: 10188
	[Tooltip("The default area associated with the NavMeshAgent index.")]
	public string DefaultAreaName = "HumanNPC";

	// Token: 0x040027CD RID: 10189
	[Tooltip("How many cells to use squared")]
	public int CellCount = 1;

	// Token: 0x040027CE RID: 10190
	[Tooltip("The size of each cell for async object gathering")]
	public int CellSize = 80;

	// Token: 0x040027CF RID: 10191
	public int Height = 100;

	// Token: 0x040027D0 RID: 10192
	public float NavmeshResolutionModifier = 0.5f;

	// Token: 0x040027D1 RID: 10193
	[Tooltip("Use the bounds specified in editor instead of generating it from cellsize * cellcount")]
	public bool overrideAutoBounds;

	// Token: 0x040027D2 RID: 10194
	[Tooltip("Bounds which are auto calculated from CellSize * CellCount")]
	public Bounds Bounds;

	// Token: 0x040027D3 RID: 10195
	public NavMeshData NavMeshData;

	// Token: 0x040027D4 RID: 10196
	public NavMeshDataInstance NavMeshDataInstance;

	// Token: 0x040027D5 RID: 10197
	public LayerMask LayerMask;

	// Token: 0x040027D6 RID: 10198
	public NavMeshCollectGeometry NavMeshCollectGeometry;

	// Token: 0x040027D7 RID: 10199
	public bool forceCollectTerrain;

	// Token: 0x040027D8 RID: 10200
	public bool shouldNotifyAIZones = true;

	// Token: 0x040027D9 RID: 10201
	public Transform CustomNavMeshRoot;

	// Token: 0x040027DA RID: 10202
	public bool IgnoreTerrain;

	// Token: 0x040027DB RID: 10203
	public bool offsetBoundsByCenterPoint;

	// Token: 0x040027DC RID: 10204
	[ServerVar]
	public static bool use_baked_terrain_mesh = true;

	// Token: 0x040027DD RID: 10205
	private List<NavMeshBuildSource> sources;

	// Token: 0x040027DE RID: 10206
	private AsyncOperation BuildingOperation;

	// Token: 0x040027DF RID: 10207
	private bool HasBuildOperationStarted;

	// Token: 0x040027E0 RID: 10208
	private Stopwatch BuildTimer = new Stopwatch();

	// Token: 0x040027E1 RID: 10209
	private int defaultArea;

	// Token: 0x040027E2 RID: 10210
	private int agentTypeId;
}
