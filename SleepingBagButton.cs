using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011E7 RID: 4583
public class SleepingBagButton : MonoBehaviour
{
	// Token: 0x04006630 RID: 26160
	public GameObject TimeLockRoot;

	// Token: 0x04006631 RID: 26161
	public GameObject LockRoot;

	// Token: 0x04006632 RID: 26162
	public GameObject UnavailableRoot;

	// Token: 0x04006633 RID: 26163
	public global::Tooltip unavailableTooltip;

	// Token: 0x04006634 RID: 26164
	public Translate.Phrase occupied;

	// Token: 0x04006635 RID: 26165
	public Translate.Phrase underwater;

	// Token: 0x04006636 RID: 26166
	public Translate.Phrase noRespawnZone;

	// Token: 0x04006637 RID: 26167
	public Button ClickButton;

	// Token: 0x04006638 RID: 26168
	public TextMeshProUGUI BagName;

	// Token: 0x04006639 RID: 26169
	public TextMeshProUGUI ZoneName;

	// Token: 0x0400663A RID: 26170
	public TextMeshProUGUI LockTime;

	// Token: 0x0400663B RID: 26171
	public Image Icon;

	// Token: 0x0400663C RID: 26172
	public Sprite SleepingBagSprite;

	// Token: 0x0400663D RID: 26173
	public Sprite BedSprite;

	// Token: 0x0400663E RID: 26174
	public Sprite BeachTowelSprite;

	// Token: 0x0400663F RID: 26175
	public Sprite CamperSprite;

	// Token: 0x04006640 RID: 26176
	public Image CircleRim;

	// Token: 0x04006641 RID: 26177
	public Image CircleFill;

	// Token: 0x04006642 RID: 26178
	public Image Background;

	// Token: 0x04006643 RID: 26179
	public RustButton DeleteButton;

	// Token: 0x04006644 RID: 26180
	public Image ConfirmSlider;

	// Token: 0x04006645 RID: 26181
	public static Translate.Phrase toastHoldToUnclaimBag = new Translate.Phrase("hold_unclaim_bag", "Hold down the delete button to unclaim a sleeping bag");

	// Token: 0x04006646 RID: 26182
	public GameObject CorpseRoot;

	// Token: 0x04006647 RID: 26183
	public Image CorpseBackground;
}
