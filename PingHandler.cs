using System;
using ConVar;
using Facepunch;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017EF RID: 6127
	public class PingHandler : BaseNexusRequestHandler<PingRequest>
	{
		// Token: 0x06008E80 RID: 36480 RVA: 0x0032A208 File Offset: 0x00328408
		protected override void Handle()
		{
			Response response = BaseNexusRequestHandler<PingRequest>.NewResponse();
			response.ping = Facepunch.Pool.Get<PingResponse>();
			response.ping.players = global::BasePlayer.activePlayerList.Count;
			response.ping.maxPlayers = ConVar.Server.maxplayers;
			response.ping.queuedPlayers = SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued;
			base.SendSuccess(response);
		}
	}
}
