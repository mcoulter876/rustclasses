using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.CardGames;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000A3 RID: 163
public abstract class BaseCardGameEntity : global::BaseVehicle
{
	// Token: 0x06001067 RID: 4199 RVA: 0x0005899C File Offset: 0x00056B9C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseCardGameEntity.OnRpcMessage", 0))
		{
			if (rpc == 2395020190U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Editor_MakeRandomMove ");
				}
				using (TimeWarning.New("RPC_Editor_MakeRandomMove", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2395020190U, "RPC_Editor_MakeRandomMove", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Editor_MakeRandomMove(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Editor_MakeRandomMove", true);
					}
				}
				return true;
			}
			if (rpc == 1608700874U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Editor_SpawnTestPlayer ");
				}
				using (TimeWarning.New("RPC_Editor_SpawnTestPlayer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1608700874U, "RPC_Editor_SpawnTestPlayer", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Editor_SpawnTestPlayer(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Editor_SpawnTestPlayer", true);
					}
				}
				return true;
			}
			if (rpc == 1499640189U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_LeaveTable ");
				}
				using (TimeWarning.New("RPC_LeaveTable", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1499640189U, "RPC_LeaveTable", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_LeaveTable(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_LeaveTable", true);
					}
				}
				return true;
			}
			if (rpc == 331989034U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenLoot ");
				}
				using (TimeWarning.New("RPC_OpenLoot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(331989034U, "RPC_OpenLoot", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenLoot(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_OpenLoot", true);
					}
				}
				return true;
			}
			if (rpc == 2847205856U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Play ");
				}
				using (TimeWarning.New("RPC_Play", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2847205856U, "RPC_Play", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Play(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_Play", true);
					}
				}
				return true;
			}
			if (rpc == 2495306863U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PlayerInput ");
				}
				using (TimeWarning.New("RPC_PlayerInput", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2495306863U, "RPC_PlayerInput", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_PlayerInput(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_PlayerInput", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06001068 RID: 4200 RVA: 0x00059258 File Offset: 0x00057458
	public int ScrapItemID
	{
		get
		{
			return this.scrapItemDef.itemid;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x06001069 RID: 4201 RVA: 0x00059268 File Offset: 0x00057468
	public Facepunch.CardGames.CardGameController GameController
	{
		get
		{
			if (this._gameCont == null)
			{
				this._gameCont = this.GetGameController();
			}
			return this._gameCont;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x0600106A RID: 4202
	protected abstract float MaxStorageInteractionDist { get; }

	// Token: 0x0600106B RID: 4203 RVA: 0x00059284 File Offset: 0x00057484
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer)
		{
			this.PotInstance.uid = info.msg.cardGame.potRef;
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x000592B0 File Offset: 0x000574B0
	private Facepunch.CardGames.CardGameController GetGameController()
	{
		if (this._disposed)
		{
			return null;
		}
		global::BaseCardGameEntity.CardGameOption cardGameOption = this.gameOption;
		if (cardGameOption == global::BaseCardGameEntity.CardGameOption.TexasHoldEm)
		{
			return new Facepunch.CardGames.TexasHoldEmController(this);
		}
		if (cardGameOption != global::BaseCardGameEntity.CardGameOption.Blackjack)
		{
			return new Facepunch.CardGames.TexasHoldEmController(this);
		}
		return new Facepunch.CardGames.BlackjackController(this);
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x000592EC File Offset: 0x000574EC
	public override void DestroyShared()
	{
		if (this._disposed)
		{
			return;
		}
		this._disposed = true;
		base.DestroyShared();
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController != null)
		{
			gameController.Dispose();
		}
		this._gameCont = null;
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600106E RID: 4206 RVA: 0x0005931C File Offset: 0x0005751C
	public override bool CanSwapSeats
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x00059320 File Offset: 0x00057520
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.cardGame = Facepunch.Pool.Get<CardGame>();
		info.msg.cardGame.potRef = this.PotInstance.uid;
		if (!info.forDisk && this.storageLinked)
		{
			Facepunch.CardGames.CardGameController gameController = this.GameController;
			if (gameController == null)
			{
				return;
			}
			gameController.Save(info.msg.cardGame);
		}
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x0005938C File Offset: 0x0005758C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		int num = 0;
		int num2 = 0;
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::CardGamePlayerStorage cardGamePlayerStorage = baseEntity as global::CardGamePlayerStorage;
			if (cardGamePlayerStorage != null)
			{
				this.playerStoragePoints[num].storageInstance.Set(cardGamePlayerStorage);
				if (!cardGamePlayerStorage.inventory.IsEmpty())
				{
					num2++;
				}
				num++;
			}
		}
		this.storageLinked = true;
		bool flag = true;
		global::StorageContainer pot = this.GetPot();
		if (pot == null)
		{
			flag = false;
		}
		else
		{
			int num3 = (num2 > 0) ? num2 : this.playerStoragePoints.Length;
			int iAmount = Mathf.CeilToInt((float)(pot.inventory.GetAmount(this.ScrapItemID, true) / num3));
			global::BaseCardGameEntity.PlayerStorageInfo[] array = this.playerStoragePoints;
			for (int i = 0; i < array.Length; i++)
			{
				global::CardGamePlayerStorage cardGamePlayerStorage2 = array[i].storageInstance.Get(base.isServer) as global::CardGamePlayerStorage;
				if (cardGamePlayerStorage2.IsValid() && (!cardGamePlayerStorage2.inventory.IsEmpty() || num2 == 0))
				{
					List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
					if (pot.inventory.Take(list, this.ScrapItemID, iAmount, true) > 0)
					{
						foreach (global::Item item in list)
						{
							if (!item.MoveToContainer(cardGamePlayerStorage2.inventory, -1, true, true, null, true))
							{
								item.Remove(0f);
							}
						}
					}
					Facepunch.Pool.Free<global::Item>(ref list, false);
				}
			}
		}
		if (flag)
		{
			global::BaseCardGameEntity.PlayerStorageInfo[] array = this.playerStoragePoints;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].storageInstance.IsValid(base.isServer))
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			Debug.LogWarning(base.GetType().Name + ": Card game storage didn't load in. Destroying the card game (and parent entity if there is one).");
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (parentEntity != null)
			{
				parentEntity.Invoke(new Action(parentEntity.KillMessage), 0f);
				return;
			}
			base.Invoke(new Action(base.KillMessage), 0f);
		}
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x000595DC File Offset: 0x000577DC
	internal override void DoServerDestroy()
	{
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController != null)
		{
			gameController.OnTableDestroyed();
		}
		global::BaseCardGameEntity.PlayerStorageInfo[] array = this.playerStoragePoints;
		for (int i = 0; i < array.Length; i++)
		{
			global::CardGamePlayerStorage storage = array[i].GetStorage();
			if (storage != null)
			{
				storage.DropItems(null);
			}
		}
		global::StorageContainer pot = this.GetPot();
		if (pot != null)
		{
			pot.DropItems(null);
		}
		base.DoServerDestroy();
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x00059648 File Offset: 0x00057848
	public override void PrePlayerDismount(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PrePlayerDismount(player, seat);
		if (!Rust.Application.isLoadingSave)
		{
			global::CardGamePlayerStorage playerStorage = this.GetPlayerStorage(player.userID);
			if (playerStorage != null)
			{
				global::Item slot = playerStorage.inventory.GetSlot(0);
				if (slot != null)
				{
					slot.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true);
				}
			}
		}
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x000596A8 File Offset: 0x000578A8
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController == null)
		{
			return;
		}
		gameController.LeaveTable(player.userID);
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x000596D0 File Offset: 0x000578D0
	public global::StorageContainer GetPot()
	{
		global::BaseEntity baseEntity = this.PotInstance.Get(true);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00059704 File Offset: 0x00057904
	public global::BasePlayer IDToPlayer(ulong id)
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() != null && mountPointInfo.mountable.GetMounted().userID == id)
			{
				return mountPointInfo.mountable.GetMounted();
			}
		}
		return null;
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x0005979C File Offset: 0x0005799C
	public virtual void PlayerStorageChanged()
	{
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController == null)
		{
			return;
		}
		gameController.PlayerStorageChanged();
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x000597B0 File Offset: 0x000579B0
	public global::CardGamePlayerStorage GetPlayerStorage(int storageIndex)
	{
		return this.playerStoragePoints[storageIndex].GetStorage();
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x000597C0 File Offset: 0x000579C0
	public global::CardGamePlayerStorage GetPlayerStorage(ulong playerID)
	{
		int mountPointIndex = this.GetMountPointIndex(playerID);
		if (mountPointIndex < 0)
		{
			return null;
		}
		return this.playerStoragePoints[mountPointIndex].GetStorage();
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x000597E8 File Offset: 0x000579E8
	public int GetMountPointIndex(ulong playerID)
	{
		int num = -1;
		for (int i = 0; i < this.mountPoints.Count; i++)
		{
			global::BaseMountable mountable = this.mountPoints[i].mountable;
			if (mountable != null)
			{
				global::BasePlayer mounted = mountable.GetMounted();
				if (mounted != null && mounted.userID == playerID)
				{
					num = i;
				}
			}
		}
		if (num < 0)
		{
			Debug.LogError(base.GetType().Name + ": Couldn't find mount point for this player.");
		}
		return num;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00059868 File Offset: 0x00057A68
	public override void SpawnSubEntities()
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.potPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		global::StorageContainer storageContainer = baseEntity as global::StorageContainer;
		if (storageContainer != null)
		{
			storageContainer.SetParent(this, false, false);
			storageContainer.Spawn();
			this.PotInstance.Set(baseEntity);
		}
		else
		{
			Debug.LogError(base.GetType().Name + ": Spawned prefab is not a StorageContainer as expected.");
		}
		foreach (global::BaseCardGameEntity.PlayerStorageInfo playerStorageInfo in this.playerStoragePoints)
		{
			baseEntity = global::GameManager.server.CreateEntity(this.playerStoragePrefab.resourcePath, playerStorageInfo.storagePos.localPosition, playerStorageInfo.storagePos.localRotation, true);
			global::CardGamePlayerStorage cardGamePlayerStorage = baseEntity as global::CardGamePlayerStorage;
			if (cardGamePlayerStorage != null)
			{
				cardGamePlayerStorage.SetCardTable(this);
				cardGamePlayerStorage.SetParent(this, false, false);
				cardGamePlayerStorage.Spawn();
				playerStorageInfo.storageInstance.Set(baseEntity);
				this.storageLinked = true;
			}
			else
			{
				Debug.LogError(base.GetType().Name + ": Spawned prefab is not a CardTablePlayerStorage as expected.");
			}
		}
		base.SpawnSubEntities();
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00059990 File Offset: 0x00057B90
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_PlayerInput(global::BaseEntity.RPCMessage msg)
	{
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController == null)
		{
			return;
		}
		gameController.ReceivedInputFromPlayer(msg.player, msg.read.Int32(), true, msg.read.Int32());
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000599C0 File Offset: 0x00057BC0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_LeaveTable(global::BaseEntity.RPCMessage msg)
	{
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController == null)
		{
			return;
		}
		gameController.LeaveTable(msg.player.userID);
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x000599E4 File Offset: 0x00057BE4
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player != null && this.PlayerIsMounted(player))
		{
			this.GetPlayerStorage(player.userID).PlayerOpenLoot(player, "", true);
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00059A28 File Offset: 0x00057C28
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Editor_SpawnTestPlayer(global::BaseEntity.RPCMessage msg)
	{
		if (!UnityEngine.Application.isEditor)
		{
			return;
		}
		if (this.GameController == null)
		{
			return;
		}
		int num = this.GameController.MaxPlayersAtTable();
		if (this.GameController.NumPlayersAllowedToPlay(null) >= num || base.NumMounted() >= num)
		{
			return;
		}
		Debug.Log("Adding test NPC for card game");
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/player/player.prefab", base.transform.position, Quaternion.identity, true);
		baseEntity.Spawn();
		global::BasePlayer basePlayer = (global::BasePlayer)baseEntity;
		this.AttemptMount(basePlayer, false);
		this.GameController.JoinTable(basePlayer);
		Facepunch.CardGames.CardPlayerData cardPlayerData;
		if (this.GameController.TryGetCardPlayerData(basePlayer, out cardPlayerData))
		{
			int scrapAmount = cardPlayerData.GetScrapAmount();
			if (scrapAmount < 400)
			{
				global::StorageContainer storage = cardPlayerData.GetStorage();
				if (storage != null)
				{
					storage.inventory.AddItem(this.scrapItemDef, 400 - scrapAmount, 0UL, global::ItemContainer.LimitStack.Existing);
					return;
				}
				Debug.LogError("Couldn't get storage for NPC.");
				return;
			}
		}
		else
		{
			Debug.Log("Couldn't find player data for NPC. No scrap given.");
		}
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00059B18 File Offset: 0x00057D18
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Editor_MakeRandomMove(global::BaseEntity.RPCMessage msg)
	{
		if (!UnityEngine.Application.isEditor)
		{
			return;
		}
		Facepunch.CardGames.CardGameController gameController = this.GameController;
		if (gameController == null)
		{
			return;
		}
		gameController.EditorMakeRandomMove();
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00059B34 File Offset: 0x00057D34
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RPC_Play(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player != null && this.PlayerIsMounted(player))
		{
			this.GameController.JoinTable(player);
		}
	}

	// Token: 0x04000416 RID: 1046
	[Header("Card Game")]
	[SerializeField]
	private global::GameObjectRef uiPrefab;

	// Token: 0x04000417 RID: 1047
	public global::ItemDefinition scrapItemDef;

	// Token: 0x04000418 RID: 1048
	[SerializeField]
	private global::GameObjectRef potPrefab;

	// Token: 0x04000419 RID: 1049
	public global::BaseCardGameEntity.PlayerStorageInfo[] playerStoragePoints;

	// Token: 0x0400041A RID: 1050
	[SerializeField]
	private global::GameObjectRef playerStoragePrefab;

	// Token: 0x0400041B RID: 1051
	private Facepunch.CardGames.CardGameController _gameCont;

	// Token: 0x0400041C RID: 1052
	public global::BaseCardGameEntity.CardGameOption gameOption;

	// Token: 0x0400041D RID: 1053
	private bool _disposed;

	// Token: 0x0400041E RID: 1054
	public global::EntityRef PotInstance;

	// Token: 0x0400041F RID: 1055
	private bool storageLinked;

	// Token: 0x020000A4 RID: 164
	[Serializable]
	public class PlayerStorageInfo
	{
		// Token: 0x06001082 RID: 4226 RVA: 0x00059B70 File Offset: 0x00057D70
		public global::CardGamePlayerStorage GetStorage()
		{
			global::BaseEntity baseEntity = this.storageInstance.Get(true);
			if (baseEntity != null && baseEntity.IsValid())
			{
				return baseEntity as global::CardGamePlayerStorage;
			}
			return null;
		}

		// Token: 0x04000420 RID: 1056
		public Transform storagePos;

		// Token: 0x04000421 RID: 1057
		public global::EntityRef storageInstance;
	}

	// Token: 0x020000A5 RID: 165
	public enum CardGameOption
	{
		// Token: 0x04000423 RID: 1059
		TexasHoldEm,
		// Token: 0x04000424 RID: 1060
		Blackjack
	}
}
