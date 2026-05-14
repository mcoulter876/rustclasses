using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000CC6 RID: 3270
[CreateAssetMenu(menuName = "Rust/Missions/OBJECTIVES/Retrieve Items from corpse")]
public class MissionObjective_RetrieveItemsFromCorpse : global::MissionObjective
{
	// Token: 0x06005DAA RID: 23978 RVA: 0x00211964 File Offset: 0x0020FB64
	public override void ServerObjectiveStarted(global::BasePlayer playerFor, int index, global::BaseMission.MissionInstance instance)
	{
		base.ServerObjectiveStarted(playerFor, index, instance);
		if (playerFor.ServerCurrentDeathNote != null)
		{
			List<global::PlayerCorpse> list = Pool.Get<List<global::PlayerCorpse>>();
			global::Vis.Entities<global::PlayerCorpse>(playerFor.ServerCurrentDeathNote.worldPosition, 3f, list, 512, QueryTriggerInteraction.Collide);
			foreach (global::PlayerCorpse playerCorpse in list)
			{
				if (playerCorpse != null && playerCorpse.isServer)
				{
					playerFor.RegisterPingedEntity(playerCorpse, global::BasePlayer.PingType.Loot);
					break;
				}
			}
			Pool.FreeUnmanaged<global::PlayerCorpse>(ref list);
		}
	}

	// Token: 0x06005DAB RID: 23979 RVA: 0x00211A00 File Offset: 0x0020FC00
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
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(payload.NetworkIdentifier);
		if (baseNetworkable != null)
		{
			global::PlayerCorpse playerCorpse = baseNetworkable as global::PlayerCorpse;
			bool flag = playerCorpse != null && playerCorpse.playerSteamID == playerFor.userID;
			if (!flag)
			{
				global::DroppedItemContainer droppedItemContainer = baseNetworkable as global::DroppedItemContainer;
				if (droppedItemContainer != null && droppedItemContainer.playerSteamID == playerFor.userID)
				{
					flag = true;
				}
			}
			if (flag)
			{
				playerFor.DeregisterPingedEntity(payload.NetworkIdentifier, global::BasePlayer.PingType.Loot);
				base.CompleteObjective(index, instance, playerFor);
			}
		}
	}
}
