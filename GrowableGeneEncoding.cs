using System;
using System.Text;
using ProtoBuf;

// Token: 0x02000851 RID: 2129
public static class GrowableGeneEncoding
{
	// Token: 0x06004976 RID: 18806 RVA: 0x001ADAD0 File Offset: 0x001ABCD0
	public static void EncodeGenesToItem(global::GrowableEntity sourceGrowable, global::Item targetItem)
	{
		if (sourceGrowable == null || sourceGrowable.Genes == null)
		{
			return;
		}
		global::GrowableGeneEncoding.EncodeGenesToItem(global::GrowableGeneEncoding.EncodeGenesToInt(sourceGrowable.Genes), targetItem);
	}

	// Token: 0x06004977 RID: 18807 RVA: 0x001ADAF8 File Offset: 0x001ABCF8
	public static void EncodeGenesToItem(int genes, global::Item targetItem)
	{
		if (targetItem == null)
		{
			return;
		}
		targetItem.instanceData = new ProtoBuf.Item.InstanceData
		{
			ShouldPool = false,
			dataInt = genes
		};
	}

	// Token: 0x06004978 RID: 18808 RVA: 0x001ADB18 File Offset: 0x001ABD18
	public static int EncodeGenesToInt(global::GrowableGenes genes)
	{
		int num = 0;
		for (int i = 0; i < genes.Genes.Length; i++)
		{
			num = global::GrowableGeneEncoding.Set(num, i, (int)genes.Genes[i].Type);
		}
		return num;
	}

	// Token: 0x06004979 RID: 18809 RVA: 0x001ADB50 File Offset: 0x001ABD50
	public static int EncodeGeneStringToInt(string str)
	{
		int num = 0;
		for (int i = 0; i < str.Length; i++)
		{
			num = global::GrowableGeneEncoding.Set(num, i, (int)global::GrowableGene.GetGeneFromDisplayCharacter(str[i]));
		}
		return num;
	}

	// Token: 0x0600497A RID: 18810 RVA: 0x001ADB88 File Offset: 0x001ABD88
	public static int EncodePreviousGenesToInt(global::GrowableGenes genes)
	{
		int num = 0;
		for (int i = 0; i < genes.Genes.Length; i++)
		{
			num = global::GrowableGeneEncoding.Set(num, i, (int)genes.Genes[i].PreviousType);
		}
		return num;
	}

	// Token: 0x0600497B RID: 18811 RVA: 0x001ADBC0 File Offset: 0x001ABDC0
	public static void DecodeIntToGenes(int data, global::GrowableGenes genes)
	{
		for (int i = 0; i < 6; i++)
		{
			genes.Genes[i].Set((global::GrowableGenetics.GeneType)global::GrowableGeneEncoding.Get(data, i), false);
		}
	}

	// Token: 0x0600497C RID: 18812 RVA: 0x001ADBF0 File Offset: 0x001ABDF0
	public static void DecodeIntToPreviousGenes(int data, global::GrowableGenes genes)
	{
		for (int i = 0; i < 6; i++)
		{
			genes.Genes[i].SetPrevious((global::GrowableGenetics.GeneType)global::GrowableGeneEncoding.Get(data, i));
		}
	}

	// Token: 0x0600497D RID: 18813 RVA: 0x001ADC20 File Offset: 0x001ABE20
	public static string DecodeIntToGeneString(int data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 6; i++)
		{
			stringBuilder.Append(global::GrowableGene.GetColourCodedDisplayCharacter((global::GrowableGenetics.GeneType)global::GrowableGeneEncoding.Get(data, i)));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x001ADC58 File Offset: 0x001ABE58
	private static int Set(int storage, int slot, int value)
	{
		int num = slot * 5;
		int num2 = 31 << num;
		return (storage & ~num2) | value << num;
	}

	// Token: 0x0600497F RID: 18815 RVA: 0x001ADC7C File Offset: 0x001ABE7C
	private static int Get(int storage, int slot)
	{
		int num = slot * 5;
		int num2 = 31 << num;
		return (storage & num2) >> num;
	}
}
