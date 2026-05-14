using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017ED RID: 6125
	public class FerryStatusHandler : BaseNexusRequestHandler<FerryStatusRequest>
	{
		// Token: 0x06008E7C RID: 36476 RVA: 0x0032A11C File Offset: 0x0032831C
		protected override void Handle()
		{
			FerryStatusResponse ferryStatusResponse = Pool.Get<FerryStatusResponse>();
			ferryStatusResponse.statuses = Pool.Get<List<FerryStatus>>();
			foreach (global::NexusFerry nexusFerry in global::NexusFerry.All)
			{
				if (!(nexusFerry == null))
				{
					FerryStatus status = nexusFerry.GetStatus();
					ferryStatusResponse.statuses.Add(status);
				}
			}
			Response response = Pool.Get<Response>();
			response.ferryStatus = ferryStatusResponse;
			base.SendSuccess(response);
		}
	}
}
