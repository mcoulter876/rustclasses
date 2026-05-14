using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CA4 RID: 3236
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/AcquireItem")]
public class MissionObjective_AcquireItem : global::MissionObjective
{
	// Token: 0x06005D0C RID: 23820 RVA: 0x0020E8EC File Offset: 0x0020CAEC
	private void OnEnable()
	{
		this.CacheSqrDistanceForCompletion();
	}

	// Token: 0x06005D0D RID: 23821 RVA: 0x0020E8F4 File Offset: 0x0020CAF4
	private void CacheSqrDistanceForCompletion()
	{
		this.sqrDistanceToHideCompassMarker = this.hideCompassMarkerDistance * this.hideCompassMarkerDistance;
	}

	// Token: 0x06005D0E RID: 23822 RVA: 0x0020E90C File Offset: 0x0020CB0C
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		instance.objectiveStatuses[index].progressCurrent = 0f;
		instance.objectiveStatuses[index].progressTarget = (float)this.targetItemAmount;
		if (this.showResourcePings && forPlayer.IsInTutorial)
		{
			forPlayer.EnableResourcePings(this.targetItem, global::BasePlayer.PingType.GoTo);
		}
		Vector3 worldLocation;
		if (!string.IsNullOrWhiteSpace(this.position) && instance.TryGetMissionPoint(this.position, out worldLocation, 0))
		{
			base.SetObjectiveWorldLocation(index, instance, worldLocation);
		}
		if (this.acceptExistingItems)
		{
			int amount = forPlayer.inventory.GetAmount(this.targetItem);
			if (amount > 0)
			{
				this.ProcessMissionEvent(forPlayer, instance, index, global::BaseMission.MissionEventType.ACQUIRE_ITEM, new global::BaseMission.MissionEventPayload
				{
					IntIdentifier = this.targetItem.itemid
				}, (float)amount);
			}
		}
	}

	// Token: 0x06005D0F RID: 23823 RVA: 0x0020E9DC File Offset: 0x0020CBDC
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if ((type != global::BaseMission.MissionEventType.ACQUITE_ITEM_STACK || !this.allowStackEvents) && type != global::BaseMission.MissionEventType.ACQUIRE_ITEM)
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
		if (this.targetItem.itemid == payload.IntIdentifier)
		{
			instance.objectiveStatuses[index].progressCurrent += (float)((int)amount);
			if (instance.objectiveStatuses[index].progressCurrent >= (float)this.targetItemAmount)
			{
				base.CompleteObjective(index, instance, playerFor);
				if (this.canBeReset)
				{
					instance.objectiveStatuses[index].softCompleted = true;
				}
			}
			if (this.showResourcePings)
			{
				playerFor.DisableResourcePings(this.targetItem, global::BasePlayer.PingType.GoTo);
			}
			playerFor.MissionsDirty(true);
		}
	}

	// Token: 0x06005D10 RID: 23824 RVA: 0x0020EAAC File Offset: 0x0020CCAC
	protected override void DoServerThink(int index, global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float timeSinceLastThink)
	{
		base.DoServerThink(index, instance, assignee, timeSinceLastThink);
		if (!this.canBeReset)
		{
			return;
		}
		if (!base.CanProgress(index, instance) || this.targetItem == null || (base.IsCompleted(index, instance) && instance.objectiveStatuses[index].blockReset))
		{
			return;
		}
		int amount = assignee.inventory.GetAmount(this.targetItem.itemid, false);
		bool completed = instance.objectiveStatuses[index].completed;
		bool flag = amount >= this.targetItemAmount;
		if (completed && !flag)
		{
			base.ResetObjective(index, instance, assignee, false, false, 0f);
		}
	}

	// Token: 0x04004BCD RID: 19405
	[global::ItemSelector]
	public global::ItemDefinition targetItem;

	// Token: 0x04004BCE RID: 19406
	public int targetItemAmount;

	// Token: 0x04004BCF RID: 19407
	public bool allowStackEvents;

	// Token: 0x04004BD0 RID: 19408
	public bool showResourcePings;

	// Token: 0x04004BD1 RID: 19409
	public bool acceptExistingItems;

	// Token: 0x04004BD2 RID: 19410
	[global::BaseMission.PositionGenerator.PositionPointAttribute]
	[FormerlySerializedAs("requireProximityToPosition")]
	public string position;

	// Token: 0x04004BD3 RID: 19411
	[Tooltip("If true, objective progress will reset upon no longer having the required item.")]
	public bool canBeReset;

	// Token: 0x04004BD4 RID: 19412
	public bool shouldHideCompassMarkerWhenClose;

	// Token: 0x04004BD5 RID: 19413
	[Min(0f)]
	[Tooltip("If \"Should Hide Compass Marker When Close\" is enabled and \"Require Proximity To Position\" is set and player is within this distance of the mission point then hide the compass marker, else the compass marker is visible.")]
	public float hideCompassMarkerDistance = 20f;

	// Token: 0x04004BD6 RID: 19414
	private float sqrDistanceToHideCompassMarker;
}
