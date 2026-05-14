using System;

// Token: 0x02000A96 RID: 2710
[Flags]
public enum EnvironmentType
{
	// Token: 0x0400425D RID: 16989
	Underground = 1,
	// Token: 0x0400425E RID: 16990
	Building = 2,
	// Token: 0x0400425F RID: 16991
	Outdoor = 4,
	// Token: 0x04004260 RID: 16992
	Elevator = 8,
	// Token: 0x04004261 RID: 16993
	PlayerConstruction = 16,
	// Token: 0x04004262 RID: 16994
	TrainTunnels = 32,
	// Token: 0x04004263 RID: 16995
	UnderwaterLab = 64,
	// Token: 0x04004264 RID: 16996
	Submarine = 128,
	// Token: 0x04004265 RID: 16997
	BuildingDark = 256,
	// Token: 0x04004266 RID: 16998
	BuildingVeryDark = 512,
	// Token: 0x04004267 RID: 16999
	NoSunlight = 1024,
	// Token: 0x04004268 RID: 17000
	SpatiallyAware = 2048,
	// Token: 0x04004269 RID: 17001
	Entrance = 4096
}
