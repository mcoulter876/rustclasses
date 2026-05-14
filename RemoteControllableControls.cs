using System;

// Token: 0x02000340 RID: 832
[Flags]
public enum RemoteControllableControls
{
	// Token: 0x04001ED1 RID: 7889
	None = 0,
	// Token: 0x04001ED2 RID: 7890
	Movement = 1,
	// Token: 0x04001ED3 RID: 7891
	Mouse = 2,
	// Token: 0x04001ED4 RID: 7892
	SprintAndDuck = 4,
	// Token: 0x04001ED5 RID: 7893
	Fire = 8,
	// Token: 0x04001ED6 RID: 7894
	Reload = 16,
	// Token: 0x04001ED7 RID: 7895
	Crosshair = 32
}
