using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000973 RID: 2419
public class AttackHeliUIDialog : global::UIDialog
{
	// Token: 0x04003CD3 RID: 15571
	[Header("Attack Helicopter")]
	[SerializeField]
	private Material compassStripMat;

	// Token: 0x04003CD4 RID: 15572
	[SerializeField]
	private Canvas mainCanvas;

	// Token: 0x04003CD5 RID: 15573
	[SerializeField]
	private CanvasGroup gunCrosshair;

	// Token: 0x04003CD6 RID: 15574
	[SerializeField]
	private CanvasGroup gunNoAmmoCrosshair;

	// Token: 0x04003CD7 RID: 15575
	[SerializeField]
	private CanvasGroup gunCrosshairGhost;

	// Token: 0x04003CD8 RID: 15576
	[SerializeField]
	private RectTransform gunCrosshairGhostRect;

	// Token: 0x04003CD9 RID: 15577
	[SerializeField]
	private Canvas rocketCrosshairDefaultCanvas;

	// Token: 0x04003CDA RID: 15578
	[SerializeField]
	private RectTransform rocketCrosshairDefaultRect;

	// Token: 0x04003CDB RID: 15579
	[SerializeField]
	private Canvas rocketCrosshairHVCanvas;

	// Token: 0x04003CDC RID: 15580
	[SerializeField]
	private RectTransform rocketCrosshairHVRect;

	// Token: 0x04003CDD RID: 15581
	[SerializeField]
	private Canvas rocketCrosshairIncenCanvas;

	// Token: 0x04003CDE RID: 15582
	[SerializeField]
	private RectTransform rocketCrosshairIncenRect;

	// Token: 0x04003CDF RID: 15583
	[SerializeField]
	private global::GameObjectRef rocketHVItem;

	// Token: 0x04003CE0 RID: 15584
	[SerializeField]
	private global::GameObjectRef rocketIncenItem;

	// Token: 0x04003CE1 RID: 15585
	[SerializeField]
	private CanvasGroup crosshairHitMarkerGroup;

	// Token: 0x04003CE2 RID: 15586
	[SerializeField]
	private RectTransform zoomIndicator;

	// Token: 0x04003CE3 RID: 15587
	[SerializeField]
	private RectTransform positionBox;

	// Token: 0x04003CE4 RID: 15588
	[SerializeField]
	private RustText ammoTextGunMag;

	// Token: 0x04003CE5 RID: 15589
	[SerializeField]
	private RustText ammoTextGunRest;

	// Token: 0x04003CE6 RID: 15590
	[SerializeField]
	private RustText ammoTextRocketMag;

	// Token: 0x04003CE7 RID: 15591
	[SerializeField]
	private RustText ammoTextRocketRest;

	// Token: 0x04003CE8 RID: 15592
	[SerializeField]
	private RustText rangeText;

	// Token: 0x04003CE9 RID: 15593
	[SerializeField]
	private float zoomIndicatorMinY;

	// Token: 0x04003CEA RID: 15594
	[SerializeField]
	private float zoomIndicatorMaxY;

	// Token: 0x04003CEB RID: 15595
	[SerializeField]
	private float positionBoxXMult;

	// Token: 0x04003CEC RID: 15596
	[SerializeField]
	private float positionBoxYMult;

	// Token: 0x04003CED RID: 15597
	[SerializeField]
	private Animator damageWarning;
}
