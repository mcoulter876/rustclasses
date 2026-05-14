using System;
using System.Collections.Generic;
using ConVar;
using Oxide.Core;
using Rust.Ai;
using UnityEngine;

// Token: 0x0200075A RID: 1882
public class AIBrainSenses
{
	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x0600445A RID: 17498 RVA: 0x00199908 File Offset: 0x00197B08
	public float TimeSinceThreat
	{
		get
		{
			return UnityEngine.Time.realtimeSinceStartup - this.LastThreatTimestamp;
		}
	}

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x0600445B RID: 17499 RVA: 0x00199918 File Offset: 0x00197B18
	// (set) Token: 0x0600445C RID: 17500 RVA: 0x00199920 File Offset: 0x00197B20
	public Rust.Ai.SimpleAIMemory Memory { get; set; } = new Rust.Ai.SimpleAIMemory();

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x0600445D RID: 17501 RVA: 0x0019992C File Offset: 0x00197B2C
	public float TargetLostRange
	{
		get
		{
			return this.targetLostRange;
		}
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x0600445E RID: 17502 RVA: 0x00199934 File Offset: 0x00197B34
	// (set) Token: 0x0600445F RID: 17503 RVA: 0x0019993C File Offset: 0x00197B3C
	public bool ignoreSafeZonePlayers { get; set; }

	// Token: 0x06004460 RID: 17504 RVA: 0x00199948 File Offset: 0x00197B48
	public void Init(global::BaseEntity owner, global::BaseAIBrain brain, float memoryDuration, float range, float targetLostRange, float visionCone, bool checkVision, bool checkLOS, bool ignoreNonVisionSneakers, float listenRange, bool hostileTargetsOnly, bool senseFriendlies, bool ignoreSafeZonePlayers, global::EntityType senseTypes, bool refreshKnownLOS)
	{
		this.aiCaresAbout = new Func<global::BaseEntity, bool>(this.AiCaresAbout);
		this.owner = owner;
		this.brain = brain;
		this.MemoryDuration = memoryDuration;
		this.ownerAttack = (owner as global::IAIAttack);
		this.playerOwner = (owner as global::BasePlayer);
		this.maxRange = range;
		this.targetLostRange = targetLostRange;
		this.visionCone = visionCone;
		this.checkVision = checkVision;
		this.checkLOS = checkLOS;
		this.ignoreNonVisionSneakers = ignoreNonVisionSneakers;
		this.listenRange = listenRange;
		this.hostileTargetsOnly = hostileTargetsOnly;
		this.senseFriendlies = senseFriendlies;
		this.ignoreSafeZonePlayers = ignoreSafeZonePlayers;
		this.senseTypes = senseTypes;
		this.LastThreatTimestamp = UnityEngine.Time.realtimeSinceStartup;
		this.refreshKnownLOS = refreshKnownLOS;
		this.ownerSenses = (owner as global::IAISenses);
		this.knownPlayersLOSUpdateInterval = ((owner is global::HumanNPC) ? global::AIBrainSenses.HumanKnownPlayersLOSUpdateInterval : global::AIBrainSenses.KnownPlayersLOSUpdateInterval);
	}

	// Token: 0x06004461 RID: 17505 RVA: 0x00199A28 File Offset: 0x00197C28
	public void DelaySenseUpdate(float delay)
	{
		this.nextUpdateTime = UnityEngine.Time.time + delay;
	}

	// Token: 0x06004462 RID: 17506 RVA: 0x00199A38 File Offset: 0x00197C38
	public void Update()
	{
		if (this.owner == null)
		{
			return;
		}
		this.UpdateSenses();
		this.UpdateKnownPlayersLOS();
	}

	// Token: 0x06004463 RID: 17507 RVA: 0x00199A58 File Offset: 0x00197C58
	private void UpdateSenses()
	{
		if (UnityEngine.Time.time < this.nextUpdateTime)
		{
			return;
		}
		this.nextUpdateTime = UnityEngine.Time.time + global::AIBrainSenses.UpdateInterval;
		if (this.senseTypes != (global::EntityType)0)
		{
			if (this.senseTypes == global::EntityType.Player)
			{
				this.SensePlayers();
			}
			else
			{
				this.SenseBrains();
				if (this.senseTypes.HasFlag(global::EntityType.Player))
				{
					this.SensePlayers();
				}
			}
		}
		this.Memory.Forget(this.MemoryDuration);
	}

	// Token: 0x06004464 RID: 17508 RVA: 0x00199AD4 File Offset: 0x00197CD4
	public void UpdateKnownPlayersLOS()
	{
		if (UnityEngine.Time.time < this.nextKnownPlayersLOSUpdateTime)
		{
			return;
		}
		this.nextKnownPlayersLOSUpdateTime = UnityEngine.Time.time + this.knownPlayersLOSUpdateInterval;
		foreach (global::BaseEntity baseEntity in this.Memory.Players)
		{
			if (!(baseEntity == null) && !baseEntity.IsNpc)
			{
				bool flag = this.ownerAttack.CanSeeTarget(baseEntity);
				this.Memory.SetLOS(baseEntity, flag);
				if (this.refreshKnownLOS && this.owner != null && flag && Vector3.Distance(baseEntity.transform.position, this.owner.transform.position) <= this.TargetLostRange)
				{
					this.Memory.SetKnown(baseEntity, this.owner, this);
				}
			}
		}
	}

	// Token: 0x06004465 RID: 17509 RVA: 0x00199BCC File Offset: 0x00197DCC
	private void SensePlayers()
	{
		int playersInSphereFast = global::BaseEntity.Query.Server.GetPlayersInSphereFast(this.owner.transform.position, this.maxRange, global::AIBrainSenses.playerQueryResults, this.aiCaresAbout);
		for (int i = 0; i < playersInSphereFast; i++)
		{
			global::BasePlayer ent = global::AIBrainSenses.playerQueryResults[i];
			this.Memory.SetKnown(ent, this.owner, this);
		}
	}

	// Token: 0x06004466 RID: 17510 RVA: 0x00199C2C File Offset: 0x00197E2C
	private void SenseBrains()
	{
		int brainsInSphereFast = global::BaseEntity.Query.Server.GetBrainsInSphereFast(this.owner.transform.position, this.maxRange, global::AIBrainSenses.queryResults, this.aiCaresAbout);
		for (int i = 0; i < brainsInSphereFast; i++)
		{
			global::BaseEntity ent = global::AIBrainSenses.queryResults[i];
			this.Memory.SetKnown(ent, this.owner, this);
		}
	}

	// Token: 0x06004467 RID: 17511 RVA: 0x00199C8C File Offset: 0x00197E8C
	private bool AiCaresAbout(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!entity.isServer)
		{
			return false;
		}
		if (entity.EqualNetID(this.owner))
		{
			return false;
		}
		if (entity.Health() <= 0f)
		{
			return false;
		}
		if (entity.IsTransferProtected())
		{
			return false;
		}
		if (!this.IsValidSenseType(entity))
		{
			return false;
		}
		global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null)
		{
			if (basePlayer.IsDead())
			{
				return false;
			}
			if (this.ignoreTutorialPlayers && basePlayer.IsInTutorial)
			{
				return false;
			}
		}
		if (this.ignoreSafeZonePlayers && basePlayer != null && basePlayer.InSafeZone())
		{
			return false;
		}
		if (this.listenRange > 0f && baseCombatEntity != null && baseCombatEntity.TimeSinceLastNoise <= 1f && baseCombatEntity.CanLastNoiseBeHeard(this.owner.transform.position, this.listenRange))
		{
			return true;
		}
		if (this.senseFriendlies && this.ownerSenses != null && this.ownerSenses.IsFriendly(entity))
		{
			return true;
		}
		float num = float.PositiveInfinity;
		if (baseCombatEntity != null && ConVar.AI.accuratevisiondistance)
		{
			num = Vector3.Distance(this.owner.transform.position, baseCombatEntity.transform.position);
			if (num > this.maxRange)
			{
				return false;
			}
		}
		if (this.checkVision && !this.IsTargetInVision(entity))
		{
			if (!this.ignoreNonVisionSneakers)
			{
				return false;
			}
			if (basePlayer != null && !basePlayer.IsNpc)
			{
				if (!ConVar.AI.accuratevisiondistance)
				{
					num = Vector3.Distance(this.owner.transform.position, basePlayer.transform.position);
				}
				if ((basePlayer.IsDucked() && num >= this.brain.IgnoreSneakersMaxDistance) || num >= this.brain.IgnoreNonVisionMaxDistance)
				{
					return false;
				}
			}
		}
		if (this.hostileTargetsOnly && baseCombatEntity != null && !baseCombatEntity.IsHostile() && !(baseCombatEntity is global::ScarecrowNPC))
		{
			return false;
		}
		if (this.checkLOS && this.ownerAttack != null)
		{
			bool flag = this.ownerAttack.CanSeeTarget(entity);
			this.Memory.SetLOS(entity, flag);
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004468 RID: 17512 RVA: 0x00199EA4 File Offset: 0x001980A4
	private bool IsValidSenseType(global::BaseEntity ent)
	{
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			if (basePlayer.IsNpc)
			{
				if (ent is global::BasePet)
				{
					return true;
				}
				if (ent is global::ScarecrowNPC)
				{
					return true;
				}
				if (this.senseTypes.HasFlag(global::EntityType.BasePlayerNPC))
				{
					return true;
				}
			}
			else if (this.senseTypes.HasFlag(global::EntityType.Player))
			{
				return true;
			}
		}
		return (this.senseTypes.HasFlag(global::EntityType.NPC) && ent is global::BaseNpc) || (this.senseTypes.HasFlag(global::EntityType.WorldItem) && ent is global::WorldItem) || (this.senseTypes.HasFlag(global::EntityType.Corpse) && ent is global::BaseCorpse) || (this.senseTypes.HasFlag(global::EntityType.TimedExplosive) && ent is global::TimedExplosive) || (this.senseTypes.HasFlag(global::EntityType.Chair) && ent is global::BaseChair);
	}

