using System;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017EE RID: 6126
	public class FerryUpdateScheduleHandler : BaseNexusRequestHandler<FerryUpdateScheduleRequest>
	{
		// Token: 0x06008E7E RID: 36478 RVA: 0x0032A1B4 File Offset: 0x003283B4
		protected override void Handle()
		{
			global::NexusFerry nexusFerry = global::NexusFerry.Get(base.Request.entityId, base.Request.timestamp);
			if (nexusFerry != null)
			{
				nexusFerry.UpdateSchedule(base.Request.schedule);
			}
			base.SendSuccess();
		}
	}
}
