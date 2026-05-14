using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x02001600 RID: 5632
	public class StackOfCards
	{
		// Token: 0x06007D89 RID: 32137 RVA: 0x002C3F90 File Offset: 0x002C2190
		public StackOfCards(int numDecks)
		{
			this.cards = new List<PlayingCard>(52 * numDecks);
			for (int i = 0; i < numDecks; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					for (int k = 0; k < 13; k++)
					{
						this.cards.Add(PlayingCard.GetCard(j, k));
					}
				}
			}
			this.ShuffleDeck();
		}

		// Token: 0x06007D8A RID: 32138 RVA: 0x002C3FF0 File Offset: 0x002C21F0
		public bool TryTakeCard(out PlayingCard card)
		{
			if (this.cards.Count == 0)
			{
				card = null;
				return false;
			}
			card = this.cards[this.cards.Count - 1];
			this.cards.RemoveAt(this.cards.Count - 1);
			return true;
		}

		// Token: 0x06007D8B RID: 32139 RVA: 0x002C4044 File Offset: 0x002C2244
		public void AddCard(PlayingCard card)
		{
			this.cards.Insert(0, card);
		}

		// Token: 0x06007D8C RID: 32140 RVA: 0x002C4054 File Offset: 0x002C2254
		public void ShuffleDeck()
		{
			int i = this.cards.Count;
			while (i > 1)
			{
				i--;
				int num = UnityEngine.Random.Range(0, i);
				List<PlayingCard> list = this.cards;
				int index = num;
				List<PlayingCard> list2 = this.cards;
				int index2 = i;
				PlayingCard value = this.cards[i];
				PlayingCard value2 = this.cards[num];
				list[index] = value;
				list2[index2] = value2;
			}
		}

		// Token: 0x06007D8D RID: 32141 RVA: 0x002C40C8 File Offset: 0x002C22C8
		public void Print()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Cards in the deck: ");
			foreach (PlayingCard playingCard in this.cards)
			{
				stringBuilder.AppendLine(playingCard.Rank.ToString() + " of " + playingCard.Suit.ToString());
			}
			Debug.Log(stringBuilder.ToString());
		}

		// Token: 0x0400781D RID: 30749
		private readonly List<PlayingCard> cards;
	}
}
