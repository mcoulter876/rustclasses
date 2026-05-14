using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000441 RID: 1089
public class NPCSimpleMissionProvider : global::NPCTalking, global::IMissionProvider
{
	// Token: 0x06003801 RID: 14337 RVA: 0x0015FB7C File Offset: 0x0015DD7C
	public NetworkableId ProviderID()
	{
		return this.net.ID;
	}

	// Token: 0x06003802 RID: 14338 RVA: 0x0015FB8C File Offset: 0x0015DD8C
	public Vector3 ProviderPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06003803 RID: 14339 RVA: 0x0015FB9C File Offset: 0x0015DD9C
	public BufferList<global::BaseMission> GetAllMissions()
	{
		if (this.cachedAllMissions == null)
		{
			this.cachedAllMissions = new BufferList<global::BaseMission>();
			this.cachedAllMissions.CopyFrom(this.availableMissions);
		}
		return this.cachedAllMissions;
	}

	// Token: 0x06003804 RID: 14340 RVA: 0x0015FBC8 File Offset: 0x0015DDC8
	public string GetNameToken()
	{
		return this.NPCName.token;
	}

	// Token: 0x06003805 RID: 14341 RVA: 0x0015FBD8 File Offset: 0x0015DDD8
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.MarkerPrefab != null && this.MarkerPrefab.isValid && this.GetAllMissions().Count > 0)
		{
			global::MapMarkerMissionProvider mapMarkerMissionProvider = global::GameManager.server.CreateEntity(this.MarkerPrefab.resourcePath, base.transform.position, base.transform.rotation, true) as global::MapMarkerMissionProvider;
			mapMarkerMissionProvider.AssignMissions(this.ProviderID(), this.GetAllMissions(), this.NPCName.token);
			mapMarkerMissionProvider.Spawn();
		}
		global::NPCTalking.serverMissionProviders.TryAdd(this);
	}

	// Token: 0x06003806 RID: 14342 RVA: 0x0015FC70 File Offset: 0x0015DE70
	public override void Server_OnConversationEnded(global::BasePlayer player)
	{
		player.ProcessMissionEvent(global::BaseMission.MissionEventType.CONVERSATION, this.ProviderID(), 0f);
		base.Server_OnConversationEnded(player);
	}

	// Token: 0x06003807 RID: 14343 RVA: 0x0015FC8C File Offset: 0x0015DE8C
	public override void Server_OnConversationStarted(global::BasePlayer speakingTo)
	{
		speakingTo.ProcessMissionEvent(global::BaseMission.MissionEventType.CONVERSATION, this.ProviderID(), 1f);
		base.Server_OnConversationStarted(speakingTo);
	}

	// Token: 0x06003808 RID: 14344 RVA: 0x0015FCA8 File Offset: 0x0015DEA8
	protected override void TryAssignMissionToPlayer(global::BaseMission mission, global::BasePlayer player)
	{
		base.TryAssignMissionToPlayer(mission, player);
		global::BaseMission.AssignMission(player, this, mission);
	}

	// Token: 0x06003809 RID: 14345 RVA: 0x0015FCBC File Offset: 0x0015DEBC
	public override void OnConversationAction(global::BasePlayer player, string action)
	{
		if (action.StartsWith("assignmission"))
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

	// Token: 0x0600380A RID: 14346 RVA: 0x0015FD1C File Offset: 0x0015DF1C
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

	// Token: 0x0600380B RID: 14347 RVA: 0x0015FD54 File Offset: 0x0015DF54
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::NPCTalking.serverMissionProviders.Remove(this);
	}

	// Token: 0x040023EE RID: 9198
	public global::GameObjectRef MarkerPrefab;

	// Token: 0x040023EF RID: 9199
	public List<global::BaseMission> availableMissions = new List<global::BaseMission>();

	// Token: 0x040023F0 RID: 9200
	private BufferList<global::BaseMission> cachedAllMissions;
}
