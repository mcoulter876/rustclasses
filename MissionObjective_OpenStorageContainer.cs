using System;
using UnityEngine;

// Token: 0x02000CC1 RID: 3265
public class MissionObjective_OpenStorageContainer : global::MissionObjective
{
	// Token: 0x06005D93 RID: 23955 RVA: 0x00211510 File Offset: 0x0020F710
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005D94 RID: 23956 RVA: 0x00211518 File Offset: 0x0020F718
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrDistanceToMissionPoint = this.MinimumDistanceToMissionPoint * this.MinimumDistanceToMissionPoint;
	}

	// Token: 0x06005D95 RID: 23957 RVA: 0x00211530 File Offset: 0x0020F730
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.OPEN_STORAGE)
		{
			return;
		}
		if (base.IsCompleted(index, instance) || !base.CanProgress(index, instance))
		{
			return;
		}
		if (this.TargetEntity.prefabID != payload.UintIdentifier)
		{
			return;
		}
		global::BaseEntity baseEntity;
		if (!global::BaseNetworkable.serverEntities.TryGetEntity(payload.NetworkIdentifier, out baseEntity))
		{
			Debug.LogError(string.Format("Failed to find {0} in server entities", payload.NetworkIdentifier), this);
			return;
		}
		if (!string.IsNullOrWhiteSpace(this.RequireProximityToPosition))
		{
			Vector3 a;
			instance.TryGetMissionPoint(this.RequireProximityToPosition, out a, 0);
			if (Vector3.SqrMagnitude(a - baseEntity.transform.position) > this.sqrDistanceToMissionPoint)
			{
				return;
			}
		}
		base.CompleteObjective(index, instance, playerFor);
	}

	// Token: 0x04004C49 RID: 19529
	public global::BaseEntity TargetEntity;

	// Token: 0x04004C4A RID: 19530
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	[Tooltip("The opened container must be nearby this mission point for the objective to complete.")]
	public string RequireProximityToPosition;

	// Token: 0x04004C4B RID: 19531
	[Min(0f)]
	[Tooltip("If RequireProximityToPosition is set, this defines the minimum proximity between the opened storage container and the mission point.")]
	public float MinimumDistanceToMissionPoint;

	// Token: 0x04004C4C RID: 19532
	private float sqrDistanceToMissionPoint;
}
