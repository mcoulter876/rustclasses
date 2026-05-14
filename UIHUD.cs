using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020010EA RID: 4330
public class UIHUD : SingletonComponent<global::UIHUD>, global::IUIScreen
{
	// Token: 0x04006083 RID: 24707
	public global::UIChat chatPanel;

	// Token: 0x04006084 RID: 24708
	public global::HudElement Hunger;

	// Token: 0x04006085 RID: 24709
	public global::HudElement Thirst;

	// Token: 0x04006086 RID: 24710
	public global::HudElement Health;

	// Token: 0x04006087 RID: 24711
	public global::HudElement PendingHealth;

	// Token: 0x04006088 RID: 24712
	public global::HudElement VehicleHealth;

	// Token: 0x04006089 RID: 24713
	public global::HudElement AnimalStamina;

	// Token: 0x0400608A RID: 24714
	public global::HudElement AnimalStaminaMax;

	// Token: 0x0400608B RID: 24715
	public global::HudElement ShieldHealth;

	// Token: 0x0400608C RID: 24716
	public RectTransform vitalsRect;

	// Token: 0x0400608D RID: 24717
	public RectTransform noticesRect;

	// Token: 0x0400608E RID: 24718
	public CanvasGroup healthCanvasGroup;

	// Token: 0x0400608F RID: 24719
	public global::UICompass CompassWidget;

	// Token: 0x04006090 RID: 24720
	public GameObject KeyboardCaptureMode;

	// Token: 0x04006091 RID: 24721
	public RustIcon VehicleHealthIcon;
}
