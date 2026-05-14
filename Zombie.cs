using System;

// Token: 0x020004E9 RID: 1257
public class Zombie : global::BaseAnimalNPC
{
	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06003BA5 RID: 15269 RVA: 0x0016DAD8 File Offset: 0x0016BCD8
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x0016DADC File Offset: 0x0016BCDC
	public override bool WantsToEat(global::BaseEntity best)
	{
		return !best.HasTrait(global::BaseEntity.TraitFlag.Alive) && base.WantsToEat(best);
	}

	// Token: 0x06003BA7 RID: 15271 RVA: 0x0016DAF0 File Offset: 0x0016BCF0
	protected override void TickSleep()
	{
		this.Sleep = 100f;
	}

	// Token: 0x06003BA8 RID: 15272 RVA: 0x0016DB00 File Offset: 0x0016BD00
	public override string Categorize()
	{
		return "Zombie";
	}

	// Token: 0x040026A8 RID: 9896
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population;
}
