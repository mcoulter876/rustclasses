using System;
using System.Collections.Generic;
using System.Linq;
using Network;
using ProtoBuf;
using UnityEngine;

namespace Facepunch.CardGames
{
	// Token: 0x020015F7 RID: 5623
	public abstract class CardGameController : IDisposable
	{
		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06007CF2 RID: 31986 RVA: 0x002C2508 File Offset: 0x002C0708
		// (set) Token: 0x06007CF3 RID: 31987 RVA: 0x002C2510 File Offset: 0x002C0710
		public CardGameController.CardGameState State { get; set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06007CF4 RID: 31988 RVA: 0x002C251C File Offset: 0x002C071C
		public bool HasGameInProgress
		{
			get
			{
				return this.State >= CardGameController.CardGameState.InGameBetweenRounds;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06007CF5 RID: 31989 RVA: 0x002C252C File Offset: 0x002C072C
		public bool HasRoundInProgressOrEnding
		{
			get
			{
				return this.State == CardGameController.CardGameState.InGameRound || this.State == CardGameController.CardGameState.InGameRoundEnding;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06007CF6 RID: 31990 RVA: 0x002C2544 File Offset: 0x002C0744
		public bool HasActiveRound
		{
			get
			{
				return this.State == CardGameController.CardGameState.InGameRound;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06007CF7 RID: 31991 RVA: 0x002C2550 File Offset: 0x002C0750
		// (set) Token: 0x06007CF8 RID: 31992 RVA: 0x002C2558 File Offset: 0x002C0758
		public CardPlayerData[] PlayerData { get; private set; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06007CF9 RID: 31993
		public abstract int MinPlayers { get; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06007CFA RID: 31994
		public abstract int MinBuyIn { get; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06007CFB RID: 31995
		public abstract int MaxBuyIn { get; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06007CFC RID: 31996
		public abstract int MinToPlay { get; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06007CFD RID: 31997 RVA: 0x002C2564 File Offset: 0x002C0764
		public virtual float MaxTurnTime
		{
			get
			{
				return 30f;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06007CFE RID: 31998 RVA: 0x002C256C File Offset: 0x002C076C
		public virtual int EndRoundDelay
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06007CFF RID: 31999 RVA: 0x002C2570 File Offset: 0x002C0770
		public virtual int TimeBetweenRounds
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06007D00 RID: 32000 RVA: 0x002C2574 File Offset: 0x002C0774
		protected virtual float TimeBetweenTurns
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06007D01 RID: 32001 RVA: 0x002C257C File Offset: 0x002C077C
		// (set) Token: 0x06007D02 RID: 32002 RVA: 0x002C2584 File Offset: 0x002C0784
		public global::BaseCardGameEntity Owner { get; set; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06007D03 RID: 32003 RVA: 0x002C2590 File Offset: 0x002C0790
		public int ScrapItemID
		{
			get
			{
				return this.Owner.ScrapItemID;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06007D04 RID: 32004 RVA: 0x002C25A0 File Offset: 0x002C07A0
		protected bool IsServer
		{
			get
			{
				return this.Owner.isServer;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06007D05 RID: 32005 RVA: 0x002C25B0 File Offset: 0x002C07B0
		protected bool IsClient
		{
			get
			{
				return this.Owner.isClient;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06007D06 RID: 32006 RVA: 0x002C25C0 File Offset: 0x002C07C0
		// (set) Token: 0x06007D07 RID: 32007 RVA: 0x002C25C8 File Offset: 0x002C07C8
		public CardGame.RoundResults resultInfo { get; private set; }

		// Token: 0x06007D08 RID: 32008 RVA: 0x002C25D4 File Offset: 0x002C07D4
		public CardGameController(global::BaseCardGameEntity owner)
		{
			this.Owner = owner;
			this.PlayerData = new CardPlayerData[this.MaxPlayersAtTable()];
			this.resultInfo = Pool.Get<CardGame.RoundResults>();
			this.resultInfo.results = Pool.Get<List<CardGame.RoundResults.Result>>();
			this.localPlayerCards = Pool.Get<CardGame.CardList>();
			this.localPlayerCards.cards = Pool.Get<List<int>>();
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				this.PlayerData[i] = this.GetNewCardPlayerData(i);
			}
		}

		// Token: 0x06007D09 RID: 32009 RVA: 0x002C2658 File Offset: 0x002C0858
		public IEnumerable<CardPlayerData> PlayersInRound()
		{
			foreach (CardPlayerData cardPlayerData in this.PlayerData)
			{
				if (cardPlayerData.HasUserInCurrentRound)
				{
					yield return cardPlayerData;
				}
			}
			CardPlayerData[] array = null;
			yield break;
		}

		// Token: 0x06007D0A RID: 32010
		protected abstract int GetFirstPlayerRelIndex(bool startOfRound);

		// Token: 0x06007D0B RID: 32011 RVA: 0x002C2668 File Offset: 0x002C0868
		public void Dispose()
		{
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				this.PlayerData[i].Dispose();
			}
			this.localPlayerCards.Dispose();
			this.resultInfo.Dispose();
		}

		// Token: 0x06007D0C RID: 32012 RVA: 0x002C26AC File Offset: 0x002C08AC
		public int NumPlayersAllowedToPlay(CardPlayerData ignore = null)
		{
			int num = 0;
			foreach (CardPlayerData cardPlayerData in this.PlayerData)
			{
				if (cardPlayerData != ignore && this.IsAllowedToPlay(cardPlayerData))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06007D0D RID: 32013 RVA: 0x002C26E8 File Offset: 0x002C08E8
		public CardGameController.Playability GetPlayabilityStatus(CardPlayerData cpd)
		{
			if (!cpd.HasUser)
			{
				return CardGameController.Playability.NoPlayer;
			}
			int scrapAmount = cpd.GetScrapAmount();
			if (cpd.HasUserInGame)
			{
				if (scrapAmount < this.MinToPlay)
				{
					return CardGameController.Playability.RanOutOfScrap;
				}
			}
			else
			{
				if (scrapAmount < this.MinBuyIn)
				{
					return CardGameController.Playability.NotEnoughBuyIn;
				}
				if (scrapAmount > this.MaxBuyIn)
				{
					return CardGameController.Playability.TooMuchBuyIn;
				}
			}
			return CardGameController.Playability.OK;
		}

		// Token: 0x06007D0E RID: 32014 RVA: 0x002C2730 File Offset: 0x002C0930
		public bool TryGetActivePlayer(out CardPlayerData activePlayer)
		{
			return this.ToCardPlayerData(this.activePlayerIndex, false, out activePlayer);
		}

		// Token: 0x06007D0F RID: 32015 RVA: 0x002C2740 File Offset: 0x002C0940
		protected bool ToCardPlayerData(int relIndex, bool includeOutOfRound, out CardPlayerData result)
		{
			if (!this.HasRoundInProgressOrEnding)
			{
				Debug.LogWarning(base.GetType().Name + ": Tried to call ToCardPlayerData while no round was in progress. Returning null.");
				result = null;
				return false;
			}
			int num = includeOutOfRound ? this.NumPlayersInGame() : this.NumPlayersInCurrentRound();
			int index = this.RelToAbsIndex(relIndex % num, includeOutOfRound);
			return this.TryGetCardPlayerData(index, out result);
		}

		// Token: 0x06007D10 RID: 32016 RVA: 0x002C279C File Offset: 0x002C099C
		public int RelToAbsIndex(int relIndex, bool includeFolded)
		{
			if (!this.HasRoundInProgressOrEnding)
			{
				Debug.LogError(base.GetType().Name + ": Called RelToAbsIndex outside of a round. No-one is playing. Returning -1.");
				return -1;
			}
			int num = 0;
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				if (includeFolded ? this.PlayerData[i].HasUserInGame : this.PlayerData[i].HasUserInCurrentRound)
				{
					if (num == relIndex)
					{
						return i;
					}
					num++;
				}
			}
			Debug.LogError(string.Format("{0}: No absolute index found for relative index {1}. Only {2} total players are in the round. Returning -1.", base.GetType().Name, relIndex, this.NumPlayersInCurrentRound()));
			return -1;
		}

		// Token: 0x06007D11 RID: 32017 RVA: 0x002C283C File Offset: 0x002C0A3C
		public int GameToRoundIndex(int gameRelIndex)
		{
			if (!this.HasRoundInProgressOrEnding)
			{
				Debug.LogError(base.GetType().Name + ": Called GameToRoundIndex outside of a round. No-one is playing. Returning 0.");
				return 0;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				if (this.PlayerData[i].HasUserInCurrentRound)
				{
					if (num == gameRelIndex)
					{
						return num2;
					}
					num++;
					num2++;
				}
				else if (this.PlayerData[i].HasUserInGame)
				{
					if (num == gameRelIndex)
					{
						return num2;
					}
					num++;
				}
			}
			Debug.LogError(string.Format("{0}: No round index found for game index {1}. Only {2} total players are in the round. Returning 0.", base.GetType().Name, gameRelIndex, this.NumPlayersInCurrentRound()));
			return 0;
		}

		// Token: 0x06007D12 RID: 32018 RVA: 0x002C28E8 File Offset: 0x002C0AE8
		public int NumPlayersInGame()
		{
			int num = 0;
			CardPlayerData[] playerData = this.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				if (playerData[i].HasUserInGame)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06007D13 RID: 32019 RVA: 0x002C291C File Offset: 0x002C0B1C
		public int NumPlayersInCurrentRound()
		{
			int num = 0;
			CardPlayerData[] playerData = this.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				if (playerData[i].HasUserInCurrentRound)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06007D14 RID: 32020 RVA: 0x002C2950 File Offset: 0x002C0B50
		public int MaxPlayersAtTable()
		{
			return this.Owner.mountPoints.Count;
		}

		// Token: 0x06007D15 RID: 32021 RVA: 0x002C2964 File Offset: 0x002C0B64
		public bool PlayerIsInGame(global::BasePlayer player)
		{
			return this.PlayerData.Any((CardPlayerData data) => data.HasUserInGame && data.UserID == player.userID);
		}

		// Token: 0x06007D16 RID: 32022 RVA: 0x002C2998 File Offset: 0x002C0B98
		public bool IsAtTable(global::BasePlayer player)
		{
			return this.IsAtTable(player.userID);
		}

		// Token: 0x06007D17 RID: 32023 RVA: 0x002C29AC File Offset: 0x002C0BAC
		public virtual List<PlayingCard> GetTableCards()
		{
			return null;
		}

		// Token: 0x06007D18 RID: 32024 RVA: 0x002C29B0 File Offset: 0x002C0BB0
		public void StartTurnTimer(CardPlayerData pData, float turnTime)
		{
			if (this.IsServer)
			{
				pData.StartTurnTimer(new Action<CardPlayerData>(this.OnTurnTimeout), turnTime);
				this.Owner.ClientRPC(global::RpcTarget.NetworkGroup("ClientStartTurnTimer"), pData.mountIndex, turnTime);
			}
		}

		// Token: 0x06007D19 RID: 32025 RVA: 0x002C29EC File Offset: 0x002C0BEC
		public bool IsAtTable(ulong userID)
		{
			return this.PlayerData.Any((CardPlayerData data) => data.UserID == userID);
		}

		// Token: 0x06007D1A RID: 32026 RVA: 0x002C2A20 File Offset: 0x002C0C20
		public int GetScrapInPot()
		{
			if (!this.IsServer)
			{
				return 0;
			}
			global::StorageContainer pot = this.Owner.GetPot();
			if (pot != null)
			{
				return pot.inventory.GetAmount(this.ScrapItemID, true);
			}
			return 0;
		}

		// Token: 0x06007D1B RID: 32027 RVA: 0x002C2A60 File Offset: 0x002C0C60
		public bool TryGetCardPlayerData(int index, out CardPlayerData cardPlayer)
		{
			if (index >= 0 && index < this.PlayerData.Length)
			{
				cardPlayer = this.PlayerData[index];
				return true;
			}
			cardPlayer = null;
			return false;
		}

		// Token: 0x06007D1C RID: 32028 RVA: 0x002C2A84 File Offset: 0x002C0C84
		public bool TryGetCardPlayerData(ulong forPlayer, out CardPlayerData cardPlayer)
		{
			foreach (CardPlayerData cardPlayerData in this.PlayerData)
			{
				if (cardPlayerData.UserID == forPlayer)
				{
					cardPlayer = cardPlayerData;
					return true;
				}
			}
			cardPlayer = null;
			return false;
		}

		// Token: 0x06007D1D RID: 32029 RVA: 0x002C2ABC File Offset: 0x002C0CBC
		public bool TryGetCardPlayerData(global::BasePlayer forPlayer, out CardPlayerData cardPlayer)
		{
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				if (this.PlayerData[i].UserID == forPlayer.userID)
				{
					cardPlayer = this.PlayerData[i];
					return true;
				}
			}
			cardPlayer = null;
			return false;
		}

		// Token: 0x06007D1E RID: 32030 RVA: 0x002C2B08 File Offset: 0x002C0D08
		public bool IsAllowedToPlay(CardPlayerData cpd)
		{
			return this.GetPlayabilityStatus(cpd) == CardGameController.Playability.OK;
		}

		// Token: 0x06007D1F RID: 32031 RVA: 0x002C2B14 File Offset: 0x002C0D14
		protected void ClearResultsInfo()
		{
			if (this.resultInfo.results != null)
			{
				foreach (CardGame.RoundResults.Result result in this.resultInfo.results)
				{
					if (result != null)
					{
						result.Dispose();
					}
				}
				this.resultInfo.results.Clear();
			}
		}

		// Token: 0x06007D20 RID: 32032
		protected abstract CardPlayerData GetNewCardPlayerData(int mountIndex);

		// Token: 0x06007D21 RID: 32033
		protected abstract void OnTurnTimeout(CardPlayerData playerData);

		// Token: 0x06007D22 RID: 32034
		protected abstract void SubStartRound();

		// Token: 0x06007D23 RID: 32035
		protected abstract void SubReceivedInputFromPlayer(CardPlayerData playerData, int input, int value, bool countAsAction);

		// Token: 0x06007D24 RID: 32036
		protected abstract int GetAvailableInputsForPlayer(CardPlayerData playerData);

		// Token: 0x06007D25 RID: 32037
		protected abstract void HandlePlayerLeavingTable(CardPlayerData pData);

		// Token: 0x06007D26 RID: 32038
		protected abstract void SubEndRound();

		// Token: 0x06007D27 RID: 32039
		protected abstract void SubEndGameplay();

		// Token: 0x06007D28 RID: 32040
		protected abstract void EndCycle();

		// Token: 0x06007D29 RID: 32041
		protected abstract bool ShouldEndCycle();

		// Token: 0x06007D2A RID: 32042 RVA: 0x002C2B8C File Offset: 0x002C0D8C
		public void EditorMakeRandomMove()
		{
		}

		// Token: 0x06007D2B RID: 32043 RVA: 0x002C2B90 File Offset: 0x002C0D90
		public void JoinTable(global::BasePlayer player)
		{
			this.JoinTable(player.userID);
		}

		// Token: 0x06007D2C RID: 32044 RVA: 0x002C2BA4 File Offset: 0x002C0DA4
		protected void SyncAllLocalPlayerCards()
		{
			foreach (CardPlayerData pData in this.PlayerData)
			{
				this.SyncLocalPlayerCards(pData);
			}
		}

		// Token: 0x06007D2D RID: 32045 RVA: 0x002C2BD4 File Offset: 0x002C0DD4
		protected void SyncLocalPlayerCards(CardPlayerData pData)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(pData.UserID);
			if (basePlayer == null || !pData.HasUserInGame)
			{
				return;
			}
			this.localPlayerCards.cards.Clear();
			foreach (PlayingCard playingCard in pData.Cards)
			{
				this.localPlayerCards.cards.Add(playingCard.GetIndex());
			}
			this.Owner.ClientRPC(global::RpcTarget.Player("ReceiveCardsForPlayer", basePlayer), this.localPlayerCards);
		}

		// Token: 0x06007D2E RID: 32046 RVA: 0x002C2C80 File Offset: 0x002C0E80
		public void JoinTable(ulong userID)
		{
			if (this.IsAtTable(userID))
			{
				return;
			}
			if (this.NumPlayersAllowedToPlay(null) >= this.MaxPlayersAtTable())
			{
				return;
			}
			int mountPointIndex = this.Owner.GetMountPointIndex(userID);
			if (mountPointIndex < 0)
			{
				return;
			}
			this.PlayerData[mountPointIndex].AddUser(userID);
			if (!this.HasGameInProgress)
			{
				if (!this.TryStartNewRound())
				{
					this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					return;
				}
			}
			else
			{
				this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}

		// Token: 0x06007D2F RID: 32047 RVA: 0x002C2CF0 File Offset: 0x002C0EF0
		public void LeaveTable(ulong userID)
		{
			CardPlayerData pData;
			if (this.TryGetCardPlayerData(userID, out pData))
			{
				this.LeaveTable(pData);
			}
		}

		// Token: 0x06007D30 RID: 32048 RVA: 0x002C2D10 File Offset: 0x002C0F10
		public void LeaveTable(CardPlayerData pData)
		{
			if (this.HasActiveRound)
			{
				this.HandlePlayerLeavingTable(pData);
			}
			pData.ClearAllData();
			if (this.HasActiveRound && this.NumPlayersInCurrentRound() < this.MinPlayers)
			{
				this.EndRoundWithDelay();
			}
			if (pData.HasUserInGame)
			{
				this.Owner.ClientRPC(global::RpcTarget.NetworkGroup("ClientOnPlayerLeft"), pData.UserID);
			}
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007D31 RID: 32049 RVA: 0x002C2D80 File Offset: 0x002C0F80
		protected int TryAddBet(CardPlayerData playerData, int maxAmount)
		{
			int num = this.TryMoveToPotStorage(playerData, maxAmount);
			playerData.betThisRound += num;
			playerData.betThisTurn += num;
			return num;
		}

		// Token: 0x06007D32 RID: 32050 RVA: 0x002C2DB4 File Offset: 0x002C0FB4
		protected int GoAllIn(CardPlayerData playerData)
		{
			int num = this.TryMoveToPotStorage(playerData, 999999);
			playerData.betThisRound += num;
			playerData.betThisTurn += num;
			return num;
		}

		// Token: 0x06007D33 RID: 32051 RVA: 0x002C2DEC File Offset: 0x002C0FEC
		protected int TryMoveToPotStorage(CardPlayerData playerData, int maxAmount)
		{
			int num = 0;
			global::StorageContainer storage = playerData.GetStorage();
			global::StorageContainer pot = this.Owner.GetPot();
			if (storage != null && pot != null)
			{
				List<global::Item> list = Pool.Get<List<global::Item>>();
				num = storage.inventory.Take(list, this.ScrapItemID, maxAmount, true);
				if (num > 0)
				{
					foreach (global::Item item in list)
					{
						if (!item.MoveToContainer(pot.inventory, -1, true, true, null, true))
						{
							item.MoveToContainer(storage.inventory, -1, true, false, null, true);
						}
					}
				}
				Pool.Free<global::Item>(ref list, false);
			}
			else
			{
				Debug.LogError(base.GetType().Name + ": TryAddToPot: Null storage.");
			}
			return num;
		}

		// Token: 0x06007D34 RID: 32052 RVA: 0x002C2ECC File Offset: 0x002C10CC
		protected int PayOutFromPot(CardPlayerData playerData, int maxAmount)
		{
			int num = 0;
			global::StorageContainer storage = playerData.GetStorage();
			global::StorageContainer pot = this.Owner.GetPot();
			if (storage != null && pot != null)
			{
				List<global::Item> list = Pool.Get<List<global::Item>>();
				num = pot.inventory.Take(list, this.ScrapItemID, maxAmount, true);
				if (num > 0)
				{
					foreach (global::Item item in list)
					{
						if (!item.MoveToContainer(storage.inventory, -1, true, true, null, true))
						{
							item.MoveToContainer(pot.inventory, -1, true, false, null, true);
						}
					}
				}
				Pool.Free<global::Item>(ref list, false);
			}
			else
			{
				Debug.LogError(base.GetType().Name + ": PayOut: Null storage.");
			}
			return num;
		}

		// Token: 0x06007D35 RID: 32053 RVA: 0x002C2FAC File Offset: 0x002C11AC
		protected int PayOutAllFromPot(CardPlayerData playerData)
		{
			return this.PayOutFromPot(playerData, int.MaxValue);
		}

		// Token: 0x06007D36 RID: 32054 RVA: 0x002C2FBC File Offset: 0x002C11BC
		protected void ClearPot()
		{
			global::StorageContainer pot = this.Owner.GetPot();
			if (pot != null)
			{
				pot.inventory.Clear();
			}
		}

		// Token: 0x06007D37 RID: 32055 RVA: 0x002C2FEC File Offset: 0x002C11EC
		public int RemoveScrapFromStorage(CardPlayerData data)
		{
			global::StorageContainer storage = data.GetStorage();
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(data.UserID);
			int num = 0;
			if (basePlayer != null)
			{
				List<global::Item> list = Pool.Get<List<global::Item>>();
				num = storage.inventory.Take(list, this.ScrapItemID, int.MaxValue, true);
				if (num > 0)
				{
					foreach (global::Item item in list)
					{
						if (!item.MoveToContainer(basePlayer.inventory.containerMain, -1, true, true, null, true))
						{
							item.MoveToContainer(storage.inventory, -1, true, false, null, true);
						}
					}
				}
				Pool.Free<global::Item>(ref list, false);
			}
			return num;
		}

		// Token: 0x06007D38 RID: 32056 RVA: 0x002C30B0 File Offset: 0x002C12B0
		public virtual void Save(CardGame syncData)
		{
			syncData.players = Pool.Get<List<CardGame.CardPlayer>>();
			syncData.state = (int)this.State;
			syncData.activePlayerIndex = this.activePlayerIndex;
			CardPlayerData[] playerData = this.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				playerData[i].Save(syncData);
			}
			syncData.pot = this.GetScrapInPot();
		}

		// Token: 0x06007D39 RID: 32057 RVA: 0x002C310C File Offset: 0x002C130C
		public void InvokeStartNewRound()
		{
			this.TryStartNewRound();
		}

		// Token: 0x06007D3A RID: 32058 RVA: 0x002C3118 File Offset: 0x002C1318
		public bool TryStartNewRound()
		{
			if (this.HasRoundInProgressOrEnding)
			{
				return false;
			}
			foreach (CardPlayerData cardPlayerData in this.PlayerData)
			{
				global::BasePlayer basePlayer;
				if (this.State == CardGameController.CardGameState.NotPlaying)
				{
					cardPlayerData.lastActionTime = Time.unscaledTime;
				}
				else if (cardPlayerData.HasBeenIdleFor(240) && global::BasePlayer.TryFindByID(cardPlayerData.UserID, out basePlayer))
				{
					basePlayer.GetMounted().DismountPlayer(basePlayer, false);
				}
			}
			if (this.NumPlayersAllowedToPlay(null) < this.MinPlayers)
			{
				this.EndGameplay();
				return false;
			}
			foreach (CardPlayerData cardPlayerData2 in this.PlayerData)
			{
				if (this.IsAllowedToPlay(cardPlayerData2))
				{
					cardPlayerData2.JoinRound();
				}
				else
				{
					cardPlayerData2.LeaveGame();
				}
			}
			this.State = CardGameController.CardGameState.InGameRound;
			this.SubStartRound();
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return true;
		}

		// Token: 0x06007D3B RID: 32059 RVA: 0x002C31EC File Offset: 0x002C13EC
		protected void BeginRoundEnd()
		{
			this.State = CardGameController.CardGameState.InGameRoundEnding;
			this.CancelNextCycleInvoke();
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007D3C RID: 32060 RVA: 0x002C3208 File Offset: 0x002C1408
		protected void EndRoundWithDelay()
		{
			this.State = CardGameController.CardGameState.InGameRoundEnding;
			this.CancelNextCycleInvoke();
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.Owner.Invoke(new Action(this.EndRound), (float)this.EndRoundDelay);
		}

		// Token: 0x06007D3D RID: 32061 RVA: 0x002C3244 File Offset: 0x002C1444
		public void EndRound()
		{
			this.State = CardGameController.CardGameState.InGameBetweenRounds;
			this.CancelNextCycleInvoke();
			this.ClearResultsInfo();
			this.SubEndRound();
			foreach (CardPlayerData cardPlayerData in this.PlayersInRound())
			{
				global::BasePlayer basePlayer = global::BasePlayer.FindByID(cardPlayerData.UserID);
				if (basePlayer != null && basePlayer.metabolism.CanConsume())
				{
					basePlayer.metabolism.MarkConsumption();
					basePlayer.metabolism.ApplyChange(global::MetabolismAttribute.Type.Calories, 2f, 0f);
					basePlayer.metabolism.ApplyChange(global::MetabolismAttribute.Type.Hydration, 2f, 0f);
				}
				cardPlayerData.LeaveCurrentRound(true, false);
			}
			this.UpdateAllAvailableInputs();
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.Owner.Invoke(new Action(this.InvokeStartNewRound), (float)this.TimeBetweenRounds);
		}

		// Token: 0x06007D3E RID: 32062 RVA: 0x002C3334 File Offset: 0x002C1534
		protected virtual void AddRoundResult(CardPlayerData pData, int winnings, int resultCode)
		{
			foreach (CardGame.RoundResults.Result result in this.resultInfo.results)
			{
				if (result.ID == pData.UserID)
				{
					result.winnings += winnings;
					return;
				}
			}
			CardGame.RoundResults.Result result2 = Pool.Get<CardGame.RoundResults.Result>();
			result2.ID = pData.UserID;
			result2.winnings = winnings;
			result2.resultCode = resultCode;
			this.resultInfo.results.Add(result2);
		}

		// Token: 0x06007D3F RID: 32063 RVA: 0x002C33D4 File Offset: 0x002C15D4
		protected void EndGameplay()
		{
			if (!this.HasGameInProgress)
			{
				return;
			}
			this.CancelNextCycleInvoke();
			this.SubEndGameplay();
			this.State = CardGameController.CardGameState.NotPlaying;
			CardPlayerData[] playerData = this.PlayerData;
			for (int i = 0; i < playerData.Length; i++)
			{
				playerData[i].LeaveGame();
			}
			this.SyncAllLocalPlayerCards();
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007D40 RID: 32064 RVA: 0x002C342C File Offset: 0x002C162C
		public void ReceivedInputFromPlayer(global::BasePlayer player, int input, bool countAsAction, int value = 0)
		{
			if (player == null)
			{
				return;
			}
			player.ResetInputIdleTime();
			CardPlayerData pData;
			if (this.TryGetCardPlayerData(player, out pData))
			{
				this.ReceivedInputFromPlayer(pData, input, countAsAction, value, true);
			}
		}

		// Token: 0x06007D41 RID: 32065 RVA: 0x002C3460 File Offset: 0x002C1660
		public void ReceivedInputFromPlayer(CardPlayerData pData, int input, bool countAsAction, int value = 0, bool playerInitiated = true)
		{
			if (!this.HasGameInProgress)
			{
				return;
			}
			if (pData == null)
			{
				return;
			}
			if (playerInitiated)
			{
				pData.lastActionTime = Time.unscaledTime;
			}
			this.SubReceivedInputFromPlayer(pData, input, value, countAsAction);
			if (this.HasActiveRound)
			{
				this.UpdateAllAvailableInputs();
				this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}

		// Token: 0x06007D42 RID: 32066 RVA: 0x002C34B0 File Offset: 0x002C16B0
		public void UpdateAllAvailableInputs()
		{
			for (int i = 0; i < this.PlayerData.Length; i++)
			{
				this.PlayerData[i].availableInputs = this.GetAvailableInputsForPlayer(this.PlayerData[i]);
			}
		}

		// Token: 0x06007D43 RID: 32067 RVA: 0x002C34EC File Offset: 0x002C16EC
		public void PlayerStorageChanged()
		{
			if (!this.HasGameInProgress)
			{
				this.TryStartNewRound();
			}
		}

		// Token: 0x06007D44 RID: 32068 RVA: 0x002C3500 File Offset: 0x002C1700
		public void ServerPlaySound(global::CardGameSounds.SoundType type)
		{
			this.Owner.ClientRPC(global::RpcTarget.NetworkGroup("ClientPlaySound"), (int)type);
		}

		// Token: 0x06007D45 RID: 32069 RVA: 0x002C3518 File Offset: 0x002C1718
		public void GetConnectionsInGame(List<Connection> connections)
		{
			foreach (CardPlayerData cardPlayerData in this.PlayerData)
			{
				global::BasePlayer basePlayer;
				if (cardPlayerData.HasUserInGame && global::BasePlayer.TryFindByID(cardPlayerData.UserID, out basePlayer))
				{
					connections.Add(basePlayer.net.connection);
				}
			}
		}

		// Token: 0x06007D46 RID: 32070 RVA: 0x002C3568 File Offset: 0x002C1768
		public virtual void OnTableDestroyed()
		{
			if (this.HasGameInProgress)
			{
				foreach (CardPlayerData cardPlayerData in this.PlayerData)
				{
					if (cardPlayerData.HasUserInGame)
					{
						this.PayOutFromPot(cardPlayerData, cardPlayerData.GetTotalBetThisRound());
					}
				}
				if (this.GetScrapInPot() > 0)
				{
					int maxAmount = this.GetScrapInPot() / this.NumPlayersInGame();
					foreach (CardPlayerData cardPlayerData2 in this.PlayerData)
					{
						if (cardPlayerData2.HasUserInGame)
						{
							this.PayOutFromPot(cardPlayerData2, maxAmount);
						}
					}
				}
			}
			foreach (CardPlayerData cardPlayerData3 in this.PlayerData)
			{
				if (cardPlayerData3.HasUser)
				{
					this.RemoveScrapFromStorage(cardPlayerData3);
				}
			}
		}

		// Token: 0x06007D47 RID: 32071 RVA: 0x002C361C File Offset: 0x002C181C
		protected bool TryMoveToNextPlayerWithInputs(int startIndex, out CardPlayerData newActivePlayer)
		{
			this.activePlayerIndex = startIndex;
			this.TryGetActivePlayer(out newActivePlayer);
			int num = 0;
			bool flag = false;
			while (this.GetAvailableInputsForPlayer(newActivePlayer) == 0)
			{
				if (num == this.NumPlayersInCurrentRound())
				{
					flag = true;
					break;
				}
				this.activePlayerIndex = (this.activePlayerIndex + 1) % this.NumPlayersInCurrentRound();
				this.TryGetActivePlayer(out newActivePlayer);
				num++;
			}
			return !flag;
		}

		// Token: 0x06007D48 RID: 32072 RVA: 0x002C367C File Offset: 0x002C187C
		protected virtual void StartNextCycle()
		{
			this.isWaitingBetweenTurns = false;
		}

		// Token: 0x06007D49 RID: 32073 RVA: 0x002C3688 File Offset: 0x002C1888
		protected void QueueNextCycleInvoke()
		{
			SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(this.StartNextCycle), this.TimeBetweenTurns);
			this.isWaitingBetweenTurns = true;
			this.Owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}

		// Token: 0x06007D4A RID: 32074 RVA: 0x002C36BC File Offset: 0x002C18BC
		private void CancelNextCycleInvoke()
		{
			SingletonComponent<InvokeHandler>.Instance.CancelInvoke(new Action(this.StartNextCycle));
			this.isWaitingBetweenTurns = false;
		}

		// Token: 0x040077E8 RID: 30696
		public const int IDLE_KICK_SECONDS = 240;

		// Token: 0x040077EB RID: 30699
		public readonly CardGame.CardList localPlayerCards;

		// Token: 0x040077EC RID: 30700
		protected int activePlayerIndex;

		// Token: 0x040077ED RID: 30701
		public const int STD_RAISE_INCREMENTS = 5;

		// Token: 0x040077EE RID: 30702
		protected bool isWaitingBetweenTurns;

		// Token: 0x020015F8 RID: 5624
		public enum CardGameState
		{
			// Token: 0x040077F0 RID: 30704
			NotPlaying,
			// Token: 0x040077F1 RID: 30705
			InGameBetweenRounds,
			// Token: 0x040077F2 RID: 30706
			InGameRound,
			// Token: 0x040077F3 RID: 30707
			InGameRoundEnding
		}

		// Token: 0x020015F9 RID: 5625
		public enum Playability
		{
			// Token: 0x040077F5 RID: 30709
			OK,
			// Token: 0x040077F6 RID: 30710
			NoPlayer,
			// Token: 0x040077F7 RID: 30711
			NotEnoughBuyIn,
			// Token: 0x040077F8 RID: 30712
			TooMuchBuyIn,
			// Token: 0x040077F9 RID: 30713
			RanOutOfScrap,
			// Token: 0x040077FA RID: 30714
			Idle
		}
	}
}
