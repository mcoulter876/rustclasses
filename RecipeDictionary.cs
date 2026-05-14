using System;
using System.Collections.Generic;

// Token: 0x02000FD9 RID: 4057
public static class RecipeDictionary
{
	// Token: 0x060069C8 RID: 27080 RVA: 0x0026826C File Offset: 0x0026646C
	public static void CacheRecipes(global::RecipeList recipeList)
	{
		if (recipeList == null)
		{
			return;
		}
		Dictionary<int, List<global::Recipe>> dictionary;
		if (global::RecipeDictionary.recipeListsDict.TryGetValue(recipeList.FilenameStringId, out dictionary))
		{
			return;
		}
		Dictionary<int, List<global::Recipe>> dictionary2 = new Dictionary<int, List<global::Recipe>>();
		global::RecipeDictionary.recipeListsDict.Add(recipeList.FilenameStringId, dictionary2);
		foreach (global::Recipe recipe in recipeList.AllRecipes)
		{
			List<global::Recipe> list = null;
			if (!dictionary2.TryGetValue(recipe.Ingredients[0].Ingredient.itemid, out list))
			{
				list = new List<global::Recipe>();
				dictionary2.Add(recipe.Ingredients[0].Ingredient.itemid, list);
			}
			list.Add(recipe);
		}
	}

	// Token: 0x060069C9 RID: 27081 RVA: 0x00268340 File Offset: 0x00266540
	public static global::Recipe GetMatchingRecipeAndQuantity(global::RecipeList recipeList, List<global::Item> orderedIngredients, out int quantity)
	{
		quantity = 0;
		if (recipeList == null)
		{
			return null;
		}
		if (orderedIngredients == null || orderedIngredients.Count == 0)
		{
			return null;
		}
		List<global::Recipe> recipesByFirstIngredient = global::RecipeDictionary.GetRecipesByFirstIngredient(recipeList, orderedIngredients[0]);
		if (recipesByFirstIngredient == null)
		{
			return null;
		}
		foreach (global::Recipe recipe in recipesByFirstIngredient)
		{
			if (!(recipe == null) && recipe.Ingredients.Length == orderedIngredients.Count)
			{
				bool flag = true;
				int num = int.MaxValue;
				int num2 = 0;
				foreach (global::Recipe.RecipeIngredient recipeIngredient in recipe.Ingredients)
				{
					global::Item item = orderedIngredients[num2];
					int ingredientCount = recipeIngredient.GetIngredientCount(recipe.ProducedItem);
					if (recipeIngredient.Ingredient != item.info || item.amount < ingredientCount)
					{
						flag = false;
						break;
					}
					int num3 = item.amount / ingredientCount;
					if (num2 == 0)
					{
						num = num3;
					}
					else if (num3 < num)
					{
						num = num3;
					}
					num2++;
				}
				if (flag)
				{
					quantity = num;
					if (quantity > 1 && !recipe.CanQueueMultiple)
					{
						quantity = 1;
					}
					return recipe;
				}
			}
		}
		return null;
	}

	// Token: 0x060069CA RID: 27082 RVA: 0x00268490 File Offset: 0x00266690
	private static List<global::Recipe> GetRecipesByFirstIngredient(global::RecipeList recipeList, global::Item firstIngredient)
	{
		if (recipeList == null)
		{
			return null;
		}
		if (firstIngredient == null)
		{
			return null;
		}
		Dictionary<int, List<global::Recipe>> dictionary;
		if (!global::RecipeDictionary.recipeListsDict.TryGetValue(recipeList.FilenameStringId, out dictionary))
		{
			global::RecipeDictionary.CacheRecipes(recipeList);
			if (!global::RecipeDictionary.recipeListsDict.TryGetValue(recipeList.FilenameStringId, out dictionary))
			{
				return null;
			}
		}
		if (dictionary == null)
		{
			return null;
		}
		List<global::Recipe> result;
		if (!dictionary.TryGetValue(firstIngredient.info.itemid, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x060069CB RID: 27083 RVA: 0x002684FC File Offset: 0x002666FC
	public static bool ValidIngredientForARecipe(global::Item ingredient, global::RecipeList recipeList)
	{
		if (ingredient == null)
		{
			return false;
		}
		if (recipeList == null)
		{
			return false;
		}
		foreach (global::Recipe recipe in recipeList.AllRecipes)
		{
			if (!(recipe == null) && recipe.ContainsItem(ingredient))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040059F1 RID: 23025
	private static Dictionary<uint, Dictionary<int, List<global::Recipe>>> recipeListsDict = new Dictionary<uint, Dictionary<int, List<global::Recipe>>>();
}
