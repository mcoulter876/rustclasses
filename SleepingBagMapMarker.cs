using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010D2 RID: 4306
public class SleepingBagMapMarker : MonoBehaviour
{
	// Token: 0x04005FE1 RID: 24545
	public Image MapIcon;

	// Token: 0x04005FE2 RID: 24546
	public Image SleepingBagIcon;

	// Token: 0x04005FE3 RID: 24547
	public Sprite SleepingBagSprite;

	// Token: 0x04005FE4 RID: 24548
	public Sprite BedSprite;

	// Token: 0x04005FE5 RID: 24549
	public Sprite BeachTowelSprite;

	// Token: 0x04005FE6 RID: 24550
	public Sprite CamperSprite;

	// Token: 0x04005FE7 RID: 24551
	public global::Tooltip MarkerTooltip;

	// Token: 0x04005FE8 RID: 24552
	public GameObject LockRoot;

	// Token: 0x04005FE9 RID: 24553
	public TextMeshProUGUI LockTime;

	// Token: 0x04005FEA RID: 24554
	public GameObject OccupiedRoot;

	// Token: 0x04005FEB RID: 24555
	public Image CircleRim;

	// Token: 0x04005FEC RID: 24556
	public Image CircleFill;

	// Token: 0x04005FED RID: 24557
	public RustButton DeleteButton;

	// Token: 0x04005FEE RID: 24558
	public Image ConfirmSlider;

	// Token: 0x04005FEF RID: 24559
	public GameObject CorpseRoot;

	// Token: 0x04005FF0 RID: 24560
	public Image CorpseImage;
}
