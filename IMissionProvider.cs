using System;
using ConVar;
using UnityEngine;

// Token: 0x02000C98 RID: 3224
public interface IMissionProvider
{
	// Token: 0x06005CCC RID: 23756
	NetworkableId ProviderID();

	// Token: 0x06005CCD RID: 23757
	Vector3 ProviderPosition();

	// Token: 0x06005CCE RID: 23758
	global::BaseEntity Entity();

	// Token: 0x06005CCF RID: 23759
	BufferList<global::BaseMission> GetAllMissions();

	// Token: 0x06005CD0 RID: 23760 RVA: 0x0020D9DC File Offset: 0x0020BBDC
	bool TryGetMission(uint missionId, out global::BaseMission mission)
	{
		BufferList<global::BaseMission> allMissions = this.GetAllMissions();
		for (int i = 0; i < allMissions.Count; i++)
		{
			mission = allMissions[i];
			if (!(mission == null) && mission.id == missionId)
			{
				return true;
			}
		}
		mission = null;
		return false;
	}

	// Token: 0x06005CD1 RID: 23761 RVA: 0x0020DA24 File Offset: 0x0020BC24
	bool HasPlayerRecentlyCompletedMission(global::BasePlayer player)
	{
		for (int i = 0; i < player.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance = player.acceptedMissions[i];
			if (missionInstance.status == global::BaseMission.MissionStatus.Completed && missionInstance.providerID == this.ProviderID() && missionInstance.endTimeUtcSeconds != -9223372036854775808L && (float)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - missionInstance.endTimeUtcSeconds) * ConVar.Time.missiontimerscale < 5f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005CD2 RID: 23762
	bool Server_HasMissionAvailable(global::BasePlayer player);
}
