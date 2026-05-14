using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000FDA RID: 4058
[CreateAssetMenu(menuName = "Rust/Recipe List")]
public class RecipeList : global::BaseScriptableObject
{
	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x060069CD RID: 27085 RVA: 0x00268580 File Offset: 0x00266780
	public List<global::Recipe> AllRecipes
	{
		get
		{
			if (this.initd)
			{
				return this._recipes;
			}
			this.initd = true;
			this._recipes = new List<global::Recipe>();
			if (this.Recipes != null)
			{
				this._recipes.AddRange(this.Recipes);
			}
			if (this.AdditionalRecipeLists != null)
			{
				foreach (global::RecipeList recipeList in this.AdditionalRecipeLists)
				{
					this._recipes.AddRange(recipeList.Recipes);
				}
			}
			return this._recipes;
		}
	}

	// Token: 0x040059F2 RID: 23026
	public global::Recipe[] Recipes;

	// Token: 0x040059F3 RID: 23027
	public global::RecipeList[] AdditionalRecipeLists;

	// Token: 0x040059F4 RID: 23028
	private bool initd;

	// Token: 0x040059F5 RID: 23029
	private List<global::Recipe> _recipes;
}
