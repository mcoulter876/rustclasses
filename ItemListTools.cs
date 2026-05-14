using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch.Extend;
using Rust;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020006C5 RID: 1733
public class ItemListTools : MonoBehaviour
{
	// Token: 0x060042AF RID: 17071 RVA: 0x00191570 File Offset: 0x0018F770
	public void OnPanelOpened()
	{
		this.CacheAllItems();
		this.Refresh();
		this.searchInputText.InputField.ActivateInputField();
	}

	// Token: 0x060042B0 RID: 17072 RVA: 0x00191590 File Offset: 0x0018F790
	private void OnOpenDevTools()
	{
		this.searchInputText.InputField.ActivateInputField();
	}

	// Token: 0x060042B1 RID: 17073 RVA: 0x001915A4 File Offset: 0x0018F7A4
	private void CacheAllItems()
	{
		if (this.allItems != null)
		{
			return;
		}
		this.allItems = from x in global::ItemManager.GetItemDefinitions()
		orderby x.displayName.translated
		select x;
	}

	// Token: 0x060042B2 RID: 17074 RVA: 0x001915E0 File Offset: 0x0018F7E0
	public void Refresh()
	{
		this.RebuildCategories();
	}

	// Token: 0x060042B3 RID: 17075 RVA: 0x001915E8 File Offset: 0x0018F7E8
	private void RebuildCategories()
	{
		for (int i = 0; i < this.categoryButton.transform.parent.childCount; i++)
		{
			Transform child = this.categoryButton.transform.parent.GetChild(i);
			if (!(child == this.categoryButton.transform))
			{
				global::GameManager.Destroy(child.gameObject, 0f);
			}
		}
		this.categoryButton.SetActive(true);
		foreach (IGrouping<global::ItemCategory, global::ItemDefinition> source in from x in global::ItemManager.GetItemDefinitions()
		group x by x.category into x
		orderby x.First<global::ItemDefinition>().category
		select x)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.categoryButton);
			gameObject.transform.SetParent(this.categoryButton.transform.parent, false);
			gameObject.GetComponentInChildren<TextMeshProUGUI>().text = source.First<global::ItemDefinition>().category.ToString();
			Button btn = gameObject.GetComponentInChildren<Button>();
			global::ItemDefinition[] itemArray = source.ToArray<global::ItemDefinition>();
			btn.onClick.AddListener(delegate()
			{
				if (this.lastCategory)
				{
					this.lastCategory.interactable = true;
				}
				this.lastCategory = btn;
				this.lastCategory.interactable = false;
				this.SwitchItemCategory(itemArray);
			});
			if (this.lastCategory == null)
			{
				this.lastCategory = btn;
				this.lastCategory.interactable = false;
				this.SwitchItemCategory(itemArray);
			}
		}
		this.categoryButton.SetActive(false);
	}

	// Token: 0x060042B4 RID: 17076 RVA: 0x001917B8 File Offset: 0x0018F9B8
	private void SwitchItemCategory(global::ItemDefinition[] defs)
	{
		this.currentItems = from x in defs
		orderby x.displayName.translated
		select x;
		this.searchInputText.Text = "";
		this.FilterItems(null);
		this.MainScrollRect.verticalNormalizedPosition = 1f;
	}

	// Token: 0x060042B5 RID: 17077 RVA: 0x00191818 File Offset: 0x0018FA18
	public void FilterItems(string searchText)
	{
		if (this.itemButtonPrefab == null)
		{
			return;
		}
		this.itemButtonParent.DestroyAllChildren(false);
		bool flag = !string.IsNullOrEmpty(searchText);
		string search = flag ? searchText.ToLower() : null;
		IEnumerable<global::ItemDefinition> enumerable = flag ? this.allItems : this.currentItems;
		int num = 0;
		foreach (global::ItemDefinition itemDefinition in enumerable)
		{
			if (!itemDefinition.Hidden() && (!flag || global::ItemSearchUtils.IsValidSearchResult(search, itemDefinition, false)))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemButtonPrefab, this.itemButtonParent);
				gameObject.GetComponentInChildren<TextMeshProUGUI>().text = itemDefinition.displayName.translated;
				gameObject.GetComponentInChildren<global::ItemButtonTools>().itemDef = itemDefinition;
				gameObject.GetComponentInChildren<global::ItemButtonTools>().MainScroll = this.MainScrollRect;
				gameObject.GetComponentInChildren<global::ItemButtonTools>().image.sprite = itemDefinition.iconSprite;
				gameObject.GetComponentInChildren<global::ItemButtonTools>().backgroundImage.enabled = (itemDefinition != null && !itemDefinition.IsAllowed(EraRestriction.Default));
				num++;
				if (num >= 160)
				{
					break;
				}
			}
		}
	}

	// Token: 0x04002F9A RID: 12186
	public GameObject categoryButton;

	// Token: 0x04002F9B RID: 12187
	public GameObject itemButtonPrefab;

	// Token: 0x04002F9C RID: 12188
	public Transform itemButtonParent;

	// Token: 0x04002F9D RID: 12189
	public RustInput searchInputText;

	// Token: 0x04002F9E RID: 12190
	internal Button lastCategory;

	// Token: 0x04002F9F RID: 12191
	public ScrollRect MainScrollRect;

	// Token: 0x04002FA0 RID: 12192
	private IOrderedEnumerable<global::ItemDefinition> currentItems;

	// Token: 0x04002FA1 RID: 12193
	private IOrderedEnumerable<global::ItemDefinition> allItems;
}
