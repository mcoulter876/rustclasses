using System;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017EB RID: 6123
	public class DestroyBagHandler : BaseNexusRequestHandler<SleepingBagDestroyRequest>
	{
		// Token: 0x06008E78 RID: 36472 RVA: 0x0032A0AC File Offset: 0x003282AC
		protected override void Handle()
		{
			global::SleepingBag.DestroyBag(base.Request.userId, base.Request.sleepingBagId);
		}
	}
}
