using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020007E4 RID: 2020
public class BuildingPrivilegeRetroScreen : FacepunchBehaviour, global::INotifyLOD, IClientComponent
{
	// Token: 0x0400342D RID: 13357
	[SerializeField]
	private CanvasGroup screenCanvas;

	// Token: 0x0400342E RID: 13358
	[Header("PROTECTED TIME")]
	[Space]
	public RustText protectedTimeText;

	// Token: 0x0400342F RID: 13359
	public int decayWarningThreshold = 130;

	// Token: 0x04003430 RID: 13360
	public GameObject decayWarningGroup;

	// Token: 0x04003431 RID: 13361
	public GameObject decayingGroup;

	// Token: 0x04003432 RID: 13362
	[Header("UPKEEP")]
	[Space]
	public global::VirtualItemIcon[] costIcons;

	// Token: 0x04003433 RID: 13363
	public RustText[] paginationTexts;

	// Token: 0x04003434 RID: 13364
	[Space]
	[Header("BLOCKS")]
	public GameObject[] blocksType;

	// Token: 0x04003435 RID: 13365
	public RustText blockCountText;

	// Token: 0x04003436 RID: 13366
	public RustText doorCountText;

	// Token: 0x04003437 RID: 13367
	[Space]
	public Renderer screenRenderer;

	// Token: 0x04003438 RID: 13368
	[ColorUsage(true, true)]
	public Color fromScreenEmissionColor;

	// Token: 0x04003439 RID: 13369
	[ColorUsage(true, true)]
	public Color screenEmissionColor;

	// Token: 0x0400343A RID: 13370
	public AnimationCurve tweenCurve;

	// Token: 0x0400343B RID: 13371
	public float animDuration = 0.7f;

	// Token: 0x0400343C RID: 13372
	public Animation screensAnim;

	// Token: 0x0400343D RID: 13373
	public global::BuildingPrivilegeRetroScreen.Screen[] screens;

	// Token: 0x020007E5 RID: 2021
	[Serializable]
	public struct Screen
	{
		// Token: 0x060047B7 RID: 18359 RVA: 0x001A7A64 File Offset: 0x001A5C64
		public void TurnOnOff(bool on)
		{
			this.onGroup.gameObject.SetActive(on);
			this.onGroup.alpha = (float)(on ? 1 : 0);
			this.offGroup.gameObject.SetActive(!on);
			this.offGroup.alpha = (float)(on ? 0 : 1);
		}

		// Token: 0x0400343E RID: 13374
		public CanvasGroup group;

		// Token: 0x0400343F RID: 13375
		public CanvasGroup onGroup;

		// Token: 0x04003440 RID: 13376
		public CanvasGroup offGroup;
	}
}
