using System;

// Token: 0x02000016 RID: 22
[AttributeUsage(AttributeTargets.Class)]
public class TestClassAttribute : Attribute
{
	// Token: 0x06000083 RID: 131 RVA: 0x00003B2C File Offset: 0x00001D2C
	public string GetCategory()
	{
		return this.Category ?? "Uncategorized";
	}

	// Token: 0x04000039 RID: 57
	public string Category;
}
