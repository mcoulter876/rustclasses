using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x02001080 RID: 4224
public class TexasHoldEmUI : MonoBehaviour
{
	// Token: 0x04005D8F RID: 23951
	[SerializeField]
	private Image[] holeCardImages;

	// Token: 0x04005D90 RID: 23952
	[SerializeField]
	private Image[] holeCardBackings;

	// Token: 0x04005D91 RID: 23953
	[FormerlySerializedAs("flopCardImages")]
	[SerializeField]
	private Image[] communityCardImages;

	// Token: 0x04005D92 RID: 23954
	[SerializeField]
	private Image[] communityCardBackings;

	// Token: 0x04005D93 RID: 23955
	[SerializeField]
	private RustText potText;

	// Token: 0x04005D94 RID: 23956
	[SerializeField]
	private global::CardGamePlayerWidget[] playerWidgets;

	// Token: 0x04005D95 RID: 23957
	[SerializeField]
	private Translate.Phrase phraseWinningHand;

	// Token: 0x04005D96 RID: 23958
	[SerializeField]
	private Translate.Phrase foldPhrase;

	// Token: 0x04005D97 RID: 23959
	[SerializeField]
	private Translate.Phrase raisePhrase;

	// Token: 0x04005D98 RID: 23960
	[SerializeField]
	private Translate.Phrase checkPhrase;

	// Token: 0x04005D99 RID: 23961
	[SerializeField]
	private Translate.Phrase callPhrase;

	// Token: 0x04005D9A RID: 23962
	[SerializeField]
	private Translate.Phrase phraseRoyalFlush;

	// Token: 0x04005D9B RID: 23963
	[SerializeField]
	private Translate.Phrase phraseStraightFlush;

	// Token: 0x04005D9C RID: 23964
	[SerializeField]
	private Translate.Phrase phraseFourOfAKind;

	// Token: 0x04005D9D RID: 23965
	[SerializeField]
	private Translate.Phrase phraseFullHouse;

	// Token: 0x04005D9E RID: 23966
	[SerializeField]
	private Translate.Phrase phraseFlush;

	// Token: 0x04005D9F RID: 23967
	[SerializeField]
	private Translate.Phrase phraseStraight;

	// Token: 0x04005DA0 RID: 23968
	[SerializeField]
	private Translate.Phrase phraseThreeOfAKind;

	// Token: 0x04005DA1 RID: 23969
	[SerializeField]
	private Translate.Phrase phraseTwoPair;

	// Token: 0x04005DA2 RID: 23970
	[SerializeField]
	private Translate.Phrase phrasePair;

	// Token: 0x04005DA3 RID: 23971
	[SerializeField]
	private Translate.Phrase phraseHighCard;

	// Token: 0x04005DA4 RID: 23972
	[SerializeField]
	private Translate.Phrase phraseRaiseAmount;

	// Token: 0x04005DA5 RID: 23973
	[SerializeField]
	private Sprite dealerChip;

	// Token: 0x04005DA6 RID: 23974
	[SerializeField]
	private Sprite smallBlindChip;

	// Token: 0x04005DA7 RID: 23975
	[SerializeField]
	private Sprite bigBlindChip;

	// Token: 0x04005DA8 RID: 23976
	[SerializeField]
	private Sprite noIcon;
}
