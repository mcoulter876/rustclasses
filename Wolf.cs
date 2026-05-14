using System;

// Token: 0x020004E8 RID: 1256
public class Wolf : global::BaseAnimalNPC
{
	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06003B9F RID: 15263 RVA: 0x0016DA90 File Offset: 0x0016BC90
	public override float RealisticMass
	{
		get
		{
			return 45f;
		}
	}

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x0016DA98 File Offset: 0x0016BC98
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x0016DA9C File Offset: 0x0016BC9C
	public override bool WantsToEat(global::BaseEntity best)
	{
		return !best.HasTrait(global::BaseEntity.TraitFlag.Alive) && (best.HasTrait(global::BaseEntity.TraitFlag.Meat) || base.WantsToEat(best));
	}

	// Token: 0x06003BA2 RID: 15266 RVA: 0x0016DABC File Offset: 0x0016BCBC
	public override string Categorize()
	{
		return "Wolf";
	}

	// Token: 0x040026A7 RID: 9895
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 2f;
}
