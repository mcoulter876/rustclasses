using System;

// Token: 0x0200001A RID: 26
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class TestRepeatCountAttribute : Attribute
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600008C RID: 140 RVA: 0x00003B9C File Offset: 0x00001D9C
	public int RepeatCount { get; }

	// Token: 0x0600008D RID: 141 RVA: 0x00003BA4 File Offset: 0x00001DA4
	public TestRepeatCountAttribute(int repeatCount)
	{
		this.RepeatCount = Math.Max(1, repeatCount);
	}
}
