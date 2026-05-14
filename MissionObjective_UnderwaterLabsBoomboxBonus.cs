using System;
using UnityEngine;

// Token: 0x02000CC9 RID: 3273
public class MissionObjective_UnderwaterLabsBoomboxBonus : global::MissionObjective
{
	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x06005DBA RID: 23994 RVA: 0x0021253C File Offset: 0x0021073C
	// (set) Token: 0x06005DBB RID: 23995 RVA: 0x00212544 File Offset: 0x00210744
	public float sqrMinimumDistanceToMissionPoint { get; private set; }

	// Token: 0x06005DBC RID: 23996 RVA: 0x00212550 File Offset: 0x00210750
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005DBD RID: 23997 RVA: 0x00212558 File Offset: 0x00210758
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrMinimumDistanceToMissionPoint = this.minimumDistanceToMissionPoint * this.minimumDistanceToMissionPoint;
		this.sqrDistanceToHideCompassMarker = this.hideCompassMarkerDistance * this.hideCompassMarkerDistance;
	}

	// Token: 0x06005DBE RID: 23998 RVA: 0x00212580 File Offset: 0x00210780
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		Vector3 worldLocation;
		instance.TryGetMissionPoint(this.requireProximityToPosition, out worldLocation, 0);
		base.SetObjectiveWorldLocation(index, instance, worldLocation);
	}

	// Token: 0x06005DBF RID: 23999 RVA: 0x002125B0 File Offset: 0x002107B0
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		int num = 0;
		for (int i = 0; i < global::DeployableBoomBox.ServerStaticInstances.Count; i++)
		{
			global::DeployableBoomBox deployableBoomBox = global::DeployableBoomBox.ServerStaticInstances[i];
			if (deployableBoomBox == null)
			{
				Debug.LogWarning(string.Format("Null boombox at index {0} in {1}", i, "ServerStaticInstances"));
			}
			else if (this.IsBoomboxPositionValid(deployableBoomBox.transform.position, forPlayer, instance))
			{
				num++;
			}
		}
		int num2 = num - 1;
		if (num2 <= 0)
		{
			base.CompleteObjective(index, instance, forPlayer);
			return;
		}
		instance.objectiveStatuses[index].progressTarget = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)num2;
	}

	// Token: 0x06005DC0 RID: 24000 RVA: 0x00212664 File Offset: 0x00210864
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.PLAY_BOOMBOX)
		{
			return;
		}
		if (!Mathf.Approximately(amount, 1f))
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
		if (string.IsNullOrWhiteSpace(payload.StringIdentifier) || payload.StringIdentifier != this.targetRadioIp)
		{
			return;
		}
		if (!this.IsBoomboxPositionValid(payload.WorldPosition, playerFor, instance))
		{
			return;
		}
		global::BaseEntity baseEntity;
		if (!global::BaseNetworkable.serverEntities.TryGetEntity(payload.NetworkIdentifier, out baseEntity))
		{
			Debug.LogError("Failed to find a server entity with network ID " + payload.NetworkIdentifier.ToString());
			return;
		}
		for (int i = 0; i < instance.persistentMissionEntities.Count; i++)
		{
			if (instance.persistentMissionEntities[i] == baseEntity)
			{
				return;
			}
		}
		instance.persistentMissionEntities.Add(baseEntity);
		global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = instance.objectiveStatuses[index];
		objectiveStatus.progressCurrent += 1f;
		if (objectiveStatus.progressCurrent >= objectiveStatus.progressTarget)
		{
			base.CompleteObjective(index, instance, playerFor);
		}
		playerFor.MissionsDirty(true);
	}

	// Token: 0x06005DC1 RID: 24001 RVA: 0x0021278C File Offset: 0x0021098C
	private bool IsBoomboxPositionValid(Vector3 boomboxWorldPosition, global::BasePlayer playerFor, global::BaseMission.MissionInstance instance)
	{
		Vector3 a;
		return (string.IsNullOrWhiteSpace(this.requireProximityToPosition) || (instance.TryGetMissionPoint(this.requireProximityToPosition, out a, 0) && Vector3.SqrMagnitude(a - boomboxWorldPosition) <= this.sqrMinimumDistanceToMissionPoint)) && global::EnvironmentManager.Check(boomboxWorldPosition, global::EnvironmentType.UnderwaterLab, 0.01f);
	}

	// Token: 0x04004C62 RID: 19554
	public string targetRadioIp;

	// Token: 0x04004C63 RID: 19555
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	[Tooltip("The boombox must be nearby this mission point for the objective to complete.")]
	public string requireProximityToPosition;

	// Token: 0x04004C64 RID: 19556
	[Min(0f)]
	[Tooltip("If RequireProximityToPosition is set, this defines the minimum proximity between the boombox and the mission point.")]
	public float minimumDistanceToMissionPoint;

	// Token: 0x04004C65 RID: 19557
	public bool shouldHideCompassMarkerWhenClose;

	// Token: 0x04004C66 RID: 19558
	[Min(0f)]
	[Tooltip("If \"Should Hide Compass Marker When Close\" is enabled and player is within this distance of the mission point then hide the compass marker, else the compass marker is visible.")]
	public float hideCompassMarkerDistance = 50f;

	// Token: 0x04004C68 RID: 19560
	private float sqrDistanceToHideCompassMarker;
}
