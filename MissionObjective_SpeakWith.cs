using System;
using ConVar;
using UnityEngine;

// Token: 0x02000CC7 RID: 3271
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/SpeakWith")]
public class MissionObjective_SpeakWith : global::MissionObjective
{
	// Token: 0x06005DAD RID: 23981 RVA: 0x00211AB8 File Offset: 0x0020FCB8
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		global::IMissionProvider missionProvider = instance.GetMissionProvider();
		if (missionProvider == null)
		{
			return;
		}
		base.SetObjectiveWorldLocation(index, instance, missionProvider.ProviderPosition());
		if (this.showPing && playerFor.IsInTutorial)
		{
			playerFor.RegisterPingedEntity(missionProvider.Entity(), global::BasePlayer.PingType.GoTo);
		}
		playerFor.MissionsDirty(false);
	}

	// Token: 0x06005DAE RID: 23982 RVA: 0x00211B0C File Offset: 0x0020FD0C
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
		global::IMissionProvider missionProvider = instance.GetMissionProvider();
		if (missionProvider == null)
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				Debug.Log(string.Concat(new string[]
				{
					"[MissionSpeakInfo] objective ",
					base.name,
					" on ",
					mission.name,
					" failed to find a provider entity attached to this mission instance"
				}));
			}
			return;
		}
		if (ConVar.Debugging.printMissionSpeakInfo)
		{
			Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} looking for provider: {2}/{3} Supplied NPC:{4}", new object[]
			{
				base.name,
				mission.name,
				instance.providerID.Value,
				missionProvider.Entity().name,
				payload.NetworkIdentifier
			}));
		}
		if (!(missionProvider.ProviderID() == payload.NetworkIdentifier) || !Mathf.Approximately(amount, 1f))
		{
			if (ConVar.Debugging.printMissionSpeakInfo)
			{
				if (missionProvider.ProviderID() != payload.NetworkIdentifier)
				{
					Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} failed to match supplied network ID {2} with instance missionProvider.ProviderID(): {3}. ProviderID() should match instance.providerID: {4}", new object[]
					{
						base.name,
						mission.name,
						payload.NetworkIdentifier,
						missionProvider.ProviderID(),
						instance.providerID
					}));
				}
				if (!Mathf.Approximately(amount, 1f))
				{
					Debug.Log(string.Format("[MissionSpeakInfo] objective {0} on {1} supplied amount {2} is not approximately 1f", base.name, mission.name, amount));
				}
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

	// Token: 0x06005DAF RID: 23983 RVA: 0x00211ECC File Offset: 0x002100CC
	public override void ObjectiveCompleted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveCompleted(playerFor, index, instance);
		if (this.showPing)
		{
			global::MissionObjective_SpeakWith.DeregisterPing(playerFor, instance);
		}
	}

	// Token: 0x06005DB0 RID: 23984 RVA: 0x00211EE8 File Offset: 0x002100E8
	private static void DeregisterPing(global::BasePlayer playerFor, global::BaseMission.MissionInstance instance)
	{
		global::IMissionProvider missionProvider = instance.GetMissionProvider();
		if (missionProvider != null)
		{
			playerFor.DeregisterPingedEntity(missionProvider.ProviderID(), global::BasePlayer.PingType.GoTo);
		}
	}

	// Token: 0x06005DB1 RID: 23985 RVA: 0x00211F0C File Offset: 0x0021010C
	public override void ObjectiveFailed(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ObjectiveFailed(playerFor, index, instance);
		if (this.showPing)
		{
			global::MissionObjective_SpeakWith.DeregisterPing(playerFor, instance);
		}
	}

	// Token: 0x04004C58 RID: 19544
	public global::ItemAmount[] requiredReturnItems = Array.Empty<global::ItemAmount>();

	// Token: 0x04004C59 RID: 19545
	public bool destroyReturnItems;

	// Token: 0x04004C5A RID: 19546
	public bool showPing;
}
