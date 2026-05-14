using System;
using System.Collections.Generic;
using ConVar;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004F3 RID: 1267
public class AIInformationZone : global::BaseMonoBehaviour, IServerComponent
{
	// Token: 0x06003BCA RID: 15306 RVA: 0x0016E710 File Offset: 0x0016C910
	public static global::AIInformationZone Merge(List<global::AIInformationZone> zones, GameObject newRoot)
	{
		if (zones == null)
		{
			return null;
		}
		global::AIInformationZone aiinformationZone = newRoot.AddComponent<global::AIInformationZone>();
		aiinformationZone.UseCalculatedCoverDistances = false;
		foreach (global::AIInformationZone aiinformationZone2 in zones)
		{
			if (!(aiinformationZone2 == null))
			{
				foreach (global::AIMovePoint aimovePoint in aiinformationZone2.movePoints)
				{
					aiinformationZone.AddMovePoint(aimovePoint);
					aimovePoint.transform.SetParent(newRoot.transform);
				}
				foreach (global::AICoverPoint aicoverPoint in aiinformationZone2.coverPoints)
				{
					aiinformationZone.AddCoverPoint(aicoverPoint);
					aicoverPoint.transform.SetParent(newRoot.transform);
				}
			}
		}
		aiinformationZone.bounds = global::AIInformationZone.EncapsulateBounds(zones);
		global::AIInformationZone aiinformationZone3 = aiinformationZone;
		aiinformationZone3.bounds.extents = aiinformationZone3.bounds.extents + new Vector3(5f, 0f, 5f);
		global::AIInformationZone aiinformationZone4 = aiinformationZone;
		aiinformationZone4.bounds.center = aiinformationZone4.bounds.center - aiinformationZone.transform.position;
		for (int i = zones.Count - 1; i >= 0; i--)
		{
			global::AIInformationZone aiinformationZone5 = zones[i];
			if (!(aiinformationZone5 == null))
			{
				UnityEngine.Object.Destroy(aiinformationZone5);
			}
		}
		return aiinformationZone;
	}

	// Token: 0x06003BCB RID: 15307 RVA: 0x0016E8B4 File Offset: 0x0016CAB4
	public static Bounds EncapsulateBounds(List<global::AIInformationZone> zones)
	{
		Bounds result = default(Bounds);
		result.center = zones[0].transform.position;
		foreach (global::AIInformationZone aiinformationZone in zones)
		{
			if (!(aiinformationZone == null))
			{
				Vector3 center = aiinformationZone.bounds.center + aiinformationZone.transform.position;
				Bounds bounds = aiinformationZone.bounds;
				bounds.center = center;
				result.Encapsulate(bounds);
			}
		}
		return result;
	}

	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x06003BCC RID: 15308 RVA: 0x0016E95C File Offset: 0x0016CB5C
	// (set) Token: 0x06003BCD RID: 15309 RVA: 0x0016E964 File Offset: 0x0016CB64
	public bool Sleeping { get; private set; }

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x06003BCE RID: 15310 RVA: 0x0016E970 File Offset: 0x0016CB70
	public int SleepingCount
	{
		get
		{
			if (!this.Sleeping)
			{
				return 0;
			}
			return this.sleepables.Count;
		}
	}

	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x06003BCF RID: 15311 RVA: 0x0016E988 File Offset: 0x0016CB88
	// (set) Token: 0x06003BD0 RID: 15312 RVA: 0x0016E990 File Offset: 0x0016CB90
	public OBB areaBox { get; private set; }

	// Token: 0x06003BD1 RID: 15313 RVA: 0x0016E99C File Offset: 0x0016CB9C
	public void Start()
	{
		this.Init();
	}

	// Token: 0x06003BD2 RID: 15314 RVA: 0x0016E9A4 File Offset: 0x0016CBA4
	private void OnEnable()
	{
		this.Init();
		if (this.SetMovePointTerrainYOnEnable)
		{
			this.SetMovePointsY(8454144, 4f, 8f, 0f);
		}
	}

	// Token: 0x06003BD3 RID: 15315 RVA: 0x0016E9D0 File Offset: 0x0016CBD0
	private void OnDisable()
	{
		if (global::AIInformationZone.zones == null)
		{
			return;
		}
		global::AIInformationZone.zones.Remove(this);
	}

