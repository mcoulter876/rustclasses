using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001154 RID: 4436
public class UIMixingTableItemIngredient : MonoBehaviour
{
	// Token: 0x06006C37 RID: 27703 RVA: 0x0026E740 File Offset: 0x0026C940
	public void Init(global::Recipe.RecipeIngredient ingredient, global::ItemDefinition producedItem)
	{
		this.ItemIcon.sprite = ingredient.Ingredient.iconSprite;
		int ingredientCount = ingredient.GetIngredientCount(producedItem);
		this.ItemCount.text = ingredientCount.ToString();
		this.ItemIcon.enabled = true;
		this.ItemCount.enabled = true;
		this.ToolTip.Text = string.Format("{0} x {1}", ingredientCount, ingredient.Ingredient.displayName.translated);
		this.ToolTip.enabled = true;
	}

	// Token: 0x06006C38 RID: 27704 RVA: 0x0026E7D0 File Offset: 0x0026C9D0
	public void InitBlank()
	{
		this.ItemIcon.enabled = false;
		this.ItemCount.enabled = false;
		this.ToolTip.enabled = false;
	}

	// Token: 0x04006300 RID: 25344
	public Image ItemIcon;

	// Token: 0x04006301 RID: 25345
	public Text ItemCount;

	// Token: 0x04006302 RID: 25346
	public global::Tooltip ToolTip;
}
