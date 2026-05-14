using System;

// Token: 0x020004B2 RID: 1202
public class Boar : global::BaseAnimalNPC
{
	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x060039F3 RID: 14835 RVA: 0x00167650 File Offset: 0x00165850
	public override float RealisticMass
	{
		get
		{
			return 85f;
		}
	}

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x060039F4 RID: 14836 RVA: 0x00167658 File Offset: 0x00165858
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x060039F5 RID: 14837 RVA: 0x0016765C File Offset: 0x0016585C
	public override bool WantsToEat(global::BaseEntity best)
	{
		if (best.HasTrait(global::BaseEntity.TraitFlag.Alive))
		{
			return false;
		}
		if (best.HasTrait(global::BaseEntity.TraitFlag.Meat))
		{
			return false;
		}
		global::CollectibleEntity collectibleEntity = best as global::CollectibleEntity;
		if (collectibleEntity != null)
		{
			global::ItemAmount[] itemList = collectibleEntity.itemList;
			for (int i = 0; i < itemList.Length; i++)
			{
				if (itemList[i].itemDef.category == global::ItemCategory.Food)
				{
					return true;
				}
			}
		}
		return base.WantsToEat(best);
	}

	// Token: 0x060039F6 RID: 14838 RVA: 0x001676C0 File Offset: 0x001658C0
	public override string Categorize()
	{
		return "Boar";
	}

	// Token: 0x040025F7 RID: 9719
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 5f;
}
