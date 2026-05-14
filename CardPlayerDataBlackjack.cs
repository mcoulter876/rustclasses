using System;
using System.Collections.Generic;
using ProtoBuf;

namespace Facepunch.CardGames
{
	// Token: 0x020015FF RID: 5631
	public class CardPlayerDataBlackjack : CardPlayerData
	{
		// Token: 0x06007D7E RID: 32126 RVA: 0x002C3D50 File Offset: 0x002C1F50
		public CardPlayerDataBlackjack(int mountIndex, bool isServer) : base(mountIndex, isServer)
		{
			this.SplitCards = Pool.Get<List<PlayingCard>>();
		}

		// Token: 0x06007D7F RID: 32127 RVA: 0x002C3D68 File Offset: 0x002C1F68
		public CardPlayerDataBlackjack(int scrapItemID, Func<int, global::StorageContainer> getStorage, int mountIndex, bool isServer) : base(scrapItemID, getStorage, mountIndex, isServer)
		{
			this.SplitCards = Pool.Get<List<PlayingCard>>();
		}

		// Token: 0x06007D80 RID: 32128 RVA: 0x002C3D80 File Offset: 0x002C1F80
		public override void Dispose()
		{
			base.Dispose();
			Pool.FreeUnmanaged<PlayingCard>(ref this.SplitCards);
		}

		// Token: 0x06007D81 RID: 32129 RVA: 0x002C3D94 File Offset: 0x002C1F94
		public override int GetTotalBetThisRound()
		{
			return this.betThisRound + this.splitBetThisRound + this.insuranceBetThisRound;
		}

		// Token: 0x06007D82 RID: 32130 RVA: 0x002C3DAC File Offset: 0x002C1FAC
		public override List<PlayingCard> GetSecondaryCards()
		{
			return this.SplitCards;
		}

		// Token: 0x06007D83 RID: 32131 RVA: 0x002C3DB4 File Offset: 0x002C1FB4
		protected override void ClearPerRoundData()
		{
			base.ClearPerRoundData();
			this.SplitCards.Clear();
			this.splitBetThisRound = 0;
			this.insuranceBetThisRound = 0;
			this.playingSplitCards = false;
		}

		// Token: 0x06007D84 RID: 32132 RVA: 0x002C3DDC File Offset: 0x002C1FDC
		public override void LeaveCurrentRound(bool clearBets, bool leftRoundEarly)
		{
			if (!base.HasUserInCurrentRound)
			{
				return;
			}
			if (clearBets)
			{
				this.splitBetThisRound = 0;
				this.insuranceBetThisRound = 0;
			}
			base.LeaveCurrentRound(clearBets, leftRoundEarly);
		}

		// Token: 0x06007D85 RID: 32133 RVA: 0x002C3E00 File Offset: 0x002C2000
		public override void LeaveGame()
		{
			base.LeaveGame();
			if (!base.HasUserInGame)
			{
				return;
			}
			this.SplitCards.Clear();
		}

		// Token: 0x06007D86 RID: 32134 RVA: 0x002C3E1C File Offset: 0x002C201C
		public override void Save(CardGame syncData)
		{
			base.Save(syncData);
			CardGame.BlackjackCardPlayer blackjackCardPlayer = Pool.Get<CardGame.BlackjackCardPlayer>();
			blackjackCardPlayer.splitCards = Pool.Get<List<int>>();
			foreach (PlayingCard playingCard in this.SplitCards)
			{
				blackjackCardPlayer.splitCards.Add(base.SendCardDetails ? playingCard.GetIndex() : -1);
			}
			blackjackCardPlayer.splitBetThisRound = this.splitBetThisRound;
			blackjackCardPlayer.insuranceBetThisRound = this.insuranceBetThisRound;
			blackjackCardPlayer.playingSplitCards = this.playingSplitCards;
			if (syncData.blackjack.players == null)
			{
				syncData.blackjack.players = Pool.Get<List<CardGame.BlackjackCardPlayer>>();
			}
			syncData.blackjack.players.Add(blackjackCardPlayer);
		}

		// Token: 0x06007D87 RID: 32135 RVA: 0x002C3EF0 File Offset: 0x002C20F0
		public bool TrySwitchToSplitHand()
		{
			if (this.SplitCards.Count > 0 && !this.playingSplitCards)
			{
				this.SwapSplitCardsWithMain();
				this.playingSplitCards = true;
				return true;
			}
			return false;
		}

		// Token: 0x06007D88 RID: 32136 RVA: 0x002C3F18 File Offset: 0x002C2118
		private void SwapSplitCardsWithMain()
		{
			List<PlayingCard> list = Pool.Get<List<PlayingCard>>();
			list.AddRange(this.Cards);
			this.Cards.Clear();
			this.Cards.AddRange(this.SplitCards);
			this.SplitCards.Clear();
			this.SplitCards.AddRange(list);
			Pool.FreeUnmanaged<PlayingCard>(ref list);
			int betThisRound = this.betThisRound;
			int betThisRound2 = this.splitBetThisRound;
			this.splitBetThisRound = betThisRound;
			this.betThisRound = betThisRound2;
		}

		// Token: 0x04007819 RID: 30745
		public List<PlayingCard> SplitCards;

		// Token: 0x0400781A RID: 30746
		public int splitBetThisRound;

		// Token: 0x0400781B RID: 30747
		public int insuranceBetThisRound;

		// Token: 0x0400781C RID: 30748
		public bool playingSplitCards;
	}
}
