using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BC1 RID: 3009
public class WearableNotifyConditionalClothing : global::WearableNotify
{
	// Token: 0x04004748 RID: 18248
	public List<GameObject> MinClothing = new List<GameObject>();

	// Token: 0x04004749 RID: 18249
	public List<GameObject> MaxClothing = new List<GameObject>();

	// Token: 0x0400474A RID: 18250
	[Tooltip("Check succeeds if another clothing part can be found in this direction relative to the wearable with a matching occupation slot.\n\nExample: This will succeed if value is set to Under, wearable.occupationOver contains Face, and another clothing part occupationUnder also contains Face.")]
	public global::WearableNotifyConditionalClothing.CheckClothingOption checkForClothing;

	// Token: 0x0400474B RID: 18251
	[Tooltip("Check succeeds only if there is a slot match under/over the wearable with specifically any of these slots.")]
	public global::Wearable.OccupationSlots occupationSlot = (global::Wearable.OccupationSlots)(-1);

	// Token: 0x02000BC2 RID: 3010
	public enum CheckClothingOption
	{
		// Token: 0x0400474D RID: 18253
		under,
		// Token: 0x0400474E RID: 18254
		over
	}
}
