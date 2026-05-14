using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001076 RID: 4214
public class BlackjackSmallScreenUI : FacepunchBehaviour
{
	// Token: 0x04005D0A RID: 23818
	[SerializeField]
	private CanvasGroup notInGameDisplay;

	// Token: 0x04005D0B RID: 23819
	[SerializeField]
	private CanvasGroup inGameDisplay;

	// Token: 0x04005D0C RID: 23820
	[SerializeField]
	private RustText cardCountText;

	// Token: 0x04005D0D RID: 23821
	[SerializeField]
	private RustText betText;

	// Token: 0x04005D0E RID: 23822
	[SerializeField]
	private RustText splitBetText;

	// Token: 0x04005D0F RID: 23823
	[SerializeField]
	private RustText insuranceText;

	// Token: 0x04005D10 RID: 23824
	[SerializeField]
	private RustText bankText;

	// Token: 0x04005D11 RID: 23825
	[SerializeField]
	private RustText splitText;

	// Token: 0x04005D12 RID: 23826
	[SerializeField]
	private CanvasGroup infoTextCanvas;

	// Token: 0x04005D13 RID: 23827
	[SerializeField]
	private RustText inGameText;

	// Token: 0x04005D14 RID: 23828
	[SerializeField]
	private RustText notInGameText;

	// Token: 0x04005D15 RID: 23829
	[SerializeField]
	private HorizontalLayoutGroup cardsLayout;

	// Token: 0x04005D16 RID: 23830
	[SerializeField]
	private global::BlackjackScreenCardUI[] cards;

	// Token: 0x04005D17 RID: 23831
	[SerializeField]
	private global::BlackjackScreenInputUI[] inputs;

	// Token: 0x04005D18 RID: 23832
	[SerializeField]
	private Translate.Phrase phraseBust;

	// Token: 0x04005D19 RID: 23833
	[SerializeField]
	private Translate.Phrase phraseBet;

	// Token: 0x04005D1A RID: 23834
	[SerializeField]
	private Translate.Phrase phrasePlaceYourBet;

	// Token: 0x04005D1B RID: 23835
	[SerializeField]
	private Translate.Phrase phraseStandoff;

	// Token: 0x04005D1C RID: 23836
	[SerializeField]
	private Translate.Phrase phraseYouWin;

	// Token: 0x04005D1D RID: 23837
	[SerializeField]
	private Translate.Phrase phraseYouLose;

	// Token: 0x04005D1E RID: 23838
	[SerializeField]
	private Translate.Phrase phraseWaitingForOtherPlayers;

	// Token: 0x04005D1F RID: 23839
	[SerializeField]
	private Translate.Phrase phraseAddFunds;

	// Token: 0x04005D20 RID: 23840
	[SerializeField]
	private Translate.Phrase phraseWaitingForPlayer;

	// Token: 0x04005D21 RID: 23841
	[SerializeField]
	private Translate.Phrase phraseSplitStored;

	// Token: 0x04005D22 RID: 23842
	[SerializeField]
	private Translate.Phrase phraseSplitActive;

	// Token: 0x04005D23 RID: 23843
	[SerializeField]
	private Translate.Phrase phraseHand;
}
