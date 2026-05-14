using System;

// Token: 0x0200001B RID: 27
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class TestDescriptionAttribute : Attribute
{
	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600008E RID: 142 RVA: 0x00003BBC File Offset: 0x00001DBC
	// (set) Token: 0x0600008F RID: 143 RVA: 0x00003BC4 File Offset: 0x00001DC4
	public string Description { get; set; }

	// Token: 0x06000090 RID: 144 RVA: 0x00003BD0 File Offset: 0x00001DD0
	public TestDescriptionAttribute(string description)
	{
		this.Description = description;
	}
}
