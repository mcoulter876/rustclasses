using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VLB;

// Token: 0x02001152 RID: 4434
public class UIMixingTableItem : MonoBehaviour
{
	// Token: 0x06006C31 RID: 27697 RVA: 0x0026E5A0 File Offset: 0x0026C7A0
	public void Init(global::Recipe r, UnityAction<global::Recipe> onClicked)
	{
		this.Recipe = r;
		if (this.Recipe == null)
		{
			return;
		}
		base.gameObject.GetOrAddComponent<Button>().onClick.AddListener(delegate()
		{
			onClicked(this.Recipe);
		});
		this.ItemIcon.sprite = this.Recipe.DisplayIcon;
		this.TextItemNameAndQuantity.SetText(string.Format("{0} x {1}", this.Recipe.ProducedItemCount, this.Recipe.DisplayName), true, false);
		this.ItemTooltip.Text = this.Recipe.DisplayDescription;
		for (int i = 0; i < this.Ingredients.Length; i++)
		{
			if (i >= this.Recipe.Ingredients.Length)
			{
				this.Ingredients[i].InitBlank();
			}
			else
			{
				this.Ingredients[i].Init(this.Recipe.Ingredients[i], this.Recipe.ProducedItem);
			}
		}
	}

	// Token: 0x06006C32 RID: 27698 RVA: 0x0026E6B4 File Offset: 0x0026C8B4
	public void CleanUp()
	{
		Button component = base.gameObject.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.RemoveAllListeners();
		}
	}

	// Token: 0x06006C33 RID: 27699 RVA: 0x0026E6E4 File Offset: 0x0026C8E4
	public void SetAvailable(bool flag)
	{
		this.Available = flag;
		this.TextItemNameAndQuantity.color = (flag ? new Color(0.78f, 0.78f, 0.78f) : Color.grey);
	}

	// Token: 0x040062F8 RID: 25336
	public Image ItemIcon;

	// Token: 0x040062F9 RID: 25337
	public global::Tooltip ItemTooltip;

	// Token: 0x040062FA RID: 25338
	public RustText TextItemNameAndQuantity;

	// Token: 0x040062FB RID: 25339
	public global::UIMixingTableItemIngredient[] Ingredients;

	// Token: 0x040062FC RID: 25340
	public bool Available;

	// Token: 0x040062FD RID: 25341
	public global::Recipe Recipe;
}
