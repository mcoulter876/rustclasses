using System;
using System.Text;
using Facepunch;
using UnityEngine;

// Token: 0x02000854 RID: 2132
public class GrowableGenes
{
	// Token: 0x06004981 RID: 18817 RVA: 0x001ADCB4 File Offset: 0x001ABEB4
	public GrowableGenes()
	{
		this.Clear();
	}

	// Token: 0x06004982 RID: 18818 RVA: 0x001ADCC4 File Offset: 0x001ABEC4
	private void Clear()
	{
		this.Genes = new global::GrowableGene[6];
		for (int i = 0; i < 6; i++)
		{
			this.Genes[i] = new global::GrowableGene();
		}
	}

	// Token: 0x06004983 RID: 18819 RVA: 0x001ADCF8 File Offset: 0x001ABEF8
	public void GenerateFavourableGenes(global::GrowableEntity growable, float geneChance = -1f)
	{
		if (growable == null)
		{
			return;
		}
		if (growable.Properties.Genes == null)
		{
			return;
		}
		this.CalculateBaseWeights(growable.Properties.Genes);
		for (int i = 0; i < 6; i++)
		{
			this.CalculateSlotWeights(growable.Properties.Genes, i);
			this.Genes[i].Set(this.PickFavourableGeneType(geneChance), true);
		}
	}

	// Token: 0x06004984 RID: 18820 RVA: 0x001ADD68 File Offset: 0x001ABF68
	public void GenerateRandom(global::GrowableEntity growable)
	{
		if (growable == null)
		{
			return;
		}
		if (growable.Properties.Genes == null)
		{
			return;
		}
		this.CalculateBaseWeights(growable.Properties.Genes);
		for (int i = 0; i < 6; i++)
		{
			this.CalculateSlotWeights(growable.Properties.Genes, i);
			this.Genes[i].Set(this.PickWeightedGeneType(), true);
		}
	}

	// Token: 0x06004985 RID: 18821 RVA: 0x001ADDD8 File Offset: 0x001ABFD8
	private void CalculateBaseWeights(global::GrowableGeneProperties properties)
	{
		int num = 0;
		foreach (global::GrowableGeneProperties.GeneWeight geneWeight in properties.Weights)
		{
			global::GrowableGenes.baseWeights[num].GeneType = (global::GrowableGenes.slotWeights[num].GeneType = (global::GrowableGenetics.GeneType)num);
			global::GrowableGenes.baseWeights[num].Weighting = geneWeight.BaseWeight;
			num++;
		}
	}

	// Token: 0x06004986 RID: 18822 RVA: 0x001ADE44 File Offset: 0x001AC044
	private void CalculateSlotWeights(global::GrowableGeneProperties properties, int slot)
	{
		int num = 0;
		foreach (global::GrowableGeneProperties.GeneWeight geneWeight in properties.Weights)
		{
			global::GrowableGenes.slotWeights[num].Weighting = global::GrowableGenes.baseWeights[num].Weighting + geneWeight.SlotWeights[slot];
			num++;
		}
	}

	// Token: 0x06004987 RID: 18823 RVA: 0x001ADEA0 File Offset: 0x001AC0A0
	private global::GrowableGenetics.GeneType PickWeightedGeneType()
	{
		float num = 0f;
		foreach (global::GrowableGenetics.GeneWeighting geneWeighting in global::GrowableGenes.slotWeights)
		{
			num += geneWeighting.Weighting;
		}
		global::GrowableGenetics.GeneType result = global::GrowableGenetics.GeneType.Empty;
		float num2 = UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		foreach (global::GrowableGenetics.GeneWeighting geneWeighting2 in global::GrowableGenes.slotWeights)
		{
			num3 += geneWeighting2.Weighting;
			if (num2 < num3)
			{
				result = geneWeighting2.GeneType;
				break;
			}
		}
		return result;
	}

