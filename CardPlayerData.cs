using System;
using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x020015FD RID: 5629
	public class CardPlayerData : IDisposable
	{
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06007D57 RID: 32087 RVA: 0x002C3838 File Offset: 0x002C1A38
		// (set) Token: 0x06007D58 RID: 32088 RVA: 0x002C3840 File Offset: 0x002C1A40
		public ulong UserID { get; set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06007D59 RID: 32089 RVA: 0x002C384C File Offset: 0x002C1A4C
		// (set) Token: 0x06007D5A RID: 32090 RVA: 0x002C3854 File Offset: 0x002C1A54
		public CardPlayerData.CardPlayerState State { get; set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06007D5B RID: 32091 RVA: 0x002C3860 File Offset: 0x002C1A60
		public bool HasUser
		{
			get
			{
				return this.State >= CardPlayerData.CardPlayerState.WantsToPlay;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06007D5C RID: 32092 RVA: 0x002C3870 File Offset: 0x002C1A70
		public bool HasUserInGame
		{
			get
			{
				return this.State >= CardPlayerData.CardPlayerState.InGame;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06007D5D RID: 32093 RVA: 0x002C3880 File Offset: 0x002C1A80
		public bool HasUserInCurrentRound
		{
			get
			{
				return this.State == CardPlayerData.CardPlayerState.InCurrentRound;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06007D5E RID: 32094 RVA: 0x002C388C File Offset: 0x002C1A8C
		public bool HasAvailableInputs
		{
			get
			{
				return this.availableInputs > 0;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06007D5F RID: 32095 RVA: 0x002C3898 File Offset: 0x002C1A98
		public bool AllCardsAreKnown
		{
			get
			{
				if (this.Cards.Count == 0)
				{
					return false;
				}
				using (List<PlayingCard>.Enumerator enumerator = this.Cards.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsUnknownCard)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06007D60 RID: 32096 RVA: 0x002C3900 File Offset: 0x002C1B00
		private bool IsClient
		{
			get
			{
				return !this.isServer;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06007D61 RID: 32097 RVA: 0x002C390C File Offset: 0x002C1B0C
		// (set) Token: 0x06007D62 RID: 32098 RVA: 0x002C3914 File Offset: 0x002C1B14
		public bool LeftRoundEarly { get; set; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06007D63 RID: 32099 RVA: 0x002C3920 File Offset: 0x002C1B20
		// (set) Token: 0x06007D64 RID: 32100 RVA: 0x002C3928 File Offset: 0x002C1B28
		public bool SendCardDetails { get; set; }

		// Token: 0x06007D65 RID: 32101 RVA: 0x002C3934 File Offset: 0x002C1B34
		public CardPlayerData(int mountIndex, bool isServer)
		{
			this.isServer = isServer;
			this.mountIndex = mountIndex;
			this.Cards = Pool.Get<List<PlayingCard>>();
		}

		// Token: 0x06007D66 RID: 32102 RVA: 0x002C3958 File Offset: 0x002C1B58
		public CardPlayerData(int scrapItemID, Func<int, global::StorageContainer> getStorage, int mountIndex, bool isServer) : this(mountIndex, isServer)
		{
			this.scrapItemID = scrapItemID;
			this.getStorage = getStorage;
		}

		// Token: 0x06007D67 RID: 32103 RVA: 0x002C3974 File Offset: 0x002C1B74
		public virtual void Dispose()
		{
			Pool.FreeUnmanaged<PlayingCard>(ref this.Cards);
			if (this.isServer)
			{
				this.CancelTurnTimer();
			}
		}

		// Token: 0x06007D68 RID: 32104 RVA: 0x002C3990 File Offset: 0x002C1B90
		public int GetScrapAmount()
		{
			if (this.isServer)
			{
				global::StorageContainer storage = this.GetStorage();
				if (storage != null)
				{
					return storage.inventory.GetAmount(this.scrapItemID, true);
				}
				Debug.LogError(base.GetType().Name + ": Couldn't get player storage.");
			}
			return 0;
		}

		// Token: 0x06007D69 RID: 32105 RVA: 0x002C39E4 File Offset: 0x002C1BE4
		public virtual int GetTotalBetThisRound()
		{
			return this.betThisRound;
		}

		// Token: 0x06007D6A RID: 32106 RVA: 0x002C39EC File Offset: 0x002C1BEC
		public virtual List<PlayingCard> GetMainCards()
		{
			return this.Cards;
		}

		// Token: 0x06007D6B RID: 32107 RVA: 0x002C39F4 File Offset: 0x002C1BF4
		public virtual List<PlayingCard> GetSecondaryCards()
		{
			return null;
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06007D6C RID: 32108 RVA: 0x002C39F8 File Offset: 0x002C1BF8
		// (set) Token: 0x06007D6D RID: 32109 RVA: 0x002C3A00 File Offset: 0x002C1C00
		public bool hasCompletedTurn { get; private set; }

		// Token: 0x06007D6E RID: 32110 RVA: 0x002C3A0C File Offset: 0x002C1C0C
		public void SetHasCompletedTurn(bool hasActed)
		{
			this.hasCompletedTurn = hasActed;
			if (!hasActed)
			{
				this.betThisTurn = 0;
			}
		}

		// Token: 0x06007D6F RID: 32111 RVA: 0x002C3A20 File Offset: 0x002C1C20
		public bool HasBeenIdleFor(int seconds)
		{
			return this.HasUserInGame && Time.unscaledTime > this.lastActionTime + (float)seconds;
		}

		// Token: 0x06007D70 RID: 32112 RVA: 0x002C3A3C File Offset: 0x002C1C3C
		public global::StorageContainer GetStorage()
		{
			return this.getStorage(this.mountIndex);
		}

		// Token: 0x06007D71 RID: 32113 RVA: 0x002C3A50 File Offset: 0x002C1C50
		public void AddUser(ulong userID)
		{
			this.ClearAllData();
			this.UserID = userID;
			this.State = CardPlayerData.CardPlayerState.WantsToPlay;
			this.lastActionTime = Time.unscaledTime;
		}

		// Token: 0x06007D72 RID: 32114 RVA: 0x002C3A74 File Offset: 0x002C1C74
		public void ClearAllData()
		{
			this.UserID = 0UL;
			this.availableInputs = 0;
			this.State = CardPlayerData.CardPlayerState.None;
			this.ClearPerRoundData();
		}

		// Token: 0x06007D73 RID: 32115 RVA: 0x002C3A94 File Offset: 0x002C1C94
		public void JoinRound()
		{
			if (!this.HasUser)
			{
				return;
			}
			this.State = CardPlayerData.CardPlayerState.InCurrentRound;
			this.ClearPerRoundData();
		}

		// Token: 0x06007D74 RID: 32116 RVA: 0x002C3AAC File Offset: 0x002C1CAC
		protected virtual void ClearPerRoundData()
		{
			this.Cards.Clear();
			this.betThisRound = 0;
			this.betThisTurn = 0;
			this.finalScore = 0;
			this.LeftRoundEarly = false;
			this.hasCompletedTurn = false;
			this.SendCardDetails = false;
		}

		// Token: 0x06007D75 RID: 32117 RVA: 0x002C3AE4 File Offset: 0x002C1CE4
		public virtual void LeaveCurrentRound(bool clearBets, bool leftRoundEarly)
		{
			if (!this.HasUserInCurrentRound)
			{
				return;
			}
			this.availableInputs = 0;
			this.finalScore = 0;
			this.hasCompletedTurn = false;
			if (clearBets)
			{
				this.betThisRound = 0;
				this.betThisTurn = 0;
			}
			this.State = CardPlayerData.CardPlayerState.InGame;
			this.LeftRoundEarly = leftRoundEarly;
			this.CancelTurnTimer();
		}

		// Token: 0x06007D76 RID: 32118 RVA: 0x002C3B34 File Offset: 0x002C1D34
		public virtual void LeaveGame()
		{
			if (!this.HasUserInGame)
			{
				return;
			}
			this.Cards.Clear();
			this.availableInputs = 0;
			this.finalScore = 0;
			this.SendCardDetails = false;
			this.LeftRoundEarly = false;
			this.State = CardPlayerData.CardPlayerState.WantsToPlay;
		}

		// Token: 0x06007D77 RID: 32119 RVA: 0x002C3B70 File Offset: 0x002C1D70
		public void EnableSendingCards()
		{
			this.SendCardDetails = true;
		}

		// Token: 0x06007D78 RID: 32120 RVA: 0x002C3B7C File Offset: 0x002C1D7C
		public string HandToString()
		{
			return CardPlayerData.HandToString(this.Cards);
		}

		// Token: 0x06007D79 RID: 32121 RVA: 0x002C3B8C File Offset: 0x002C1D8C
		public static string HandToString(List<PlayingCard> cards)
		{
			string text = string.Empty;
			foreach (PlayingCard playingCard in cards)
			{
				text = text + "23456789TJQKA"[(int)playingCard.Rank].ToString() + "♠♥♦♣"[(int)playingCard.Suit].ToString() + " ";
			}
			return text;
		}

		// Token: 0x06007D7A RID: 32122 RVA: 0x002C3C18 File Offset: 0x002C1E18
		public virtual void Save(CardGame syncData)
		{
			CardGame.CardPlayer cardPlayer = Pool.Get<CardGame.CardPlayer>();
			cardPlayer.userid = this.UserID;
			cardPlayer.cards = Pool.Get<List<int>>();
			foreach (PlayingCard playingCard in this.Cards)
			{
				cardPlayer.cards.Add(this.SendCardDetails ? playingCard.GetIndex() : -1);
			}
			cardPlayer.scrap = this.GetScrapAmount();
			cardPlayer.state = (int)this.State;
			cardPlayer.availableInputs = this.availableInputs;
			cardPlayer.betThisRound = this.betThisRound;
			cardPlayer.betThisTurn = this.betThisTurn;
			cardPlayer.leftRoundEarly = this.LeftRoundEarly;
			cardPlayer.sendCardDetails = this.SendCardDetails;
			syncData.players.Add(cardPlayer);
		}

		// Token: 0x06007D7B RID: 32123 RVA: 0x002C3D00 File Offset: 0x002C1F00
		public void StartTurnTimer(Action<CardPlayerData> callback, float maxTurnTime)
		{
			this.turnTimerCallback = callback;
			SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(this.TimeoutTurn), maxTurnTime);
		}

		// Token: 0x06007D7C RID: 32124 RVA: 0x002C3D20 File Offset: 0x002C1F20
		public void CancelTurnTimer()
		{
			SingletonComponent<InvokeHandler>.Instance.CancelInvoke(new Action(this.TimeoutTurn));
		}

		// Token: 0x06007D7D RID: 32125 RVA: 0x002C3D38 File Offset: 0x002C1F38
		public void TimeoutTurn()
		{
			if (this.turnTimerCallback != null)
			{
				this.turnTimerCallback(this);
			}
		}

		// Token: 0x04007804 RID: 30724
		public List<PlayingCard> Cards;

		// Token: 0x04007806 RID: 30726
		public readonly int mountIndex;

		// Token: 0x04007807 RID: 30727
		private readonly bool isServer;

		// Token: 0x04007808 RID: 30728
		[NonSerialized]
		public int availableInputs;

		// Token: 0x04007809 RID: 30729
		public int betThisRound;

		// Token: 0x0400780A RID: 30730
		public int betThisTurn;

		// Token: 0x0400780D RID: 30733
		[NonSerialized]
		public int finalScore;

		// Token: 0x0400780F RID: 30735
		[NonSerialized]
		public float lastActionTime;

		// Token: 0x04007810 RID: 30736
		[NonSerialized]
		public int remainingToPayOut;

		// Token: 0x04007811 RID: 30737
		private Func<int, global::StorageContainer> getStorage;

		// Token: 0x04007812 RID: 30738
		public readonly int scrapItemID;

		// Token: 0x04007813 RID: 30739
		private Action<CardPlayerData> turnTimerCallback;

		// Token: 0x020015FE RID: 5630
		public enum CardPlayerState
		{
			// Token: 0x04007815 RID: 30741
			None,
			// Token: 0x04007816 RID: 30742
			WantsToPlay,
			// Token: 0x04007817 RID: 30743
			InGame,
			// Token: 0x04007818 RID: 30744
			InCurrentRound
		}
	}
}
