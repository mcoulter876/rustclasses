using System;

// Token: 0x02000D86 RID: 3462
public struct DungeonGridConnectionHash
{
	// Token: 0x17000789 RID: 1929
	// (get) Token: 0x06006085 RID: 24709 RVA: 0x00223F38 File Offset: 0x00222138
	public int Value
	{
		get
		{
			return (this.North ? 1 : 0) | (this.South ? 2 : 0) | (this.West ? 4 : 0) | (this.East ? 8 : 0);
		}
	}

	// Token: 0x04004FA8 RID: 20392
	public bool North;

	// Token: 0x04004FA9 RID: 20393
	public bool South;

	// Token: 0x04004FAA RID: 20394
	public bool West;

	// Token: 0x04004FAB RID: 20395
	public bool East;
}
