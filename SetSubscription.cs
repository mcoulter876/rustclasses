using System;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200141A RID: 5146
	public class SetSubscription : BaseEntityHandler<AppFlag>
	{
		// Token: 0x060075B0 RID: 30128 RVA: 0x00296AAC File Offset: 0x00294CAC
		public override void Execute()
		{
			global::ISubscribable subscribable = base.Entity as global::ISubscribable;
			if (subscribable != null)
			{
				if (base.Proto.value)
				{
					if (subscribable.AddSubscription(base.UserId))
					{
						base.SendSuccess();
					}
					else
					{
						base.SendError("too_many_subscribers");
					}
				}
				else
				{
					subscribable.RemoveSubscription(base.UserId);
				}
				base.SendSuccess();
				return;
			}
			base.SendError("wrong_type");
		}
	}
}
