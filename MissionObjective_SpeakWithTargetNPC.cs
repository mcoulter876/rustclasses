using System;
using ConVar;
using UnityEngine;

// Token: 0x02000CC8 RID: 3272
public class MissionObjective_SpeakWithTargetNPC : global::MissionObjective
{
	// Token: 0x06005DB3 RID: 23987 RVA: 0x00211F3C File Offset: 0x0021013C
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (string.IsNullOrWhiteSpace(this.RequireProximityToPosition))
		{
			Debug.LogError("RequireProximityToPosition is not set on objective " + base.name, this);
			return;
		}
		Vector3 origin;
		if (!instance.missionPoints.TryGetValue(this.RequireProximityToPosition, out origin))
		{
			Debug.LogError("No mission point found for " + this.RequireProximityToPosition + " on objective " + base.name, this);
			return;
		}
		if (this.searchFilter == null)
		{
			this.searchFilter = ((global::BaseEntity entity) => this.TargetNPC.isValid && this.TargetNPC.Get() != null && this.TargetNPC.Get().prefabID == entity.prefabID);
		}
		global::BaseEntity baseEntity;
		if (!base.TryFindNearby<global::BaseEntity>(origin, this.searchFilter, out baseEntity, 100f))
		{
			Debug.LogError("Failed to find an entity for " + this.TargetNPC.resourcePath + " on objective " + base.name, this);
			return;
		}
		base.SetObjectiveWorldLocation(index, instance, baseEntity.transform.position);
		if (this.showPing && playerFor.IsInTutorial)
		{
			playerFor.RegisterPingedEntity(baseEntity, this.PingType);
			return;
		}
	}

	// Token: 0x06005DB4 RID: 23988 RVA: 0x00212038 File Offset: 0x00210238
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.CONVERSATION)
		{
			return;
		}
		global::BaseMission mission = instance.GetMission();
		if (mission == null)
		{
			Debug.LogError(string.Format("Failed to retrieve mission from mission instance ID {0}", instance.missionID));
			return;
		}
		if (ConVar.Debugging.printMissionSpeakInfo)
		{
			Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} instance IsCompleted:{2} CanProgress:{3}, amount: {4}", new object[]
			{
				base.name,
				mission.name,
				base.IsCompleted(index, instance),
				base.CanProgress(index, instance),
				amount
			}));
		}
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (!base.CanProgress(index, instance))
		{
			return;
		}
		global::BaseEntity baseEntity;
		if (!global::BaseNetworkable.serverEntities.TryGetEntity(payload.NetworkIdentifier, out baseEntity))
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} failed to find a entity from payload NetworkIdentifier: {2}", base.name, mission.name, payload.NetworkIdentifier));
			}
			return;
		}
		if (baseEntity.prefabID != this.TargetNPC.Get().prefabID)
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} entity {2} provided from payload NetworkIdentifier: {3} has prefabID: {4} which does not match target prefabID: {5}", new object[]
				{
					base.name,
					mission.name,
					baseEntity.name,
					payload.NetworkIdentifier,
					baseEntity.prefabID,
					this.TargetNPC.Get().prefabID
				}), baseEntity);
			}
			return;
		}
		if (!string.IsNullOrWhiteSpace(this.RequireProximityToPosition))
		{
			Vector3 vector;
			if (!instance.missionPoints.TryGetValue(this.RequireProximityToPosition, out vector))
			{
				if (ConVar.Debugging.printMissionSpeakInfo)
				{
					Debug.Log(string.Concat(new string[]
					{
						"[MissionSpeakInfo] objective ",
						base.name,
						" on ",
						mission.name,
						" failed to find mission point for ",
						this.RequireProximityToPosition
					}));
				}
				return;
			}
			float num = Vector3.SqrMagnitude(vector - baseEntity.transform.position);
			float num2 = this.MinimumDistanceToMissionPoint * this.MinimumDistanceToMissionPoint;
			if (num > num2)
			{
				if (ConVar.Debugging.printMissionSpeakInfo)
				{
					Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} entity {2} provided from payload NetworkIdentifier: {3} is {4} square distance away from point {5}, minimum square distance is {6}", new object[]
					{
						base.name,
						mission.name,
						baseEntity.name,
						payload.NetworkIdentifier,
						num,
						vector,
						num2
					}), baseEntity);
				}
				return;
			}
		}
		if (!Mathf.Approximately(amount, 1f))
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} supplied amount {2} is not approximately 1f", base.name, mission.name, amount));
			}
			return;
		}
		bool flag = true;
		foreach (global::ItemAmount itemAmount in this.requiredReturnItems)
		{
			if ((float)playerFor.inventory.GetAmount(itemAmount.itemDef.itemid, false) < itemAmount.amount)
			{
				flag = false;
				break;
			}
		}
		if (mission.HasRewards())
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} CheckRewardsSpace: {2}", base.name, mission.name, playerFor.HasSpaceForMissionRewards(instance, false)));
			}
			if (flag && this.destroyReturnItems)
			{
				if (!playerFor.HasSpaceForMissionRewards(instance, true))
				{
					return;
				}
				foreach (global::ItemAmount itemAmount2 in this.requiredReturnItems)
				{
					playerFor.inventory.Take(null, itemAmount2.itemDef.itemid, (int)itemAmount2.amount);
				}
			}
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} CheckRewardsSpace: {2}", base.name, mission.name, playerFor.HasSpaceForMissionRewards(instance, false)));
			}
			if (!playerFor.HasSpaceForMissionRewards(instance, true))
			{
				return;
			}
		}
		if (ConVar.Debugging.printMissionSpeakInfo)
		{
			Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} requiredReturnItems == null: {2}, requiredReturnItems.Length: {3}, hasAllReturnItems: {4}", new object[]
			{
				base.name,
				mission.name,
				this.requiredReturnItems == null,
				this.requiredReturnItems.Length,
				flag
			}));
		}
		if (this.requiredReturnItems == null || this.requiredReturnItems.Length == 0 || flag)
		{
			base.CompleteObjective(index, instance, playerFor);
			return;
		}
	}

	// Token: 0x06005DB5 RID: 23989 RVA: 0x00212490 File Offset: 0x00210690
	public override void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveCompleted(playerFor, index, instance);
		if (this.showPing)
		{
			global::MissionObjective_SpeakWithTargetNPC.DeregisterPing(playerFor, instance);
		}
	}

	// Token: 0x06005DB6 RID: 23990 RVA: 0x002124AC File Offset: 0x002106AC
	private static void DeregisterPing(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance)
	{
		global::IMissionProvider missionProvider = instance.GetMissionProvider();
		if (missionProvider != null)
		{
			playerFor.DeregisterPingedEntity(missionProvider.ProviderID(), global::BasePlayer.PingType.GoTo);
		}
	}

	// Token: 0x06005DB7 RID: 23991 RVA: 0x002124D0 File Offset: 0x002106D0
	public override void ObjectiveFailed(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveFailed(playerFor, index, instance);
		if (this.showPing)
		{
			global::MissionObjective_SpeakWithTargetNPC.DeregisterPing(playerFor, instance);
		}
	}

	// Token: 0x04004C5B RID: 19547
	public global::ItemAmount[] requiredReturnItems = Array.Empty<global::ItemAmount>();

	// Token: 0x04004C5C RID: 19548
	public global::BaseEntityRef TargetNPC;

	// Token: 0x04004C5D RID: 19549
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	[Tooltip("The target NPC must be nearby this mission point for the objective to complete.")]
	public string RequireProximityToPosition;

	// Token: 0x04004C5E RID: 19550
	[Min(0f)]
	[Tooltip("This defines the minimum proximity between the target NPC and the mission point.")]
	public float MinimumDistanceToMissionPoint;

	// Token: 0x04004C5F RID: 19551
	public bool destroyReturnItems;

	// Token: 0x04004C60 RID: 19552
	public bool showPing;

	// Token: 0x04004C61 RID: 19553
	private Func<global::BaseEntity, bool> searchFilter;
}
