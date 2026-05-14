using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001210 RID: 4624
public class UIGenesDisplay : MonoBehaviour
{
	// Token: 0x06006DC6 RID: 28102 RVA: 0x00272C8C File Offset: 0x00270E8C
	public void Init(global::GrowableGenes genes)
	{
		int num = 0;
		foreach (global::GrowableGene gene in genes.Genes)
		{
			this.GeneUI[num].Init(gene);
			num++;
			if (num < genes.Genes.Length)
			{
				this.TextLinks[num - 1].color = (genes.Genes[num].IsPositive() ? this.GeneUI[num - 1].PositiveColour : this.GeneUI[num - 1].NegativeColour);
			}
		}
	}

	// Token: 0x06006DC7 RID: 28103 RVA: 0x00272D10 File Offset: 0x00270F10
	public void InitDualRow(global::GrowableGenes genes, bool firstRow)
	{
		if (firstRow)
		{
			this.InitFirstRow(genes);
			return;
		}
		this.InitSecondRow(genes);
	}

	// Token: 0x06006DC8 RID: 28104 RVA: 0x00272D24 File Offset: 0x00270F24
	private void InitFirstRow(global::GrowableGenes genes)
	{
		int num = 0;
		foreach (global::GrowableGene growableGene in genes.Genes)
		{
			if (growableGene.Type != growableGene.PreviousType)
			{
				this.GeneUI[num].InitPrevious(growableGene);
			}
			else
			{
				this.GeneUI[num].Init(growableGene);
			}
			num++;
			if (num >= genes.Genes.Length)
			{
				return;
			}
			if (growableGene.Type != growableGene.PreviousType || genes.Genes[num].Type != genes.Genes[num].PreviousType)
			{
				this.TextLinks[num - 1].enabled = false;
			}
			else
			{
				this.TextLinks[num - 1].enabled = true;
				this.TextLinks[num - 1].color = (genes.Genes[num].IsPositive() ? this.GeneUI[num - 1].PositiveColour : this.GeneUI[num - 1].NegativeColour);
			}
		}
	}

	// Token: 0x06006DC9 RID: 28105 RVA: 0x00272E18 File Offset: 0x00271018
	private void InitSecondRow(global::GrowableGenes genes)
	{
		int num = 0;
		foreach (global::GrowableGene growableGene in genes.Genes)
		{
			if (growableGene.Type != growableGene.PreviousType)
			{
				this.GeneUI[num].Init(growableGene);
			}
			else
			{
				this.GeneUI[num].Hide();
			}
			num++;
			if (num >= genes.Genes.Length)
			{
				return;
			}
			this.TextLinks[num - 1].enabled = false;
			global::GrowableGene growableGene2 = genes.Genes[num];
			this.TextDiagLinks[num - 1].enabled = false;
			if (growableGene.Type != growableGene.PreviousType && growableGene2.Type != growableGene2.PreviousType)
			{
				this.TextLinks[num - 1].enabled = true;
				this.TextLinks[num - 1].color = (growableGene2.IsPositive() ? this.GeneUI[num - 1].PositiveColour : this.GeneUI[num - 1].NegativeColour);
			}
			else if (growableGene.Type == growableGene.PreviousType && growableGene2.Type != growableGene2.PreviousType)
			{
				this.ShowDiagLink(num - 1, -43f, growableGene2);
			}
			else if (growableGene.Type != growableGene.PreviousType && growableGene2.Type == growableGene2.PreviousType)
			{
				this.ShowDiagLink(num - 1, 43f, growableGene2);
			}
		}
	}

	// Token: 0x06006DCA RID: 28106 RVA: 0x00272F74 File Offset: 0x00271174
	private void ShowDiagLink(int index, float rotation, global::GrowableGene nextGene)
	{
		Vector3 localEulerAngles = this.TextDiagLinks[index].transform.localEulerAngles;
		localEulerAngles.z = rotation;
		this.TextDiagLinks[index].transform.localEulerAngles = localEulerAngles;
		this.TextDiagLinks[index].enabled = true;
		this.TextDiagLinks[index].color = (nextGene.IsPositive() ? this.GeneUI[index].PositiveColour : this.GeneUI[index].NegativeColour);
	}

	// Token: 0x04006710 RID: 26384
	public global::UIGene[] GeneUI;

	// Token: 0x04006711 RID: 26385
	public Text[] TextLinks;

	// Token: 0x04006712 RID: 26386
	public Text[] TextDiagLinks;
}
