using System;
using UnityEngine;

// Token: 0x02000CC2 RID: 3266
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Open Tutorial Storage")]
public class MissionObjective_OpenTutorialStorageContainer : global::MissionObjective
{
	// Token: 0x17000740 RID: 1856
	// (get) Token: 0x06005D97 RID: 23959 RVA: 0x002115FC File Offset: 0x0020F7FC
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return global::BasePlayer.PingType.Loot;
		}
	}

	// Token: 0x06005D98 RID: 23960 RVA: 0x00211600 File Offset: 0x0020F800
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
		if (currentTutorialIsland != null && currentTutorialIsland.TutorialContainer != null)
		{
			currentTutorialIsland.TutorialContainer.LoadStorage(this.Items);
		}
		playerFor.RegisterPingedEntity(currentTutorialIsland.TutorialContainer, global::BasePlayer.PingType.Loot);
	}

	// Token: 0x06005D99 RID: 23961 RVA: 0x00211654 File Offset: 0x0020F854
	public override void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveCompleted(playerFor, index, instance);
		this.DeregisterPing(playerFor);
	}

	// Token: 0x06005D9A RID: 23962 RVA: 0x00211668 File Offset: 0x0020F868
	private void DeregisterPing(global::BasePlayer playerFor)
	{
		global::TutorialIsland currentTutorialIsland = playerFor.GetCurrentTutorialIsland();
		if (currentTutorialIsland != null && currentTutorialIsland.TutorialContainer != null)
		{
			playerFor.DeregisterPingedEntity(currentTutorialIsland.TutorialContainer.net.ID, global::BasePlayer.PingType.Loot);
		}
	}

	// Token: 0x06005D9B RID: 23963 RVA: 0x002116AC File Offset: 0x0020F8AC
	public override void ObjectiveFailed(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveFailed(playerFor, index, instance);
		this.DeregisterPing(playerFor);
	}

	// Token: 0x06005D9C RID: 23964 RVA: 0x002116C0 File Offset: 0x0020F8C0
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
		if (payload.UintIdentifier == this.TargetEntity.prefabID)
		{
			base.CompleteObjective(index, instance, playerFor);
		}
	}

	// Token: 0x04004C4D RID: 19533
	public global::ItemAmount[] Items;

	// Token: 0x04004C4E RID: 19534
	public global::BaseEntity TargetEntity;
}
