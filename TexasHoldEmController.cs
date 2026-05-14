using System;
using System.Collections.Generic;
using PokerEvaluator;
using ProtoBuf;
using Rust;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x02001604 RID: 5636
	public class TexasHoldEmController : CardGameController
	{
		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06007D99 RID: 32153 RVA: 0x002C431C File Offset: 0x002C251C
		public override int MinPlayers
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06007D9A RID: 32154 RVA: 0x002C4320 File Offset: 0x002C2520
		public override int MinBuyIn
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06007D9B RID: 32155 RVA: 0x002C4324 File Offset: 0x002C2524
		public override int MaxBuyIn
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06007D9C RID: 32156 RVA: 0x002C432C File Offset: 0x002C252C
		public override int MinToPlay
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06007D9D RID: 32157 RVA: 0x002C4330 File Offset: 0x002C2530
		// (set) Token: 0x06007D9E RID: 32158 RVA: 0x002C4338 File Offset: 0x002C2538
		public TexasHoldEmController.PokerInputOption LastAction { get; private set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06007D9F RID: 32159 RVA: 0x002C4344 File Offset: 0x002C2544
		// (set) Token: 0x06007DA0 RID: 32160 RVA: 0x002C434C File Offset: 0x002C254C
		public ulong LastActionTarget { get; private set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06007DA1 RID: 32161 RVA: 0x002C4358 File Offset: 0x002C2558
		// (set) Token: 0x06007DA2 RID: 32162 RVA: 0x002C4360 File Offset: 0x002C2560
		public int LastActionValue { get; private set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06007DA3 RID: 32163 RVA: 0x002C436C File Offset: 0x002C256C
		// (set) Token: 0x06007DA4 RID: 32164 RVA: 0x002C4374 File Offset: 0x002C2574
		public int BiggestRaiseThisTurn { get; private set; }

		// Token: 0x06007DA5 RID: 32165 RVA: 0x002C4380 File Offset: 0x002C2580
		public TexasHoldEmController(global::BaseCardGameEntity owner) : base(owner)
		{
		}

		// Token: 0x06007DA6 RID: 32166 RVA: 0x002C43A0 File Offset: 0x002C25A0
		public int GetCurrentBet()
		{
			int num = 0;
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				num = Mathf.Max(num, cardPlayerData.betThisTurn);
			}
			return num;
		}

		// Token: 0x06007DA7 RID: 32167 RVA: 0x002C43F8 File Offset: 0x002C25F8
		public bool TryGetDealer(out CardPlayerData dealer)
		{
			return base.ToCardPlayerData(this.dealerIndex, true, out dealer);
		}

		// Token: 0x06007DA8 RID: 32168 RVA: 0x002C4408 File Offset: 0x002C2608
		public bool TryGetSmallBlind(out CardPlayerData smallBlind)
		{
			int relIndex = (base.NumPlayersInGame() < 3) ? this.dealerIndex : (this.dealerIndex + 1);
			return base.ToCardPlayerData(relIndex, true, out smallBlind);
		}

		// Token: 0x06007DA9 RID: 32169 RVA: 0x002C4438 File Offset: 0x002C2638
		public bool TryGetBigBlind(out CardPlayerData bigBlind)
		{
			int relIndex = (base.NumPlayersInGame() < 3) ? (this.dealerIndex + 1) : (this.dealerIndex + 2);
			return base.ToCardPlayerData(relIndex, true, out bigBlind);
		}

		// Token: 0x06007DAA RID: 32170 RVA: 0x002C446C File Offset: 0x002C266C
		protected override int GetFirstPlayerRelIndex(bool startOfRound)
		{
			int num = base.NumPlayersInGame();
			if (startOfRound && num == 2)
			{
				return this.dealerIndex;
			}
			return (this.dealerIndex + 1) % num;
		}

		// Token: 0x06007DAB RID: 32171 RVA: 0x002C4498 File Offset: 0x002C2698
		public static ushort EvaluatePokerHand(List<PlayingCard> cards)
		{
			ushort result = 0;
			int[] array = new int[cards.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = cards[i].GetPokerEvaluationValue();
			}
			if (cards.Count == 5)
			{
				result = PokerLib.Eval5Hand(array);
			}
			else if (cards.Count == 7)
			{
				result = PokerLib.Eval7Hand(array);
			}
			else
			{
				Debug.LogError("Currently we can only evaluate five or seven card hands.");
			}
			return result;
		}

		// Token: 0x06007DAC RID: 32172 RVA: 0x002C4500 File Offset: 0x002C2700
		public int GetCurrentMinRaise(CardPlayerData playerData)
		{
			return Mathf.Max(10, this.GetCurrentBet() - playerData.betThisTurn + this.BiggestRaiseThisTurn);
		}

		// Token: 0x06007DAD RID: 32173 RVA: 0x002C4520 File Offset: 0x002C2720
		public override List<PlayingCard> GetTableCards()
		{
			return this.communityCards;
		}

		// Token: 0x06007DAE RID: 32174 RVA: 0x002C4528 File Offset: 0x002C2728
		public void InputsToList(int availableInputs, List<TexasHoldEmController.PokerInputOption> result)
		{
			foreach (TexasHoldEmController.PokerInputOption pokerInputOption in (TexasHoldEmController.PokerInputOption[])Enum.GetValues(typeof(TexasHoldEmController.PokerInputOption)))
			{
				if (pokerInputOption != TexasHoldEmController.PokerInputOption.None && (availableInputs & (int)pokerInputOption) == (int)pokerInputOption)
				{
					result.Add(pokerInputOption);
				}
			}
		}

		// Token: 0x06007DAF RID: 32175 RVA: 0x002C456C File Offset: 0x002C276C
		protected override CardPlayerData GetNewCardPlayerData(int mountIndex)
		{
			if (base.IsServer)
			{
				return new CardPlayerData(base.ScrapItemID, new Func<int, global::StorageContainer>(base.Owner.GetPlayerStorage), mountIndex, base.IsServer);
			}
			return new CardPlayerData(mountIndex, base.IsServer);
		}

		// Token: 0x06007DB0 RID: 32176 RVA: 0x002C45A8 File Offset: 0x002C27A8
		public override void Save(CardGame syncData)
		{
			base.Save(syncData);
			syncData.texasHoldEm = Pool.Get<CardGame.TexasHoldEm>();
			syncData.texasHoldEm.dealerIndex = this.dealerIndex;
			syncData.texasHoldEm.communityCards = Pool.Get<List<int>>();
			syncData.texasHoldEm.biggestRaiseThisTurn = this.BiggestRaiseThisTurn;
			syncData.lastActionId = (int)this.LastAction;
			syncData.lastActionTarget = this.LastActionTarget;
			syncData.lastActionValue = this.LastActionValue;
			foreach (PlayingCard playingCard in this.communityCards)
			{
				syncData.texasHoldEm.communityCards.Add(playingCard.GetIndex());
			}
			this.ClearLastAction();
		}

		// Token: 0x06007DB1 RID: 32177 RVA: 0x002C4678 File Offset: 0x002C2878
		protected override void SubStartRound()
		{
			this.communityCards.Clear();
			this.deck = new StackOfCards(1);
			this.BiggestRaiseThisTurn = 0;
			this.ClearLastAction();
			this.IncrementDealer();
			this.DealHoleCards();
			this.activePlayerIndex = this.GetFirstPlayerRelIndex(true);
			base.ServerPlaySound(global::CardGameSounds.SoundType.Shuffle);
			CardPlayerData cardPlayerData;
			base.TryGetActivePlayer(out cardPlayerData);
			cardPlayerData.availableInputs = this.GetAvailableInputsForPlayer(cardPlayerData);
			if ((cardPlayerData.availableInputs & 32) == 32)
			{
				base.ReceivedInputFromPlayer(cardPlayerData, 32, false, 5, false);
			}
			else
			{
				base.ReceivedInputFromPlayer(cardPlayerData, 4, false, 5, false);
			}
			base.TryGetActivePlayer(out cardPlayerData);
			cardPlayerData.availableInputs = this.GetAvailableInputsForPlayer(cardPlayerData);
			if ((cardPlayerData.availableInputs & 16) == 16)
			{
				base.ReceivedInputFromPlayer(cardPlayerData, 16, false, 10, false);
				return;
			}
			base.ReceivedInputFromPlayer(cardPlayerData, 4, false, 10, false);
		}

		// Token: 0x06007DB2 RID: 32178 RVA: 0x002C4744 File Offset: 0x002C2944
		protected override void SubEndRound()
		{
			int num = 0;
			List<CardPlayerData> list = Pool.Get<List<CardPlayerData>>();
			foreach (CardPlayerData cardPlayerData in base.PlayerData)
			{
				if (cardPlayerData.betThisRound > 0)
				{
					list.Add(cardPlayerData);
				}
				if (cardPlayerData.HasUserInCurrentRound)
				{
					num++;
				}
			}
			if (list.Count == 0)
			{
				base.Owner.GetPot().inventory.Clear();
				return;
			}
			bool flag = num > 1;
			int num2 = base.GetScrapInPot();
			foreach (CardPlayerData cardPlayerData2 in base.PlayerData)
			{
				if (cardPlayerData2.HasUserInGame)
				{
					num2 -= cardPlayerData2.betThisRound;
				}
			}
			bool flag2 = true;
			foreach (CardPlayerData cardPlayerData3 in base.PlayerData)
			{
				cardPlayerData3.remainingToPayOut = cardPlayerData3.betThisRound;
			}
			while (list.Count > 1)
			{
				int num3 = int.MaxValue;
				int num4 = 0;
				foreach (CardPlayerData cardPlayerData4 in base.PlayerData)
				{
					if (cardPlayerData4.betThisRound > 0)
					{
						if (cardPlayerData4.betThisRound < num3)
						{
							num3 = cardPlayerData4.betThisRound;
						}
						num4++;
					}
				}
				int num5 = num3 * num4;
				foreach (CardPlayerData cardPlayerData5 in list)
				{
					cardPlayerData5.betThisRound -= num3;
				}
				int num6 = int.MaxValue;
				foreach (CardPlayerData cardPlayerData6 in base.PlayersInRound())
				{
					if (cardPlayerData6.finalScore < num6)
					{
						num6 = cardPlayerData6.finalScore;
					}
				}
				if (flag2)
				{
					base.resultInfo.winningScore = num6;
				}
				int num7 = 0;
				using (IEnumerator<CardPlayerData> enumerator2 = base.PlayersInRound().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.finalScore == num6)
						{
							num7++;
						}
					}
				}
				int num8 = Mathf.CeilToInt((float)(num5 + num2) / (float)num7);
				num2 = 0;
				foreach (CardPlayerData cardPlayerData7 in base.PlayersInRound())
				{
					if (cardPlayerData7.finalScore == num6)
					{
						if (flag)
						{
							cardPlayerData7.EnableSendingCards();
						}
						base.PayOutFromPot(cardPlayerData7, num8);
						TexasHoldEmController.PokerRoundResult resultCode = flag2 ? TexasHoldEmController.PokerRoundResult.PrimaryWinner : TexasHoldEmController.PokerRoundResult.SecondaryWinner;
						this.AddRoundResult(cardPlayerData7, num8, (int)resultCode);
					}
				}
				for (int j = list.Count - 1; j >= 0; j--)
				{
					if (list[j].betThisRound == 0)
					{
						list.RemoveAt(j);
					}
				}
				flag2 = false;
			}
			if (list.Count == 1)
			{
				int num9 = list[0].betThisRound + num2;
				num2 = 0;
				base.PayOutFromPot(list[0], num9);
				TexasHoldEmController.PokerRoundResult resultCode2 = (base.resultInfo.results.Count == 0) ? TexasHoldEmController.PokerRoundResult.PrimaryWinner : TexasHoldEmController.PokerRoundResult.SecondaryWinner;
				this.AddRoundResult(list[0], num9, (int)resultCode2);
			}
			base.Owner.ClientRPC(global::RpcTarget.NetworkGroup("OnResultsDeclared"), base.resultInfo);
			global::StorageContainer pot = base.Owner.GetPot();
			int amount = pot.inventory.GetAmount(base.ScrapItemID, true);
			if (amount > 0)
			{
				Debug.LogError(string.Format("{0}: Something went wrong in the winner calculation. Pot still has {1} scrap left over after payouts. Expected 0. Clearing it.", base.GetType().Name, amount));
				pot.inventory.Clear();
			}
			Pool.FreeUnmanaged<CardPlayerData>(ref list);
		}

		// Token: 0x06007DB3 RID: 32179 RVA: 0x002C4B08 File Offset: 0x002C2D08
		protected override void AddRoundResult(CardPlayerData pData, int winnings, int winState)
		{
			base.AddRoundResult(pData, winnings, winState);
			if (GameInfo.HasAchievements)
			{
				global::BasePlayer basePlayer = base.Owner.IDToPlayer(pData.UserID);
				if (basePlayer != null)
				{
					basePlayer.stats.Add("won_hand_texas_holdem", 1, global::Stats.Steam);
					basePlayer.stats.Save(true);
				}
			}
		}

		// Token: 0x06007DB4 RID: 32180 RVA: 0x002C4B60 File Offset: 0x002C2D60
		protected override void SubEndGameplay()
		{
			this.communityCards.Clear();
		}

		// Token: 0x06007DB5 RID: 32181 RVA: 0x002C4B70 File Offset: 0x002C2D70
		private void IncrementDealer()
		{
			int num = base.NumPlayersInGame();
			if (num == 0)
			{
				this.dealerIndex = 0;
				return;
			}
			this.dealerIndex = Mathf.Clamp(this.dealerIndex, 0, num - 1);
			int num2 = this.dealerIndex + 1;
			this.dealerIndex = num2;
			this.dealerIndex = num2 % num;
		}

		// Token: 0x06007DB6 RID: 32182 RVA: 0x002C4BC0 File Offset: 0x002C2DC0
		private void DealHoleCards()
		{
			for (int i = 0; i < 2; i++)
			{
				foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
				{
					PlayingCard item;
					if (this.deck.TryTakeCard(out item))
					{
						cardPlayerData.Cards.Add(item);
					}
					else
					{
						Debug.LogError(base.GetType().Name + ": No more cards in the deck to deal!");
					}
				}
			}
			base.SyncAllLocalPlayerCards();
		}

		// Token: 0x06007DB7 RID: 32183 RVA: 0x002C4C50 File Offset: 0x002C2E50
		private bool DealCommunityCards()
		{
			if (!base.HasActiveRound)
			{
				return false;
			}
			if (this.communityCards.Count == 0)
			{
				for (int i = 0; i < 3; i++)
				{
					PlayingCard item;
					if (this.deck.TryTakeCard(out item))
					{
						this.communityCards.Add(item);
					}
				}
				base.ServerPlaySound(global::CardGameSounds.SoundType.Draw);
				return true;
			}
			if (this.communityCards.Count == 3 || this.communityCards.Count == 4)
			{
				PlayingCard item2;
				if (this.deck.TryTakeCard(out item2))
				{
					this.communityCards.Add(item2);
				}
				base.ServerPlaySound(global::CardGameSounds.SoundType.Draw);
				return true;
			}
			return false;
		}

		// Token: 0x06007DB8 RID: 32184 RVA: 0x002C4CE8 File Offset: 0x002C2EE8
		private void ClearLastAction()
		{
			this.LastAction = TexasHoldEmController.PokerInputOption.None;
			this.LastActionTarget = 0UL;
			this.LastActionValue = 0;
		}

		// Token: 0x06007DB9 RID: 32185 RVA: 0x002C4D00 File Offset: 0x002C2F00
		protected override void OnTurnTimeout(CardPlayerData pData)
		{
			CardPlayerData cardPlayerData;
			if (base.TryGetActivePlayer(out cardPlayerData) && cardPlayerData == pData)
			{
				base.ReceivedInputFromPlayer(cardPlayerData, 1, true, 0, false);
			}
		}

		// Token: 0x06007DBA RID: 32186 RVA: 0x002C4D28 File Offset: 0x002C2F28
		protected override void SubReceivedInputFromPlayer(CardPlayerData playerData, int input, int value, bool countAsAction)
		{
			if (!Enum.IsDefined(typeof(TexasHoldEmController.PokerInputOption), input))
			{
				return;
			}
			if (!base.HasActiveRound)
			{
				if (input == 64)
				{
					playerData.EnableSendingCards();
					playerData.availableInputs = this.GetAvailableInputsForPlayer(playerData);
					base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
				this.LastActionTarget = playerData.UserID;
				this.LastAction = (TexasHoldEmController.PokerInputOption)input;
				this.LastActionValue = 0;
				return;
			}
			CardPlayerData cardPlayerData;
			if (!base.TryGetActivePlayer(out cardPlayerData))
			{
				return;
			}
			if (cardPlayerData != playerData)
			{
				return;
			}
			bool flag = false;
			if ((playerData.availableInputs & input) != input)
			{
				return;
			}
			if (input <= 8)
			{
				switch (input)
				{
				case 1:
					playerData.LeaveCurrentRound(false, true);
					flag = true;
					this.LastActionValue = 0;
					break;
				case 2:
				{
					int currentBet = this.GetCurrentBet();
					int num = base.TryAddBet(playerData, currentBet - playerData.betThisTurn);
					this.LastActionValue = num;
					break;
				}
				case 3:
					break;
				case 4:
				{
					int currentBet = this.GetCurrentBet();
					int num = base.GoAllIn(playerData);
					this.BiggestRaiseThisTurn = Mathf.Max(this.BiggestRaiseThisTurn, num - currentBet);
					this.LastActionValue = num;
					break;
				}
				default:
					if (input == 8)
					{
						this.LastActionValue = 0;
					}
					break;
				}
			}
			else if (input == 16 || input == 32)
			{
				int currentBet = this.GetCurrentBet();
				int biggestRaiseThisTurn = this.BiggestRaiseThisTurn;
				if (playerData.betThisTurn + value < currentBet + biggestRaiseThisTurn)
				{
					value = currentBet + biggestRaiseThisTurn - playerData.betThisTurn;
				}
				int num = base.TryAddBet(playerData, value);
				this.BiggestRaiseThisTurn = Mathf.Max(this.BiggestRaiseThisTurn, num - currentBet);
				this.LastActionValue = num;
			}
			if (countAsAction && input != 0)
			{
				playerData.SetHasCompletedTurn(true);
			}
			this.LastActionTarget = playerData.UserID;
			this.LastAction = (TexasHoldEmController.PokerInputOption)input;
			if (flag && base.NumPlayersInCurrentRound() == 1)
			{
				base.EndRoundWithDelay();
				return;
			}
			int startIndex = this.activePlayerIndex;
			if (flag)
			{
				if (this.activePlayerIndex > base.NumPlayersInCurrentRound() - 1)
				{
					startIndex = 0;
				}
			}
			else
			{
				startIndex = (this.activePlayerIndex + 1) % base.NumPlayersInCurrentRound();
			}
			if (this.ShouldEndCycle())
			{
				this.EndCycle();
				return;
			}
			CardPlayerData pData;
			if (base.TryMoveToNextPlayerWithInputs(startIndex, out pData))
			{
				base.StartTurnTimer(pData, this.MaxTurnTime);
				base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				return;
			}
			this.EndCycle();
		}

		// Token: 0x06007DBB RID: 32187 RVA: 0x002C4F54 File Offset: 0x002C3154
		protected override void StartNextCycle()
		{
			base.StartNextCycle();
			int num = this.GetFirstPlayerRelIndex(false);
			int num2 = base.NumPlayersInGame();
			int num3 = 0;
			CardPlayerData cardPlayerData;
			while (!base.ToCardPlayerData(num, true, out cardPlayerData) || !cardPlayerData.HasUserInCurrentRound)
			{
				num = (num + 1) % num2;
				num3++;
				if (num3 > num2)
				{
					Debug.LogError(base.GetType().Name + ": This should never happen. Ended turn with no players in game?.");
					base.EndRoundWithDelay();
					return;
				}
			}
			int num4 = base.GameToRoundIndex(num);
			if (num4 < 0 || num4 > base.NumPlayersInCurrentRound())
			{
				Debug.LogError(string.Format("StartNextCycle NewActiveIndex is out of range: {0}. Clamping it to between 0 and {1}.", num4, base.NumPlayersInCurrentRound()));
				num4 = Mathf.Clamp(num4, 0, base.NumPlayersInCurrentRound());
			}
			int startIndex = num4;
			if (this.ShouldEndCycle())
			{
				this.EndCycle();
				return;
			}
			CardPlayerData pData;
			if (base.TryMoveToNextPlayerWithInputs(startIndex, out pData))
			{
				base.StartTurnTimer(pData, this.MaxTurnTime);
				base.UpdateAllAvailableInputs();
				base.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				return;
			}
			this.EndCycle();
		}

		// Token: 0x06007DBC RID: 32188 RVA: 0x002C504C File Offset: 0x002C324C
		protected override bool ShouldEndCycle()
		{
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				if (cardPlayerData.GetScrapAmount() > 0 && (cardPlayerData.betThisTurn != this.GetCurrentBet() || !cardPlayerData.hasCompletedTurn))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06007DBD RID: 32189 RVA: 0x002C50B8 File Offset: 0x002C32B8
		protected override void EndCycle()
		{
			CardPlayerData[] playerData = base.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				playerData[i].SetHasCompletedTurn(false);
			}
			this.BiggestRaiseThisTurn = 0;
			if (this.DealCommunityCards())
			{
				base.QueueNextCycleInvoke();
				return;
			}
			foreach (CardPlayerData cardPlayerData in base.PlayersInRound())
			{
				List<PlayingCard> list = Pool.Get<List<PlayingCard>>();
				list.AddRange(cardPlayerData.Cards);
				list.AddRange(this.communityCards);
				ushort finalScore = TexasHoldEmController.EvaluatePokerHand(list);
				Pool.FreeUnmanaged<PlayingCard>(ref list);
				cardPlayerData.finalScore = (int)finalScore;
			}
			base.EndRoundWithDelay();
		}

		// Token: 0x06007DBE RID: 32190 RVA: 0x002C5174 File Offset: 0x002C3374
		protected override int GetAvailableInputsForPlayer(CardPlayerData playerData)
		{
			TexasHoldEmController.PokerInputOption pokerInputOption = TexasHoldEmController.PokerInputOption.None;
			if (playerData == null || this.isWaitingBetweenTurns)
			{
				return (int)pokerInputOption;
			}
			if (!base.HasActiveRound)
			{
				if (!playerData.LeftRoundEarly && playerData.Cards.Count > 0 && !playerData.SendCardDetails)
				{
					pokerInputOption |= TexasHoldEmController.PokerInputOption.RevealHand;
				}
				return (int)pokerInputOption;
			}
			CardPlayerData cardPlayerData;
			if (!base.TryGetActivePlayer(out cardPlayerData) || playerData != cardPlayerData)
			{
				return (int)pokerInputOption;
			}
			int scrapAmount = playerData.GetScrapAmount();
			if (scrapAmount > 0)
			{
				int scrapInPot = base.GetScrapInPot();
				int currentBet = this.GetCurrentBet();
				bool flag = this.AnyoneElseCanBetMore(playerData);
				if (scrapInPot == 0 || flag || playerData.betThisTurn + scrapAmount <= currentBet)
				{
					pokerInputOption |= TexasHoldEmController.PokerInputOption.AllIn;
				}
				if (playerData.betThisTurn >= currentBet)
				{
					pokerInputOption |= TexasHoldEmController.PokerInputOption.Check;
				}
				pokerInputOption |= TexasHoldEmController.PokerInputOption.Fold;
				if (currentBet > playerData.betThisTurn && scrapAmount >= currentBet - playerData.betThisTurn)
				{
					pokerInputOption |= TexasHoldEmController.PokerInputOption.Call;
				}
				if (scrapAmount >= this.GetCurrentMinRaise(playerData) && (scrapInPot == 0 || flag))
				{
					if (this.BiggestRaiseThisTurn == 0)
					{
						pokerInputOption |= TexasHoldEmController.PokerInputOption.Bet;
					}
					else
					{
						pokerInputOption |= TexasHoldEmController.PokerInputOption.Raise;
					}
				}
			}
			return (int)pokerInputOption;
		}

		// Token: 0x06007DBF RID: 32191 RVA: 0x002C5260 File Offset: 0x002C3460
		protected override void HandlePlayerLeavingTable(CardPlayerData pData)
		{
			CardPlayerData cardPlayerData;
			if (base.TryGetActivePlayer(out cardPlayerData))
			{
				if (pData == cardPlayerData)
				{
					base.ReceivedInputFromPlayer(pData, 1, true, 0, false);
					return;
				}
				if (pData.HasUserInCurrentRound && pData.mountIndex < cardPlayerData.mountIndex && this.activePlayerIndex > 0)
				{
					this.activePlayerIndex--;
				}
			}
		}

		// Token: 0x06007DC0 RID: 32192 RVA: 0x002C52B4 File Offset: 0x002C34B4
		private bool AnyoneElseCanBetMore(CardPlayerData excluding)
		{
			foreach (CardPlayerData cardPlayerData in base.PlayerData)
			{
				if (cardPlayerData != excluding && cardPlayerData.GetScrapAmount() > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04007836 RID: 30774
		public List<PlayingCard> communityCards = new List<PlayingCard>();

		// Token: 0x04007837 RID: 30775
		public const int SMALL_BLIND = 5;

		// Token: 0x04007838 RID: 30776
		public const int BIG_BLIND = 10;

		// Token: 0x04007839 RID: 30777
		public const string WON_HAND_STAT = "won_hand_texas_holdem";

		// Token: 0x0400783E RID: 30782
		private int dealerIndex;

		// Token: 0x0400783F RID: 30783
		private StackOfCards deck = new StackOfCards(1);

		// Token: 0x02001605 RID: 5637
		[Flags]
		public enum PokerInputOption
		{
			// Token: 0x04007841 RID: 30785
			None = 0,
			// Token: 0x04007842 RID: 30786
			Fold = 1,
			// Token: 0x04007843 RID: 30787
			Call = 2,
			// Token: 0x04007844 RID: 30788
			AllIn = 4,
			// Token: 0x04007845 RID: 30789
			Check = 8,
			// Token: 0x04007846 RID: 30790
			Raise = 16,
			// Token: 0x04007847 RID: 30791
			Bet = 32,
			// Token: 0x04007848 RID: 30792
			RevealHand = 64
		}

		// Token: 0x02001606 RID: 5638
		public enum PokerRoundResult
		{
			// Token: 0x0400784A RID: 30794
			Loss,
			// Token: 0x0400784B RID: 30795
			PrimaryWinner,
			// Token: 0x0400784C RID: 30796
			SecondaryWinner
		}
	}
}
