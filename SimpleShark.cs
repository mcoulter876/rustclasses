using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using Rust.Ai;
using UnityEngine;

// Token: 0x020004B8 RID: 1208
public class SimpleShark : global::BaseCombatEntity
{
	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x06003A15 RID: 14869 RVA: 0x00167CAC File Offset: 0x00165EAC
	public override bool IsNpc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x00167CB0 File Offset: 0x00165EB0
	private void GenerateIdlePoints(Vector3 center, float radius, float heightOffset, float staggerOffset = 0f)
	{
		this.patrolPath.Clear();
		float num = 0f;
		int num2 = 32;
		int layerMask = 10551553;
		ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(center, false, false, null);
		float item = waterAndTerrainSurface.Item1;
		float item2 = waterAndTerrainSurface.Item2;
		for (int i = 0; i < num2; i++)
		{
			num += 360f / (float)num2;
			float radius2 = 1f;
			Vector3 vector = global::BasePathFinder.GetPointOnCircle(center, radius2, num);
			Vector3 vector2 = Vector3Ex.Direction(vector, center);
			RaycastHit raycastHit;
			if (UnityEngine.Physics.SphereCast(center, this.obstacleDetectionRadius, vector2, out raycastHit, radius + staggerOffset, layerMask))
			{
				vector = center + vector2 * (raycastHit.distance - 6f);
			}
			else
			{
				vector = center + vector2 * radius;
			}
			if (staggerOffset != 0f)
			{
				vector += vector2 * UnityEngine.Random.Range(-staggerOffset, staggerOffset);
			}
			vector.y += UnityEngine.Random.Range(-heightOffset, heightOffset);
			vector.y = Mathf.Clamp(vector.y, item2 + 3f, item - 3f);
			this.patrolPath.Add(vector);
		}
	}

	// Token: 0x06003A17 RID: 14871 RVA: 0x00167DD8 File Offset: 0x00165FD8
	private void GenerateIdlePoints_Shrinkwrap(Vector3 center, float radius, float heightOffset, float staggerOffset = 0f)
	{
		this.patrolPath.Clear();
		float num = 0f;
		int num2 = 32;
		int layerMask = 10551553;
		ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(center, false, false, null);
		float item = waterAndTerrainSurface.Item1;
		float item2 = waterAndTerrainSurface.Item2;
		for (int i = 0; i < num2; i++)
		{
			num += 360f / (float)num2;
			float radius2 = radius * 2f;
			Vector3 vector = global::BasePathFinder.GetPointOnCircle(center, radius2, num);
			Vector3 vector2 = Vector3Ex.Direction(center, vector);
			RaycastHit raycastHit;
			if (UnityEngine.Physics.SphereCast(vector, this.obstacleDetectionRadius, vector2, out raycastHit, radius + staggerOffset, layerMask))
			{
				vector = raycastHit.point - vector2 * 6f;
			}
			else
			{
				vector += vector2 * radius;
			}
			if (staggerOffset != 0f)
			{
				vector += vector2 * UnityEngine.Random.Range(-staggerOffset, staggerOffset);
			}
			vector.y += UnityEngine.Random.Range(-heightOffset, heightOffset);
			vector.y = Mathf.Clamp(vector.y, item2 + 3f, item - 3f);
			this.patrolPath.Add(vector);
		}
	}

