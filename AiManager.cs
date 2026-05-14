using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai
{
	// Token: 0x0200183C RID: 6204
	[DefaultExecutionOrder(-103)]
	public class AiManager : SingletonComponent<AiManager>, IServerComponent
	{
		// Token: 0x06008FBF RID: 36799 RVA: 0x0032F850 File Offset: 0x0032DA50
		internal void OnEnableAgency()
		{
		}

		// Token: 0x06008FC0 RID: 36800 RVA: 0x0032F854 File Offset: 0x0032DA54
		internal void OnDisableAgency()
		{
		}

		// Token: 0x06008FC1 RID: 36801 RVA: 0x0032F858 File Offset: 0x0032DA58
		internal void UpdateAgency()
		{
		}

		// Token: 0x06008FC2 RID: 36802 RVA: 0x0032F85C File Offset: 0x0032DA5C
		internal void OnEnableCover()
		{
			if (this.coverPointVolumeGrid == null)
			{
				Vector3 size = global::TerrainMeta.Size;
				this.coverPointVolumeGrid = new WorldSpaceGrid<CoverPointVolume>(size.x, this.CoverPointVolumeCellSize, WorldSpaceGrid.RoundingMode.Up);
			}
		}

		// Token: 0x06008FC3 RID: 36803 RVA: 0x0032F890 File Offset: 0x0032DA90
		internal void OnDisableCover()
		{
			if (this.coverPointVolumeGrid == null || this.coverPointVolumeGrid.Cells == null)
			{
				return;
			}
			for (int i = 0; i < this.coverPointVolumeGrid.Cells.Length; i++)
			{
				UnityEngine.Object.Destroy(this.coverPointVolumeGrid.Cells[i]);
			}
		}

		// Token: 0x06008FC4 RID: 36804 RVA: 0x0032F8E0 File Offset: 0x0032DAE0
		public static CoverPointVolume CreateNewCoverVolume(Vector3 point, Transform coverPointGroup)
		{
			if (SingletonComponent<AiManager>.Instance != null && SingletonComponent<AiManager>.Instance.enabled && SingletonComponent<AiManager>.Instance.UseCover)
			{
				CoverPointVolume coverPointVolume = SingletonComponent<AiManager>.Instance.GetCoverVolumeContaining(point);
				if (coverPointVolume == null)
				{
					Vector2i vector2i = SingletonComponent<AiManager>.Instance.coverPointVolumeGrid.WorldToGridCoords(point);
					if (SingletonComponent<AiManager>.Instance.cpvPrefab != null)
					{
						coverPointVolume = UnityEngine.Object.Instantiate<CoverPointVolume>(SingletonComponent<AiManager>.Instance.cpvPrefab);
					}
					else
					{
						coverPointVolume = new GameObject("CoverPointVolume").AddComponent<CoverPointVolume>();
					}
					coverPointVolume.transform.localPosition = default(Vector3);
					coverPointVolume.transform.position = SingletonComponent<AiManager>.Instance.coverPointVolumeGrid.GridToWorldCoords(vector2i) + Vector3.up * point.y;
					coverPointVolume.transform.localScale = new Vector3(SingletonComponent<AiManager>.Instance.CoverPointVolumeCellSize, SingletonComponent<AiManager>.Instance.CoverPointVolumeCellHeight, SingletonComponent<AiManager>.Instance.CoverPointVolumeCellSize);
					coverPointVolume.CoverLayerMask = SingletonComponent<AiManager>.Instance.DynamicCoverPointVolumeLayerMask;
					coverPointVolume.CoverPointRayLength = SingletonComponent<AiManager>.Instance.CoverPointRayLength;
					SingletonComponent<AiManager>.Instance.coverPointVolumeGrid[vector2i] = coverPointVolume;
					coverPointVolume.GenerateCoverPoints(coverPointGroup);
				}
				return coverPointVolume;
			}
			return null;
		}

		// Token: 0x06008FC5 RID: 36805 RVA: 0x0032FA28 File Offset: 0x0032DC28
		public CoverPointVolume GetCoverVolumeContaining(Vector3 point)
		{
			if (this.coverPointVolumeGrid == null)
			{
				return null;
			}
			Vector2i cellCoords = this.coverPointVolumeGrid.WorldToGridCoords(point);
			return this.coverPointVolumeGrid[cellCoords];
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06008FC7 RID: 36807 RVA: 0x0032FA60 File Offset: 0x0032DC60
		// (set) Token: 0x06008FC6 RID: 36806 RVA: 0x0032FA58 File Offset: 0x0032DC58
		[ServerVar(Help = "The maximum amount of nodes processed each frame in the asynchronous pathfinding process. Increasing this value will cause the paths to be processed faster, but can cause some hiccups in frame rate. Default value is 100, a good range for tuning is between 50 and 500.")]
		public static int pathfindingIterationsPerFrame
		{
			get
			{
				return NavMesh.pathfindingIterationsPerFrame;
			}
			set
			{
				NavMesh.pathfindingIterationsPerFrame = value;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06008FC8 RID: 36808 RVA: 0x0032FA68 File Offset: 0x0032DC68
		public bool repeat
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06008FC9 RID: 36809 RVA: 0x0032FA6C File Offset: 0x0032DC6C
		public void Initialize()
		{
			this.OnEnableAgency();
			if (this.UseCover)
			{
				this.OnEnableCover();
			}
		}

		// Token: 0x06008FCA RID: 36810 RVA: 0x0032FA84 File Offset: 0x0032DC84
		private void OnDisable()
		{
			if (Application.isQuitting)
			{
				return;
			}
			this.OnDisableAgency();
			if (this.UseCover)
			{
				this.OnDisableCover();
			}
		}

		// Token: 0x06008FCB RID: 36811 RVA: 0x0032FAA4 File Offset: 0x0032DCA4
		public float? ExecuteUpdate(float deltaTime, float nextInterval)
		{
			if (AiManager.nav_disable)
			{
				return new float?(nextInterval);
			}
			this.UpdateAgency();
			return new float?(UnityEngine.Random.value + 1f);
		}

		// Token: 0x06008FCC RID: 36812 RVA: 0x0032FACC File Offset: 0x0032DCCC
		private static bool InterestedInPlayersOnly(global::BaseEntity entity)
		{
			global::BasePlayer basePlayer = entity as global::BasePlayer;
			return !(basePlayer == null) && !basePlayer.IsSleeping() && basePlayer.IsConnected;
		}

		// Token: 0x0400898C RID: 35212
		[SerializeField]
		[Header("Cover System")]
		public bool UseCover = true;

		// Token: 0x0400898D RID: 35213
		public float CoverPointVolumeCellSize = 20f;

		// Token: 0x0400898E RID: 35214
		public float CoverPointVolumeCellHeight = 8f;

		// Token: 0x0400898F RID: 35215
		public float CoverPointRayLength = 1f;

		// Token: 0x04008990 RID: 35216
		public CoverPointVolume cpvPrefab;

		// Token: 0x04008991 RID: 35217
		[SerializeField]
		public LayerMask DynamicCoverPointVolumeLayerMask;

		// Token: 0x04008992 RID: 35218
		private WorldSpaceGrid<CoverPointVolume> coverPointVolumeGrid;

		// Token: 0x04008993 RID: 35219
		[ServerVar(Help = "If true we'll wait for the navmesh to generate before completely starting the server. This might cause your server to hitch and lag as it generates in the background.")]
		public static bool nav_wait = true;

		// Token: 0x04008994 RID: 35220
		[ServerVar(Help = "If set to true the navmesh won't generate.. which means Ai that uses the navmesh won't be able to move")]
		public static bool nav_disable = false;

		// Token: 0x04008995 RID: 35221
		[ServerVar(Help = "If set to true, npcs will attempt to place themselves on the navmesh if not on a navmesh when set destination is called.")]
		public static bool setdestination_navmesh_failsafe = false;

		// Token: 0x04008996 RID: 35222
		[ServerVar(Help = "If ai_dormant is true, any npc outside the range of players will render itself dormant and take up less resources, but wildlife won't simulate as well.")]
		public static bool ai_dormant = true;

		// Token: 0x04008997 RID: 35223
		[ServerVar(Help = "If an agent is beyond this distance to a player, it's flagged for becoming dormant.")]
		public static float ai_to_player_distance_wakeup_range = 160f;

		// Token: 0x04008998 RID: 35224
		[ServerVar(Help = "nav_obstacles_carve_state defines which obstacles can carve the terrain. 0 - No carving, 1 - Only player construction carves, 2 - All obstacles carve.")]
		public static int nav_obstacles_carve_state = 2;

		// Token: 0x04008999 RID: 35225
		[ServerVar(Help = "ai_dormant_max_wakeup_per_tick defines the maximum number of dormant agents we will wake up in a single tick. (default: 30)")]
		public static int ai_dormant_max_wakeup_per_tick = 30;

		// Token: 0x0400899A RID: 35226
		[ServerVar(Help = "ai_htn_player_tick_budget defines the maximum amount of milliseconds ticking htn player agents are allowed to consume. (default: 4 ms)")]
		public static float ai_htn_player_tick_budget = 4f;

		// Token: 0x0400899B RID: 35227
		[ServerVar(Help = "ai_htn_player_junkpile_tick_budget defines the maximum amount of milliseconds ticking htn player junkpile agents are allowed to consume. (default: 4 ms)")]
		public static float ai_htn_player_junkpile_tick_budget = 4f;

		// Token: 0x0400899C RID: 35228
		[ServerVar(Help = "ai_htn_animal_tick_budget defines the maximum amount of milliseconds ticking htn animal agents are allowed to consume. (default: 4 ms)")]
		public static float ai_htn_animal_tick_budget = 4f;

		// Token: 0x0400899D RID: 35229
		[ServerVar(Help = "If ai_htn_use_agency_tick is true, the ai manager's agency system will tick htn agents at the ms budgets defined in ai_htn_player_tick_budget and ai_htn_animal_tick_budget. If it's false, each agent registers with the invoke system individually, with no frame-budget restrictions. (default: true)")]
		public static bool ai_htn_use_agency_tick = true;

		// Token: 0x0400899E RID: 35230
		private readonly global::BasePlayer[] playerVicinityQuery = new global::BasePlayer[1];

		// Token: 0x0400899F RID: 35231
		private readonly Func<global::BasePlayer, bool> filter = new Func<global::BasePlayer, bool>(AiManager.InterestedInPlayersOnly);
	}
}
