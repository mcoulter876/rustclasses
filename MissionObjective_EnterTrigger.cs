using System;
using UnityEngine;

// Token: 0x02000CAA RID: 3242
public class MissionObjective_EnterTrigger : global::MissionObjective
{
	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x06005D29 RID: 23849 RVA: 0x0020F370 File Offset: 0x0020D570
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x06005D2A RID: 23850 RVA: 0x0020F378 File Offset: 0x0020D578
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

	// Token: 0x06005D2B RID: 23851 RVA: 0x0020F3EC File Offset: 0x0020D5EC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (base.IsCompleted(index, instance))
		{
			return;
		}
		if (type != global::BaseMission.MissionEventType.ENTER_TRIGGER)
		{
			return;
		}
		if (this.requiredMountable != null)
		{
			if (!playerFor.isMounted)
			{
				return;
			}
			if (playerFor.GetMounted().prefabID != this.requiredMountable.prefabID)
			{
				return;
			}
		}
		base.CompleteObjective(index, instance, playerFor);
		if (this.shouldPing)
		{
			global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null)
			{
				playerFor.RemovePingAtLocation(this.pingType, base.GetObjectiveWorldLocation(index, instance), float.MaxValue, currentTutorialIsland.net.ID);
			}
		}
	}

	// Token: 0x04004BE6 RID: 19430
	public string positionName = "default";

	// Token: 0x04004BE7 RID: 19431
	public float distForCompletion = 3f;

	// Token: 0x04004BE8 RID: 19432
	public bool use2D;

	// Token: 0x04004BE9 RID: 19433
	public global::BaseMountable requiredMountable;

	// Token: 0x04004BEA RID: 19434
	public bool shouldPing;

	// Token: 0x04004BEB RID: 19435
	[SerializeField]
	private global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;
}
