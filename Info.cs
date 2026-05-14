using System;
using CompanionServer.Cameras;
using ConVar;
using Facepunch;
using Facepunch.Math;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140D RID: 5133
	public class Info : BasePlayerHandler<AppEmpty>
	{
		// Token: 0x0600758E RID: 30094 RVA: 0x00295CF8 File Offset: 0x00293EF8
		public override void Execute()
		{
			AppInfo appInfo = Facepunch.Pool.Get<AppInfo>();
			appInfo.name = ConVar.Server.hostname;
			appInfo.headerImage = ConVar.Server.headerimage;
			appInfo.logoImage = ConVar.Server.logoimage;
			appInfo.url = ConVar.Server.url;
			appInfo.map = global::World.Name;
			appInfo.mapSize = global::World.Size;
			appInfo.wipeTime = (uint)Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime.ToUniversalTime());
			appInfo.players = (uint)global::BasePlayer.activePlayerList.Count;
			appInfo.maxPlayers = (uint)ConVar.Server.maxplayers;
			appInfo.queuedPlayers = (uint)SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued;
			appInfo.seed = global::World.Seed;
			appInfo.camerasEnabled = CompanionServer.Cameras.CameraRenderer.enabled;
			if (global::NexusServer.Started)
			{
				int? nexusId = global::NexusServer.NexusId;
				string zoneKey = global::NexusServer.ZoneKey;
				if (nexusId != null && zoneKey != null)
				{
					appInfo.nexus = ConVar.Nexus.endpoint;
					appInfo.nexusId = nexusId.Value;
					appInfo.nexusZone = zoneKey;
				}
			}
			AppResponse appResponse = Facepunch.Pool.Get<AppResponse>();
			appResponse.info = appInfo;
			base.Send(appResponse);
		}
	}
}
