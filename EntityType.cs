using System;

// Token: 0x0200078B RID: 1931
[Flags]
public enum EntityType
{
	// Token: 0x0400324F RID: 12879
	Player = 1,
	// Token: 0x04003250 RID: 12880
	NPC = 2,
	// Token: 0x04003251 RID: 12881
	WorldItem = 4,
	// Token: 0x04003252 RID: 12882
	Corpse = 8,
	// Token: 0x04003253 RID: 12883
	TimedExplosive = 16,
	// Token: 0x04003254 RID: 12884
	Chair = 32,
	// Token: 0x04003255 RID: 12885
	BasePlayerNPC = 64
}
