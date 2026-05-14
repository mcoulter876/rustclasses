using System;

// Token: 0x02000C6C RID: 3180
public struct ItemOwnershipShare
{
	// Token: 0x06005C2B RID: 23595 RVA: 0x0020A09C File Offset: 0x0020829C
	public bool IsValid()
	{
		return !string.IsNullOrEmpty(this.reason);
	}

	// Token: 0x04004A92 RID: 19090
	public string username;

	// Token: 0x04004A93 RID: 19091
	public string reason;

	// Token: 0x04004A94 RID: 19092
	public int amount;
}
