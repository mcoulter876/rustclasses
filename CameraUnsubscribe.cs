using System;
using CompanionServer.Cameras;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001404 RID: 5124
	public class CameraUnsubscribe : BaseHandler<AppEmpty>
	{
		// Token: 0x0600757C RID: 30076 RVA: 0x002957C0 File Offset: 0x002939C0
		public override void Execute()
		{
			if (!CompanionServer.Cameras.CameraRenderer.enabled)
			{
				base.SendError("not_enabled");
				return;
			}
			base.Client.EndViewing();
			base.SendSuccess();
		}
	}
}
