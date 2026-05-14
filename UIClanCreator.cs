using System;
using Rust.UI;

// Token: 0x02001039 RID: 4153
public class UIClanCreator : global::BaseMonoBehaviour
{
	// Token: 0x04005B87 RID: 23431
	public static readonly Translate.Phrase CreateNameBlank = new global::TokenisedPhrase("clan.create.name_blank", "You need to type in a name for your clan.");

	// Token: 0x04005B88 RID: 23432
	public static readonly Translate.Phrase CreateNameInvalid = new global::TokenisedPhrase("clan.create.name_invalid", "The clan name you typed in is not valid.");

	// Token: 0x04005B89 RID: 23433
	public static readonly Translate.Phrase CreateAlreadyInClan = new global::TokenisedPhrase("clan.create.already_in_clan", "You are already in a clan. You will need to leave your clan if you want to make a new one.");

	// Token: 0x04005B8A RID: 23434
	public static readonly Translate.Phrase CreateDuplicateName = new global::TokenisedPhrase("clan.create.duplicate_name", "There is already a clan using the name you typed in. Please try a different name.");

	// Token: 0x04005B8B RID: 23435
	public static readonly Translate.Phrase CreateFailure = new global::TokenisedPhrase("clan.create.fail", "Failed to create a new clan.");

	// Token: 0x04005B8C RID: 23436
	public global::UIClans UiClans;

	// Token: 0x04005B8D RID: 23437
	public RustInput ClanName;
}
