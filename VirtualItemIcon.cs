using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200115A RID: 4442
public class VirtualItemIcon : MonoBehaviour
{
	// Token: 0x04006332 RID: 25394
	public global::ItemDefinition itemDef;

	// Token: 0x04006333 RID: 25395
	public int itemAmount;

	// Token: 0x04006334 RID: 25396
	public bool asBlueprint;

	// Token: 0x04006335 RID: 25397
	public Image iconImage;

	// Token: 0x04006336 RID: 25398
	public Image bpUnderlay;

	// Token: 0x04006337 RID: 25399
	public Text amountText;

	// Token: 0x04006338 RID: 25400
	public Text hoverText;

	// Token: 0x04006339 RID: 25401
	public CanvasGroup iconContents;

	// Token: 0x0400633A RID: 25402
	public global::Tooltip ToolTip;

	// Token: 0x0400633B RID: 25403
	public CanvasGroup conditionObject;

	// Token: 0x0400633C RID: 25404
	public Image conditionFill;

	// Token: 0x0400633D RID: 25405
	public Image maxConditionFill;

	// Token: 0x0400633E RID: 25406
	public Image cornerIcon;

	// Token: 0x0400633F RID: 25407
	[Header("Slots")]
	public GameObject slots;

	// Token: 0x04006340 RID: 25408
	public Image[] slotImages;

	// Token: 0x04006341 RID: 25409
	public static Translate.Phrase attachmentsPhrase = new Translate.Phrase("vendor_attachments", "Attachments");

	// Token: 0x04006342 RID: 25410
	public static Translate.Phrase ammoPhrase = new Translate.Phrase("vendor_ammo", "Ammo");
}
