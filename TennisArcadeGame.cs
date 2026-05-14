using System;
using UnityEngine;

// Token: 0x020003C6 RID: 966
public class TennisArcadeGame : global::BaseArcadeGame
{
	// Token: 0x0400216B RID: 8555
	public global::ArcadeEntity paddle1;

	// Token: 0x0400216C RID: 8556
	public global::ArcadeEntity paddle2;

	// Token: 0x0400216D RID: 8557
	public global::ArcadeEntity ball;

	// Token: 0x0400216E RID: 8558
	public Transform paddle1Origin;

	// Token: 0x0400216F RID: 8559
	public Transform paddle2Origin;

	// Token: 0x04002170 RID: 8560
	public Transform paddle1Goal;

	// Token: 0x04002171 RID: 8561
	public Transform paddle2Goal;

	// Token: 0x04002172 RID: 8562
	public Transform ballSpawn;

	// Token: 0x04002173 RID: 8563
	public float maxScore = 5f;

	// Token: 0x04002174 RID: 8564
	public global::ArcadeEntity[] paddle1ScoreNodes;

	// Token: 0x04002175 RID: 8565
	public global::ArcadeEntity[] paddle2ScoreNodes;

	// Token: 0x04002176 RID: 8566
	public int paddle1Score;

	// Token: 0x04002177 RID: 8567
	public int paddle2Score;

	// Token: 0x04002178 RID: 8568
	public float sensitivity = 1f;

	// Token: 0x04002179 RID: 8569
	public global::ArcadeEntity logo;

	// Token: 0x0400217A RID: 8570
	public bool OnMainMenu;

	// Token: 0x0400217B RID: 8571
	public bool GameActive;
}
