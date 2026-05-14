using System;

// Token: 0x02000985 RID: 2437
public interface ICanFireHelicopterFlares
{
	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x06004FA6 RID: 20390
	global::BaseEntity flareEntity { get; }

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x06004FA7 RID: 20391
	global::HelicopterFlares FlaresInstance { get; }

	// Token: 0x06004FA8 RID: 20392
	void FireFlares();

	// Token: 0x06004FA9 RID: 20393
	void FlareFireFailed(global::BasePlayer player);
}
