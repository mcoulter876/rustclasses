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

// Token: 0x0200050D RID: 1293
public class DungeonNavmesh : FacepunchBehaviour, IServerComponent
{
	// Token: 0x06003C9D RID: 15517 RVA: 0x0017301C File Offset: 0x0017121C
	public static bool NavReady()
	{
		if (global::DungeonNavmesh.Instances == null || global::DungeonNavmesh.Instances.Count == 0)
		{
			return true;
		}
		using (List<global::DungeonNavmesh>.Enumerator enumerator = global::DungeonNavmesh.Instances.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsBuilding)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06003C9E RID: 15518 RVA: 0x0017308C File Offset: 0x0017128C
	public bool IsBuilding
	{
		get
		{
			return !this.HasBuildOperationStarted || this.BuildingOperation != null;
		}
	}

	// Token: 0x06003C9F RID: 15519 RVA: 0x001730A4 File Offset: 0x001712A4
	private void OnEnable()
	{
		this.agentTypeId = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex).agentTypeID;
		this.NavMeshData = new NavMeshData(this.agentTypeId);
		this.sources = new List<NavMeshBuildSource>();
		this.defaultArea = NavMesh.GetAreaFromName(this.DefaultAreaName);
		base.InvokeRepeating(new Action(this.FinishBuildingNavmesh), 0f, 1f);
		global::DungeonNavmesh.Instances.Add(this);
	}

	// Token: 0x06003CA0 RID: 15520 RVA: 0x00173120 File Offset: 0x00171320
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		base.CancelInvoke(new Action(this.FinishBuildingNavmesh));
		this.NavMeshDataInstance.Remove();
		global::DungeonNavmesh.Instances.Remove(this);
	}

	// Token: 0x06003CA1 RID: 15521 RVA: 0x00173154 File Offset: 0x00171354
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
		UnityEngine.Debug.Log("Starting Dungeon Navmesh Build with " + this.sources.Count.ToString() + " sources");
		NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(this.NavMeshAgentTypeIndex);
		settingsByIndex.overrideVoxelSize = true;
		settingsByIndex.voxelSize *= this.NavmeshResolutionModifier;
		this.BuildingOperation = NavMeshBuilder.UpdateNavMeshDataAsync(this.NavMeshData, settingsByIndex, this.sources, this.Bounds);
		this.BuildTimer.Reset();
		this.BuildTimer.Start();
		this.HasBuildOperationStarted = true;
		float num = UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup;
		if (num > 0.1f)
		{
			UnityEngine.Debug.LogWarning("Calling UpdateNavMesh took " + num.ToString());
		}
		this.NotifyInformationZonesOfCompletion();
	}

	// Token: 0x06003CA2 RID: 15522 RVA: 0x00173238 File Offset: 0x00171438
	public void NotifyInformationZonesOfCompletion()
	{
		foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
		{
			aiinformationZone.NavmeshBuildingComplete();
		}
	}

	// Token: 0x06003CA3 RID: 15523 RVA: 0x00173288 File Offset: 0x00171488
	public void SourcesCollected()
	{
		int count = this.sources.Count;
		UnityEngine.Debug.Log("Source count Pre cull : " + this.sources.Count.ToString());
		for (int i = this.sources.Count - 1; i >= 0; i--)
		{
			NavMeshBuildSource item = this.sources[i];
			Matrix4x4 transform = item.transform;
			Vector3 vector = new Vector3(transform[0, 3], transform[1, 3], transform[2, 3]);
			bool flag = false;
			using (List<global::AIInformationZone>.Enumerator enumerator = global::AIInformationZone.zones.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (Vector3Ex.Distance2D(enumerator.Current.ClosestPointTo(vector), vector) <= 50f)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				this.sources.Remove(item);
			}
		}
		UnityEngine.Debug.Log("Source count post cull : " + this.sources.Count.ToString() + " total removed : " + (count - this.sources.Count).ToString());
	}

	// Token: 0x06003CA4 RID: 15524 RVA: 0x001733C0 File Offset: 0x001715C0
	public IEnumerator UpdateNavMeshAndWait(IEnumerable<GameObject> roots)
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
		this.Bounds.center = base.transform.position;
		this.Bounds.size = new Vector3(1000000f, 100000f, 100000f);
		IEnumerator enumerator = global::NavMeshTools.CollectSourcesAsync(roots, this.LayerMask.value, this.NavMeshCollectGeometry, this.defaultArea, this.sources, new Action<List<NavMeshBuildSource>>(this.AppendModifierVolumes), new Action(this.UpdateNavMeshAsync));
		if (Rust.Ai.AiManager.nav_wait)
		{
			yield return enumerator;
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
		base.StartCoroutine(enumerator);
		UnityEngine.Debug.Log("nav_wait is false, so we're not waiting for the navmesh to finish generating. This might cause your server to sputter while it's generating.");
		yield break;
	}

	// Token: 0x06003CA5 RID: 15525 RVA: 0x001733D8 File Offset: 0x001715D8
	private void AppendModifierVolumes(List<NavMeshBuildSource> sources)
	{
		foreach (NavMeshModifierVolume navMeshModifierVolume in NavMeshModifierVolume.activeModifiers)
		{
			if ((this.LayerMask & 1 << navMeshModifierVolume.gameObject.layer) != 0 && navMeshModifierVolume.AffectsAgentType(this.agentTypeId))
			{
				Vector3 vector = navMeshModifierVolume.transform.TransformPoint(navMeshModifierVolume.center);
				if (this.Bounds.Contains(vector))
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

	// Token: 0x06003CA6 RID: 15526 RVA: 0x00173530 File Offset: 0x00171730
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

	// Token: 0x0400279F RID: 10143
	public int NavMeshAgentTypeIndex;

	// Token: 0x040027A0 RID: 10144
	[Tooltip("The default area associated with the NavMeshAgent index.")]
	public string DefaultAreaName = "HumanNPC";

	// Token: 0x040027A1 RID: 10145
	public float NavmeshResolutionModifier = 1.25f;

	// Token: 0x040027A2 RID: 10146
	[Tooltip("Bounds which are auto calculated from CellSize * CellCount")]
	public Bounds Bounds;

	// Token: 0x040027A3 RID: 10147
	public NavMeshData NavMeshData;

	// Token: 0x040027A4 RID: 10148
	public NavMeshDataInstance NavMeshDataInstance;

	// Token: 0x040027A5 RID: 10149
	public LayerMask LayerMask;

	// Token: 0x040027A6 RID: 10150
	public NavMeshCollectGeometry NavMeshCollectGeometry;

	// Token: 0x040027A7 RID: 10151
	public static List<global::DungeonNavmesh> Instances = new List<global::DungeonNavmesh>();

	// Token: 0x040027A8 RID: 10152
	[ServerVar]
	public static bool use_baked_terrain_mesh = true;

	// Token: 0x040027A9 RID: 10153
	private List<NavMeshBuildSource> sources;

	// Token: 0x040027AA RID: 10154
	private AsyncOperation BuildingOperation;

	// Token: 0x040027AB RID: 10155
	private bool HasBuildOperationStarted;

	// Token: 0x040027AC RID: 10156
	private Stopwatch BuildTimer = new Stopwatch();

	// Token: 0x040027AD RID: 10157
	private int defaultArea;

	// Token: 0x040027AE RID: 10158
	private int agentTypeId;
}