	// Token: 0x06003BD4 RID: 15316 RVA: 0x0016E9E8 File Offset: 0x0016CBE8
	public void Init()
	{
		this.areaBox = new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, this.bounds);
		if (!global::AIInformationZone.zones.Contains(this))
		{
			global::AIInformationZone.zones.Add(this);
		}
		if (this.initd)
		{
			return;
		}
		this.initd = true;
		this.AddInitialPoints();
		this.grid = base.GetComponent<global::AIInformationGrid>();
		if (this.grid != null)
		{
			this.grid.Init();
		}
	}

	// Token: 0x06003BD5 RID: 15317 RVA: 0x0016EA7C File Offset: 0x0016CC7C
	private void SetMovePointsY(int layerMask, float yStartOffset, float yDistance, float localYDefault)
	{
		foreach (global::AIMovePoint aimovePoint in this.movePoints)
		{
			if (!(aimovePoint == null))
			{
				RaycastHit raycastHit;
				if (UnityEngine.Physics.Raycast(aimovePoint.transform.position + Vector3.up * yStartOffset, Vector3.down, out raycastHit, yDistance, layerMask))
				{
					aimovePoint.transform.position = raycastHit.point + Vector3.up * 0.1f;
				}
				else
				{
					aimovePoint.transform.localPosition = new Vector3(aimovePoint.transform.localPosition.x, localYDefault, aimovePoint.transform.localPosition.z);
				}
			}
		}
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x0016EB60 File Offset: 0x0016CD60
	public void RegisterSleepableEntity(global::IAISleepable sleepable)
	{
		if (sleepable == null)
		{
			return;
		}
		if (!sleepable.AllowedToSleep())
		{
			return;
		}
		if (this.sleepables.Contains(sleepable))
		{
			return;
		}
		this.sleepables.Add(sleepable);
		if (this.Sleeping && sleepable.AllowedToSleep())
		{
			sleepable.SleepAI();
		}
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x0016EBA0 File Offset: 0x0016CDA0
	public void UnregisterSleepableEntity(global::IAISleepable sleepable)
	{
		if (sleepable == null)
		{
			return;
		}
		this.sleepables.Remove(sleepable);
	}

	// Token: 0x06003BD8 RID: 15320 RVA: 0x0016EBB4 File Offset: 0x0016CDB4
	public void SleepAI()
	{
		if (!ConVar.AI.sleepwake)
		{
			return;
		}
		if (!this.ShouldSleepAI)
		{
			return;
		}
		foreach (global::IAISleepable iaisleepable in this.sleepables)
		{
			if (iaisleepable != null)
			{
				iaisleepable.SleepAI();
			}
		}
		this.Sleeping = true;
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x0016EC24 File Offset: 0x0016CE24
	public void WakeAI()
	{
		foreach (global::IAISleepable iaisleepable in this.sleepables)
		{
			if (iaisleepable != null)
			{
				iaisleepable.WakeAI();
			}
		}
		this.Sleeping = false;
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x0016EC80 File Offset: 0x0016CE80
	private void AddCoverPoint(global::AICoverPoint point)
	{
		if (this.coverPoints.Contains(point))
		{
			return;
		}
		this.coverPoints.Add(point);
		this.MarkDirty(false);
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x0016ECA4 File Offset: 0x0016CEA4
	private void RemoveCoverPoint(global::AICoverPoint point, bool markDirty = true)
	{
		this.coverPoints.Remove(point);
		if (markDirty)
		{
			this.MarkDirty(false);
		}
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x0016ECC0 File Offset: 0x0016CEC0
	private void AddMovePoint(global::AIMovePoint point)
	{
		if (this.movePoints.Contains(point))
		{
			return;
		}
		this.movePoints.Add(point);
		this.MarkDirty(false);
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x0016ECE4 File Offset: 0x0016CEE4
	private void RemoveMovePoint(global::AIMovePoint point, bool markDirty = true)
	{
		this.movePoints.Remove(point);
		if (markDirty)
		{
			this.MarkDirty(false);
		}
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x0016ED00 File Offset: 0x0016CF00
	public void MarkDirty(bool completeRefresh = false)
	{
		this.isDirty = true;
		this.processIndex = 0;
		this.halfPaths = 0;
		this.pathSuccesses = 0;
		this.pathFails = 0;
		if (completeRefresh)
		{
			foreach (global::AIMovePoint aimovePoint in this.movePoints)
			{
				aimovePoint.distances.Clear();
				aimovePoint.distancesToCover.Clear();
			}
		}
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x0016ED88 File Offset: 0x0016CF88
	private bool PassesBudget(float startTime, float budgetSeconds)
	{
		return UnityEngine.Time.realtimeSinceStartup - startTime <= budgetSeconds;
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x0016ED98 File Offset: 0x0016CF98
	public bool ProcessDistancesAttempt()
	{
		return true;
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x0016ED9C File Offset: 0x0016CF9C
	private bool ProcessDistances()
	{
		if (!this.UseCalculatedCoverDistances)
		{
			return true;
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		float budgetSeconds = global::AIThinkManager.framebudgetms / 1000f * 0.25f;
		if (realtimeSinceStartup < global::AIInformationZone.lastNavmeshBuildTime + 60f)
		{
			budgetSeconds = 0.1f;
		}
		int areaMask = 1 << NavMesh.GetAreaFromName("HumanNPC");
		NavMeshPath navMeshPath = new NavMeshPath();
		while (this.PassesBudget(realtimeSinceStartup, budgetSeconds))
		{
			global::AIMovePoint aimovePoint = this.movePoints[this.processIndex];
			bool flag = true;
			int num = 0;
			for (int i = aimovePoint.distances.Keys.Count - 1; i >= 0; i--)
			{
				global::AIMovePoint aimovePoint2 = aimovePoint.distances.Keys[i];
				if (!this.movePoints.Contains(aimovePoint2))
				{
					aimovePoint.distances.Remove(aimovePoint2);
				}
			}
			for (int j = aimovePoint.distancesToCover.Keys.Count - 1; j >= 0; j--)
			{
				global::AICoverPoint aicoverPoint = aimovePoint.distancesToCover.Keys[j];
				if (!this.coverPoints.Contains(aicoverPoint))
				{
					num++;
					aimovePoint.distancesToCover.Remove(aicoverPoint);
				}
			}
			foreach (global::AICoverPoint aicoverPoint2 in this.coverPoints)
			{
				if (!(aicoverPoint2 == null) && !aimovePoint.distancesToCover.Contains(aicoverPoint2))
				{
					float val;
					if (Vector3.Distance(aimovePoint.transform.position, aicoverPoint2.transform.position) > 40f)
					{
						val = -2f;
					}
					else if (NavMesh.CalculatePath(aimovePoint.transform.position, aicoverPoint2.transform.position, areaMask, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
					{
						int num2 = navMeshPath.corners.Length;
						if (num2 > 1)
						{
							Vector3 a = navMeshPath.corners[0];
							float num3 = 0f;
							for (int k = 0; k < num2; k++)
							{
								Vector3 vector = navMeshPath.corners[k];
								num3 += Vector3.Distance(a, vector);
								a = vector;
							}
							val = num3;
							this.pathSuccesses++;
						}
						else
						{
							val = Vector3.Distance(aimovePoint.transform.position, aicoverPoint2.transform.position);
							this.halfPaths++;
						}
					}
					else
					{
						this.pathFails++;
						val = -2f;
					}
					aimovePoint.distancesToCover.Add(aicoverPoint2, val);
					if (!this.PassesBudget(realtimeSinceStartup, budgetSeconds))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				this.processIndex++;
			}
			if (this.processIndex >= this.movePoints.Count - 1)
			{
				break;
			}
		}
		return this.processIndex >= this.movePoints.Count - 1;
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x0016F0BC File Offset: 0x0016D2BC
	public static void BudgetedTick()
	{
		if (!ConVar.AI.move)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup < global::AIInformationZone.buildTimeTest)
		{
			return;
		}
		bool flag = false;
		foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
		{
			if (aiinformationZone.isDirty)
			{
				flag = true;
				bool flag2 = aiinformationZone.isDirty;
				aiinformationZone.isDirty = !aiinformationZone.ProcessDistancesAttempt();
				break;
			}
		}
		if (ConVar.Global.developer > 0)
		{
			if (flag && !global::AIInformationZone.lastFrameAnyDirty)
			{
				Debug.Log("AIInformationZones rebuilding...");
				global::AIInformationZone.rebuildStartTime = UnityEngine.Time.realtimeSinceStartup;
			}
			if (global::AIInformationZone.lastFrameAnyDirty && !flag)
			{
				Debug.Log("AIInformationZone rebuild complete! Duration : " + (UnityEngine.Time.realtimeSinceStartup - global::AIInformationZone.rebuildStartTime).ToString() + " seconds.");
			}
		}
		global::AIInformationZone.lastFrameAnyDirty = flag;
	}

	// Token: 0x06003BE3 RID: 15331 RVA: 0x0016F1A0 File Offset: 0x0016D3A0
	public void NavmeshBuildingComplete()
	{
		global::AIInformationZone.lastNavmeshBuildTime = UnityEngine.Time.realtimeSinceStartup;
		global::AIInformationZone.buildTimeTest = UnityEngine.Time.realtimeSinceStartup + 15f;
		this.MarkDirty(true);
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x0016F1C4 File Offset: 0x0016D3C4
	public Vector3 ClosestPointTo(Vector3 target)
	{
		return this.areaBox.ClosestPoint(target);
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x0016F1E0 File Offset: 0x0016D3E0
	public void AddInitialPoints()
	{
		foreach (global::AICoverPoint point in base.transform.GetComponentsInChildren<global::AICoverPoint>())
		{
			this.AddCoverPoint(point);
		}
		foreach (global::AIMovePoint point2 in base.transform.GetComponentsInChildren<global::AIMovePoint>(true))
		{
			this.AddMovePoint(point2);
		}
		this.RefreshPointArrays();
		NavMeshLink[] componentsInChildren3 = base.transform.GetComponentsInChildren<NavMeshLink>(true);
		this.navMeshLinks.AddRange(componentsInChildren3);
		global::AIMovePointPath[] componentsInChildren4 = base.transform.GetComponentsInChildren<global::AIMovePointPath>();
		this.paths.AddRange(componentsInChildren4);
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x0016F278 File Offset: 0x0016D478
	private void RefreshPointArrays()
	{
		List<global::AIMovePoint> list = this.movePoints;
		this.movePointArray = ((list != null) ? list.ToArray() : null);
		List<global::AICoverPoint> list2 = this.coverPoints;
		this.coverPointArray = ((list2 != null) ? list2.ToArray() : null);
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x0016F2AC File Offset: 0x0016D4AC
	public void AddDynamicAIPoints(global::AIMovePoint[] movePoints, global::AICoverPoint[] coverPoints, Func<Vector3, bool> validatePoint = null)
	{
		if (movePoints != null)
		{
			foreach (global::AIMovePoint aimovePoint in movePoints)
			{
				if (!(aimovePoint == null) && (validatePoint == null || (validatePoint != null && validatePoint(aimovePoint.transform.position))))
				{
					this.AddMovePoint(aimovePoint);
				}
			}
		}
		if (coverPoints != null)
		{
			foreach (global::AICoverPoint aicoverPoint in coverPoints)
			{
				if (!(aicoverPoint == null) && (validatePoint == null || (validatePoint != null && validatePoint(aicoverPoint.transform.position))))
				{
					this.AddCoverPoint(aicoverPoint);
				}
			}
		}
		this.RefreshPointArrays();
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x0016F344 File Offset: 0x0016D544
	public void RemoveDynamicAIPoints(global::AIMovePoint[] movePoints, global::AICoverPoint[] coverPoints)
	{
		if (movePoints != null)
		{
			foreach (global::AIMovePoint aimovePoint in movePoints)
			{
				if (!(aimovePoint == null))
				{
					this.RemoveMovePoint(aimovePoint, false);
				}
			}
		}
		if (coverPoints != null)
		{
			foreach (global::AICoverPoint aicoverPoint in coverPoints)
			{
				if (!(aicoverPoint == null))
				{
					this.RemoveCoverPoint(aicoverPoint, false);
				}
			}
		}
		this.MarkDirty(false);
		this.RefreshPointArrays();
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x0016F3B4 File Offset: 0x0016D5B4
	public global::AIMovePointPath GetNearestPath(Vector3 position)
	{
		if (this.paths == null || this.paths.Count == 0)
		{
			return null;
		}
		float num = float.MaxValue;
		global::AIMovePointPath result = null;
		foreach (global::AIMovePointPath aimovePointPath in this.paths)
		{
			foreach (global::AIMovePoint aimovePoint in aimovePointPath.Points)
			{
				float num2 = Vector3.SqrMagnitude(aimovePoint.transform.position - position);
				if (num2 < num)
				{
					num = num2;
					result = aimovePointPath;
				}
			}
		}
		return result;
	}

	// Token: 0x06003BEA RID: 15338 RVA: 0x0016F47C File Offset: 0x0016D67C
	public static global::AIInformationZone GetForPoint(Vector3 point, bool fallBackToNearest = true)
	{
		if (global::AIInformationZone.zones == null || global::AIInformationZone.zones.Count == 0)
		{
			return null;
		}
		foreach (global::AIInformationZone aiinformationZone in global::AIInformationZone.zones)
		{
			if (!(aiinformationZone == null) && !aiinformationZone.Virtual && aiinformationZone.areaBox.Contains(point))
			{
				return aiinformationZone;
			}
		}
		if (!fallBackToNearest)
		{
			return null;
		}
		float num = float.PositiveInfinity;
		global::AIInformationZone aiinformationZone2 = global::AIInformationZone.zones[0];
		foreach (global::AIInformationZone aiinformationZone3 in global::AIInformationZone.zones)
		{
			if (!(aiinformationZone3 == null) && !(aiinformationZone3.transform == null) && !aiinformationZone3.Virtual)
			{
				float num2 = Vector3.Distance(aiinformationZone3.transform.position, point);
				if (num2 < num)
				{
					num = num2;
					aiinformationZone2 = aiinformationZone3;
				}
			}
		}
		if (aiinformationZone2.Virtual)
		{
			aiinformationZone2 = null;
		}
		return aiinformationZone2;
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x0016F5A8 File Offset: 0x0016D7A8
	public bool PointInside(Vector3 point)
	{
		return this.areaBox.Contains(point);
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x0016F5C4 File Offset: 0x0016D7C4
	public global::AIMovePoint GetBestMovePointNear(global::BaseEntity targetEntity, global::BaseEntity fromEntity, float minRange, float maxRange, bool checkLOS = false, global::BaseEntity forObject = null, bool returnClosest = false, bool returnRandom = false)
	{
		if (targetEntity == null || fromEntity == null)
		{
			return null;
		}
		global::AIPoint aipoint = null;
		global::AIPoint aipoint2 = null;
		float num = -1f;
		float num2 = float.PositiveInfinity;
		int num3;
		global::AIPoint[] movePointsInRange = this.GetMovePointsInRange(targetEntity.transform.position, maxRange, out num3);
		if (movePointsInRange == null || num3 <= 0)
		{
			return null;
		}
		for (int i = 0; i < num3; i++)
		{
			global::AIPoint aipoint3 = movePointsInRange[i];
			if (aipoint3.transform.parent.gameObject.activeSelf && (fromEntity.transform.position.y < global::WaterSystem.OceanLevel || aipoint3.transform.position.y >= global::WaterSystem.OceanLevel))
			{
				float num4 = 0f;
				Vector3 position = aipoint3.transform.position;
				float num5 = Vector3.Distance(targetEntity.transform.position, position);
				if (num5 < num2)
				{
					aipoint2 = aipoint3;
					num2 = num5;
				}
				if (num5 <= maxRange)
				{
					num4 += (aipoint3.CanBeUsedBy(forObject) ? 100f : 0f);
					num4 += (1f - Mathf.InverseLerp(minRange, maxRange, num5)) * 100f;
					if (num4 >= num)
					{
						if (checkLOS)
						{
							global::BasePlayer basePlayer = targetEntity as global::BasePlayer;
							global::HumanNPC humanNPC = fromEntity as global::HumanNPC;
							bool flag;
							if (!global::AIInformationZone.UseSimpleLOSCheck && basePlayer != null && humanNPC != null)
							{
								Vector3 fromOffset = position - humanNPC.transform.position;
								flag = humanNPC.CanSeeTarget(basePlayer, fromOffset);
							}
							else
							{
								flag = !UnityEngine.Physics.Linecast(targetEntity.transform.position + Vector3.up, position + Vector3.up, 1218519297, QueryTriggerInteraction.Ignore);
							}
							if (!flag)
							{
								goto IL_1B6;
							}
						}
						if (num4 > num)
						{
							aipoint = aipoint3;
							num = num4;
						}
					}
				}
			}
			IL_1B6:;
		}
		if (aipoint == null && returnRandom)
		{
			return movePointsInRange[UnityEngine.Random.Range(0, movePointsInRange.Length)] as global::AIMovePoint;
		}
		if (aipoint == null && returnClosest)
		{
			return aipoint2 as global::AIMovePoint;
		}
		return aipoint as global::AIMovePoint;
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x0016F7D0 File Offset: 0x0016D9D0
	public global::AIPoint[] GetMovePointsInRange(Vector3 currentPos, float maxRange, out int pointCount)
	{
		pointCount = 0;
		global::AIMovePoint[] movePointsInRange;
		if (this.grid != null && ConVar.AI.usegrid)
		{
			movePointsInRange = this.grid.GetMovePointsInRange(currentPos, maxRange, out pointCount);
		}
		else
		{
			movePointsInRange = this.movePointArray;
			if (movePointsInRange != null)
			{
				pointCount = movePointsInRange.Length;
			}
		}
		return movePointsInRange;
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x0016F818 File Offset: 0x0016DA18
	private global::AIMovePoint GetClosestRaw(Vector3 pos, bool onlyIncludeWithCover = false)
	{
		global::AIMovePoint result = null;
		float num = float.PositiveInfinity;
		foreach (global::AIMovePoint aimovePoint in this.movePoints)
		{
			if (!onlyIncludeWithCover || aimovePoint.distancesToCover.Count != 0)
			{
				float num2 = Vector3.Distance(aimovePoint.transform.position, pos);
				if (num2 < num)
				{
					num = num2;
					result = aimovePoint;
				}
			}
		}
		return result;
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x0016F89C File Offset: 0x0016DA9C
	public global::AICoverPoint GetBestCoverPoint(Vector3 currentPosition, Vector3 hideFromPosition, float minRange = 0f, float maxRange = 20f, global::BaseEntity forObject = null, bool allowObjectToReuse = true)
	{
		global::AICoverPoint aicoverPoint = null;
		float num = 0f;
		global::AIMovePoint closestRaw = this.GetClosestRaw(currentPosition, true);
		int num2;
		global::AICoverPoint[] coverPointsInRange = this.GetCoverPointsInRange(currentPosition, maxRange, out num2);
		if (coverPointsInRange == null || num2 <= 0)
		{
			return null;
		}
		for (int i = 0; i < num2; i++)
		{
			global::AICoverPoint aicoverPoint2 = coverPointsInRange[i];
			Vector3 position = aicoverPoint2.transform.position;
			Vector3 normalized = (hideFromPosition - position).normalized;
			float num3 = Vector3.Dot(aicoverPoint2.transform.forward, normalized);
			if (num3 >= 1f - aicoverPoint2.coverDot)
			{
				float num4;
				if (this.UseCalculatedCoverDistances && closestRaw != null && closestRaw.distancesToCover.Contains(aicoverPoint2) && !this.isDirty)
				{
					num4 = closestRaw.distancesToCover[aicoverPoint2];
					if (num4 == -2f)
					{
						goto IL_20D;
					}
				}
				else
				{
					num4 = Vector3.Distance(currentPosition, position);
				}
				float num5 = 0f;
				if (aicoverPoint2.InUse())
				{
					bool flag = aicoverPoint2.IsUsedBy(forObject);
					if (!allowObjectToReuse || !flag)
					{
						num5 -= 1000f;
					}
				}
				if (minRange > 0f)
				{
					num5 -= (1f - Mathf.InverseLerp(0f, minRange, num4)) * 100f;
				}
				float value = Mathf.Abs(position.y - currentPosition.y);
				num5 += (1f - Mathf.InverseLerp(1f, 5f, value)) * 500f;
				num5 += Mathf.InverseLerp(1f - aicoverPoint2.coverDot, 1f, num3) * 50f;
				num5 += (1f - Mathf.InverseLerp(2f, maxRange, num4)) * 100f;
				float num6 = 1f - Mathf.InverseLerp(4f, 10f, Vector3.Distance(currentPosition, hideFromPosition));
				float value2 = Vector3.Dot((aicoverPoint2.transform.position - currentPosition).normalized, normalized);
				num5 -= Mathf.InverseLerp(-1f, 0.25f, value2) * 50f * num6;
				if (num5 > num)
				{
					aicoverPoint = aicoverPoint2;
					num = num5;
				}
			}
			IL_20D:;
		}
		if (aicoverPoint)
		{
			return aicoverPoint;
		}
		return null;
	}

	// Token: 0x06003BF0 RID: 15344 RVA: 0x0016FAD0 File Offset: 0x0016DCD0
	private global::AICoverPoint[] GetCoverPointsInRange(Vector3 position, float maxRange, out int pointCount)
	{
		pointCount = 0;
		global::AICoverPoint[] coverPointsInRange;
		if (this.grid != null && ConVar.AI.usegrid)
		{
			coverPointsInRange = this.grid.GetCoverPointsInRange(position, maxRange, out pointCount);
		}
		else
		{
			coverPointsInRange = this.coverPointArray;
			if (coverPointsInRange != null)
			{
				pointCount = coverPointsInRange.Length;
			}
		}
		return coverPointsInRange;
	}

	// Token: 0x06003BF1 RID: 15345 RVA: 0x0016FB18 File Offset: 0x0016DD18
	public NavMeshLink GetClosestNavMeshLink(Vector3 pos)
	{
		NavMeshLink result = null;
		float num = float.PositiveInfinity;
		foreach (NavMeshLink navMeshLink in this.navMeshLinks)
		{
			float num2 = Vector3.Distance(navMeshLink.gameObject.transform.position, pos);
			if (num2 < num)
			{
				result = navMeshLink;
				num = num2;
				if (num2 < 0.25f)
				{
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x040026C8 RID: 9928
	public bool RenderBounds;

	// Token: 0x040026C9 RID: 9929
	public bool ShouldSleepAI;

	// Token: 0x040026CA RID: 9930
	public bool Virtual;

	// Token: 0x040026CB RID: 9931
	public bool UseCalculatedCoverDistances = true;

	// Token: 0x040026CC RID: 9932
	public static List<global::AIInformationZone> zones = new List<global::AIInformationZone>();

	// Token: 0x040026CD RID: 9933
	public List<global::AICoverPoint> coverPoints = new List<global::AICoverPoint>();

	// Token: 0x040026CE RID: 9934
	public List<global::AIMovePoint> movePoints = new List<global::AIMovePoint>();

	// Token: 0x040026CF RID: 9935
	private global::AICoverPoint[] coverPointArray;

	// Token: 0x040026D0 RID: 9936
	private global::AIMovePoint[] movePointArray;

	// Token: 0x040026D1 RID: 9937
	public List<NavMeshLink> navMeshLinks = new List<NavMeshLink>();

	// Token: 0x040026D2 RID: 9938
	public List<global::AIMovePointPath> paths = new List<global::AIMovePointPath>();

	// Token: 0x040026D3 RID: 9939
	public Bounds bounds;

	// Token: 0x040026D4 RID: 9940
	public bool SetMovePointTerrainYOnEnable;

	// Token: 0x040026D5 RID: 9941
	private global::AIInformationGrid grid;

	// Token: 0x040026D6 RID: 9942
	[NonSerialized]
	public List<global::TriggerWakeAIZ> wakeTriggers = new List<global::TriggerWakeAIZ>();

	// Token: 0x040026D7 RID: 9943
	[ServerVar]
	public static bool UseSimpleLOSCheck = false;

	// Token: 0x040026D9 RID: 9945
	private List<global::IAISleepable> sleepables = new List<global::IAISleepable>();

	// Token: 0x040026DB RID: 9947
	private bool isDirty = true;

	// Token: 0x040026DC RID: 9948
	private int processIndex;

	// Token: 0x040026DD RID: 9949
	private int halfPaths;

	// Token: 0x040026DE RID: 9950
	private int pathSuccesses;

	// Token: 0x040026DF RID: 9951
	private int pathFails;

	// Token: 0x040026E0 RID: 9952
	private bool initd;

	// Token: 0x040026E1 RID: 9953
	private static bool lastFrameAnyDirty = false;

	// Token: 0x040026E2 RID: 9954
	private static float rebuildStartTime = 0f;

	// Token: 0x040026E3 RID: 9955
	public static float buildTimeTest = 0f;

	// Token: 0x040026E4 RID: 9956
	private static float lastNavmeshBuildTime = 0f;
}
