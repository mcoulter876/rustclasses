using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003B9 RID: 953
public class BaseArcadeGame : global::BaseMonoBehaviour
{
	// Token: 0x060035E6 RID: 13798 RVA: 0x00155964 File Offset: 0x00153B64
	public global::BasePlayer GetHostPlayer()
	{
		if (this.ownerMachine)
		{
			return this.ownerMachine.GetDriver();
		}
		return null;
	}

	// Token: 0x0400211D RID: 8477
	public static List<global::BaseArcadeGame> globalActiveGames = new List<global::BaseArcadeGame>();

	// Token: 0x0400211E RID: 8478
	public Camera cameraToRender;

	// Token: 0x0400211F RID: 8479
	public RenderTexture renderTexture;

	// Token: 0x04002120 RID: 8480
	public Texture2D distantTexture;

	// Token: 0x04002121 RID: 8481
	public Transform center;

	// Token: 0x04002122 RID: 8482
	public int frameRate = 30;

	// Token: 0x04002123 RID: 8483
	public Dictionary<uint, global::ArcadeEntity> activeArcadeEntities = new Dictionary<uint, global::ArcadeEntity>();

	// Token: 0x04002124 RID: 8484
	public Sprite[] spriteManifest;

	// Token: 0x04002125 RID: 8485
	public global::ArcadeEntity[] entityManifest;

	// Token: 0x04002126 RID: 8486
	public bool clientside;

	// Token: 0x04002127 RID: 8487
	public bool clientsideInput = true;

	// Token: 0x04002128 RID: 8488
	public const int spriteIndexInvisible = 1555;

	// Token: 0x04002129 RID: 8489
	public GameObject arcadeEntityPrefab;

	// Token: 0x0400212A RID: 8490
	public global::BaseArcadeMachine ownerMachine;

	// Token: 0x0400212B RID: 8491
	public static int gameOffsetIndex = 0;

	// Token: 0x0400212C RID: 8492
	private bool isAuthorative;

	// Token: 0x0400212D RID: 8493
	public Canvas canvas;
}
