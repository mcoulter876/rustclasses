using System;

// Token: 0x020004B1 RID: 1201
public class Polarbear : global::BaseAnimalNPC
{
	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x060039ED RID: 14829 RVA: 0x00167614 File Offset: 0x00165814
	public override float RealisticMass
	{
		get
		{
			return 150f;
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x060039EE RID: 14830 RVA: 0x0016761C File Offset: 0x0016581C
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x060039EF RID: 14831 RVA: 0x00167620 File Offset: 0x00165820
	public override bool WantsToEat(global::BaseEntity best)
	{
		return !best.HasTrait(global::BaseEntity.TraitFlag.Alive) && base.WantsToEat(best);
	}

	// Token: 0x060039F0 RID: 14832 RVA: 0x00167634 File Offset: 0x00165834
	public override string Categorize()
	{
		return "Polarbear";
	}

	// Token: 0x040025F6 RID: 9718
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 1f;
}
