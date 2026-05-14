using System;
using UnityEngine;

// Token: 0x02000C40 RID: 3136
public class ItemModFishable : global::ItemMod
{
	// Token: 0x040049CB RID: 18891
	public bool CanBeFished = true;

	// Token: 0x040049CC RID: 18892
	[Header("Catching Behaviour")]
	public float StrainModifier = 1f;

	// Token: 0x040049CD RID: 18893
	public float MoveMultiplier = 1f;

	// Token: 0x040049CE RID: 18894
	public float ReelInSpeedMultiplier = 1f;

	// Token: 0x040049CF RID: 18895
	public float CatchWaitTimeMultiplier = 1f;

	// Token: 0x040049D0 RID: 18896
	[Header("Catch Criteria")]
	public float MinimumBaitLevel;

	// Token: 0x040049D1 RID: 18897
	public float MaximumBaitLevel;

	// Token: 0x040049D2 RID: 18898
	public float MinimumWaterDepth;

	// Token: 0x040049D3 RID: 18899
	public float MaximumWaterDepth;

	// Token: 0x040049D4 RID: 18900
	[InspectorFlags]
	public global::WaterBody.FishingTag RequiredTag;

	// Token: 0x040049D5 RID: 18901
	[Range(0f, 1f)]
	public float Chance;

	// Token: 0x040049D6 RID: 18902
	public string SteamStatName;

	// Token: 0x040049D7 RID: 18903
	[Header("Mounting")]
	public bool CanBeMounted;

	// Token: 0x040049D8 RID: 18904
	public int FishMountIndex;
}
