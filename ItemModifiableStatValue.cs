using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001114 RID: 4372
public class ItemModifiableStatValue : MonoBehaviour
{
	// Token: 0x040061A6 RID: 24998
	public Text text;

	// Token: 0x040061A7 RID: 24999
	public Slider slider;

	// Token: 0x040061A8 RID: 25000
	public Slider positiveModificationSlider;

	// Token: 0x040061A9 RID: 25001
	public Slider negativeModificationSlider;

	// Token: 0x040061AA RID: 25002
	public global::Tooltip modificationNumbersTooltip;

	// Token: 0x040061AB RID: 25003
	public bool smallerIsBetter;

	// Token: 0x040061AC RID: 25004
	public bool asPercentage;
}
