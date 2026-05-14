using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CB8 RID: 3256
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Ignite Oven")]
public class MissionObjective_IgniteOven : global::MissionObjective
{
	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x06005D65 RID: 23909 RVA: 0x00210670 File Offset: 0x0020E870
	public override global::BasePlayer.PingType PingType
	{
		get
		{
			return this.pingType;
		}
	}

	// Token: 0x06005D66 RID: 23910 RVA: 0x00210678 File Offset: 0x0020E878
	public override void MissionStarted(int index, global::BaseMission.MissionInstance instance, global::BasePlayer forPlayer)
	{
		base.MissionStarted(index, instance, forPlayer);
		if (this.searchFilter == null)
		{
			this.searchFilter = ((global::BaseCombatEntity e) => e.IsAlive() && e.prefabID == this.TargetOven.resourceID);
		}
		global::BaseCombatEntity baseCombatEntity;
		if (this.PingTarget && base.TryFindNearby<global::BaseCombatEntity>(forPlayer.transform.position, this.searchFilter, out baseCombatEntity, 200f))
		{
			base.SetObjectiveWorldLocation(index, instance, baseCombatEntity.transform.position);
			forPlayer.RegisterPingedEntity(baseCombatEntity, this.PingType);
		}
	}

	// Token: 0x06005D67 RID: 23911 RVA: 0x002106F0 File Offset: 0x0020E8F0
	public override void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance, int index, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		base.ProcessMissionEvent(playerFor, instance, index, type, payload, amount);
		if (type != global::BaseMission.MissionEventType.STARTOVEN)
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
		if (this.TargetOven.resourceID == payload.UintIdentifier)
		{
			base.CompleteObjective(index, instance, playerFor);
			if (this.PingTarget)
			{
				playerFor.DeregisterPingedEntity(payload.NetworkIdentifier, this.PingType);
			}
		}
		playerFor.MissionsDirty(true);
	}

	// Token: 0x04004C19 RID: 19481
	public global::BaseEntityRef TargetOven;

	// Token: 0x04004C1A RID: 19482
	public bool PingTarget;

	// Token: 0x04004C1B RID: 19483
	[SerializeField]
	[FormerlySerializedAs("PingType")]
	private global::BasePlayer.PingType pingType = global::BasePlayer.PingType.GoTo;

	// Token: 0x04004C1C RID: 19484
	private Func<global::BaseCombatEntity, bool> searchFilter;
}
