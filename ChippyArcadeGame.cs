using System;
using UnityEngine;

// Token: 0x020003BC RID: 956
public class ChippyArcadeGame : global::BaseArcadeGame
{
	// Token: 0x0400213A RID: 8506
	public global::ChippyMainCharacter mainChar;

	// Token: 0x0400213B RID: 8507
	public global::SpriteArcadeEntity mainCharAim;

	// Token: 0x0400213C RID: 8508
	public global::ChippyBoss currentBoss;

	// Token: 0x0400213D RID: 8509
	public global::ChippyBoss[] bossPrefabs;

	// Token: 0x0400213E RID: 8510
	public global::SpriteArcadeEntity mainMenuLogo;

	// Token: 0x0400213F RID: 8511
	public Transform respawnPoint;

	// Token: 0x04002140 RID: 8512
	public Vector2 mouseAim = new Vector2(0f, 1f);

	// Token: 0x04002141 RID: 8513
	public global::TextArcadeEntity levelIndicator;

	// Token: 0x04002142 RID: 8514
	public global::TextArcadeEntity gameOverIndicator;

	// Token: 0x04002143 RID: 8515
	public global::TextArcadeEntity playGameButton;

	// Token: 0x04002144 RID: 8516
	public global::TextArcadeEntity highScoresButton;

	// Token: 0x04002145 RID: 8517
	public bool OnMainMenu;

	// Token: 0x04002146 RID: 8518
	public bool GameActive;

	// Token: 0x04002147 RID: 8519
	public int level;

	// Token: 0x04002148 RID: 8520
	public global::TextArcadeEntity[] scoreDisplays;

	// Token: 0x04002149 RID: 8521
	public global::MenuButtonArcadeEntity[] mainMenuButtons;

	// Token: 0x0400214A RID: 8522
	public int selectedButtonIndex;

	// Token: 0x0400214B RID: 8523
	public bool OnHighScores;
}
