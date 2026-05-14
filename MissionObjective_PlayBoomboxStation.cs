using System;
using UnityEngine;

// Token: 0x02000CC3 RID: 3267
public class MissionObjective_PlayBoomboxStation : global::MissionObjective
{
	// Token: 0x06005D9E RID: 23966 RVA: 0x00211720 File Offset: 0x0020F920
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005D9F RID: 23967 RVA: 0x00211728 File Offset: 0x0020F928
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrDistanceToMissionPoint = this.minimumDistanceToMissionPoint * this.minimumDistanceToMissionPoint;
		this.sqrDistanceToHideCompassMarker = this.hideCompassMarkerDistance * this.hideCompassMarkerDistance;
	}

	// Token: 0x06005DA0 RID: 23968 RVA: 0x00211750 File Offset: 0x0020F950
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		Vector3 worldLocation;
		instance.TryGetMissionPoint(this.requireProximityToPosition, out worldLocation, 0);
		base.SetObjectiveWorldLocation(index, instance, worldLocation);
	}

	// Token: 0x06005DA1 RID: 23969 RVA: 0x00211780 File Offset: 0x0020F980
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.PLAY_BOOMBOX)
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
		if (this.boomboxMustBeStatic && !Mathf.Approximately(1f, amount))
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(payload.StringIdentifier) || payload.StringIdentifier != this.targetRadioIp)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(this.requireProximityToPosition))
		{
			Vector3 a;
			instance.TryGetMissionPoint(this.requireProximityToPosition, out a, 0);
			if (Vector3.SqrMagnitude(a - payload.WorldPosition) > this.sqrDistanceToMissionPoint)
			{
				return;
			}
		}
		global::BaseEntity val;
		if (global::BaseNetworkable.serverEntities.TryGetEntity(payload.NetworkIdentifier, out val))
		{
			instance.persistentMissionEntities.Add(val);
		}
		else
		{
			Debug.LogError("Failed to find a server entity with network ID " + payload.NetworkIdentifier.ToString());
		}
		base.CompleteObjective(index, instance, playerFor);
	}

	// Token: 0x04004C4F RID: 19535
	public string targetRadioIp;

	// Token: 0x04004C50 RID: 19536
	[Tooltip("If true, the boombox must be a static environment boombox for this objective to complete.")]
	public bool boomboxMustBeStatic;

	// Token: 0x04004C51 RID: 19537
	[Tooltip("The boombox must be nearby this mission point for the objective to complete.")]
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	public string requireProximityToPosition;

	// Token: 0x04004C52 RID: 19538
	[Min(0f)]
	[Tooltip("If RequireProximityToPosition is set, this defines the minimum proximity between the boombox and the mission point.")]
	public float minimumDistanceToMissionPoint;

	// Token: 0x04004C53 RID: 19539
	public bool shouldHideCompassMarkerWhenClose;

	// Token: 0x04004C54 RID: 19540
	[Min(0f)]
	[Tooltip("If \"Should Hide Compass Marker When Close\" is enabled and player is within this distance of the mission point then hide the compass marker, else the compass marker is visible.")]
	public float hideCompassMarkerDistance = 50f;

	// Token: 0x04004C55 RID: 19541
	private float sqrDistanceToMissionPoint;

	// Token: 0x04004C56 RID: 19542
	private float sqrDistanceToHideCompassMarker;
}
