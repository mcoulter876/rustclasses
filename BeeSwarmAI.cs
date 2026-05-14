using System;
using ConVar;
using Facepunch;
using Rust.Ai;
using UnityEngine;

// Token: 0x02000446 RID: 1094
public class BeeSwarmAI : global::BaseCombatEntity, global::ISplashable
{
	// Token: 0x06003827 RID: 14375 RVA: 0x001602D4 File Offset: 0x0015E4D4
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06003828 RID: 14376 RVA: 0x001602E0 File Offset: 0x0015E4E0
	private void Update()
	{
		this.DoAI();
	}

	// Token: 0x06003829 RID: 14377 RVA: 0x001602E8 File Offset: 0x0015E4E8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk)
		{
			this.Die(null);
		}
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x00160300 File Offset: 0x0015E500
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		}
	}

	// Token: 0x0600382B RID: 14379 RVA: 0x00160320 File Offset: 0x0015E520
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		this.timeSinceHadTarget = 0f;
		base.InvokeRandomized(delegate
		{
			global::BeeSwarmAI.updateBeeSwarmThink.Add(this);
		}, 0f, 1f, 0.05f);
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x00160374 File Offset: 0x0015E574
	public void SetHasCameFromAHive(bool cameFromHive)
	{
		this.hasCameFromAHive = cameFromHive;
	}

	// Token: 0x0600382D RID: 14381 RVA: 0x00160380 File Offset: 0x0015E580
	public void SetTarget(global::BasePlayer ply)
	{
		this.targetPlayer = ply;
	}

	// Token: 0x0600382E RID: 14382 RVA: 0x0016038C File Offset: 0x0015E58C
	private void ThinkAI()
	{
		using (TimeWarning.New("BeeSwarmAI.ThinkAI", 0))
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
			{
				if (!global::BeeSwarmAI.disable)
				{
					if (this.hasCameFromAHive)
					{
						if (ConVar.AI.ignoreplayers)
						{
							return;
						}
						if (!ConVar.AI.think)
						{
							return;
						}
					}
					else if (ConVar.AI.effectaiweapons)
					{
						if (ConVar.AI.ignoreplayers)
						{
							return;
						}
						if (!ConVar.AI.think)
						{
							return;
						}
					}
					if (this.targetPlayer == null)
					{
						this.targetPlayer = global::BeeSwarmAI.FindTarget(base.transform);
						if (this.targetPlayer != null)
						{
							this.targetPlayerLastWaterLevel = this.targetPlayer.metabolism.wetness.value;
							this.timeSinceHadTarget = 0f;
							base.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
						}
					}
					this.ValidateTarget();
					if (this.IsSmoke())
					{
						this.StartDie();
					}
					if (this.timeSinceHadTarget > global::BeeSwarmAI.killWithoutTargetTime)
					{
						this.StartDie();
					}
				}
			}
		}
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x001604B0 File Offset: 0x0015E6B0
	private bool IsSmoke()
	{
		bool result;
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			SingletonComponent<global::SmokeGrenadeManager>.Instance.GetSmokeAround(base.transform.position, 5f, pooledList);
			result = (pooledList != null && pooledList.Count > 0);
		}
		return result;
	}

	// Token: 0x06003830 RID: 14384 RVA: 0x0016050C File Offset: 0x0015E70C
	private void DoAI()
	{
		using (TimeWarning.New("BeeSwarmAI.DoAI", 0))
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
			{
				if (!global::BeeSwarmAI.disable)
				{
					if (!(this.targetPlayer == null))
					{
						this.SteerToPlayer();
						Quaternion b = Quaternion.LookRotation(this.targetPlayer.transform.position - base.transform.position);
						base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, UnityEngine.Time.deltaTime * 2f);
						if (this.targetPlayer != null)
						{
							this.targetPlayerLastWaterLevel = this.targetPlayer.metabolism.wetness.value;
						}
					}
				}
			}
		}
	}

	// Token: 0x06003831 RID: 14385 RVA: 0x001605F0 File Offset: 0x0015E7F0
	private bool IsFire(out Vector3 firePosition)
	{
		bool result;
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			SingletonComponent<global::NpcFireManager>.Instance.GetFiresAround(this.GetTargetEyesPosition(), 2f, pooledList);
			firePosition = Vector3.zero;
			foreach (global::BaseEntity baseEntity in pooledList)
			{
				if (!(baseEntity == null) && !baseEntity.IsDestroyed)
				{
					if (baseEntity is global::FlameThrower && Vector3.Distance(base.transform.position, baseEntity.transform.position) < global::BeeSwarmAI.flameSettingDistance)
					{
						this.SetOnFire();
					}
					firePosition = baseEntity.transform.position;
				}
			}
			result = (pooledList.Count > 0);
		}
		return result;
	}

	// Token: 0x06003832 RID: 14386 RVA: 0x001606D4 File Offset: 0x0015E8D4
	public Vector3 GetTargetEyesPosition()
	{
		Vector3 result = Vector3.zero;
		if (this.targetPlayer.eyes == null)
		{
			result = this.targetPlayer.transform.position + new Vector3(0f, 1f, 0f);
		}
		else
		{
			result = this.targetPlayer.eyes.position;
		}
		return result;
	}

	// Token: 0x06003833 RID: 14387 RVA: 0x00160738 File Offset: 0x0015E938
	private void ValidateTarget()
	{
		if (this.targetPlayer == null || this.targetPlayer.InSafeZone() || this.targetPlayer.IsDead())
		{
			this.targetPlayer = null;
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
			return;
		}
		if (this.targetPlayer.metabolism.wetness.value > global::BeeSwarmAI.waterThreshold || this.targetPlayer.TimeSinceLastWaterSplash < 1f || this.targetPlayer.WaterFactor() > 0.5f)
		{
			this.targetPlayer = null;
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
			return;
		}
		if (Vector3.Distance(base.transform.position, this.targetPlayer.transform.position) > global::BeeSwarmAI.breakRange)
		{
			this.targetPlayer = null;
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
			return;
		}
		Vector3 p = this.targetPlayer.transform.position + new Vector3(0f, 1f, 0f);
		if (!global::GamePhysics.LineOfSight(base.transform.position, p, 1218519041, null))
		{
			this.targetPlayer = null;
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
			return;
		}
	}

	// Token: 0x06003834 RID: 14388 RVA: 0x00160874 File Offset: 0x0015EA74
	private void SetOnFire()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		base.Invoke(new Action(this.StartDie), 1f);
	}

	// Token: 0x06003835 RID: 14389 RVA: 0x001608A8 File Offset: 0x0015EAA8
	private void SteerToPlayer()
	{
		Vector3 targetEyesPosition = this.GetTargetEyesPosition();
		Vector3 localTarget = base.transform.InverseTransformPoint(targetEyesPosition);
		Vector3 b;
		if (this.IsFire(out b))
		{
			float num = 5f;
			Vector3 a = base.transform.position - b;
			if (a.magnitude < num)
			{
				a.Normalize();
				base.transform.position += a * this.moveSpeed * UnityEngine.Time.deltaTime;
				return;
			}
		}
		if (Mathf.Abs(localTarget.magnitude) <= this.stopThreshold)
		{
			return;
		}
		this.SteerToTarget(localTarget);
	}

	// Token: 0x06003836 RID: 14390 RVA: 0x00160948 File Offset: 0x0015EB48
	private void SteerToTarget(Vector3 localTarget)
	{
		float d = Mathf.Clamp(localTarget.y, -1f, 1f);
		float d2 = Mathf.Clamp(localTarget.x, -1f, 1f);
		Vector3 a = base.transform.forward + base.transform.right * d2 + base.transform.up * d;
		a.Normalize();
		base.transform.position += a * this.moveSpeed * UnityEngine.Time.deltaTime;
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x001609EC File Offset: 0x0015EBEC
	private void StartDie()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
		this.timeSinceEgress = 0f;
		int num = (UnityEngine.Random.Range(0, 2) == 0) ? -1 : 1;
		int num2 = (UnityEngine.Random.Range(0, 2) == 0) ? -1 : 1;
		this.egressDirection = Vector3.right * (float)num + Vector3.forward * (float)num2;
		base.InvokeRepeating(new Action(this.Egress), 0f, 0f);
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x00160A80 File Offset: 0x0015EC80
	public static global::BasePlayer FindTarget(Transform transform)
	{
		global::BasePlayer result;
		using (TimeWarning.New("BeeSwarmAI.FindTarget", 0))
		{
			using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
			{
				global::BaseEntity.Query.Server.GetPlayersInSphere(transform.position, global::BeeSwarmAI.searchRange, pooledList, global::BaseEntity.Query.DistanceCheckType.OnlyCenter, true);
				global::BasePlayer basePlayer = null;
				float num = float.MaxValue;
				foreach (global::BasePlayer basePlayer2 in pooledList)
				{
					if (!Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer2) && !basePlayer2.InSafeZone() && !basePlayer2.IsInTutorial && !basePlayer2.IsDead() && basePlayer2.metabolism.wetness.value <= global::BeeSwarmAI.waterThreshold)
					{
						Vector3 p = basePlayer2.transform.position + new Vector3(0f, 1f, 0f);
						if (global::GamePhysics.LineOfSight(transform.position, p, 1218519041, null))
						{
							float sqrMagnitude = (basePlayer2.transform.position - transform.position).sqrMagnitude;
							if (sqrMagnitude < num)
							{
								num = sqrMagnitude;
								basePlayer = basePlayer2;
							}
						}
					}
				}
				result = basePlayer;
			}
		}
		return result;
	}

	// Token: 0x06003839 RID: 14393 RVA: 0x00160C10 File Offset: 0x0015EE10
	private bool IsUnderWater(global::BasePlayer ply)
	{
		return Mathf.Abs(global::WaterSystem.OceanLevel - this.GetTargetEyesPosition().y) > 1f;
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x00160C30 File Offset: 0x0015EE30
	private void Egress()
	{
		base.transform.rotation = Quaternion.LookRotation(this.egressDirection);
		this.SteerToTarget(this.egressDirection);
		if (this.timeSinceEgress > 10f)
		{
			this.Die(null);
		}
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x00160C70 File Offset: 0x0015EE70
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !(splashType == null) && splashType.shortname != null && !base.HasFlag(global::BaseEntity.Flags.Reserved13) && amount > 0;
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x00160C9C File Offset: 0x0015EE9C
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		float num = base.health - 10f;
		if (num > 0f)
		{
			base.Hurt(num);
		}
		if (base.health <= 10f)
		{
			this.StartDie();
		}
		return amount;
	}

	// Token: 0x040023FC RID: 9212
	[Header("Settings")]
	public float moveSpeed = 2f;

	// Token: 0x040023FD RID: 9213
	public float stopThreshold = 0.2f;

	// Token: 0x040023FE RID: 9214
	[Header("Animation")]
	public float ReductionAmount;

	// Token: 0x040023FF RID: 9215
	public float ReductionDuration;

	// Token: 0x04002400 RID: 9216
	public float Frequency;

	// Token: 0x04002401 RID: 9217
	public ParticleSystem PSystem;

	// Token: 0x04002402 RID: 9218
	public Light OnFireLight;

	// Token: 0x04002403 RID: 9219
	public ParticleSystemForceField AngerForceField;

	// Token: 0x04002404 RID: 9220
	private Vector3 pastPosition = Vector3.one;

	// Token: 0x04002405 RID: 9221
	private Vector3 velocity = Vector3.zero;

	// Token: 0x04002406 RID: 9222
	public const global::BaseEntity.Flags IsAngry = global::BaseEntity.Flags.Reserved12;

	// Token: 0x04002407 RID: 9223
	public const global::BaseEntity.Flags IsDying = global::BaseEntity.Flags.Reserved13;

	// Token: 0x04002408 RID: 9224
	public const global::BaseEntity.Flags HasTarget = global::BaseEntity.Flags.Reserved14;

	// Token: 0x04002409 RID: 9225
	[ServerVar(Help = "How long a swarm will stick around without a target")]
	public static float killWithoutTargetTime = 150f;

	// Token: 0x0400240A RID: 9226
	[ServerVar(Help = "How far away fire has to be to set the swarm on fire")]
	public static float flameSettingDistance = 5.5f;

	// Token: 0x0400240B RID: 9227
	[ServerVar(Help = "How much water a player needs to be in to be ignored")]
	public static float waterThreshold = 0.6f;

	// Token: 0x0400240C RID: 9228
	[ServerVar(Help = "Range to find new targets")]
	public static float searchRange = 10f;

	// Token: 0x0400240D RID: 9229
	[ServerVar(Help = "Range to leave current target alone (should be higher than search)")]
	public static float breakRange = 15f;

	// Token: 0x0400240E RID: 9230
	[ServerVar(Help = "How many milliseconds to spend on thinking per frame")]
	public static float think_budget_ms = 0.1f;

	// Token: 0x0400240F RID: 9231
	[ServerVar]
	public static bool disable = false;

	// Token: 0x04002410 RID: 9232
	public static Translate.Phrase BeeHelpPhrase = new global::TokenisedPhrase("bee.tip.help", "Throw water, light a fire, or put on a hazmat suit to deal with the bees.");

	// Token: 0x04002411 RID: 9233
	private global::BasePlayer targetPlayer;

	// Token: 0x04002412 RID: 9234
	private TimeSince timeSinceHadTarget;

	// Token: 0x04002413 RID: 9235
	private float targetPlayerLastWaterLevel;

	// Token: 0x04002414 RID: 9236
	private bool hasCameFromAHive;

	// Token: 0x04002415 RID: 9237
	public static global::BeeSwarmAI.UpdateBeeSwarmThink updateBeeSwarmThink = new global::BeeSwarmAI.UpdateBeeSwarmThink();

	// Token: 0x04002416 RID: 9238
	private TimeSince timeSinceEgress;

	// Token: 0x04002417 RID: 9239
	private Vector3 egressDirection = Vector3.one;

	// Token: 0x02000447 RID: 1095
	public class UpdateBeeSwarmThink : ObjectWorkQueue<global::BeeSwarmAI>
	{
		// Token: 0x06003840 RID: 14400 RVA: 0x00160D9C File Offset: 0x0015EF9C
		protected override void RunJob(global::BeeSwarmAI entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.ThinkAI();
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00160DB0 File Offset: 0x0015EFB0
		protected override bool ShouldAdd(global::BeeSwarmAI entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
