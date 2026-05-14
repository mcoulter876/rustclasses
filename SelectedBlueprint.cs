using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010FE RID: 4350
public class SelectedBlueprint : SingletonComponent<global::SelectedBlueprint>, global::IInventoryChanged
{
	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x06006BBD RID: 27581 RVA: 0x0026D498 File Offset: 0x0026B698
	public static bool isOpen
	{
		get
		{
			return !(SingletonComponent<global::SelectedBlueprint>.Instance == null) && SingletonComponent<global::SelectedBlueprint>.Instance.blueprint != null;
		}
	}

	// Token: 0x04006108 RID: 24840
	public global::ItemBlueprint blueprint;

	// Token: 0x04006109 RID: 24841
	public InputField craftAmountText;

	// Token: 0x0400610A RID: 24842
	public GameObject ingredientGrid;

	// Token: 0x0400610B RID: 24843
	public global::IconSkinPicker skinPicker;

	// Token: 0x0400610C RID: 24844
	public Image iconImage;

	// Token: 0x0400610D RID: 24845
	public RustText titleText;

	// Token: 0x0400610E RID: 24846
	public RustText descriptionText;

	// Token: 0x0400610F RID: 24847
	public CanvasGroup CraftArea;

	// Token: 0x04006110 RID: 24848
	public Button CraftButton;

	// Token: 0x04006111 RID: 24849
	public RustText CraftingTime;

	// Token: 0x04006112 RID: 24850
	public RustText CraftingAmount;

	// Token: 0x04006113 RID: 24851
	public GameObject TutorialCraftButtonHighlight;

	// Token: 0x04006114 RID: 24852
	public Sprite FavouriteOnSprite;

	// Token: 0x04006115 RID: 24853
	public Sprite FavouriteOffSprite;

	// Token: 0x04006116 RID: 24854
	public Image FavouriteButtonStatusMarker;

	// Token: 0x04006117 RID: 24855
	public GameObject[] workbenchReqs;

	// Token: 0x04006118 RID: 24856
	private global::ItemInformationPanel[] informationPanels;
}
