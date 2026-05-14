using System;

// Token: 0x02000850 RID: 2128
public class GrowableGene
{
	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06004968 RID: 18792 RVA: 0x001AD95C File Offset: 0x001ABB5C
	// (set) Token: 0x06004969 RID: 18793 RVA: 0x001AD964 File Offset: 0x001ABB64
	public global::GrowableGenetics.GeneType Type { get; private set; }

	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x0600496A RID: 18794 RVA: 0x001AD970 File Offset: 0x001ABB70
	// (set) Token: 0x0600496B RID: 18795 RVA: 0x001AD978 File Offset: 0x001ABB78
	public global::GrowableGenetics.GeneType PreviousType { get; private set; }

	// Token: 0x0600496C RID: 18796 RVA: 0x001AD984 File Offset: 0x001ABB84
	public void Set(global::GrowableGenetics.GeneType geneType, bool firstSet = false)
	{
		if (firstSet)
		{
			this.SetPrevious(geneType);
		}
		else
		{
			this.SetPrevious(this.Type);
		}
		this.Type = geneType;
	}

	// Token: 0x0600496D RID: 18797 RVA: 0x001AD9A8 File Offset: 0x001ABBA8
	public void SetPrevious(global::GrowableGenetics.GeneType type)
	{
		this.PreviousType = type;
	}

	// Token: 0x0600496E RID: 18798 RVA: 0x001AD9B4 File Offset: 0x001ABBB4
	public string GetDisplayCharacter()
	{
		return global::GrowableGene.GetDisplayCharacter(this.Type);
	}

	// Token: 0x0600496F RID: 18799 RVA: 0x001AD9C4 File Offset: 0x001ABBC4
	public static string GetDisplayCharacter(global::GrowableGenetics.GeneType type)
	{
		switch (type)
		{
		case global::GrowableGenetics.GeneType.Empty:
			return "X";
		case global::GrowableGenetics.GeneType.WaterRequirement:
			return "W";
		case global::GrowableGenetics.GeneType.GrowthSpeed:
			return "G";
		case global::GrowableGenetics.GeneType.Yield:
			return "Y";
		case global::GrowableGenetics.GeneType.Hardiness:
			return "H";
		default:
			return "U";
		}
	}

	// Token: 0x06004970 RID: 18800 RVA: 0x001ADA10 File Offset: 0x001ABC10
	public static global::GrowableGenetics.GeneType GetGeneFromDisplayCharacter(char displayCharacter)
	{
		char c = char.ToUpper(displayCharacter);
		if (c == 'G')
		{
			return global::GrowableGenetics.GeneType.GrowthSpeed;
		}
		if (c == 'H')
		{
			return global::GrowableGenetics.GeneType.Hardiness;
		}
		switch (c)
		{
		case 'W':
			return global::GrowableGenetics.GeneType.WaterRequirement;
		case 'X':
			return global::GrowableGenetics.GeneType.Empty;
		case 'Y':
			return global::GrowableGenetics.GeneType.Yield;
		default:
			return global::GrowableGenetics.GeneType.Empty;
		}
	}

	// Token: 0x06004971 RID: 18801 RVA: 0x001ADA50 File Offset: 0x001ABC50
	public string GetColourCodedDisplayCharacter()
	{
		return global::GrowableGene.GetColourCodedDisplayCharacter(this.Type);
	}

	// Token: 0x06004972 RID: 18802 RVA: 0x001ADA60 File Offset: 0x001ABC60
	public static string GetColourCodedDisplayCharacter(global::GrowableGenetics.GeneType type)
	{
		return "<color=" + (global::GrowableGene.IsPositive(type) ? "#60891B>" : "#AA4734>") + global::GrowableGene.GetDisplayCharacter(type) + "</color>";
	}

	// Token: 0x06004973 RID: 18803 RVA: 0x001ADA8C File Offset: 0x001ABC8C
	public static bool IsPositive(global::GrowableGenetics.GeneType type)
	{
		switch (type)
		{
		case global::GrowableGenetics.GeneType.Empty:
			return false;
		case global::GrowableGenetics.GeneType.WaterRequirement:
			return false;
		case global::GrowableGenetics.GeneType.GrowthSpeed:
			return true;
		case global::GrowableGenetics.GeneType.Yield:
			return true;
		case global::GrowableGenetics.GeneType.Hardiness:
			return true;
		default:
			return false;
		}
	}

	// Token: 0x06004974 RID: 18804 RVA: 0x001ADAB8 File Offset: 0x001ABCB8
	public bool IsPositive()
	{
		return global::GrowableGene.IsPositive(this.Type);
	}
}
