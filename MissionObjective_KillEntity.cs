using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000CB9 RID: 3257
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Kill")]
public class MissionObjective_KillEntity : global::MissionObjective
{
	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x06005D6A RID: 23914 RVA: 0x00210798 File Offset: 0x0020E998
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return global::BasePlayer.PingType.Hostile;
		}
	}

	// Token: 0x06005D6B RID: 23915 RVA: 0x0021079C File Offset: 0x0020E99C
	private void CacheSqrDistanceForCompletion()
	{
		this.teamkillDistanceThresholdSqr = this.teamkillDistanceThreshold * this.teamkillDistanceThreshold;
	}

	// Token: 0x06005D6C RID: 23916 RVA: 0x002107B4 File Offset: 0x0020E9B4
	private void EnsureInitialized()
	{
		if (this.isInitialized)
		{
			return;
		}
		this.CacheSqrDistanceForCompletion();
		this.targetPrefabIDs = (from e in this.targetEntities
		where e.isValid
		select e.Get().prefabID).ToArray<uint>();
		this.isInitialized = true;
	}

	// Token: 0x06005D6D RID: 23917 RVA: 0x00210830 File Offset: 0x0020EA30
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.numToKill;
	}

	// Token: 0x06005D6E RID: 23918 RVA: 0x0021086C File Offset: 0x0020EA6C
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.KILL_ENTITY)
		{
			return;
		}
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		this.EnsureInitialized();
		NetworkableId networkIdentifier = payload.NetworkIdentifier;
		uint uintIdentifier = payload.UintIdentifier;
		int intIdentifier = payload.IntIdentifier;
		bool flag = playerFor.net.ID == networkIdentifier;
		if (this.doKillsFromTeamMembersCount)
		{
			if (!flag)
			{
				global::BasePlayer basePlayer = global::BaseNetworkable.serverEntities.Find(networkIdentifier) as global::BasePlayer;
				if (basePlayer == null)
				{
					return;
				}
				if (basePlayer.Team == null)
				{
					return;
				}
				bool flag2 = false;
				using (List<ulong>.Enumerator enumerator = basePlayer.Team.members.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == playerFor.userID)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					return;
				}
				if (this.enableDistanceThresholdForTeamkills && Vector3.SqrMagnitude(basePlayer.transform.position - playerFor.transform.position) > this.teamkillDistanceThresholdSqr)
				{
					return;
				}
			}
		}
		else if (!flag)
		{
			return;
		}
		if (this.mustBeInBiome != (TerrainBiome.Enum)(-1) && (((global::TerrainMeta.BiomeMap == null) ? 2 : global::TerrainMeta.BiomeMap.GetBiomeMaxType(payload.WorldPosition, -1)) & (int)this.mustBeInBiome) == 0)
		{
			return;
		}
		uint[] array = this.targetPrefabIDs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == uintIdentifier)
			{
				instance.objectiveStatuses[index].progressCurrent += (float)intIdentifier;
				if (instance.objectiveStatuses[index].progressCurrent >= (float)this.numToKill)
				{
					base.CompleteObjective(index, instance, playerFor);
				}
				playerFor.DeregisterPingedEntitiesOfType(global::BasePlayer.PingType.Hostile);
				playerFor.MissionsDirty(true);
				return;
			}
		}
	}

	// Token: 0x06005D6F RID: 23919 RVA: 0x00210A40 File Offset: 0x0020EC40
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!this.shouldUpdateMissionLocation || !base.IsStarted(index, instance))
		{
			return;
		}
		ref RealTimeSince ptr = ref instance.objectiveStatuses[index].sinceLastThink;
		if (ptr < 1f)
		{
			return;
		}
		this.EnsureInitialized();
		ptr = 0f;
		if (this.searchFilter == null)
		{
			this.searchFilter = ((global::BaseCombatEntity e) => this.targetPrefabIDs.TryFindWith((uint id) => id, e.prefabID, null) != null && e.IsAlive());
		}
		if (!base.IsCompleted(index, instance))
		{
			assignee.DeregisterPingedEntitiesOfType(global::BasePlayer.PingType.Hostile);
			global::BaseCombatEntity baseCombatEntity;
			if (base.TryFindNearby<global::BaseCombatEntity>(assignee.transform.position, this.searchFilter, out baseCombatEntity, this.pingTargets ? 200f : 20f))
			{
				base.SetObjectiveWorldLocation(index, instance, baseCombatEntity.transform.position);
				assignee.MissionsDirty(false);
				if (this.pingTargets)
				{
					assignee.RegisterPingedEntity(baseCombatEntity, global::BasePlayer.PingType.Hostile);
				}
			}
		}
	}

	// Token: 0x04004C1D RID: 19485
	public global::BaseEntityRef[] targetEntities;

	// Token: 0x04004C1E RID: 19486
	public int numToKill;

	// Token: 0x04004C1F RID: 19487
	public bool shouldUpdateMissionLocation;

	// Token: 0x04004C20 RID: 19488
	public bool pingTargets;

	// Token: 0x04004C21 RID: 19489
	public bool doKillsFromTeamMembersCount;

	// Token: 0x04004C22 RID: 19490
	[Tooltip("If enabled, the player must be within the defined distance threshold of the team member which initiated the kill for the objective to progress.")]
	public bool enableDistanceThresholdForTeamkills;

	// Token: 0x04004C23 RID: 19491
	public float teamkillDistanceThreshold = 50f;

	// Token: 0x04004C24 RID: 19492
	public TerrainBiome.Enum mustBeInBiome = (TerrainBiome.Enum)(-1);

	// Token: 0x04004C25 RID: 19493
	private bool isInitialized;

	// Token: 0x04004C26 RID: 19494
	private uint[] targetPrefabIDs;

	// Token: 0x04004C27 RID: 19495
	private float teamkillDistanceThresholdSqr;

	// Token: 0x04004C28 RID: 19496
	private Func<global::BaseCombatEntity, bool> searchFilter;
}
