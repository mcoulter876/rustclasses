using System;

// Token: 0x02000891 RID: 2193
public interface ISplashable
{
	// Token: 0x06004A4C RID: 19020
	bool WantsSplash(global::ItemDefinition splashType, int amount);

	// Token: 0x06004A4D RID: 19021
	int DoSplash(global::ItemDefinition splashType, int amount);
}
