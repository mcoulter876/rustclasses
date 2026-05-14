using System;
using UnityEngine;

// Token: 0x02000FD7 RID: 4055
[CreateAssetMenu(menuName = "Rust/Recipe")]
public class Recipe : ScriptableObject
{
	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x060069C2 RID: 27074 RVA: 0x00268134 File Offset: 0x00266334
	public string DisplayName
	{
		get
		{
			if (this.ProducedItem != null)
			{
				return this.ProducedItem.displayName.translated;
			}
			if (this.SpawnedItem != null)
			{
				return this.SpawnedItemName;
			}
			return null;
		}
	}

	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x060069C3 RID: 27075 RVA: 0x00268168 File Offset: 0x00266368
	public string DisplayDescription
	{
		get
		{
			if (this.ProducedItem != null)
			{
				return this.ProducedItem.displayDescription.translated;
			}
			if (this.SpawnedItem != null)
			{
				return this.SpawnedItemDescription;
			}
			return null;
		}
	}

	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x060069C4 RID: 27076 RVA: 0x0026819C File Offset: 0x0026639C
	public Sprite DisplayIcon
	{
		get
		{
			if (this.ProducedItem != null)
			{
				return this.ProducedItem.iconSprite;
			}
			if (this.SpawnedItem != null)
			{
				return this.SpawnedItemIcon;
			}
			return null;
		}
	}

	// Token: 0x060069C5 RID: 27077 RVA: 0x002681C8 File Offset: 0x002663C8
	public bool ContainsItem(global::Item item)
	{
		if (item == null)
		{
			return false;
		}
		if (this.Ingredients == null)
		{
			return false;
		}
		foreach (global::Recipe.RecipeIngredient recipeIngredient in this.Ingredients)
		{
			if (item.info == recipeIngredient.Ingredient)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040059E5 RID: 23013
	[Header("Produced Item")]
	public global::ItemDefinition ProducedItem;

	// Token: 0x040059E6 RID: 23014
	public int ProducedItemCount = 1;

	// Token: 0x040059E7 RID: 23015
	public bool CanQueueMultiple = true;

	// Token: 0x040059E8 RID: 23016
	[Header("Spawned Item")]
	public global::GameObjectRef SpawnedItem;

	// Token: 0x040059E9 RID: 23017
	public string SpawnedItemName;

	// Token: 0x040059EA RID: 23018
	public string SpawnedItemDescription;

	// Token: 0x040059EB RID: 23019
	public Sprite SpawnedItemIcon;

	// Token: 0x040059EC RID: 23020
	[Header("Misc")]
	public bool RequiresBlueprint;

	// Token: 0x040059ED RID: 23021
	public global::Recipe.RecipeIngredient[] Ingredients;

	// Token: 0x040059EE RID: 23022
	public float MixingDuration;

	// Token: 0x02000FD8 RID: 4056
	[Serializable]
	public struct RecipeIngredient
	{
		// Token: 0x060069C7 RID: 27079 RVA: 0x00268230 File Offset: 0x00266430
		public int GetIngredientCount(global::ItemDefinition producedItem)
		{
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			float num = 1f;
			if (activeGameMode != null)
			{
				num = activeGameMode.GetCraftingCostModifier(producedItem);
			}
			return Mathf.RoundToInt((float)this.Count * num);
		}

		// Token: 0x040059EF RID: 23023
		public global::ItemDefinition Ingredient;

		// Token: 0x040059F0 RID: 23024
		[SerializeField]
		private int Count;
	}
}
