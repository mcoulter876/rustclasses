using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ProtoBuf;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x020015F1 RID: 5617
	public class BlackjackController : CardGameController
	{
		// Token: 0x06007CBD RID: 31933 RVA: 0x002C12B0 File Offset: 0x002BF4B0
		public BlackjackController(global::BaseCardGameEntity owner) : base(owner)
		{
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06007CBE RID: 31934 RVA: 0x002C12D4 File Offset: 0x002BF4D4
		public override int MinPlayers
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06007CBF RID: 31935 RVA: 0x002C12D8 File Offset: 0x002BF4D8
		public override int MinBuyIn
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06007CC0 RID: 31936 RVA: 0x002C12DC File Offset: 0x002BF4DC
		public override int MaxBuyIn
		{
			get
			{
				return int.MaxValue;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06007CC1 RID: 31937 RVA: 0x002C12E4 File Offset: 0x002BF4E4
		public override int MinToPlay
		{
			get
			{
				return this.MinBuyIn;
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06007CC2 RID: 31938 RVA: 0x002C12EC File Offset: 0x002BF4EC
		public override int EndRoundDelay
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06007CC3 RID: 31939 RVA: 0x002C12F0 File Offset: 0x002BF4F0
		public override int TimeBetweenRounds
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06007CC4 RID: 31940 RVA: 0x002C12F4 File Offset: 0x002BF4F4
		// (set) Token: 0x06007CC5 RID: 31941 RVA: 0x002C12FC File Offset: 0x002BF4FC
		public BlackjackController.BlackjackInputOption LastAction { get; private set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06007CC6 RID: 31942 RVA: 0x002C1308 File Offset: 0x002BF508
		// (set) Token: 0x06007CC7 RID: 31943 RVA: 0x002C1310 File Offset: 0x002BF510
		public ulong LastActionTarget { get; private set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06007CC8 RID: 31944 RVA: 0x002C131C File Offset: 0x002BF51C
		// (set) Token: 0x06007CC9 RID: 31945 RVA: 0x002C1324 File Offset: 0x002BF524
		public int LastActionValue { get; private set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06007CCA RID: 31946 RVA: 0x002C1330 File Offset: 0x002BF530
		public bool AllBetsPlaced
		{
			get
			{
				if (!base.HasRoundInProgressOrEnding)
				{
					return false;
				}
				using (IEnumerator<CardPlayerData> enumerator = base.PlayersInRound().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.betThisRound == 0)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x06007CCB RID: 31947 RVA: 0x002C1390 File Offset: 0x002BF590
		protected override int GetFirstPlayerRelIndex(bool startOfRound)
		{
			return 0;
		}

		// Token: 0x06007CCC RID: 31948 RVA: 0x002C1394 File Offset: 0x002BF594
		public override List<PlayingCard> GetTableCards()
		{
			return this.dealerCards;
		}

		// Token: 0x06007CCD RID: 31949 RVA: 0x002C139C File Offset: 0x002BF59C
		public void InputsToList(int availableInputs, List<BlackjackController.BlackjackInputOption> result)
		{
			foreach (BlackjackController.BlackjackInputOption blackjackInputOption in (BlackjackController.BlackjackInputOption[])Enum.GetValues(typeof(BlackjackController.BlackjackInputOption)))
			{
				if (blackjackInputOption != BlackjackController.BlackjackInputOption.None && (availableInputs & (int)blackjackInputOption) == (int)blackjackInputOption)
				{
					result.Add(blackjackInputOption);
				}
			}
		}

		// Token: 0x06007CCE RID: 31950 RVA: 0x002C13E0 File Offset: 0x002BF5E0
		public bool WaitingForOtherPlayers(CardPlayerData pData)
		{
			if (!pData.HasUserInCurrentRound)
			{
				return false;
			}
			if (base.State == CardGameController.CardGameState.InGameRound && !pData.HasAvailableInputs)
			{
				foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
				{
					if (cardPlayerData != pData && cardPlayerData.HasAvailableInputs)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06007CCF RID: 31951 RVA: 0x002C1454 File Offset: 0x002BF654
		public int GetCardsValue(List<PlayingCard> cards, BlackjackController.CardsValueMode mode)
		{
			int num = 0;
			foreach (PlayingCard playingCard in cards)
			{
				if (!playingCard.IsUnknownCard)
				{
					num += this.GetCardValue(playingCard, mode);
					if (playingCard.Rank == Rank.Ace)
					{
						mode = BlackjackController.CardsValueMode.Low;
					}
				}
			}
			return num;
		}

		// Token: 0x06007CD0 RID: 31952 RVA: 0x002C14C0 File Offset: 0x002BF6C0
		public int GetOptimalCardsValue(List<PlayingCard> cards)
		{
			int cardsValue = this.GetCardsValue(cards, BlackjackController.CardsValueMode.Low);
			int cardsValue2 = this.GetCardsValue(cards, BlackjackController.CardsValueMode.High);
			if (cardsValue2 <= 21)
			{
				return cardsValue2;
			}
			return cardsValue;
		}

		// Token: 0x06007CD1 RID: 31953 RVA: 0x002C14E8 File Offset: 0x002BF6E8
		public int GetCardValue(PlayingCard card, BlackjackController.CardsValueMode mode)
		{
			int rank = (int)card.Rank;
			if (rank <= 8)
			{
				return rank + 2;
			}
			if (rank <= 11)
			{
				return 10;
			}
			if (mode != BlackjackController.CardsValueMode.Low)
			{
				return 11;
			}
			return 1;
		}

		// Token: 0x06007CD2 RID: 31954 RVA: 0x002C1514 File Offset: 0x002BF714
		public bool Has21(List<PlayingCard> cards)
		{
			return this.GetOptimalCardsValue(cards) == 21;
		}

		// Token: 0x06007CD3 RID: 31955 RVA: 0x002C1524 File Offset: 0x002BF724
		public bool HasBlackjack(List<PlayingCard> cards)
		{
			return this.GetCardsValue(cards, BlackjackController.CardsValueMode.High) == 21 && cards.Count == 2;
		}

		// Token: 0x06007CD4 RID: 31956 RVA: 0x002C1540 File Offset: 0x002BF740
		public bool HasBusted(List<PlayingCard> cards)
		{
			return this.GetCardsValue(cards, BlackjackController.CardsValueMode.Low) > 21;
		}

		// Token: 0x06007CD5 RID: 31957 RVA: 0x002C1550 File Offset: 0x002BF750
		private bool CanSplit(CardPlayerDataBlackjack pData)
		{
			if (pData.Cards.Count != 2)
			{
				return false;
			}
			if (this.HasSplit(pData))
			{
				return false;
			}
			int betThisRound = pData.betThisRound;
			return pData.GetScrapAmount() >= betThisRound && this.GetCardValue(pData.Cards[0], BlackjackController.CardsValueMode.Low) == this.GetCardValue(pData.Cards[1], BlackjackController.CardsValueMode.Low);
		}

		// Token: 0x06007CD6 RID: 31958 RVA: 0x002C15B4 File Offset: 0x002BF7B4
		private bool HasAnyAces(List<PlayingCard> cards)
		{
			using (List<PlayingCard>.Enumerator enumerator = cards.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Rank == Rank.Ace)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06007CD7 RID: 31959 RVA: 0x002C160C File Offset: 0x002BF80C
		private bool CanDoubleDown(CardPlayerDataBlackjack pData)
		{
			if (pData.Cards.Count != 2)
			{
				return false;
			}
			if (this.HasAnyAces(pData.Cards))
			{
				return false;
			}
			int betThisRound = pData.betThisRound;
			return pData.GetScrapAmount() >= betThisRound;
		}

		// Token: 0x06007CD8 RID: 31960 RVA: 0x002C164C File Offset: 0x002BF84C
		private bool CanTakeInsurance(CardPlayerDataBlackjack pData)
		{
			if (this.dealerCards.Count != 2)
			{
				return false;
			}
			if (this.dealerCards[1].Rank != Rank.Ace)
			{
				return false;
			}
			if (pData.insuranceBetThisRound > 0)
			{
				return false;
			}
			int num = Mathf.FloorToInt((float)pData.betThisRound / 2f);
			return pData.GetScrapAmount() >= num;
		}

		// Token: 0x06007CD9 RID: 31961 RVA: 0x002C16AC File Offset: 0x002BF8AC
		private bool HasSplit(CardPlayerDataBlackjack pData)
		{
			return pData.SplitCards.Count > 0;
		}

		// Token: 0x06007CDA RID: 31962 RVA: 0x002C16BC File Offset: 0x002BF8BC
		protected override CardPlayerData GetNewCardPlayerData(int mountIndex)
		{
			if (base.IsServer)
			{
				return new CardPlayerDataBlackjack(base.ScrapItemID, new Func<int, global::StorageContainer>(base.Owner.GetPlayerStorage), mountIndex, base.IsServer);
			}
			return new CardPlayerDataBlackjack(mountIndex, base.IsServer);
		}

		// Token: 0x06007CDB RID: 31963 RVA: 0x002C16F8 File Offset: 0x002BF8F8
		public bool TryGetCardPlayerDataBlackjack(int index, out CardPlayerDataBlackjack cpBlackjack)
		{
			CardPlayerData cardPlayerData;
			bool result = base.TryGetCardPlayerData(index, out cardPlayerData);
			cpBlackjack = (CardPlayerDataBlackjack)cardPlayerData;
			return result;
		}

		// Token: 0x06007CDC RID: 31964 RVA: 0x002C1718 File Offset: 0x002BF918
		public int ResultsToInt(BlackjackController.BlackjackRoundResult mainResult, BlackjackController.BlackjackRoundResult splitResult, int insurancePayout)
		{
			return (int)(mainResult + (int)((BlackjackController.BlackjackRoundResult)10 * splitResult) + 100 * insurancePayout);
		}

		// Token: 0x06007CDD RID: 31965 RVA: 0x002C1728 File Offset: 0x002BF928
		public void ResultsFromInt(int result, out BlackjackController.BlackjackRoundResult mainResult, out BlackjackController.BlackjackRoundResult splitResult, out int insurancePayout)
		{
			mainResult = (BlackjackController.BlackjackRoundResult)(result % 10);
			splitResult = (BlackjackController.BlackjackRoundResult)(result / 10 % 10);
			insurancePayout = (result - (int)mainResult - (int)splitResult) / 100;
		}

		// Token: 0x06007CDE RID: 31966 RVA: 0x002C1748 File Offset: 0x002BF948
		public override void Save(CardGame syncData)
		{
			syncData.blackjack = Pool.Get<CardGame.Blackjack>();
			syncData.blackjack.dealerCards = Pool.Get<List<int>>();
			syncData.lastActionId = (int)this.LastAction;
			syncData.lastActionTarget = this.LastActionTarget;
			syncData.lastActionValue = this.LastActionValue;
			for (int i = 0; i < this.dealerCards.Count; i++)
			{
				PlayingCard playingCard = this.dealerCards[i];
				if (base.HasActiveRound && i == 0)
				{
					syncData.blackjack.dealerCards.Add(-1);
				}
				else
				{
					syncData.blackjack.dealerCards.Add(playingCard.GetIndex());
				}
			}
			base.Save(syncData);
			this.ClearLastAction();
		}

		// Token: 0x06007CDF RID: 31967 RVA: 0x002C17F8 File Offset: 0x002BF9F8
		private void EditorMakeRandomMove(CardPlayerDataBlackjack pdBlackjack)
		{
			List<BlackjackController.BlackjackInputOption> list = Pool.Get<List<BlackjackController.BlackjackInputOption>>();
			this.InputsToList(pdBlackjack.availableInputs, list);
			if (list.Count == 0)
			{
				Debug.Log("No moves currently available.");
				Pool.FreeUnmanaged<BlackjackController.BlackjackInputOption>(ref list);
				return;
			}
			BlackjackController.BlackjackInputOption blackjackInputOption = list[UnityEngine.Random.Range(0, list.Count)];
			if (this.AllBetsPlaced)
			{
				if (this.GetOptimalCardsValue(pdBlackjack.Cards) < 17 && list.Contains(BlackjackController.BlackjackInputOption.Hit))
				{
					blackjackInputOption = BlackjackController.BlackjackInputOption.Hit;
				}
				else if (list.Contains(BlackjackController.BlackjackInputOption.Stand))
				{
					blackjackInputOption = BlackjackController.BlackjackInputOption.Stand;
				}
			}
			else if (list.Contains(BlackjackController.BlackjackInputOption.SubmitBet))
			{
				blackjackInputOption = BlackjackController.BlackjackInputOption.SubmitBet;
			}
			if (list.Count > 0)
			{
				int value = 0;
				if (blackjackInputOption == BlackjackController.BlackjackInputOption.SubmitBet)
				{
					value = this.MinBuyIn;
				}
				Debug.Log(string.Concat(new string[]
				{
					pdBlackjack.UserID.ToString(),
					" Taking random action: ",
					blackjackInputOption.ToString(),
					" with value ",
					value.ToString()
				}));
				base.ReceivedInputFromPlayer(pdBlackjack, (int)blackjackInputOption, true, value, true);
			}
			else
			{
				Debug.LogWarning(base.GetType().Name + ": No input options are available for the current player.");
			}
			Pool.FreeUnmanaged<BlackjackController.BlackjackInputOption>(ref list);
		}

		// Token: 0x06007CE0 RID: 31968 RVA: 0x002C1914 File Offset: 0x002BFB14
		protected override int GetAvailableInputsForPlayer(CardPlayerData pData)
		{
			BlackjackController.BlackjackInputOption blackjackInputOption = BlackjackController.BlackjackInputOption.None;
			CardPlayerDataBlackjack cardPlayerDataBlackjack = (CardPlayerDataBlackjack)pData;
			if (cardPlayerDataBlackjack == null || this.isWaitingBetweenTurns || cardPlayerDataBlackjack.hasCompletedTurn || !cardPlayerDataBlackjack.HasUserInCurrentRound)
			{
				return (int)blackjackInputOption;
			}
			if (!base.HasActiveRound)
			{
				return (int)blackjackInputOption;
			}
			if (this.AllBetsPlaced)
			{
				blackjackInputOption |= BlackjackController.BlackjackInputOption.Stand;
				if (!this.Has21(cardPlayerDataBlackjack.Cards))
				{
					blackjackInputOption |= BlackjackController.BlackjackInputOption.Hit;
				}
				if (this.CanSplit(cardPlayerDataBlackjack))
				{
					blackjackInputOption |= BlackjackController.BlackjackInputOption.Split;
				}
				if (this.CanDoubleDown(cardPlayerDataBlackjack))
				{
					blackjackInputOption |= BlackjackController.BlackjackInputOption.DoubleDown;
				}
				if (this.CanTakeInsurance(cardPlayerDataBlackjack))
				{
					blackjackInputOption |= BlackjackController.BlackjackInputOption.Insurance;
				}
			}
			else
			{
				blackjackInputOption |= BlackjackController.BlackjackInputOption.SubmitBet;
				blackjackInputOption |= BlackjackController.BlackjackInputOption.MaxBet;
			}
			return (int)blackjackInputOption;
		}

		// Token: 0x06007CE1 RID: 31969 RVA: 0x002C19A4 File Offset: 0x002BFBA4
		protected override void SubEndGameplay()
		{
			this.dealerCards.Clear();
		}

		// Token: 0x06007CE2 RID: 31970 RVA: 0x002C19B4 File Offset: 0x002BFBB4
		protected override void SubEndRound()
		{
			BlackjackController.<>c__DisplayClass59_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dealerCardsVal = this.GetOptimalCardsValue(this.dealerCards);
			if (CS$<>8__locals1.dealerCardsVal > 21)
			{
				CS$<>8__locals1.dealerCardsVal = 0;
			}
			base.resultInfo.winningScore = CS$<>8__locals1.dealerCardsVal;
			if (base.NumPlayersInCurrentRound() == 0)
			{
				base.Owner.ClientRPC(global::RpcTarget.NetworkGroup("OnResultsDeclared"), base.resultInfo);
				return;
			}
			CS$<>8__locals1.dealerHasBlackjack = this.HasBlackjack(this.dealerCards);
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				CardPlayerDataBlackjack cardPlayerDataBlackjack = (CardPlayerDataBlackjack)cardPlayerData;
				int num = 0;
				int num2;
				BlackjackController.BlackjackRoundResult mainResult = this.<SubEndRound>g__CheckResult|59_0(cardPlayerDataBlackjack.Cards, cardPlayerDataBlackjack.betThisRound, out num2, ref CS$<>8__locals1);
				num += num2;
				BlackjackController.BlackjackRoundResult splitResult = this.<SubEndRound>g__CheckResult|59_0(cardPlayerDataBlackjack.SplitCards, cardPlayerDataBlackjack.splitBetThisRound, out num2, ref CS$<>8__locals1);
				num += num2;
				int num3 = cardPlayerDataBlackjack.betThisRound + cardPlayerDataBlackjack.splitBetThisRound + cardPlayerDataBlackjack.insuranceBetThisRound;
				int insurancePayout = 0;
				if (CS$<>8__locals1.dealerHasBlackjack && cardPlayerDataBlackjack.insuranceBetThisRound > 0)
				{
					int num4 = Mathf.FloorToInt((float)cardPlayerDataBlackjack.insuranceBetThisRound * 3f);
					num += num4;
					insurancePayout = num4;
				}
				int resultCode = this.ResultsToInt(mainResult, splitResult, insurancePayout);
				this.AddRoundResult(cardPlayerDataBlackjack, num - num3, resultCode);
				this.PayOut(cardPlayerDataBlackjack, num);
			}
			base.ClearPot();
			base.Owner.ClientRPC(global::RpcTarget.NetworkGroup("OnResultsDeclared"), base.resultInfo);
		}

		// Token: 0x06007CE3 RID: 31971 RVA: 0x002C1B4C File Offset: 0x002BFD4C
		private int PayOut(CardPlayerData pData, int winnings)
		{
			if (winnings == 0)
			{
				return 0;
			}
			global::StorageContainer storage = pData.GetStorage();
			if (storage == null)
			{
				return 0;
			}
			storage.inventory.AddItem(base.Owner.scrapItemDef, winnings, 0UL, global::ItemContainer.LimitStack.None);
			return winnings;
		}

		// Token: 0x06007CE4 RID: 31972 RVA: 0x002C1B8C File Offset: 0x002BFD8C
		protected override void HandlePlayerLeavingTable(CardPlayerData pData)
		{
			if (pData.HasUserInCurrentRound)
			{
				base.ReceivedInputFromPlayer(pData, 128, true, 0, false);
			}
		}

		// Token: 0x06007CE5 RID: 31973 RVA: 0x002C1BA8 File Offset: 0x002BFDA8
		protected override void SubReceivedInputFromPlayer(CardPlayerData pData, int input, int value, bool countAsAction)
		{
			if (!Enum.IsDefined(typeof(BlackjackController.BlackjackInputOption), input))
			{
				return;
			}
			BlackjackController.BlackjackInputOption lastAction = (BlackjackController.BlackjackInputOption)input;
			CardPlayerDataBlackjack pdBlackjack = (CardPlayerDataBlackjack)pData;
			if (!base.HasActiveRound)
			{
				this.LastActionTarget = pData.UserID;
				this.LastAction = lastAction;
				this.LastActionValue = 0;
				return;
			}
			int lastActionValue = 0;
			if (this.AllBetsPlaced)
			{
				this.DoInRoundPlayerInput(pdBlackjack, ref lastAction, ref lastActionValue);
			}
			else
			{
				this.DoBettingPhasePlayerInput(pdBlackjack, value, countAsAction, ref lastAction, ref lastActionValue);
			}
			this.LastActionTarget = pData.UserID;
			this.LastAction = lastAction;
			this.LastActionValue = lastActionValue;
			if (base.NumPlayersInCurrentRound() == 0)
			{
				base.EndGameplay();
				return;
			}
			if (this.ShouldEndCycle())
			{
				this.EndCycle();
				return;
			}
			base.StartTurnTimer(pData, this.MaxTurnTime);
			base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007CE6 RID: 31974 RVA: 0x002C1C70 File Offset: 0x002BFE70
		private void DoInRoundPlayerInput(CardPlayerDataBlackjack pdBlackjack, ref BlackjackController.BlackjackInputOption selectedMove, ref int selectedMoveValue)
		{
			if (selectedMove != BlackjackController.BlackjackInputOption.Abandon && (pdBlackjack.availableInputs & (int)selectedMove) != (int)selectedMove)
			{
				return;
			}
			BlackjackController.BlackjackInputOption blackjackInputOption = selectedMove;
			if (blackjackInputOption <= BlackjackController.BlackjackInputOption.Split)
			{
				if (blackjackInputOption != BlackjackController.BlackjackInputOption.Hit)
				{
					if (blackjackInputOption != BlackjackController.BlackjackInputOption.Stand)
					{
						if (blackjackInputOption == BlackjackController.BlackjackInputOption.Split)
						{
							PlayingCard playingCard = pdBlackjack.Cards[1];
							bool flag = playingCard.Rank == Rank.Ace;
							pdBlackjack.SplitCards.Add(playingCard);
							pdBlackjack.Cards.Remove(playingCard);
							PlayingCard item;
							this.cardStack.TryTakeCard(out item);
							pdBlackjack.Cards.Add(item);
							this.cardStack.TryTakeCard(out item);
							pdBlackjack.SplitCards.Add(item);
							selectedMoveValue = this.TryMakeBet(pdBlackjack, pdBlackjack.betThisRound, BlackjackController.BetType.Split);
							if (flag)
							{
								pdBlackjack.SetHasCompletedTurn(true);
							}
						}
					}
					else if (!pdBlackjack.TrySwitchToSplitHand())
					{
						pdBlackjack.SetHasCompletedTurn(true);
					}
				}
				else
				{
					PlayingCard item2;
					this.cardStack.TryTakeCard(out item2);
					pdBlackjack.Cards.Add(item2);
				}
			}
			else if (blackjackInputOption != BlackjackController.BlackjackInputOption.DoubleDown)
			{
				if (blackjackInputOption != BlackjackController.BlackjackInputOption.Insurance)
				{
					if (blackjackInputOption == BlackjackController.BlackjackInputOption.Abandon)
					{
						pdBlackjack.LeaveGame();
					}
				}
				else
				{
					int maxAmount = Mathf.FloorToInt((float)pdBlackjack.betThisRound / 2f);
					selectedMoveValue = this.TryMakeBet(pdBlackjack, maxAmount, BlackjackController.BetType.Insurance);
				}
			}
			else
			{
				selectedMoveValue = this.TryMakeBet(pdBlackjack, pdBlackjack.betThisRound, BlackjackController.BetType.Main);
				PlayingCard item3;
				this.cardStack.TryTakeCard(out item3);
				pdBlackjack.Cards.Add(item3);
				if (!pdBlackjack.TrySwitchToSplitHand())
				{
					pdBlackjack.SetHasCompletedTurn(true);
				}
			}
			if (this.HasBusted(pdBlackjack.Cards) && !pdBlackjack.TrySwitchToSplitHand())
			{
				pdBlackjack.SetHasCompletedTurn(true);
			}
			if (this.Has21(pdBlackjack.Cards) && !this.CanTakeInsurance(pdBlackjack) && !this.CanDoubleDown(pdBlackjack) && !this.CanSplit(pdBlackjack) && !pdBlackjack.TrySwitchToSplitHand())
			{
				pdBlackjack.SetHasCompletedTurn(true);
			}
		}

		// Token: 0x06007CE7 RID: 31975 RVA: 0x002C1E44 File Offset: 0x002C0044
		private void DoBettingPhasePlayerInput(CardPlayerDataBlackjack pdBlackjack, int value, bool countAsAction, ref BlackjackController.BlackjackInputOption selectedMove, ref int selectedMoveValue)
		{
			if (selectedMove != BlackjackController.BlackjackInputOption.Abandon && (pdBlackjack.availableInputs & (int)selectedMove) != (int)selectedMove)
			{
				return;
			}
			if (selectedMove == BlackjackController.BlackjackInputOption.SubmitBet)
			{
				selectedMoveValue = this.TryMakeBet(pdBlackjack, value, BlackjackController.BetType.Main);
				if (countAsAction)
				{
					pdBlackjack.SetHasCompletedTurn(true);
					return;
				}
			}
			else if (selectedMove == BlackjackController.BlackjackInputOption.MaxBet)
			{
				selectedMoveValue = this.TryMakeBet(pdBlackjack, global::BlackjackMachine.maxbet, BlackjackController.BetType.Main);
				if (countAsAction)
				{
					pdBlackjack.SetHasCompletedTurn(true);
					return;
				}
			}
			else if (selectedMove == BlackjackController.BlackjackInputOption.Abandon)
			{
				pdBlackjack.LeaveGame();
			}
		}

		// Token: 0x06007CE8 RID: 31976 RVA: 0x002C1EBC File Offset: 0x002C00BC
		private int TryMakeBet(CardPlayerDataBlackjack pdBlackjack, int maxAmount, BlackjackController.BetType betType)
		{
			int num = base.TryMoveToPotStorage(pdBlackjack, maxAmount);
			switch (betType)
			{
			case BlackjackController.BetType.Main:
				pdBlackjack.betThisTurn += num;
				pdBlackjack.betThisRound += num;
				break;
			case BlackjackController.BetType.Split:
				pdBlackjack.splitBetThisRound += num;
				break;
			case BlackjackController.BetType.Insurance:
				pdBlackjack.insuranceBetThisRound += num;
				break;
			}
			return num;
		}

		// Token: 0x06007CE9 RID: 31977 RVA: 0x002C1F24 File Offset: 0x002C0124
		protected override void SubStartRound()
		{
			this.dealerCards.Clear();
			this.cardStack = new StackOfCards(10);
			this.ClearLastAction();
			base.ServerPlaySound(global::CardGameSounds.SoundType.Shuffle);
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				CardPlayerDataBlackjack cardPlayerDataBlackjack = (CardPlayerDataBlackjack)cardPlayerData;
				cardPlayerDataBlackjack.EnableSendingCards();
				cardPlayerDataBlackjack.availableInputs = this.GetAvailableInputsForPlayer(cardPlayerDataBlackjack);
				base.StartTurnTimer(cardPlayerDataBlackjack, this.MaxTurnTime);
			}
		}

		// Token: 0x06007CEA RID: 31978 RVA: 0x002C1FB4 File Offset: 0x002C01B4
		protected override void OnTurnTimeout(CardPlayerData pData)
		{
			if (pData.HasUserInCurrentRound && !pData.hasCompletedTurn)
			{
				BlackjackController.BlackjackInputOption blackjackInputOption = BlackjackController.BlackjackInputOption.Abandon;
				int value = 0;
				if (this.AllBetsPlaced)
				{
					if ((pData.availableInputs & 4) == 4)
					{
						blackjackInputOption = BlackjackController.BlackjackInputOption.Stand;
						base.ReceivedInputFromPlayer(pData, 4, true, 0, false);
					}
				}
				else if ((pData.availableInputs & 1) == 1 && pData.GetScrapAmount() >= this.MinBuyIn)
				{
					blackjackInputOption = BlackjackController.BlackjackInputOption.SubmitBet;
					value = this.MinBuyIn;
				}
				if (blackjackInputOption != BlackjackController.BlackjackInputOption.Abandon)
				{
					base.ReceivedInputFromPlayer(pData, (int)blackjackInputOption, true, value, false);
					return;
				}
				blackjackInputOption = BlackjackController.BlackjackInputOption.Abandon;
				base.ReceivedInputFromPlayer(pData, (int)blackjackInputOption, true, 0, false);
				pData.ClearAllData();
				if (base.HasActiveRound && base.NumPlayersInCurrentRound() < this.MinPlayers)
				{
					base.BeginRoundEnd();
				}
				if (pData.HasUserInGame)
				{
					base.Owner.ClientRPC(global::RpcTarget.NetworkGroup("ClientOnPlayerLeft"), pData.UserID);
				}
				base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}

		// Token: 0x06007CEB RID: 31979 RVA: 0x002C20A0 File Offset: 0x002C02A0
		protected override void StartNextCycle()
		{
			base.StartNextCycle();
			if (this.ShouldEndCycle())
			{
				this.EndCycle();
				return;
			}
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				CardPlayerDataBlackjack pData = (CardPlayerDataBlackjack)cardPlayerData;
				base.StartTurnTimer(pData, this.MaxTurnTime);
			}
			base.UpdateAllAvailableInputs();
			base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007CEC RID: 31980 RVA: 0x002C2120 File Offset: 0x002C0320
		protected override bool ShouldEndCycle()
		{
			using (IEnumerator<CardPlayerData> enumerator = base.PlayersInRound().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.hasCompletedTurn)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06007CED RID: 31981 RVA: 0x002C2174 File Offset: 0x002C0374
		protected override void EndCycle()
		{
			CardPlayerData[] playerData = base.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				playerData[i].SetHasCompletedTurn(false);
			}
			if (this.dealerCards.Count == 0)
			{
				this.DealInitialCards();
				base.ServerPlaySound(global::CardGameSounds.SoundType.Draw);
				base.QueueNextCycleInvoke();
				return;
			}
			bool flag = true;
			bool flag2 = true;
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				CardPlayerDataBlackjack cardPlayerDataBlackjack = (CardPlayerDataBlackjack)cardPlayerData;
				if (!this.HasBusted(cardPlayerDataBlackjack.Cards))
				{
					flag = false;
				}
				if (!this.HasBlackjack(cardPlayerDataBlackjack.Cards))
				{
					flag2 = false;
				}
				if (cardPlayerDataBlackjack.SplitCards.Count > 0)
				{
					if (!this.HasBusted(cardPlayerDataBlackjack.SplitCards))
					{
						flag = false;
					}
					if (!this.HasBlackjack(cardPlayerDataBlackjack.SplitCards))
					{
						flag2 = false;
					}
				}
				if (!flag && !flag2)
				{
					break;
				}
			}
			base.ServerPlaySound(global::CardGameSounds.SoundType.Draw);
			if (base.NumPlayersInCurrentRound() > 0 && !flag && !flag2)
			{
				base.Owner.Invoke(new Action(this.DealerPlayInvoke), 1f);
				base.BeginRoundEnd();
				return;
			}
			base.EndRoundWithDelay();
		}

		// Token: 0x06007CEE RID: 31982 RVA: 0x002C22A8 File Offset: 0x002C04A8
		private void DealerPlayInvoke()
		{
			int cardsValue = this.GetCardsValue(this.dealerCards, BlackjackController.CardsValueMode.High);
			if (this.GetCardsValue(this.dealerCards, BlackjackController.CardsValueMode.Low) < 17 && (cardsValue < 18 || cardsValue > 21))
			{
				PlayingCard item;
				this.cardStack.TryTakeCard(out item);
				this.dealerCards.Add(item);
				base.ServerPlaySound(global::CardGameSounds.SoundType.Draw);
				base.Owner.Invoke(new Action(this.DealerPlayInvoke), 1f);
				base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				return;
			}
			base.EndRoundWithDelay();
		}

		// Token: 0x06007CEF RID: 31983 RVA: 0x002C2330 File Offset: 0x002C0530
		private void DealInitialCards()
		{
			if (!base.HasActiveRound)
			{
				return;
			}
			PlayingCard item;
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				this.cardStack.TryTakeCard(out item);
				cardPlayerData.Cards.Add(item);
			}
			this.cardStack.TryTakeCard(out item);
			this.dealerCards.Add(item);
			foreach (CardPlayerData cardPlayerData2 in base.PlayersInRound())
			{
				this.cardStack.TryTakeCard(out item);
				cardPlayerData2.Cards.Add(item);
				if (this.HasBlackjack(cardPlayerData2.Cards))
				{
					cardPlayerData2.SetHasCompletedTurn(true);
				}
			}
			this.cardStack.TryTakeCard(out item);
			this.dealerCards.Add(item);
		}

		// Token: 0x06007CF0 RID: 31984 RVA: 0x002C2430 File Offset: 0x002C0630
		private void ClearLastAction()
		{
			this.LastAction = BlackjackController.BlackjackInputOption.None;
			this.LastActionTarget = 0UL;
			this.LastActionValue = 0;
		}

		// Token: 0x06007CF1 RID: 31985 RVA: 0x002C2448 File Offset: 0x002C0648
		[CompilerGenerated]
		private BlackjackController.BlackjackRoundResult <SubEndRound>g__CheckResult|59_0(List<PlayingCard> cards, int betAmount, out int winnings, ref BlackjackController.<>c__DisplayClass59_0 A_4)
		{
			if (cards.Count == 0)
			{
				winnings = 0;
				return BlackjackController.BlackjackRoundResult.None;
			}
			int optimalCardsValue = this.GetOptimalCardsValue(cards);
			if (optimalCardsValue > 21)
			{
				winnings = 0;
				return BlackjackController.BlackjackRoundResult.Bust;
			}
			if (optimalCardsValue > base.resultInfo.winningScore)
			{
				base.resultInfo.winningScore = optimalCardsValue;
			}
			BlackjackController.BlackjackRoundResult blackjackRoundResult = BlackjackController.BlackjackRoundResult.Loss;
			bool flag = this.HasBlackjack(cards);
			if (A_4.dealerHasBlackjack)
			{
				if (flag)
				{
					blackjackRoundResult = BlackjackController.BlackjackRoundResult.Standoff;
				}
			}
			else if (optimalCardsValue > A_4.dealerCardsVal)
			{
				blackjackRoundResult = (flag ? BlackjackController.BlackjackRoundResult.BlackjackWin : BlackjackController.BlackjackRoundResult.Win);
			}
			else if (optimalCardsValue == A_4.dealerCardsVal)
			{
				if (flag)
				{
					blackjackRoundResult = BlackjackController.BlackjackRoundResult.BlackjackWin;
				}
				else
				{
					blackjackRoundResult = BlackjackController.BlackjackRoundResult.Standoff;
				}
			}
			if (blackjackRoundResult == BlackjackController.BlackjackRoundResult.BlackjackWin)
			{
				winnings = Mathf.FloorToInt((float)betAmount * 2.5f);
			}
			else if (blackjackRoundResult == BlackjackController.BlackjackRoundResult.Win)
			{
				winnings = Mathf.FloorToInt((float)betAmount * 2f);
			}
			else if (blackjackRoundResult == BlackjackController.BlackjackRoundResult.Standoff)
			{
				winnings = betAmount;
			}
			else
			{
				winnings = 0;
			}
			return blackjackRoundResult;
		}

		// Token: 0x040077C2 RID: 30658
		public List<PlayingCard> dealerCards = new List<PlayingCard>();

		// Token: 0x040077C3 RID: 30659
		public const float BLACKJACK_PAYOUT_RATIO = 1.5f;

		// Token: 0x040077C4 RID: 30660
		public const float INSURANCE_PAYOUT_RATIO = 2f;

		// Token: 0x040077C5 RID: 30661
		private const float DEALER_MOVE_TIME = 1f;

		// Token: 0x040077C9 RID: 30665
		private const int NUM_DECKS = 10;

		// Token: 0x040077CA RID: 30666
		private StackOfCards cardStack = new StackOfCards(10);

		// Token: 0x020015F2 RID: 5618
		[Flags]
		public enum BlackjackInputOption
		{
			// Token: 0x040077CC RID: 30668
			None = 0,
			// Token: 0x040077CD RID: 30669
			SubmitBet = 1,
			// Token: 0x040077CE RID: 30670
			Hit = 2,
			// Token: 0x040077CF RID: 30671
			Stand = 4,
			// Token: 0x040077D0 RID: 30672
			Split = 8,
			// Token: 0x040077D1 RID: 30673
			DoubleDown = 16,
			// Token: 0x040077D2 RID: 30674
			Insurance = 32,
			// Token: 0x040077D3 RID: 30675
			MaxBet = 64,
			// Token: 0x040077D4 RID: 30676
			Abandon = 128
		}

		// Token: 0x020015F3 RID: 5619
		public enum BlackjackRoundResult
		{
			// Token: 0x040077D6 RID: 30678
			None,
			// Token: 0x040077D7 RID: 30679
			Bust,
			// Token: 0x040077D8 RID: 30680
			Loss,
			// Token: 0x040077D9 RID: 30681
			Standoff,
			// Token: 0x040077DA RID: 30682
			Win,
			// Token: 0x040077DB RID: 30683
			BlackjackWin
		}

		// Token: 0x020015F4 RID: 5620
		public enum CardsValueMode
		{
			// Token: 0x040077DD RID: 30685
			Low,
			// Token: 0x040077DE RID: 30686
			High
		}

		// Token: 0x020015F5 RID: 5621
		private enum BetType
		{
			// Token: 0x040077E0 RID: 30688
			Main,
			// Token: 0x040077E1 RID: 30689
			Split,
			// Token: 0x040077E2 RID: 30690
			Insurance
		}
	}
}
