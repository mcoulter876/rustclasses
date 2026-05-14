using System;
using UnityEngine;

// Token: 0x0200113E RID: 4414
public class ProjectileWeaponInformationPanel : global::ItemInformationPanel
{
	// Token: 0x06006C11 RID: 27665 RVA: 0x0026E250 File Offset: 0x0026C450
	public void SetBypassModToggles(bool toggle)
	{
	}

	// Token: 0x04006275 RID: 25205
	public global::ItemModifiableStatValue damageDisplay;

	// Token: 0x04006276 RID: 25206
	public global::ItemModifiableStatValue recoilDisplay;

	// Token: 0x04006277 RID: 25207
	public global::ItemModifiableStatValue rofDisplay;

	// Token: 0x04006278 RID: 25208
	public global::ItemModifiableStatValue accuracyDisplay;

	// Token: 0x04006279 RID: 25209
	public global::ItemModifiableStatValue rangeDisplay;

	// Token: 0x0400627A RID: 25210
	public global::ItemStatValue minigunMoveDisplay;

	// Token: 0x0400627B RID: 25211
	public GameObject shieldCompatible;

	// Token: 0x0400627C RID: 25212
	public GameObject bypassModTogglesButtonParent;

	// Token: 0x0400627D RID: 25213
	public global::ItemIcon[] attachmentIcons;
}
