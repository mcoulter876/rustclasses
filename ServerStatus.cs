using System;

// Token: 0x02000F8B RID: 3979
public struct ServerStatus
{
	// Token: 0x17000831 RID: 2097
	// (get) Token: 0x0600687A RID: 26746 RVA: 0x0025E2CC File Offset: 0x0025C4CC
	public bool IsFull
	{
		get
		{
			return this.Players + this.QueuedPlayers >= this.MaxPlayers;
		}
	}

	// Token: 0x04005894 RID: 22676
	public bool IsOnline;

	// Token: 0x04005895 RID: 22677
	public RealTimeSince LastSeen;

	// Token: 0x04005896 RID: 22678
	public int Players;

	// Token: 0x04005897 RID: 22679
	public int MaxPlayers;

	// Token: 0x04005898 RID: 22680
	public int QueuedPlayers;
}
