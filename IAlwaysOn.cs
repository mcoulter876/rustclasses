using System;

// Token: 0x0200088E RID: 2190
public interface IAlwaysOn
{
	// Token: 0x06004A45 RID: 19013
	void SetAlwaysOn(bool flag);

	// Token: 0x06004A46 RID: 19014 RVA: 0x001B1830 File Offset: 0x001AFA30
	bool IsAlwaysOn()
	{
		return false;
	}

	// Token: 0x06004A47 RID: 19015
	void AlwaysOnToggled(bool flag);
}
