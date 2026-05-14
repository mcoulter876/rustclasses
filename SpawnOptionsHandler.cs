using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017F2 RID: 6130
	public class SpawnOptionsHandler : BaseNexusRequestHandler<SpawnOptionsRequest>
	{
		// Token: 0x06008E86 RID: 36486 RVA: 0x0032A3A8 File Offset: 0x003285A8
		protected override void Handle()
		{
			Response response = BaseNexusRequestHandler<SpawnOptionsRequest>.NewResponse();
			response.spawnOptions = Pool.Get<SpawnOptionsResponse>();
			response.spawnOptions.spawnOptions = Pool.Get<List<RespawnInformation.SpawnOptions>>();
			global::BasePlayer.GetRespawnOptionsForPlayer(response.spawnOptions.spawnOptions, base.Request.userId);
			base.SendSuccess(response);
		}
	}
}
