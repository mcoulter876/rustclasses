using System;

// Token: 0x02000A0E RID: 2574
public interface ISubscribable
{
	// Token: 0x06005224 RID: 21028
	bool AddSubscription(ulong steamId);

	// Token: 0x06005225 RID: 21029
	bool RemoveSubscription(ulong steamId);

	// Token: 0x06005226 RID: 21030
	bool HasSubscription(ulong steamId);
}
