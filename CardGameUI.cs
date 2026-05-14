using System;
using Facepunch.CardGames;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001079 RID: 4217
public class CardGameUI : global::UIDialog
{
	// Token: 0x04005D54 RID: 23892
	[Header("Card Game")]
	[SerializeField]
	private global::CardGameUI.InfoTextUI primaryInfo;

	// Token: 0x04005D55 RID: 23893
	[SerializeField]
	private global::CardGameUI.InfoTextUI secondaryInfo;

	// Token: 0x04005D56 RID: 23894
	[SerializeField]
	private global::CardGameUI.InfoTextUI playerLeaveInfo;

	// Token: 0x04005D57 RID: 23895
	[SerializeField]
	private GameObject playingUI;

	// Token: 0x04005D58 RID: 23896
	[SerializeField]
	private global::CardGameUI.PlayingCardImage[] cardImages;

	// Token: 0x04005D59 RID: 23897
	[SerializeField]
	private global::CardInputWidget[] inputWidgets;

	// Token: 0x04005D5A RID: 23898
	[SerializeField]
	private RustSlider dismountProgressSlider;

	// Token: 0x04005D5B RID: 23899
	[SerializeField]
	private Translate.Phrase phraseLoading;

	// Token: 0x04005D5C RID: 23900
	[SerializeField]
	private Translate.Phrase phraseWaitingForNextRound;

	// Token: 0x04005D5D RID: 23901
	[SerializeField]
	private Translate.Phrase phraseNotEnoughPlayers;

	// Token: 0x04005D5E RID: 23902
	[SerializeField]
	private Translate.Phrase phrasePlayerLeftGame;

	// Token: 0x04005D5F RID: 23903
	[SerializeField]
	private Translate.Phrase phraseNotEnoughBuyIn;

	// Token: 0x04005D60 RID: 23904
	[SerializeField]
	private Translate.Phrase phraseTooMuchBuyIn;

	// Token: 0x04005D61 RID: 23905
	public Translate.Phrase phraseYourTurn;

	// Token: 0x04005D62 RID: 23906
	public Translate.Phrase phraseYouWinTheRound;

	// Token: 0x04005D63 RID: 23907
	public Translate.Phrase phraseRoundWinner;

	// Token: 0x04005D64 RID: 23908
	public Translate.Phrase phraseRoundWinners;

	// Token: 0x04005D65 RID: 23909
	public Translate.Phrase phraseScrapWon;

	// Token: 0x04005D66 RID: 23910
	public Translate.Phrase phraseScrapReturned;

	// Token: 0x04005D67 RID: 23911
	public Translate.Phrase phraseChangeBetAmount;

	// Token: 0x04005D68 RID: 23912
	public Translate.Phrase phraseBet;

	// Token: 0x04005D69 RID: 23913
	public Translate.Phrase phraseBetAdd;

	// Token: 0x04005D6A RID: 23914
	public Translate.Phrase phraseAllIn;

	// Token: 0x04005D6B RID: 23915
	public GameObject amountChangeRoot;

	// Token: 0x04005D6C RID: 23916
	public RustText amountChangeText;

	// Token: 0x04005D6D RID: 23917
	public Color colourNeutralUI;

	// Token: 0x04005D6E RID: 23918
	public Color colourGoodUI;

	// Token: 0x04005D6F RID: 23919
	public Color colourBadUI;

	// Token: 0x04005D70 RID: 23920
	[SerializeField]
	private CanvasGroup timerCanvas;

	// Token: 0x04005D71 RID: 23921
	[SerializeField]
	private RustSlider timerSlider;

	// Token: 0x04005D72 RID: 23922
	[SerializeField]
	private global::UIChat chat;

	// Token: 0x04005D73 RID: 23923
	[SerializeField]
	private global::HudElement Hunger;

	// Token: 0x04005D74 RID: 23924
	[SerializeField]
	private global::HudElement Thirst;

	// Token: 0x04005D75 RID: 23925
	[SerializeField]
	private global::HudElement Health;

	// Token: 0x04005D76 RID: 23926
	[SerializeField]
	private global::HudElement PendingHealth;

	// Token: 0x04005D77 RID: 23927
	public Sprite cardNone;

	// Token: 0x04005D78 RID: 23928
	public Sprite cardBackLarge;

	// Token: 0x04005D79 RID: 23929
	public Sprite cardBackSmall;

	// Token: 0x04005D7A RID: 23930
	private static Sprite cardBackLargeStatic;

	// Token: 0x04005D7B RID: 23931
	private static Sprite cardBackSmallStatic;

	// Token: 0x04005D7C RID: 23932
	[SerializeField]
	private global::TexasHoldEmUI texasHoldEmUI;

	// Token: 0x04005D7D RID: 23933
	[SerializeField]
	private global::BlackjackUI blackjackUI;

	// Token: 0x0200107A RID: 4218
	[Serializable]
	public class PlayingCardImage
	{
		// Token: 0x04005D7E RID: 23934
		public Facepunch.CardGames.Rank rank;

		// Token: 0x04005D7F RID: 23935
		public Facepunch.CardGames.Suit suit;

		// Token: 0x04005D80 RID: 23936
		public Sprite image;

		// Token: 0x04005D81 RID: 23937
		public Sprite imageSmall;

		// Token: 0x04005D82 RID: 23938
		public Sprite imageTransparent;
	}

	// Token: 0x0200107B RID: 4219
	[Serializable]
	public class InfoTextUI
	{
		// Token: 0x04005D83 RID: 23939
		public GameObject gameObj;

		// Token: 0x04005D84 RID: 23940
		public RustText rustText;

		// Token: 0x04005D85 RID: 23941
		public Image background;

		// Token: 0x0200107C RID: 4220
		public enum Attitude
		{
			// Token: 0x04005D87 RID: 23943
			Neutral,
			// Token: 0x04005D88 RID: 23944
			Good,
			// Token: 0x04005D89 RID: 23945
			Bad
		}
	}

	// Token: 0x0200107D RID: 4221
	public interface ICardGameSubUI
	{
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06006ADD RID: 27357
		int DynamicBetAmount { get; }

		// Token: 0x06006ADE RID: 27358
		void UpdateInGameUI(global::CardGameUI ui, Facepunch.CardGames.CardGameController game);

		// Token: 0x06006ADF RID: 27359
		string GetSecondaryInfo(global::CardGameUI ui, Facepunch.CardGames.CardGameController game, out global::CardGameUI.InfoTextUI.Attitude attitude);

		// Token: 0x06006AE0 RID: 27360
		void UpdateInGameUI_NoPlayer(global::CardGameUI ui);
	}
}
