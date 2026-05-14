using System;
using System.Collections.Generic;

namespace CompanionServer
{
	// Token: 0x020013F5 RID: 5109
	public interface IBroadcastSender<TMessage>
	{
		// Token: 0x06007521 RID: 29985
		void BroadcastTo(List<Connection> targets, TMessage message);
	}
}
