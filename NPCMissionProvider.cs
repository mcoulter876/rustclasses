using System;
using UnityEngine;

// Token: 0x0200043F RID: 1087
public class NPCMissionProvider : global::NPCTalking, global::IMissionProvider
{
	// Token: 0x060037E8 RID: 14312 RVA: 0x0015F53C File Offset: 0x0015D73C
	public NetworkableId ProviderID()
	{
		return this.net.ID;
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x0015F54C File Offset: 0x0015D74C
	public Vector3 ProviderPosition()
	{
		return base.transform.position;
	}

	// Token: 0x060037EA RID: 14314 RVA: 0x0015F55C File Offset: 0x0015D75C
	public BufferList<global::BaseMission> GetAllMissions()
	{
		if (this.cachedAllMissions == null)
		{
			this.cachedAllMissions = new BufferList<global::BaseMission>();
			global::ConversationData[] conversations = this.conversations;
			for (int i = 0; i < conversations.Length; i++)
			{
				conversations[i].FindAllMissionAssignments(this.cachedAllMissions);
			}
			foreach (global::BaseMission element in this.FallbackMissions)
			{
				this.cachedAllMissions.Add(element);
			}
		}
		return this.cachedAllMissions;
	}

	// Token: 0x060037EB RID: 14315 RVA: 0x0015F5CC File Offset: 0x0015D7CC
	public string GetNameToken()
	{
		return this.NPCName.token;
	}

	// Token: 0x060037EC RID: 14316 RVA: 0x0015F5DC File Offset: 0x0015D7DC
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.MarkerPrefab != null && this.MarkerPrefab.isValid)
		{
			BufferList<global::BaseMission> allMissions = this.GetAllMissions();
			if (allMissions.Count > 0)
			{
				global::MapMarkerMissionProvider mapMarkerMissionProvider = global::GameManager.server.CreateEntity(this.MarkerPrefab.resourcePath, base.transform.position, base.transform.rotation, true) as global::MapMarkerMissionProvider;
				mapMarkerMissionProvider.AssignMissions(this.ProviderID(), allMissions, this.NPCName.token);
				mapMarkerMissionProvider.Spawn();
			}
		}
		global::NPCTalking.serverMissionProviders.TryAdd(this);
	}

	// Token: 0x060037ED RID: 14317 RVA: 0x0015F670 File Offset: 0x0015D870
	public override void Server_OnConversationEnded(global::BasePlayer player)
	{
		player.ProcessMissionEvent(global::BaseMission.MissionEventType.CONVERSATION, this.ProviderID(), 0f);
		base.Server_OnConversationEnded(player);
	}

	// Token: 0x060037EE RID: 14318 RVA: 0x0015F68C File Offset: 0x0015D88C
	public override void Server_OnConversationStarted(global::BasePlayer speakingTo)
	{
		speakingTo.ProcessMissionEvent(global::BaseMission.MissionEventType.CONVERSATION, this.ProviderID(), 1f);
		base.Server_OnConversationStarted(speakingTo);
	}

	// Token: 0x060037EF RID: 14319 RVA: 0x0015F6A8 File Offset: 0x0015D8A8
	public override void OnConversationAction(global::BasePlayer player, string action)
	{
		if (action.StartsWith("assignmission "))
		{
			int num = action.IndexOf(" ");
			global::BaseMission fromShortName = global::MissionManifest.GetFromShortName(action.Substring(num + 1));
			global::BaseMission baseMission;
			if (fromShortName != null && ((global::IMissionProvider)this).TryGetMission(fromShortName.id, out baseMission))
			{
				global::BaseMission.AssignMission(player, this, fromShortName);
			}
		}
		base.OnConversationAction(player, action);
	}

	// Token: 0x060037F0 RID: 14320 RVA: 0x0015F708 File Offset: 0x0015D908
	public bool Server_HasMissionAvailable(global::BasePlayer player)
	{
		BufferList<global::BaseMission> allMissions = this.GetAllMissions();
		for (int i = 0; i < allMissions.Count; i++)
		{
			if (player.Server_CanAcceptMission(this, allMissions[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060037F1 RID: 14321 RVA: 0x0015F740 File Offset: 0x0015D940
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::NPCTalking.serverMissionProviders.Remove(this);
	}

	// Token: 0x040023E5 RID: 9189
	public global::GameObjectRef MarkerPrefab;

	// Token: 0x040023E6 RID: 9190
	public global::BaseMission[] FallbackMissions = Array.Empty<global::BaseMission>();

	// Token: 0x040023E7 RID: 9191
	private BufferList<global::BaseMission> cachedAllMissions;
}
