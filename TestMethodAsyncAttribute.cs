using System;

// Token: 0x02000018 RID: 24
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class TestMethodAsyncAttribute : global::TestMethodAttribute
{
	// Token: 0x06000088 RID: 136 RVA: 0x00003B6C File Offset: 0x00001D6C
	public TestMethodAsyncAttribute(params object[] testParameters) : base(testParameters)
	{
	}
}
