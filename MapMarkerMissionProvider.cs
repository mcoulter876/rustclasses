using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200089C RID: 2204
public class MapMarkerMissionProvider : global::MapMarker
{
	// Token: 0x06004A7B RID: 19067 RVA: 0x001B2E54 File Offset: 0x001B1054
	public void AssignMissions(NetworkableId providerNetId, BufferList<global::BaseMission> missionsToAssign, string nameToken)
	{
		this.missionProviderNetId = providerNetId;
		this.missions.Clear();
		for (int i = 0; i < missionsToAssign.Count; i++)
		{
			this.missions.Add(missionsToAssign[i]);
		}
		this.nameToken = nameToken;
	}

	// Token: 0x06004A7C RID: 19068 RVA: 0x001B2EA0 File Offset: 0x001B10A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.missionMapMarker = Pool.Get<ProtoBuf.MissionMapMarker>();
		info.msg.missionMapMarker.missionIds = Pool.Get<List<uint>>();
		foreach (global::BaseMission baseMission in this.missions)
		{
			info.msg.missionMapMarker.missionIds.Add(baseMission.id);
		}
		info.msg.missionMapMarker.missionProviderNetId = this.missionProviderNetId;
		info.msg.missionMapMarker.nameToken = this.nameToken;
	}

	// Token: 0x06004A7D RID: 19069 RVA: 0x001B2F60 File Offset: 0x001B1160
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.missionMapMarker != null)
		{
			this.missions.Clear();
			if (info.msg.missionMapMarker.missionIds != null)
			{
				for (int i = 0; i < info.msg.missionMapMarker.missionIds.Count; i++)
				{
					global::BaseMission element;
					if (global::MissionManifest.TryGetFromID(info.msg.missionMapMarker.missionIds[i], out element))
					{
						this.missions.Add(element);
					}
				}
			}
			this.missionProviderNetId = info.msg.missionMapMarker.missionProviderNetId;
			global::BaseEntity baseEntity;
			if (base.isServer && (!global::BaseNetworkable.serverEntities.TryGetEntity(this.missionProviderNetId, out baseEntity) || !(baseEntity is global::IMissionProvider)))
			{
				Debug.LogError("Failed to find a mission provider entity from net ID (" + this.missionProviderNetId.ToString() + ")");
			}
			this.nameToken = info.msg.missionMapMarker.nameToken;
		}
	}

	// Token: 0x0400372A RID: 14122
	private NetworkableId missionProviderNetId;

	// Token: 0x0400372B RID: 14123
	private BufferList<global::BaseMission> missions = new BufferList<global::BaseMission>();

	// Token: 0x0400372C RID: 14124
	private string nameToken;
}
