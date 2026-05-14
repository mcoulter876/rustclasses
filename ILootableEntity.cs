using System;

// Token: 0x0200085B RID: 2139
public interface ILootableEntity
{
	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x060049A1 RID: 18849
	// (set) Token: 0x060049A2 RID: 18850
	ulong LastLootedBy { get; set; }

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x060049A3 RID: 18851
	// (set) Token: 0x060049A4 RID: 18852
	global::BasePlayer LastLootedByPlayer { get; set; }
}
