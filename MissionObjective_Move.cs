using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CC0 RID: 3264
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Move")]
public class MissionObjective_Move : global::MissionObjective
{
	// Token: 0x1700073F RID: 1855
	// (get) Token: 0x06005D8D RID: 23949 RVA: 0x002112E0 File Offset: 0x0020F4E0
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x06005D8E RID: 23950 RVA: 0x002112E8 File Offset: 0x0020F4E8
	private void OnEnable()
	{
		this.CacheSqrDistances();
	}

	// Token: 0x06005D8F RID: 23951 RVA: 0x002112F0 File Offset: 0x0020F4F0
	private void CacheSqrDistances()
	{
		this.sqrDistanceForCompletion = this.distForCompletion * this.distForCompletion;
		this.sqrDistanceForReset = this.distanceForReset * this.distanceForReset;
	}

	// Token: 0x06005D90 RID: 23952 RVA: 0x00211318 File Offset: 0x0020F518
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		Vector3 worldLocation;
		instance.TryGetMissionPoint(this.positionName, out worldLocation, 0);
		base.SetObjectiveWorldLocation(index, instance, worldLocation);
		playerFor.MissionsDirty(false);
		if (this.shouldPing)
		{
			global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				playerFor.AddPingAtLocation(this.pingType, base.GetObjectiveWorldLocation(index, instance), 86400f, currentTutorialIsland.net.ID);
			}
		}
	}

	// Token: 0x06005D91 RID: 23953 RVA: 0x0021138C File Offset: 0x0020F58C
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float delta)
	{
		if (!base.CanProgress(index, instance) || (base.IsCompleted(index, instance) && this.canBeReset && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		if (base.IsCompleted(index, instance) && !this.canBeReset)
		{
			return;
		}
		if (this.requiredMountable != null)
		{
			if (!assignee.isMounted)
			{
				return;
			}
			if (assignee.GetMounted().prefabID != this.requiredMountable.prefabID)
			{
				return;
			}
		}
		Vector3 a;
		instance.TryGetMissionPoint(this.positionName, out a, 0);
		float num = this.use2DDistance ? (a - assignee.transform.position).SqrMagnitude2D() : Vector3.SqrMagnitude(a - assignee.transform.position);
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = num <= this.sqrDistanceForCompletion;
		if (completed != flag)
		{
			if (flag)
			{
				base.CompleteObjective(index, instance, assignee);
				if (this.shouldPing)
				{
					global::TutorialIsland currentTutorialIsland = assignee.GetCurrentTutorialIsland();
					if (currentTutorialIsland != null)
					{
						assignee.RemovePingAtLocation(this.pingType, base.GetObjectiveWorldLocation(index, instance), float.MaxValue, currentTutorialIsland.net.ID);
						return;
					}
				}
			}
			else if (this.canBeReset && num >= this.sqrDistanceForReset)
			{
				base.ResetObjective(index, instance, assignee, false, true, 0f);
			}
		}
	}

	// Token: 0x04004C3F RID: 19519
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	public string positionName = "default";

	// Token: 0x04004C40 RID: 19520
	[Tooltip("Distance threshold to player for objective to complete.")]
	[global::InspectorName("Distance For Completion (m)")]
	public float distForCompletion = 3f;

	// Token: 0x04004C41 RID: 19521
	[Tooltip("If true, this objective will no longer be marked as completed if the objective criteria are no longer met.")]
	public bool canBeReset;

	// Token: 0x04004C42 RID: 19522
	[Tooltip("If \"Can Be Reset\" is true, then distance ")]
	[global::InspectorName("Distance For Reset (m)")]
	public float distanceForReset = 3f;

	// Token: 0x04004C43 RID: 19523
	[FormerlySerializedAs("use2D")]
	[Tooltip("If true, disregards distance on the y-plane.")]
	public bool use2DDistance;

	// Token: 0x04004C44 RID: 19524
	[Tooltip("If set, player must be mounted on this mountable for objective to complete.")]
	public global::BaseMountable requiredMountable;

	// Token: 0x04004C45 RID: 19525
	[global::InspectorName("Should Ping (Tutorial Only)")]
	[Tooltip("If true, displays a UI objective marker for this objective. Only works if at Tutorial Island.")]
	public bool shouldPing;

	// Token: 0x04004C46 RID: 19526
	[Tooltip("Ping type for when shouldPing is enabled.")]
	[SerializeField]
	private global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;

	// Token: 0x04004C47 RID: 19527
	private float sqrDistanceForCompletion;

	// Token: 0x04004C48 RID: 19528
	private float sqrDistanceForReset;
}
