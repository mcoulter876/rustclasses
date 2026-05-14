using System;
using PokerEvaluator;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x02001603 RID: 5635
	public class PlayingCard
	{
		// Token: 0x06007D8E RID: 32142 RVA: 0x002C4164 File Offset: 0x002C2364
		private PlayingCard(Suit suit, Rank rank)
		{
			this.IsUnknownCard = false;
			this.Suit = suit;
			this.Rank = rank;
		}

		// Token: 0x06007D8F RID: 32143 RVA: 0x002C4184 File Offset: 0x002C2384
		private PlayingCard()
		{
			this.IsUnknownCard = true;
			this.Suit = Suit.Spades;
			this.Rank = Rank.Two;
		}

		// Token: 0x06007D90 RID: 32144 RVA: 0x002C41A4 File Offset: 0x002C23A4
		public static PlayingCard GetCard(Suit suit, Rank rank)
		{
			return PlayingCard.GetCard((int)suit, (int)rank);
		}

		// Token: 0x06007D91 RID: 32145 RVA: 0x002C41B0 File Offset: 0x002C23B0
		public static PlayingCard GetCard(int suit, int rank)
		{
			return PlayingCard.cards[suit * 13 + rank];
		}

		// Token: 0x06007D92 RID: 32146 RVA: 0x002C41C0 File Offset: 0x002C23C0
		public static PlayingCard GetCard(int index)
		{
			if (index == -1)
			{
				return PlayingCard.unknownCard;
			}
			return PlayingCard.cards[index];
		}

		// Token: 0x06007D93 RID: 32147 RVA: 0x002C41D4 File Offset: 0x002C23D4
		public int GetIndex()
		{
			if (this.IsUnknownCard)
			{
				return -1;
			}
			return PlayingCard.GetIndex(this.Suit, this.Rank);
		}

		// Token: 0x06007D94 RID: 32148 RVA: 0x002C41F4 File Offset: 0x002C23F4
		public static int GetIndex(Suit suit, Rank rank)
		{
			return (int)(suit * (Suit)13 + (int)rank);
		}

		// Token: 0x06007D95 RID: 32149 RVA: 0x002C41FC File Offset: 0x002C23FC
		public int GetPokerEvaluationValue()
		{
			if (this.IsUnknownCard)
			{
				Debug.LogWarning(base.GetType().Name + ": Called GetPokerEvaluationValue on unknown card.");
			}
			return Arrays.primes[(int)this.Rank] | (int)((int)this.Rank << 8) | this.GetPokerSuitCode() | 1 << (int)(16 + this.Rank);
		}

		// Token: 0x06007D96 RID: 32150 RVA: 0x002C4258 File Offset: 0x002C2458
		private int GetPokerSuitCode()
		{
			if (this.IsUnknownCard)
			{
				Debug.LogWarning(base.GetType().Name + ": Called GetPokerSuitCode on unknown card.");
			}
			switch (this.Suit)
			{
			case Suit.Spades:
				return 4096;
			case Suit.Hearts:
				return 8192;
			case Suit.Diamonds:
				return 16384;
			case Suit.Clubs:
				return 32768;
			default:
				return 4096;
			}
		}

		// Token: 0x06007D97 RID: 32151 RVA: 0x002C42C4 File Offset: 0x002C24C4
		private static PlayingCard[] GenerateAllCards()
		{
			PlayingCard[] array = new PlayingCard[52];
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 13; j++)
				{
					array[i * 13 + j] = new PlayingCard((Suit)i, (Rank)j);
				}
			}
			return array;
		}

		// Token: 0x04007831 RID: 30769
		public readonly bool IsUnknownCard;

		// Token: 0x04007832 RID: 30770
		public readonly Suit Suit;

		// Token: 0x04007833 RID: 30771
		public readonly Rank Rank;

		// Token: 0x04007834 RID: 30772
		public static PlayingCard[] cards = PlayingCard.GenerateAllCards();

		// Token: 0x04007835 RID: 30773
		public static PlayingCard unknownCard = new PlayingCard();
	}
}
