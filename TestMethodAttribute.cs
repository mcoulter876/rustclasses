using System;
using JetBrains.Annotations;

// Token: 0x02000017 RID: 23
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
[MeansImplicitUse]
public class TestMethodAttribute : Attribute
{
	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000085 RID: 133 RVA: 0x00003B48 File Offset: 0x00001D48
	// (set) Token: 0x06000086 RID: 134 RVA: 0x00003B50 File Offset: 0x00001D50
	public object[] TestParameters { get; private set; }

	// Token: 0x06000087 RID: 135 RVA: 0x00003B5C File Offset: 0x00001D5C
	public TestMethodAttribute(params object[] testParameters)
	{
		this.TestParameters = testParameters;
	}
}