	// Token: 0x06003A18 RID: 14872 RVA: 0x00167F00 File Offset: 0x00166100
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::SimpleShark.disable)
		{
			base.Invoke(new Action(base.KillMessage), 0.01f);
			return;
		}
		base.transform.position = this.WaterClamp(base.transform.position);
		this.Init();
		base.InvokeRandomized(new Action(this.CheckSleepState), 0f, 1f, 0.5f);
	}

	// Token: 0x06003A19 RID: 14873 RVA: 0x00167F78 File Offset: 0x00166178
	public void CheckSleepState()
	{
		bool flag = global::BaseNetworkable.HasCloseConnections(base.transform.position, 100f);
		this.sleeping = !flag;
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x00167FA8 File Offset: 0x001661A8
	public void Init()
	{
		this.GenerateIdlePoints_Shrinkwrap(base.transform.position, 20f, 2f, 3f);
		this.states = new global::SimpleShark.SimpleState[2];
		this.states[0] = new global::SimpleShark.IdleState(this);
		this.states[1] = new global::SimpleShark.AttackState(this);
		base.transform.position = this.patrolPath[0];
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x00168014 File Offset: 0x00166214
	private void Think(float delta)
	{
		if (this.states == null)
		{
			return;
		}
		if (global::SimpleShark.disable)
		{
			if (!base.IsInvoking(new Action(base.KillMessage)))
			{
				base.Invoke(new Action(base.KillMessage), 0.01f);
			}
			return;
		}
		if (this.sleeping)
		{
			return;
		}
		global::SimpleShark.SimpleState simpleState = null;
		float num = -1f;
		foreach (global::SimpleShark.SimpleState simpleState2 in this.states)
		{
			float num2 = simpleState2.State_Weight();
			if (num2 > num)
			{
				simpleState = simpleState2;
				num = num2;
			}
		}
		if (simpleState != this._currentState && (this._currentState == null || this._currentState.CanInterrupt()))
		{
			if (this._currentState != null)
			{
				this._currentState.State_Exit();
			}
			simpleState.State_Enter();
			this._currentState = simpleState;
		}
		this.UpdateTarget(delta);
		this._currentState.State_Think(delta);
		this.UpdateObstacleAvoidance(delta);
		this.UpdateDirection(delta);
		this.UpdateSpeed(delta);
		this.UpdatePosition(delta);
		base.SetFlag(global::BaseEntity.Flags.Open, this.HasTarget() && this.CanAttack(), false, true);
	}

	// Token: 0x06003A1C RID: 14876 RVA: 0x00168124 File Offset: 0x00166324
	public Vector3 WaterClamp(Vector3 point)
	{
		ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(point, false, false, null);
		float num = waterAndTerrainSurface.Item1;
		float min = waterAndTerrainSurface.Item2 + this.minFloorDist;
		float max = num - this.minSurfaceDist;
		if (global::SimpleShark.forceSurfaceAmount != 0f)
		{
			num = global::WaterLevel.GetWaterSurface(point, false, false, null);
			max = (min = num + global::SimpleShark.forceSurfaceAmount);
		}
		point.y = Mathf.Clamp(point.y, min, max);
		return point;
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x0016818C File Offset: 0x0016638C
	public bool ValidTarget(global::BasePlayer newTarget)
	{
		if (ConVar.AI.ignoreplayers || Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(newTarget))
		{
			return false;
		}
		float maxDistance = Vector3.Distance(newTarget.eyes.position, base.transform.position);
		Vector3 direction = Vector3Ex.Direction(newTarget.eyes.position, base.transform.position);
		int layerMask = 10551552;
		if (UnityEngine.Physics.Raycast(base.transform.position, direction, maxDistance, layerMask))
		{
			return false;
		}
		if (newTarget.isMounted)
		{
			if (newTarget.GetMountedVehicle())
			{
				return false;
			}
			global::WaterInflatable component = newTarget.GetMounted().GetComponent<global::WaterInflatable>();
			if (component != null && !component.buoyancy.enabled)
			{
				return false;
			}
		}
		else if (!global::WaterLevel.Test(newTarget.CenterPoint(), true, false, newTarget))
		{
			return false;
		}
		return true;
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x00168254 File Offset: 0x00166454
	public void ClearTarget()
	{
		this.target = null;
		this.lastSeenTargetTime = 0f;
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x00168268 File Offset: 0x00166468
	public override void OnDied(global::HitInfo hitInfo = null)
	{
		if (base.isServer)
		{
			if (GameInfo.HasAchievements && hitInfo != null && hitInfo.InitiatorPlayer != null && !hitInfo.InitiatorPlayer.IsNpc && hitInfo.Weapon != null && hitInfo.Weapon.ShortPrefabName.Contains("speargun"))
			{
				hitInfo.InitiatorPlayer.stats.Add("shark_speargun_kills", 1, global::Stats.All);
				hitInfo.InitiatorPlayer.stats.Save(true);
			}
			global::BaseCorpse baseCorpse = base.DropCorpse(this.corpsePrefab.resourcePath, (global::BasePlayer.PlayerFlags)0, null);
			if (baseCorpse)
			{
				baseCorpse.Spawn();
				baseCorpse.TakeChildren(this);
			}
			base.Invoke(new Action(base.KillMessage), 0.5f);
		}
		base.OnDied(hitInfo);
	}

	// Token: 0x06003A20 RID: 14880 RVA: 0x0016833C File Offset: 0x0016653C
	public void UpdateTarget(float delta)
	{
		if (this.target != null)
		{
			bool flag = Vector3.Distance(this.target.eyes.position, base.transform.position) > this.aggroRange * 2f;
			bool flag2 = UnityEngine.Time.realtimeSinceStartup > this.lastSeenTargetTime + 4f;
			if (!this.ValidTarget(this.target) || flag || flag2)
			{
				this.ClearTarget();
			}
			else
			{
				this.lastSeenTargetTime = UnityEngine.Time.realtimeSinceStartup;
			}
		}
		if (UnityEngine.Time.realtimeSinceStartup < this.nextTargetSearchTime)
		{
			return;
		}
		if (this.target == null)
		{
			this.nextTargetSearchTime = UnityEngine.Time.realtimeSinceStartup + 1f;
			if (global::BaseNetworkable.HasCloseConnections(base.transform.position, this.aggroRange))
			{
				int playersInSphereFast = global::BaseEntity.Query.Server.GetPlayersInSphereFast(base.transform.position, this.aggroRange, global::SimpleShark.playerQueryResults, null);
				for (int i = 0; i < playersInSphereFast; i++)
				{
					global::BasePlayer basePlayer = global::SimpleShark.playerQueryResults[i];
					if (!basePlayer.isClient && this.ValidTarget(basePlayer))
					{
						this.target = basePlayer;
						this.lastSeenTargetTime = UnityEngine.Time.realtimeSinceStartup;
						return;
					}
				}
			}
		}
	}

	// Token: 0x06003A21 RID: 14881 RVA: 0x00168468 File Offset: 0x00166668
	public float TimeSinceAttacked()
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastTimeAttacked;
	}

	// Token: 0x06003A22 RID: 14882 RVA: 0x00168478 File Offset: 0x00166678
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		this.lastTimeAttacked = UnityEngine.Time.realtimeSinceStartup;
		if (info.damageTypes.Total() > 20f)
		{
			this.Startle();
		}
		if (info.InitiatorPlayer != null && this.target == null && this.ValidTarget(info.InitiatorPlayer))
		{
			this.target = info.InitiatorPlayer;
			this.lastSeenTargetTime = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06003A23 RID: 14883 RVA: 0x001684F0 File Offset: 0x001666F0
	public bool HasTarget()
	{
		return this.target != null;
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x00168500 File Offset: 0x00166700
	public global::BasePlayer GetTarget()
	{
		return this.target;
	}

	// Token: 0x06003A25 RID: 14885 RVA: 0x00168508 File Offset: 0x00166708
	public override string Categorize()
	{
		return "Shark";
	}

	// Token: 0x06003A26 RID: 14886 RVA: 0x00168510 File Offset: 0x00166710
	public bool CanAttack()
	{
		return UnityEngine.Time.realtimeSinceStartup > this.nextAttackTime;
	}

	// Token: 0x06003A27 RID: 14887 RVA: 0x00168520 File Offset: 0x00166720
	public void DoAttack()
	{
		if (!this.HasTarget())
		{
			return;
		}
		this.GetTarget().Hurt(UnityEngine.Random.Range(30f, 70f), Rust.DamageType.Bite, this, true);
		Vector3 posWorld = this.WaterClamp(this.GetTarget().CenterPoint());
		global::Effect.server.Run(this.bloodCloud.resourcePath, posWorld, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
		this.nextAttackTime = UnityEngine.Time.realtimeSinceStartup + this.attackCooldown;
	}

	// Token: 0x06003A28 RID: 14888 RVA: 0x00168594 File Offset: 0x00166794
	public void Startle()
	{
		this.lastStartleTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x001685A4 File Offset: 0x001667A4
	public bool IsStartled()
	{
		return this.lastStartleTime + this.startleDuration > UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06003A2A RID: 14890 RVA: 0x001685BC File Offset: 0x001667BC
	private float GetDesiredSpeed()
	{
		if (!this.IsStartled())
		{
			return this.minSpeed;
		}
		return this.maxSpeed;
	}

	// Token: 0x06003A2B RID: 14891 RVA: 0x001685D4 File Offset: 0x001667D4
	public float GetTurnSpeed()
	{
		if (this.IsStartled())
		{
			return this.maxTurnSpeed;
		}
		if (this.obstacleAvoidanceScale != 0f)
		{
			return Mathf.Lerp(this.minTurnSpeed, this.maxTurnSpeed, this.obstacleAvoidanceScale);
		}
		return this.minTurnSpeed;
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x00168610 File Offset: 0x00166810
	private float GetCurrentSpeed()
	{
		return this.currentSpeed;
	}

	// Token: 0x06003A2D RID: 14893 RVA: 0x00168618 File Offset: 0x00166818
	private void UpdateObstacleAvoidance(float delta)
	{
		this.timeSinceLastObstacleCheck += delta;
		if (this.timeSinceLastObstacleCheck < 0.5f)
		{
			return;
		}
		Vector3 forward = base.transform.forward;
		Vector3 position = base.transform.position;
		int layerMask = 1503764737;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(position, this.obstacleDetectionRadius, forward, out raycastHit, this.obstacleDetectionRange, layerMask))
		{
			Vector3 point = raycastHit.point;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			RaycastHit raycastHit2;
			if (UnityEngine.Physics.SphereCast(position + Vector3.down * 0.25f + base.transform.right * 0.25f, this.obstacleDetectionRadius, forward, out raycastHit2, this.obstacleDetectionRange, layerMask))
			{
				vector = raycastHit2.point;
			}
			RaycastHit raycastHit3;
			if (UnityEngine.Physics.SphereCast(position + Vector3.down * 0.25f - base.transform.right * 0.25f, this.obstacleDetectionRadius, forward, out raycastHit3, this.obstacleDetectionRange, layerMask))
			{
				vector2 = raycastHit3.point;
			}
			if (vector != Vector3.zero && vector2 != Vector3.zero)
			{
				Plane plane = new Plane(point, vector, vector2);
				Vector3 normal = plane.normal;
				if (normal != Vector3.zero)
				{
					raycastHit.normal = normal;
				}
			}
			this.cachedObstacleNormal = raycastHit.normal;
			this.cachedObstacleDistance = raycastHit.distance;
			this.obstacleAvoidanceScale = 1f - Mathf.InverseLerp(2f, this.obstacleDetectionRange * 0.75f, raycastHit.distance);
		}
		else
		{
			this.obstacleAvoidanceScale = Mathf.MoveTowards(this.obstacleAvoidanceScale, 0f, this.timeSinceLastObstacleCheck * 2f);
			if (this.obstacleAvoidanceScale == 0f)
			{
				this.cachedObstacleDistance = 0f;
			}
		}
		this.timeSinceLastObstacleCheck = 0f;
	}

	// Token: 0x06003A2E RID: 14894 RVA: 0x00168804 File Offset: 0x00166A04
	private void UpdateDirection(float delta)
	{
		Vector3 forward = base.transform.forward;
		Vector3 vector = Vector3Ex.Direction(this.WaterClamp(this.destination), base.transform.position);
		if (this.obstacleAvoidanceScale != 0f)
		{
			Vector3 a;
			if (this.cachedObstacleNormal != Vector3.zero)
			{
				Vector3 lhs = UnityEngine.QuaternionEx.LookRotationForcedUp(this.cachedObstacleNormal, Vector3.up) * Vector3.forward;
				if (Vector3.Dot(lhs, base.transform.right) > Vector3.Dot(lhs, -base.transform.right))
				{
					a = base.transform.right;
				}
				else
				{
					a = -base.transform.right;
				}
			}
			else
			{
				a = base.transform.right;
			}
			vector = a * this.obstacleAvoidanceScale;
			vector.Normalize();
		}
		if (vector != Vector3.zero)
		{
			Quaternion b = Quaternion.LookRotation(vector, Vector3.up);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, delta * this.GetTurnSpeed());
		}
	}

	// Token: 0x06003A2F RID: 14895 RVA: 0x00168920 File Offset: 0x00166B20
	private void UpdatePosition(float delta)
	{
		Vector3 forward = base.transform.forward;
		Vector3 vector = base.transform.position + forward * this.GetCurrentSpeed() * delta;
		vector = this.WaterClamp(vector);
		base.transform.position = vector;
	}

	// Token: 0x06003A30 RID: 14896 RVA: 0x00168970 File Offset: 0x00166B70
	private void UpdateSpeed(float delta)
	{
		this.currentSpeed = Mathf.Lerp(this.currentSpeed, this.GetDesiredSpeed(), delta * 4f);
	}

	// Token: 0x06003A31 RID: 14897 RVA: 0x00168990 File Offset: 0x00166B90
	public void Update()
	{
		if (base.isServer)
		{
			this.Think(UnityEngine.Time.deltaTime);
		}
	}

	// Token: 0x04002603 RID: 9731
	public Vector3 destination;

	// Token: 0x04002604 RID: 9732
	public float minSpeed;

	// Token: 0x04002605 RID: 9733
	public float maxSpeed;

	// Token: 0x04002606 RID: 9734
	public float idealDepth;

	// Token: 0x04002607 RID: 9735
	public float minTurnSpeed = 0.25f;

	// Token: 0x04002608 RID: 9736
	public float maxTurnSpeed = 2f;

	// Token: 0x04002609 RID: 9737
	public float attackCooldown = 7f;

	// Token: 0x0400260A RID: 9738
	public float aggroRange = 15f;

	// Token: 0x0400260B RID: 9739
	public float obstacleDetectionRadius = 1f;

	// Token: 0x0400260C RID: 9740
	public Animator animator;

	// Token: 0x0400260D RID: 9741
	public global::GameObjectRef bloodCloud;

	// Token: 0x0400260E RID: 9742
	public global::GameObjectRef corpsePrefab;

	// Token: 0x0400260F RID: 9743
	private const string SPEARGUN_KILL_STAT = "shark_speargun_kills";

	// Token: 0x04002610 RID: 9744
	[ServerVar]
	public static float forceSurfaceAmount = 0f;

	// Token: 0x04002611 RID: 9745
	[ServerVar]
	public static bool disable = false;

	// Token: 0x04002612 RID: 9746
	private Vector3 spawnPos;

	// Token: 0x04002613 RID: 9747
	private float stoppingDistance = 3f;

	// Token: 0x04002614 RID: 9748
	private float currentSpeed;

	// Token: 0x04002615 RID: 9749
	private float lastStartleTime;

	// Token: 0x04002616 RID: 9750
	private float startleDuration = 1f;

	// Token: 0x04002617 RID: 9751
	private global::SimpleShark.SimpleState[] states;

	// Token: 0x04002618 RID: 9752
	private global::SimpleShark.SimpleState _currentState;

	// Token: 0x04002619 RID: 9753
	private bool sleeping;

	// Token: 0x0400261A RID: 9754
	private List<Vector3> patrolPath = new List<Vector3>();

	// Token: 0x0400261B RID: 9755
	private global::BasePlayer target;

	// Token: 0x0400261C RID: 9756
	private float lastSeenTargetTime;

	// Token: 0x0400261D RID: 9757
	private float nextTargetSearchTime;

	// Token: 0x0400261E RID: 9758
	private static global::BasePlayer[] playerQueryResults = new global::BasePlayer[64];

	// Token: 0x0400261F RID: 9759
	private float minFloorDist = 2f;

	// Token: 0x04002620 RID: 9760
	private float minSurfaceDist = 1f;

	// Token: 0x04002621 RID: 9761
	private float lastTimeAttacked;

	// Token: 0x04002622 RID: 9762
	public float nextAttackTime;

	// Token: 0x04002623 RID: 9763
	private Vector3 cachedObstacleNormal;

	// Token: 0x04002624 RID: 9764
	private float cachedObstacleDistance;

	// Token: 0x04002625 RID: 9765
	private float obstacleAvoidanceScale;

	// Token: 0x04002626 RID: 9766
	private float obstacleDetectionRange = 5f;

	// Token: 0x04002627 RID: 9767
	private float timeSinceLastObstacleCheck;

	// Token: 0x020004B9 RID: 1209
	public class SimpleState
	{
		// Token: 0x06003A34 RID: 14900 RVA: 0x00168A54 File Offset: 0x00166C54
		public SimpleState(global::SimpleShark owner)
		{
			this.entity = owner;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x00168A64 File Offset: 0x00166C64
		public virtual float State_Weight()
		{
			return 0f;
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x00168A6C File Offset: 0x00166C6C
		public virtual void State_Enter()
		{
			this.stateEnterTime = UnityEngine.Time.realtimeSinceStartup;
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x00168A7C File Offset: 0x00166C7C
		public virtual void State_Think(float delta)
		{
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x00168A80 File Offset: 0x00166C80
		public virtual void State_Exit()
		{
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x00168A84 File Offset: 0x00166C84
		public virtual bool CanInterrupt()
		{
			return true;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x00168A88 File Offset: 0x00166C88
		public virtual float TimeInState()
		{
			return UnityEngine.Time.realtimeSinceStartup - this.stateEnterTime;
		}

		// Token: 0x04002628 RID: 9768
		public global::SimpleShark entity;

		// Token: 0x04002629 RID: 9769
		private float stateEnterTime;
	}

	// Token: 0x020004BA RID: 1210
	public class IdleState : global::SimpleShark.SimpleState
	{
		// Token: 0x06003A3B RID: 14907 RVA: 0x00168A98 File Offset: 0x00166C98
		public IdleState(global::SimpleShark owner) : base(owner)
		{
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x00168AA4 File Offset: 0x00166CA4
		public Vector3 GetTargetPatrolPosition()
		{
			return this.entity.patrolPath[this.patrolTargetIndex];
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x00168ABC File Offset: 0x00166CBC
		public override float State_Weight()
		{
			return 1f;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x00168AC4 File Offset: 0x00166CC4
		public override void State_Enter()
		{
			float num = float.PositiveInfinity;
			int num2 = 0;
			for (int i = 0; i < this.entity.patrolPath.Count; i++)
			{
				float num3 = Vector3.Distance(this.entity.patrolPath[i], this.entity.transform.position);
				if (num3 < num)
				{
					num2 = i;
					num = num3;
				}
			}
			this.patrolTargetIndex = num2;
			base.State_Enter();
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x00168B30 File Offset: 0x00166D30
		public override void State_Think(float delta)
		{
			if (Vector3.Distance(this.GetTargetPatrolPosition(), this.entity.transform.position) < this.entity.stoppingDistance)
			{
				this.patrolTargetIndex++;
				if (this.patrolTargetIndex >= this.entity.patrolPath.Count)
				{
					this.patrolTargetIndex = 0;
				}
			}
			if (this.entity.TimeSinceAttacked() >= 120f && this.entity.healthFraction < 1f)
			{
				this.entity.health = this.entity.MaxHealth();
			}
			this.entity.destination = this.entity.WaterClamp(this.GetTargetPatrolPosition());
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x00168BE8 File Offset: 0x00166DE8
		public override void State_Exit()
		{
			base.State_Exit();
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x00168BF0 File Offset: 0x00166DF0
		public override bool CanInterrupt()
		{
			return true;
		}

		// Token: 0x0400262A RID: 9770
		private int patrolTargetIndex;
	}

	// Token: 0x020004BB RID: 1211
	public class AttackState : global::SimpleShark.SimpleState
	{
		// Token: 0x06003A42 RID: 14914 RVA: 0x00168BF4 File Offset: 0x00166DF4
		public AttackState(global::SimpleShark owner) : base(owner)
		{
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x00168C00 File Offset: 0x00166E00
		public override float State_Weight()
		{
			if (!this.entity.HasTarget() || !this.entity.CanAttack())
			{
				return 0f;
			}
			return 10f;
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00168C28 File Offset: 0x00166E28
		public override void State_Enter()
		{
			base.State_Enter();
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x00168C30 File Offset: 0x00166E30
		public override void State_Think(float delta)
		{
			global::BasePlayer target = this.entity.GetTarget();
			if (target == null)
			{
				return;
			}
			if (this.TimeInState() >= 10f)
			{
				this.entity.nextAttackTime = UnityEngine.Time.realtimeSinceStartup + 4f;
				this.entity.Startle();
				return;
			}
			if (this.entity.CanAttack())
			{
				this.entity.Startle();
			}
			float num = Vector3.Distance(this.entity.GetTarget().eyes.position, this.entity.transform.position);
			bool flag = num < 4f;
			if (this.entity.CanAttack() && num <= 2f)
			{
				this.entity.DoAttack();
			}
			if (!flag)
			{
				Vector3 a = Vector3Ex.Direction(this.entity.GetTarget().eyes.position, this.entity.transform.position);
				Vector3 vector = target.eyes.position + a * 10f;
				vector = this.entity.WaterClamp(vector);
				this.entity.destination = vector;
			}
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x00168D50 File Offset: 0x00166F50
		public override void State_Exit()
		{
			base.State_Exit();
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x00168D58 File Offset: 0x00166F58
		public override bool CanInterrupt()
		{
			return true;
		}
	}
}
