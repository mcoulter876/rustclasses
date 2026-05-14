using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001238 RID: 4664
public class VitalNote : MonoBehaviour, IClientComponent, global::IVitalNotice
{
	// Token: 0x04006771 RID: 26481
	public global::VitalNote.Vital VitalType;

	// Token: 0x04006772 RID: 26482
	public global::FloatConditions showIf;

	// Token: 0x04006773 RID: 26483
	public TextMeshProUGUI titleText;

	// Token: 0x04006774 RID: 26484
	public TextMeshProUGUI valueText;

	// Token: 0x04006775 RID: 26485
	public Image backgroundImage;

	// Token: 0x04006776 RID: 26486
	public Image iconImage;

	// Token: 0x02001239 RID: 4665
	public enum Vital
	{
		// Token: 0x04006778 RID: 26488
		Comfort,
		// Token: 0x04006779 RID: 26489
		Radiation,
		// Token: 0x0400677A RID: 26490
		Poison,
		// Token: 0x0400677B RID: 26491
		Cold,
		// Token: 0x0400677C RID: 26492
		Bleeding,
		// Token: 0x0400677D RID: 26493
		Hot,
		// Token: 0x0400677E RID: 26494
		Oxygen,
		// Token: 0x0400677F RID: 26495
		Wet,
		// Token: 0x04006780 RID: 26496
		Hygiene,
		// Token: 0x04006781 RID: 26497
		Starving,
		// Token: 0x04006782 RID: 26498
		Dehydration,
		// Token: 0x04006783 RID: 26499
		Custom
	}
}
