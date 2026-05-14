using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch.Extend;
using Rust;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020006D8 RID: 1752
public class VehicleListTools : MonoBehaviour
{
	// Token: 0x060042F6 RID: 17142 RVA: 0x00192FAC File Offset: 0x001911AC
	public void OnPanelOpened()
	{
		this.CacheAllItems();
		this.Refresh();
		this.searchInputText.InputField.ActivateInputField();
	}

	// Token: 0x060042F7 RID: 17143 RVA: 0x00192FCC File Offset: 0x001911CC
	private void OnOpenDevTools()
	{
		this.searchInputText.InputField.ActivateInputField();
	}

	// Token: 0x060042F8 RID: 17144 RVA: 0x00192FE0 File Offset: 0x001911E0
	private void CacheAllItems()
	{
		if (this.allItems != null)
		{
			return;
		}
		this.allItems = from x in global::ItemManager.GetItemDefinitions()
		where x.vehicleItem
		orderby x.displayName.translated
		select x;
	}

	// Token: 0x060042F9 RID: 17145 RVA: 0x0019304C File Offset: 0x0019124C
	public void Refresh()
	{
		this.RebuildCategories();
	}

	// Token: 0x060042FA RID: 17146 RVA: 0x00193054 File Offset: 0x00191254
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
		foreach (IGrouping<global::VehicleCategory, global::ItemDefinition> source in from x in global::ItemManager.GetItemDefinitions()
		group x by x.vehicleCategory into x
		orderby x.First<global::ItemDefinition>().vehicleCategory
		select x)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.categoryButton);
			gameObject.transform.SetParent(this.categoryButton.transform.parent, false);
			gameObject.GetComponentInChildren<TextMeshProUGUI>().text = source.First<global::ItemDefinition>().vehicleCategory.ToString();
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

	// Token: 0x060042FB RID: 17147 RVA: 0x00193224 File Offset: 0x00191424
	private void SwitchItemCategory(global::ItemDefinition[] defs)
	{
		this.currentItems = from x in defs
		orderby x.displayName.translated
		select x;
		this.searchInputText.Text = "";
		this.FilterItems(null);
		this.MainScrollRect.verticalNormalizedPosition = 1f;
	}

	// Token: 0x060042FC RID: 17148 RVA: 0x00193284 File Offset: 0x00191484
	public void FilterItems(string searchText)
	{
		if (this.vehicleButtonPrefab == null)
		{
			return;
		}
		this.vehicleButtonParent.DestroyAllChildren(false);
		bool flag = !string.IsNullOrEmpty(searchText);
		string value = flag ? searchText.ToLower() : null;
		IEnumerable<global::ItemDefinition> enumerable = flag ? this.allItems : this.currentItems;
		int num = 0;
		foreach (global::ItemDefinition itemDefinition in enumerable)
		{
			if (itemDefinition.vehicleItem && (!flag || itemDefinition.shortname.ToLower().Contains(value)))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.vehicleButtonPrefab, this.vehicleButtonParent);
				global::VehicleButtonTools componentInChildren = gameObject.GetComponentInChildren<global::VehicleButtonTools>();
				componentInChildren.itemDef = itemDefinition;
				componentInChildren.MainScroll = this.MainScrollRect;
				componentInChildren.image.sprite = itemDefinition.iconSprite;
				componentInChildren.backgroundImage.enabled = !itemDefinition.IsAllowed(EraRestriction.Default);
				gameObject.GetComponentInChildren<TextMeshProUGUI>().text = itemDefinition.displayName.translated;
				num++;
				if (num >= 160)
				{
					break;
				}
			}
		}
	}

	// Token: 0x04002FE1 RID: 12257
	public GameObject categoryButton;

	// Token: 0x04002FE2 RID: 12258
	public GameObject vehicleButtonPrefab;

	// Token: 0x04002FE3 RID: 12259
	public Transform vehicleButtonParent;

	// Token: 0x04002FE4 RID: 12260
	public RustInput searchInputText;

	// Token: 0x04002FE5 RID: 12261
	internal Button lastCategory;

	// Token: 0x04002FE6 RID: 12262
	public ScrollRect MainScrollRect;

	// Token: 0x04002FE7 RID: 12263
	private IOrderedEnumerable<global::ItemDefinition> currentItems;

	// Token: 0x04002FE8 RID: 12264
	private IOrderedEnumerable<global::ItemDefinition> allItems;
}
