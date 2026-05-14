using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001413 RID: 5139
	public class SendClanChat : BaseClanHandler<AppSendMessage>
	{
		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060075A0 RID: 30112 RVA: 0x0029644C File Offset: 0x0029464C
		protected override double TokenCost
		{
			get
			{
				return 2.0;
			}
		}

		// Token: 0x060075A1 RID: 30113 RVA: 0x00296458 File Offset: 0x00294658
		public override void Execute()
		{
			SendClanChat.<Execute>d__2 <Execute>d__;
			<Execute>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Execute>d__.<>4__this = this;
			<Execute>d__.<>1__state = -1;
			<Execute>d__.<>t__builder.Start<SendClanChat.<Execute>d__2>(ref <Execute>d__);
		}
	}
}
