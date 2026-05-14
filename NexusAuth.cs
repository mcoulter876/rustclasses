using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001410 RID: 5136
	public class NexusAuth : BaseHandler<AppGetNexusAuth>
	{
		// Token: 0x06007599 RID: 30105 RVA: 0x002961A4 File Offset: 0x002943A4
		public override ValidationResult Validate()
		{
			if (!global::NexusServer.Started)
			{
				return ValidationResult.NotFound;
			}
			return base.Validate();
		}

		// Token: 0x0600759A RID: 30106 RVA: 0x002961B8 File Offset: 0x002943B8
		public override void Execute()
		{
			NexusAuth.<Execute>d__1 <Execute>d__;
			<Execute>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Execute>d__.<>4__this = this;
			<Execute>d__.<>1__state = -1;
			<Execute>d__.<>t__builder.Start<NexusAuth.<Execute>d__1>(ref <Execute>d__);
		}
	}
}
