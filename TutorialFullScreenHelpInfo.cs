using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02000434 RID: 1076
[CreateAssetMenu(menuName = "Rust/Tutorials/Full Screen Help Info")]
public class TutorialFullScreenHelpInfo : ScriptableObject
{
	// Token: 0x040023BB RID: 9147
	public static Translate.Phrase MovementPhrase = new Translate.Phrase("help_cat_movement", "MOVEMENT");

	// Token: 0x040023BC RID: 9148
	public static Translate.Phrase CraftingPhrase = new Translate.Phrase("help_cat_crafting", "CRAFTING");

	// Token: 0x040023BD RID: 9149
	public static Translate.Phrase CombatPhrase = new Translate.Phrase("help_cat_combat", "COMBAT");

	// Token: 0x040023BE RID: 9150
	public static Translate.Phrase BuildingPhrase = new Translate.Phrase("help_cat_building", "BUILDING");

	// Token: 0x040023BF RID: 9151
	public static Dictionary<global::TutorialFullScreenHelpInfo.MenuCategory, Translate.Phrase> CategoryPhraseLookup = new Dictionary<global::TutorialFullScreenHelpInfo.MenuCategory, Translate.Phrase>
	{
		{
			global::TutorialFullScreenHelpInfo.MenuCategory.Movement,
			global::TutorialFullScreenHelpInfo.MovementPhrase
		},
		{
			global::TutorialFullScreenHelpInfo.MenuCategory.Crafting,
			global::TutorialFullScreenHelpInfo.CraftingPhrase
		},
		{
			global::TutorialFullScreenHelpInfo.MenuCategory.Combat,
			global::TutorialFullScreenHelpInfo.CombatPhrase
		},
		{
			global::TutorialFullScreenHelpInfo.MenuCategory.Building,
			global::TutorialFullScreenHelpInfo.BuildingPhrase
		}
	};

	// Token: 0x040023C0 RID: 9152
	public global::TutorialFullScreenHelpInfo.MenuCategory Category;

	// Token: 0x040023C1 RID: 9153
	public int Priority;

	// Token: 0x040023C2 RID: 9154
	public global::TokenisedPhrase TextToDisplay;

	// Token: 0x040023C3 RID: 9155
	public Sprite StaticImage;

	// Token: 0x040023C4 RID: 9156
	public VideoClip VideoClip;

	// Token: 0x02000435 RID: 1077
	public enum MenuCategory
	{
		// Token: 0x040023C6 RID: 9158
		Movement,
		// Token: 0x040023C7 RID: 9159
		Crafting,
		// Token: 0x040023C8 RID: 9160
		Combat,
		// Token: 0x040023C9 RID: 9161
		Building
	}
}
