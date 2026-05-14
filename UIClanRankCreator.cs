using System;
using Rust.UI;

// Token: 0x02001048 RID: 4168
public class UIClanRankCreator : global::BaseMonoBehaviour
{
	// Token: 0x04005BED RID: 23533
	public static readonly Translate.Phrase CreateRankFailure = new global::TokenisedPhrase("clan.create_rank.fail", "Failed to create the new rank.");

	// Token: 0x04005BEE RID: 23534
	public static readonly Translate.Phrase CreateRankDuplicate = new global::TokenisedPhrase("clan.create_rank.duplicate", "There is already a rank in your clan with that name.");

	// Token: 0x04005BEF RID: 23535
	public static readonly Translate.Phrase CreateRankNameInvalid = new global::TokenisedPhrase("clan.create_rank.name_invalid", "The clan rank name you typed in is not valid.");

	// Token: 0x04005BF0 RID: 23536
	public global::UIClans UiClans;

	// Token: 0x04005BF1 RID: 23537
	public RustInput RankName;

	// Token: 0x04005BF2 RID: 23538
	public RustButton Submit;
}
