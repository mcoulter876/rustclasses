using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001177 RID: 4471
public class LookAtWeaponRack : MonoBehaviour
{
	// Token: 0x040063F8 RID: 25592
	public CanvasGroup weaponInfoGroup;

	// Token: 0x040063F9 RID: 25593
	public CanvasGroup rotationGroup;

	// Token: 0x040063FA RID: 25594
	public Text TextWeapon;

	// Token: 0x040063FB RID: 25595
	public Image IconWeapon;

	// Token: 0x040063FC RID: 25596
	public Image IconAmmo;

	// Token: 0x040063FD RID: 25597
	public RawImage IconHorizontal;

	// Token: 0x040063FE RID: 25598
	public RawImage IconVertical;

	// Token: 0x040063FF RID: 25599
	public global::InfoBar AmmoBar;

	// Token: 0x04006400 RID: 25600
	public global::InfoBar ConditionBar;

	// Token: 0x04006401 RID: 25601
	public Color ValidRotationColor;

	// Token: 0x04006402 RID: 25602
	public Color InvalidRotationColor;
}
