using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001415 RID: 5141
	public class SendTeamChat : BasePlayerHandler<AppSendMessage>
	{
		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x060075A5 RID: 30117 RVA: 0x00296680 File Offset: 0x00294880
		protected override double TokenCost
		{
			get
			{
				return 2.0;
			}
		}

		// Token: 0x060075A6 RID: 30118 RVA: 0x0029668C File Offset: 0x0029488C
		public override void Execute()
		{
			SendTeamChat.<Execute>d__2 <Execute>d__;
			<Execute>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Execute>d__.<>4__this = this;
			<Execute>d__.<>1__state = -1;
			<Execute>d__.<>t__builder.Start<SendTeamChat.<Execute>d__2>(ref <Execute>d__);
		}
	}
}
