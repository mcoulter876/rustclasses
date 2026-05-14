using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001236 RID: 4662
public class VitalInfo : MonoBehaviour, IClientComponent, global::IVitalNotice
{
	// Token: 0x04006758 RID: 26456
	public global::HudElement Element;

	// Token: 0x04006759 RID: 26457
	public Image InfoImage;

	// Token: 0x0400675A RID: 26458
	public global::VitalInfo.Vital VitalType;

	// Token: 0x0400675B RID: 26459
	public RustText text;

	// Token: 0x0400675C RID: 26460
	public static readonly Translate.Phrase BoostActive = new Translate.Phrase("tea.boostactive", "{0} Boost active");

	// Token: 0x0400675D RID: 26461
	public static readonly Translate.Phrase BoostsActive = new Translate.Phrase("tea.boostactive.plural", "{0} Boosts active");

	// Token: 0x0400675E RID: 26462
	public static readonly Translate.Phrase DartEffectActive = new Translate.Phrase("dart.effectactive", "{0} dart effect");

	// Token: 0x0400675F RID: 26463
	public static readonly Translate.Phrase DartEffectsActive = new Translate.Phrase("dart.effectactive.plural", "{0} dart effects");

	// Token: 0x04006760 RID: 26464
	public static readonly Translate.Phrase NegativeEffectActive = new Translate.Phrase("negative.active", "{0} negative effect");

	// Token: 0x04006761 RID: 26465
	public static readonly Translate.Phrase NegativeEffectsActive = new Translate.Phrase("negative.active.plural", "{0} negative effects");

	// Token: 0x02001237 RID: 4663
	public enum Vital
	{
		// Token: 0x04006763 RID: 26467
		BuildingBlocked,
		// Token: 0x04006764 RID: 26468
		CanBuild,
		// Token: 0x04006765 RID: 26469
		Crafting,
		// Token: 0x04006766 RID: 26470
		CraftLevel1,
		// Token: 0x04006767 RID: 26471
		CraftLevel2,
		// Token: 0x04006768 RID: 26472
		CraftLevel3,
		// Token: 0x04006769 RID: 26473
		DecayProtected,
		// Token: 0x0400676A RID: 26474
		Decaying,
		// Token: 0x0400676B RID: 26475
		SafeZone,
		// Token: 0x0400676C RID: 26476
		Buffed,
		// Token: 0x0400676D RID: 26477
		Pet,
		// Token: 0x0400676E RID: 26478
		ModifyClan,
		// Token: 0x0400676F RID: 26479
		DartEffects,
		// Token: 0x04006770 RID: 26480
		NegativeEffects
	}
}
