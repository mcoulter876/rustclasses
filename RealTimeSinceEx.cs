using System;
using Network;

// Token: 0x020012BE RID: 4798
public struct RealTimeSinceEx
{
	// Token: 0x0600701C RID: 28700 RVA: 0x0027C0D0 File Offset: 0x0027A2D0
	public static implicit operator double(global::RealTimeSinceEx ts)
	{
		return TimeEx.realtimeSinceStartup - ts.time;
	}

	// Token: 0x0600701D RID: 28701 RVA: 0x0027C0E0 File Offset: 0x0027A2E0
	public static implicit operator global::RealTimeSinceEx(double ts)
	{
		return new global::RealTimeSinceEx
		{
			time = TimeEx.realtimeSinceStartup - ts
		};
	}

	// Token: 0x0600701E RID: 28702 RVA: 0x0027C104 File Offset: 0x0027A304
	public override string ToString()
	{
		return (TimeEx.realtimeSinceStartup - this.time).ToString();
	}

	// Token: 0x040068B7 RID: 26807
	private double time;
}