	// Token: 0x06004469 RID: 17513 RVA: 0x00199FC0 File Offset: 0x001981C0
	private bool IsTargetInVision(global::BaseEntity target)
	{
		Vector3 rhs = Vector3Ex.Direction(target.transform.position, this.owner.transform.position);
		return Vector3.Dot((this.playerOwner != null) ? this.playerOwner.eyes.BodyForward() : this.owner.transform.forward, rhs) >= this.visionCone;
	}

	// Token: 0x0600446A RID: 17514 RVA: 0x0019A030 File Offset: 0x00198230
	public global::BaseEntity GetNearestPlayer(float rangeFraction)
	{
		return this.GetNearest(this.Memory.Players, rangeFraction);
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x0600446B RID: 17515 RVA: 0x0019A044 File Offset: 0x00198244
	public List<global::BaseEntity> Players
	{
		get
		{
			return this.Memory.Players;
		}
	}

	// Token: 0x0600446C RID: 17516 RVA: 0x0019A054 File Offset: 0x00198254
	public global::BaseEntity GetNearestThreat(float rangeFraction)
	{
		return this.GetNearest(this.Memory.Threats, rangeFraction);
	}

	// Token: 0x0600446D RID: 17517 RVA: 0x0019A068 File Offset: 0x00198268
	public global::BaseEntity GetNearestTarget(float rangeFraction)
	{
		return this.GetNearest(this.Memory.Targets, rangeFraction);
	}

	// Token: 0x0600446E RID: 17518 RVA: 0x0019A07C File Offset: 0x0019827C
	private global::BaseEntity GetNearest(List<global::BaseEntity> entities, float rangeFraction)
	{
		if (entities == null || entities.Count == 0)
		{
			return null;
		}
		float positiveInfinity = float.PositiveInfinity;
		global::BaseEntity result = null;
		foreach (global::BaseEntity baseEntity in entities)
		{
			if (!(baseEntity == null) && baseEntity.Health() > 0f && Interface.CallHook("OnNpcTarget", this.owner, baseEntity) == null)
			{
				float num = Vector3.Distance(baseEntity.transform.position, this.owner.transform.position);
				if (num <= rangeFraction * this.maxRange && num < positiveInfinity)
				{
					result = baseEntity;
				}
			}
		}
		return result;
	}

	// Token: 0x040031BB RID: 12731
	[ServerVar]
	public static float UpdateInterval = 0.5f;

	// Token: 0x040031BC RID: 12732
	[ServerVar]
	public static float HumanKnownPlayersLOSUpdateInterval = 0.2f;

	// Token: 0x040031BD RID: 12733
	[ServerVar]
	public static float KnownPlayersLOSUpdateInterval = 0.5f;

	// Token: 0x040031BE RID: 12734
	public float knownPlayersLOSUpdateInterval = 0.2f;

	// Token: 0x040031BF RID: 12735
	[NonSerialized]
	public float MemoryDuration = 10f;

	// Token: 0x040031C0 RID: 12736
	[NonSerialized]
	public float LastThreatTimestamp;

	// Token: 0x040031C1 RID: 12737
	[NonSerialized]
	public float TimeInAgressiveState;

	// Token: 0x040031C3 RID: 12739
	public static global::BaseEntity[] queryResults = new global::BaseEntity[64];

	// Token: 0x040031C4 RID: 12740
	public static global::BasePlayer[] playerQueryResults = new global::BasePlayer[64];

	// Token: 0x040031C5 RID: 12741
	public float nextUpdateTime;

	// Token: 0x040031C6 RID: 12742
	public float nextKnownPlayersLOSUpdateTime;

	// Token: 0x040031C7 RID: 12743
	public global::BaseEntity owner;

	// Token: 0x040031C8 RID: 12744
	public global::BasePlayer playerOwner;

	// Token: 0x040031C9 RID: 12745
	public global::IAISenses ownerSenses;

	// Token: 0x040031CA RID: 12746
	public float maxRange;

	// Token: 0x040031CB RID: 12747
	public float targetLostRange;

	// Token: 0x040031CC RID: 12748
	public float visionCone;

	// Token: 0x040031CD RID: 12749
	public bool checkVision;

	// Token: 0x040031CE RID: 12750
	public bool checkLOS;

	// Token: 0x040031CF RID: 12751
	public bool ignoreNonVisionSneakers;

	// Token: 0x040031D0 RID: 12752
	public float listenRange;

	// Token: 0x040031D1 RID: 12753
	public bool hostileTargetsOnly;

	// Token: 0x040031D2 RID: 12754
	public bool senseFriendlies;

	// Token: 0x040031D3 RID: 12755
	public bool refreshKnownLOS;

	// Token: 0x040031D5 RID: 12757
	[NonSerialized]
	public bool ignoreTutorialPlayers;

	// Token: 0x040031D6 RID: 12758
	public global::EntityType senseTypes;

	// Token: 0x040031D7 RID: 12759
	public global::IAIAttack ownerAttack;

	// Token: 0x040031D8 RID: 12760
	[NonSerialized]
	public global::BaseAIBrain brain;

	// Token: 0x040031D9 RID: 12761
	private Func<global::BaseEntity, bool> aiCaresAbout;
}
