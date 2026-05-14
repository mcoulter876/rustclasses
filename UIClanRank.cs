using System;
using Rust.UI;
using UnityEngine.UI;

// Token: 0x02001046 RID: 4166
public class UIClanRank : global::BaseMonoBehaviour
{
	// Token: 0x04005BE1 RID: 23521
	public static readonly Translate.Phrase MoveUpFailure = new global::TokenisedPhrase("clan.move_rank_up.fail", "Failed to move the rank up.");

	// Token: 0x04005BE2 RID: 23522
	public static readonly Translate.Phrase MoveDownFailure = new global::TokenisedPhrase("clan.move_rank_down.fail", "Failed to move the rank down.");

	// Token: 0x04005BE3 RID: 23523
	public static readonly Translate.Phrase DeleteRankFailure = new global::TokenisedPhrase("clan.delete_rank.fail", "Failed to delete the rank.");

	// Token: 0x04005BE4 RID: 23524
	public static readonly Translate.Phrase DeleteRankNotEmpty = new Translate.Phrase("clan.delete_rank.not_empty", "Some clan members are still be assigned this rank. You will need to assign them to a different rank before you can delete this one.");

	// Token: 0x04005BE5 RID: 23525
	private static readonly Memoized<string, int> IndexToString = new Memoized<string, int>((int i) => (i + 1).ToString("G"));

	// Token: 0x04005BE6 RID: 23526
	public Image Highlight;

	// Token: 0x04005BE7 RID: 23527
	public RustText IndexLabel;

	// Token: 0x04005BE8 RID: 23528
	public RustText Name;

	// Token: 0x04005BE9 RID: 23529
	public RustButton MoveUpButton;

	// Token: 0x04005BEA RID: 23530
	public RustButton MoveDownButton;

	// Token: 0x04005BEB RID: 23531
	public RustButton DeleteButton;
}
