using System;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017F0 RID: 6128
	public class PlayerManifestHandler : BaseNexusRequestHandler<PlayerManifestRequest>
	{
		// Token: 0x06008E82 RID: 36482 RVA: 0x0032A274 File Offset: 0x00328474
		protected override void Handle()
		{
			global::NexusServer.AddZonePlayerManifest(base.FromZone.Key, base.Request.userIds);
		}
	}
}
