using System;

// Token: 0x02000019 RID: 25
[AttributeUsage(AttributeTargets.Method)]
public class TestParameterSourceAttribute : Attribute
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000089 RID: 137 RVA: 0x00003B78 File Offset: 0x00001D78
	// (set) Token: 0x0600008A RID: 138 RVA: 0x00003B80 File Offset: 0x00001D80
	public string SourceName { get; private set; }

	// Token: 0x0600008B RID: 139 RVA: 0x00003B8C File Offset: 0x00001D8C
	public TestParameterSourceAttribute(string sourceName)
	{
		this.SourceName = sourceName;
	}
}
