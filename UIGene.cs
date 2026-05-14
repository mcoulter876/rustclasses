using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200120F RID: 4623
public class UIGene : MonoBehaviour
{
	// Token: 0x06006DC1 RID: 28097 RVA: 0x00272BB8 File Offset: 0x00270DB8
	public void Init(global::GrowableGene gene)
	{
		bool flag = gene.IsPositive();
		this.ImageBG.color = (flag ? this.PositiveColour : this.NegativeColour);
		this.TextGene.color = (flag ? this.PositiveTextColour : this.NegativeTextColour);
		this.TextGene.text = gene.GetDisplayCharacter();
		this.Show();
	}

	// Token: 0x06006DC2 RID: 28098 RVA: 0x00272C1C File Offset: 0x00270E1C
	public void InitPrevious(global::GrowableGene gene)
	{
		this.ImageBG.color = Color.black;
		this.TextGene.color = Color.grey;
		this.TextGene.text = global::GrowableGene.GetDisplayCharacter(gene.PreviousType);
		this.Show();
	}

	// Token: 0x06006DC3 RID: 28099 RVA: 0x00272C5C File Offset: 0x00270E5C
	public void Hide()
	{
		this.Child.gameObject.SetActive(false);
	}

	// Token: 0x06006DC4 RID: 28100 RVA: 0x00272C70 File Offset: 0x00270E70
	public void Show()
	{
		this.Child.gameObject.SetActive(true);
	}

	// Token: 0x04006709 RID: 26377
	public GameObject Child;

	// Token: 0x0400670A RID: 26378
	public Color PositiveColour;

	// Token: 0x0400670B RID: 26379
	public Color NegativeColour;

	// Token: 0x0400670C RID: 26380
	public Color PositiveTextColour;

	// Token: 0x0400670D RID: 26381
	public Color NegativeTextColour;

	// Token: 0x0400670E RID: 26382
	public Image ImageBG;

	// Token: 0x0400670F RID: 26383
	public Text TextGene;
}
