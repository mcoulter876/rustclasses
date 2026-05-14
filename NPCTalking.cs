using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000256 RID: 598
public class NPCTalking : global::NPCShopKeeper, global::IConversationProvider
{
	// Token: 0x0600273D RID: 10045 RVA: 0x000F7AB4 File Offset: 0x000F5CB4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("NPCTalking.OnRpcMessage", 0))
		{
			if (rpc == 2112414875U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_BeginTalking ");
				}
				using (TimeWarning.New("Server_BeginTalking", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2112414875U, "Server_BeginTalking", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2112414875U, "Server_BeginTalking", this, player, 3f, false))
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
							this.Server_BeginTalking(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_BeginTalking", true);
					}
				}
				return true;
			}
			if (rpc == 1597539152U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_EndTalking ");
				}
				using (TimeWarning.New("Server_EndTalking", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1597539152U, "Server_EndTalking", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1597539152U, "Server_EndTalking", this, player, 3f, false))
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
							this.Server_EndTalking(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_EndTalking", true);
					}
				}
				return true;
			}
			if (rpc == 2713250658U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_ResponsePressed ");
				}
				using (TimeWarning.New("Server_ResponsePressed", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2713250658U, "Server_ResponsePressed", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2713250658U, "Server_ResponsePressed", this, player, 3f, false))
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
							this.Server_ResponsePressed(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in Server_ResponsePressed", true);
					}
				}
				return true;
			}
			if (rpc == 458746537U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RewardChoiceSelected ");
				}
				using (TimeWarning.New("Server_RewardChoiceSelected", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(458746537U, "Server_RewardChoiceSelected", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(458746537U, "Server_RewardChoiceSelected", this, player, 3f, false))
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
							this.Server_RewardChoiceSelected(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in Server_RewardChoiceSelected", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x000F8114 File Offset: 0x000F6314
	public int GetConversationIndex(string conversationName)
	{
		for (int i = 0; i < this.conversations.Length; i++)
		{
			if (this.conversations[i].shortname == conversationName)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x000F814C File Offset: 0x000F634C
	public Translate.Phrase GetNPCName()
	{
		return this.NPCName;
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x000F8154 File Offset: 0x000F6354
	public bool ProviderBusy()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x000F8164 File Offset: 0x000F6364
	public global::BaseEntity Entity()
	{
		return this;
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x000F8168 File Offset: 0x000F6368
	public virtual global::ConversationData GetConversationFor(global::BasePlayer player)
	{
		return this.conversations[0];
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x000F8174 File Offset: 0x000F6374
	public void ForceEndConversation(global::BasePlayer player)
	{
		base.ClientRPC(global::RpcTarget.Player("Client_EndConversation", player));
		this.Server_OnConversationEnded(player);
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x000F8190 File Offset: 0x000F6390
	public void ForceSpeechNode(global::BasePlayer player, global::ConversationData data, int speechNodeIndex)
	{
		if (player == null)
		{
			return;
		}
		global::ConversationData.AbstractSpeechNodeData speechNodeData = data.GetSpeechNodeData(speechNodeIndex);
		using (ConversationResponseStatesList conversationResponseStatesList = Facepunch.Pool.Get<ConversationResponseStatesList>())
		{
			conversationResponseStatesList.list = Facepunch.Pool.Get<List<bool>>();
			if (speechNodeData != null)
			{
				for (int i = 0; i < speechNodeData.responses.Length; i++)
				{
					conversationResponseStatesList.list.Add(speechNodeData.responses[i].PassesConditions(player, this));
				}
			}
			base.ClientRPC(global::RpcTarget.Player("Client_ForceSpeechNode", player), speechNodeIndex, conversationResponseStatesList);
			Facepunch.Pool.FreeUnmanaged<bool>(ref conversationResponseStatesList.list);
		}
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x000F822C File Offset: 0x000F642C
	public virtual void Server_OnConversationEnded(global::BasePlayer player)
	{
		Interface.CallHook("OnNpcConversationEnded", this, player);
		if (this.conversingPlayers.Contains(player))
		{
			this.conversingPlayers.Remove(player);
		}
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x000F8258 File Offset: 0x000F6458
	public void CleanupConversingPlayers()
	{
		for (int i = this.conversingPlayers.Count - 1; i >= 0; i--)
		{
			global::BasePlayer basePlayer = this.conversingPlayers[i];
			if (basePlayer == null || !basePlayer.IsAlive() || basePlayer.IsSleeping())
			{
				this.conversingPlayers.RemoveAt(i);
			}
		}
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x000F82B0 File Offset: 0x000F64B0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_BeginTalking(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		this.Server_BeginTalking(player);
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x000F82CC File Offset: 0x000F64CC
	protected virtual bool CanTalkTo(global::BasePlayer bp)
	{
		return !(bp == null) && (bp.IsOnGround() || bp.IsFlying);
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x000F82EC File Offset: 0x000F64EC
	public void Server_BeginTalking(global::BasePlayer ply)
	{
		if (!this.CanTalkTo(ply))
		{
			return;
		}
		this.CleanupConversingPlayers();
		global::BaseMission.MissionInstance activeMissionInstance = ply.GetActiveMissionInstance();
		int num = (int)((activeMissionInstance != null) ? activeMissionInstance.status : global::BaseMission.MissionStatus.Undefined);
		global::BaseMission.MissionInstance activeMissionInstance2 = ply.GetActiveMissionInstance();
		uint num2 = (activeMissionInstance2 != null) ? activeMissionInstance2.missionID : 0U;
		this.Server_OnConversationStarted(ply);
		bool flag = num == 1 && ply.HasCompletedMission(num2);
		global::ConversationData conversationFor = this.GetConversationFor(ply);
		if (conversationFor != null)
		{
			if (this.conversingPlayers.Contains(ply))
			{
				this.Server_OnConversationEnded(ply);
			}
			if (Interface.CallHook("OnNpcConversationStart", this, ply, conversationFor) != null)
			{
				return;
			}
			this.conversingPlayers.Add(ply);
			this.UpdateFlags();
			using (ConversationResponseStatesList conversationResponseStatesList = Facepunch.Pool.Get<ConversationResponseStatesList>())
			{
				string text = conversationFor.entryPoint.resultingNode;
				if (flag && !ply.IsInTutorial)
				{
					text = string.Empty;
					global::ConversationData.AbstractConversationNodeData[] controlNodes = conversationFor.controlNodes;
					for (int i = 0; i < controlNodes.Length; i++)
					{
						global::ConversationData.ActionEventMissionCompletedNodeData actionEventMissionCompletedNodeData = controlNodes[i] as global::ConversationData.ActionEventMissionCompletedNodeData;
						if (actionEventMissionCompletedNodeData != null)
						{
							text = actionEventMissionCompletedNodeData.GetResultingNodeForMission(num2);
							break;
						}
					}
				}
				if (string.IsNullOrWhiteSpace(text) && (ply.IsInTutorial || !flag))
				{
					Debug.LogError("Failed to start conversation " + conversationFor.name + ", entry node has no output", conversationFor);
				}
				else
				{
					int num3;
					global::ConversationData.AbstractSpeechNodeData firstSpeechNodeFrom = conversationFor.GetFirstSpeechNodeFrom(ply, this, text, out num3);
					conversationResponseStatesList.list = Facepunch.Pool.Get<List<bool>>();
					if (ply.IsInTutorial || !flag)
					{
						if (num3 < 0)
						{
							Debug.LogError(string.Concat(new string[]
							{
								"Failed to find a valid speech node starting from GUID: ",
								text,
								", player: ",
								ply.name,
								", provider: ",
								base.name
							}), this);
						}
						else
						{
							for (int j = 0; j < firstSpeechNodeFrom.responses.Length; j++)
							{
								conversationResponseStatesList.list.Add(firstSpeechNodeFrom.responses[j].PassesConditions(ply, this));
							}
						}
					}
					global::IMissionProvider missionProvider = this as global::IMissionProvider;
					if (missionProvider != null && !flag)
					{
						ply.Server_SendCanAcceptMissionsFromProvider(missionProvider);
					}
					base.ClientRPC(global::RpcTarget.Player("Client_StartConversation", ply), this.GetConversationIndex(conversationFor.shortname), num3, flag, conversationResponseStatesList);
				}
			}
		}
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x000F8520 File Offset: 0x000F6720
	public virtual void Server_OnConversationStarted(global::BasePlayer speakingTo)
	{
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x000F8524 File Offset: 0x000F6724
	public virtual void UpdateFlags()
	{
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x000F8528 File Offset: 0x000F6728
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void Server_EndTalking(global::BaseEntity.RPCMessage msg)
	{
		this.Server_OnConversationEnded(msg.player);
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x000F8538 File Offset: 0x000F6738
	public bool ValidConversationPlayer(global::BasePlayer player)
	{
		return Vector3.Distance(player.transform.position, base.transform.position) <= this.maxConversationDistance && !this.conversingPlayers.Contains(player);
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x000F8570 File Offset: 0x000F6770
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void Server_ResponsePressed(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		uint missionId = msg.read.UInt32();
		uint missionId2 = msg.read.UInt32();
		global::ConversationData conversationFor = this.GetConversationFor(player);
		if (conversationFor == null)
		{
			return;
		}
		global::ConversationData.AbstractSpeechNodeData abstractSpeechNodeData = conversationFor.speechNodes[num];
		string guid = string.Empty;
		global::IMissionProvider missionProvider = this as global::IMissionProvider;
		global::ConversationData.MissionListSpeechNodeData missionListSpeechNodeData = abstractSpeechNodeData as global::ConversationData.MissionListSpeechNodeData;
		global::ConversationData.ResponseNode responseNode;
		if (missionListSpeechNodeData != null)
		{
			if (!(this is global::NPCSimpleMissionProvider) || missionProvider == null)
			{
				Debug.LogError(string.Format("Response {0} pressed on mission list speech node on {1} but is not a {2}", num2, base.name, "NPCSimpleMissionProvider"));
				return;
			}
			global::BaseMission b;
			if (missionProvider.TryGetMission(missionId2, out b))
			{
				bool flag = false;
				foreach (global::ConversationData.MissionListNodeOptionData missionListNodeOptionData in missionListSpeechNodeData.resultingNodeOptions)
				{
					if (!(missionListNodeOptionData.selectedMission != b))
					{
						guid = missionListNodeOptionData.resultingNode;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					guid = missionListSpeechNodeData.defaultResultingNode;
				}
			}
		}
		else
		{
			global::BaseMission mission;
			if (abstractSpeechNodeData is global::ConversationData.MissionPreviewSpeechNodeData && this is global::NPCSimpleMissionProvider && num2 == 0 && missionProvider != null && missionProvider.TryGetMission(missionId, out mission) && player.Server_CanAcceptMission(missionProvider, mission))
			{
				this.TryAssignMissionToPlayer(mission, player);
			}
			responseNode = abstractSpeechNodeData.responses[num2];
			if (responseNode != null)
			{
				if (Interface.CallHook("OnNpcConversationRespond", this, player, conversationFor, responseNode) != null)
				{
					return;
				}
				if (responseNode.conditions.Length != 0)
				{
					this.UpdateFlags();
				}
				bool flag2 = responseNode.PassesConditions(player, this);
				if (flag2)
				{
					string actionString = responseNode.GetActionString();
					if (!string.IsNullOrEmpty(actionString))
					{
						this.OnConversationAction(player, actionString);
					}
				}
				guid = (flag2 ? responseNode.resultingSpeechNode : responseNode.GetFailedSpeechNode(player, this));
			}
		}
		int num3;
		conversationFor.GetFirstSpeechNodeFrom(player, this, guid, out num3);
		if (num3 == -1)
		{
			this.ForceEndConversation(player);
			return;
		}
		this.ForceSpeechNode(player, conversationFor, num3);
		Interface.CallHook("OnNpcConversationResponded", this, player, conversationFor, responseNode);
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x000F876C File Offset: 0x000F696C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void Server_RewardChoiceSelected(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		uint num = msg.read.UInt32();
		int choice = msg.read.Int32();
		global::BaseMission baseMission;
		if (!global::MissionManifest.TryGetFromID(num, out baseMission))
		{
			Debug.LogError(string.Format("{0} failed to retrieve a mission from ID {1}", base.name, num), this);
			return;
		}
		global::BaseMission.MissionInstance missionInstance = null;
		for (int i = 0; i < player.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance2 = player.acceptedMissions[i];
			if (missionInstance2 != null && missionInstance2.missionID == num)
			{
				global::BaseMission.MissionStatus status = missionInstance2.status;
				if ((status == global::BaseMission.MissionStatus.Accomplished || status == global::BaseMission.MissionStatus.Completed) && !missionInstance2.hasDispensedRewards)
				{
					missionInstance = missionInstance2;
					break;
				}
			}
		}
		if (missionInstance == null)
		{
			return;
		}
		baseMission.DispenseRewards(missionInstance, player, choice);
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x000F882C File Offset: 0x000F6A2C
	public global::BasePlayer GetActionPlayer()
	{
		return this.lastActionPlayer;
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x000F8834 File Offset: 0x000F6A34
	public virtual void OnConversationAction(global::BasePlayer player, string action)
	{
		if (action == "openvending")
		{
			global::InvisibleVendingMachine vendingMachine = base.GetVendingMachine();
			if (vendingMachine != null && Vector3.Distance(player.transform.position, base.transform.position) < 5f)
			{
				this.ForceEndConversation(player);
				if (Interface.CallHook("OnVendingShopOpen", vendingMachine, player) != null)
				{
					return;
				}
				vendingMachine.PlayerOpenLoot(player, "vendingmachine.customer", false);
				Interface.CallHook("OnVendingShopOpened", vendingMachine, player);
				return;
			}
		}
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("scrap");
		foreach (global::NPCTalking.NPCConversationResultAction npcconversationResultAction in this.conversationResultActions)
		{
			if (npcconversationResultAction.action == action)
			{
				this.CleanupConversingPlayers();
				foreach (global::BasePlayer basePlayer in this.conversingPlayers)
				{
					if (!(basePlayer == player) && !(basePlayer == null))
					{
						int speechNodeIndex = -1;
						global::ConversationData conversationFor = this.GetConversationFor(player);
						global::ConversationData.AbstractConversationNodeData[] controlNodes = conversationFor.controlNodes;
						for (int j = 0; j < controlNodes.Length; j++)
						{
							global::ConversationData.ActionEventOtherPlayerInvokedData actionEventOtherPlayerInvokedData = controlNodes[j] as global::ConversationData.ActionEventOtherPlayerInvokedData;
							if (actionEventOtherPlayerInvokedData != null)
							{
								speechNodeIndex = conversationFor.GetSpeechNodeIndex(actionEventOtherPlayerInvokedData.resultingNode);
								break;
							}
						}
						this.ForceSpeechNode(basePlayer, conversationFor, speechNodeIndex);
					}
				}
				int num = npcconversationResultAction.scrapCost;
				using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
				{
					player.inventory.FindItemsByItemID(pooledList, itemDefinition.itemid);
					foreach (global::Item item in pooledList)
					{
						num -= item.amount;
					}
					if (num > 0)
					{
						int speechNodeIndex2 = -1;
						global::ConversationData conversationFor2 = this.GetConversationFor(player);
						global::ConversationData.AbstractConversationNodeData[] controlNodes = conversationFor2.controlNodes;
						for (int j = 0; j < controlNodes.Length; j++)
						{
							global::ConversationData.ActionEventPlayerTooPoorNodeData actionEventPlayerTooPoorNodeData = controlNodes[j] as global::ConversationData.ActionEventPlayerTooPoorNodeData;
							if (actionEventPlayerTooPoorNodeData != null)
							{
								speechNodeIndex2 = conversationFor2.GetSpeechNodeIndex(actionEventPlayerTooPoorNodeData.resultingNode);
								break;
							}
						}
						this.ForceSpeechNode(player, conversationFor2, speechNodeIndex2);
						break;
					}
					Facepunch.Rust.Analytics.Azure.OnNPCVendor(player, this, npcconversationResultAction.scrapCost, npcconversationResultAction.action);
					num = npcconversationResultAction.scrapCost;
					foreach (global::Item item2 in pooledList)
					{
						int num2 = Mathf.Min(num, item2.amount);
						item2.UseItem(num2);
						num -= num2;
						if (num <= 0)
						{
							break;
						}
					}
					this.lastActionPlayer = player;
					base.BroadcastEntityMessage(npcconversationResultAction.broadcastMessage, npcconversationResultAction.broadcastRange, 1218652417);
					this.lastActionPlayer = null;
					break;
				}
			}
		}
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x000F8B58 File Offset: 0x000F6D58
	protected virtual void TryAssignMissionToPlayer(global::BaseMission mission, global::BasePlayer player)
	{
	}

	// Token: 0x04001557 RID: 5463
	public Translate.Phrase NPCName = new Translate.Phrase("", "");

	// Token: 0x04001558 RID: 5464
	[global::ConversationData.DisplayGraphViewButtonAttribute]
	public global::ConversationData[] conversations = Array.Empty<global::ConversationData>();

	// Token: 0x04001559 RID: 5465
	public static ListHashSet<global::IMissionProvider> serverMissionProviders = new ListHashSet<global::IMissionProvider>();

	// Token: 0x0400155A RID: 5466
	public global::NPCTalking.NPCConversationResultAction[] conversationResultActions;

	// Token: 0x0400155B RID: 5467
	[NonSerialized]
	public float maxConversationDistance = 5f;

	// Token: 0x0400155C RID: 5468
	public List<global::BasePlayer> conversingPlayers = new List<global::BasePlayer>();

	// Token: 0x0400155D RID: 5469
	public global::BasePlayer lastActionPlayer;

	// Token: 0x02000257 RID: 599
	[Serializable]
	public class NPCConversationResultAction
	{
		// Token: 0x0400155E RID: 5470
		public string action;

		// Token: 0x0400155F RID: 5471
		public int scrapCost;

		// Token: 0x04001560 RID: 5472
		public string broadcastMessage;

		// Token: 0x04001561 RID: 5473
		public float broadcastRange;
	}
}
