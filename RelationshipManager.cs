using System;
using System.Collections.Generic;
using System.Linq;
using CompanionServer;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000286 RID: 646
public class RelationshipManager : global::BaseEntity
{
	// Token: 0x06002A16 RID: 10774 RVA: 0x0010A27C File Offset: 0x0010847C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RelationshipManager.OnRpcMessage", 0))
		{
			if (rpc == 1684577101U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_ChangeRelationship ");
				}
				using (TimeWarning.New("SERVER_ChangeRelationship", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1684577101U, "SERVER_ChangeRelationship", this, player, 2UL))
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
							this.SERVER_ChangeRelationship(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_ChangeRelationship", true);
					}
				}
				return true;
			}
			if (rpc == 1239936737U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_ReceiveMugshot ");
				}
				using (TimeWarning.New("SERVER_ReceiveMugshot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1239936737U, "SERVER_ReceiveMugshot", this, player, 10UL))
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
							this.SERVER_ReceiveMugshot(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_ReceiveMugshot", true);
					}
				}
				return true;
			}
			if (rpc == 2178173141U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SendFreshContacts ");
				}
				using (TimeWarning.New("SERVER_SendFreshContacts", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2178173141U, "SERVER_SendFreshContacts", this, player, 1UL))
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
							this.SERVER_SendFreshContacts(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_SendFreshContacts", true);
					}
				}
				return true;
			}
			if (rpc == 290196604U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_UpdatePlayerNote ");
				}
				using (TimeWarning.New("SERVER_UpdatePlayerNote", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(290196604U, "SERVER_UpdatePlayerNote", this, player, 10UL))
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
							this.SERVER_UpdatePlayerNote(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_UpdatePlayerNote", true);
					}
				}
				return true;
			}
			if (rpc == 2865758366U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TryCreateTeam ");
				}
				using (TimeWarning.New("TryCreateTeam", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2865758366U, "TryCreateTeam", this, player, 1UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.TryCreateTeam(rpc2);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in TryCreateTeam", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x0010A9C0 File Offset: 0x00108BC0
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::RelationshipManager.contacts)
		{
			base.InvokeRepeating(new Action(this.UpdateReputations), 0f, 0.05f);
			base.InvokeRepeating(new Action(this.SendRelationships), 0f, 5f);
		}
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x0010AA14 File Offset: 0x00108C14
	public void UpdateReputations()
	{
		if (!global::RelationshipManager.contacts)
		{
			return;
		}
		if (global::BasePlayer.activePlayerList.Count == 0)
		{
			return;
		}
		if (this.lastReputationUpdateIndex >= global::BasePlayer.activePlayerList.Count)
		{
			this.lastReputationUpdateIndex = 0;
		}
		global::BasePlayer basePlayer = global::BasePlayer.activePlayerList[this.lastReputationUpdateIndex];
		if (basePlayer.requestingReputationUpdate)
		{
			int reputation = basePlayer.reputation;
			int reputationFor = this.GetReputationFor(basePlayer.userID);
			basePlayer.reputation = reputationFor;
			if (reputation != reputationFor)
			{
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			basePlayer.requestingReputationUpdate = false;
		}
		this.lastReputationUpdateIndex++;
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x0010AAA8 File Offset: 0x00108CA8
	public int GetReputationFor(ulong playerID)
	{
		int num = this.startingReputation;
		using (Dictionary<ulong, global::RelationshipManager.PlayerRelationships>.ValueCollection.Enumerator enumerator = this.relationships.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo;
				if (enumerator.Current.relations.TryGetValue(playerID, out playerRelationshipInfo))
				{
					if (playerRelationshipInfo.type == global::RelationshipManager.RelationshipType.Friend)
					{
						num++;
					}
					else if (playerRelationshipInfo.type == global::RelationshipManager.RelationshipType.Acquaintance)
					{
						if (playerRelationshipInfo.weight > 60)
						{
							num++;
						}
					}
					else if (playerRelationshipInfo.type == global::RelationshipManager.RelationshipType.Enemy)
					{
						num--;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x0010AB44 File Offset: 0x00108D44
	[ServerVar]
	public static void wipecontacts(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		if (global::RelationshipManager.ServerInstance == null)
		{
			return;
		}
		ulong num = basePlayer.userID.Get();
		if (global::RelationshipManager.ServerInstance.relationships.ContainsKey(num))
		{
			Debug.Log("Wiped contacts for :" + num.ToString());
			global::RelationshipManager.ServerInstance.relationships.Remove(num);
			global::RelationshipManager.ServerInstance.MarkRelationshipsDirtyFor(num);
			return;
		}
		Debug.Log("No contacts for :" + num.ToString());
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x0010ABD8 File Offset: 0x00108DD8
	[ServerVar]
	public static void wipe_all_contacts(ConsoleSystem.Arg arg)
	{
		if (arg.Player() == null)
		{
			return;
		}
		if (global::RelationshipManager.ServerInstance == null)
		{
			return;
		}
		if (!arg.HasArgs(1) || arg.Args[0] != "confirm")
		{
			Debug.Log("Please append the word 'confirm' at the end of the console command to execute");
			return;
		}
		global::RelationshipManager.ServerInstance.relationships.Clear();
		foreach (global::BasePlayer player in global::BasePlayer.activePlayerList)
		{
			global::RelationshipManager.ServerInstance.MarkRelationshipsDirtyFor(player);
		}
		Debug.Log("Wiped all contacts.");
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x0010AC8C File Offset: 0x00108E8C
	public float GetAcquaintanceMaxDist()
	{
		return global::RelationshipManager.seendistance;
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x0010AC94 File Offset: 0x00108E94
	public void UpdateAcquaintancesFor(global::BasePlayer player, float deltaSeconds)
	{
		global::RelationshipManager.PlayerRelationships playerRelationships = this.GetRelationships(player.userID);
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		global::BaseNetworkable.GetCloseConnections(player.transform.position, this.GetAcquaintanceMaxDist(), list);
		foreach (global::BasePlayer basePlayer in list)
		{
			if (!(basePlayer == player) && !basePlayer.isClient && basePlayer.IsAlive() && !basePlayer.IsSleeping() && !basePlayer.limitNetworking)
			{
				global::RelationshipManager.PlayerRelationshipInfo relations = playerRelationships.GetRelations(basePlayer.userID);
				if (Vector3.Distance(player.transform.position, basePlayer.transform.position) <= this.GetAcquaintanceMaxDist())
				{
					relations.lastSeenTime = UnityEngine.Time.realtimeSinceStartup;
					if ((relations.type == global::RelationshipManager.RelationshipType.NONE || relations.type == global::RelationshipManager.RelationshipType.Acquaintance) && ((global::BasePlayer.allowRelationshipServerOcclusion && player.SupportsServerOcclusion() && player.OcclusionLineOfSight(basePlayer, false, true)) || player.IsPlayerVisibleToUs(basePlayer, Vector3.zero, 1218519041)))
					{
						int num = Mathf.CeilToInt(deltaSeconds);
						if (player.InSafeZone() || basePlayer.InSafeZone())
						{
							num = 0;
						}
						if (relations.type != global::RelationshipManager.RelationshipType.Acquaintance || (relations.weight < 60 && num > 0))
						{
							this.SetRelationship(player, basePlayer, global::RelationshipManager.RelationshipType.Acquaintance, num, false);
						}
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x0010AE24 File Offset: 0x00109024
	public void SetSeen(global::BasePlayer player, global::BasePlayer otherPlayer)
	{
		ulong player2 = player.userID.Get();
		ulong player3 = otherPlayer.userID.Get();
		global::RelationshipManager.PlayerRelationshipInfo relations = this.GetRelationships(player2).GetRelations(player3);
		if (relations.type != global::RelationshipManager.RelationshipType.NONE)
		{
			relations.lastSeenTime = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x0010AE6C File Offset: 0x0010906C
	public bool CleanupOldContacts(global::RelationshipManager.PlayerRelationships ownerRelationships, ulong playerID, global::RelationshipManager.RelationshipType relationshipType = global::RelationshipManager.RelationshipType.Acquaintance)
	{
		int numberRelationships = this.GetNumberRelationships(playerID);
		if (numberRelationships < global::RelationshipManager.maxplayerrelationships)
		{
			return true;
		}
		List<ulong> list = Facepunch.Pool.Get<List<ulong>>();
		foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerRelationshipInfo> keyValuePair in ownerRelationships.relations)
		{
			if (keyValuePair.Value.type == relationshipType && UnityEngine.Time.realtimeSinceStartup - keyValuePair.Value.lastSeenTime > (float)global::RelationshipManager.forgetafterminutes * 60f)
			{
				list.Add(keyValuePair.Key);
				global::BasePlayer basePlayer = global::BasePlayer.FindByID(keyValuePair.Key);
				if (basePlayer)
				{
					basePlayer.requestingReputationUpdate = true;
				}
			}
		}
		int count = list.Count;
		foreach (ulong player in list)
		{
			ownerRelationships.Forget(player);
		}
		Facepunch.Pool.FreeUnmanaged<ulong>(ref list);
		return numberRelationships - count < global::RelationshipManager.maxplayerrelationships;
	}

	// Token: 0x06002A20 RID: 10784 RVA: 0x0010AF88 File Offset: 0x00109188
	public void ForceRelationshipByID(global::BasePlayer player, ulong otherPlayerID, global::RelationshipManager.RelationshipType newType, int weight, bool sendImmediate = false)
	{
		if (!global::RelationshipManager.contacts)
		{
			return;
		}
		if (player == null)
		{
			return;
		}
		if (player.userID == otherPlayerID)
		{
			return;
		}
		if (player.IsNpc)
		{
			return;
		}
		ulong player2 = player.userID.Get();
		if (!this.HasRelations(player2, otherPlayerID))
		{
			return;
		}
		global::RelationshipManager.PlayerRelationshipInfo relations = this.GetRelationships(player2).GetRelations(otherPlayerID);
		if (relations.type != newType)
		{
			relations.weight = 0;
		}
		relations.type = newType;
		relations.weight += weight;
		if (sendImmediate)
		{
			this.SendRelationshipsFor(player);
		}
		else
		{
			this.MarkRelationshipsDirtyFor(player);
		}
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(otherPlayerID);
		if (basePlayer != null)
		{
			basePlayer.requestingReputationUpdate = true;
		}
	}

	// Token: 0x06002A21 RID: 10785 RVA: 0x0010B038 File Offset: 0x00109238
	public void SetRelationship(global::BasePlayer player, global::BasePlayer otherPlayer, global::RelationshipManager.RelationshipType type, int weight = 1, bool sendImmediate = false)
	{
		if (!global::RelationshipManager.contacts)
		{
			return;
		}
		ulong num = player.userID.Get();
		ulong num2 = otherPlayer.userID.Get();
		if (player == null)
		{
			return;
		}
		if (player == otherPlayer)
		{
			return;
		}
		if (player.IsNpc)
		{
			return;
		}
		if (otherPlayer != null && otherPlayer.IsNpc)
		{
			return;
		}
		if (Interface.CallHook("CanSetRelationship", player, otherPlayer, type, weight) != null)
		{
			return;
		}
		global::RelationshipManager.PlayerRelationships playerRelationships = this.GetRelationships(num);
		otherPlayer.requestingReputationUpdate = true;
		if (!this.CleanupOldContacts(playerRelationships, num, global::RelationshipManager.RelationshipType.Acquaintance))
		{
			this.CleanupOldContacts(playerRelationships, num, global::RelationshipManager.RelationshipType.Enemy);
		}
		global::RelationshipManager.PlayerRelationshipInfo relations = playerRelationships.GetRelations(num2);
		bool flag = false;
		if (relations.type != type)
		{
			flag = true;
			relations.weight = 0;
		}
		relations.type = type;
		relations.weight += weight;
		float num3 = UnityEngine.Time.realtimeSinceStartup - relations.lastMugshotTime;
		if (flag || relations.mugshotCrc == 0U || num3 >= global::RelationshipManager.mugshotUpdateInterval)
		{
			bool flag2 = otherPlayer.IsAlive();
			bool flag3 = player.SecondsSinceAttacked > 10f && !player.IsAiming;
			float num4 = 100f;
			if (flag3)
			{
				Vector3 normalized = (otherPlayer.eyes.position - player.eyes.position).normalized;
				bool flag4 = Vector3.Dot(player.eyes.HeadForward(), normalized) >= 0.6f;
				float num5 = Vector3Ex.Distance2D(player.transform.position, otherPlayer.transform.position);
				if (flag2 && num5 < num4 && flag4)
				{
					base.ClientRPC(global::RpcTarget.Player("CLIENT_DoMugshot", player), num2);
					relations.lastMugshotTime = UnityEngine.Time.realtimeSinceStartup;
				}
			}
		}
		if (sendImmediate)
		{
			this.SendRelationshipsFor(player);
			return;
		}
		this.MarkRelationshipsDirtyFor(player);
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x0010B208 File Offset: 0x00109408
	public ProtoBuf.RelationshipManager.PlayerRelationships GetRelationshipSaveByID(ulong playerID)
	{
		ProtoBuf.RelationshipManager.PlayerRelationships playerRelationships = Facepunch.Pool.Get<ProtoBuf.RelationshipManager.PlayerRelationships>();
		global::RelationshipManager.PlayerRelationships playerRelationships2 = this.GetRelationships(playerID);
		if (playerRelationships2 != null)
		{
			playerRelationships.playerID = playerID;
			playerRelationships.relations = Facepunch.Pool.Get<List<ProtoBuf.RelationshipManager.PlayerRelationshipInfo>>();
			foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerRelationshipInfo> keyValuePair in playerRelationships2.relations)
			{
				playerRelationships.relations.Add(keyValuePair.Value.ToProto());
			}
			return playerRelationships;
		}
		return null;
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x0010B294 File Offset: 0x00109494
	public void MarkRelationshipsDirtyFor(ulong playerID)
	{
		global::BasePlayer basePlayer = global::RelationshipManager.FindByID(playerID);
		if (basePlayer)
		{
			this.MarkRelationshipsDirtyFor(basePlayer);
		}
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x0010B2B8 File Offset: 0x001094B8
	public static void ForceSendRelationships(global::BasePlayer player)
	{
		if (global::RelationshipManager.ServerInstance)
		{
			global::RelationshipManager.ServerInstance.MarkRelationshipsDirtyFor(player);
		}
	}

	// Token: 0x06002A25 RID: 10789 RVA: 0x0010B2D4 File Offset: 0x001094D4
	public void MarkRelationshipsDirtyFor(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (!global::RelationshipManager._dirtyRelationshipPlayers.Contains(player))
		{
			global::RelationshipManager._dirtyRelationshipPlayers.Add(player);
		}
	}

	// Token: 0x06002A26 RID: 10790 RVA: 0x0010B2F8 File Offset: 0x001094F8
	public void SendRelationshipsFor(global::BasePlayer player)
	{
		if (!global::RelationshipManager.contacts)
		{
			return;
		}
		ulong playerID = player.userID.Get();
		using (ProtoBuf.RelationshipManager.PlayerRelationships relationshipSaveByID = this.GetRelationshipSaveByID(playerID))
		{
			base.ClientRPC(global::RpcTarget.Player("CLIENT_RecieveLocalRelationships", player), relationshipSaveByID);
		}
	}

	// Token: 0x06002A27 RID: 10791 RVA: 0x0010B350 File Offset: 0x00109550
	public void SendRelationships()
	{
		if (!global::RelationshipManager.contacts)
		{
			return;
		}
		foreach (global::BasePlayer basePlayer in global::RelationshipManager._dirtyRelationshipPlayers)
		{
			if (!(basePlayer == null) && basePlayer.IsConnected && !basePlayer.IsSleeping())
			{
				this.SendRelationshipsFor(basePlayer);
			}
		}
		global::RelationshipManager._dirtyRelationshipPlayers.Clear();
	}

	// Token: 0x06002A28 RID: 10792 RVA: 0x0010B3D0 File Offset: 0x001095D0
	public int GetNumberRelationships(ulong player)
	{
		global::RelationshipManager.PlayerRelationships playerRelationships;
		if (this.relationships.TryGetValue(player, out playerRelationships))
		{
			return playerRelationships.relations.Count;
		}
		return 0;
	}

	// Token: 0x06002A29 RID: 10793 RVA: 0x0010B3FC File Offset: 0x001095FC
	public bool HasRelations(ulong player, ulong otherPlayer)
	{
		global::RelationshipManager.PlayerRelationships playerRelationships;
		return this.relationships.TryGetValue(player, out playerRelationships) && playerRelationships.relations.ContainsKey(otherPlayer);
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x0010B42C File Offset: 0x0010962C
	public global::RelationshipManager.PlayerRelationships GetRelationships(ulong player)
	{
		global::RelationshipManager.PlayerRelationships result;
		if (this.relationships.TryGetValue(player, out result))
		{
			return result;
		}
		global::RelationshipManager.PlayerRelationships playerRelationships = Facepunch.Pool.Get<global::RelationshipManager.PlayerRelationships>();
		playerRelationships.ownerPlayer = player;
		this.relationships.Add(player, playerRelationships);
		return playerRelationships;
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x0010B468 File Offset: 0x00109668
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void SERVER_SendFreshContacts(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player)
		{
			this.SendRelationshipsFor(player);
		}
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x0010B48C File Offset: 0x0010968C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	public void SERVER_ChangeRelationship(global::BaseEntity.RPCMessage msg)
	{
		global::EncryptedValue<ulong> userID = msg.player.userID;
		ulong num = msg.read.UInt64();
		int num2 = Mathf.Clamp(msg.read.Int32(), 0, 3);
		global::RelationshipManager.PlayerRelationships playerRelationships = this.GetRelationships(userID);
		playerRelationships.GetRelations(num);
		global::BasePlayer player = msg.player;
		global::RelationshipManager.RelationshipType relationshipType = (global::RelationshipManager.RelationshipType)num2;
		if (num2 == 0)
		{
			if (playerRelationships.Forget(num))
			{
				this.SendRelationshipsFor(player);
			}
			return;
		}
		global::BasePlayer basePlayer = global::RelationshipManager.FindByID(num);
		if (basePlayer == null)
		{
			this.ForceRelationshipByID(player, num, relationshipType, 0, true);
			return;
		}
		this.SetRelationship(player, basePlayer, relationshipType, 1, true);
	}

	// Token: 0x06002A2D RID: 10797 RVA: 0x0010B524 File Offset: 0x00109724
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	public void SERVER_UpdatePlayerNote(global::BaseEntity.RPCMessage msg)
	{
		global::EncryptedValue<ulong> userID = msg.player.userID;
		ulong player = msg.read.UInt64();
		string notes = msg.read.String(256, false);
		this.GetRelationships(userID).GetRelations(player).notes = notes;
		this.MarkRelationshipsDirtyFor(userID);
	}

	// Token: 0x06002A2E RID: 10798 RVA: 0x0010B580 File Offset: 0x00109780
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_ReceiveMugshot(global::BaseEntity.RPCMessage msg)
	{
		global::EncryptedValue<ulong> userID = msg.player.userID;
		ulong num = msg.read.UInt64();
		uint num2 = msg.read.UInt32();
		byte[] array = msg.read.BytesWithSize(65536U, false);
		if (array == null || !global::ImageProcessing.IsValidJPG(array, 256, 512))
		{
			return;
		}
		global::RelationshipManager.PlayerRelationships playerRelationships;
		global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo;
		if (!this.relationships.TryGetValue(userID, out playerRelationships) || !playerRelationships.relations.TryGetValue(num, out playerRelationshipInfo))
		{
			return;
		}
		uint steamIdHash = global::RelationshipManager.GetSteamIdHash(userID, num);
		uint num3 = global::FileStorage.server.Store(array, global::FileStorage.Type.jpg, this.net.ID, steamIdHash);
		if (num3 != num2)
		{
			Debug.LogWarning("Client/Server FileStorage CRC differs");
		}
		if (num3 != playerRelationshipInfo.mugshotCrc)
		{
			global::FileStorage.server.RemoveExact(playerRelationshipInfo.mugshotCrc, global::FileStorage.Type.jpg, this.net.ID, steamIdHash);
		}
		playerRelationshipInfo.mugshotCrc = num3;
		this.MarkRelationshipsDirtyFor(userID);
	}

	// Token: 0x06002A2F RID: 10799 RVA: 0x0010B678 File Offset: 0x00109878
	private void DeleteMugshot(ulong steamId, ulong targetSteamId, uint crc)
	{
		if (crc == 0U)
		{
			return;
		}
		uint steamIdHash = global::RelationshipManager.GetSteamIdHash(steamId, targetSteamId);
		global::FileStorage.server.RemoveExact(crc, global::FileStorage.Type.jpg, this.net.ID, steamIdHash);
	}

	// Token: 0x06002A30 RID: 10800 RVA: 0x0010B6AC File Offset: 0x001098AC
	public static uint GetSteamIdHash(ulong requesterSteamId, ulong targetSteamId)
	{
		return (uint)((requesterSteamId & 65535UL) << 16 | (targetSteamId & 65535UL));
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06002A32 RID: 10802 RVA: 0x0010B6E4 File Offset: 0x001098E4
	// (set) Token: 0x06002A31 RID: 10801 RVA: 0x0010B6C4 File Offset: 0x001098C4
	[ServerVar]
	public static int maxTeamSize
	{
		get
		{
			return global::RelationshipManager.maxTeamSize_Internal;
		}
		set
		{
			global::RelationshipManager.maxTeamSize_Internal = value;
			if (global::RelationshipManager.ServerInstance)
			{
				global::RelationshipManager.ServerInstance.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x0010B6EC File Offset: 0x001098EC
	public int GetMaxTeamSize()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode)
		{
			return activeGameMode.GetMaxRelationshipTeamSize();
		}
		return global::RelationshipManager.maxTeamSize;
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06002A34 RID: 10804 RVA: 0x0010B714 File Offset: 0x00109914
	// (set) Token: 0x06002A35 RID: 10805 RVA: 0x0010B71C File Offset: 0x0010991C
	public static global::RelationshipManager ServerInstance { get; private set; }

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06002A36 RID: 10806 RVA: 0x0010B724 File Offset: 0x00109924
	// (set) Token: 0x06002A37 RID: 10807 RVA: 0x0010B72C File Offset: 0x0010992C
	public global::RelationshipManagerDB Database { get; private set; }

	// Token: 0x06002A38 RID: 10808 RVA: 0x0010B738 File Offset: 0x00109938
	public void OnEnable()
	{
		if (base.isServer)
		{
			if (global::RelationshipManager.ServerInstance != null)
			{
				Debug.LogError("Major fuckup! RelationshipManager spawned twice, Contact Developers!");
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::RelationshipManager.ServerInstance = this;
		}
	}

	// Token: 0x06002A39 RID: 10809 RVA: 0x0010B76C File Offset: 0x0010996C
	public void OnDestroy()
	{
		if (base.isServer)
		{
			global::RelationshipManager.ServerInstance = null;
		}
		global::RelationshipManagerDB database = this.Database;
		if (database != null)
		{
			database.Close();
		}
		this.Database = null;
	}

	// Token: 0x06002A3A RID: 10810 RVA: 0x0010B794 File Offset: 0x00109994
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			try
			{
				global::RelationshipManagerDB database = this.Database;
				if (database != null)
				{
					database.Close();
				}
				this.Database = null;
				this.Database = new global::RelationshipManagerDB();
				this.Database.Open(string.Format("{0}/relationship.{1}.db", ConVar.Server.rootFolder, 281), true);
				this.Database.Initialize();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x06002A3B RID: 10811 RVA: 0x0010B81C File Offset: 0x00109A1C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.relationshipManager = Facepunch.Pool.Get<ProtoBuf.RelationshipManager>();
		info.msg.relationshipManager.maxTeamSize = global::RelationshipManager.maxTeamSize;
		if (info.forDisk)
		{
			info.msg.relationshipManager.teamList = Facepunch.Pool.Get<List<ProtoBuf.PlayerTeam>>();
			foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerTeam> keyValuePair in this.teams)
			{
				global::RelationshipManager.PlayerTeam value = keyValuePair.Value;
				if (value != null)
				{
					ProtoBuf.PlayerTeam playerTeam = Facepunch.Pool.Get<ProtoBuf.PlayerTeam>();
					playerTeam.teamLeader = value.teamLeader;
					playerTeam.teamID = value.teamID;
					playerTeam.teamName = value.teamName;
					playerTeam.joinKey = value.joinKey;
					playerTeam.members = Facepunch.Pool.Get<List<ProtoBuf.PlayerTeam.TeamMember>>();
					playerTeam.invites = Facepunch.Pool.Get<List<ulong>>();
					foreach (ulong item in value.invites)
					{
						playerTeam.invites.Add(item);
					}
					foreach (ulong num in value.members)
					{
						ProtoBuf.PlayerTeam.TeamMember teamMember = Facepunch.Pool.Get<ProtoBuf.PlayerTeam.TeamMember>();
						global::BasePlayer basePlayer = global::RelationshipManager.FindByID(num);
						teamMember.displayName = ((basePlayer != null) ? basePlayer.displayName : (SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(num) ?? "DEAD"));
						teamMember.userID = num;
						playerTeam.members.Add(teamMember);
					}
					info.msg.relationshipManager.teamList.Add(playerTeam);
				}
			}
			info.msg.relationshipManager.relationships = Facepunch.Pool.Get<List<ProtoBuf.RelationshipManager.PlayerRelationships>>();
			foreach (ulong num2 in this.relationships.Keys)
			{
				global::RelationshipManager.PlayerRelationships playerRelationships = this.relationships[num2];
				ProtoBuf.RelationshipManager.PlayerRelationships relationshipSaveByID = this.GetRelationshipSaveByID(num2);
				info.msg.relationshipManager.relationships.Add(relationshipSaveByID);
			}
		}
	}

	// Token: 0x06002A3C RID: 10812 RVA: 0x0010BAC4 File Offset: 0x00109CC4
	public void DisbandTeam(global::RelationshipManager.PlayerTeam teamToDisband)
	{
		if (Interface.CallHook("OnTeamDisband", teamToDisband) != null)
		{
			return;
		}
		this.teams.Remove(teamToDisband.teamID);
		Interface.CallHook("OnTeamDisbanded", teamToDisband);
		Facepunch.Pool.Free<global::RelationshipManager.PlayerTeam>(ref teamToDisband);
	}

	// Token: 0x06002A3D RID: 10813 RVA: 0x0010BAFC File Offset: 0x00109CFC
	public static global::BasePlayer FindByID(ulong userID)
	{
		global::BasePlayer basePlayer = null;
		if (global::RelationshipManager.ServerInstance.cachedPlayers.TryGetValue(userID, out basePlayer))
		{
			if (basePlayer != null)
			{
				return basePlayer;
			}
			global::RelationshipManager.ServerInstance.cachedPlayers.Remove(userID);
		}
		global::BasePlayer basePlayer2 = global::BasePlayer.FindByID(userID);
		if (!basePlayer2)
		{
			basePlayer2 = global::BasePlayer.FindSleeping(userID);
		}
		if (basePlayer2 != null)
		{
			global::RelationshipManager.ServerInstance.cachedPlayers.Add(userID, basePlayer2);
		}
		return basePlayer2;
	}

	// Token: 0x06002A3E RID: 10814 RVA: 0x0010BB6C File Offset: 0x00109D6C
	public global::RelationshipManager.PlayerTeam FindTeam(ulong TeamID)
	{
		if (this.teams.ContainsKey(TeamID))
		{
			return this.teams[TeamID];
		}
		return null;
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x0010BB8C File Offset: 0x00109D8C
	public global::RelationshipManager.PlayerTeam FindPlayersTeam(ulong userID)
	{
		global::RelationshipManager.PlayerTeam result;
		if (this.playerToTeam.TryGetValue(userID, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x0010BBAC File Offset: 0x00109DAC
	public bool IsPlayerInTeam(ulong userId)
	{
		return this.playerToTeam.ContainsKey(userId);
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x0010BBBC File Offset: 0x00109DBC
	public global::RelationshipManager.PlayerTeam FindByJoinKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		return this.teams.Values.FirstOrDefault((global::RelationshipManager.PlayerTeam x) => x.joinKey == key);
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x0010BC04 File Offset: 0x00109E04
	public global::RelationshipManager.PlayerTeam CreatePartyTeam(string joinKey)
	{
		global::RelationshipManager.PlayerTeam playerTeam = this.CreateTeam();
		playerTeam.usePartySpawn = true;
		playerTeam.joinKey = joinKey;
		return playerTeam;
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x0010BC1C File Offset: 0x00109E1C
	public global::RelationshipManager.PlayerTeam CreateTeam()
	{
		global::RelationshipManager.PlayerTeam playerTeam = Facepunch.Pool.Get<global::RelationshipManager.PlayerTeam>();
		playerTeam.teamID = this.Database.IncrementLastTeamIndex();
		playerTeam.teamStartTime = UnityEngine.Time.realtimeSinceStartup;
		this.teams.Add(playerTeam.teamID, playerTeam);
		return playerTeam;
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x0010BC60 File Offset: 0x00109E60
	private global::RelationshipManager.PlayerTeam CreateTeam(ulong customId)
	{
		global::RelationshipManager.PlayerTeam playerTeam = Facepunch.Pool.Get<global::RelationshipManager.PlayerTeam>();
		playerTeam.teamID = customId;
		playerTeam.teamStartTime = UnityEngine.Time.realtimeSinceStartup;
		this.teams.Add(playerTeam.teamID, playerTeam);
		return playerTeam;
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x0010BC98 File Offset: 0x00109E98
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	private void TryCreateTeam(global::BaseEntity.RPCMessage rpc)
	{
		if (global::RelationshipManager.maxTeamSize == 0)
		{
			return;
		}
		global::RelationshipManager.TryCreateTeam(rpc.player);
	}

	// Token: 0x06002A46 RID: 10822 RVA: 0x0010BCB0 File Offset: 0x00109EB0
	[ServerVar]
	public static void trycreateteam(ConsoleSystem.Arg arg)
	{
		if (global::RelationshipManager.maxTeamSize == 0)
		{
			arg.ReplyWith("Teams are disabled on this server");
			return;
		}
		global::RelationshipManager.TryCreateTeam(arg.Player());
	}

	// Token: 0x06002A47 RID: 10823 RVA: 0x0010BCD0 File Offset: 0x00109ED0
	private static void TryCreateTeam(global::BasePlayer player)
	{
		if (player.currentTeam != 0UL)
		{
			return;
		}
		if (Interface.CallHook("OnTeamCreate", player) != null)
		{
			return;
		}
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.CreateTeam();
		playerTeam.teamLeader = player.userID;
		playerTeam.AddPlayer(player, false);
		Facepunch.Rust.Analytics.Azure.OnTeamChanged("created", playerTeam.teamID, player.userID, player.userID, playerTeam.members);
		Interface.CallHook("OnTeamCreated", player, playerTeam);
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x0010BD54 File Offset: 0x00109F54
	[ServerUserVar]
	public static void promote(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer.currentTeam == 0UL)
		{
			return;
		}
		global::BasePlayer lookingAtPlayer = global::RelationshipManager.GetLookingAtPlayer(basePlayer);
		if (lookingAtPlayer == null)
		{
			return;
		}
		if (lookingAtPlayer.IsDead())
		{
			return;
		}
		if (lookingAtPlayer == basePlayer)
		{
			return;
		}
		if (lookingAtPlayer.currentTeam == basePlayer.currentTeam)
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.teams[basePlayer.currentTeam];
			if (playerTeam != null && playerTeam.teamLeader == basePlayer.userID)
			{
				playerTeam.SetTeamLeader(lookingAtPlayer.userID);
			}
		}
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x0010BDE0 File Offset: 0x00109FE0
	[ServerUserVar]
	public static void promote_id(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer.currentTeam == 0UL)
		{
			return;
		}
		global::BasePlayer playerOrSleeperOrBot = arg.GetPlayerOrSleeperOrBot(0);
		if (playerOrSleeperOrBot == null)
		{
			return;
		}
		if (playerOrSleeperOrBot.IsDead())
		{
			return;
		}
		if (playerOrSleeperOrBot == basePlayer)
		{
			return;
		}
		if (playerOrSleeperOrBot.currentTeam == basePlayer.currentTeam)
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.teams[basePlayer.currentTeam];
			if (playerTeam != null && playerTeam.teamLeader == basePlayer.userID)
			{
				playerTeam.SetTeamLeader(playerOrSleeperOrBot.userID);
			}
		}
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x0010BE70 File Offset: 0x0010A070
	[ServerUserVar]
	public static void leaveteam(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		if (basePlayer.currentTeam == 0UL)
		{
			return;
		}
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(basePlayer.currentTeam);
		if (playerTeam != null)
		{
			if (Interface.CallHook("OnTeamLeave", playerTeam, basePlayer) != null)
			{
				return;
			}
			playerTeam.RemovePlayer(basePlayer.userID);
			basePlayer.ClearTeam();
		}
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x0010BED4 File Offset: 0x0010A0D4
	[ServerUserVar]
	public static void acceptinvite(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		if (basePlayer.currentTeam != 0UL)
		{
			return;
		}
		ulong @ulong = arg.GetULong(0, 0UL);
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(@ulong);
		if (playerTeam == null)
		{
			basePlayer.ClearPendingInvite();
			return;
		}
		if (Interface.CallHook("OnTeamAcceptInvite", playerTeam, basePlayer) != null)
		{
			return;
		}
		playerTeam.AcceptInvite(basePlayer);
	}

	// Token: 0x06002A4C RID: 10828 RVA: 0x0010BF34 File Offset: 0x0010A134
	[ServerUserVar]
	public static void rejectinvite(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		if (basePlayer.currentTeam != 0UL)
		{
			return;
		}
		ulong @ulong = arg.GetULong(0, 0UL);
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(@ulong);
		if (playerTeam == null)
		{
			basePlayer.ClearPendingInvite();
			return;
		}
		if (Interface.CallHook("OnTeamRejectInvite", basePlayer, playerTeam) != null)
		{
			return;
		}
		playerTeam.RejectInvite(basePlayer);
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x0010BF94 File Offset: 0x0010A194
	public static global::BasePlayer GetLookingAtPlayer(global::BasePlayer source)
	{
		RaycastHit hit;
		if (UnityEngine.Physics.Raycast(source.eyes.position, source.eyes.HeadForward(), out hit, 5f, 1218652417, QueryTriggerInteraction.Ignore))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity)
			{
				return entity.GetComponent<global::BasePlayer>();
			}
		}
		return null;
	}

	// Token: 0x06002A4E RID: 10830 RVA: 0x0010BFE4 File Offset: 0x0010A1E4
	[ServerVar]
	public static void sleeptoggle(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		RaycastHit hit;
		if (UnityEngine.Physics.Raycast(basePlayer.eyes.position, basePlayer.eyes.HeadForward(), out hit, 5f, 1218652417, QueryTriggerInteraction.Ignore))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity)
			{
				global::BasePlayer component = entity.GetComponent<global::BasePlayer>();
				if (component && component != basePlayer && !component.IsNpc)
				{
					if (component.IsSleeping())
					{
						component.EndSleeping();
						return;
					}
					component.StartSleeping();
				}
			}
		}
	}

	// Token: 0x06002A4F RID: 10831 RVA: 0x0010C070 File Offset: 0x0010A270
	[ServerUserVar]
	public static void kickmember(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(basePlayer.currentTeam);
		if (playerTeam == null)
		{
			return;
		}
		if (playerTeam.GetLeader() != basePlayer)
		{
			return;
		}
		ulong @ulong = arg.GetULong(0, 0UL);
		if (basePlayer.userID == @ulong)
		{
			return;
		}
		if (Interface.CallHook("OnTeamKick", playerTeam, basePlayer, @ulong) != null)
		{
			return;
		}
		playerTeam.RemovePlayer(@ulong);
	}

	// Token: 0x06002A50 RID: 10832 RVA: 0x0010C0EC File Offset: 0x0010A2EC
	[ServerUserVar]
	public static void sendinvite(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(basePlayer.currentTeam);
		if (playerTeam == null)
		{
			return;
		}
		if (playerTeam.GetLeader() == null)
		{
			return;
		}
		if (playerTeam.GetLeader() != basePlayer)
		{
			return;
		}
		ulong @ulong = arg.GetULong(0, 0UL);
		if (@ulong == 0UL)
		{
			return;
		}
		global::BasePlayer basePlayer2 = global::BaseNetworkable.serverEntities.Find(new NetworkableId(@ulong)) as global::BasePlayer;
		if (basePlayer2 && basePlayer2 != basePlayer && !basePlayer2.IsNpc && basePlayer2.currentTeam == 0UL)
		{
			float num = 7f;
			if (Vector3.Distance(basePlayer2.transform.position, basePlayer.transform.position) > num)
			{
				return;
			}
			if (Interface.CallHook("IOnTeamInvite", basePlayer, basePlayer2) != null)
			{
				return;
			}
			if (Interface.CallHook("OnTeamMemberInvite", playerTeam, basePlayer, basePlayer2.userID.Get(), false) != null)
			{
				return;
			}
			playerTeam.SendInvite(basePlayer2);
		}
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x0010C1DC File Offset: 0x0010A3DC
	public bool HasPendingInvite(ulong forPlayer, out ulong foundTeamID)
	{
		foundTeamID = 0UL;
		foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerTeam> keyValuePair in this.teams)
		{
			if (keyValuePair.Value.invites.Contains(forPlayer))
			{
				foundTeamID = keyValuePair.Key;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002A52 RID: 10834 RVA: 0x0010C250 File Offset: 0x0010A450
	public bool GetTeamLeaderInfo(ulong teamID, out string leaderDisplayName, out ulong leaderID)
	{
		leaderDisplayName = string.Empty;
		leaderID = 0UL;
		global::RelationshipManager.PlayerTeam playerTeam;
		if (this.teams.TryGetValue(teamID, out playerTeam))
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindAwakeOrSleepingByID(playerTeam.teamLeader);
			if (basePlayer != null)
			{
				leaderDisplayName = basePlayer.displayName;
				leaderID = basePlayer.userID;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002A53 RID: 10835 RVA: 0x0010C2A8 File Offset: 0x0010A4A8
	[ServerUserVar]
	public static void sendofflineinvite(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(basePlayer.currentTeam);
		if (playerTeam == null)
		{
			return;
		}
		if (playerTeam.GetLeader() == null)
		{
			return;
		}
		if (playerTeam.GetLeader() != basePlayer)
		{
			return;
		}
		ulong @ulong = arg.GetULong(0, 0UL);
		if (@ulong == 0UL)
		{
			return;
		}
		global::BasePlayer basePlayer2 = global::BasePlayer.FindAwakeOrSleepingByID(@ulong);
		if (basePlayer2 != null && !basePlayer2.GetInfoBool("client.allowteaminvitesremoteplayers", true))
		{
			basePlayer.ShowToast(global::GameTip.Styles.Error, global::RelationshipManager.RemoteInvitesBlocked, false, Array.Empty<string>());
			return;
		}
		if (basePlayer2 == null || (!basePlayer2.IsNpc && basePlayer2.currentTeam == 0UL))
		{
			if (Interface.CallHook("OnTeamMemberInvite", playerTeam, basePlayer, @ulong, true) != null)
			{
				return;
			}
			playerTeam.SendInvite(basePlayer2, @ulong);
		}
	}

	// Token: 0x06002A54 RID: 10836 RVA: 0x0010C36C File Offset: 0x0010A56C
	[ServerVar]
	public static void fakeinvite(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		ulong @ulong = arg.GetULong(0, 0UL);
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(@ulong);
		if (playerTeam == null)
		{
			return;
		}
		if (basePlayer.currentTeam != 0UL)
		{
			Debug.Log("already in team");
		}
		playerTeam.SendInvite(basePlayer);
		Debug.Log("sent bot invite");
	}

	// Token: 0x06002A55 RID: 10837 RVA: 0x0010C3C0 File Offset: 0x0010A5C0
	[ServerVar]
	public static void addtoteam(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(basePlayer.currentTeam);
		if (playerTeam == null)
		{
			return;
		}
		if (playerTeam.GetLeader() == null)
		{
			return;
		}
		if (playerTeam.GetLeader() != basePlayer)
		{
			return;
		}
		RaycastHit hit;
		if (UnityEngine.Physics.Raycast(basePlayer.eyes.position, basePlayer.eyes.HeadForward(), out hit, 5f, 1218652417, QueryTriggerInteraction.Ignore))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity)
			{
				global::BasePlayer component = entity.GetComponent<global::BasePlayer>();
				if (component && component != basePlayer && !component.IsNpc)
				{
					playerTeam.AddPlayer(component, false);
				}
			}
		}
	}

	// Token: 0x06002A56 RID: 10838 RVA: 0x0010C470 File Offset: 0x0010A670
	[ServerVar]
	public static string createAndAddToTeam(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		uint @uint = arg.GetUInt(0, 0U);
		RaycastHit hit;
		if (UnityEngine.Physics.Raycast(basePlayer.eyes.position, basePlayer.eyes.HeadForward(), out hit, 5f, 1218652417, QueryTriggerInteraction.Ignore))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity)
			{
				global::BasePlayer component = entity.GetComponent<global::BasePlayer>();
				if (component && component != basePlayer && !component.IsNpc)
				{
					if (component.currentTeam != 0UL)
					{
						return component.displayName + " is already in a team";
					}
					if (global::RelationshipManager.ServerInstance.FindTeam((ulong)@uint) != null)
					{
						global::RelationshipManager.ServerInstance.FindTeam((ulong)@uint).AddPlayer(component, false);
						return string.Format("Added {0} to existing team {1}", component.displayName, @uint);
					}
					global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.CreateTeam((ulong)@uint);
					playerTeam.teamLeader = component.userID;
					playerTeam.AddPlayer(component, false);
					return string.Format("Added {0} to team {1}", component.displayName, @uint);
				}
			}
		}
		return "Unable to find valid player in front";
	}

	// Token: 0x06002A57 RID: 10839 RVA: 0x0010C594 File Offset: 0x0010A794
	public static bool TeamsEnabled()
	{
		return global::RelationshipManager.maxTeamSize > 0;
	}

	// Token: 0x06002A58 RID: 10840 RVA: 0x0010C5A0 File Offset: 0x0010A7A0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.relationshipManager != null)
		{
			foreach (ProtoBuf.PlayerTeam playerTeam in info.msg.relationshipManager.teamList)
			{
				global::RelationshipManager.PlayerTeam playerTeam2 = Facepunch.Pool.Get<global::RelationshipManager.PlayerTeam>();
				playerTeam2.teamLeader = playerTeam.teamLeader;
				playerTeam2.teamID = playerTeam.teamID;
				playerTeam2.teamName = playerTeam.teamName;
				playerTeam2.joinKey = playerTeam.joinKey;
				playerTeam2.members = new List<ulong>();
				playerTeam2.invites = new List<ulong>();
				foreach (ulong item in playerTeam.invites)
				{
					playerTeam2.invites.Add(item);
				}
				foreach (ProtoBuf.PlayerTeam.TeamMember teamMember in playerTeam.members)
				{
					playerTeam2.members.Add(teamMember.userID);
				}
				this.teams[playerTeam2.teamID] = playerTeam2;
			}
			foreach (global::RelationshipManager.PlayerTeam playerTeam3 in this.teams.Values)
			{
				foreach (ulong num in playerTeam3.members)
				{
					this.playerToTeam[num] = playerTeam3;
					global::BasePlayer basePlayer = global::RelationshipManager.FindByID(num);
					if (basePlayer != null && basePlayer.currentTeam != playerTeam3.teamID)
					{
						Debug.LogWarning(string.Format("Player {0} has the wrong teamID: got {1}, expected {2}. Fixing automatically.", num, basePlayer.currentTeam, playerTeam3.teamID));
						basePlayer.currentTeam = playerTeam3.teamID;
					}
				}
			}
			foreach (ProtoBuf.RelationshipManager.PlayerRelationships playerRelationships in info.msg.relationshipManager.relationships)
			{
				ulong playerID = playerRelationships.playerID;
				global::RelationshipManager.PlayerRelationships playerRelationships2 = this.GetRelationships(playerID);
				playerRelationships2.ClearRelations();
				foreach (ProtoBuf.RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo in playerRelationships.relations)
				{
					global::RelationshipManager.PlayerRelationshipInfo value = global::RelationshipManager.PlayerRelationshipInfo.FromProto(playerRelationshipInfo);
					playerRelationships2.relations.Add(playerRelationshipInfo.playerID, value);
				}
			}
		}
	}

	// Token: 0x04001711 RID: 5905
	[ReplicatedVar(Default = "true")]
	public static bool contacts = true;

	// Token: 0x04001712 RID: 5906
	public const global::FileStorage.Type MugshotFileFormat = global::FileStorage.Type.jpg;

	// Token: 0x04001713 RID: 5907
	private const int MugshotResolution = 256;

	// Token: 0x04001714 RID: 5908
	private const int MugshotMaxFileSize = 65536;

	// Token: 0x04001715 RID: 5909
	private const float MugshotMaxDistance = 50f;

	// Token: 0x04001716 RID: 5910
	public Dictionary<ulong, global::RelationshipManager.PlayerRelationships> relationships = new Dictionary<ulong, global::RelationshipManager.PlayerRelationships>();

	// Token: 0x04001717 RID: 5911
	private int lastReputationUpdateIndex;

	// Token: 0x04001718 RID: 5912
	private const int seenReputationSeconds = 60;

	// Token: 0x04001719 RID: 5913
	private int startingReputation;

	// Token: 0x0400171A RID: 5914
	[ServerVar]
	public static int forgetafterminutes = 960;

	// Token: 0x0400171B RID: 5915
	[ServerVar]
	public static int maxplayerrelationships = 128;

	// Token: 0x0400171C RID: 5916
	[ServerVar]
	public static float seendistance = 10f;

	// Token: 0x0400171D RID: 5917
	[ServerVar]
	public static float mugshotUpdateInterval = 300f;

	// Token: 0x0400171E RID: 5918
	private static List<global::BasePlayer> _dirtyRelationshipPlayers = new List<global::BasePlayer>();

	// Token: 0x0400171F RID: 5919
	private static Translate.Phrase RemoteInvitesBlocked = new Translate.Phrase("remote.invites.blocked", "That player has remote invites turned off");

	// Token: 0x04001720 RID: 5920
	public static int maxTeamSize_Internal = 8;

	// Token: 0x04001723 RID: 5923
	public Dictionary<ulong, global::BasePlayer> cachedPlayers = new Dictionary<ulong, global::BasePlayer>();

	// Token: 0x04001724 RID: 5924
	public Dictionary<ulong, global::RelationshipManager.PlayerTeam> playerToTeam = new Dictionary<ulong, global::RelationshipManager.PlayerTeam>();

	// Token: 0x04001725 RID: 5925
	public Dictionary<ulong, global::RelationshipManager.PlayerTeam> teams = new Dictionary<ulong, global::RelationshipManager.PlayerTeam>();

	// Token: 0x02000287 RID: 647
	public enum RelationshipType
	{
		// Token: 0x04001727 RID: 5927
		NONE,
		// Token: 0x04001728 RID: 5928
		Acquaintance,
		// Token: 0x04001729 RID: 5929
		Friend,
		// Token: 0x0400172A RID: 5930
		Enemy
	}

	// Token: 0x02000288 RID: 648
	public class PlayerRelationshipInfo : Facepunch.Pool.IPooled, global::IServerFileReceiver, IPlayerInfo
	{
		// Token: 0x06002A5B RID: 10843 RVA: 0x0010C954 File Offset: 0x0010AB54
		public void EnterPool()
		{
			this.Reset();
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x0010C95C File Offset: 0x0010AB5C
		public void LeavePool()
		{
			this.Reset();
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x0010C964 File Offset: 0x0010AB64
		private void Reset()
		{
			this.displayName = null;
			this.player = 0UL;
			this.type = global::RelationshipManager.RelationshipType.NONE;
			this.weight = 0;
			this.mugshotCrc = 0U;
			this.notes = "";
			this.lastMugshotTime = 0f;
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x0010C9A0 File Offset: 0x0010ABA0
		public ProtoBuf.RelationshipManager.PlayerRelationshipInfo ToProto()
		{
			ProtoBuf.RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo = Facepunch.Pool.Get<ProtoBuf.RelationshipManager.PlayerRelationshipInfo>();
			playerRelationshipInfo.playerID = this.player;
			playerRelationshipInfo.type = (int)this.type;
			playerRelationshipInfo.weight = this.weight;
			playerRelationshipInfo.mugshotCrc = this.mugshotCrc;
			playerRelationshipInfo.displayName = this.displayName;
			playerRelationshipInfo.notes = this.notes;
			playerRelationshipInfo.timeSinceSeen = UnityEngine.Time.realtimeSinceStartup - this.lastSeenTime;
			return playerRelationshipInfo;
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x0010CA0C File Offset: 0x0010AC0C
		public static global::RelationshipManager.PlayerRelationshipInfo FromProto(ProtoBuf.RelationshipManager.PlayerRelationshipInfo proto)
		{
			return new global::RelationshipManager.PlayerRelationshipInfo
			{
				type = (global::RelationshipManager.RelationshipType)proto.type,
				weight = proto.weight,
				displayName = proto.displayName,
				mugshotCrc = proto.mugshotCrc,
				notes = proto.notes,
				player = proto.playerID,
				lastSeenTime = UnityEngine.Time.realtimeSinceStartup - proto.timeSinceSeen
			};
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06002A60 RID: 10848 RVA: 0x0010CA78 File Offset: 0x0010AC78
		public ulong UserId
		{
			get
			{
				return this.player;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x0010CA80 File Offset: 0x0010AC80
		public string UserName
		{
			get
			{
				return this.displayName;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06002A62 RID: 10850 RVA: 0x0010CA88 File Offset: 0x0010AC88
		public bool IsOnline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x0010CA8C File Offset: 0x0010AC8C
		public bool IsMe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06002A64 RID: 10852 RVA: 0x0010CA90 File Offset: 0x0010AC90
		public bool IsFriend
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x0010CA94 File Offset: 0x0010AC94
		public bool IsPlayingThisGame
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x0010CA98 File Offset: 0x0010AC98
		public string ServerEndpoint
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0400172B RID: 5931
		public string displayName;

		// Token: 0x0400172C RID: 5932
		public ulong player;

		// Token: 0x0400172D RID: 5933
		public global::RelationshipManager.RelationshipType type;

		// Token: 0x0400172E RID: 5934
		public int weight;

		// Token: 0x0400172F RID: 5935
		public uint mugshotCrc;

		// Token: 0x04001730 RID: 5936
		public string notes;

		// Token: 0x04001731 RID: 5937
		public float lastSeenTime;

		// Token: 0x04001732 RID: 5938
		[NonSerialized]
		public float lastMugshotTime;
	}

	// Token: 0x02000289 RID: 649
	public class PlayerRelationships : Facepunch.Pool.IPooled
	{
		// Token: 0x06002A68 RID: 10856 RVA: 0x0010CAA8 File Offset: 0x0010ACA8
		public bool Forget(ulong player)
		{
			global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo;
			if (this.relations.TryGetValue(player, out playerRelationshipInfo))
			{
				this.relations.Remove(player);
				if (playerRelationshipInfo.mugshotCrc != 0U)
				{
					global::RelationshipManager.ServerInstance.DeleteMugshot(this.ownerPlayer, player, playerRelationshipInfo.mugshotCrc);
				}
				Facepunch.Pool.Free<global::RelationshipManager.PlayerRelationshipInfo>(ref playerRelationshipInfo);
				return true;
			}
			return false;
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x0010CAFC File Offset: 0x0010ACFC
		public global::RelationshipManager.PlayerRelationshipInfo GetRelations(ulong player)
		{
			global::BasePlayer basePlayer = global::RelationshipManager.FindByID(player);
			global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo;
			if (this.relations.TryGetValue(player, out playerRelationshipInfo))
			{
				if (basePlayer != null)
				{
					playerRelationshipInfo.displayName = basePlayer.displayName;
				}
				return playerRelationshipInfo;
			}
			global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo2 = Facepunch.Pool.Get<global::RelationshipManager.PlayerRelationshipInfo>();
			if (basePlayer != null)
			{
				playerRelationshipInfo2.displayName = basePlayer.displayName;
			}
			playerRelationshipInfo2.player = player;
			this.relations.Add(player, playerRelationshipInfo2);
			return playerRelationshipInfo2;
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x0010CB68 File Offset: 0x0010AD68
		public PlayerRelationships()
		{
			this.LeavePool();
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x0010CB78 File Offset: 0x0010AD78
		public void EnterPool()
		{
			this.ownerPlayer = 0UL;
			if (this.relations != null)
			{
				Facepunch.Pool.Free<ulong, global::RelationshipManager.PlayerRelationshipInfo>(ref this.relations, true);
			}
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x0010CB98 File Offset: 0x0010AD98
		public void LeavePool()
		{
			this.ownerPlayer = 0UL;
			this.relations = Facepunch.Pool.Get<Dictionary<ulong, global::RelationshipManager.PlayerRelationshipInfo>>();
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x0010CBB0 File Offset: 0x0010ADB0
		public void ClearRelations()
		{
			foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerRelationshipInfo> keyValuePair in this.relations)
			{
				ulong num;
				global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo;
				keyValuePair.Deconstruct(out num, out playerRelationshipInfo);
				global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo2 = playerRelationshipInfo;
				Facepunch.Pool.Free<global::RelationshipManager.PlayerRelationshipInfo>(ref playerRelationshipInfo2);
			}
			this.relations.Clear();
		}

		// Token: 0x04001733 RID: 5939
		public bool dirty;

		// Token: 0x04001734 RID: 5940
		public ulong ownerPlayer;

		// Token: 0x04001735 RID: 5941
		public Dictionary<ulong, global::RelationshipManager.PlayerRelationshipInfo> relations;
	}

	// Token: 0x0200028A RID: 650
	public class PlayerTeam : Facepunch.Pool.IPooled
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x0010CC1C File Offset: 0x0010AE1C
		public float teamLifetime
		{
			get
			{
				return UnityEngine.Time.realtimeSinceStartup - this.teamStartTime;
			}
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x0010CC2C File Offset: 0x0010AE2C
		public global::BasePlayer GetLeader()
		{
			return global::RelationshipManager.FindByID(this.teamLeader);
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x0010CC3C File Offset: 0x0010AE3C
		public void SendInvite(global::BasePlayer player)
		{
			if (this.invites.Count > 8)
			{
				this.invites.RemoveRange(0, 1);
			}
			global::BasePlayer basePlayer = global::RelationshipManager.FindByID(this.teamLeader);
			if (basePlayer == null)
			{
				return;
			}
			ulong item = player.userID.Get();
			if (!this.invites.Contains(item))
			{
				this.invites.Add(item);
			}
			player.ClientRPC(global::RpcTarget.Player("CLIENT_PendingInvite", player), basePlayer.displayName, this.teamLeader, this.teamID);
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x0010CCC4 File Offset: 0x0010AEC4
		public void SendInvite(global::BasePlayer player, ulong id)
		{
			if (this.invites.Count > 8)
			{
				this.invites.RemoveRange(0, 1);
			}
			global::BasePlayer basePlayer = global::RelationshipManager.FindByID(this.teamLeader);
			if (basePlayer == null)
			{
				return;
			}
			if (!this.invites.Contains(id))
			{
				this.invites.Add(id);
			}
			if (player != null)
			{
				player.ClientRPC(global::RpcTarget.Player("CLIENT_PendingInvite", player), basePlayer.displayName, this.teamLeader, this.teamID);
			}
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x0010CD48 File Offset: 0x0010AF48
		public void AcceptInvite(global::BasePlayer player)
		{
			if (!this.invites.Contains(player.userID))
			{
				return;
			}
			this.invites.Remove(player.userID);
			this.AddPlayer(player, false);
			player.ClearPendingInvite();
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x0010CD94 File Offset: 0x0010AF94
		public void RejectInvite(global::BasePlayer player)
		{
			player.ClearPendingInvite();
			this.invites.Remove(player.userID);
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x0010CDB4 File Offset: 0x0010AFB4
		public bool AddPlayer(global::BasePlayer player, bool skipDirtyUpdate = false)
		{
			if (player.currentTeam != 0UL)
			{
				return false;
			}
			if (!this.AddPlayer(player.userID, skipDirtyUpdate))
			{
				return false;
			}
			player.currentTeam = this.teamID;
			player.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			if (global::SleepingBag.UseTeamLabels)
			{
				using (TimeWarning.New("RelationshipManager.AddPLayer.TeamLabels", 0))
				{
					global::SleepingBag.UpdateTeamsBags(this.members);
				}
			}
			return true;
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x0010CE30 File Offset: 0x0010B030
		public bool AddPlayer(ulong playerId, bool skipDirtyUpdate = false)
		{
			if (this.members.Contains(playerId))
			{
				return false;
			}
			if (this.members.Count >= global::RelationshipManager.maxTeamSize)
			{
				return false;
			}
			bool flag = this.members.Count == 0;
			this.members.Add(playerId);
			global::RelationshipManager.ServerInstance.playerToTeam.Add(playerId, this);
			if (!skipDirtyUpdate)
			{
				this.MarkDirty();
			}
			if (!flag)
			{
				Facepunch.Rust.Analytics.Azure.OnTeamChanged("added", this.teamID, this.teamLeader, playerId, this.members);
			}
			return true;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x0010CEB8 File Offset: 0x0010B0B8
		public bool RemovePlayer(ulong playerID)
		{
			if (this.members.Contains(playerID))
			{
				this.members.Remove(playerID);
				global::RelationshipManager.ServerInstance.playerToTeam.Remove(playerID);
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(playerID);
				if (basePlayer != null)
				{
					basePlayer.ClearTeam();
					basePlayer.BroadcastAppTeamRemoval();
					basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					if (global::SleepingBag.UseTeamLabels)
					{
						using (TimeWarning.New("RelationshipManager.RemovePlayer.TeamLabels", 0))
						{
							global::SleepingBag.UpdateMyBags(basePlayer.userID.Get());
							global::SleepingBag.UpdateTeamsBags(this.members);
						}
					}
				}
				if (this.teamLeader == playerID)
				{
					if (this.members.Count > 0)
					{
						this.SetTeamLeader(this.members[0]);
						Facepunch.Rust.Analytics.Azure.OnTeamChanged("removed", this.teamID, this.teamLeader, playerID, this.members);
					}
					else
					{
						Facepunch.Rust.Analytics.Azure.OnTeamChanged("disband", this.teamID, this.teamLeader, playerID, this.members);
						this.Disband();
					}
				}
				else
				{
					Facepunch.Rust.Analytics.Azure.OnTeamChanged("left", this.teamID, this.teamLeader, playerID, this.members);
				}
				this.MarkDirty();
				return true;
			}
			return false;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x0010CFF4 File Offset: 0x0010B1F4
		public void SetTeamLeader(ulong newTeamLeader)
		{
			if (Interface.CallHook("OnTeamMemberPromote", this, newTeamLeader) != null)
			{
				return;
			}
			Facepunch.Rust.Analytics.Azure.OnTeamChanged("promoted", this.teamID, this.teamLeader, newTeamLeader, this.members);
			this.teamLeader = newTeamLeader;
			this.MarkDirty();
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0010D040 File Offset: 0x0010B240
		public void Disband()
		{
			global::RelationshipManager.ServerInstance.DisbandTeam(this);
			CompanionServer.Server.TeamChat.Remove(this.teamID);
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x0010D060 File Offset: 0x0010B260
		public void MarkDirty()
		{
			foreach (ulong userID in this.members)
			{
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(userID);
				if (basePlayer != null)
				{
					basePlayer.UpdateTeam(this.teamID);
				}
			}
			this.BroadcastAppTeamUpdate();
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x0010D0CC File Offset: 0x0010B2CC
		public List<Network.Connection> GetOnlineMemberConnections()
		{
			if (this.members.Count == 0)
			{
				return null;
			}
			this.onlineMemberConnections.Clear();
			foreach (ulong userID in this.members)
			{
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(userID);
				if (!(basePlayer == null) && basePlayer.Connection != null)
				{
					this.onlineMemberConnections.Add(basePlayer.Connection);
				}
			}
			return this.onlineMemberConnections;
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x0010D160 File Offset: 0x0010B360
		void Facepunch.Pool.IPooled.EnterPool()
		{
			this.teamID = 0UL;
			this.teamName = string.Empty;
			this.teamLeader = 0UL;
			this.teamStartTime = 0f;
			this.joinKey = null;
			this.members.Clear();
			this.invites.Clear();
			this.onlineMemberConnections.Clear();
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x0010D1BC File Offset: 0x0010B3BC
		void Facepunch.Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x04001736 RID: 5942
		public ulong teamID;

		// Token: 0x04001737 RID: 5943
		public string joinKey;

		// Token: 0x04001738 RID: 5944
		public string teamName;

		// Token: 0x04001739 RID: 5945
		public ulong teamLeader;

		// Token: 0x0400173A RID: 5946
		public Vector3 firstSpawnLocation;

		// Token: 0x0400173B RID: 5947
		public bool usePartySpawn;

		// Token: 0x0400173C RID: 5948
		public List<ulong> members = new List<ulong>();

		// Token: 0x0400173D RID: 5949
		public List<ulong> invites = new List<ulong>();

		// Token: 0x0400173E RID: 5950
		public float teamStartTime;

		// Token: 0x0400173F RID: 5951
		public List<Network.Connection> onlineMemberConnections = new List<Network.Connection>();
	}
}