	// Token: 0x06004988 RID: 18824 RVA: 0x001ADF34 File Offset: 0x001AC134
	private global::GrowableGenetics.GeneType PickFavourableGeneType(float favourableGeneChance = -1f)
	{
		if (favourableGeneChance < 0f)
		{
			favourableGeneChance = global::PlanterBoxStatic.FavourableGeneChance;
		}
		BufferList<global::GrowableGenetics.GeneWeighting> bufferList = Pool.Get<BufferList<global::GrowableGenetics.GeneWeighting>>();
		BufferList<global::GrowableGenetics.GeneWeighting> bufferList2 = Pool.Get<BufferList<global::GrowableGenetics.GeneWeighting>>();
		float num = 0f;
		float num2 = 0f;
		foreach (global::GrowableGenetics.GeneWeighting geneWeighting in global::GrowableGenes.slotWeights)
		{
			if (global::GrowableGene.IsPositive(geneWeighting.GeneType))
			{
				bufferList.Add(geneWeighting);
				num += geneWeighting.Weighting;
			}
			else
			{
				bufferList2.Add(geneWeighting);
				num2 += geneWeighting.Weighting;
			}
		}
		float num3 = Mathx.RemapValClamped(Mathf.Clamp(favourableGeneChance, 0f, 1f), 0f, 1f, 1f, 0f);
		float maxInclusive = num + num2 * num3;
		float num4 = UnityEngine.Random.Range(0f, maxInclusive);
		float num5 = 0f;
		foreach (global::GrowableGenetics.GeneWeighting geneWeighting2 in bufferList)
		{
			num5 += geneWeighting2.Weighting;
			if (num4 < num5)
			{
				Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList);
				Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList2);
				return geneWeighting2.GeneType;
			}
		}
		foreach (global::GrowableGenetics.GeneWeighting geneWeighting3 in bufferList2)
		{
			num5 += geneWeighting3.Weighting * num3;
			if (num4 < num5)
			{
				Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList);
				Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList2);
				return geneWeighting3.GeneType;
			}
		}
		Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList);
		Pool.FreeUnmanaged<global::GrowableGenetics.GeneWeighting>(ref bufferList2);
		return global::GrowableGenetics.GeneType.Empty;
	}

	// Token: 0x06004989 RID: 18825 RVA: 0x001AE0EC File Offset: 0x001AC2EC
	public int GetGeneTypeCount(global::GrowableGenetics.GeneType geneType)
	{
		int num = 0;
		global::GrowableGene[] genes = this.Genes;
		for (int i = 0; i < genes.Length; i++)
		{
			if (genes[i].Type == geneType)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600498A RID: 18826 RVA: 0x001AE120 File Offset: 0x001AC320
	public int GetPositiveGeneCount()
	{
		int num = 0;
		global::GrowableGene[] genes = this.Genes;
		for (int i = 0; i < genes.Length; i++)
		{
			if (genes[i].IsPositive())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x001AE154 File Offset: 0x001AC354
	public int GetNegativeGeneCount()
	{
		int num = 0;
		global::GrowableGene[] genes = this.Genes;
		for (int i = 0; i < genes.Length; i++)
		{
			if (!genes[i].IsPositive())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600498C RID: 18828 RVA: 0x001AE188 File Offset: 0x001AC388
	public void Save(global::BaseNetworkable.SaveInfo info)
	{
		info.msg.growableEntity.genes = global::GrowableGeneEncoding.EncodeGenesToInt(this);
		info.msg.growableEntity.previousGenes = global::GrowableGeneEncoding.EncodePreviousGenesToInt(this);
	}

	// Token: 0x0600498D RID: 18829 RVA: 0x001AE1B8 File Offset: 0x001AC3B8
	public void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.growableEntity == null)
		{
			return;
		}
		global::GrowableGeneEncoding.DecodeIntToGenes(info.msg.growableEntity.genes, this);
		global::GrowableGeneEncoding.DecodeIntToPreviousGenes(info.msg.growableEntity.previousGenes, this);
	}

	// Token: 0x0600498E RID: 18830 RVA: 0x001AE1F4 File Offset: 0x001AC3F4
	public void DebugPrint()
	{
		Debug.Log(this.GetDisplayString(false));
	}

	// Token: 0x0600498F RID: 18831 RVA: 0x001AE204 File Offset: 0x001AC404
	private string GetDisplayString(bool previousGenes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 6; i++)
		{
			stringBuilder.Append(global::GrowableGene.GetDisplayCharacter(previousGenes ? this.Genes[i].PreviousType : this.Genes[i].Type));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0400358C RID: 13708
	public global::GrowableGene[] Genes;

	// Token: 0x0400358D RID: 13709
	private static global::GrowableGenetics.GeneWeighting[] baseWeights = new global::GrowableGenetics.GeneWeighting[6];

	// Token: 0x0400358E RID: 13710
	private static global::GrowableGenetics.GeneWeighting[] slotWeights = new global::GrowableGenetics.GeneWeighting[6];
}
