using System;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017EC RID: 6124
	public class FerryRetireHandler : BaseNexusRequestHandler<FerryRetireRequest>
	{
		// Token: 0x06008E7A RID: 36474 RVA: 0x0032A0D4 File Offset: 0x003282D4
		protected override void Handle()
		{
			global::NexusFerry nexusFerry = global::NexusFerry.Get(base.Request.entityId, base.Request.timestamp);
			if (nexusFerry != null)
			{
				nexusFerry.Retire();
			}
			base.SendSuccess();
		}
	}
}
