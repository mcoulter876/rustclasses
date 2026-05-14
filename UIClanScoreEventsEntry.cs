using System;
using Rust.UI;

// Token: 0x0200104D RID: 4173
public class UIClanScoreEventsEntry : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005C34 RID: 23604
	public static readonly Translate.Phrase ClanPlayerKilledEvent = new global::TokenisedPhrase("clan.score_event.clan_player_killed", "{0} killed {1}, member of clan {2}.");

	// Token: 0x04005C35 RID: 23605
	public static readonly Translate.Phrase ClanPlayerDiedEvent = new global::TokenisedPhrase("clan.score_event.clan_player_died", "{0} was killed by {1}, member of clan {2}.");

	// Token: 0x04005C36 RID: 23606
	public static readonly Translate.Phrase KilledUnarmedEvent = new global::TokenisedPhrase("clan.score_event.killed_unarmed", "{0} killed {1} when they were unarmed.");

	// Token: 0x04005C37 RID: 23607
	public static readonly Translate.Phrase DestroyedToolCupboardEvent = new global::TokenisedPhrase("clan.score_event.destroyed_tool_cupboard", "{0} destroyed a Tool Cupboard owned by clan {1}.");

	// Token: 0x04005C38 RID: 23608
	public static readonly Translate.Phrase HackedCrateEvent = new global::TokenisedPhrase("clan.score_event.hacked_crate", "{0} hacked a locked crate.");

	// Token: 0x04005C39 RID: 23609
	public static readonly Translate.Phrase OpenedHackedCrateEvent = new global::TokenisedPhrase("clan.score_event.opened_hacked_crate", "{0} opened a hacked crate.");

	// Token: 0x04005C3A RID: 23610
	public static readonly Translate.Phrase DestroyedBradleyEvent = new global::TokenisedPhrase("clan.score_event.destroyed_bradley", "{0} destroyed Bradley APC.");

	// Token: 0x04005C3B RID: 23611
	public static readonly Translate.Phrase RanExcavatorEvent = new global::TokenisedPhrase("clan.score_event.ran_excavator", "{0} ran the Giant Excavator.");

	// Token: 0x04005C3C RID: 23612
	public static readonly Translate.Phrase ReachedCargoShipEvent = new global::TokenisedPhrase("clan.score_event.boarded_cargo_ship", "{0} has boarded a Cargo Ship.");

	// Token: 0x04005C3D RID: 23613
	public static readonly Translate.Phrase LootedEliteCrateEvent = new global::TokenisedPhrase("clan.score_event.looted_elite_crate", "{0} has looted an Elite Crate.");

	// Token: 0x04005C3E RID: 23614
	public static readonly Translate.Phrase UnknownEvent = new global::TokenisedPhrase("clan.score_event.unknown", "{0} did something (event type = {1}).");

	// Token: 0x04005C3F RID: 23615
	public RustText Event;

	// Token: 0x04005C40 RID: 23616
	public RustText Score;

	// Token: 0x04005C41 RID: 23617
	public RustText Multiplier;

	// Token: 0x04005C42 RID: 23618
	public RustText Time;
}
