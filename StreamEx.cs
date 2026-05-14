using System;
using System.IO;

// Token: 0x02001292 RID: 4754
public static class StreamEx
{
	// Token: 0x06006F29 RID: 28457 RVA: 0x0027711C File Offset: 0x0027531C
	public static void WriteToOtherStream(this Stream self, Stream target)
	{
		int count;
		while ((count = self.Read(global::StreamEx.StaticBuffer, 0, global::StreamEx.StaticBuffer.Length)) > 0)
		{
			target.Write(global::StreamEx.StaticBuffer, 0, count);
		}
	}

	// Token: 0x0400685C RID: 26716
	private static readonly byte[] StaticBuffer = new byte[16384];
}
