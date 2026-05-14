using System;
using UnityEngine;

// Token: 0x02000CB1 RID: 3249
public class MissionObjective_GoToUnderwaterLab : global::MissionObjective
{
	// Token: 0x06005D44 RID: 23876 RVA: 0x0020FC80 File Offset: 0x0020DE80
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005D45 RID: 23877 RVA: 0x0020FC88 File Offset: 0x0020DE88
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrMinimumDistanceToPosition = this.minimumDistanceToPosition * this.minimumDistanceToPosition;
		this.sqrDistanceToHideCompassMarker = this.hideCompassMarkerDistance * this.hideCompassMarkerDistance;
	}

	// Token: 0x06005D46 RID: 23878 RVA: 0x0020FCB0 File Offset: 0x0020DEB0
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		Vector3 worldLocation;
		instance.TryGetMissionPoint(this.position, out worldLocation, 0);
		base.SetObjectiveWorldLocation(index, instance, worldLocation);
		playerFor.MissionsDirty(false);
	}

	// Token: 0x06005D47 RID: 23879 RVA: 0x0020FCE8 File Offset: 0x0020DEE8
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.CanProgress(index, instance) || (base.IsCompleted(index, instance) && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		float num = Vector3.SqrMagnitude(base.GetObjectiveWorldLocation(index, instance) - assignee.transform.position);
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = num < this.sqrMinimumDistanceToPosition && global::EnvironmentManager.Check(assignee.transform.position, global::EnvironmentType.UnderwaterLab, 0.01f);
		if (completed != flag)
		{
			if (flag)
			{
				base.CompleteObjective(index, instance, assignee);
				return;
			}
			base.ResetObjective(index, instance, assignee, false, true, 0f);
		}
	}

	// Token: 0x04004BF9 RID: 19449
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	public string position;

	// Token: 0x04004BFA RID: 19450
	[Tooltip("Player must be within underwater labs environment volume and within this distance of the mission point for the objective to complete.")]
	[Min(0f)]
	public float minimumDistanceToPosition = 100f;

	// Token: 0x04004BFB RID: 19451
	public bool shouldHideCompassMarkerWhenClose;

	// Token: 0x04004BFC RID: 19452
	[Min(0f)]
	[Tooltip("If \"Should Hide Compass Marker When Close\" is enabled and player is within this distance of the mission point then hide the compass marker, else the compass marker is visible.")]
	public float hideCompassMarkerDistance = 50f;

	// Token: 0x04004BFD RID: 19453
	private float sqrMinimumDistanceToPosition;

	// Token: 0x04004BFE RID: 19454
	private float sqrDistanceToHideCompassMarker;
}
