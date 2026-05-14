using System;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001405 RID: 5125
	public class CheckSubscription : BaseEntityHandler<AppEmpty>
	{
		// Token: 0x0600757E RID: 30078 RVA: 0x002957F0 File Offset: 0x002939F0
		public override void Execute()
		{
			global::ISubscribable subscribable = base.Entity as global::ISubscribable;
			if (subscribable != null)
			{
				bool value = subscribable.HasSubscription(base.UserId);
				base.SendFlag(value);
				return;
			}
			base.SendError("wrong_type");
		}
	}
}
