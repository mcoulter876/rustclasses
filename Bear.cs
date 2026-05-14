using System;

// Token: 0x020004B0 RID: 1200
public class Bear : global::BaseAnimalNPC
{
	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x060039E7 RID: 14823 RVA: 0x001675D8 File Offset: 0x001657D8
	public override float RealisticMass
	{
		get
		{
			return 150f;
		}
	}

	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x060039E8 RID: 14824 RVA: 0x001675E0 File Offset: 0x001657E0
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x001675E4 File Offset: 0x001657E4
	public override bool WantsToEat(global::BaseEntity best)
	{
		return !best.HasTrait(global::BaseEntity.TraitFlag.Alive) && base.WantsToEat(best);
	}

	// Token: 0x060039EA RID: 14826 RVA: 0x001675F8 File Offset: 0x001657F8
	public override string Categorize()
	{
		return "Bear";
	}

	// Token: 0x040025F5 RID: 9717
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 2f;
}
