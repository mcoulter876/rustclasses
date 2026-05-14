using System;

// Token: 0x020004E5 RID: 1253
public class Stag : global::BaseAnimalNPC
{
	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06003B94 RID: 15252 RVA: 0x0016D8BC File Offset: 0x0016BABC
	public override float RealisticMass
	{
		get
		{
			return 200f;
		}
	}

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x06003B95 RID: 15253 RVA: 0x0016D8C4 File Offset: 0x0016BAC4
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x06003B96 RID: 15254 RVA: 0x0016D8C8 File Offset: 0x0016BAC8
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

	// Token: 0x06003B97 RID: 15255 RVA: 0x0016D92C File Offset: 0x0016BB2C
	public override string Categorize()
	{
		return "Stag";
	}

	// Token: 0x040026A2 RID: 9890
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 3f;
}
