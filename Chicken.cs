using System;
using UnityEngine;

// Token: 0x020004B3 RID: 1203
public class Chicken : global::BaseAnimalNPC
{
	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x060039F9 RID: 14841 RVA: 0x001676DC File Offset: 0x001658DC
	public override float RealisticMass
	{
		get
		{
			return 3f;
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x060039FA RID: 14842 RVA: 0x001676E4 File Offset: 0x001658E4
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.Alive | global::BaseEntity.TraitFlag.Animal | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x060039FB RID: 14843 RVA: 0x001676E8 File Offset: 0x001658E8
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.EggDefinition != null)
		{
			base.InvokeRandomized(new Action(this.QueueEggDropCheck), this.EggDropFrequency, this.EggDropFrequency, this.EggDropFrequency * 0.5f);
		}
	}

	// Token: 0x060039FC RID: 14844 RVA: 0x00167728 File Offset: 0x00165928
	private void QueueEggDropCheck()
	{
		global::Chicken.EggWorkQueue.Add(this);
	}

	// Token: 0x060039FD RID: 14845 RVA: 0x00167738 File Offset: 0x00165938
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

	// Token: 0x060039FE RID: 14846 RVA: 0x0016779C File Offset: 0x0016599C
	private void CheckEggDrop()
	{
		if (base.isServer && UnityEngine.Random.Range(0, 100) > 50 && base.transform != null && global::BaseNetworkable.HasCloseConnections(base.transform.position, 100f))
		{
			this.SpawnEgg();
		}
	}

	// Token: 0x060039FF RID: 14847 RVA: 0x001677E8 File Offset: 0x001659E8
	public void SpawnEgg()
	{
		if (this.EggDefinition != null)
		{
			global::ItemManager.Create(this.EggDefinition, 1, 0UL, true).Drop(base.transform.TransformPoint(this.EggDropLocalPos), -base.transform.forward, default(Quaternion));
		}
	}

	// Token: 0x06003A00 RID: 14848 RVA: 0x00167844 File Offset: 0x00165A44
	public override string Categorize()
	{
		return "Chicken";
	}

	// Token: 0x040025F8 RID: 9720
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 3f;

	// Token: 0x040025F9 RID: 9721
	public global::ItemDefinition EggDefinition;

	// Token: 0x040025FA RID: 9722
	public float EggDropFrequency = 30f;

	// Token: 0x040025FB RID: 9723
	public Vector3 EggDropLocalPos;

	// Token: 0x040025FC RID: 9724
	public static global::Chicken.EggDropWorkQueue EggWorkQueue = new global::Chicken.EggDropWorkQueue();

	// Token: 0x020004B4 RID: 1204
	public class EggDropWorkQueue : ObjectWorkQueue<global::Chicken>
	{
		// Token: 0x06003A03 RID: 14851 RVA: 0x00167878 File Offset: 0x00165A78
		protected override void RunJob(global::Chicken entity)
		{
			if (this.ShouldAdd(entity))
			{
				entity.CheckEggDrop();
			}
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x0016788C File Offset: 0x00165A8C
		protected override bool ShouldAdd(global::Chicken entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
