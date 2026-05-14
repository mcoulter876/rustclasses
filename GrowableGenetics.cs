using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000855 RID: 2133
public static class GrowableGenetics
{
	// Token: 0x06004991 RID: 18833 RVA: 0x001AE26C File Offset: 0x001AC46C
	public static void CrossBreed(global::GrowableEntity growable)
	{
		using (PooledList<global::GrowableEntity> pooledList = Pool.Get<PooledList<global::GrowableEntity>>())
		{
			global::Vis.Entities<global::GrowableEntity>(growable.transform.position, 1.5f, pooledList, 524288, QueryTriggerInteraction.Collide);
			bool flag = false;
			for (int i = 0; i < 6; i++)
			{
				global::GrowableGene growableGene = growable.Genes.Genes[i];
				global::GrowableGenetics.GeneWeighting dominantGeneWeighting = global::GrowableGenetics.GetDominantGeneWeighting(growable, pooledList, i);
				if (dominantGeneWeighting.Weighting > growable.Properties.Genes.Weights[(int)growableGene.Type].CrossBreedingWeight)
				{
					flag = true;
					growableGene.Set(dominantGeneWeighting.GeneType, false);
				}
			}
			if (flag)
			{
				growable.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x001AE320 File Offset: 0x001AC520
	private static global::GrowableGenetics.GeneWeighting GetDominantGeneWeighting(global::GrowableEntity crossBreedingGrowable, List<global::GrowableEntity> neighbours, int slot)
	{
		global::PlanterBox planter = crossBreedingGrowable.GetPlanter();
		if (planter == null)
		{
			global::GrowableGenetics.dominant.Weighting = -1f;
			return global::GrowableGenetics.dominant;
		}
		for (int i = 0; i < global::GrowableGenetics.neighbourWeights.Length; i++)
		{
			global::GrowableGenetics.neighbourWeights[i].Weighting = 0f;
			global::GrowableGenetics.neighbourWeights[i].GeneType = (global::GrowableGenetics.GeneType)i;
		}
		global::GrowableGenetics.dominant.Weighting = 0f;
		foreach (global::GrowableEntity growableEntity in neighbours)
		{
			if (growableEntity.isServer)
			{
				global::PlanterBox planter2 = growableEntity.GetPlanter();
				if (!(planter2 == null) && !(planter2 != planter) && !(growableEntity == crossBreedingGrowable) && growableEntity.prefabID == crossBreedingGrowable.prefabID && !growableEntity.IsDead())
				{
					global::GrowableGenetics.GeneType type = growableEntity.Genes.Genes[slot].Type;
					float crossBreedingWeight = growableEntity.Properties.Genes.Weights[(int)type].CrossBreedingWeight;
					global::GrowableGenetics.GeneWeighting[] array = global::GrowableGenetics.neighbourWeights;
					global::GrowableGenetics.GeneType geneType = type;
					float num = array[(int)geneType].Weighting = array[(int)geneType].Weighting + crossBreedingWeight;
					if (num > global::GrowableGenetics.dominant.Weighting)
					{
						global::GrowableGenetics.dominant.Weighting = num;
						global::GrowableGenetics.dominant.GeneType = type;
					}
				}
			}
		}
		return global::GrowableGenetics.dominant;
	}

	// Token: 0x0400358F RID: 13711
	public const int GeneSlotCount = 6;

	// Token: 0x04003590 RID: 13712
	public const float CrossBreedingRadius = 1.5f;

	// Token: 0x04003591 RID: 13713
	private static global::GrowableGenetics.GeneWeighting[] neighbourWeights = new global::GrowableGenetics.GeneWeighting[Enum.GetValues(typeof(global::GrowableGenetics.GeneType)).Length];

	// Token: 0x04003592 RID: 13714
	private static global::GrowableGenetics.GeneWeighting dominant = default(global::GrowableGenetics.GeneWeighting);

	// Token: 0x02000856 RID: 2134
	public enum GeneType
	{
		// Token: 0x04003594 RID: 13716
		Empty,
		// Token: 0x04003595 RID: 13717
		WaterRequirement,
		// Token: 0x04003596 RID: 13718
		GrowthSpeed,
		// Token: 0x04003597 RID: 13719
		Yield,
		// Token: 0x04003598 RID: 13720
		Hardiness
	}

	// Token: 0x02000857 RID: 2135
	public struct GeneWeighting
	{
		// Token: 0x04003599 RID: 13721
		public float Weighting;

		// Token: 0x0400359A RID: 13722
		public global::GrowableGenetics.GeneType GeneType;
	}
}
