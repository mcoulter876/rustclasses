using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200123A RID: 4666
public class VitalNoteOxygen : MonoBehaviour, IClientComponent, global::IVitalNotice
{
	// Token: 0x04006784 RID: 26500
	[SerializeField]
	private float refreshTime = 1f;

	// Token: 0x04006785 RID: 26501
	[SerializeField]
	private TextMeshProUGUI valueText;

	// Token: 0x04006786 RID: 26502
	[SerializeField]
	private Animator animator;

	// Token: 0x04006787 RID: 26503
	[SerializeField]
	private Image airIcon;

	// Token: 0x04006788 RID: 26504
	[SerializeField]
	private RectTransform airIconTr;

	// Token: 0x04006789 RID: 26505
	[SerializeField]
	private Image backgroundImage;

	// Token: 0x0400678A RID: 26506
	[SerializeField]
	private Color baseColour;

	// Token: 0x0400678B RID: 26507
	[SerializeField]
	private Color badColour;

	// Token: 0x0400678C RID: 26508
	[SerializeField]
	private Image iconImage;

	// Token: 0x0400678D RID: 26509
	[SerializeField]
	private Color iconBaseColour;

	// Token: 0x0400678E RID: 26510
	[SerializeField]
	private Color iconBadColour;

	// Token: 0x0400678F RID: 26511
	protected bool show = true;
}
