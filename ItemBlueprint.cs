using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x02000C05 RID: 3077
public class ItemBlueprint : MonoBehaviour
{
	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06005AEB RID: 23275 RVA: 0x00204C38 File Offset: 0x00202E38
	public global::ItemDefinition targetItem
	{
		get
		{
			if (this._targetItem == null)
			{
				this._targetItem = base.GetComponent<global::ItemDefinition>();
			}
			return this._targetItem;
		}
	}

	// Token: 0x06005AEC RID: 23276 RVA: 0x00204C54 File Offset: 0x00202E54
	public List<global::ItemAmount> GetIngredients()
	{
		global::ItemBlueprint.BlueprintOverride recipeOverride = this.GetRecipeOverride();
		float multiplier = 1f;
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode != null)
		{
			multiplier = activeGameMode.GetCraftingCostModifier(this.targetItem);
		}
		if (recipeOverride.Ingredients != null && recipeOverride.Ingredients.Count > 0)
		{
			this.ApplyMultiplierToIngredients(recipeOverride.Ingredients, multiplier);
			return recipeOverride.Ingredients;
		}
		this.ApplyMultiplierToIngredients(this.ingredients, multiplier);
		return this.ingredients;
	}

	// Token: 0x06005AED RID: 23277 RVA: 0x00204CC8 File Offset: 0x00202EC8
	private void ApplyMultiplierToIngredients(List<global::ItemAmount> ingredients, float multiplier)
	{
		foreach (global::ItemAmount itemAmount in ingredients)
		{
			itemAmount.amount = (float)Mathf.RoundToInt(itemAmount.startAmount * multiplier);
		}
	}

	// Token: 0x06005AEE RID: 23278 RVA: 0x00204D24 File Offset: 0x00202F24
	public float GetCraftTime()
	{
		float craftTime = this.time;
		float num = 5f;
		global::ItemDefinition targetItem = this.targetItem;
		if (targetItem != null && (targetItem.stackable == 1 || targetItem.isHoldable || targetItem.isWearable || targetItem.isUsable || targetItem.category == global::ItemCategory.Construction || targetItem.category == global::ItemCategory.Traps))
		{
			num += (float)Mathf.Max(this.workbenchLevelRequired, 1) * 10f;
		}
		global::ItemBlueprint.BlueprintOverride recipeOverride = this.GetRecipeOverride();
		if (recipeOverride.craftTime > 0f)
		{
			craftTime = recipeOverride.craftTime;
		}
		if (this.ForceThisCraftTime)
		{
			return craftTime;
		}
		return Mathf.Min(num, craftTime);
	}

	// Token: 0x06005AEF RID: 23279 RVA: 0x00204DC4 File Offset: 0x00202FC4
	public global::ItemBlueprint.BlueprintOverride GetRecipeOverride()
	{
		if (this.Overrides.Count == 0)
		{
			return new global::ItemBlueprint.BlueprintOverride(this);
		}
		foreach (global::ItemBlueprint.BlueprintOverride blueprintOverride in this.Overrides)
		{
			if (blueprintOverride.TargetEra == ConVar.Server.Era)
			{
				return blueprintOverride;
			}
		}
		return new global::ItemBlueprint.BlueprintOverride(this);
	}

	// Token: 0x06005AF0 RID: 23280 RVA: 0x00204E40 File Offset: 0x00203040
	public int GetWorkbenchLevel()
	{
		global::ItemBlueprint.BlueprintOverride recipeOverride = this.GetRecipeOverride();
		if (recipeOverride.workbenchLevel != 0)
		{
			return Mathf.Max(0, recipeOverride.workbenchLevel);
		}
		return this.workbenchLevelRequired;
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x06005AF1 RID: 23281 RVA: 0x00204E70 File Offset: 0x00203070
	public bool NeedsSteamDLC
	{
		get
		{
			return this.targetItem.steamDlc != null;
		}
	}

	// Token: 0x040048A1 RID: 18593
	private global::ItemDefinition _targetItem;

	// Token: 0x040048A2 RID: 18594
	public List<global::ItemAmount> ingredients = new List<global::ItemAmount>();

	// Token: 0x040048A3 RID: 18595
	public List<global::ItemDefinition> additionalUnlocks = new List<global::ItemDefinition>();

	// Token: 0x040048A4 RID: 18596
	public bool defaultBlueprint;

	// Token: 0x040048A5 RID: 18597
	public bool userCraftable = true;

	// Token: 0x040048A6 RID: 18598
	public bool isResearchable = true;

	// Token: 0x040048A7 RID: 18599
	public bool forceShowInConveyorFilter;

	// Token: 0x040048A8 RID: 18600
	public Rarity rarity;

	// Token: 0x040048A9 RID: 18601
	[Header("Workbench")]
	public int workbenchLevelRequired;

	// Token: 0x040048AA RID: 18602
	[Header("Scrap")]
	public int scrapRequired;

	// Token: 0x040048AB RID: 18603
	public int scrapFromRecycle;

	// Token: 0x040048AC RID: 18604
	[Tooltip("This item won't show anywhere unless you have the corresponding SteamItem in your inventory - which is defined on the ItemDefinition")]
	[Header("Unlocking")]
	public bool NeedsSteamItem;

	// Token: 0x040048AD RID: 18605
	public global::ItemDefinition RequireUnlockedItem;

	// Token: 0x040048AE RID: 18606
	public int blueprintStackSize = -1;

	// Token: 0x040048AF RID: 18607
	public float time = 1f;

	// Token: 0x040048B0 RID: 18608
	public int amountToCreate = 1;

	// Token: 0x040048B1 RID: 18609
	public bool ForceThisCraftTime;

	// Token: 0x040048B2 RID: 18610
	public string UnlockAchievment;

	// Token: 0x040048B3 RID: 18611
	public string RecycleStat;

	// Token: 0x040048B4 RID: 18612
	public List<global::ItemBlueprint.BlueprintOverride> Overrides = new List<global::ItemBlueprint.BlueprintOverride>();

	// Token: 0x02000C06 RID: 3078
	[Serializable]
	public struct BlueprintOverride
	{
		// Token: 0x06005AF3 RID: 23283 RVA: 0x00204EE0 File Offset: 0x002030E0
		public BlueprintOverride(global::ItemBlueprint bp)
		{
			this.TargetEra = Era.None;
			this.Ingredients = bp.ingredients;
			this.craftTime = bp.time;
			this.workbenchLevel = bp.workbenchLevelRequired;
		}

		// Token: 0x040048B5 RID: 18613
		public Era TargetEra;

		// Token: 0x040048B6 RID: 18614
		public List<global::ItemAmount> Ingredients;

		// Token: 0x040048B7 RID: 18615
		public float craftTime;

		// Token: 0x040048B8 RID: 18616
		public int workbenchLevel;
	}
}
