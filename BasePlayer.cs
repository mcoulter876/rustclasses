using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BasePlayerJobs;
using CompanionServer;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Math;
using Facepunch.Rust;
using JetBrains.Annotations;
using Network;
using Network.Visibility;
using Newtonsoft.Json;
using Oxide.Core;
using Oxide.Core.Libraries.Covalence;
using ProtoBuf;
using ProtoBuf.Nexus;
using Rust;
using Rust.Ai.Gen2;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Jobs;

// Token: 0x02000104 RID: 260
public class BasePlayer : global::BaseCombatEntity, global::LootPanel.IHasLootPanel, global::IIdealSlotEntity, global::IInventoryProvider, global::PlayerInventory.ICanMoveFrom, global::IReceiveDeepSeaNotifications, global::ISplashable, IStableIndex, global::IMedicalToolTarget
{
	// Token: 0x060014CC RID: 5324 RVA: 0x00072054 File Offset: 0x00070254
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BasePlayer.OnRpcMessage", 0))
		{
			if (rpc == 935768323U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClientKeepConnectionAlive ");
				}
				using (TimeWarning.New("ClientKeepConnectionAlive", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(935768323U, "ClientKeepConnectionAlive", this, player, false))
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
							this.ClientKeepConnectionAlive(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ClientKeepConnectionAlive", true);
					}
				}
				return true;
			}
			if (rpc == 3782818894U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClientLoadingComplete ");
				}
				using (TimeWarning.New("ClientLoadingComplete", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3782818894U, "ClientLoadingComplete", this, player, false))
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
							this.ClientLoadingComplete(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ClientLoadingComplete", true);
					}
				}
				return true;
			}
			if (rpc == 1217424607U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - FogImageUpdate ");
				}
				using (TimeWarning.New("FogImageUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1217424607U, "FogImageUpdate", this, player, 16UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1217424607U, "FogImageUpdate", this, player, false))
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
							this.FogImageUpdate(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in FogImageUpdate", true);
					}
				}
				return true;
			}
			if (rpc == 1497207530U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - IssuePetCommand ");
				}
				using (TimeWarning.New("IssuePetCommand", 0))
				{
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
							this.IssuePetCommand(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in IssuePetCommand", true);
					}
				}
				return true;
			}
			if (rpc == 2041023702U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - IssuePetCommandRaycast ");
				}
				using (TimeWarning.New("IssuePetCommandRaycast", 0))
				{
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
							this.IssuePetCommandRaycast(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in IssuePetCommandRaycast", true);
					}
				}
				return true;
			}
			if (rpc == 495414158U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - NotifyDebugCameraEnded ");
				}
				using (TimeWarning.New("NotifyDebugCameraEnded", 0))
				{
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
							this.NotifyDebugCameraEnded(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in NotifyDebugCameraEnded", true);
					}
				}
				return true;
			}
			if (rpc == 3441821928U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnFeedbackReport ");
				}
				using (TimeWarning.New("OnFeedbackReport", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3441821928U, "OnFeedbackReport", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3441821928U, "OnFeedbackReport", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnFeedbackReport(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in OnFeedbackReport", true);
					}
				}
				return true;
			}
			if (rpc == 1998170713U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnPlayerLanded ");
				}
				using (TimeWarning.New("OnPlayerLanded", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1998170713U, "OnPlayerLanded", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg9 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnPlayerLanded(msg9);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in OnPlayerLanded", true);
					}
				}
				return true;
			}
			if (rpc == 2147041557U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnPlayerReported ");
				}
				using (TimeWarning.New("OnPlayerReported", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2147041557U, "OnPlayerReported", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2147041557U, "OnPlayerReported", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg10 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnPlayerReported(msg10);
						}
					}
					catch (Exception exception9)
					{
						Debug.LogException(exception9);
						player.Kick("RPC Error in OnPlayerReported", true);
					}
				}
				return true;
			}
			if (rpc == 363681694U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnProjectileAttack ");
				}
				using (TimeWarning.New("OnProjectileAttack", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(363681694U, "OnProjectileAttack", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg11 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnProjectileAttack(msg11);
						}
					}
					catch (Exception exception10)
					{
						Debug.LogException(exception10);
						player.Kick("RPC Error in OnProjectileAttack", true);
					}
				}
				return true;
			}
			if (rpc == 1500391289U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnProjectileRicochet ");
				}
				using (TimeWarning.New("OnProjectileRicochet", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1500391289U, "OnProjectileRicochet", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg12 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnProjectileRicochet(msg12);
						}
					}
					catch (Exception exception11)
					{
						Debug.LogException(exception11);
						player.Kick("RPC Error in OnProjectileRicochet", true);
					}
				}
				return true;
			}
			if (rpc == 2324190493U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnProjectileUpdate ");
				}
				using (TimeWarning.New("OnProjectileUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2324190493U, "OnProjectileUpdate", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg13 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnProjectileUpdate(msg13);
						}
					}
					catch (Exception exception12)
					{
						Debug.LogException(exception12);
						player.Kick("RPC Error in OnProjectileUpdate", true);
					}
				}
				return true;
			}
			if (rpc == 3167788018U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PerformanceReport ");
				}
				using (TimeWarning.New("PerformanceReport", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3167788018U, "PerformanceReport", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3167788018U, "PerformanceReport", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg14 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.PerformanceReport(msg14);
						}
					}
					catch (Exception exception13)
					{
						Debug.LogException(exception13);
						player.Kick("RPC Error in PerformanceReport", true);
					}
				}
				return true;
			}
			if (rpc == 4081064578U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PlayerRequestedTutorialStart ");
				}
				using (TimeWarning.New("PlayerRequestedTutorialStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4081064578U, "PlayerRequestedTutorialStart", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(4081064578U, "PlayerRequestedTutorialStart", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg15 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.PlayerRequestedTutorialStart(msg15);
						}
					}
					catch (Exception exception14)
					{
						Debug.LogException(exception14);
						player.Kick("RPC Error in PlayerRequestedTutorialStart", true);
					}
				}
				return true;
			}
			if (rpc == 56793194U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestJoinGesture ");
				}
				using (TimeWarning.New("RequestJoinGesture", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(56793194U, "RequestJoinGesture", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg16 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RequestJoinGesture(msg16);
						}
					}
					catch (Exception exception15)
					{
						Debug.LogException(exception15);
						player.Kick("RPC Error in RequestJoinGesture", true);
					}
				}
				return true;
			}
			if (rpc == 1024003327U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestParachuteDeploy ");
				}
				using (TimeWarning.New("RequestParachuteDeploy", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1024003327U, "RequestParachuteDeploy", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1024003327U, "RequestParachuteDeploy", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg17 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RequestParachuteDeploy(msg17);
						}
					}
					catch (Exception exception16)
					{
						Debug.LogException(exception16);
						player.Kick("RPC Error in RequestParachuteDeploy", true);
					}
				}
				return true;
			}
			if (rpc == 52352806U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestRespawnInformation ");
				}
				using (TimeWarning.New("RequestRespawnInformation", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(52352806U, "RequestRespawnInformation", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(52352806U, "RequestRespawnInformation", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg18 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RequestRespawnInformation(msg18);
						}
					}
					catch (Exception exception17)
					{
						Debug.LogException(exception17);
						player.Kick("RPC Error in RequestRespawnInformation", true);
					}
				}
				return true;
			}
			if (rpc == 1774681338U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestServerEmoji ");
				}
				using (TimeWarning.New("RequestServerEmoji", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1774681338U, "RequestServerEmoji", this, player, 1UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							this.RequestServerEmoji();
						}
					}
					catch (Exception exception18)
					{
						Debug.LogException(exception18);
						player.Kick("RPC Error in RequestServerEmoji", true);
					}
				}
				return true;
			}
			if (rpc == 970468557U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Assist ");
				}
				using (TimeWarning.New("RPC_Assist", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(970468557U, "RPC_Assist", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg19 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Assist(msg19);
						}
					}
					catch (Exception exception19)
					{
						Debug.LogException(exception19);
						player.Kick("RPC Error in RPC_Assist", true);
					}
				}
				return true;
			}
			if (rpc == 3263238541U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_KeepAlive ");
				}
				using (TimeWarning.New("RPC_KeepAlive", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3263238541U, "RPC_KeepAlive", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg20 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_KeepAlive(msg20);
						}
					}
					catch (Exception exception20)
					{
						Debug.LogException(exception20);
						player.Kick("RPC Error in RPC_KeepAlive", true);
					}
				}
				return true;
			}
			if (rpc == 3692395068U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_LootPlayer ");
				}
				using (TimeWarning.New("RPC_LootPlayer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3692395068U, "RPC_LootPlayer", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg21 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_LootPlayer(msg21);
						}
					}
					catch (Exception exception21)
					{
						Debug.LogException(exception21);
						player.Kick("RPC Error in RPC_LootPlayer", true);
					}
				}
				return true;
			}
			if (rpc == 2659547586U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqDoRestrainedPush ");
				}
				using (TimeWarning.New("RPC_ReqDoRestrainedPush", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2659547586U, "RPC_ReqDoRestrainedPush", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2659547586U, "RPC_ReqDoRestrainedPush", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2659547586U, "RPC_ReqDoRestrainedPush", this, player, 3f, false))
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
							this.RPC_ReqDoRestrainedPush(rpc2);
						}
					}
					catch (Exception exception22)
					{
						Debug.LogException(exception22);
						player.Kick("RPC Error in RPC_ReqDoRestrainedPush", true);
					}
				}
				return true;
			}
			if (rpc == 3974264977U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqEquipHood ");
				}
				using (TimeWarning.New("RPC_ReqEquipHood", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3974264977U, "RPC_ReqEquipHood", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3974264977U, "RPC_ReqEquipHood", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3974264977U, "RPC_ReqEquipHood", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqEquipHood(rpc3);
						}
					}
					catch (Exception exception23)
					{
						Debug.LogException(exception23);
						player.Kick("RPC Error in RPC_ReqEquipHood", true);
					}
				}
				return true;
			}
			if (rpc == 4144905368U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqForceMountNearest ");
				}
				using (TimeWarning.New("RPC_ReqForceMountNearest", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4144905368U, "RPC_ReqForceMountNearest", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4144905368U, "RPC_ReqForceMountNearest", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4144905368U, "RPC_ReqForceMountNearest", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqForceMountNearest(rpc4);
						}
					}
					catch (Exception exception24)
					{
						Debug.LogException(exception24);
						player.Kick("RPC Error in RPC_ReqForceMountNearest", true);
					}
				}
				return true;
			}
			if (rpc == 3816898909U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqForceSwapSeat ");
				}
				using (TimeWarning.New("RPC_ReqForceSwapSeat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3816898909U, "RPC_ReqForceSwapSeat", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3816898909U, "RPC_ReqForceSwapSeat", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3816898909U, "RPC_ReqForceSwapSeat", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqForceSwapSeat(rpc5);
						}
					}
					catch (Exception exception25)
					{
						Debug.LogException(exception25);
						player.Kick("RPC Error in RPC_ReqForceSwapSeat", true);
					}
				}
				return true;
			}
			if (rpc == 626234931U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqRemoveCuffs ");
				}
				using (TimeWarning.New("RPC_ReqRemoveCuffs", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(626234931U, "RPC_ReqRemoveCuffs", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(626234931U, "RPC_ReqRemoveCuffs", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(626234931U, "RPC_ReqRemoveCuffs", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqRemoveCuffs(rpc6);
						}
					}
					catch (Exception exception26)
					{
						Debug.LogException(exception26);
						player.Kick("RPC Error in RPC_ReqRemoveCuffs", true);
					}
				}
				return true;
			}
			if (rpc == 2289764809U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqRemoveHood ");
				}
				using (TimeWarning.New("RPC_ReqRemoveHood", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2289764809U, "RPC_ReqRemoveHood", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2289764809U, "RPC_ReqRemoveHood", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2289764809U, "RPC_ReqRemoveHood", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqRemoveHood(rpc7);
						}
					}
					catch (Exception exception27)
					{
						Debug.LogException(exception27);
						player.Kick("RPC Error in RPC_ReqRemoveHood", true);
					}
				}
				return true;
			}
			if (rpc == 1539133504U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StartClimb ");
				}
				using (TimeWarning.New("RPC_StartClimb", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						msg.read.Read<bool>();
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<NetworkableId>();
						msg.read.Position = position;
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg22 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_StartClimb(msg22);
						}
					}
					catch (Exception exception28)
					{
						Debug.LogException(exception28);
						player.Kick("RPC Error in RPC_StartClimb", true);
					}
				}
				return true;
			}
			if (rpc == 1777651896U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SelectedRPSOption ");
				}
				using (TimeWarning.New("SelectedRPSOption", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1777651896U, "SelectedRPSOption", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg23 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SelectedRPSOption(msg23);
						}
					}
					catch (Exception exception29)
					{
						Debug.LogException(exception29);
						player.Kick("RPC Error in SelectedRPSOption", true);
					}
				}
				return true;
			}
			if (rpc == 3047177092U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AddMarker ");
				}
				using (TimeWarning.New("Server_AddMarker", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3047177092U, "Server_AddMarker", this, player, 8UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3047177092U, "Server_AddMarker", this, player, false))
						{
							return true;
						}
						long position2 = msg.read.Position;
						using (MapNote mapNote = msg.read.Proto<MapNote>(null))
						{
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(mapNote.worldPosition))
							{
								return true;
							}
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(mapNote.timeRemaining))
							{
								return true;
							}
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(mapNote.totalDuration))
							{
								return true;
							}
							msg.read.Position = position2;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg24 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_AddMarker(msg24);
						}
					}
					catch (Exception exception30)
					{
						Debug.LogException(exception30);
						player.Kick("RPC Error in Server_AddMarker", true);
					}
				}
				return true;
			}
			if (rpc == 3618659425U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AddPing ");
				}
				using (TimeWarning.New("Server_AddPing", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3618659425U, "Server_AddPing", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3618659425U, "Server_AddPing", this, player, false))
						{
							return true;
						}
						long position3 = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Read<bool>();
						msg.read.Position = position3;
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg25 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_AddPing(msg25);
						}
					}
					catch (Exception exception31)
					{
						Debug.LogException(exception31);
						player.Kick("RPC Error in Server_AddPing", true);
					}
				}
				return true;
			}
			if (rpc == 1005040107U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_CancelGesture ");
				}
				using (TimeWarning.New("Server_CancelGesture", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1005040107U, "Server_CancelGesture", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1005040107U, "Server_CancelGesture", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							this.Server_CancelGesture();
						}
					}
					catch (Exception exception32)
					{
						Debug.LogException(exception32);
						player.Kick("RPC Error in Server_CancelGesture", true);
					}
				}
				return true;
			}
			if (rpc == 706157120U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_ClearMapMarkers ");
				}
				using (TimeWarning.New("Server_ClearMapMarkers", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(706157120U, "Server_ClearMapMarkers", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(706157120U, "Server_ClearMapMarkers", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg26 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_ClearMapMarkers(msg26);
						}
					}
					catch (Exception exception33)
					{
						Debug.LogException(exception33);
						player.Kick("RPC Error in Server_ClearMapMarkers", true);
					}
				}
				return true;
			}
			if (rpc == 310453544U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_ClearPointsOfInterest ");
				}
				using (TimeWarning.New("Server_ClearPointsOfInterest", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(310453544U, "Server_ClearPointsOfInterest", this, player, 8UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(310453544U, "Server_ClearPointsOfInterest", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg27 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_ClearPointsOfInterest(msg27);
						}
					}
					catch (Exception exception34)
					{
						Debug.LogException(exception34);
						player.Kick("RPC Error in Server_ClearPointsOfInterest", true);
					}
				}
				return true;
			}
			if (rpc == 1032755717U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RemovePing ");
				}
				using (TimeWarning.New("Server_RemovePing", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1032755717U, "Server_RemovePing", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1032755717U, "Server_RemovePing", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg28 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_RemovePing(msg28);
						}
					}
					catch (Exception exception35)
					{
						Debug.LogException(exception35);
						player.Kick("RPC Error in Server_RemovePing", true);
					}
				}
				return true;
			}
			if (rpc == 31713840U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RemovePointOfInterest ");
				}
				using (TimeWarning.New("Server_RemovePointOfInterest", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(31713840U, "Server_RemovePointOfInterest", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(31713840U, "Server_RemovePointOfInterest", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg29 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_RemovePointOfInterest(msg29);
						}
					}
					catch (Exception exception36)
					{
						Debug.LogException(exception36);
						player.Kick("RPC Error in Server_RemovePointOfInterest", true);
					}
				}
				return true;
			}
			if (rpc == 2567683804U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestMarkers ");
				}
				using (TimeWarning.New("Server_RequestMarkers", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2567683804U, "Server_RequestMarkers", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2567683804U, "Server_RequestMarkers", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg30 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_RequestMarkers(msg30);
						}
					}
					catch (Exception exception37)
					{
						Debug.LogException(exception37);
						player.Kick("RPC Error in Server_RequestMarkers", true);
					}
				}
				return true;
			}
			if (rpc == 3637080058U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestValidMissionsUpdate ");
				}
				using (TimeWarning.New("Server_RequestValidMissionsUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3637080058U, "Server_RequestValidMissionsUpdate", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3637080058U, "Server_RequestValidMissionsUpdate", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage _ = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_RequestValidMissionsUpdate(_);
						}
					}
					catch (Exception exception38)
					{
						Debug.LogException(exception38);
						player.Kick("RPC Error in Server_RequestValidMissionsUpdate", true);
					}
				}
				return true;
			}
			if (rpc == 1572722245U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StartGesture ");
				}
				using (TimeWarning.New("Server_StartGesture", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1572722245U, "Server_StartGesture", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1572722245U, "Server_StartGesture", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg31 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_StartGesture(msg31);
						}
					}
					catch (Exception exception39)
					{
						Debug.LogException(exception39);
						player.Kick("RPC Error in Server_StartGesture", true);
					}
				}
				return true;
			}
			if (rpc == 1180369886U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateMarker ");
				}
				using (TimeWarning.New("Server_UpdateMarker", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1180369886U, "Server_UpdateMarker", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1180369886U, "Server_UpdateMarker", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg32 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_UpdateMarker(msg32);
						}
					}
					catch (Exception exception40)
					{
						Debug.LogException(exception40);
						player.Kick("RPC Error in Server_UpdateMarker", true);
					}
				}
				return true;
			}
			if (rpc == 2192544725U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerRequestEmojiData ");
				}
				using (TimeWarning.New("ServerRequestEmojiData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2192544725U, "ServerRequestEmojiData", this, player, 3UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg33 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ServerRequestEmojiData(msg33);
						}
					}
					catch (Exception exception41)
					{
						Debug.LogException(exception41);
						player.Kick("RPC Error in ServerRequestEmojiData", true);
					}
				}
				return true;
			}
			if (rpc == 3635568749U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerRPC_UnderwearChange ");
				}
				using (TimeWarning.New("ServerRPC_UnderwearChange", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg34 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ServerRPC_UnderwearChange(msg34);
						}
					}
					catch (Exception exception42)
					{
						Debug.LogException(exception42);
						player.Kick("RPC Error in ServerRPC_UnderwearChange", true);
					}
				}
				return true;
			}
			if (rpc == 3222472445U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartTutorial ");
				}
				using (TimeWarning.New("StartTutorial", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg35 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.StartTutorial(msg35);
						}
					}
					catch (Exception exception43)
					{
						Debug.LogException(exception43);
						player.Kick("RPC Error in StartTutorial", true);
					}
				}
				return true;
			}
			if (rpc == 970114602U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Drink ");
				}
				using (TimeWarning.New("SV_Drink", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg36 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_Drink(msg36);
						}
					}
					catch (Exception exception44)
					{
						Debug.LogException(exception44);
						player.Kick("RPC Error in SV_Drink", true);
					}
				}
				return true;
			}
			if (rpc == 1361044246U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdateSpectatePositionFromDebugCamera ");
				}
				using (TimeWarning.New("UpdateSpectatePositionFromDebugCamera", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1361044246U, "UpdateSpectatePositionFromDebugCamera", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1361044246U, "UpdateSpectatePositionFromDebugCamera", this, player, false))
						{
							return true;
						}
						long position4 = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Position = position4;
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg37 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.UpdateSpectatePositionFromDebugCamera(msg37);
						}
					}
					catch (Exception exception45)
					{
						Debug.LogException(exception45);
						player.Kick("RPC Error in UpdateSpectatePositionFromDebugCamera", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x000761EC File Offset: 0x000743EC
	public void ToggleShowFSMStateDebugInfo()
	{
		if (!base.IsInvoking(new Action(this.ShowStateDebugInfo)))
		{
			base.InvokeRepeating(new Action(this.ShowStateDebugInfo), 0f, 0.1f);
			return;
		}
		base.CancelInvoke(new Action(this.ShowStateDebugInfo));
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x0007623C File Offset: 0x0007443C
	private void ShowStateDebugInfo()
	{
		Rust.Ai.Gen2.FSMComponent.ShowDebugInfoAroundLocation(this, 100f);
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x0007624C File Offset: 0x0007444C
	public bool TriggeredAntiHack(float seconds = 1f, float score = float.PositiveInfinity)
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastViolationTime < seconds || this.violationLevel > score;
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x00076268 File Offset: 0x00074468
	public bool TriggeredMovementAntiHack(float seconds = 1f)
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastMovementViolationTime < seconds;
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x0007627C File Offset: 0x0007447C
	public bool UsedAdminCheat(float seconds = 2f)
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastAdminCheatTime < seconds;
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00076290 File Offset: 0x00074490
	public void PauseVehicleNoClipDetection(float seconds = 1f)
	{
		this.vehiclePauseTime = Mathf.Max(this.vehiclePauseTime, seconds);
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x000762A4 File Offset: 0x000744A4
	public void PauseFlyHackDetection(float seconds = 1f)
	{
		this.flyhackPauseTime = Mathf.Max(this.flyhackPauseTime, seconds);
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x000762B8 File Offset: 0x000744B8
	public void AddTempSpeedHackBudget(float totalDistanceExpected = 1f, float seconds = 1f)
	{
		this.speedhackExtraSpeed = totalDistanceExpected / seconds;
		this.speedhackExtraSpeedTime = seconds;
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x000762CC File Offset: 0x000744CC
	public void PauseSpeedHackDetection(float seconds = 1f)
	{
		this.speedhackPauseTime = Mathf.Max(this.speedhackPauseTime, seconds);
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x000762E0 File Offset: 0x000744E0
	public void PauseTickDistanceDetection(float seconds = 1f)
	{
		this.tickDistancePausetime = Mathf.Max(this.tickDistancePausetime, seconds);
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x000762F4 File Offset: 0x000744F4
	public void ForceCastNoClip(float seconds = 1f)
	{
		this.forceCastTime = Mathf.Max(this.forceCastTime, seconds);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00076308 File Offset: 0x00074508
	public bool RecentlyInAir(float seconds = 1f)
	{
		return UnityEngine.Time.realtimeSinceStartup - this.lastInAirTime < seconds;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x0007631C File Offset: 0x0007451C
	public int GetAntiHackKicks()
	{
		return global::AntiHack.GetKickRecord(this);
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00076324 File Offset: 0x00074524
	public void ResetAntiHack()
	{
		this.violationLevel = 0f;
		this.lastViolationTime = 0f;
		this.lastAdminCheatTime = 0f;
		this.speedhackPauseTime = 0f;
		this.speedhackExtraSpeedTime = 0f;
		this.speedhackDistance = 0f;
		this.speedhackExtraSpeed = 0f;
		this.flyhackPauseTime = 0f;
		this.flyhackDistanceVertical = 0f;
		this.flyhackDistanceHorizontal = 0f;
		this.tickDistancePausetime = 0f;
		this.lastInAirTime = 0f;
		this.rpcHistory.Clear();
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x000763C0 File Offset: 0x000745C0
	public bool CanModifyClan()
	{
		if (!ConVar.Clan.editsRequireClanTable)
		{
			return true;
		}
		if (!base.isServer)
		{
			return false;
		}
		if (this.triggers == null || global::ClanManager.ServerInstance == null)
		{
			return false;
		}
		using (List<global::TriggerBase>.Enumerator enumerator = this.triggers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::TriggerClanModify)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00076444 File Offset: 0x00074644
	public void LoadClanInfo()
	{
		global::BasePlayer.<>c__DisplayClass47_0 CS$<>8__locals1 = new global::BasePlayer.<>c__DisplayClass47_0();
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.clanManager = global::ClanManager.ServerInstance;
		if (CS$<>8__locals1.clanManager == null)
		{
			return;
		}
		CS$<>8__locals1.<LoadClanInfo>g__LoadClanInfoImpl|0();
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x00076480 File Offset: 0x00074680
	public void UpdateClanLastSeen()
	{
		global::BasePlayer.<>c__DisplayClass48_0 CS$<>8__locals1 = new global::BasePlayer.<>c__DisplayClass48_0();
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.clanManager = global::ClanManager.ServerInstance;
		if (CS$<>8__locals1.clanManager == null || this.clanId == 0L)
		{
			return;
		}
		CS$<>8__locals1.<UpdateClanLastSeen>g__UpdateClanLastSeenImpl|0();
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x000764C4 File Offset: 0x000746C4
	public void AddClanScore(ClanScoreEventType type, int multiplier = 1, global::BasePlayer otherPlayer = null, IClan otherClan = null, string arg1 = null, string arg2 = null)
	{
		global::ClanManager serverInstance = global::ClanManager.ServerInstance;
		if (serverInstance == null || this.serverClan == null || this.IsBot || this.IsNpc || multiplier == 0)
		{
			return;
		}
		int scoreForEvent = ConVar.Clan.GetScoreForEvent(type);
		if (scoreForEvent == 0)
		{
			return;
		}
		bool flag = otherPlayer != null && !otherPlayer.IsBot && !otherPlayer.IsNpc;
		serverInstance.AddScore(this.serverClan, new ClanScoreEvent
		{
			Type = type,
			SteamId = new ulong?(this.userID),
			Score = scoreForEvent,
			Multiplier = multiplier,
			OtherSteamId = (flag ? new ulong?(otherPlayer.userID) : null),
			OtherClanId = ((otherClan != null && otherClan != this.serverClan) ? new long?(otherClan.ClanId) : ((flag && otherPlayer.clanId != 0L) ? new long?(otherPlayer.clanId) : null)),
			Arg1 = arg1,
			Arg2 = arg2
		});
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000765E8 File Offset: 0x000747E8
	private void HandleClanPlayerKilled(global::BasePlayer killedByPlayer)
	{
		if (this.serverClan != null && killedByPlayer.serverClan != null && this.serverClan != killedByPlayer.serverClan)
		{
			this.AddClanScore(ClanScoreEventType.ClanPlayerDied, 1, killedByPlayer, null, null, null);
			killedByPlayer.AddClanScore(ClanScoreEventType.ClanPlayerKilled, 1, this, null, null, null);
		}
		if (!this.HasPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash) && killedByPlayer.serverClan != null)
		{
			killedByPlayer.AddClanScore(ClanScoreEventType.UnarmedPlayerKilled, 1, this, null, null, null);
		}
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x0007664C File Offset: 0x0007484C
	public override bool CanBeLooted(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanLootPlayer", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return !(player == this) && ((this.IsWounded() || this.IsSleeping() || this.CurrentGestureIsSurrendering || this.IsRestrainedOrSurrendering) && !this.IsLoadingAfterTransfer()) && !base.IsTransferring();
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060014E1 RID: 5345 RVA: 0x000766B4 File Offset: 0x000748B4
	public Translate.Phrase LootPanelTitle
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x000766C4 File Offset: 0x000748C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_LootPlayer(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (player.inventory.loot.StartLootingEntity(this, true))
		{
			player.inventory.loot.AddContainer(this.inventory.containerMain);
			player.inventory.loot.AddContainer(this.inventory.containerWear);
			player.inventory.loot.AddContainer(this.inventory.containerBelt);
			Interface.CallHook("OnLootPlayer", this, player);
			player.inventory.loot.SendImmediate();
			player.RadioactiveLootCheck(player.inventory.loot.containers);
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), "player_corpse");
		}
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x000767A4 File Offset: 0x000749A4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Assist(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (msg.player == this)
		{
			return;
		}
		if (!this.IsWounded())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerAssist", this, msg.player) != null)
		{
			return;
		}
		this.StopWounded(msg.player);
		msg.player.stats.Add("wounded_assisted", 1, (global::Stats)5);
		this.stats.Add("wounded_healed", 1, global::Stats.Steam);
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x00076824 File Offset: 0x00074A24
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_KeepAlive(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (msg.player == this)
		{
			return;
		}
		if (!this.IsWounded())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerKeepAlive", this, msg.player) != null)
		{
			return;
		}
		this.ProlongWounding(10f);
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00076878 File Offset: 0x00074A78
	[global::BaseEntity.RPC_Server]
	private void SV_Drink(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		Vector3 vector = msg.read.Vector3();
		if (vector.IsNaNOrInfinity())
		{
			return;
		}
		if (!player)
		{
			return;
		}
		if (!player.metabolism.CanConsume())
		{
			return;
		}
		if (Vector3.Distance(player.transform.position, vector) > 5f)
		{
			return;
		}
		if (!global::WaterLevel.Test(vector, true, true, this))
		{
			return;
		}
		if (this.isMounted && !this.GetMounted().canDrinkWhileMounted)
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::WaterResource.SV_GetAtPoint(vector);
		global::ItemModConsumable component = itemDefinition.GetComponent<global::ItemModConsumable>();
		global::Item item = global::ItemManager.Create(itemDefinition, component.amountToConsume, 0UL, true);
		global::ItemModConsume component2 = item.info.GetComponent<global::ItemModConsume>();
		if (component2.CanDoAction(item, player))
		{
			component2.DoAction(item, player);
		}
		if (item != null)
		{
			item.Remove(0f);
		}
		player.metabolism.MarkConsumption();
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x0007694C File Offset: 0x00074B4C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(bool),
		typeof(Vector3),
		typeof(NetworkableId)
	})]
	public void RPC_StartClimb(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		bool flag = msg.read.Bit();
		Vector3 vector = msg.read.Vector3();
		NetworkableId networkableId = msg.read.EntityID();
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(networkableId);
		Vector3 vector2 = flag ? baseNetworkable.transform.TransformPoint(vector) : vector;
		if (player.IsRestrained)
		{
			return;
		}
		if (!player.isMounted)
		{
			return;
		}
		if (player.Distance(vector2) > 5f)
		{
			return;
		}
		if (!global::GamePhysics.LineOfSight(player.eyes.position, vector2, 1218519041, null))
		{
			return;
		}
		if (!global::GamePhysics.LineOfSight(vector2, vector2 + player.eyes.offset, 1218519041, null))
		{
			return;
		}
		Vector3 end = vector2 - (vector2 - player.eyes.position).normalized * 0.25f;
		if (global::GamePhysics.CheckCapsule(player.eyes.position, end, 0.25f, 1218519041, QueryTriggerInteraction.UseGlobal))
		{
			return;
		}
		Collider collider;
		if (global::AntiHack.TestNoClipping(player, vector2 + global::BasePlayer.NoClipOffset(), vector2 + global::BasePlayer.NoClipOffset(), global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin), ConVar.AntiHack.noclip_backtracking, out collider, false, null, false, false))
		{
			return;
		}
		player.EnsureDismounted();
		player.MovePosition(vector2, true);
		Collider component = player.GetComponent<Collider>();
		component.enabled = false;
		component.enabled = true;
		if (flag)
		{
			player.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", player), vector, networkableId);
			return;
		}
		player.ClientRPC(global::RpcTarget.Player("ForcePositionTo", player), vector2);
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00076AD8 File Offset: 0x00074CD8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	private void RequestServerEmoji()
	{
		global::RustEmojiLibrary.FindAllServerEmoji();
		if (global::RustEmojiLibrary.allServerEmoji.Count > 0)
		{
			base.ClientRPCPlayerList<string>(null, this, "ClientReceiveEmojiList", global::RustEmojiLibrary.cachedServerList);
		}
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00076B00 File Offset: 0x00074D00
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	private void ServerRequestEmojiData(global::BaseEntity.RPCMessage msg)
	{
		string text = msg.read.String(256, false);
		global::RustEmojiLibrary.ServerEmojiConfig serverEmojiConfig;
		if (global::RustEmojiLibrary.allServerEmoji.TryGetValue(text, out serverEmojiConfig))
		{
			byte[] array = global::FileStorage.server.Get(serverEmojiConfig.CRC, serverEmojiConfig.FileType, global::RustEmojiLibrary.EmojiStorageNetworkId, 0U);
			base.ClientRPC(global::RpcTarget.Player("ClientReceiveEmojiData", msg.player), (uint)array.Length, array, text, serverEmojiConfig.CRC, (int)serverEmojiConfig.FileType);
		}
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00076B74 File Offset: 0x00074D74
	public int GetQueuedUpdateCount(global::BasePlayer.NetworkQueue queue)
	{
		return this.networkQueue[(int)queue].Length;
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x00076B84 File Offset: 0x00074D84
	public void SendSnapshots(ListHashSet<Networkable> ents)
	{
		using (TimeWarning.New("SendSnapshots", 0))
		{
			int count = ents.Values.Count;
			Networkable[] buffer = ents.Values.Buffer;
			for (int i = 0; i < count; i++)
			{
				this.SnapshotQueue.Add(buffer[i].handler as global::BaseNetworkable);
			}
		}
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x00076BF8 File Offset: 0x00074DF8
	public void QueueUpdate(global::BasePlayer.NetworkQueue queue, global::BaseNetworkable ent)
	{
		if (!this.IsConnected)
		{
			return;
		}
		if (queue == global::BasePlayer.NetworkQueue.Update)
		{
			this.networkQueue[0].Add(ent);
			return;
		}
		if (queue != global::BasePlayer.NetworkQueue.UpdateDistance)
		{
			return;
		}
		if (this.IsReceivingSnapshot)
		{
			return;
		}
		if (this.networkQueue[1].Contains(ent))
		{
			return;
		}
		if (this.networkQueue[0].Contains(ent))
		{
			return;
		}
		global::BasePlayer.NetworkQueueList networkQueueList = this.networkQueue[1];
		if (base.Distance(ent as global::BaseEntity) < 20f)
		{
			this.QueueUpdate(global::BasePlayer.NetworkQueue.Update, ent);
			return;
		}
		networkQueueList.Add(ent);
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x00076C7C File Offset: 0x00074E7C
	public void SendEntityUpdate()
	{
		using (TimeWarning.New("SendEntityUpdate", 0))
		{
			this.SendEntityUpdates(this.SnapshotQueue);
			this.SendEntityUpdates(this.networkQueue[0]);
			this.SendEntityUpdates(this.networkQueue[1]);
		}
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x00076CDC File Offset: 0x00074EDC
	private unsafe static void SendEntityUpdates(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices)
	{
		using (TimeWarning.New("SendEntityUpdates", 0))
		{
			if (ConVar.Server.UsePlayerTasks)
			{
				BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> bufferList = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
				HashSet<global::BaseEntity> hashSet = Facepunch.Pool.Get<HashSet<global::BaseEntity>>();
				BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> bufferList2 = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
				BufferList<int> bufferList3 = Facepunch.Pool.Get<BufferList<int>>();
				foreach (int index in indices)
				{
					global::BasePlayer basePlayer = *players[index];
					int batchSize = basePlayer.IsReceivingSnapshot ? ConVar.Server.updatebatchspawn : ConVar.Server.updatebatch;
					global::BasePlayer.NetworkQueueList queue = basePlayer.SnapshotQueue;
					global::BasePlayer.<SendEntityUpdates>g__GatherFromQueue|73_0(basePlayer, queue, batchSize, hashSet, bufferList);
					int count = bufferList2.Count;
					foreach (ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple in bufferList)
					{
						if (valueTuple.Item1.ShouldNetworkTo(valueTuple.Item2))
						{
							bufferList2.Add(valueTuple);
						}
					}
					bufferList.Clear();
					global::BasePlayer.<SendEntityUpdates>g__BuildDependencyChains|73_1(bufferList2.ContentReadOnlySpan().Slice(count), count, bufferList3);
					for (int i = 0; i < 2; i++)
					{
						queue = basePlayer.networkQueue[i];
						global::BasePlayer.<SendEntityUpdates>g__GatherFromQueue|73_0(basePlayer, queue, batchSize, hashSet, bufferList);
						count = bufferList2.Count;
						foreach (ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple2 in bufferList)
						{
							if (valueTuple2.Item1.ShouldNetworkTo(valueTuple2.Item2))
							{
								bufferList2.Add(valueTuple2);
							}
						}
						bufferList.Clear();
						global::BasePlayer.<SendEntityUpdates>g__BuildDependencyChains|73_1(bufferList2.ContentReadOnlySpan().Slice(count), count, bufferList3);
					}
					hashSet.Clear();
				}
				Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref hashSet);
				Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref bufferList);
				if (bufferList2.Count == 0)
				{
					Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref bufferList2);
					Facepunch.Pool.FreeUnmanaged<int>(ref bufferList3);
					return;
				}
				using (PooledList<Task> pooledList = Facepunch.Pool.Get<PooledList<Task>>())
				{
					global::BasePlayer.SendEntitySnapshots(bufferList2, bufferList3.ContentReadOnlySpan(), pooledList);
					global::BasePlayer.WaitForTasks(pooledList);
					Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref bufferList2);
					Facepunch.Pool.FreeUnmanaged<int>(ref bufferList3);
					return;
				}
			}
			foreach (int index2 in indices)
			{
				players[index2]->SendEntityUpdate();
			}
		}
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00076FD4 File Offset: 0x000751D4
	private static void SendEntitySnapshots(BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> allPairs, ReadOnlySpan<int> chains, List<Task> tasks)
	{
		using (TimeWarning.New("SendEntitySnapshots", 0))
		{
			BufferList<int> bufferList = Facepunch.Pool.Get<BufferList<int>>();
			BufferList<int> bufferList2 = Facepunch.Pool.Get<BufferList<int>>();
			global::BasePlayer.<SendEntitySnapshots>g__FilterPairsForThreads|75_0(allPairs.ContentReadOnlySpan(), chains, bufferList, bufferList2);
			global::BasePlayer.SendEntitySnapshots_AsyncState sendEntitySnapshots_AsyncState = Facepunch.Pool.Get<global::BasePlayer.SendEntitySnapshots_AsyncState>();
			global::BasePlayer.<SendEntitySnapshots>g__MergeDepsChains|75_3(chains, bufferList2.ContentReadOnlySpan(), ConVar.Server.SnapshotTaskBatchCount, sendEntitySnapshots_AsyncState.Chains, sendEntitySnapshots_AsyncState.ChainIndices);
			Facepunch.Pool.FreeUnmanaged<int>(ref bufferList2);
			BufferList<NetWrite> bufferList3 = Facepunch.Pool.Get<BufferList<NetWrite>>();
			if (bufferList.Count > 0)
			{
				global::BasePlayer.<SendEntitySnapshots>g__PreallocNetWrites|75_4(chains, bufferList.ContentReadOnlySpan(), bufferList3);
			}
			sendEntitySnapshots_AsyncState.Pairs = allPairs;
			if (sendEntitySnapshots_AsyncState.ChainIndices.Count > 0)
			{
				global::BasePlayer.<SendEntitySnapshots>g__PreallocNetWrites|75_4(sendEntitySnapshots_AsyncState.Chains.ContentReadOnlySpan(), sendEntitySnapshots_AsyncState.ChainIndices.ContentReadOnlySpan(), sendEntitySnapshots_AsyncState.NetWrites);
				using (PooledList<Task> pooledList = Facepunch.Pool.Get<PooledList<Task>>())
				{
					using (ExecutionContext.SuppressFlow())
					{
						foreach (int num in sendEntitySnapshots_AsyncState.ChainIndices)
						{
							pooledList.Add(Task.Factory.StartNew(global::BasePlayer.SendEntitySnapshots_AsyncState.ProcessBatch, sendEntitySnapshots_AsyncState));
						}
						Task item = Task.WhenAll(pooledList).ContinueWith(global::BasePlayer.SendEntitySnapshots_AsyncState.Free, sendEntitySnapshots_AsyncState);
						tasks.Add(item);
						goto IL_13B;
					}
				}
			}
			Facepunch.Pool.Free<global::BasePlayer.SendEntitySnapshots_AsyncState>(ref sendEntitySnapshots_AsyncState);
			IL_13B:
			global::BasePlayer.<SendEntitySnapshots>g__SendSnapshotsMain|75_2(allPairs.ContentReadOnlySpan(), chains, bufferList.ContentReadOnlySpan(), bufferList3.ContentReadOnlySpan());
			Facepunch.Pool.FreeUnmanaged<int>(ref bufferList);
			Facepunch.Pool.FreeUnmanaged<NetWrite>(ref bufferList3);
		}
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x000771B4 File Offset: 0x000753B4
	private static void SendEntitySnapshotsWithChildren(ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> allPairs, List<Task> tasks)
	{
		BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> bufferList = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
		global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState sendEntitySnapshotsWithChildren_AsyncState = Facepunch.Pool.Get<global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState>();
		global::BasePlayer.<SendEntitySnapshotsWithChildren>g__FilterPairsForThreads|77_0(allPairs, bufferList, sendEntitySnapshotsWithChildren_AsyncState.Pairs, sendEntitySnapshotsWithChildren_AsyncState.Batches, ConVar.Server.SnapshotTaskBatchCount);
		if (sendEntitySnapshotsWithChildren_AsyncState.Batches.Count > 0)
		{
			using (PooledList<Task> pooledList = Facepunch.Pool.Get<PooledList<Task>>())
			{
				using (ExecutionContext.SuppressFlow())
				{
					for (int i = 0; i < sendEntitySnapshotsWithChildren_AsyncState.Batches.Count; i++)
					{
						pooledList.Add(Task.Factory.StartNew(global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState.ProcessBatch, sendEntitySnapshotsWithChildren_AsyncState));
					}
					Task item = Task.WhenAll(pooledList).ContinueWith(global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState.Free, sendEntitySnapshotsWithChildren_AsyncState);
					tasks.Add(item);
					goto IL_AA;
				}
			}
		}
		Facepunch.Pool.Free<global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState>(ref sendEntitySnapshotsWithChildren_AsyncState);
		IL_AA:
		global::BasePlayer.<SendEntitySnapshotsWithChildren>g__SendSnapshotsMain|77_3(bufferList.ContentReadOnlySpan());
		Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref bufferList);
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x0007729C File Offset: 0x0007549C
	private static void SendEntityDestroyMessages(global::BasePlayer.SendEntityDestroyMessages_AsyncState state, List<Task> tasks)
	{
		state.BatchSize = ConVar.Server.DestroyTaskBatchCount;
		state.BatchCount = (state.Pairs.Count + state.BatchSize - 1) / state.BatchSize;
		using (ExecutionContext.SuppressFlow())
		{
			for (int i = 0; i < state.BatchCount; i++)
			{
				tasks.Add(Task.Factory.StartNew(global::BasePlayer.SendEntityDestroyMessages_AsyncState.ProcessBatch, state));
			}
		}
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x00077324 File Offset: 0x00075524
	private static void WaitForTasks(List<Task> tasks)
	{
		if (!tasks.IsEmpty<Task>())
		{
			using (TimeWarning.New("WaitForTasks", 0))
			{
				foreach (Task task in tasks)
				{
					task.Wait();
				}
			}
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x0007739C File Offset: 0x0007559C
	private static void WaitForTasks(Task task1, Task task2)
	{
		using (TimeWarning.New("WaitForTasks", 0))
		{
			task1.Wait();
			task2.Wait();
		}
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x000773E0 File Offset: 0x000755E0
	public void ClearEntityQueue(Group group = null)
	{
		this.SnapshotQueue.Clear(group);
		this.networkQueue[0].Clear(group);
		this.networkQueue[1].Clear(group);
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x0007740C File Offset: 0x0007560C
	private void SendEntityUpdates(global::BasePlayer.NetworkQueueList queue)
	{
		if (queue.queueInternal.Count == 0)
		{
			return;
		}
		int num = this.IsReceivingSnapshot ? ConVar.Server.updatebatchspawn : ConVar.Server.updatebatch;
		List<global::BaseNetworkable> list = Facepunch.Pool.Get<List<global::BaseNetworkable>>();
		using (TimeWarning.New("SendEntityUpdates.SendEntityUpdates", 0))
		{
			int num2 = 0;
			foreach (global::BaseNetworkable baseNetworkable in queue.queueInternal)
			{
				this.SendEntitySnapshot(baseNetworkable);
				list.Add(baseNetworkable);
				num2++;
				if (num2 > num)
				{
					break;
				}
			}
		}
		if (num > queue.queueInternal.Count)
		{
			queue.queueInternal.Clear();
		}
		else
		{
			using (TimeWarning.New("SendEntityUpdates.Remove", 0))
			{
				for (int i = 0; i < list.Count; i++)
				{
					queue.queueInternal.Remove(list[i]);
				}
			}
		}
		if (queue.queueInternal.Count == 0 && queue.MaxLength > 2048)
		{
			queue.queueInternal.Clear();
			queue.queueInternal = new HashSet<global::BaseNetworkable>();
			queue.MaxLength = 0;
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseNetworkable>(ref list);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x00077568 File Offset: 0x00075768
	public void SendEntitySnapshot(global::BaseNetworkable ent)
	{
		if (Interface.CallHook("OnEntitySnapshot", ent, this.net.connection) != null)
		{
			return;
		}
		using (TimeWarning.New("SendEntitySnapshot", 0))
		{
			if (!(ent == null))
			{
				if (ent.net != null)
				{
					if (ent.ShouldNetworkTo(this))
					{
						NetWrite netWrite = Network.Net.sv.StartWrite();
						Network.Connection connection = this.net.connection;
						connection.validate.entityUpdates = connection.validate.entityUpdates + 1U;
						global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
						{
							forConnection = this.net.connection,
							forDisk = false
						};
						netWrite.PacketID(Message.Type.Entities);
						netWrite.UInt32(this.net.connection.validate.entityUpdates);
						ent.ToStreamForNetwork(netWrite, saveInfo);
						if (PacketProfiler.shouldCaptureDetailedProfiling)
						{
							PacketProfiler.LogDetailedOutbound(Message.Type.Entities, this.net.ID, (ent != null) ? ent.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
						}
						netWrite.Send(new SendInfo(this.net.connection));
					}
				}
			}
		}
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x000776A8 File Offset: 0x000758A8
	public bool HasPlayerFlag(global::BasePlayer.PlayerFlags f)
	{
		return (this.playerFlags & f) == f;
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060014F7 RID: 5367 RVA: 0x000776B8 File Offset: 0x000758B8
	public bool IsReceivingSnapshot
	{
		get
		{
			return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot);
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060014F8 RID: 5368 RVA: 0x000776C4 File Offset: 0x000758C4
	public bool IsAdmin
	{
		get
		{
			return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin);
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060014F9 RID: 5369 RVA: 0x000776D0 File Offset: 0x000758D0
	public bool IsDeveloper
	{
		get
		{
			return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsDeveloper);
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060014FA RID: 5370 RVA: 0x000776E0 File Offset: 0x000758E0
	public bool IsInCreativeMode
	{
		get
		{
			return ConVar.Creative.allUsers || this.HasPlayerFlag(global::BasePlayer.PlayerFlags.CreativeMode);
		}
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x000776F8 File Offset: 0x000758F8
	public int GetSkinsAccessLevel()
	{
		if (!this.IsDeveloper)
		{
			return 0;
		}
		if (base.isServer)
		{
			return this.net.connection.info.GetInt("client.skins_access", 0);
		}
		return 0;
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060014FC RID: 5372 RVA: 0x0007772C File Offset: 0x0007592C
	public bool AllSkinsLocked
	{
		get
		{
			return this.GetSkinsAccessLevel() == -1;
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x060014FD RID: 5373 RVA: 0x00077738 File Offset: 0x00075938
	public bool AllSkinsUnlocked
	{
		get
		{
			return this.GetSkinsAccessLevel() == 1;
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x060014FE RID: 5374 RVA: 0x00077744 File Offset: 0x00075944
	public bool DefaultSkinAccess
	{
		get
		{
			int skinsAccessLevel = this.GetSkinsAccessLevel();
			return skinsAccessLevel != -1 && skinsAccessLevel != 1;
		}
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x060014FF RID: 5375 RVA: 0x00077768 File Offset: 0x00075968
	public bool IsAiming
	{
		get
		{
			return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Aiming);
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06001500 RID: 5376 RVA: 0x00077778 File Offset: 0x00075978
	public bool IsFlying
	{
		get
		{
			return this.modelState != null && this.modelState.flying;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06001501 RID: 5377 RVA: 0x00077790 File Offset: 0x00075990
	public bool IsConnected
	{
		get
		{
			return base.isServer && Network.Net.sv != null && this.net != null && this.net.connection != null;
		}
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x000777C0 File Offset: 0x000759C0
	public void SetPlayerFlag(global::BasePlayer.PlayerFlags f, bool b)
	{
		if (b)
		{
			if (this.HasPlayerFlag(f))
			{
				return;
			}
			this.playerFlags |= f;
		}
		else
		{
			if (!this.HasPlayerFlag(f))
			{
				return;
			}
			this.playerFlags &= ~f;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x00077800 File Offset: 0x00075A00
	public void LightToggle(bool mask = true)
	{
		global::Item activeItem = this.GetActiveItem();
		if (activeItem != null)
		{
			global::BaseEntity heldEntity = activeItem.GetHeldEntity();
			if (heldEntity != null)
			{
				global::HeldEntity component = heldEntity.GetComponent<global::HeldEntity>();
				if (component)
				{
					component.SendMessage("SetLightsOn", mask && !component.LightsOn(), SendMessageOptions.DontRequireReceiver);
				}
			}
		}
		foreach (global::Item item in this.inventory.containerWear.itemList)
		{
			global::ItemModWearable component2 = item.info.GetComponent<global::ItemModWearable>();
			if (component2 && component2.emissive)
			{
				item.SetFlag(global::Item.Flag.IsOn, mask && !item.HasFlag(global::Item.Flag.IsOn));
				item.MarkDirty();
			}
		}
		if (this.isMounted)
		{
			this.GetMounted().LightToggle(this);
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06001504 RID: 5380 RVA: 0x000778F4 File Offset: 0x00075AF4
	public bool IsInTutorial
	{
		get
		{
			return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsInTutorial);
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06001505 RID: 5381 RVA: 0x00077904 File Offset: 0x00075B04
	public bool IsRestrained
	{
		get
		{
			return this.IsAlive() && this.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsRestrained);
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06001506 RID: 5382 RVA: 0x0007791C File Offset: 0x00075B1C
	public bool IsRestrainedOrSurrendering
	{
		get
		{
			return this.IsRestrained || this.CurrentGestureIsSurrendering;
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06001507 RID: 5383 RVA: 0x00077930 File Offset: 0x00075B30
	public bool ShouldRunFogOfWar
	{
		get
		{
			return (ConVar.Server.fogofwar && this.CurrentFogMode == global::BasePlayer.FogMode.Mainland) || (ConVar.Server.deepSeaFogofwar && this.CurrentFogMode == global::BasePlayer.FogMode.DeepSea);
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06001508 RID: 5384 RVA: 0x00077958 File Offset: 0x00075B58
	public global::BasePlayer.FogMode CurrentFogMode
	{
		get
		{
			if (global::DeepSeaManager.IsInsideDeepSea(this))
			{
				return global::BasePlayer.FogMode.DeepSea;
			}
			return global::BasePlayer.FogMode.Mainland;
		}
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x00077968 File Offset: 0x00075B68
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(16UL)]
	[global::BaseEntity.RPC_Server]
	public void FogImageUpdate(global::BaseEntity.RPCMessage msg)
	{
		byte b = msg.read.UInt8();
		byte index = msg.read.UInt8();
		uint num = msg.read.UInt32();
		uint num2 = msg.read.UInt32();
		List<uint> fogImageList = this.GetFogImageList();
		if (fogImageList.Count != 16)
		{
			fogImageList.Clear();
			for (int i = 0; i < 16; i++)
			{
				fogImageList.Add(0U);
			}
		}
		if (b == 0 && fogImageList[(int)index] == num)
		{
			return;
		}
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (array == null)
		{
			return;
		}
		global::FileStorage.server.RemoveEntityNum(this.net.ID, num2);
		uint value = global::FileStorage.server.Store(array, global::FileStorage.Type.png, this.net.ID, num2);
		fogImageList[(int)index] = value;
		this.DirtyPlayerState();
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x00077A40 File Offset: 0x00075C40
	private List<uint> GetFogImageList()
	{
		return this.GetFogImageList(this.CurrentFogMode);
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x00077A50 File Offset: 0x00075C50
	private List<uint> GetFogImageList(global::BasePlayer.FogMode mode)
	{
		if (mode == global::BasePlayer.FogMode.Mainland)
		{
			if (this.State.fogImagesMainland == null)
			{
				this.State.fogImagesMainland = Facepunch.Pool.Get<PooledList<uint>>();
			}
			return this.State.fogImagesMainland;
		}
		if (this.State.fogImagesDeepSea == null)
		{
			this.State.fogImagesDeepSea = Facepunch.Pool.Get<PooledList<uint>>();
		}
		return this.State.fogImagesDeepSea;
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x00077AB4 File Offset: 0x00075CB4
	public void ServerClearFog(bool mainland, bool deepSea)
	{
		if (mainland)
		{
			this.<ServerClearFog>g__ClearFogList|126_0(ref this.State.fogImagesMainland);
		}
		if (deepSea)
		{
			this.<ServerClearFog>g__ClearFogList|126_0(ref this.State.fogImagesDeepSea);
		}
		this.DirtyPlayerState();
		this.SendFogImagesToClient();
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x00077AEC File Offset: 0x00075CEC
	private void SendFogImagesToClient()
	{
		using (PooledList<uint> pooledList = Facepunch.Pool.Get<PooledList<uint>>())
		{
			pooledList.AddRange(this.GetFogImageList(global::BasePlayer.FogMode.Mainland));
			pooledList.AddRange(this.GetFogImageList(global::BasePlayer.FogMode.DeepSea));
			base.ClientRPCPlayerList<uint>(null, this, "ReceiveFogOfWarImages", pooledList);
		}
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x00077B44 File Offset: 0x00075D44
	private void OnFogOfWarStale()
	{
		global::BasePlayer.<OnFogOfWarStale>g__ClearFogList|128_0(this.GetFogImageList(global::BasePlayer.FogMode.Mainland));
		global::BasePlayer.<OnFogOfWarStale>g__ClearFogList|128_0(this.GetFogImageList(global::BasePlayer.FogMode.DeepSea));
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x0600150F RID: 5391 RVA: 0x00077B60 File Offset: 0x00075D60
	public bool InGesture
	{
		get
		{
			return this.currentGesture != null && (this.gestureFinishedTime > 0f || this.currentGesture.animationType == global::GestureConfig.AnimationType.Loop);
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06001510 RID: 5392 RVA: 0x00077B94 File Offset: 0x00075D94
	private bool CurrentGestureBlocksMovement
	{
		get
		{
			return this.InGesture && this.currentGesture.movementMode == global::GestureConfig.MovementCapabilities.NoMovement;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06001511 RID: 5393 RVA: 0x00077BB0 File Offset: 0x00075DB0
	public bool CurrentGestureIsDance
	{
		get
		{
			return this.InGesture && this.currentGesture.actionType == global::GestureConfig.GestureActionType.DanceAchievement;
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06001512 RID: 5394 RVA: 0x00077BCC File Offset: 0x00075DCC
	public bool CurrentGestureIsFullBody
	{
		get
		{
			return this.InGesture && this.currentGesture.playerModelLayer == global::GestureConfig.PlayerModelLayer.FullBody;
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06001513 RID: 5395 RVA: 0x00077BE8 File Offset: 0x00075DE8
	public bool CurrentGestureIsUpperBody
	{
		get
		{
			return this.InGesture && this.currentGesture.playerModelLayer == global::GestureConfig.PlayerModelLayer.UpperBody;
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06001514 RID: 5396 RVA: 0x00077C04 File Offset: 0x00075E04
	public bool CurrentGestureIsSurrendering
	{
		get
		{
			return this.InGesture && this.currentGesture.actionType == global::GestureConfig.GestureActionType.Surrender;
		}
	}

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06001515 RID: 5397 RVA: 0x00077C20 File Offset: 0x00075E20
	private bool InGestureCancelCooldown
	{
		get
		{
			return this.blockHeldInputTimer < 0.5f;
		}
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x00077C34 File Offset: 0x00075E34
	private global::BasePlayer.RPSWinState Opposite(global::BasePlayer.RPSWinState state)
	{
		if (state == global::BasePlayer.RPSWinState.Win)
		{
			return global::BasePlayer.RPSWinState.Loss;
		}
		if (state == global::BasePlayer.RPSWinState.Loss)
		{
			return global::BasePlayer.RPSWinState.Win;
		}
		return state;
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x00077C44 File Offset: 0x00075E44
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void Server_StartGesture(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsGestureBlocked())
		{
			return;
		}
		uint id = msg.read.UInt32();
		global::GestureConfig toPlay = global::GestureCollection.Instance.IdToGesture(id);
		this.Server_StartGesture(toPlay, global::BasePlayer.GestureStartSource.Player, false);
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x00077C7C File Offset: 0x00075E7C
	public void Server_StartGesture(uint gestureId)
	{
		global::GestureConfig toPlay = global::GestureCollection.Instance.IdToGesture(gestureId);
		this.Server_StartGesture(toPlay, global::BasePlayer.GestureStartSource.Player, false);
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x00077CA0 File Offset: 0x00075EA0
	public void Server_StartGesture(global::GestureConfig toPlay, global::BasePlayer.GestureStartSource startSource = global::BasePlayer.GestureStartSource.Player, bool bypassOwnershipCheck = false)
	{
		if (toPlay != null && toPlay.hideInWheel && startSource == global::BasePlayer.GestureStartSource.Player && !ConVar.Server.cinematic)
		{
			return;
		}
		if (toPlay != null && (bypassOwnershipCheck || startSource == global::BasePlayer.GestureStartSource.ServerAction || toPlay.IsOwnedBy(this, false)) && toPlay.CanBeUsedBy(this))
		{
			if (toPlay.animationType == global::GestureConfig.AnimationType.OneShot)
			{
				base.Invoke(new Action(this.TimeoutGestureServer), toPlay.duration);
			}
			else if (toPlay.animationType == global::GestureConfig.AnimationType.Loop)
			{
				base.InvokeRepeating(new Action(this.MonitorLoopingGesture), 0f, 0f);
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("Client_StartGesture"), toPlay.gestureId);
			this.gestureFinishedTime = toPlay.duration;
			this.currentGesture = toPlay;
			switch (toPlay.actionType)
			{
			case global::GestureConfig.GestureActionType.ShowNameTag:
				if (GameInfo.HasAchievements)
				{
					int val = this.CountWaveTargets(base.transform.position, 4f, 0.6f, this.eyes.HeadForward(), this.recentWaveTargets, 5);
					this.stats.Add("waved_at_players", val, global::Stats.Steam);
					this.stats.Save(true);
				}
				break;
			case global::GestureConfig.GestureActionType.DanceAchievement:
			{
				global::TriggerDanceAchievement triggerDanceAchievement = base.FindTrigger<global::TriggerDanceAchievement>();
				if (triggerDanceAchievement != null)
				{
					triggerDanceAchievement.NotifyDanceStarted();
				}
				break;
			}
			case global::GestureConfig.GestureActionType.Surrender:
				this.inventory.SetLockedByRestraint(true);
				break;
			}
			if (startSource == global::BasePlayer.GestureStartSource.Player && toPlay.hasMultiplayerInteraction)
			{
				this.SetPlayerFlag(global::BasePlayer.PlayerFlags.WaitingForGestureInteraction, true);
			}
			if (toPlay.animationType == global::GestureConfig.AnimationType.Loop)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x00077E28 File Offset: 0x00076028
	private void TimeoutGestureServer()
	{
		this.currentGesture = null;
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x00077E34 File Offset: 0x00076034
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_CancelGesture()
	{
		if (this.currentGesture != null && this.currentGesture.actionType == global::GestureConfig.GestureActionType.Surrender)
		{
			global::Handcuffs handcuffs = this.GetHeldEntity() as global::Handcuffs;
			if (handcuffs == null || !handcuffs.Locked)
			{
				this.inventory.SetLockedByRestraint(false);
			}
		}
		this.currentGesture = null;
		this.blockHeldInputTimer = 0f;
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.WaitingForGestureInteraction, false);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_RemoteCancelledGesture"));
		base.CancelInvoke(new Action(this.MonitorLoopingGesture));
		base.CancelInvoke(new Action(this.TimeoutGestureServer));
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x00077EE0 File Offset: 0x000760E0
	private void MonitorLoopingGesture()
	{
		bool flag = this.currentGesture != null && this.currentGesture.canDuckDuringGesture;
		if (this.modelState == null || (!flag && this.modelState.ducked) || (this.modelState.sleeping || this.IsWounded() || this.IsSwimming() || this.IsDead() || (this.isMounted && this.GetMounted().allowedGestures == global::BaseMountable.MountGestureType.UpperBody && !this.CurrentGestureIsUpperBody)) || (this.isMounted && this.GetMounted().allowedGestures == global::BaseMountable.MountGestureType.None))
		{
			this.Server_CancelGesture();
		}
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x00077F80 File Offset: 0x00076180
	private void NotifyGesturesNewItemEquipped()
	{
		if (this.InGesture)
		{
			this.Server_CancelGesture();
		}
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00077F90 File Offset: 0x00076190
	public int CountWaveTargets(Vector3 position, float distance, float minimumDot, Vector3 forward, HashSet<NetworkableId> workingList, int maxCount)
	{
		global::BasePlayer.<>c__DisplayClass165_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.position = position;
		CS$<>8__locals1.forward = forward;
		CS$<>8__locals1.minimumDot = minimumDot;
		CS$<>8__locals1.workingList = workingList;
		CS$<>8__locals1.sqrDistance = distance * distance;
		Group group = this.net.group;
		if (group == null)
		{
			return 0;
		}
		List<Network.Connection> subscribers = group.subscribers;
		int num = 0;
		for (int i = 0; i < subscribers.Count; i++)
		{
			Network.Connection connection = subscribers[i];
			if (connection.active)
			{
				global::BasePlayer basePlayer = connection.player as global::BasePlayer;
				if (this.<CountWaveTargets>g__CheckPlayer|165_0(basePlayer, ref CS$<>8__locals1))
				{
					CS$<>8__locals1.workingList.Add(basePlayer.net.ID);
					num++;
					if (num >= maxCount)
					{
						break;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00078050 File Offset: 0x00076250
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RequestJoinGesture(global::BaseEntity.RPCMessage msg)
	{
		NetworkableId uid = msg.read.EntityID();
		global::BasePlayer basePlayer = global::BaseNetworkable.serverEntities.Find(uid) as global::BasePlayer;
		if (!this.HasPlayerFlag(global::BasePlayer.PlayerFlags.WaitingForGestureInteraction) || !this.InGesture || this.currentGesture == null)
		{
			return;
		}
		this.interactiveGestureStartTime = 0f;
		if (msg.player != basePlayer)
		{
			return;
		}
		if (basePlayer != null)
		{
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.WaitingForGestureInteraction, false);
			if (this.currentGesture.actionType == global::GestureConfig.GestureActionType.RockPaperScissors)
			{
				this.rpsTarget = uid;
				basePlayer.rpsTarget = this.net.ID;
				basePlayer.Server_StartGesture(global::GestureCollection.Instance.StringToGesture("rps"), global::BasePlayer.GestureStartSource.ServerAction, false);
				base.ClientRPC(global::RpcTarget.Player("PromptToPickRPSHand", basePlayer), 10f);
				base.ClientRPC(global::RpcTarget.Player("PromptToPickRPSHand", this), 10f);
				if (basePlayer.IsBot)
				{
					basePlayer.Invoke(new Action(this.BotRPSRandomise), 2f);
				}
				if (this.IsBot)
				{
					base.Invoke(new Action(this.BotRPSRandomise), 2f);
				}
				base.InvokeRepeating(new Action(this.MonitorRPSGame), 0f, 0f);
			}
		}
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x0007819C File Offset: 0x0007639C
	private void BotRPSRandomise()
	{
		this.selectedRpsOption = UnityEngine.Random.Range(0, 3);
		Debug.Log(string.Format("Bot randomly selected {0}", this.selectedRpsOption));
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x000781C8 File Offset: 0x000763C8
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void SelectedRPSOption(global::BaseEntity.RPCMessage msg)
	{
		this.selectedRpsOption = msg.read.Int32();
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x000781DC File Offset: 0x000763DC
	private void MonitorRPSGame()
	{
		bool flag = false;
		global::BasePlayer basePlayer = global::BaseNetworkable.serverEntities.Find(this.rpsTarget) as global::BasePlayer;
		if (basePlayer == null || base.Distance(basePlayer) > 5f || this.IsWounded() || basePlayer.IsWounded() || this.IsDead() || basePlayer.IsDead())
		{
			flag = true;
		}
		if (!flag && this.interactiveGestureStartTime > 10f)
		{
			flag = true;
		}
		if (flag)
		{
			base.ClientRPC(global::RpcTarget.Player("CancelRPSGame", this));
			this.Server_CancelGesture();
			if (basePlayer != null)
			{
				base.ClientRPC(global::RpcTarget.Player("CancelRPSGame", basePlayer));
				basePlayer.Server_CancelGesture();
			}
			base.CancelInvoke(new Action(this.MonitorRPSGame));
		}
		if (basePlayer != null && basePlayer.selectedRpsOption != -1 && this.selectedRpsOption != -1)
		{
			global::BasePlayer.RPSWinState rpswinState = ((this.selectedRpsOption == 0 && basePlayer.selectedRpsOption == 2) || (this.selectedRpsOption == 1 && basePlayer.selectedRpsOption == 0) || (this.selectedRpsOption == 2 && basePlayer.selectedRpsOption == 1)) ? global::BasePlayer.RPSWinState.Win : global::BasePlayer.RPSWinState.Loss;
			if (this.selectedRpsOption == basePlayer.selectedRpsOption)
			{
				rpswinState = global::BasePlayer.RPSWinState.Draw;
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("OnRPSResult"), (int)rpswinState, this.selectedRpsOption);
			basePlayer.ClientRPC(global::RpcTarget.NetworkGroup("OnRPSResult"), (int)this.Opposite(rpswinState), basePlayer.selectedRpsOption);
			basePlayer.selectedRpsOption = -1;
			basePlayer.rpsTarget = default(NetworkableId);
			this.selectedRpsOption = -1;
			this.rpsTarget = default(NetworkableId);
			base.CancelInvoke(new Action(this.MonitorRPSGame));
			float time = (rpswinState == global::BasePlayer.RPSWinState.Draw) ? 2.5f : 5f;
			base.Invoke(new Action(this.Server_CancelGesture), time);
			basePlayer.Invoke(new Action(basePlayer.Server_CancelGesture), time);
		}
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x000783B0 File Offset: 0x000765B0
	private bool IsGestureBlocked()
	{
		if (this.isMounted && this.GetMounted().allowedGestures == global::BaseMountable.MountGestureType.None)
		{
			return true;
		}
		if (this.GetHeldEntity() && this.GetHeldEntity().BlocksGestures())
		{
			return true;
		}
		bool flag = this.currentGesture != null;
		if (flag && this.currentGesture.gestureType == global::GestureConfig.GestureType.Cinematic)
		{
			flag = false;
		}
		return this.IsWounded() || flag || this.IsDead() || this.IsSleeping() || this.IsRestrained;
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x00078434 File Offset: 0x00076634
	public bool InATeam()
	{
		if (this.currentTeam == 0UL)
		{
			return false;
		}
		if (this.Team == null)
		{
			Debug.LogWarning(string.Format("currentTeam on ({0}), userID ({1}) is {2} but Team is null", base.name, this.userID.Get(), this.currentTeam), this);
			return false;
		}
		return true;
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06001525 RID: 5413 RVA: 0x00078488 File Offset: 0x00076688
	public global::RelationshipManager.PlayerTeam Team
	{
		get
		{
			if (global::RelationshipManager.ServerInstance == null)
			{
				return null;
			}
			return global::RelationshipManager.ServerInstance.FindTeam(this.currentTeam);
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x000784AC File Offset: 0x000766AC
	public void DelayedTeamUpdate()
	{
		this.UpdateTeam(this.currentTeam);
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x000784BC File Offset: 0x000766BC
	public void TeamUpdate()
	{
		this.TeamUpdate(false);
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x000784C8 File Offset: 0x000766C8
	public void TeamUpdate(bool fullTeamUpdate)
	{
		if (!global::RelationshipManager.TeamsEnabled())
		{
			return;
		}
		if (this.IsConnected && this.currentTeam != 0UL)
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(this.currentTeam);
			if (playerTeam == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			using (PlayerTeam playerTeam2 = Facepunch.Pool.Get<PlayerTeam>())
			{
				playerTeam2.teamLeader = playerTeam.teamLeader;
				playerTeam2.teamID = playerTeam.teamID;
				playerTeam2.teamName = playerTeam.teamName;
				playerTeam2.members = Facepunch.Pool.Get<List<PlayerTeam.TeamMember>>();
				playerTeam2.teamLifetime = playerTeam.teamLifetime;
				playerTeam2.teamPings = Facepunch.Pool.Get<List<MapNote>>();
				foreach (ulong playerID in playerTeam.members)
				{
					global::BasePlayer basePlayer = global::RelationshipManager.FindByID(playerID);
					if (!basePlayer || !basePlayer.IsInTutorial)
					{
						PlayerTeam.TeamMember teamMember = Facepunch.Pool.Get<PlayerTeam.TeamMember>();
						teamMember.displayName = ((basePlayer != null) ? basePlayer.displayName : (SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(playerID) ?? "DEAD"));
						teamMember.healthFraction = ((basePlayer != null && basePlayer.IsAlive()) ? basePlayer.healthFraction : 0f);
						teamMember.position = ((basePlayer != null) ? basePlayer.transform.position : Vector3.zero);
						teamMember.online = (basePlayer != null && !basePlayer.IsSleeping());
						teamMember.wounded = (basePlayer != null && basePlayer.IsWounded());
						if ((!this.sentInstrumentTeamAchievement || !this.sentSummerTeamAchievement) && basePlayer != null)
						{
							if (basePlayer.GetHeldEntity() && basePlayer.GetHeldEntity().IsInstrument())
							{
								num++;
							}
							if (basePlayer.isMounted)
							{
								if (basePlayer.GetMounted().IsInstrument())
								{
									num++;
								}
								if (basePlayer.GetMounted().IsSummerDlcVehicle)
								{
									num2++;
								}
							}
							if (num >= 4 && !this.sentInstrumentTeamAchievement)
							{
								this.GiveAchievement("TEAM_INSTRUMENTS", false);
								this.sentInstrumentTeamAchievement = true;
							}
							if (num2 >= 4)
							{
								this.GiveAchievement("SUMMER_INFLATABLE", false);
								this.sentSummerTeamAchievement = true;
							}
						}
						teamMember.userID = playerID;
						playerTeam2.members.Add(teamMember);
						if (basePlayer != null)
						{
							if (basePlayer.State.pings != null && basePlayer.State.pings.Count > 0 && basePlayer != this)
							{
								playerTeam2.teamPings.AddRange(basePlayer.State.pings);
							}
							if (fullTeamUpdate && basePlayer != this)
							{
								basePlayer.TeamUpdate(false);
							}
						}
					}
				}
				playerTeam2.leaderMapNotes = Facepunch.Pool.Get<List<MapNote>>();
				PlayerState playerState = SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Get(playerTeam.teamLeader);
				if (((playerState != null) ? playerState.pointsOfInterest : null) != null)
				{
					foreach (MapNote item in playerState.pointsOfInterest)
					{
						playerTeam2.leaderMapNotes.Add(item);
					}
				}
				if (Interface.CallHook("OnTeamUpdated", this.currentTeam, playerTeam2, this) != null)
				{
					return;
				}
				base.ClientRPC(global::RpcTarget.PlayerAndSpectators("CLIENT_ReceiveTeamInfo", this), playerTeam2);
				if (playerTeam2.leaderMapNotes != null)
				{
					playerTeam2.leaderMapNotes.Clear();
				}
				if (playerTeam2.teamPings != null)
				{
					playerTeam2.teamPings.Clear();
				}
				global::BasePlayer basePlayer2 = global::BasePlayer.FindByID(playerTeam.teamLeader);
				if (fullTeamUpdate && basePlayer2 != null && basePlayer2 != this)
				{
					basePlayer2.TeamUpdate(false);
				}
			}
		}
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x000788D0 File Offset: 0x00076AD0
	public void UpdateTeam(ulong newTeam)
	{
		if (Interface.CallHook("OnTeamUpdate", this.currentTeam, newTeam, this) != null)
		{
			return;
		}
		this.currentTeam = newTeam;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (global::RelationshipManager.ServerInstance.FindTeam(newTeam) == null)
		{
			this.ClearTeam();
			return;
		}
		this.TeamUpdate();
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x00078928 File Offset: 0x00076B28
	public void ClearTeam()
	{
		this.currentTeam = 0UL;
		base.ClientRPC(global::RpcTarget.PlayerAndSpectators("CLIENT_ClearTeam", this));
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0007894C File Offset: 0x00076B4C
	public void ClearPendingInvite()
	{
		base.ClientRPC(global::RpcTarget.Player("CLIENT_PendingInvite", this), "", 0UL, 0UL);
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00078968 File Offset: 0x00076B68
	public global::HeldEntity GetHeldEntity()
	{
		if (!base.isServer)
		{
			return null;
		}
		global::Item activeItem = this.GetActiveItem();
		if (activeItem == null)
		{
			return null;
		}
		return activeItem.GetHeldEntity() as global::HeldEntity;
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x00078998 File Offset: 0x00076B98
	public bool TryGetHeldEntity<T>(out T heldEntity) where T : global::HeldEntity
	{
		heldEntity = default(T);
		global::HeldEntity heldEntity2 = this.GetHeldEntity();
		if (heldEntity2 == null)
		{
			return false;
		}
		T t = heldEntity2 as T;
		if (t != null)
		{
			heldEntity = t;
			return true;
		}
		return false;
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x000789DC File Offset: 0x00076BDC
	public bool IsHoldingEntity<T>()
	{
		global::HeldEntity heldEntity = this.GetHeldEntity();
		return !(heldEntity == null) && heldEntity is T;
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x00078A04 File Offset: 0x00076C04
	public global::Shield GetActiveShield()
	{
		if (!this.GetHeldEntity())
		{
			return null;
		}
		if (!this.GetHeldEntity().canBeUsedWithShield)
		{
			return null;
		}
		global::Item anyBackpack = this.inventory.GetAnyBackpack();
		global::ItemModShield itemModShield;
		if (anyBackpack != null && anyBackpack.info.TryGetComponent<global::ItemModShield>(out itemModShield))
		{
			return anyBackpack.GetHeldEntity() as global::Shield;
		}
		return null;
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x00078A5C File Offset: 0x00076C5C
	public bool GetActiveShield(out global::Shield foundShield)
	{
		foundShield = null;
		if (!this.GetHeldEntity())
		{
			return false;
		}
		if (!this.GetHeldEntity().canBeUsedWithShield)
		{
			return false;
		}
		global::Item anyBackpack = this.inventory.GetAnyBackpack();
		global::ItemModShield itemModShield;
		if (anyBackpack != null && anyBackpack.info.TryGetComponent<global::ItemModShield>(out itemModShield))
		{
			foundShield = (anyBackpack.GetHeldEntity() as global::Shield);
			return foundShield != null;
		}
		return false;
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x00078AC0 File Offset: 0x00076CC0
	public bool IsHostileItem(global::Item item)
	{
		if (!item.info.isHoldable)
		{
			return false;
		}
		global::ItemModEntity component = item.info.GetComponent<global::ItemModEntity>();
		if (component == null)
		{
			return false;
		}
		GameObject gameObject = component.entityPrefab.Get();
		if (gameObject == null)
		{
			return false;
		}
		global::AttackEntity component2 = gameObject.GetComponent<global::AttackEntity>();
		return !(component2 == null) && component2.hostile;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x00078B24 File Offset: 0x00076D24
	public bool IsItemHoldRestricted(global::Item item)
	{
		return !this.IsNpc && (this.InSafeZone() && item != null && this.IsHostileItem(item));
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x00078B48 File Offset: 0x00076D48
	public virtual void HeldEntityServerTick()
	{
		global::HeldEntity heldEntity = this.GetHeldEntity();
		if (heldEntity != null)
		{
			heldEntity.ServerTick(this);
			global::Shield shield;
			if (heldEntity.canBeUsedWithShield && this.GetActiveShield(out shield))
			{
				shield.ServerTick(this);
			}
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x06001534 RID: 5428 RVA: 0x00078B88 File Offset: 0x00076D88
	private bool CanUseMapMarkers
	{
		get
		{
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(base.isServer);
			return !(activeGameMode != null) || activeGameMode.mapMarkers;
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x06001535 RID: 5429 RVA: 0x00078BB4 File Offset: 0x00076DB4
	// (set) Token: 0x06001536 RID: 5430 RVA: 0x00078BC4 File Offset: 0x00076DC4
	public MapNote ServerCurrentDeathNote
	{
		get
		{
			return this.State.deathMarker;
		}
		set
		{
			this.State.deathMarker = value;
		}
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x00078BD4 File Offset: 0x00076DD4
	public void ClearDeathMarker(bool sendToClient = false)
	{
		if (this.IsNpc)
		{
			return;
		}
		if (this.ServerCurrentDeathNote != null)
		{
			Facepunch.Pool.Free<MapNote>(ref this.State.deathMarker);
		}
		this.DirtyPlayerState();
		if (sendToClient)
		{
			this.SendMarkersToClient();
		}
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x00078C08 File Offset: 0x00076E08
	public void Server_LogDeathMarker(Vector3 position)
	{
		if (this.IsNpc)
		{
			return;
		}
		if (this.ServerCurrentDeathNote == null)
		{
			this.ServerCurrentDeathNote = Facepunch.Pool.Get<MapNote>();
			this.ServerCurrentDeathNote.noteType = 0;
		}
		this.ServerCurrentDeathNote.worldPosition = position;
		base.ClientRPC(global::RpcTarget.Player("Client_AddNewDeathMarker", this), this.ServerCurrentDeathNote);
		this.DirtyPlayerState();
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x00078C68 File Offset: 0x00076E68
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(MapNote)
	})]
	[global::BaseEntity.RPC_Server.CallsPerSecond(8UL)]
	public void Server_AddMarker(global::BaseEntity.RPCMessage msg)
	{
		MapNote mapNote = msg.read.Proto<MapNote>(null);
		if (Interface.CallHook("OnMapMarkerAdd", this, mapNote) != null)
		{
			return;
		}
		if (!this.CanUseMapMarkers)
		{
			return;
		}
		if (this.State.pointsOfInterest == null)
		{
			this.State.pointsOfInterest = Facepunch.Pool.Get<List<MapNote>>();
		}
		if (this.State.pointsOfInterest.Count >= ConVar.Server.maximumMapMarkers)
		{
			msg.player.ShowToast(global::GameTip.Styles.Blue_Short, global::BasePlayer.MarkerLimitPhrase, false, new string[]
			{
				ConVar.Server.maximumMapMarkers.ToString()
			});
			return;
		}
		if (mapNote.label == "auto-name")
		{
			int num = this.FindUnusedNumberName(100);
			if (num != -1)
			{
				mapNote.label = num.ToString();
			}
		}
		this.ValidateMapNote(mapNote);
		if (mapNote.colourIndex == -1)
		{
			mapNote.colourIndex = this.FindUnusedPointOfInterestColour();
		}
		this.State.pointsOfInterest.Add(mapNote);
		this.DirtyPlayerState();
		this.SendMarkersToClient();
		this.TeamUpdate();
		Interface.CallHook("OnMapMarkerAdded", this, mapNote);
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00078D6C File Offset: 0x00076F6C
	private int FindUnusedNumberName(int maxToCheck = 100)
	{
		List<MapNote> pointsOfInterest = this.State.pointsOfInterest;
		for (int i = 1; i < maxToCheck; i++)
		{
			bool flag = false;
			using (List<MapNote>.Enumerator enumerator = pointsOfInterest.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.label == i.ToString())
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x00078DEC File Offset: 0x00076FEC
	private int FindUnusedPointOfInterestColour()
	{
		if (this.State.pointsOfInterest == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			if (this.<FindUnusedPointOfInterestColour>g__HasColour|210_0(num))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x00078E24 File Offset: 0x00077024
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void Server_UpdateMarker(global::BaseEntity.RPCMessage msg)
	{
		if (this.State.pointsOfInterest == null)
		{
			this.State.pointsOfInterest = Facepunch.Pool.Get<List<MapNote>>();
		}
		int num = msg.read.Int32();
		if (this.State.pointsOfInterest.Count <= num)
		{
			return;
		}
		using (MapNote mapNote = msg.read.Proto<MapNote>(null))
		{
			this.ValidateMapNote(mapNote);
			mapNote.CopyTo(this.State.pointsOfInterest[num]);
			this.DirtyPlayerState();
			this.SendMarkersToClient();
			this.TeamUpdate();
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x00078EC8 File Offset: 0x000770C8
	private void ValidateMapNote(MapNote n)
	{
		if (n.label != null)
		{
			n.label = n.label.Truncate(10, null).ToUpperInvariant();
		}
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x00078EEC File Offset: 0x000770EC
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	public void Server_RemovePointOfInterest(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (this.State.pointsOfInterest != null && this.State.pointsOfInterest.Count > num && num >= 0)
		{
			if (Interface.CallHook("OnMapMarkerRemove", this, this.State.pointsOfInterest, num) != null)
			{
				return;
			}
			this.State.pointsOfInterest[num].Dispose();
			this.State.pointsOfInterest.RemoveAt(num);
			this.DirtyPlayerState();
			this.SendMarkersToClient();
			this.TeamUpdate();
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x00078F84 File Offset: 0x00077184
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void Server_RequestMarkers(global::BaseEntity.RPCMessage msg)
	{
		this.SendMarkersToClient();
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x00078F8C File Offset: 0x0007718C
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void Server_ClearMapMarkers(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnMapMarkersClear", this, this.State.pointsOfInterest) != null)
		{
			return;
		}
		MapNote serverCurrentDeathNote = this.ServerCurrentDeathNote;
		if (serverCurrentDeathNote != null)
		{
			serverCurrentDeathNote.Dispose();
		}
		this.ServerCurrentDeathNote = null;
		if (this.State.pointsOfInterest != null)
		{
			foreach (MapNote mapNote in this.State.pointsOfInterest)
			{
				if (mapNote != null)
				{
					mapNote.Dispose();
				}
			}
			this.State.pointsOfInterest.Clear();
		}
		this.DirtyPlayerState();
		this.TeamUpdate();
		Interface.CallHook("OnMapMarkersCleared", this);
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x00079050 File Offset: 0x00077250
	[global::BaseEntity.RPC_Server.CallsPerSecond(8UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void Server_ClearPointsOfInterest(global::BaseEntity.RPCMessage msg)
	{
		if (this.State.pointsOfInterest != null)
		{
			foreach (MapNote mapNote in this.State.pointsOfInterest)
			{
				if (mapNote != null)
				{
					mapNote.Dispose();
				}
			}
			this.State.pointsOfInterest.Clear();
		}
		this.DirtyPlayerState();
		this.TeamUpdate();
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x000790D4 File Offset: 0x000772D4
	public void SendMarkersToClient()
	{
		using (MapNoteList mapNoteList = Facepunch.Pool.Get<MapNoteList>())
		{
			mapNoteList.notes = Facepunch.Pool.Get<List<MapNote>>();
			if (this.ServerCurrentDeathNote != null)
			{
				mapNoteList.notes.Add(this.ServerCurrentDeathNote);
			}
			if (this.State.pointsOfInterest != null)
			{
				mapNoteList.notes.AddRange(this.State.pointsOfInterest);
			}
			Interface.CallHook("OnPlayerMarkersSend", this, mapNoteList);
			base.ClientRPC(global::RpcTarget.Player("Client_ReceiveMarkers", this), mapNoteList);
			mapNoteList.notes.Clear();
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x06001543 RID: 5443 RVA: 0x00079174 File Offset: 0x00077374
	private Action actionAssignFollowUpMission
	{
		get
		{
			if (this._actionAssignFollowUpMission == null)
			{
				this._actionAssignFollowUpMission = new Action(this.AssignFollowUpMission);
			}
			return this._actionAssignFollowUpMission;
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06001544 RID: 5444 RVA: 0x00079198 File Offset: 0x00077398
	private Action actionCheckValidMissionsUpdateComplete
	{
		get
		{
			if (this._actionCheckValidMissionsUpdateComplete == null)
			{
				this._actionCheckValidMissionsUpdateComplete = new Action(this.CheckValidMissionsUpdateComplete);
			}
			return this._actionCheckValidMissionsUpdateComplete;
		}
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x000791BC File Offset: 0x000773BC
	public bool HasAttemptedMission(uint missionID)
	{
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			if (this.acceptedMissions[i].missionID == missionID)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x000791F8 File Offset: 0x000773F8
	public bool IsAnyMissionActive()
	{
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			if (this.acceptedMissions[i].IsActive())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x00079234 File Offset: 0x00077434
	public bool HasCompletedMission(uint missionID)
	{
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
			if (missionInstance.missionID == missionID && missionInstance.status == global::BaseMission.MissionStatus.Completed)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0007927C File Offset: 0x0007747C
	public bool HasFailedMission(uint missionID)
	{
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
			if (missionInstance.missionID == missionID && missionInstance.status == global::BaseMission.MissionStatus.Failed)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x000792C4 File Offset: 0x000774C4
	public bool CanAcceptMission(global::BaseMission mission)
	{
		bool result;
		using (TimeWarning.New("BasePlayer-Mission.CanAcceptMission", 0))
		{
			if (this.HasActiveMission())
			{
				result = false;
			}
			else
			{
				if (mission.prerequisiteMissions != null && mission.prerequisiteMissions.Length != 0)
				{
					foreach (global::BaseMission.MissionDependancy missionDependancy in mission.prerequisiteMissions)
					{
						bool flag = false;
						for (int j = 0; j < this.acceptedMissions.Count; j++)
						{
							global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[j];
							if (missionInstance.missionID == missionDependancy.missionID && missionInstance.status == missionDependancy.desiredStatus)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							return false;
						}
					}
				}
				uint id = mission.id;
				if (mission.isRepeatable)
				{
					bool flag2 = this.HasCompletedMission(id);
					bool flag3 = this.HasFailedMission(id);
					if (flag2 && mission.repeatDelaySecondsSuccess <= -1)
					{
						return false;
					}
					if (flag3 && mission.repeatDelaySecondsFailed <= -1)
					{
						return false;
					}
					for (int k = 0; k < this.acceptedMissions.Count; k++)
					{
						global::BaseMission.MissionInstance missionInstance2 = this.acceptedMissions[k];
						if (missionInstance2.missionID == id && missionInstance2.endTimeUtcSeconds != -9223372036854775808L)
						{
							float num = 0f;
							if (missionInstance2.status == global::BaseMission.MissionStatus.Completed)
							{
								num = (float)mission.repeatDelaySecondsSuccess;
							}
							else if (missionInstance2.status == global::BaseMission.MissionStatus.Failed)
							{
								num = (float)mission.repeatDelaySecondsFailed;
							}
							if ((float)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - missionInstance2.endTimeUtcSeconds) * ConVar.Time.missiontimerscale < num)
							{
								return false;
							}
						}
					}
				}
				else if (this.HasCompletedMission(id))
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x0007949C File Offset: 0x0007769C
	public bool Server_CanAcceptMission(global::IMissionProvider provider, uint missionId)
	{
		global::BaseMission fromID = global::MissionManifest.GetFromID(missionId);
		if (fromID == null)
		{
			Debug.LogError(string.Format("Mission ID {0} not found in manifest", missionId));
			return false;
		}
		return this.Server_CanAcceptMission(provider.ProviderID(), fromID);
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x000794E0 File Offset: 0x000776E0
	public bool Server_CanAcceptMission(global::IMissionProvider provider, global::BaseMission mission)
	{
		return this.Server_CanAcceptMission(provider.ProviderID(), mission);
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000794F0 File Offset: 0x000776F0
	public bool Server_CanAcceptMission(NetworkableId providerNetId, global::BaseMission mission)
	{
		bool flag;
		mission.Server_UpdateMissionValidState(providerNetId, out flag);
		return flag && this.CanAcceptMission(mission);
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x00079514 File Offset: 0x00077714
	private void PrepareMissionsForTutorial()
	{
		using (PooledList<int> pooledList = Facepunch.Pool.Get<PooledList<int>>())
		{
			if (this.acceptedMissions.Count > 0)
			{
				for (int i = this.acceptedMissions.Count - 1; i >= 0; i--)
				{
					global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
					if (missionInstance != null)
					{
						if (missionInstance.IsActive())
						{
							missionInstance.GetMission().MissionFailed(missionInstance, this, global::BaseMission.MissionFailReason.ResetPlayerState, false);
						}
						if (missionInstance.GetMission() is global::TutorialMission)
						{
							pooledList.Add(i);
						}
					}
				}
			}
			for (int j = 0; j < pooledList.Count; j++)
			{
				int index = pooledList[j];
				global::BaseMission.MissionInstance missionInstance2 = this.acceptedMissions[index];
				Facepunch.Pool.Free<global::BaseMission.MissionInstance>(ref missionInstance2);
				this.acceptedMissions.RemoveAt(index);
			}
			this.SetActiveMissionIndex(-1);
			this.MissionsDirty(true);
		}
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x000795F0 File Offset: 0x000777F0
	public void AbandonActiveMission()
	{
		global::BaseMission.MissionInstance missionInstance;
		if (!this.TryGetActiveMissionInstance(out missionInstance))
		{
			return;
		}
		missionInstance.GetMission().MissionFailed(missionInstance, this, global::BaseMission.MissionFailReason.Abandon, true);
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x00079618 File Offset: 0x00077818
	public void ServerThinkMissions(float delta)
	{
		if (this.timeSinceServerMissionThink < 1f)
		{
			this.timeSinceServerMissionThink += delta;
			return;
		}
		try
		{
			for (int i = 0; i < this.acceptedMissions.Count; i++)
			{
				global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
				try
				{
					missionInstance.ServerThink(this, this.timeSinceServerMissionThink);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		finally
		{
		}
		this.timeSinceServerMissionThink = 0f;
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x000796A8 File Offset: 0x000778A8
	private static void ServerThinkMissionsParallel(global::PlayerCache playerCache, float delta)
	{
		using (TimeWarning.New("ServerThinkMissionsParallel", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				basePlayer.ServerThinkMissions(delta);
			}
		}
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x00079720 File Offset: 0x00077920
	public void MissionsDirty(bool saveImmediately = false)
	{
		if (!global::BaseMission.missionsenabled)
		{
			return;
		}
		this._missionsDirty = true;
		if (saveImmediately)
		{
			this.SaveMissionsIfDirty();
		}
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0007973C File Offset: 0x0007793C
	public void SaveMissionsIfDirty()
	{
		if (!this._missionsDirty)
		{
			return;
		}
		if (!global::BaseMission.missionsenabled)
		{
			return;
		}
		this.UpdatePlayerStateMissionsData();
		this.DirtyPlayerState();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this._missionsDirty = false;
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x0007976C File Offset: 0x0007796C
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, uint identifier, float amount)
	{
		this.ProcessMissionEvent(type, new global::BaseMission.MissionEventPayload
		{
			UintIdentifier = identifier
		}, amount);
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x00079794 File Offset: 0x00077994
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, uint identifier, float amount, Vector3 worldPos)
	{
		this.ProcessMissionEvent(type, new global::BaseMission.MissionEventPayload
		{
			UintIdentifier = identifier,
			WorldPosition = worldPos
		}, amount);
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x000797C4 File Offset: 0x000779C4
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, int identifier, float amount)
	{
		this.ProcessMissionEvent(type, new global::BaseMission.MissionEventPayload
		{
			IntIdentifier = identifier
		}, amount);
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x000797EC File Offset: 0x000779EC
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, NetworkableId identifier, float amount)
	{
		this.ProcessMissionEvent(type, new global::BaseMission.MissionEventPayload
		{
			NetworkIdentifier = identifier
		}, amount);
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00079814 File Offset: 0x00077A14
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, string identifier, float amount)
	{
		this.ProcessMissionEvent(type, new global::BaseMission.MissionEventPayload
		{
			StringIdentifier = identifier
		}, amount);
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x0007983C File Offset: 0x00077A3C
	public void ProcessMissionEvent(global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
	{
		if (!global::BaseMission.missionsenabled)
		{
			return;
		}
		if (this.acceptedMissions == null)
		{
			return;
		}
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			this.acceptedMissions[i].ProcessMissionEvent(this, type, payload, amount);
		}
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x00079888 File Offset: 0x00077A88
	public void RegisterFollowupMission(global::BaseMission targetMission, global::IMissionProvider provider)
	{
		this.followupMission = targetMission;
		this.followupMissionProvider = provider;
		if (this.followupMission != null && this.followupMissionProvider != null)
		{
			base.Invoke(this.actionAssignFollowUpMission, 1.5f);
		}
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x000798C0 File Offset: 0x00077AC0
	private void AssignFollowUpMission()
	{
		if (this.followupMission != null && this.followupMissionProvider != null)
		{
			global::BaseMission.AssignMission(this, this.followupMissionProvider, this.followupMission);
		}
		this.followupMission = null;
		this.followupMissionProvider = null;
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x0600155B RID: 5467 RVA: 0x000798FC File Offset: 0x00077AFC
	public bool HasPendingFollowupMission
	{
		get
		{
			return base.IsInvoking(this.actionAssignFollowUpMission);
		}
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x0007990C File Offset: 0x00077B0C
	private void UpdatePlayerStateMissionsData()
	{
		Missions missions = this.State.missions;
		if (missions != null)
		{
			missions.Dispose();
		}
		this.State.missions = Facepunch.Pool.Get<Missions>();
		this.State.missions.missions = Facepunch.Pool.Get<List<MissionInstance>>();
		int num = this.GetActiveMissionIndex();
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
			global::BaseMission baseMission = null;
			bool flag = missionInstance != null && global::MissionManifest.TryGetFromID(missionInstance.missionID, out baseMission);
			bool flag2 = missionInstance != null && missionInstance.status != global::BaseMission.MissionStatus.Undefined && missionInstance.status != global::BaseMission.MissionStatus.Pending;
			if (missionInstance == null || !flag || !flag2)
			{
				if (missionInstance == null)
				{
					Debug.LogError(string.Format("Null mission instance at index {0} on player {1}", i, base.name), this);
				}
				else
				{
					if (!flag)
					{
						Debug.LogError(string.Format("Failed to find a mission for instance ID {0} at index {1} on player {2}", missionInstance.missionID, i, base.name), this);
					}
					if (!flag2)
					{
						Debug.LogError(string.Format("Mission for instance ID {0} at index {1} on player {2} has invalid status: {3}", new object[]
						{
							missionInstance.missionID,
							i,
							base.name,
							missionInstance.status
						}), this);
					}
				}
				if (num != -1 && i == num)
				{
					num = -1;
				}
			}
			else
			{
				MissionInstance missionInstance2 = Facepunch.Pool.Get<MissionInstance>();
				missionInstance2.missionID = missionInstance.missionID;
				missionInstance2.missionStatus = (uint)missionInstance.status;
				MissionInstanceData missionInstanceData = Facepunch.Pool.Get<MissionInstanceData>();
				missionInstanceData.providerID = missionInstance.providerID;
				missionInstanceData.startTimeUtcSeconds = missionInstance.startTimeUtcSeconds;
				missionInstanceData.endTimeUtcSeconds = missionInstance.endTimeUtcSeconds;
				missionInstanceData.hasDispensedRewards = missionInstance.hasDispensedRewards;
				missionInstanceData.missionPoints = Facepunch.Pool.Get<List<ProtoBuf.MissionPoint>>();
				foreach (KeyValuePair<string, Vector3> keyValuePair in missionInstance.missionPoints)
				{
					ProtoBuf.MissionPoint missionPoint = Facepunch.Pool.Get<ProtoBuf.MissionPoint>();
					missionPoint.identifier = keyValuePair.Key;
					missionPoint.location = keyValuePair.Value;
					missionInstanceData.missionPoints.Add(missionPoint);
				}
				missionInstanceData.objectiveStatuses = Facepunch.Pool.Get<List<ObjectiveStatus>>();
				int count = missionInstance.objectiveStatuses.Count;
				int num2 = baseMission.objectives.Length;
				if (count != num2)
				{
					Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", baseMission.name, count, num2), baseMission);
				}
				for (int j = 0; j < count; j++)
				{
					global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = missionInstance.objectiveStatuses[j];
					ObjectiveStatus objectiveStatus2 = Facepunch.Pool.Get<ObjectiveStatus>();
					objectiveStatus2.softCompleted = objectiveStatus.softCompleted;
					objectiveStatus2.blockReset = objectiveStatus.blockReset;
					objectiveStatus2.completed = objectiveStatus.completed;
					objectiveStatus2.failed = objectiveStatus.failed;
					objectiveStatus2.started = objectiveStatus.started;
					objectiveStatus2.progressCurrent = objectiveStatus.progressCurrent;
					objectiveStatus2.progressTarget = objectiveStatus.progressTarget;
					objectiveStatus2.worldLocation = objectiveStatus.worldLocation;
					missionInstanceData.objectiveStatuses.Add(objectiveStatus2);
				}
				missionInstanceData.missionEntities = Facepunch.Pool.Get<List<ProtoBuf.MissionEntity>>();
				foreach (KeyValuePair<string, global::MissionEntity> keyValuePair2 in missionInstance.spawnedMissionEntities)
				{
					global::BaseEntity baseEntity = (keyValuePair2.Value != null) ? keyValuePair2.Value.GetEntity() : null;
					if (baseEntity.IsValid())
					{
						ProtoBuf.MissionEntity missionEntity = Facepunch.Pool.Get<ProtoBuf.MissionEntity>();
						missionEntity.identifier = keyValuePair2.Key;
						missionEntity.entityID = baseEntity.net.ID;
						missionInstanceData.missionEntities.Add(missionEntity);
					}
				}
				missionInstanceData.persistentMissionEntities = Facepunch.Pool.Get<List<PersistentMissionEntityData>>();
				for (int k = 0; k < missionInstance.persistentMissionEntities.Count; k++)
				{
					global::BaseEntity baseEntity2 = missionInstance.persistentMissionEntities[k];
					if (baseEntity2.IsValid())
					{
						PersistentMissionEntityData persistentMissionEntityData = Facepunch.Pool.Get<PersistentMissionEntityData>();
						persistentMissionEntityData.entityID = baseEntity2.net.ID;
						missionInstanceData.persistentMissionEntities.Add(persistentMissionEntityData);
					}
				}
				missionInstance2.instanceData = missionInstanceData;
				this.State.missions.missions.Add(missionInstance2);
			}
		}
		this.State.missions.activeMission = num;
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00079D80 File Offset: 0x00077F80
	public void WipeMissions(bool saveImmediately)
	{
		for (int i = this.acceptedMissions.Count - 1; i >= 0; i--)
		{
			global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
			if (missionInstance != null)
			{
				missionInstance.GetMission().MissionFailed(missionInstance, this, global::BaseMission.MissionFailReason.ResetPlayerState, false);
				Facepunch.Pool.Free<global::BaseMission.MissionInstance>(ref missionInstance);
			}
		}
		this.acceptedMissions.Clear();
		this.SetActiveMissionIndex(-1);
		this.MissionsDirty(saveImmediately);
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x00079DE4 File Offset: 0x00077FE4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	private void Server_RequestValidMissionsUpdate(global::BaseEntity.RPCMessage _)
	{
		if (this.IsNpc)
		{
			Debug.LogError(base.name + " is a NPC, cannot proceed", this);
			return;
		}
		if (global::BaseMission.validStatesToProcess.Count > 0)
		{
			global::BasePlayer.playersRequestingValidStatesUpdate.TryAdd(this);
			return;
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		if (realtimeSinceStartup - global::BasePlayer.lastServerValidMissionsUpdate > 3f)
		{
			global::BasePlayer.lastServerValidMissionsUpdate = realtimeSinceStartup;
			global::BasePlayer.playersRequestingValidStatesUpdate.Add(this);
			global::BasePlayer.Server_StartValidMissionsUpdate();
			base.InvokeRepeating(this.actionCheckValidMissionsUpdateComplete, 0f, 0f);
			return;
		}
		this.Server_SendValidMissionStates();
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00079E74 File Offset: 0x00078074
	private static void Server_StartValidMissionsUpdate()
	{
		for (int i = 0; i < global::NPCTalking.serverMissionProviders.Count; i++)
		{
			global::IMissionProvider missionProvider = global::NPCTalking.serverMissionProviders[i];
			if (!missionProvider.IsUnityNull<global::IMissionProvider>())
			{
				BufferList<global::BaseMission> allMissions = missionProvider.GetAllMissions();
				int count = allMissions.Count;
				if (count > 0)
				{
					for (int j = 0; j < count; j++)
					{
						global::BaseMission mission = allMissions[j];
						global::BaseMission.MissionIdentifierData missionIdentifierData = new global::BaseMission.MissionIdentifierData(mission, missionProvider.ProviderID());
						if (global::BaseMission.validStatesToProcess.TryAdd(missionIdentifierData))
						{
							global::BaseMission.updateMissionValidStateWorkQueue.Add(missionIdentifierData);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x00079F00 File Offset: 0x00078100
	private void CheckValidMissionsUpdateComplete()
	{
		if (global::BaseMission.validStatesToProcess.Count > 0)
		{
			return;
		}
		base.CancelInvoke(this.actionCheckValidMissionsUpdateComplete);
		for (int i = 0; i < global::BasePlayer.playersRequestingValidStatesUpdate.Count; i++)
		{
			global::BasePlayer basePlayer = global::BasePlayer.playersRequestingValidStatesUpdate[i];
			if (basePlayer != null && basePlayer.IsConnected)
			{
				basePlayer.Server_SendValidMissionStates();
			}
		}
		global::BasePlayer.playersRequestingValidStatesUpdate.Clear();
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00079F6C File Offset: 0x0007816C
	private void Server_SendValidMissionStates()
	{
		using (MissionAcceptStatesList missionAcceptStatesList = Facepunch.Pool.Get<MissionAcceptStatesList>())
		{
			missionAcceptStatesList.missionAcceptStates = Facepunch.Pool.Get<List<MissionAcceptState>>();
			foreach (KeyValuePair<global::BaseMission.MissionIdentifierData, global::BaseMission.MissionValidStateData> keyValuePair in global::BaseMission.server_missionInstanceValidStates)
			{
				MissionAcceptState missionAcceptState = Facepunch.Pool.Get<MissionAcceptState>();
				missionAcceptState.providerNetId = keyValuePair.Key.missionProviderNetId;
				missionAcceptState.missionID = keyValuePair.Key.mission.id;
				missionAcceptState.canAccept = keyValuePair.Value.isValid;
				missionAcceptStatesList.missionAcceptStates.Add(missionAcceptState);
			}
			base.ClientRPC(global::RpcTarget.Player("Client_ReceiveValidMissionStates", this), missionAcceptStatesList);
		}
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x0007A040 File Offset: 0x00078240
	public void Server_SendCanAcceptMissionsFromProvider(global::IMissionProvider missionProvider)
	{
		if (this.IsNpc)
		{
			Debug.LogError(base.name + " is a NPC, cannot proceed", this);
			return;
		}
		using (MissionAcceptStatesList missionAcceptStatesList = Facepunch.Pool.Get<MissionAcceptStatesList>())
		{
			missionAcceptStatesList.missionAcceptStates = Facepunch.Pool.Get<List<MissionAcceptState>>();
			BufferList<global::BaseMission> allMissions = missionProvider.GetAllMissions();
			int count = allMissions.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					global::BaseMission baseMission = allMissions[i];
					MissionAcceptState missionAcceptState = Facepunch.Pool.Get<MissionAcceptState>();
					missionAcceptState.providerNetId = missionProvider.ProviderID();
					missionAcceptState.missionID = baseMission.id;
					missionAcceptState.canAccept = this.Server_CanAcceptMission(missionProvider, baseMission);
					missionAcceptStatesList.missionAcceptStates.Add(missionAcceptState);
				}
				base.ClientRPC(global::RpcTarget.Player("Client_ReceiveMissionStatesForProvider", this), missionAcceptStatesList);
			}
		}
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x0007A114 File Offset: 0x00078314
	public void Server_SendMissionFailed(uint missionID, global::BaseMission.MissionFailReason reason)
	{
		if (this.IsNpc)
		{
			Debug.LogError(base.name + " is a NPC, cannot proceed", this);
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("Client_ReceiveMissionFailed", this), missionID, (int)reason);
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x0007A148 File Offset: 0x00078348
	public void SetActiveMissionIndex(int index)
	{
		this._activeMissionIndex = index;
		if (this.IsInTutorial && this.GetCurrentTutorialIsland() != null)
		{
			this.GetCurrentTutorialIsland().OnPlayerStartedMission(this);
		}
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x0007A174 File Offset: 0x00078374
	public int GetActiveMissionIndex()
	{
		return this._activeMissionIndex;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x0007A17C File Offset: 0x0007837C
	public bool HasActiveMission()
	{
		bool flag = this.GetActiveMissionIndex() != -1;
		bool flag2 = false;
		global::BaseMission.MissionInstance missionInstance = null;
		for (int i = 0; i < this.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance2 = this.acceptedMissions[i];
			if (missionInstance2.IsActive())
			{
				missionInstance = missionInstance2;
				flag2 = true;
				break;
			}
		}
		if (flag != flag2)
		{
			string arg = (missionInstance == null) ? "null" : string.Format("ID: {0}, mission: {1}, status: {2}", missionInstance.missionID.ToString(), missionInstance.GetMission().name, missionInstance.status);
			Debug.LogWarning(string.Format("Discrepancy between active mission index {0} and active mission instance {1}", this.GetActiveMissionIndex(), arg));
		}
		return flag || flag2;
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x0007A228 File Offset: 0x00078428
	public global::BaseMission.MissionInstance GetActiveMissionInstance()
	{
		int activeMissionIndex = this.GetActiveMissionIndex();
		if (activeMissionIndex >= 0 && activeMissionIndex < this.acceptedMissions.Count)
		{
			return this.acceptedMissions[activeMissionIndex];
		}
		return null;
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x0007A25C File Offset: 0x0007845C
	public bool TryGetActiveMissionInstance(out global::BaseMission.MissionInstance instance)
	{
		instance = this.GetActiveMissionInstance();
		return instance != null;
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x0007A26C File Offset: 0x0007846C
	private void LoadMissions(Missions loadedMissions)
	{
		if (this.acceptedMissions.Count > 0)
		{
			for (int i = this.acceptedMissions.Count - 1; i >= 0; i--)
			{
				global::BaseMission.MissionInstance missionInstance = this.acceptedMissions[i];
				if (missionInstance != null)
				{
					Facepunch.Pool.Free<global::BaseMission.MissionInstance>(ref missionInstance);
				}
			}
		}
		this.acceptedMissions.Clear();
		bool flag = true;
		if (loadedMissions != null && loadedMissions.missions != null && loadedMissions.missions.Count > 0)
		{
			for (int j = 0; j < loadedMissions.missions.Count; j++)
			{
				MissionInstance missionInstance2 = loadedMissions.missions[j];
				global::BaseMission baseMission;
				if (!global::MissionManifest.TryGetFromID(missionInstance2.missionID, out baseMission))
				{
					flag = false;
				}
				else
				{
					global::BaseMission.MissionInstance missionInstance3 = Facepunch.Pool.Get<global::BaseMission.MissionInstance>();
					missionInstance3.missionID = missionInstance2.missionID;
					missionInstance3.status = (global::BaseMission.MissionStatus)missionInstance2.missionStatus;
					MissionInstanceData instanceData = missionInstance2.instanceData;
					if (instanceData != null)
					{
						missionInstance3.providerID = instanceData.providerID;
						missionInstance3.startTimeUtcSeconds = instanceData.startTimeUtcSeconds;
						missionInstance3.endTimeUtcSeconds = instanceData.endTimeUtcSeconds;
						missionInstance3.hasDispensedRewards = instanceData.hasDispensedRewards;
						if (base.isServer && instanceData.missionPoints != null)
						{
							for (int k = 0; k < instanceData.missionPoints.Count; k++)
							{
								ProtoBuf.MissionPoint missionPoint = instanceData.missionPoints[k];
								string identifier = missionPoint.identifier;
								Vector3 location = missionPoint.location;
								missionInstance3.missionPoints.Add(identifier, location);
								global::BaseMission.PositionGenerator positionGenerator;
								if (missionInstance3.IsActive() && baseMission.TryGetPositionGenerator(identifier, out positionGenerator) && positionGenerator.positionsAreExclusive)
								{
									global::BaseMission.AddPositionBlocker(missionInstance3, location);
								}
							}
						}
						int count = instanceData.objectiveStatuses.Count;
						int num = baseMission.objectives.Length;
						if (base.isServer && count != num)
						{
							Debug.LogError(string.Format("Loaded mission instance data for mission {0} contains data for {1} objectives but mission has {2} objectives. Loaded mission points: {3}", new object[]
							{
								baseMission.name,
								count,
								num,
								this.GenerateMissionPointsDataDebug(instanceData)
							}), baseMission);
						}
						for (int l = 0; l < count; l++)
						{
							ObjectiveStatus objectiveStatus = instanceData.objectiveStatuses[l];
							global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus2 = Facepunch.Pool.Get<global::BaseMission.MissionInstance.ObjectiveStatus>();
							objectiveStatus2.started = objectiveStatus.started;
							objectiveStatus2.softCompleted = objectiveStatus.softCompleted;
							objectiveStatus2.blockReset = objectiveStatus.blockReset;
							objectiveStatus2.completed = objectiveStatus.completed;
							objectiveStatus2.failed = objectiveStatus.failed;
							objectiveStatus2.progressTarget = objectiveStatus.progressTarget;
							objectiveStatus2.progressCurrent = objectiveStatus.progressCurrent;
							objectiveStatus2.worldLocation = objectiveStatus.worldLocation;
							missionInstance3.objectiveStatuses.Add(objectiveStatus2);
						}
						if (base.isServer)
						{
							if (instanceData.missionEntities != null)
							{
								missionInstance3.spawnedMissionEntities.Clear();
								global::BaseMission mission = missionInstance3.GetMission();
								for (int m = 0; m < instanceData.missionEntities.Count; m++)
								{
									ProtoBuf.MissionEntity missionEntity = instanceData.missionEntities[m];
									global::MissionEntity missionEntity2 = null;
									global::BaseEntity baseEntity;
									if (global::BaseNetworkable.serverEntities.TryGetEntity(missionEntity.entityID, out baseEntity))
									{
										global::MissionEntity missionEntity3;
										missionEntity2 = (baseEntity.gameObject.TryGetComponent<global::MissionEntity>(out missionEntity3) ? missionEntity3 : baseEntity.gameObject.AddComponent<global::MissionEntity>());
										global::BaseMission.MissionEntityEntry missionEntityEntry;
										if (!(mission != null))
										{
											missionEntityEntry = null;
										}
										else
										{
											missionEntityEntry = mission.spawnMissionEntityDefinitions.FindWith((global::BaseMission.MissionEntityEntry ed) => ed.identifier, missionEntity.identifier, null);
										}
										global::BaseMission.MissionEntityEntry missionEntityEntry2 = missionEntityEntry;
										missionEntity2.Setup(this, missionInstance3, missionEntity.identifier, missionEntityEntry2 == null || missionEntityEntry2.cleanupOnMissionSuccess, missionEntityEntry2 == null || missionEntityEntry2.cleanupOnMissionFailed);
									}
									missionInstance3.spawnedMissionEntities.Add(missionEntity.identifier, missionEntity2);
								}
							}
							if (instanceData.persistentMissionEntities != null)
							{
								missionInstance3.persistentMissionEntities.Clear();
								foreach (PersistentMissionEntityData persistentMissionEntityData in instanceData.persistentMissionEntities)
								{
									global::BaseEntity val;
									if (global::BaseNetworkable.serverEntities.TryGetEntity(persistentMissionEntityData.entityID, out val))
									{
										missionInstance3.persistentMissionEntities.TryAdd(val);
									}
									else
									{
										Debug.LogError("Failed to find a server entity with network ID " + persistentMissionEntityData.entityID.ToString());
									}
								}
							}
						}
					}
					this.acceptedMissions.Add(missionInstance3);
				}
			}
		}
		else
		{
			flag = false;
		}
		this.SetActiveMissionIndex(flag ? loadedMissions.activeMission : -1);
		global::BaseMission.MissionInstance missionInstance4;
		if (base.isServer && this.TryGetActiveMissionInstance(out missionInstance4))
		{
			missionInstance4.PostServerLoad(this);
		}
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x0007A724 File Offset: 0x00078924
	public bool HasSpaceForMissionRewards(global::BaseMission.MissionInstance missionInstance, bool showToastOnFailure = false)
	{
		int requiredSlots;
		if (!missionInstance.TryGetTotalRequiredRewardItemSlots(out requiredSlots))
		{
			if (showToastOnFailure)
			{
				this.ShowToast(global::GameTip.Styles.Red_Normal, global::BasePlayer.FailedToCheckRewardsSpace, false, Array.Empty<string>());
			}
			return false;
		}
		if (!this.inventory.HasEmptySlots(requiredSlots))
		{
			if (showToastOnFailure)
			{
				this.ShowToast(global::GameTip.Styles.Red_Normal, global::BasePlayer.NoSpaceInInventoryPhrase, false, Array.Empty<string>());
			}
			return false;
		}
		return true;
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x0007A778 File Offset: 0x00078978
	private string GenerateMissionPointsDataDebug(MissionInstanceData missionInstanceData)
	{
		string text = string.Empty;
		if (missionInstanceData.missionPoints != null)
		{
			for (int i = 0; i < missionInstanceData.missionPoints.Count; i++)
			{
				text = string.Concat(new string[]
				{
					text,
					"\n",
					missionInstanceData.missionPoints[i].identifier,
					": ",
					missionInstanceData.missionPoints[i].location.ToString()
				});
			}
		}
		return text;
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x0600156C RID: 5484 RVA: 0x0007A800 File Offset: 0x00078A00
	// (set) Token: 0x0600156D RID: 5485 RVA: 0x0007A808 File Offset: 0x00078A08
	public ModelState modelStateTick { get; private set; }

	// Token: 0x0600156E RID: 5486 RVA: 0x0007A814 File Offset: 0x00078A14
	private void UpdateModelState()
	{
		if (this.IsDead())
		{
			return;
		}
		if (this.IsSpectating())
		{
			return;
		}
		this.wantsSendModelState = true;
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x0007A830 File Offset: 0x00078A30
	public void SendModelState(bool force = false)
	{
		if (!force)
		{
			if (!this.wantsSendModelState)
			{
				return;
			}
			if (this.nextModelStateUpdate > UnityEngine.Time.time)
			{
				return;
			}
		}
		this.wantsSendModelState = false;
		this.nextModelStateUpdate = UnityEngine.Time.time + 0.1f;
		if (this.IsDead())
		{
			return;
		}
		if (this.IsSpectating())
		{
			return;
		}
		if (this.isInvisible)
		{
			return;
		}
		this.modelState.sleeping = this.IsSleeping();
		this.modelState.mounted = this.isMounted;
		this.modelState.ragdolling = this.IsRagdolling();
		this.modelState.relaxed = this.IsRelaxed();
		this.modelState.onPhone = (this.HasActiveTelephone && !this.activeTelephone.IsMobile);
		this.modelState.crawling = this.IsCrawling();
		if (base.limitNetworking || Interface.CallHook("OnSendModelState", this) != null)
		{
			return;
		}
		this.modelState.loading = this.IsLoadingAfterTransfer();
		base.ClientRPC(global::RpcTarget.NetworkGroup("OnModelState"), this.modelState);
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06001570 RID: 5488 RVA: 0x0007A944 File Offset: 0x00078B44
	public bool isMounted
	{
		get
		{
			return this.mounted.IsValid(base.isServer);
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06001571 RID: 5489 RVA: 0x0007A958 File Offset: 0x00078B58
	public bool isMountingHidingWeapon
	{
		get
		{
			return this.isMounted && !this.GetMounted().CanHoldItems();
		}
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x0007A974 File Offset: 0x00078B74
	public global::BaseMountable GetMounted()
	{
		return this.mounted.Get(base.isServer) as global::BaseMountable;
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x0007A98C File Offset: 0x00078B8C
	public global::BaseVehicle GetMountedVehicle()
	{
		global::BaseMountable baseMountable = this.GetMounted();
		if (!baseMountable.IsValid())
		{
			return null;
		}
		return baseMountable.VehicleParent();
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x0007A9B0 File Offset: 0x00078BB0
	public void MarkSwapSeat()
	{
		this.nextSeatSwapTime = UnityEngine.Time.time + 0.75f;
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x0007A9C4 File Offset: 0x00078BC4
	public bool SwapSeatCooldown()
	{
		return UnityEngine.Time.time < this.nextSeatSwapTime;
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x0007A9D4 File Offset: 0x00078BD4
	public bool CanMountMountablesNow()
	{
		return !this.IsDead() && !this.IsWounded();
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x0007A9EC File Offset: 0x00078BEC
	public void SetMounted(global::BaseMountable mount)
	{
		this.mounted.Set(mount);
		this.RefreshColliderSize(true);
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x0007AA04 File Offset: 0x00078C04
	public void EnsureDismounted()
	{
		if (this.isMounted)
		{
			this.GetMounted().DismountPlayer(this, false);
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x0007AA1C File Offset: 0x00078C1C
	public virtual void DismountObject()
	{
		this.mounted.Set(null);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.PauseSpeedHackDetection(5f);
		this.RefreshColliderSize(true);
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x0007AA44 File Offset: 0x00078C44
	public void HandleMountedOnLoad()
	{
		if (this.mounted.IsValid(base.isServer))
		{
			global::BaseMountable baseMountable = this.mounted.Get(base.isServer) as global::BaseMountable;
			if (baseMountable != null)
			{
				baseMountable.MountPlayer(this);
				if (!this.AllowSleeperMounting(baseMountable))
				{
					baseMountable.DismountPlayer(this, false);
					return;
				}
			}
			else
			{
				this.mounted.Set(null);
			}
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x0007AAAC File Offset: 0x00078CAC
	public bool AllowSleeperMounting(global::BaseMountable mountable)
	{
		return mountable.allowSleeperMounting || this.IsLoadingAfterTransfer() || base.IsTransferProtected();
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x0007AAC8 File Offset: 0x00078CC8
	public PlayerSecondaryData SaveSecondaryData()
	{
		PlayerSecondaryData playerSecondaryData = Facepunch.Pool.Get<PlayerSecondaryData>();
		playerSecondaryData.userId = this.userID;
		PlayerState playerState = this.State.Copy();
		if (playerState.pointsOfInterest != null)
		{
			Facepunch.Pool.Free<MapNote>(ref playerState.pointsOfInterest, true);
		}
		if (playerState.pings != null)
		{
			Facepunch.Pool.Free<MapNote>(ref playerState.pings, true);
		}
		MapNote deathMarker = playerState.deathMarker;
		if (deathMarker != null)
		{
			deathMarker.Dispose();
		}
		playerState.deathMarker = null;
		Missions missions = playerState.missions;
		if (missions != null)
		{
			missions.Dispose();
		}
		playerState.missions = null;
		playerState.numberOfTimesReported = 0;
		playerSecondaryData.playerState = playerState;
		if (this.currentTeam != 0UL)
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindTeam(this.currentTeam);
			if (playerTeam != null)
			{
				playerSecondaryData.teamId = playerTeam.teamID;
				playerSecondaryData.isTeamLeader = (playerTeam.teamLeader == this.userID);
			}
		}
		playerSecondaryData.relationships = Facepunch.Pool.Get<List<PlayerSecondaryData.RelationshipData>>();
		foreach (global::RelationshipManager.PlayerRelationshipInfo playerRelationshipInfo in global::RelationshipManager.ServerInstance.GetRelationships(this.userID).relations.Values)
		{
			PlayerSecondaryData.RelationshipData relationshipData = Facepunch.Pool.Get<PlayerSecondaryData.RelationshipData>();
			relationshipData.info = playerRelationshipInfo.ToProto();
			relationshipData.mugshotData = this.<SaveSecondaryData>g__GetPoolableMugshotData|299_0(playerRelationshipInfo);
			playerSecondaryData.relationships.Add(relationshipData);
		}
		return playerSecondaryData;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0007AC38 File Offset: 0x00078E38
	public void LoadSecondaryData(PlayerSecondaryData data)
	{
		if (data == null)
		{
			return;
		}
		if (data.userId != this.userID)
		{
			Debug.LogError(string.Format("Attempted to load secondary data with an incorrect userID! Expected {0} but player has {1}, not loading it.", data.userId, this.userID.Get()));
			return;
		}
		if (data.playerState != null)
		{
			this.State.unHostileTimestamp = data.playerState.unHostileTimestamp;
			this.DirtyPlayerState();
		}
		if (data.relationships != null)
		{
			global::RelationshipManager.PlayerRelationships relationships = global::RelationshipManager.ServerInstance.GetRelationships(this.userID);
			relationships.ClearRelations();
			foreach (PlayerSecondaryData.RelationshipData relationshipData in data.relationships)
			{
				if (relationshipData.mugshotData.Count > 0)
				{
					try
					{
						byte[] array = new byte[relationshipData.mugshotData.Count];
						relationshipData.mugshotData.AsSpan<byte>().CopyTo(array);
						uint steamIdHash = global::RelationshipManager.GetSteamIdHash(this.userID, relationshipData.info.playerID);
						uint num = global::FileStorage.server.Store(array, global::FileStorage.Type.jpg, global::RelationshipManager.ServerInstance.net.ID, steamIdHash);
						if (num != relationshipData.info.mugshotCrc)
						{
							Debug.LogWarning(string.Format("Mugshot data for {0}->{1} had a CRC mismatch, updating it", this.userID.Get(), relationshipData.info.playerID));
							relationshipData.info.mugshotCrc = num;
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
				relationships.relations.Add(relationshipData.info.playerID, global::RelationshipManager.PlayerRelationshipInfo.FromProto(relationshipData.info));
			}
			global::RelationshipManager.ServerInstance.MarkRelationshipsDirtyFor(this);
		}
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x0007AE34 File Offset: 0x00079034
	public override void DisableTransferProtection()
	{
		global::BaseVehicle vehicleParent = this.GetVehicleParent();
		if (vehicleParent != null && vehicleParent.IsTransferProtected())
		{
			vehicleParent.DisableTransferProtection();
		}
		global::BaseMountable baseMountable = this.GetMounted();
		if (baseMountable != null && baseMountable.IsTransferProtected())
		{
			baseMountable.DisableTransferProtection();
		}
		base.DisableTransferProtection();
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x0007AE84 File Offset: 0x00079084
	public void KickAfterServerTransfer()
	{
		if (this.IsConnected)
		{
			this.Kick("Redirecting to another zone...", true);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x0007AEA4 File Offset: 0x000790A4
	public void Server_SendPaintballColorUpdate(int newColor)
	{
		base.ClientRPC(global::RpcTarget.Player("Client_ReceivePaintballColorUpdate", this), this.server_paintballColor);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x0007AEC4 File Offset: 0x000790C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void RequestParachuteDeploy(global::BaseEntity.RPCMessage msg)
	{
		this.RequestParachuteDeploy();
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x0007AECC File Offset: 0x000790CC
	public void RequestParachuteDeploy()
	{
		if (this.isMounted || !this.CheckParachuteClearance())
		{
			return;
		}
		global::Item slot = this.inventory.containerWear.GetSlot(7);
		global::ItemModParachute itemModParachute;
		if (slot != null && slot.conditionNormalized > 0f && !slot.isBroken && slot.info.TryGetComponent<global::ItemModParachute>(out itemModParachute))
		{
			global::Parachute parachute = global::GameManager.server.CreateEntity(itemModParachute.ParachuteVehiclePrefab.resourcePath, base.transform.position, this.eyes.rotation, true) as global::Parachute;
			if (parachute != null)
			{
				parachute.skinID = slot.skin;
				parachute.Spawn();
				parachute.SetHealth(parachute.MaxHealth() * slot.conditionNormalized);
				parachute.AttemptMount(this, true);
				if (this.isMounted)
				{
					slot.Remove(0f);
					global::ItemManager.DoRemoves(false);
					base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					return;
				}
				parachute.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x0007AFC0 File Offset: 0x000791C0
	public bool CheckParachuteClearance()
	{
		Vector3 position = base.transform.position;
		RaycastHit raycastHit;
		return !global::WaterLevel.Test(position - Vector3.up * 5f, false, true, this) && !global::GamePhysics.Trace(new Ray(position, -Vector3.up), 1f, out raycastHit, 6f, 1218543873, QueryTriggerInteraction.UseGlobal, null) && !global::GamePhysics.CheckSphere(position + Vector3.up * 3.5f, 2f, 1218543873, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x0007B04C File Offset: 0x0007924C
	public bool HasValidParachuteEquipped()
	{
		if (this.inventory == null || this.inventory.containerWear == null)
		{
			return false;
		}
		global::Item slot = this.inventory.containerWear.GetSlot(7);
		global::ItemModParachute itemModParachute;
		return slot != null && slot.conditionNormalized > 0f && !slot.isBroken && slot.info.TryGetComponent<global::ItemModParachute>(out itemModParachute);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x0007B0B4 File Offset: 0x000792B4
	public void ClearClientPetLink()
	{
		base.ClientRPC(global::RpcTarget.Player("CLIENT_SetPetPrefabID", this), 0U, 0UL);
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x0007B0CC File Offset: 0x000792CC
	public void SendClientPetLink()
	{
		global::BasePet basePet;
		if (this.PetEntity == null && global::BasePet.ActivePetByOwnerID.TryGetValue(this.userID, out basePet) && basePet.Brain != null)
		{
			basePet.Brain.SetOwningPlayer(this);
		}
		base.ClientRPC(global::RpcTarget.Player("CLIENT_SetPetPrefabID", this), (this.PetEntity != null) ? this.PetEntity.prefabID : 0U, (this.PetEntity != null) ? this.PetEntity.net.ID : default(NetworkableId));
		if (this.PetEntity != null)
		{
			this.SendClientPetStateIndex();
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x0007B184 File Offset: 0x00079384
	public void SendClientPetStateIndex()
	{
		global::BasePet basePet = this.PetEntity as global::BasePet;
		if (basePet == null)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("CLIENT_SetPetPetLoadedStateIndex", this), basePet.Brain.LoadedDesignIndex());
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0007B1C4 File Offset: 0x000793C4
	[global::BaseEntity.RPC_Server]
	private void IssuePetCommand(global::BaseEntity.RPCMessage msg)
	{
		this.ParsePetCommand(msg, false);
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0007B1D0 File Offset: 0x000793D0
	[global::BaseEntity.RPC_Server]
	private void IssuePetCommandRaycast(global::BaseEntity.RPCMessage msg)
	{
		this.ParsePetCommand(msg, true);
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x0007B1DC File Offset: 0x000793DC
	private void ParsePetCommand(global::BaseEntity.RPCMessage msg, bool raycast)
	{
		if (UnityEngine.Time.time - this.lastPetCommandIssuedTime <= 1f)
		{
			return;
		}
		this.lastPetCommandIssuedTime = UnityEngine.Time.time;
		if (msg.player == null)
		{
			return;
		}
		if (this.Pet == null)
		{
			return;
		}
		if (!this.Pet.IsOwnedBy(msg.player))
		{
			return;
		}
		int cmd = msg.read.Int32();
		int param = msg.read.Int32();
		if (raycast)
		{
			Ray value = msg.read.Ray();
			this.Pet.IssuePetCommand((global::PetCommandType)cmd, param, new Ray?(value));
			return;
		}
		this.Pet.IssuePetCommand((global::PetCommandType)cmd, param, null);
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x0007B288 File Offset: 0x00079488
	public bool CanPing(bool disregardHeldEntity = false)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(base.isServer);
		if (activeGameMode != null && !activeGameMode.allowPings)
		{
			return false;
		}
		bool flag;
		if (!disregardHeldEntity && !(this.GetHeldEntity() is global::Binocular))
		{
			if (this.isMounted)
			{
				global::ComputerStation computerStation = this.GetMounted() as global::ComputerStation;
				if (computerStation != null && computerStation.AllowPings())
				{
					goto IL_68;
				}
			}
			global::BaseProjectile baseProjectile = this.GetHeldEntity() as global::BaseProjectile;
			flag = (baseProjectile != null && baseProjectile.AllowsPingUsage());
			goto IL_69;
		}
		IL_68:
		flag = true;
		IL_69:
		return flag && this.IsAlive() && !this.IsWounded() && !this.IsSpectating();
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x0007B31C File Offset: 0x0007951C
	public static global::BasePlayer.PingStyle GetPingStyle(global::BasePlayer.PingType t)
	{
		global::BasePlayer.PingStyle result = default(global::BasePlayer.PingStyle);
		switch (t)
		{
		case global::BasePlayer.PingType.Hostile:
			result = global::BasePlayer.HostileMarker;
			break;
		case global::BasePlayer.PingType.GoTo:
			result = global::BasePlayer.GoToMarker;
			break;
		case global::BasePlayer.PingType.Dollar:
			result = global::BasePlayer.DollarMarker;
			break;
		case global::BasePlayer.PingType.Loot:
			result = global::BasePlayer.LootMarker;
			break;
		case global::BasePlayer.PingType.Node:
			result = global::BasePlayer.NodeMarker;
			break;
		case global::BasePlayer.PingType.Gun:
			result = global::BasePlayer.GunMarker;
			break;
		case global::BasePlayer.PingType.Build:
			result = global::BasePlayer.BuildMarker;
			break;
		}
		return result;
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x0007B38C File Offset: 0x0007958C
	private void ApplyPingStyle(MapNote note, global::BasePlayer.PingType type)
	{
		global::BasePlayer.PingStyle pingStyle = global::BasePlayer.GetPingStyle(type);
		note.colourIndex = pingStyle.ColourIndex;
		note.icon = pingStyle.IconIndex;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0007B3B8 File Offset: 0x000795B8
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(int),
		typeof(bool)
	})]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	private void Server_AddPing(global::BaseEntity.RPCMessage msg)
	{
		if (this.State.pings == null)
		{
			this.State.pings = new List<MapNote>();
		}
		if (ConVar.Server.maximumPings == 0 || !this.CanPing(false))
		{
			return;
		}
		Vector3 vector = msg.read.Vector3();
		global::BasePlayer.PingType pingType = (global::BasePlayer.PingType)Mathf.Clamp(msg.read.Int32(), 0, 6);
		bool wasViaWheel = msg.read.Bit();
		global::BasePlayer.PingStyle pingStyle = global::BasePlayer.GetPingStyle(pingType);
		foreach (MapNote mapNote in this.State.pings)
		{
			if (mapNote.icon == pingStyle.IconIndex && (mapNote.worldPosition - vector).sqrMagnitude < 0.75f)
			{
				return;
			}
		}
		if (this.State.pings.Count >= ConVar.Server.maximumPings)
		{
			this.State.pings.RemoveAt(0);
		}
		MapNote mapNote2 = Facepunch.Pool.Get<MapNote>();
		mapNote2.worldPosition = vector;
		mapNote2.isPing = true;
		mapNote2.timeRemaining = (mapNote2.totalDuration = ConVar.Server.pingDuration);
		this.ApplyPingStyle(mapNote2, pingType);
		this.State.pings.Add(mapNote2);
		this.DirtyPlayerState();
		this.SendPingsToClient();
		this.TeamUpdate(true);
		Facepunch.Rust.Analytics.Azure.OnPlayerPinged(this, pingType, wasViaWheel);
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0007B52C File Offset: 0x0007972C
	public void AddPingAtLocation(global::BasePlayer.PingType type, Vector3 location, float time, NetworkableId associatedId)
	{
		if (this.State.pings != null)
		{
			global::BasePlayer.PingStyle pingStyle = global::BasePlayer.GetPingStyle(type);
			foreach (MapNote mapNote in this.State.pings)
			{
				if (mapNote.icon == pingStyle.IconIndex && Vector3.Distance(location, mapNote.worldPosition) < 0.25f)
				{
					return;
				}
			}
		}
		if (this.State.pings == null)
		{
			this.State.pings = new List<MapNote>();
		}
		MapNote mapNote2 = Facepunch.Pool.Get<MapNote>();
		mapNote2.worldPosition = location;
		mapNote2.isPing = true;
		MapNote mapNote3 = mapNote2;
		mapNote2.totalDuration = time;
		mapNote3.timeRemaining = time;
		mapNote2.associatedId = associatedId;
		this.ApplyPingStyle(mapNote2, type);
		this.State.pings.Add(mapNote2);
		this.DirtyPlayerState();
		this.SendPingsToClient();
		this.TeamUpdate(false);
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0007B630 File Offset: 0x00079830
	public void RemovePingAtLocation(global::BasePlayer.PingType type, Vector3 location, float tolerance, NetworkableId associatedId)
	{
		if (this.State.pings != null)
		{
			global::BasePlayer.PingStyle pingStyle = global::BasePlayer.GetPingStyle(type);
			for (int i = 0; i < this.State.pings.Count; i++)
			{
				MapNote mapNote = this.State.pings[i];
				if (mapNote.icon == pingStyle.IconIndex && Vector3.Distance(location, mapNote.worldPosition) < tolerance)
				{
					this.State.pings.RemoveAt(i);
					this.DirtyPlayerState();
					this.SendPingsToClient();
					this.TeamUpdate(false);
				}
			}
		}
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0007B6C0 File Offset: 0x000798C0
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void Server_RemovePing(global::BaseEntity.RPCMessage msg)
	{
		if (this.State.pings == null)
		{
			this.State.pings = new List<MapNote>();
		}
		int num = msg.read.Int32();
		if (num >= 0 && num < this.State.pings.Count)
		{
			this.State.pings.RemoveAt(num);
			this.DirtyPlayerState();
			this.SendPingsToClient();
			this.TeamUpdate(true);
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x0007B734 File Offset: 0x00079934
	public void SendPingsToClient()
	{
		using (MapNoteList mapNoteList = Facepunch.Pool.Get<MapNoteList>())
		{
			mapNoteList.notes = Facepunch.Pool.Get<List<MapNote>>();
			mapNoteList.notes.AddRange(this.State.pings);
			Interface.CallHook("OnPlayerPingsSend", this, mapNoteList);
			base.ClientRPC(global::RpcTarget.Player("Client_ReceivePings", this), mapNoteList);
			mapNoteList.notes.Clear();
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06001593 RID: 5523 RVA: 0x0007B7B0 File Offset: 0x000799B0
	private int TotalPingCount
	{
		get
		{
			if (this.State.pings == null)
			{
				return 0;
			}
			return this.State.pings.Count;
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x0007B7D4 File Offset: 0x000799D4
	public void TickPings()
	{
		if (this.lastTick < 0.5f)
		{
			return;
		}
		TimeSince ts = this.lastTick;
		this.lastTick = 0f;
		this.UpdateResourcePings();
		if (this.State.pings == null)
		{
			return;
		}
		List<MapNote> list = Facepunch.Pool.Get<List<MapNote>>();
		foreach (MapNote mapNote in this.State.pings)
		{
			mapNote.timeRemaining -= ts;
			if (mapNote.timeRemaining <= 0f)
			{
				list.Add(mapNote);
			}
		}
		int count = list.Count;
		foreach (MapNote item in list)
		{
			if (this.State.pings.Contains(item))
			{
				this.State.pings.Remove(item);
			}
		}
		Facepunch.Pool.Free<MapNote>(ref list, false);
		if (count > 0)
		{
			this.DirtyPlayerState();
			this.SendPingsToClient();
			this.TeamUpdate(true);
		}
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x0007B918 File Offset: 0x00079B18
	public void RegisterPingedEntity(global::BaseEntity entity, global::BasePlayer.PingType type)
	{
		if (!this.pingedEntities.Contains(new ValueTuple<NetworkableId, global::BasePlayer.PingType>(entity.net.ID, type)))
		{
			this.pingedEntities.Add(new ValueTuple<NetworkableId, global::BasePlayer.PingType>(entity.net.ID, type));
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x0007B954 File Offset: 0x00079B54
	public void DeregisterPingedEntitiesOfType(global::BasePlayer.PingType type)
	{
		List<ValueTuple<NetworkableId, global::BasePlayer.PingType>> list = Facepunch.Pool.Get<List<ValueTuple<NetworkableId, global::BasePlayer.PingType>>>();
		foreach (ValueTuple<NetworkableId, global::BasePlayer.PingType> valueTuple in this.pingedEntities)
		{
			if (valueTuple.Item2 == type)
			{
				list.Add(valueTuple);
			}
		}
		foreach (ValueTuple<NetworkableId, global::BasePlayer.PingType> item in list)
		{
			this.pingedEntities.Remove(item);
		}
		Facepunch.Pool.FreeUnmanaged<ValueTuple<NetworkableId, global::BasePlayer.PingType>>(ref list);
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x0007BA04 File Offset: 0x00079C04
	public void DeregisterPingedEntity(NetworkableId id, global::BasePlayer.PingType type)
	{
		if (this.pingedEntities.Contains(new ValueTuple<NetworkableId, global::BasePlayer.PingType>(id, type)))
		{
			this.pingedEntities.Remove(new ValueTuple<NetworkableId, global::BasePlayer.PingType>(id, type));
			for (int i = 0; i < this.State.pings.Count; i++)
			{
				if (this.State.pings[i].associatedId == id)
				{
					this.State.pings.RemoveAt(i);
					break;
				}
			}
			this.DirtyPlayerState();
			this.SendPingsToClient();
		}
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0007BA90 File Offset: 0x00079C90
	public void EnableResourcePings(global::ItemDefinition forItem, global::BasePlayer.PingType pingType)
	{
		if (!this.tutorialDesiredResource.Contains(new ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>(forItem, pingType)))
		{
			this.tutorialDesiredResource.Add(new ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>(forItem, pingType));
		}
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x0007BAB8 File Offset: 0x00079CB8
	private void UpdateResourcePings()
	{
		if (this.State == null)
		{
			return;
		}
		if (this.lastResourcePingUpdate < 3f)
		{
			return;
		}
		if (!this.IsInTutorial)
		{
			return;
		}
		this.lastResourcePingUpdate = 0f;
		if (this.State.pings == null)
		{
			this.State.pings = new List<MapNote>();
		}
		using (Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			using (PooledList<ValueTuple<global::BaseEntity, global::BasePlayer.PingType>> pooledList2 = Facepunch.Pool.Get<PooledList<ValueTuple<global::BaseEntity, global::BasePlayer.PingType>>>())
			{
				using (PooledList<global::BaseEntity> pooledList3 = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
				{
					foreach (ValueTuple<global::ItemDefinition, global::BasePlayer.PingType> valueTuple in this.tutorialDesiredResource)
					{
						pooledList3.Clear();
						foreach (Networkable networkable in this.net.group.networkables)
						{
							global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(networkable.ID) as global::BaseEntity;
							if (baseEntity != null && base.Distance(baseEntity) < 128f && baseEntity.isServer)
							{
								global::ResourceDispenser resourceDispenser;
								if (baseEntity.TryGetComponent<global::ResourceDispenser>(out resourceDispenser) && resourceDispenser.HasItemToDispense(valueTuple.Item1))
								{
									pooledList3.Add(baseEntity);
								}
								else
								{
									global::CollectibleEntity collectibleEntity = baseEntity as global::CollectibleEntity;
									if (collectibleEntity != null && collectibleEntity.HasItem(valueTuple.Item1))
									{
										pooledList3.Add(baseEntity);
									}
									else
									{
										global::StorageContainer storageContainer = baseEntity as global::StorageContainer;
										if (storageContainer != null && storageContainer.inventory != null && storageContainer.inventory.HasItem(valueTuple.Item1))
										{
											pooledList3.Add(baseEntity);
										}
									}
								}
							}
						}
						if (pooledList3.Count > 0)
						{
							float num = float.MaxValue;
							global::BaseEntity baseEntity2 = null;
							foreach (global::BaseEntity baseEntity3 in pooledList3)
							{
								float num2 = base.Distance(baseEntity3);
								if (num2 < num)
								{
									num = num2;
									baseEntity2 = baseEntity3;
								}
							}
							if (baseEntity2 != null)
							{
								pooledList2.Add(new ValueTuple<global::BaseEntity, global::BasePlayer.PingType>(baseEntity2, valueTuple.Item2));
							}
						}
					}
					using (PooledList<ValueTuple<NetworkableId, global::BasePlayer.PingType>> pooledList4 = Facepunch.Pool.Get<PooledList<ValueTuple<NetworkableId, global::BasePlayer.PingType>>>())
					{
						foreach (ValueTuple<NetworkableId, global::BasePlayer.PingType> valueTuple2 in this.pingedEntities)
						{
							global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(valueTuple2.Item1);
							if (baseNetworkable != null && !baseNetworkable.IsDestroyed)
							{
								pooledList2.Add(new ValueTuple<global::BaseEntity, global::BasePlayer.PingType>(baseNetworkable as global::BaseEntity, valueTuple2.Item2));
							}
							else
							{
								pooledList4.Add(valueTuple2);
							}
						}
						foreach (ValueTuple<NetworkableId, global::BasePlayer.PingType> item in pooledList4)
						{
							this.pingedEntities.Remove(item);
						}
						using (PooledList<MapNote> pooledList5 = Facepunch.Pool.Get<PooledList<MapNote>>())
						{
							foreach (MapNote mapNote in this.State.pings)
							{
								if (mapNote.associatedId.Value != 0UL)
								{
									bool flag = false;
									foreach (ValueTuple<global::BaseEntity, global::BasePlayer.PingType> valueTuple3 in pooledList2)
									{
										if (mapNote.associatedId == valueTuple3.Item1.net.ID)
										{
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										global::BaseNetworkable baseNetworkable2 = global::BaseNetworkable.serverEntities.Find(mapNote.associatedId);
										if (baseNetworkable2 != null)
										{
											global::IEntityPingSource entityPingSource = baseNetworkable2 as global::IEntityPingSource;
											if (entityPingSource != null && entityPingSource.IsPingValid(mapNote))
											{
												flag = true;
											}
										}
									}
									if (!flag)
									{
										pooledList5.Add(mapNote);
									}
								}
							}
							bool flag2 = pooledList5.Count > 0;
							foreach (MapNote item2 in pooledList5)
							{
								if (this.State.pings.Contains(item2))
								{
									this.State.pings.Remove(item2);
								}
							}
							foreach (ValueTuple<global::BaseEntity, global::BasePlayer.PingType> valueTuple4 in pooledList2)
							{
								if (!this.HasPingForEntity(valueTuple4.Item1))
								{
									global::BasePlayer.PingType item3 = valueTuple4.Item2;
									foreach (ValueTuple<NetworkableId, global::BasePlayer.PingType> valueTuple5 in this.pingedEntities)
									{
										if (valueTuple5.Item1 == valueTuple4.Item1.net.ID)
										{
											item3 = valueTuple5.Item2;
										}
									}
									this.State.pings.Add(this.CreatePingForEntity(valueTuple4.Item1, item3));
									flag2 = true;
								}
							}
							if (flag2)
							{
								this.DirtyPlayerState();
								this.SendPingsToClient();
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0007C160 File Offset: 0x0007A360
	private MapNote CreatePingForEntity(global::BaseEntity baseEntity, global::BasePlayer.PingType type)
	{
		MapNote mapNote = Facepunch.Pool.Get<MapNote>();
		mapNote.worldPosition = baseEntity.transform.position;
		mapNote.isPing = true;
		mapNote.timeRemaining = (mapNote.totalDuration = 30f);
		mapNote.associatedId = baseEntity.net.ID;
		this.ApplyPingStyle(mapNote, type);
		return mapNote;
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x0007C1BC File Offset: 0x0007A3BC
	private bool HasPingForEntity(global::BaseEntity ent)
	{
		return this.HasPingForEntity(ent.net.ID);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x0007C1D0 File Offset: 0x0007A3D0
	private bool HasPingForEntity(NetworkableId id)
	{
		using (List<MapNote>.Enumerator enumerator = this.State.pings.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.associatedId == id)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0007C234 File Offset: 0x0007A434
	public void DisableResourcePings(global::ItemDefinition forItem, global::BasePlayer.PingType type)
	{
		if (this.tutorialDesiredResource.Contains(new ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>(forItem, type)))
		{
			this.tutorialDesiredResource.Remove(new ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>(forItem, type));
		}
		if (this.tutorialDesiredResource.Count == 0)
		{
			this.UpdateResourcePings();
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0007C270 File Offset: 0x0007A470
	private void ClearAllPings()
	{
		if (this.State != null && this.State.pings != null)
		{
			this.State.pings.Clear();
		}
		this.tutorialDesiredResource.Clear();
		this.pingedEntities.Clear();
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x0600159F RID: 5535 RVA: 0x0007C2B0 File Offset: 0x0007A4B0
	public PlayerState State
	{
		get
		{
			if (this.userID == 0UL)
			{
				throw new InvalidOperationException("Cannot get player state without a SteamID");
			}
			return SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Get(this.userID);
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060015A0 RID: 5536 RVA: 0x0007C2E4 File Offset: 0x0007A4E4
	public string WipeId
	{
		get
		{
			if (this._wipeId == null)
			{
				this._wipeId = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(this.userID);
			}
			return this._wipeId;
		}
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x0007C314 File Offset: 0x0007A514
	public void DirtyPlayerState()
	{
		this._playerStateDirty = true;
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x0007C320 File Offset: 0x0007A520
	public void SavePlayerState()
	{
		if (this._playerStateDirty)
		{
			this._playerStateDirty = false;
			this.State.protocol = 281;
			this.State.seed = global::World.Seed;
			this.State.saveCreatedTime = Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime);
			SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Save(this.userID);
		}
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x0007C38C File Offset: 0x0007A58C
	public void ResetPlayerState()
	{
		SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Reset(this.userID);
		base.ClientRPC(global::RpcTarget.Player("SetHostileLength", this), 0f);
		this.SendMarkersToClient();
		this.WipeMissions(true);
		if (this.modifiers != null)
		{
			this.modifiers.RemoveAll();
		}
		this.DirtyPlayerState();
		this.SavePlayerState();
		global::AdventCalendar.playerRewardHistory.Remove(this.userID);
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0007C414 File Offset: 0x0007A614
	public bool IsSleeping()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Sleeping);
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x0007C420 File Offset: 0x0007A620
	public bool IsSpectating()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Spectating);
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x0007C42C File Offset: 0x0007A62C
	public bool IsRelaxed()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Relaxed);
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0007C43C File Offset: 0x0007A63C
	public bool IsServerFalling()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.ServerFall);
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x0007C44C File Offset: 0x0007A64C
	public bool IsLoadingAfterTransfer()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer);
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x0007C45C File Offset: 0x0007A65C
	public bool CanBuild()
	{
		return this.CanBuild(base.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0007C470 File Offset: 0x0007A670
	public bool CanBuild(bool cached, float cacheDuration = 1f)
	{
		if (this.IsBuildingBlockedByVehicle(cached, cacheDuration))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(cached, cacheDuration))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege(cached, cacheDuration);
		return buildingPrivilege == null || buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x0007C4B0 File Offset: 0x0007A6B0
	public bool CanBuild(Vector3 position, Quaternion rotation, Bounds bounds)
	{
		return this.CanBuild(position, rotation, bounds, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x0007C4C4 File Offset: 0x0007A6C4
	public bool CanBuild(Vector3 position, Quaternion rotation, Bounds bounds, bool cached)
	{
		OBB obb = new OBB(position, rotation, bounds);
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return buildingPrivilege == null || buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x0007C524 File Offset: 0x0007A724
	public bool CanBuild(OBB obb)
	{
		return this.CanBuild(obb, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0007C534 File Offset: 0x0007A734
	public bool CanBuild(OBB obb, bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return buildingPrivilege == null || buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x0007C584 File Offset: 0x0007A784
	public bool IsBuildingBlocked()
	{
		return this.IsBuildingBlocked(base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0007C594 File Offset: 0x0007A794
	public bool IsBuildingBlocked(bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege(cached, 1f);
		return !(buildingPrivilege == null) && !buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x0007C5E4 File Offset: 0x0007A7E4
	public bool IsBuildingBlocked(Vector3 position, Quaternion rotation, Bounds bounds)
	{
		return this.IsBuildingBlocked(position, rotation, bounds, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x0007C5F8 File Offset: 0x0007A7F8
	public bool IsBuildingBlocked(Vector3 position, Quaternion rotation, Bounds bounds, bool cached)
	{
		OBB obb = new OBB(position, rotation, bounds);
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && !buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x0007C658 File Offset: 0x0007A858
	public bool IsBuildingBlocked(OBB obb)
	{
		return this.IsBuildingBlocked(obb, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x0007C668 File Offset: 0x0007A868
	public bool IsBuildingBlocked(OBB obb, bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && !buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x0007C6BC File Offset: 0x0007A8BC
	public bool IsBuildingAuthed()
	{
		return this.IsBuildingAuthed(base.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x0007C6D0 File Offset: 0x0007A8D0
	public bool IsBuildingAuthed(bool cached, float cacheDuration = 1f)
	{
		if (this.IsBuildingBlockedByVehicle(cached, cacheDuration))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(cached, cacheDuration))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege(cached, cacheDuration);
		return !(buildingPrivilege == null) && buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x0007C710 File Offset: 0x0007A910
	public bool IsBuildingAuthed(Vector3 position, Quaternion rotation, Bounds bounds)
	{
		return this.IsBuildingAuthed(position, rotation, bounds, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x0007C724 File Offset: 0x0007A924
	public bool IsBuildingAuthed(Vector3 position, Quaternion rotation, Bounds bounds, bool cached)
	{
		OBB obb = new OBB(position, rotation, bounds);
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x0007C784 File Offset: 0x0007A984
	public bool IsBuildingAuthed(OBB obb)
	{
		return this.IsBuildingAuthed(obb, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x0007C794 File Offset: 0x0007A994
	public bool IsBuildingAuthed(OBB obb, bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return false;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return false;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && buildingPrivilege.CanBuild(this);
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x0007C7E4 File Offset: 0x0007A9E4
	public bool CanPlaceBuildingPrivilege()
	{
		return this.CanPlaceBuildingPrivilege(base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x0007C7F4 File Offset: 0x0007A9F4
	public bool CanPlaceBuildingPrivilege(bool cached)
	{
		return !this.IsBuildingBlockedByVehicle(cached, 1f) && !this.IsBuildingBlockedByEntity(cached, 1f) && this.GetBuildingPrivilege(cached, 1f) == null;
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x0007C828 File Offset: 0x0007AA28
	public bool CanPlaceBuildingPrivilege(Vector3 position, Quaternion rotation, Bounds bounds, global::BuildingPrivlidge exclude = null)
	{
		return this.CanPlaceBuildingPrivilege(position, rotation, bounds, base.PrivilegeCacheDefaultValue(), exclude);
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x0007C83C File Offset: 0x0007AA3C
	public bool CanPlaceBuildingPrivilege(Vector3 position, Quaternion rotation, Bounds bounds, bool cached, global::BuildingPrivlidge exclude = null)
	{
		OBB obb = new OBB(position, rotation, bounds);
		return !this.IsBuildingBlockedByVehicle(obb, cached, 1f) && !this.IsBuildingBlockedByEntity(obb, cached, 1f) && base.GetBuildingPrivilege(obb, cached, 1f, exclude) == null;
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x0007C890 File Offset: 0x0007AA90
	public bool CanPlaceBuildingPrivilege(OBB obb)
	{
		return this.CanPlaceBuildingPrivilege(obb, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x0007C8A0 File Offset: 0x0007AAA0
	public bool CanPlaceBuildingPrivilege(OBB obb, bool cached)
	{
		return !this.IsBuildingBlockedByVehicle(obb, cached, 1f) && !this.IsBuildingBlockedByEntity(obb, cached, 1f) && base.GetBuildingPrivilege(obb, cached, 1f, null) == null;
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x0007C8D8 File Offset: 0x0007AAD8
	public bool IsNearEnemyBase()
	{
		return this.IsNearEnemyBase(base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x0007C8E8 File Offset: 0x0007AAE8
	public bool IsNearEnemyBase(bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege(cached, 1f);
		return !(buildingPrivilege == null) && !buildingPrivilege.IsAuthed(this) && buildingPrivilege.AnyAuthed();
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x0007C940 File Offset: 0x0007AB40
	public bool IsNearEnemyBase(Vector3 position, Quaternion rotation, Bounds bounds)
	{
		return this.IsNearEnemyBase(position, rotation, bounds, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x0007C954 File Offset: 0x0007AB54
	public bool IsNearEnemyBase(Vector3 position, Quaternion rotation, Bounds bounds, bool cached)
	{
		OBB obb = new OBB(position, rotation, bounds);
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && !buildingPrivilege.IsAuthed(this) && buildingPrivilege.AnyAuthed();
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x0007C9BC File Offset: 0x0007ABBC
	public bool IsNearEnemyBase(OBB obb)
	{
		return this.IsNearEnemyBase(obb, base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x0007C9CC File Offset: 0x0007ABCC
	public bool IsNearEnemyBase(OBB obb, bool cached)
	{
		if (this.IsBuildingBlockedByVehicle(obb, cached, 1f))
		{
			return true;
		}
		if (this.IsBuildingBlockedByEntity(obb, cached, 1f))
		{
			return true;
		}
		global::BuildingPrivlidge buildingPrivilege = base.GetBuildingPrivilege(obb, cached, 1f, null);
		return !(buildingPrivilege == null) && !buildingPrivilege.IsAuthed(this) && buildingPrivilege.AnyAuthed();
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x0007CA28 File Offset: 0x0007AC28
	public bool IsBuildingBlockedByVehicle()
	{
		return this.IsBuildingBlockedByVehicle(base.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x0007CA3C File Offset: 0x0007AC3C
	public bool IsBuildingBlockedByVehicle(bool cached, float cacheDuration = 1f)
	{
		return this.IsBuildingBlockedByVehicle(this.WorldSpaceBounds(), cached, 1f);
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x0007CA50 File Offset: 0x0007AC50
	public global::BaseEntity GetVehicleBuildingPrivilege(bool cached, float cacheDuration = 1f)
	{
		return this.GetVehicleBuildingPrivilege(this.WorldSpaceBounds(), cached, cacheDuration);
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x0007CA60 File Offset: 0x0007AC60
	public global::BaseEntity GetVehicleBuildingPrivilege(OBB obb, bool cached, float cacheDuration = 1f)
	{
		if (cached && this.cachedVehicleBuildingPrivilegeTime != 0f && UnityEngine.Time.time - this.cachedVehicleBuildingPrivilegeTime < cacheDuration)
		{
			return this.cachedVehicleBuildingPrivilege;
		}
		this.cachedVehicleBuildingPrivilege = null;
		this.cachedVehicleBuildingPrivilegeBlocked = false;
		global::BoatBuildingStation forPlayer = global::BoatBuildingStation.GetForPlayer(this);
		if (forPlayer != null)
		{
			this.cachedVehicleBuildingPrivilege = forPlayer;
			this.cachedVehicleBuildingPrivilegeTime = UnityEngine.Time.time;
			this.cachedVehicleBuildingPrivilegeBlocked = !forPlayer.CanPlayerBuild(this);
			return this.cachedVehicleBuildingPrivilege;
		}
		List<global::BaseVehicle> list = Facepunch.Pool.Get<List<global::BaseVehicle>>();
		global::Vis.Entities<global::BaseVehicle>(obb.position, 2f + obb.extents.magnitude, list, 134217728, QueryTriggerInteraction.Collide);
		int i = 0;
		while (i < list.Count)
		{
			global::BaseVehicle baseVehicle = list[i];
			if (baseVehicle.isServer == base.isServer && !baseVehicle.IsDead() && obb.Distance(baseVehicle.WorldSpaceBounds()) <= 2f && baseVehicle.HasBuildingPrivilege)
			{
				global::VehiclePrivilege childPrivilege = baseVehicle.GetChildPrivilege();
				if (childPrivilege != null)
				{
					this.cachedVehicleBuildingPrivilege = childPrivilege;
					this.cachedVehicleBuildingPrivilegeBlocked = !childPrivilege.IsAuthed(this);
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseVehicle>(ref list);
		this.cachedVehicleBuildingPrivilegeTime = UnityEngine.Time.time;
		return this.cachedVehicleBuildingPrivilege;
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x0007CB94 File Offset: 0x0007AD94
	private bool IsBuildingBlockedByVehicle(OBB obb, bool cached, float cacheDuration = 1f)
	{
		if (cached && this.cachedVehicleBuildingPrivilegeTime != 0f && UnityEngine.Time.time - this.cachedVehicleBuildingPrivilegeTime < cacheDuration)
		{
			return this.cachedVehicleBuildingPrivilege != null && this.cachedVehicleBuildingPrivilegeBlocked;
		}
		return this.GetVehicleBuildingPrivilege(obb, cached, cacheDuration) != null && this.cachedVehicleBuildingPrivilegeBlocked;
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x0007CBF0 File Offset: 0x0007ADF0
	public bool IsBuildingBlockedByEntity()
	{
		return this.IsBuildingBlockedByEntity(base.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x0007CC04 File Offset: 0x0007AE04
	public bool IsBuildingBlockedByEntity(bool cached, float cacheDuration = 1f)
	{
		return this.IsBuildingBlockedByEntity(this.WorldSpaceBounds(), cached, cacheDuration);
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x0007CC14 File Offset: 0x0007AE14
	private bool IsBuildingBlockedByEntity(OBB obb, bool cached, float cacheDuration = 1f)
	{
		if (cached && this.cachedEntityBuildingPrivilegeTime != 0f && UnityEngine.Time.time - this.cachedEntityBuildingPrivilegeTime < cacheDuration)
		{
			return this.cachedEntityBuildingPrivilege != null && this.cachedEntityBuildingPrivilegeBlocked;
		}
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(obb.position, 3f + obb.extents.magnitude, list, 2097152, QueryTriggerInteraction.Collide);
		this.cachedEntityBuildingPrivilege = null;
		this.cachedEntityBuildingPrivilegeBlocked = false;
		for (int i = 0; i < list.Count; i++)
		{
			global::BaseEntity baseEntity = list[i];
			if (baseEntity.isServer == base.isServer && obb.Distance(baseEntity.WorldSpaceBounds()) <= 3f)
			{
				global::EntityPrivilege entityBuildingPrivilege = baseEntity.GetEntityBuildingPrivilege();
				if (!(entityBuildingPrivilege == null))
				{
					this.cachedEntityBuildingPrivilege = baseEntity;
					if (!entityBuildingPrivilege.IsAuthed(this))
					{
						this.cachedEntityBuildingPrivilegeBlocked = true;
						break;
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		this.cachedEntityBuildingPrivilegeTime = UnityEngine.Time.time;
		return this.cachedEntityBuildingPrivilegeBlocked;
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x0007CD0C File Offset: 0x0007AF0C
	public bool HasPrivilegeFromOther()
	{
		return this.HasPrivilegeFromOther(base.PrivilegeCacheDefaultValue());
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x0007CD1C File Offset: 0x0007AF1C
	public bool HasPrivilegeFromOther(bool cached)
	{
		return !this.IsBuildingBlockedByVehicle(this.WorldSpaceBounds(), cached, 1f) && !this.IsBuildingBlockedByEntity(this.WorldSpaceBounds(), cached, 1f) && (this.cachedVehicleBuildingPrivilege != null || this.cachedEntityBuildingPrivilege != null);
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x0007CD74 File Offset: 0x0007AF74
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void OnProjectileAttack(global::BaseEntity.RPCMessage msg)
	{
		using (PlayerProjectileAttack playerProjectileAttack = msg.read.Proto<PlayerProjectileAttack>(null))
		{
			if (playerProjectileAttack != null)
			{
				PlayerAttack playerAttack = playerProjectileAttack.playerAttack;
				global::HitInfo hitInfo = new global::HitInfo();
				hitInfo.LoadFromAttack(playerAttack.attack, true);
				hitInfo.Initiator = this;
				hitInfo.ProjectileID = playerAttack.projectileID;
				hitInfo.ProjectileDistance = playerProjectileAttack.hitDistance;
				hitInfo.ProjectileVelocity = playerProjectileAttack.hitVelocity;
				hitInfo.ProjectileTravelTime = playerProjectileAttack.travelTime;
				hitInfo.Predicted = msg.connection;
				global::BasePlayer.FiredProjectile firedProjectile;
				if (hitInfo.IsNaNOrInfinity() || float.IsNaN(playerProjectileAttack.travelTime) || float.IsInfinity(playerProjectileAttack.travelTime))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Contains NaN (" + playerAttack.projectileID.ToString() + ")", true);
					this.stats.combat.LogInvalid(hitInfo, "projectile_nan");
				}
				else if (!this.firedProjectiles.TryGetValue(playerAttack.projectileID, out firedProjectile))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Missing ID (" + playerAttack.projectileID.ToString() + ")", false);
					this.stats.combat.LogInvalid(hitInfo, "projectile_invalid");
				}
				else
				{
					hitInfo.ProjectileHits = firedProjectile.hits;
					hitInfo.ProjectileIntegrity = firedProjectile.integrity;
					hitInfo.ProjectileTrajectoryMismatch = firedProjectile.trajectoryMismatch;
					if (firedProjectile.integrity <= 0f)
					{
						global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Integrity is zero (" + playerAttack.projectileID.ToString() + ")", true);
						Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
						this.stats.combat.LogInvalid(hitInfo, "projectile_integrity");
					}
					else if (firedProjectile.firedTime < UnityEngine.Time.realtimeSinceStartup - 8f)
					{
						global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Lifetime is zero (" + playerAttack.projectileID.ToString() + ")", true);
						Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
						this.stats.combat.LogInvalid(hitInfo, "projectile_lifetime");
					}
					else if (firedProjectile.ricochets > 0)
					{
						global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Projectile attack is ricochet (" + playerAttack.projectileID.ToString() + ")", true);
						Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
						this.stats.combat.LogInvalid(hitInfo, "projectile_ricochet_attack");
					}
					else if (playerProjectileAttack.hitVelocity == Vector3.zero)
					{
						global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Projectile hitVelocity is zero (" + playerAttack.projectileID.ToString() + ")", true);
						Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
						this.stats.combat.LogInvalid(hitInfo, "projectile_zero_hit_velocity");
					}
					else
					{
						hitInfo.Weapon = firedProjectile.weaponSource;
						hitInfo.WeaponPrefab = firedProjectile.weaponPrefab;
						hitInfo.ProjectilePrefab = firedProjectile.projectilePrefab;
						hitInfo.damageProperties = firedProjectile.projectilePrefab.damageProperties;
						Vector3 position = firedProjectile.position;
						Vector3 initialPositionOffset = firedProjectile.initialPositionOffset;
						Vector3 positionOffset = firedProjectile.positionOffset;
						Vector3 velocity = firedProjectile.velocity;
						float partialTime = firedProjectile.partialTime;
						float travelTime = firedProjectile.travelTime;
						float num = Mathf.Clamp(playerProjectileAttack.travelTime, firedProjectile.travelTime, 8f);
						Vector3 gravity = UnityEngine.Physics.gravity * firedProjectile.projectilePrefab.gravityModifier;
						float drag = firedProjectile.projectilePrefab.drag;
						global::BaseEntity hitEntity = hitInfo.HitEntity;
						global::BasePlayer basePlayer = hitEntity as global::BasePlayer;
						bool flag = basePlayer != null;
						bool flag2 = flag && basePlayer.IsSleeping();
						bool flag3 = flag && basePlayer.IsWounded();
						bool flag4 = flag && basePlayer.isMounted;
						bool flag5 = flag && basePlayer.HasParent();
						bool flag6 = hitEntity != null;
						bool flag7 = flag6 && hitEntity.IsNpc;
						bool flag8 = hitInfo.HitMaterial == global::Projectile.WaterMaterialID();
						if (firedProjectile.protection > 0)
						{
							bool flag9 = true;
							float num2 = 1f + ConVar.AntiHack.projectile_forgiveness;
							float num3 = 1f - ConVar.AntiHack.projectile_forgiveness;
							float projectile_clientframes = ConVar.AntiHack.projectile_clientframes;
							float projectile_serverframes = ConVar.AntiHack.projectile_serverframes;
							float num4 = Mathx.Decrement(firedProjectile.firedTime);
							float num5 = Mathf.Clamp(Mathx.Increment(UnityEngine.Time.realtimeSinceStartup) - num4, 0f, 8f);
							float num6 = num;
							float num7 = Mathf.Abs(num5 - num6);
							firedProjectile.desyncLifeTime = num7;
							float num8 = Mathf.Min(num5, num6);
							float num9 = projectile_clientframes / 60f;
							float num10 = projectile_serverframes * Mathx.Max(UnityEngine.Time.deltaTime, UnityEngine.Time.smoothDeltaTime, UnityEngine.Time.fixedDeltaTime);
							float num11 = (this.desyncTimeClamped + num8 + num9 + num10) * num2;
							float num12 = (firedProjectile.protection >= 6) ? ((this.desyncTimeClamped + num9 + num10) * num2) : num11;
							float num13 = (num5 - this.desyncTimeClamped - num9 - num10) * num3;
							float num14 = Vector3.Distance(firedProjectile.initialPosition, hitInfo.HitPositionWorld);
							int num15 = 1075904512;
							if (ConVar.AntiHack.projectile_terraincheck)
							{
								num15 |= 8388608;
							}
							if (ConVar.AntiHack.projectile_vehiclecheck)
							{
								num15 |= 134217728;
							}
							if (flag6 && this.net.group != null && hitEntity.net != null && hitEntity.net.group != null && !this.net.subscriber.IsSubscribed(hitEntity.net.group))
							{
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Entity out of network range", true);
								this.stats.combat.LogInvalid(hitInfo, "projectile_network_range");
								flag9 = false;
							}
							if (flag && hitInfo.boneArea == (global::HitArea)-1)
							{
								string name = hitInfo.ProjectilePrefab.name;
								string text = flag6 ? hitEntity.ShortPrefabName : "world";
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
								{
									"Bone is invalid (",
									name,
									" on ",
									text,
									" bone ",
									hitInfo.HitBone.ToString(),
									")"
								}), true);
								this.stats.combat.LogInvalid(hitInfo, "projectile_bone");
								flag9 = false;
							}
							if (flag8)
							{
								if (flag6)
								{
									string name2 = hitInfo.ProjectilePrefab.name;
									string text2 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile water hit on entity (",
										name2,
										" on ",
										text2,
										")"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "water_entity");
									flag9 = false;
								}
								if (!global::WaterLevel.Test(hitInfo.HitPositionWorld - 0.5f * Vector3.up, true, true, this))
								{
									string name3 = hitInfo.ProjectilePrefab.name;
									string text3 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile water level (",
										name3,
										" on ",
										text3,
										")"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "water_level");
									flag9 = false;
								}
							}
							if (firedProjectile.protection >= 2)
							{
								if (firedProjectile.protection >= 6 && flag && !flag7 && !flag2 && !flag3 && !flag4 && !flag5)
								{
									float num16 = basePlayer.AntiHackPadding() + ConVar.AntiHack.tickhistoryforgiveness;
									float num17 = firedProjectile.entityDistance = basePlayer.tickHistory.Distance(basePlayer, hitInfo.HitPositionWorld);
									if (num17 > num16)
									{
										string name4 = hitInfo.ProjectilePrefab.name;
										string shortPrefabName = basePlayer.ShortPrefabName;
										global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
										{
											"Player too far away (",
											name4,
											" on ",
											shortPrefabName,
											" with ",
											num17.ToString(),
											"m > ",
											num16.ToString(),
											"m in ",
											num12.ToString(),
											"s)"
										}), true);
										Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
										this.stats.combat.LogInvalid(hitInfo, "player_distance");
										flag9 = false;
									}
								}
								else if (flag6)
								{
									float num18 = hitEntity.AntiHackVelocity() + hitEntity.GetParentVelocity().magnitude;
									float num19 = hitEntity.AntiHackPadding() + num12 * num18;
									float num20 = firedProjectile.entityDistance = hitEntity.Distance(hitInfo.HitPositionWorld);
									if (num20 > num19)
									{
										string name5 = hitInfo.ProjectilePrefab.name;
										string shortPrefabName2 = hitEntity.ShortPrefabName;
										global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
										{
											"Entity too far away (",
											name5,
											" on ",
											shortPrefabName2,
											" with ",
											num20.ToString(),
											"m > ",
											num19.ToString(),
											"m in ",
											num12.ToString(),
											"s)"
										}), true);
										Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
										this.stats.combat.LogInvalid(hitInfo, "entity_distance");
										flag9 = false;
									}
								}
							}
							if (firedProjectile.protection >= 1)
							{
								float num21 = flag6 ? (hitEntity.AntiHackVelocity() + hitEntity.GetParentVelocity().magnitude) : 0f;
								float num22 = flag6 ? (num12 * num21) : 0f;
								float magnitude = firedProjectile.initialVelocity.magnitude;
								float num23 = hitInfo.ProjectilePrefab.initialDistance + num11 * magnitude;
								float num24 = hitInfo.ProjectileDistance + 1f + positionOffset.magnitude + num22 + this.estimatedVelocity.magnitude;
								if (num14 > num23)
								{
									string name6 = hitInfo.ProjectilePrefab.name;
									string text4 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile too fast (",
										name6,
										" on ",
										text4,
										" with ",
										num14.ToString(),
										"m > ",
										num23.ToString(),
										"m in ",
										num11.ToString(),
										"s)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "projectile_maxspeed");
									flag9 = false;
								}
								if (num14 > num24)
								{
									string name7 = hitInfo.ProjectilePrefab.name;
									string text5 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile too far away (",
										name7,
										" on ",
										text5,
										" with ",
										num14.ToString(),
										"m > ",
										num24.ToString(),
										"m in ",
										num11.ToString(),
										"s)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "projectile_distance");
									flag9 = false;
								}
								if (num7 > ConVar.AntiHack.projectile_desync)
								{
									string name8 = hitInfo.ProjectilePrefab.name;
									string text6 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile desync (",
										name8,
										" on ",
										text6,
										" with ",
										num7.ToString(),
										"s > ",
										ConVar.AntiHack.projectile_desync.ToString(),
										"s)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "projectile_desync");
									flag9 = false;
								}
							}
							if (firedProjectile.protection >= 4)
							{
								float num25 = 0f;
								if (flag6)
								{
									float num26 = hitEntity.GetParentVelocity().magnitude;
									if (hitEntity is global::ILargeVehicleForProjectiles)
									{
										num26 += hitEntity.AntiHackVelocity();
									}
									num25 = num12 * num26;
								}
								Vector3 vector;
								Vector3 b;
								this.SimulateProjectile(ref position, ref velocity, ref partialTime, num - travelTime, gravity, drag, out vector, out b);
								Line line = new Line(vector - b, vector);
								Line line2 = new Line(vector, position);
								Line line3 = new Line(position, position + velocity);
								float num27 = Mathx.Min(line.Distance(hitInfo.PointStart), line2.Distance(hitInfo.PointStart), line3.Distance(hitInfo.PointStart));
								float num28 = Mathx.Min(line.Distance(hitInfo.HitPositionWorld), line2.Distance(hitInfo.HitPositionWorld), line3.Distance(hitInfo.HitPositionWorld));
								float num29 = firedProjectile.startPointMismatch = Mathf.Max(num27 - initialPositionOffset.magnitude - num25, 0f);
								float num30 = firedProjectile.endPointMismatch = Mathf.Max(num28 - initialPositionOffset.magnitude - num25, 0f);
								if (num29 > ConVar.AntiHack.projectile_trajectory)
								{
									string name9 = firedProjectile.projectilePrefab.name;
									string text7 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Start position trajectory (",
										name9,
										" on ",
										text7,
										" with ",
										num29.ToString(),
										"m > ",
										ConVar.AntiHack.projectile_trajectory.ToString(),
										"m)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "trajectory_start");
									flag9 = false;
								}
								if (num30 > ConVar.AntiHack.projectile_trajectory)
								{
									string name10 = firedProjectile.projectilePrefab.name;
									string text8 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"End position trajectory (",
										name10,
										" on ",
										text8,
										" with ",
										num30.ToString(),
										"m > ",
										ConVar.AntiHack.projectile_trajectory.ToString(),
										"m)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "trajectory_end");
									flag9 = false;
								}
								if (hitInfo.ProjectileTrajectoryMismatch > ConVar.AntiHack.projectile_trajectory_update)
								{
									string name11 = firedProjectile.projectilePrefab.name;
									string text9 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Update position trajectory (",
										name11,
										" on ",
										text9,
										" with ",
										hitInfo.ProjectileTrajectoryMismatch.ToString(),
										"m > ",
										ConVar.AntiHack.projectile_trajectory_update.ToString(),
										"m)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "trajectory_update_total");
									flag9 = false;
								}
								hitInfo.ProjectileVelocity = velocity;
								if (playerProjectileAttack.hitVelocity != Vector3.zero && velocity != Vector3.zero)
								{
									float num31 = Vector3.Angle(playerProjectileAttack.hitVelocity, velocity);
									float num32 = playerProjectileAttack.hitVelocity.magnitude / velocity.magnitude;
									if (num31 > ConVar.AntiHack.projectile_anglechange)
									{
										string name12 = firedProjectile.projectilePrefab.name;
										string text10 = flag6 ? hitEntity.ShortPrefabName : "world";
										global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
										{
											"Trajectory angle change (",
											name12,
											" on ",
											text10,
											" with ",
											num31.ToString(),
											"deg > ",
											ConVar.AntiHack.projectile_anglechange.ToString(),
											"deg)"
										}), true);
										Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
										this.stats.combat.LogInvalid(hitInfo, "angle_change");
										flag9 = false;
									}
									if (num32 > ConVar.AntiHack.projectile_velocitychange)
									{
										string name13 = firedProjectile.projectilePrefab.name;
										string text11 = flag6 ? hitEntity.ShortPrefabName : "world";
										global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
										{
											"Trajectory velocity change (",
											name13,
											" on ",
											text11,
											" with ",
											num32.ToString(),
											" > ",
											ConVar.AntiHack.projectile_velocitychange.ToString(),
											")"
										}), true);
										Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
										this.stats.combat.LogInvalid(hitInfo, "velocity_change");
										flag9 = false;
									}
								}
								float magnitude2 = velocity.magnitude;
								float num33 = num13 * magnitude2;
								if (num14 < num33)
								{
									string name14 = hitInfo.ProjectilePrefab.name;
									string text12 = flag6 ? hitEntity.ShortPrefabName : "world";
									global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
									{
										"Projectile too slow (",
										name14,
										" on ",
										text12,
										" with ",
										num14.ToString(),
										"m < ",
										num33.ToString(),
										"m in ",
										num13.ToString(),
										"s)"
									}), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, "projectile_minspeed");
									flag9 = false;
								}
							}
							if (firedProjectile.protection >= 3)
							{
								Vector3 position2 = firedProjectile.position;
								Vector3 pointStart = hitInfo.PointStart;
								Vector3 vector2 = hitInfo.HitPositionWorld;
								if (!flag8)
								{
									vector2 -= hitInfo.ProjectileVelocity.normalized * 0.001f;
								}
								Vector3 vector3 = hitInfo.PositionOnRay(vector2);
								Vector3 b2 = Vector3.zero;
								Vector3 b3 = Vector3.zero;
								if (ConVar.AntiHack.projectile_backtracking > 0f)
								{
									b2 = (pointStart - position2).normalized * ConVar.AntiHack.projectile_backtracking;
									b3 = (vector3 - pointStart).normalized * ConVar.AntiHack.projectile_backtracking;
								}
								bool flag10 = global::GamePhysics.LineOfSight(position2 - b2, pointStart + b2, num15, firedProjectile.lastEntityHit) && global::GamePhysics.LineOfSight(pointStart - b3, vector3, num15, firedProjectile.lastEntityHit) && global::GamePhysics.LineOfSight(vector3, vector2, num15, firedProjectile.lastEntityHit);
								bool flag11 = true;
								if (flag10)
								{
									flag11 = (global::GamePhysics.LineOfSight(position2, vector2, num15, firedProjectile.lastEntityHit) && global::GamePhysics.LineOfSight(vector2, position2, num15, firedProjectile.lastEntityHit));
								}
								bool flag12 = true;
								if (flag10)
								{
									List<Vector3> simulatedPositions = firedProjectile.simulatedPositions;
									if (simulatedPositions.Count > ConVar.AntiHack.projectile_update_limit)
									{
										flag12 = false;
									}
									else
									{
										simulatedPositions.Add(position2);
										for (int i = 1; i < simulatedPositions.Count; i++)
										{
											if (!global::GamePhysics.LineOfSight(simulatedPositions[i - 1], simulatedPositions[i], num15, firedProjectile.lastEntityHit) || !global::GamePhysics.LineOfSight(simulatedPositions[i], simulatedPositions[i - 1], num15, firedProjectile.lastEntityHit))
											{
												flag12 = false;
												break;
											}
										}
									}
								}
								bool flag13 = flag10 && ((firedProjectile.simulatedPositions.Count > 1 && flag12) || (firedProjectile.simulatedPositions.Count <= 1 && flag11));
								if (!flag13)
								{
									this.stats.Add("hit_" + (flag6 ? hitEntity.Categorize() : "world") + "_indirect_los", 1, global::Stats.Server);
								}
								else
								{
									this.stats.Add("hit_" + (flag6 ? hitEntity.Categorize() : "world") + "_direct_los", 1, global::Stats.Server);
								}
								if (!flag13 && flag6)
								{
									string name15 = hitInfo.ProjectilePrefab.name;
									string shortPrefabName3 = hitEntity.ShortPrefabName;
									string text13 = (!flag10) ? "projectile_los" : "projectile_los_detailed";
									global::AntiHackType type = global::AntiHackType.ProjectileHack;
									string[] array = new string[14];
									array[0] = "Line of sight ";
									array[1] = text13;
									array[2] = " (";
									array[3] = name15;
									array[4] = " on ";
									array[5] = shortPrefabName3;
									array[6] = ") ";
									int num34 = 7;
									Vector3 vector4 = position2;
									array[num34] = vector4.ToString();
									array[8] = " ";
									int num35 = 9;
									vector4 = pointStart;
									array[num35] = vector4.ToString();
									array[10] = " ";
									int num36 = 11;
									vector4 = vector3;
									array[num36] = vector4.ToString();
									array[12] = " ";
									int num37 = 13;
									vector4 = vector2;
									array[num37] = vector4.ToString();
									global::AntiHack.Log(this, type, string.Concat(array), true);
									Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
									this.stats.combat.LogInvalid(hitInfo, text13);
								}
								if (!flag13)
								{
									flag9 = false;
								}
								if (flag9 && flag && !flag7)
								{
									Vector3 hitPositionWorld = hitInfo.HitPositionWorld;
									Vector3 position3 = basePlayer.eyes.position;
									Vector3 vector5 = basePlayer.CenterPoint();
									float projectile_losforgiveness = ConVar.AntiHack.projectile_losforgiveness;
									bool flag14 = global::GamePhysics.LineOfSight(hitPositionWorld, position3, num15, 0f, projectile_losforgiveness, null) && global::GamePhysics.LineOfSight(position3, hitPositionWorld, num15, projectile_losforgiveness, 0f, null);
									if (!flag14)
									{
										flag14 = (global::GamePhysics.LineOfSight(hitPositionWorld, vector5, num15, 0f, projectile_losforgiveness, null) && global::GamePhysics.LineOfSight(vector5, hitPositionWorld, num15, projectile_losforgiveness, 0f, null));
									}
									if (!flag14)
									{
										string name16 = hitInfo.ProjectilePrefab.name;
										string shortPrefabName4 = hitEntity.ShortPrefabName;
										global::AntiHackType type2 = global::AntiHackType.ProjectileHack;
										string[] array2 = new string[12];
										array2[0] = "Line of sight player (";
										array2[1] = name16;
										array2[2] = " on ";
										array2[3] = shortPrefabName4;
										array2[4] = ") ";
										int num38 = 5;
										Vector3 vector4 = hitPositionWorld;
										array2[num38] = vector4.ToString();
										array2[6] = " ";
										int num39 = 7;
										vector4 = position3;
										array2[num39] = vector4.ToString();
										array2[8] = " or ";
										int num40 = 9;
										vector4 = hitPositionWorld;
										array2[num40] = vector4.ToString();
										array2[10] = " ";
										int num41 = 11;
										vector4 = vector5;
										array2[num41] = vector4.ToString();
										global::AntiHack.Log(this, type2, string.Concat(array2), true);
										Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
										this.stats.combat.LogInvalid(hitInfo, "projectile_los_player");
										flag9 = false;
									}
								}
							}
							if (!flag9)
							{
								global::AntiHack.AddViolation(this, global::AntiHackType.ProjectileHack, ConVar.AntiHack.projectile_penalty, null);
								return;
							}
						}
						firedProjectile.position = hitInfo.HitPositionWorld;
						firedProjectile.velocity = playerProjectileAttack.hitVelocity;
						firedProjectile.travelTime = num;
						firedProjectile.partialTime = partialTime;
						firedProjectile.hits++;
						firedProjectile.lastEntityHit = hitEntity;
						firedProjectile.simulatedPositions.Clear();
						firedProjectile.simulatedPositions.Add(position);
						hitInfo.ProjectilePrefab.CalculateDamage(hitInfo, firedProjectile.projectileModifier, firedProjectile.integrity);
						if (flag8)
						{
							if (hitInfo.ProjectilePrefab.waterIntegrityLoss > 0f)
							{
								firedProjectile.integrity = Mathf.Clamp01(firedProjectile.integrity - hitInfo.ProjectilePrefab.waterIntegrityLoss);
							}
						}
						else if (hitInfo.ProjectilePrefab.penetrationPower <= 0f || !flag6)
						{
							firedProjectile.integrity = 0f;
						}
						else
						{
							float num42 = hitEntity.PenetrationResistance(hitInfo) / hitInfo.ProjectilePrefab.penetrationPower;
							firedProjectile.integrity = Mathf.Clamp01(firedProjectile.integrity - num42);
						}
						if (flag6)
						{
							this.stats.Add(firedProjectile.itemMod.category + "_hit_" + hitEntity.Categorize(), 1, global::Stats.Steam);
						}
						if (Interface.CallHook("OnPlayerAttack", this, hitInfo) != null)
						{
							return;
						}
						if (firedProjectile.integrity <= 0f)
						{
							if (hitInfo.ProjectilePrefab.remainInWorld)
							{
								this.CreateWorldProjectile(hitInfo, firedProjectile.itemDef, firedProjectile.itemMod, hitInfo.ProjectilePrefab, firedProjectile.pickupItem);
							}
							if (firedProjectile.hits <= ConVar.AntiHack.projectile_impactspawndepth)
							{
								firedProjectile.itemMod.ServerProjectileHit(hitInfo);
							}
						}
						else if (firedProjectile.hits == ConVar.AntiHack.projectile_impactspawndepth)
						{
							firedProjectile.itemMod.ServerProjectileHit(hitInfo);
						}
						this.firedProjectiles[playerAttack.projectileID] = firedProjectile;
						if (flag6)
						{
							if (firedProjectile.hits <= ConVar.AntiHack.projectile_damagedepth)
							{
								hitEntity.OnAttacked(hitInfo);
								firedProjectile.itemMod.ServerProjectileHitEntity(hitInfo);
							}
							else
							{
								this.stats.combat.LogInvalid(hitInfo, "ricochet");
							}
						}
						global::Projectile.CustomEffectData clientEffectData = firedProjectile.projectilePrefab.clientEffectData;
						bool playDefaultHitEffects = firedProjectile.projectilePrefab.playDefaultHitEffects;
						global::GameObjectRef clientEffectPrefab = firedProjectile.projectilePrefab.clientEffectPrefab;
						if (!clientEffectData.UseCustomEffect || playDefaultHitEffects)
						{
							global::Effect.server.ImpactEffect(hitInfo, null);
						}
						if (clientEffectData.UseCustomEffect)
						{
							string text14 = null;
							if (clientEffectPrefab != null && clientEffectPrefab.isValid)
							{
								text14 = clientEffectPrefab.resourcePath;
							}
							if (text14 != null)
							{
								global::Effect.server.ImpactEffect(hitInfo, text14);
							}
						}
						hitInfo.DoHitEffects = hitInfo.ProjectilePrefab.doHitEffects;
						SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnProjectileHit(this, hitInfo);
					}
				}
			}
		}
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x0007E640 File Offset: 0x0007C840
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	public void OnProjectileRicochet(global::BaseEntity.RPCMessage msg)
	{
		using (PlayerProjectileRicochet playerProjectileRicochet = msg.read.Proto<PlayerProjectileRicochet>(null))
		{
			if (playerProjectileRicochet != null)
			{
				global::BasePlayer.FiredProjectile firedProjectile;
				if (playerProjectileRicochet.hitPosition.IsNaNOrInfinity() || playerProjectileRicochet.inVelocity.IsNaNOrInfinity() || playerProjectileRicochet.outVelocity.IsNaNOrInfinity() || playerProjectileRicochet.hitNormal.IsNaNOrInfinity() || float.IsNaN(playerProjectileRicochet.travelTime) || float.IsInfinity(playerProjectileRicochet.travelTime))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Contains NaN (" + playerProjectileRicochet.projectileID.ToString() + ")", true);
				}
				else if (!this.firedProjectiles.TryGetValue(playerProjectileRicochet.projectileID, out firedProjectile))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Missing ID (" + playerProjectileRicochet.projectileID.ToString() + ")", false);
				}
				else if (firedProjectile.firedTime < UnityEngine.Time.realtimeSinceStartup - 8f)
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Lifetime is zero (" + playerProjectileRicochet.projectileID.ToString() + ")", true);
				}
				else
				{
					if (Interface.CallHook("OnProjectileRicochet", this, playerProjectileRicochet) != null)
					{
						return;
					}
					firedProjectile.ricochets++;
					this.firedProjectiles[playerProjectileRicochet.projectileID] = firedProjectile;
				}
			}
		}
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x0007E7A0 File Offset: 0x0007C9A0
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void OnProjectileUpdate(global::BaseEntity.RPCMessage msg)
	{
		using (PlayerProjectileUpdate playerProjectileUpdate = msg.read.Proto<PlayerProjectileUpdate>(null))
		{
			if (playerProjectileUpdate != null)
			{
				global::BasePlayer.FiredProjectile firedProjectile;
				if (playerProjectileUpdate.curPosition.IsNaNOrInfinity() || playerProjectileUpdate.curVelocity.IsNaNOrInfinity() || float.IsNaN(playerProjectileUpdate.travelTime) || float.IsInfinity(playerProjectileUpdate.travelTime))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Contains NaN (" + playerProjectileUpdate.projectileID.ToString() + ")", true);
				}
				else if (!this.firedProjectiles.TryGetValue(playerProjectileUpdate.projectileID, out firedProjectile))
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Missing ID (" + playerProjectileUpdate.projectileID.ToString() + ")", false);
				}
				else if (firedProjectile.firedTime < UnityEngine.Time.realtimeSinceStartup - 8f)
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Lifetime is zero (" + playerProjectileUpdate.projectileID.ToString() + ")", true);
					Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
				}
				else if (firedProjectile.ricochets > 0)
				{
					global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Projectile update is ricochet (" + playerProjectileUpdate.projectileID.ToString() + ")", true);
					Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
				}
				else
				{
					Vector3 position = firedProjectile.position;
					Vector3 positionOffset = firedProjectile.positionOffset;
					Vector3 velocity = firedProjectile.velocity;
					float num = firedProjectile.trajectoryMismatch;
					float partialTime = firedProjectile.partialTime;
					float travelTime = firedProjectile.travelTime;
					float num2 = Mathf.Clamp(playerProjectileUpdate.travelTime, firedProjectile.travelTime, 8f);
					Vector3 vector = UnityEngine.Physics.gravity * firedProjectile.projectilePrefab.gravityModifier;
					float drag = firedProjectile.projectilePrefab.drag;
					if (firedProjectile.protection > 0)
					{
						float num3 = 1f - ConVar.AntiHack.projectile_forgiveness;
						float num4 = 1f + ConVar.AntiHack.projectile_forgiveness;
						float projectile_clientframes = ConVar.AntiHack.projectile_clientframes;
						float projectile_serverframes = ConVar.AntiHack.projectile_serverframes;
						float num5 = Mathx.Decrement(firedProjectile.firedTime);
						float num6 = Mathf.Clamp(Mathx.Increment(UnityEngine.Time.realtimeSinceStartup) - num5, 0f, 8f);
						float num7 = num2;
						float num8 = Mathf.Abs(num6 - num7);
						firedProjectile.desyncLifeTime = num8;
						float num9 = Mathf.Min(num6, num7);
						float num10 = projectile_clientframes / 60f;
						float num11 = projectile_serverframes * Mathx.Max(UnityEngine.Time.deltaTime, UnityEngine.Time.smoothDeltaTime, UnityEngine.Time.fixedDeltaTime);
						float num12 = (num9 + this.desyncTimeClamped + num10 + num11) * num4;
						float num13 = Mathf.Max(0f, (num9 - this.desyncTimeClamped - num10 - num11) * num3);
						int num14 = 1075904512;
						if (ConVar.AntiHack.projectile_terraincheck)
						{
							num14 |= 8388608;
						}
						if (ConVar.AntiHack.projectile_vehiclecheck)
						{
							num14 |= 134217728;
						}
						if (firedProjectile.protection >= 1)
						{
							float num15 = firedProjectile.projectilePrefab.initialDistance + num12 * firedProjectile.initialVelocity.magnitude;
							float num16 = Vector3.Distance(firedProjectile.initialPosition, playerProjectileUpdate.curPosition);
							if (num16 > num15)
							{
								string name = firedProjectile.projectilePrefab.name;
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
								{
									"Projectile distance (",
									name,
									" with ",
									num16.ToString(),
									"m > ",
									num15.ToString(),
									"m in ",
									num12.ToString(),
									"s)"
								}), true);
								Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
								return;
							}
							if (num8 > ConVar.AntiHack.projectile_desync)
							{
								string name2 = firedProjectile.projectilePrefab.name;
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
								{
									"Projectile desync (",
									name2,
									" with ",
									num8.ToString(),
									"s > ",
									ConVar.AntiHack.projectile_desync.ToString(),
									"s)"
								}), true);
								Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
								return;
							}
							Vector3 curVelocity = playerProjectileUpdate.curVelocity;
							Vector3 vector2 = firedProjectile.initialVelocity;
							Vector3 a = (firedProjectile.hits == 0) ? vector2 : firedProjectile.velocity;
							float d = drag * 0.03125f;
							Vector3 b = vector * 0.03125f;
							int num17 = Mathf.FloorToInt(num13 / 0.03125f);
							int num18 = Mathf.CeilToInt(num12 / 0.03125f);
							for (int i = 0; i < num17; i++)
							{
								vector2 += b;
								vector2 -= vector2 * d;
								a += b;
								a -= a * d;
							}
							float magnitude = curVelocity.magnitude;
							float num19 = vector2.magnitude;
							float num20 = a.magnitude;
							for (int j = num17; j < num18; j++)
							{
								vector2 += b;
								vector2 -= vector2 * d;
								a += b;
								a -= a * d;
								num20 = Mathf.Min(num20, a.magnitude);
								num19 = Mathf.Max(num19, vector2.magnitude);
							}
							if (magnitude < num20 * num3)
							{
								string name3 = firedProjectile.projectilePrefab.name;
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
								{
									"Projectile velocity too low (",
									name3,
									" with ",
									magnitude.ToString(),
									" < ",
									num20.ToString(),
									")"
								}), true);
								Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
								return;
							}
							if (magnitude > num19 * num4)
							{
								string name4 = firedProjectile.projectilePrefab.name;
								global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
								{
									"Projectile velocity too high (",
									name4,
									" with ",
									magnitude.ToString(),
									" > ",
									num19.ToString(),
									")"
								}), true);
								Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
								return;
							}
						}
						if (firedProjectile.protection >= 3)
						{
							Vector3 position2 = firedProjectile.position;
							Vector3 curPosition = playerProjectileUpdate.curPosition;
							Vector3 b2 = Vector3.zero;
							if (ConVar.AntiHack.projectile_backtracking > 0f)
							{
								b2 = (curPosition - position2).normalized * ConVar.AntiHack.projectile_backtracking;
							}
							if (!global::GamePhysics.LineOfSight(position2 - b2, curPosition + b2, num14, firedProjectile.lastEntityHit))
							{
								string name5 = firedProjectile.projectilePrefab.name;
								global::AntiHackType type = global::AntiHackType.ProjectileHack;
								string[] array = new string[6];
								array[0] = "Line of sight (";
								array[1] = name5;
								array[2] = " on update) ";
								int num21 = 3;
								Vector3 vector3 = position2;
								array[num21] = vector3.ToString();
								array[4] = " ";
								int num22 = 5;
								vector3 = curPosition;
								array[num22] = vector3.ToString();
								global::AntiHack.Log(this, type, string.Concat(array), true);
								Facepunch.Rust.Analytics.Azure.OnProjectileHackViolation(firedProjectile);
								return;
							}
						}
						if (firedProjectile.protection >= 4)
						{
							Vector3 vector4;
							Vector3 b3;
							this.SimulateProjectile(ref position, ref velocity, ref partialTime, num2 - travelTime, vector, drag, out vector4, out b3);
							firedProjectile.simulatedPositions.Add(position);
							Line line = new Line(vector4 - b3, vector4);
							Line line2 = new Line(vector4, position);
							Line line3 = new Line(position, position + velocity);
							float num23 = Mathx.Min(line.Distance(playerProjectileUpdate.curPosition), line2.Distance(playerProjectileUpdate.curPosition), line3.Distance(playerProjectileUpdate.curPosition));
							num += Mathf.Max(num23 - positionOffset.magnitude, 0f);
						}
						if (firedProjectile.protection >= 5)
						{
							if (firedProjectile.inheritedVelocity != Vector3.zero)
							{
								Vector3 curVelocity2 = firedProjectile.inheritedVelocity + velocity;
								Vector3 curVelocity3 = playerProjectileUpdate.curVelocity;
								if (curVelocity3.magnitude > 2f * curVelocity2.magnitude || curVelocity3.magnitude < 0.5f * curVelocity2.magnitude)
								{
									playerProjectileUpdate.curVelocity = curVelocity2;
								}
								firedProjectile.inheritedVelocity = Vector3.zero;
							}
							else
							{
								playerProjectileUpdate.curVelocity = velocity;
							}
						}
					}
					firedProjectile.updates.Add(new global::BasePlayer.FiredProjectileUpdate
					{
						OldPosition = firedProjectile.position,
						NewPosition = playerProjectileUpdate.curPosition,
						OldVelocity = firedProjectile.velocity,
						NewVelocity = playerProjectileUpdate.curVelocity,
						Mismatch = num,
						PartialTime = partialTime
					});
					firedProjectile.position = playerProjectileUpdate.curPosition;
					firedProjectile.velocity = playerProjectileUpdate.curVelocity;
					firedProjectile.travelTime = playerProjectileUpdate.travelTime;
					firedProjectile.partialTime = partialTime;
					firedProjectile.trajectoryMismatch = num;
					firedProjectile.positionOffset = default(Vector3);
					this.firedProjectiles[playerProjectileUpdate.projectileID] = firedProjectile;
				}
			}
		}
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x0007F030 File Offset: 0x0007D230
	private void SimulateProjectile(ref Vector3 position, ref Vector3 velocity, ref float partialTime, float travelTime, Vector3 gravity, float drag, out Vector3 prevPosition, out Vector3 prevVelocity)
	{
		float num = 0.03125f;
		prevPosition = position;
		prevVelocity = velocity;
		if (partialTime > Mathf.Epsilon)
		{
			float num2 = num - partialTime;
			if (travelTime < num2)
			{
				prevPosition = position;
				prevVelocity = velocity;
				position += velocity * travelTime;
				partialTime += travelTime;
				return;
			}
			prevPosition = position;
			prevVelocity = velocity;
			position += velocity * num2;
			velocity += gravity * num;
			velocity -= velocity * (drag * num);
			travelTime -= num2;
		}
		int num3 = Mathf.FloorToInt(travelTime / num);
		for (int i = 0; i < num3; i++)
		{
			prevPosition = position;
			prevVelocity = velocity;
			position += velocity * num;
			velocity += gravity * num;
			velocity -= velocity * (drag * num);
		}
		partialTime = travelTime - num * (float)num3;
		if (partialTime > Mathf.Epsilon)
		{
			prevPosition = position;
			prevVelocity = velocity;
			position += velocity * partialTime;
		}
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0007F1FC File Offset: 0x0007D3FC
	protected virtual void CreateWorldProjectile(global::HitInfo info, global::ItemDefinition itemDef, global::ItemModProjectile itemMod, global::Projectile projectilePrefab, global::Item recycleItem)
	{
		if (Interface.CallHook("CanCreateWorldProjectile", info, itemDef) != null)
		{
			return;
		}
		Vector3 projectileVelocity = info.ProjectileVelocity;
		global::Item item = (recycleItem != null) ? recycleItem : global::ItemManager.Create(itemDef, 1, 0UL, true);
		if (Interface.CallHook("OnWorldProjectileCreate", info, item) != null)
		{
			return;
		}
		global::BaseEntity baseEntity;
		if (!info.DidHit)
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(projectileVelocity.normalized), null, 0U);
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
			return;
		}
		if (projectilePrefab.breakProbability > 0f && UnityEngine.Random.value <= projectilePrefab.breakProbability)
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(projectileVelocity.normalized), null, 0U);
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
			return;
		}
		if (projectilePrefab.conditionLoss > 0f)
		{
			item.LoseCondition(projectilePrefab.conditionLoss * 100f);
			if (item.isBroken)
			{
				baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(projectileVelocity.normalized), null, 0U);
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
				return;
			}
		}
		if (projectilePrefab.stickProbability <= 0f || UnityEngine.Random.value > projectilePrefab.stickProbability)
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(projectileVelocity.normalized), null, 0U);
			Rigidbody component = baseEntity.GetComponent<Rigidbody>();
			component.AddForce(projectileVelocity.normalized * 200f);
			component.WakeUp();
			return;
		}
		if (info.HitEntity == null)
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(projectileVelocity.normalized), null, 0U);
		}
		else if (info.HitBone == 0U)
		{
			baseEntity = item.CreateWorldObject(info.HitPositionLocal, Quaternion.LookRotation(info.HitEntity.transform.InverseTransformDirection(projectileVelocity.normalized)), info.HitEntity, 0U);
		}
		else
		{
			baseEntity = item.CreateWorldObject(info.HitPositionLocal, Quaternion.LookRotation(info.HitNormalLocal * -1f), info.HitEntity, info.HitBone);
		}
		global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
		if (droppedItem != null)
		{
			droppedItem.StickIn();
			return;
		}
		baseEntity.GetComponent<Rigidbody>().isKinematic = true;
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x0007F414 File Offset: 0x0007D614
	public void CleanupExpiredProjectiles()
	{
		foreach (KeyValuePair<int, global::BasePlayer.FiredProjectile> keyValuePair in (from x in this.firedProjectiles
		where x.Value.firedTime < UnityEngine.Time.realtimeSinceStartup - 8f - 1f
		select x).ToList<KeyValuePair<int, global::BasePlayer.FiredProjectile>>())
		{
			Facepunch.Rust.Analytics.Azure.OnFiredProjectileRemoved(this, keyValuePair.Value);
			this.firedProjectiles.Remove(keyValuePair.Key);
			global::BasePlayer.FiredProjectile value = keyValuePair.Value;
			Facepunch.Pool.Free<global::BasePlayer.FiredProjectile>(ref value);
		}
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x0007F4B8 File Offset: 0x0007D6B8
	public bool HasFiredProjectile(int id)
	{
		return this.firedProjectiles.ContainsKey(id);
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0007F4C8 File Offset: 0x0007D6C8
	public void NoteFiredProjectile(int projectileid, Vector3 startPos, Vector3 startVel, global::AttackEntity attackEnt, global::ItemDefinition firedItemDef, Guid projectileGroupId, Vector3 positionOffset, global::Item pickupItem = null)
	{
		global::BaseProjectile baseProjectile = attackEnt as global::BaseProjectile;
		global::ItemModProjectile component = firedItemDef.GetComponent<global::ItemModProjectile>();
		global::Projectile component2 = component.GetOverrideProjectile(baseProjectile).Get().GetComponent<global::Projectile>();
		if (startPos.IsNaNOrInfinity() || startVel.IsNaNOrInfinity())
		{
			string name = component2.name;
			global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, "Contains NaN (" + name + ")", true);
			this.stats.combat.LogInvalid(this, baseProjectile, "projectile_nan");
			return;
		}
		int projectile_protection = ConVar.AntiHack.projectile_protection;
		Vector3 inheritedVelocity = (attackEnt != null) ? attackEnt.GetInheritedVelocity(this, startVel.normalized) : Vector3.zero;
		if (projectile_protection >= 1)
		{
			float num = 1f - ConVar.AntiHack.projectile_forgiveness;
			float num2 = 1f + ConVar.AntiHack.projectile_forgiveness;
			float magnitude = startVel.magnitude;
			float num3 = component.GetMinVelocity();
			float num4 = component.GetMaxVelocity();
			global::BaseProjectile baseProjectile2 = attackEnt as global::BaseProjectile;
			if (baseProjectile2)
			{
				num3 *= baseProjectile2.GetProjectileVelocityScale(false);
				num4 *= baseProjectile2.GetProjectileVelocityScale(true);
			}
			num3 *= num;
			num4 *= num2;
			if (magnitude < num3)
			{
				string name2 = component2.name;
				global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
				{
					"Velocity (",
					name2,
					" with ",
					magnitude.ToString(),
					" < ",
					num3.ToString(),
					")"
				}), true);
				this.stats.combat.LogInvalid(this, baseProjectile, "projectile_minvelocity");
				return;
			}
			if (magnitude > num4)
			{
				string name3 = component2.name;
				global::AntiHack.Log(this, global::AntiHackType.ProjectileHack, string.Concat(new string[]
				{
					"Velocity (",
					name3,
					" with ",
					magnitude.ToString(),
					" > ",
					num4.ToString(),
					")"
				}), true);
				this.stats.combat.LogInvalid(this, baseProjectile, "projectile_maxvelocity");
				return;
			}
		}
		global::BasePlayer.FiredProjectile firedProjectile = Facepunch.Pool.Get<global::BasePlayer.FiredProjectile>();
		firedProjectile.itemDef = firedItemDef;
		firedProjectile.itemMod = component;
		firedProjectile.projectilePrefab = component2;
		firedProjectile.firedTime = UnityEngine.Time.realtimeSinceStartup;
		firedProjectile.travelTime = 0f;
		firedProjectile.weaponSource = attackEnt;
		firedProjectile.weaponPrefab = ((attackEnt == null) ? null : global::GameManager.server.FindPrefab(global::StringPool.Get(attackEnt.prefabID)).GetComponent<global::AttackEntity>());
		firedProjectile.projectileModifier = ((baseProjectile == null) ? global::Projectile.Modifier.Default : baseProjectile.GetProjectileModifier());
		firedProjectile.pickupItem = pickupItem;
		firedProjectile.integrity = 1f;
		firedProjectile.position = startPos;
		firedProjectile.initialPositionOffset = positionOffset;
		firedProjectile.positionOffset = positionOffset;
		firedProjectile.velocity = startVel;
		firedProjectile.initialPosition = startPos;
		firedProjectile.initialVelocity = startVel;
		firedProjectile.inheritedVelocity = inheritedVelocity;
		firedProjectile.protection = projectile_protection;
		firedProjectile.ricochets = 0;
		firedProjectile.hits = 0;
		firedProjectile.id = projectileid;
		firedProjectile.attacker = this;
		firedProjectile.simulatedPositions.Add(startPos);
		this.firedProjectiles.Add(projectileid, firedProjectile);
		Facepunch.Rust.Analytics.Azure.OnFiredProjectile(this, firedProjectile, projectileGroupId);
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x0007F7EC File Offset: 0x0007D9EC
	public void ServerNoteFiredProjectile(int projectileid, Vector3 startPos, Vector3 startVel, global::AttackEntity attackEnt, global::ItemDefinition firedItemDef, global::Item pickupItem = null)
	{
		global::BaseProjectile baseProjectile = attackEnt as global::BaseProjectile;
		global::ItemModProjectile component = firedItemDef.GetComponent<global::ItemModProjectile>();
		global::Projectile component2 = component.GetOverrideProjectile(baseProjectile).Get().GetComponent<global::Projectile>();
		int protection = 0;
		Vector3 zero = Vector3.zero;
		if (startPos.IsNaNOrInfinity() || startVel.IsNaNOrInfinity())
		{
			return;
		}
		global::BasePlayer.FiredProjectile firedProjectile = Facepunch.Pool.Get<global::BasePlayer.FiredProjectile>();
		firedProjectile.itemDef = firedItemDef;
		firedProjectile.itemMod = component;
		firedProjectile.projectilePrefab = component2;
		firedProjectile.firedTime = UnityEngine.Time.realtimeSinceStartup;
		firedProjectile.travelTime = 0f;
		firedProjectile.weaponSource = attackEnt;
		firedProjectile.weaponPrefab = ((attackEnt == null) ? null : global::GameManager.server.FindPrefab(global::StringPool.Get(attackEnt.prefabID)).GetComponent<global::AttackEntity>());
		firedProjectile.projectileModifier = ((baseProjectile == null) ? global::Projectile.Modifier.Default : baseProjectile.GetProjectileModifier());
		firedProjectile.pickupItem = pickupItem;
		firedProjectile.integrity = 1f;
		firedProjectile.trajectoryMismatch = 0f;
		firedProjectile.position = startPos;
		firedProjectile.positionOffset = Vector3.zero;
		firedProjectile.velocity = startVel;
		firedProjectile.initialPosition = startPos;
		firedProjectile.initialVelocity = startVel;
		firedProjectile.inheritedVelocity = zero;
		firedProjectile.protection = protection;
		firedProjectile.ricochets = 0;
		firedProjectile.hits = 0;
		firedProjectile.id = projectileid;
		firedProjectile.attacker = this;
		this.firedProjectiles.Add(projectileid, firedProjectile);
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x0007F950 File Offset: 0x0007DB50
	public void ApplyRadiation(float radsAmount, bool protection = true)
	{
		if (!this.IsAlive())
		{
			return;
		}
		if (this.IsSleeping())
		{
			return;
		}
		if (this.InSafeZone())
		{
			return;
		}
		float amount = protection ? global::Radiation.GetRadiationAfterProtection(radsAmount, this.RadiationProtection()) : Mathf.Max(0f, radsAmount);
		this.metabolism.ApplyChange(global::MetabolismAttribute.Type.Radiation, amount, 0f);
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x0007F9B0 File Offset: 0x0007DBB0
	public void PlayerInventoryRadioactivityChange(float radAmount, bool hasRads)
	{
		if (!global::Radiation.water_inventory_damage)
		{
			return;
		}
		if (this.inflictInventoryRadsAction == null)
		{
			this.inflictInventoryRadsAction = new Action(this.InflictRadsFromInventory);
		}
		this.inventoryRads = radAmount;
		if (!hasRads || radAmount < 2500f)
		{
			if (base.IsInvoking(this.inflictInventoryRadsAction))
			{
				base.CancelInvoke(this.inflictInventoryRadsAction);
			}
			return;
		}
		if (!base.IsInvoking(this.inflictInventoryRadsAction))
		{
			base.InvokeRepeating(this.inflictInventoryRadsAction, 1f, 1f);
		}
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x0007FA30 File Offset: 0x0007DC30
	private void InflictRadsFromInventory()
	{
		if (!global::Radiation.water_inventory_damage)
		{
			return;
		}
		float num = this.inventoryRads * global::Radiation.MaterialToRadsRatio;
		num *= 0.05f;
		this.ApplyRadiation(num, true);
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x0007FA64 File Offset: 0x0007DC64
	public void RadioactiveLootCheck(List<global::ItemContainer> containerRefs)
	{
		this.radiationCheckContainers.Clear();
		this.radiationCheckContainers.AddRange(containerRefs);
		this.HasOpenedLoot();
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x0007FA84 File Offset: 0x0007DC84
	private void HasOpenedLoot()
	{
		if (!global::Radiation.water_loot_damage)
		{
			return;
		}
		this.hasOpenedLoot = true;
		this.CheckRadsInContainer();
		this.InflictRadsFromContainer();
		if (this.inflictRadsAction == null)
		{
			this.inflictRadsAction = new Action(this.InflictRadsFromContainer);
		}
		if (this.checkRadsAction == null)
		{
			this.checkRadsAction = new Action(this.CheckRadsInContainer);
		}
		if (!base.IsInvoking(this.checkRadsAction))
		{
			base.InvokeRepeating(this.checkRadsAction, 1f, 2500f);
		}
		if (!base.IsInvoking(this.inflictRadsAction))
		{
			base.InvokeRepeating(this.inflictRadsAction, 1f, 1f);
		}
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x0007FB28 File Offset: 0x0007DD28
	public void HasClosedLoot()
	{
		if (base.IsInvoking(this.inflictRadsAction))
		{
			base.CancelInvoke(this.inflictRadsAction);
		}
		this.hasOpenedLoot = false;
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x0007FB4C File Offset: 0x0007DD4C
	private void InflictRadsFromContainer()
	{
		if (!global::Radiation.water_loot_damage)
		{
			return;
		}
		if (!this.hasOpenedLoot)
		{
			if (base.IsInvoking(this.checkRadsAction))
			{
				base.CancelInvoke(this.checkRadsAction);
			}
			if (base.IsInvoking(this.inflictRadsAction))
			{
				base.CancelInvoke(this.inflictRadsAction);
			}
			return;
		}
		this.ApplyRadiation(this.containerRads, true);
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x0007FBAC File Offset: 0x0007DDAC
	private void CheckRadsInContainer()
	{
		if (!this.hasOpenedLoot)
		{
			return;
		}
		this.containerRads = 0f;
		foreach (global::ItemContainer itemContainer in this.radiationCheckContainers)
		{
			this.containerRads += itemContainer.GetRadioactiveMaterialInContainer() * global::Radiation.MaterialToRadsRatio;
		}
		this.containerRads *= 0.05f;
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x0007FC38 File Offset: 0x0007DE38
	public bool IsRagdolling()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Ragdolling);
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x0007FC48 File Offset: 0x0007DE48
	protected virtual bool AllowRagdoll()
	{
		return true;
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x0007FC4C File Offset: 0x0007DE4C
	public void Ragdoll(Vector3 velocityOverride = default(Vector3), bool matchPlayerGravity = true, bool flailInAir = false, bool dieOnImpact = false, global::BaseEntity initiator = null)
	{
		if (!ConVar.Physics.allowplayertempragdoll)
		{
			this.EnsureDismounted();
			return;
		}
		if (this.UsedAdminCheat(2f))
		{
			return;
		}
		if (!this.AllowRagdoll())
		{
			return;
		}
		global::BaseMountable baseMountable = this.CreateRagdoll(base.transform.position, base.transform.rotation, velocityOverride, matchPlayerGravity, flailInAir, dieOnImpact, initiator);
		this.EnsureDismounted();
		baseMountable.AttemptMount(this, false);
		if (this.mounted.Get(true) is global::BaseRagdoll)
		{
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Ragdolling, true);
		}
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x0007FCD4 File Offset: 0x0007DED4
	private global::BaseRagdoll CreateRagdoll(Vector3 position, Quaternion rotation, Vector3 velocityOverride, bool matchPlayerGravity, bool flailInAir, bool dieOnImpact, global::BaseEntity initiator)
	{
		global::BaseRagdoll baseRagdoll = global::GameManager.server.CreateEntity("assets/prefabs/player/player_temp_ragdoll.prefab", default(Vector3), default(Quaternion), true) as global::BaseRagdoll;
		baseRagdoll.transform.SetPositionAndRotation(position, rotation);
		global::Ragdoll component = baseRagdoll.GetComponent<global::Ragdoll>();
		if (component != null)
		{
			component.simOnServer = true;
		}
		baseRagdoll.InitFromPlayer(this, velocityOverride, matchPlayerGravity, flailInAir, dieOnImpact, initiator);
		baseRagdoll.Spawn();
		global::BaseMountable baseMountable = this.GetMounted();
		if (baseMountable)
		{
			baseRagdoll.gameObject.SetIgnoreCollisions(baseMountable.gameObject, true);
		}
		return baseRagdoll;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x0007FD68 File Offset: 0x0007DF68
	public override bool CanUseNetworkCache(Network.Connection connection)
	{
		return this.net == null || (connection.authLevel <= 0U && this.net.connection != connection);
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x0007FD90 File Offset: 0x0007DF90
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.HandleMountedOnLoad();
		if (global::ServerOcclusion.OcclusionEnabled && !global::ServerOcclusion.DisableNewOcclusionGroups && this.SupportsServerOcclusion())
		{
			base.OcclusionInitGroup(true);
		}
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x0007FDBC File Offset: 0x0007DFBC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		bool flag = this.net != null && this.net.connection == info.forConnection;
		bool flag2;
		if (!info.forDisk && info.forConnection.player != null)
		{
			global::BasePlayer basePlayer = info.forConnection.player as global::BasePlayer;
			if (basePlayer != null)
			{
				flag2 = basePlayer.IsAdmin;
				goto IL_5E;
			}
		}
		flag2 = false;
		IL_5E:
		bool flag3 = flag2;
		info.msg.basePlayer = Facepunch.Pool.Get<ProtoBuf.BasePlayer>();
		info.msg.basePlayer.userid = this.userID;
		info.msg.basePlayer.name = this.displayName;
		info.msg.basePlayer.playerFlags = (int)this.playerFlags;
		info.msg.basePlayer.currentTeam = this.currentTeam;
		info.msg.basePlayer.heldEntity = this.svActiveItemID;
		info.msg.basePlayer.reputation = this.reputation;
		if (!info.forDisk && this.currentGesture != null && this.currentGesture.animationType == global::GestureConfig.AnimationType.Loop)
		{
			info.msg.basePlayer.loopingGesture = this.currentGesture.gestureId;
		}
		if (this.IsConnected && (this.IsAdmin || this.IsDeveloper))
		{
			info.msg.basePlayer.skinCol = this.net.connection.info.GetFloat("global.skincol", -1f);
			info.msg.basePlayer.skinTex = this.net.connection.info.GetFloat("global.skintex", -1f);
			info.msg.basePlayer.skinMesh = this.net.connection.info.GetFloat("global.skinmesh", -1f);
		}
		else
		{
			info.msg.basePlayer.skinCol = -1f;
			info.msg.basePlayer.skinTex = -1f;
			info.msg.basePlayer.skinMesh = -1f;
		}
		info.msg.basePlayer.underwear = this.GetUnderwearSkin();
		info.msg.basePlayer.paintballColor = this.server_paintballColor;
		if (info.forDisk || flag)
		{
			info.msg.basePlayer.metabolism = this.metabolism.Save();
			info.msg.basePlayer.modifiers = null;
			if (this.modifiers != null)
			{
				info.msg.basePlayer.modifiers = this.modifiers.Save(info.forDisk);
			}
		}
		if (!info.forDisk && !flag)
		{
			info.msg.basePlayer.playerFlags &= -5;
			info.msg.basePlayer.playerFlags &= -129;
			if (info.msg.baseCombat != null && !flag3)
			{
				info.msg.baseCombat.health = 100f;
				info.msg.basePlayer.playerFlags &= -33;
			}
		}
		info.msg.basePlayer.inventory = this.inventory.Save(info.forDisk || flag);
		this.modelState.sleeping = this.IsSleeping();
		this.modelState.relaxed = this.IsRelaxed();
		this.modelState.crawling = this.IsCrawling();
		this.modelState.loading = this.IsLoadingAfterTransfer();
		info.msg.basePlayer.modelState = this.modelState.Copy();
		if (info.forDisk)
		{
			global::BaseEntity baseEntity = this.mounted.Get(base.isServer);
			if (baseEntity.IsValid())
			{
				if (baseEntity.enableSaving)
				{
					info.msg.basePlayer.mounted = this.mounted.uid;
				}
				else
				{
					global::BaseVehicle mountedVehicle = this.GetMountedVehicle();
					if (mountedVehicle.IsValid() && mountedVehicle.enableSaving)
					{
						info.msg.basePlayer.mounted = mountedVehicle.net.ID;
					}
				}
			}
			info.msg.basePlayer.respawnId = this.respawnId;
		}
		else
		{
			info.msg.basePlayer.mounted = this.mounted.uid;
		}
		if (flag)
		{
			info.msg.basePlayer.persistantData = this.PersistantPlayerInfo.Copy();
			if (!info.forDisk && this.State.missions != null)
			{
				Missions missions = info.msg.basePlayer.missions;
				if (missions != null)
				{
					missions.Dispose();
				}
				info.msg.basePlayer.missions = this.State.missions.Copy();
			}
		}
		info.msg.basePlayer.bagCount = global::SleepingBag.GetSleepingBagCount(this.userID);
		info.msg.basePlayer.shelterCount = global::LegacyShelter.GetShelterCount(this.userID);
		info.msg.basePlayer.bbsCount = global::BoatBuildingStation.GetBBSCount(this.userID);
		if (info.forDisk)
		{
			info.msg.basePlayer.loadingTimeout = this.timeUntilLoadingExpires;
			info.msg.basePlayer.currentLife = this.lifeStory;
			info.msg.basePlayer.previousLife = this.previousLifeStory;
		}
		if (!info.forDisk)
		{
			info.msg.basePlayer.clanId = this.clanId;
		}
		if (info.forDisk && this.inventory.crafting != null)
		{
			info.msg.basePlayer.itemCrafter = this.inventory.crafting.Save();
		}
		if (info.forDisk && !this.IsBot)
		{
			this.SavePlayerState();
		}
		info.msg.basePlayer.tutorialAllowance = (int)this.CurrentTutorialAllowance;
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x000803D4 File Offset: 0x0007E5D4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.basePlayer != null)
		{
			ProtoBuf.BasePlayer basePlayer = info.msg.basePlayer;
			this.userID = basePlayer.userid;
			this.UserIDString = this.userID.Get().ToString();
			if (basePlayer.name != null)
			{
				this.displayName = basePlayer.name;
			}
			global::BasePlayer.PlayerFlags playerFlags = this.playerFlags;
			this.playerFlags = (global::BasePlayer.PlayerFlags)basePlayer.playerFlags;
			this.currentTeam = basePlayer.currentTeam;
			this.reputation = basePlayer.reputation;
			if (basePlayer.modifiers != null && this.modifiers != null)
			{
				this.modifiers.Load(basePlayer.modifiers, info.fromDisk);
			}
			if (basePlayer.metabolism != null)
			{
				this.metabolism.Load(basePlayer.metabolism);
			}
			if (basePlayer.inventory != null)
			{
				this.inventory.Load(basePlayer.inventory);
			}
			if (basePlayer.modelState != null)
			{
				if (this.modelState != null)
				{
					this.modelState.ResetToPool();
					this.modelState = null;
				}
				this.modelState = basePlayer.modelState;
				basePlayer.modelState = null;
			}
			if (info.fromDisk)
			{
				this.timeUntilLoadingExpires = info.msg.basePlayer.loadingTimeout;
				if (this.timeUntilLoadingExpires > 0f)
				{
					float time = Mathf.Clamp(this.timeUntilLoadingExpires, 0f, ConVar.Nexus.loadingTimeout);
					base.Invoke(new Action(this.RemoveLoadingPlayerFlag), time);
				}
				this.lifeStory = info.msg.basePlayer.currentLife;
				if (this.lifeStory != null)
				{
					this.lifeStory.ShouldPool = false;
				}
				this.previousLifeStory = info.msg.basePlayer.previousLife;
				if (this.previousLifeStory != null)
				{
					this.previousLifeStory.ShouldPool = false;
				}
				this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Sleeping, false);
				this.StartSleeping();
				this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Connected, false);
				if (this.lifeStory == null && this.IsAlive())
				{
					this.LifeStoryStart();
				}
				this.mounted.uid = info.msg.basePlayer.mounted;
				if (this.IsWounded())
				{
					this.Die(null);
				}
				this.respawnId = info.msg.basePlayer.respawnId;
				ProtoBuf.ItemCrafter itemCrafter = info.msg.basePlayer.itemCrafter;
				if (((itemCrafter != null) ? itemCrafter.queue : null) != null)
				{
					this.inventory.crafting.Load(info.msg.basePlayer.itemCrafter);
				}
				this.server_paintballColor = info.msg.basePlayer.paintballColor;
			}
			if (!info.fromDisk)
			{
				this.clanId = info.msg.basePlayer.clanId;
			}
			this.CurrentTutorialAllowance = (global::BasePlayer.TutorialItemAllowance)info.msg.basePlayer.tutorialAllowance;
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060015EA RID: 5610 RVA: 0x000806B4 File Offset: 0x0007E8B4
	public virtual global::BaseNpc.AiStatistics.FamilyEnum Family
	{
		get
		{
			return global::BaseNpc.AiStatistics.FamilyEnum.Player;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060015EB RID: 5611 RVA: 0x000806B8 File Offset: 0x0007E8B8
	protected override float PositionTickRate
	{
		get
		{
			return -1f;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060015EC RID: 5612 RVA: 0x000806C0 File Offset: 0x0007E8C0
	// (set) Token: 0x060015ED RID: 5613 RVA: 0x000806C8 File Offset: 0x0007E8C8
	public int DebugMapMarkerIndex { get; set; }

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060015EE RID: 5614 RVA: 0x000806D4 File Offset: 0x0007E8D4
	// (set) Token: 0x060015EF RID: 5615 RVA: 0x000806DC File Offset: 0x0007E8DC
	public bool PlayHeavyLandingAnimation { get; set; }

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000806E8 File Offset: 0x0007E8E8
	// (set) Token: 0x060015F1 RID: 5617 RVA: 0x000806F0 File Offset: 0x0007E8F0
	public bool requestingReputationUpdate { get; set; }

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060015F2 RID: 5618 RVA: 0x000806FC File Offset: 0x0007E8FC
	// (set) Token: 0x060015F3 RID: 5619 RVA: 0x00080704 File Offset: 0x0007E904
	public global::ServerOcclusion.Grid Chunk { get; set; }

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060015F4 RID: 5620 RVA: 0x00080710 File Offset: 0x0007E910
	// (set) Token: 0x060015F5 RID: 5621 RVA: 0x00080718 File Offset: 0x0007E918
	public global::ServerOcclusion.SubGrid SubGrid { get; set; }

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060015F6 RID: 5622 RVA: 0x00080724 File Offset: 0x0007E924
	// (set) Token: 0x060015F7 RID: 5623 RVA: 0x0008072C File Offset: 0x0007E92C
	public Vector3? RcEntityPosition { get; private set; }

	// Token: 0x060015F8 RID: 5624 RVA: 0x00080738 File Offset: 0x0007E938
	public void SetRcEntityPosition(Vector3? pos)
	{
		this.RcEntityPosition = pos;
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00080744 File Offset: 0x0007E944
	internal override void OnParentRemoved()
	{
		if (this.IsNpc)
		{
			base.OnParentRemoved();
			return;
		}
		base.SetParent(null, true, true);
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x00080760 File Offset: 0x0007E960
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		if (oldParent != null)
		{
			this.TransformState(oldParent.transform.localToWorldMatrix);
		}
		if (newParent != null)
		{
			this.TransformState(newParent.transform.worldToLocalMatrix);
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x00080798 File Offset: 0x0007E998
	private void TransformState(Matrix4x4 matrix)
	{
		this.tickInterpolator.TransformEntries(matrix);
		if (ConVar.Server.UsePlayerUpdateJobs > 0 && this.StableIndex != -1)
		{
			global::BasePlayer.TickCache.TransformEntries(this.StableIndex, matrix);
		}
		this.tickHistory.TransformEntries(matrix);
		Vector3 euler = new Vector3(0f, matrix.rotation.eulerAngles.y, 0f);
		this.eyes.bodyRotation = Quaternion.Euler(euler) * this.eyes.bodyRotation;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x00080828 File Offset: 0x0007EA28
	public bool CanSuicide()
	{
		return this.IsAdmin || this.IsDeveloper || UnityEngine.Time.realtimeSinceStartup > this.nextSuicideTime;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x0008084C File Offset: 0x0007EA4C
	public void MarkSuicide()
	{
		this.nextSuicideTime = UnityEngine.Time.realtimeSinceStartup + 60f;
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00080860 File Offset: 0x0007EA60
	public bool CanRespawn()
	{
		return UnityEngine.Time.realtimeSinceStartup > this.nextRespawnTime;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00080870 File Offset: 0x0007EA70
	public void MarkRespawn(float nextSpawnDelay = 5f)
	{
		this.nextRespawnTime = UnityEngine.Time.realtimeSinceStartup + nextSpawnDelay;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x00080880 File Offset: 0x0007EA80
	public global::Item GetActiveItem()
	{
		if (!this.svActiveItemID.IsValid)
		{
			return null;
		}
		if (this.IsDead())
		{
			return null;
		}
		if (this.inventory == null || this.inventory.containerBelt == null)
		{
			return null;
		}
		return this.inventory.containerBelt.FindItemByUID(this.svActiveItemID);
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x000808DC File Offset: 0x0007EADC
	public void MovePosition(Vector3 newPos, bool forceUpdateTriggers = true)
	{
		base.transform.position = newPos;
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		Vector3 point = (baseEntity != null) ? baseEntity.transform.InverseTransformPoint(newPos) : newPos;
		this.tickInterpolator.Reset(point);
		if (ConVar.Server.UsePlayerUpdateJobs > 0 && this.StableIndex != -1)
		{
			global::BasePlayer.TickCache.Reset(this, point);
		}
		this.ticksPerSecond.Increment();
		this.tickHistory.AddPoint(newPos, this.tickHistoryCapacity);
		base.NetworkPositionTick();
		if ((!this.IsNpc || !this.isMounted) && forceUpdateTriggers)
		{
			base.ForceUpdateTriggers(true, true, true);
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06001602 RID: 5634 RVA: 0x00080990 File Offset: 0x0007EB90
	// (set) Token: 0x06001603 RID: 5635 RVA: 0x00080998 File Offset: 0x0007EB98
	public Vector3 estimatedVelocity { get; private set; }

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06001604 RID: 5636 RVA: 0x000809A4 File Offset: 0x0007EBA4
	public Vector3 estimatedVelocityClamped
	{
		get
		{
			return Vector3.ClampMagnitude(this.estimatedVelocity, this.GetMaxSpeed());
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06001605 RID: 5637 RVA: 0x000809B8 File Offset: 0x0007EBB8
	public float inferedSpeed
	{
		get
		{
			if (this.estimatedSpeed < 0.01f)
			{
				return 0f;
			}
			if (this.modelState.sprinting)
			{
				return 5.5f;
			}
			if (this.modelState.ducked)
			{
				return 1.7f;
			}
			return 2.8f;
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06001606 RID: 5638 RVA: 0x000809F8 File Offset: 0x0007EBF8
	public Vector3 inferedVelocity
	{
		get
		{
			return this.inferedSpeed * this.estimatedVelocity.normalized;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06001607 RID: 5639 RVA: 0x00080A20 File Offset: 0x0007EC20
	// (set) Token: 0x06001608 RID: 5640 RVA: 0x00080A28 File Offset: 0x0007EC28
	public float estimatedSpeed { get; private set; }

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06001609 RID: 5641 RVA: 0x00080A34 File Offset: 0x0007EC34
	// (set) Token: 0x0600160A RID: 5642 RVA: 0x00080A3C File Offset: 0x0007EC3C
	public float estimatedSpeed2D { get; private set; }

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x0600160B RID: 5643 RVA: 0x00080A48 File Offset: 0x0007EC48
	// (set) Token: 0x0600160C RID: 5644 RVA: 0x00080A50 File Offset: 0x0007EC50
	public int secondsConnected { get; private set; }

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x0600160D RID: 5645 RVA: 0x00080A5C File Offset: 0x0007EC5C
	// (set) Token: 0x0600160E RID: 5646 RVA: 0x00080A64 File Offset: 0x0007EC64
	public float desyncTimeRaw { get; set; }

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x0600160F RID: 5647 RVA: 0x00080A70 File Offset: 0x0007EC70
	// (set) Token: 0x06001610 RID: 5648 RVA: 0x00080A78 File Offset: 0x0007EC78
	public float desyncTimeClamped { get; set; }

	// Token: 0x06001611 RID: 5649 RVA: 0x00080A84 File Offset: 0x0007EC84
	public void OverrideViewAngles(Vector3 newAng)
	{
		this.viewAngles = newAng;
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00080A90 File Offset: 0x0007EC90
	public override void ServerInit()
	{
		this.stats = new global::PlayerStatistics(this);
		if (this.userID == 0UL)
		{
			if (!global::BasePlayer.freeBotIds.IsEmpty<ulong>())
			{
				this.userID = global::BasePlayer.freeBotIds[global::BasePlayer.freeBotIds.Count - 1];
				global::BasePlayer.freeBotIds.RemoveAt(global::BasePlayer.freeBotIds.Count - 1);
			}
			else if (global::BasePlayer.botIdCounter < 10000000UL)
			{
				ulong num = global::BasePlayer.botIdCounter;
				global::BasePlayer.botIdCounter = num + 1UL;
				this.userID = num;
			}
			else
			{
				this.userID = (ulong)((long)UnityEngine.Random.Range(0, 10000000));
				Debug.LogError("Exhausted all bot user IDs! This can cause unexpected issues");
			}
			this.UserIDString = this.userID.Get().ToString();
			this.displayName = this.UserIDString;
			global::BasePlayer.bots.Add(this);
			global::BasePlayer.botColliderWorkQueue.Add(this);
		}
		this.EnablePlayerCollider();
		this.SetPlayerRigidbodyState(!this.IsSleeping());
		base.ServerInit();
		this.eyes.bodyRotation = base.transform.rotation;
		if (global::BaseEntity.Query.Server != null)
		{
			global::BaseEntity.Query.Server.AddPlayer(this);
		}
		this.inventory.ServerInit(this);
		this.metabolism.ServerInit(this);
		if (this.modifiers != null)
		{
			this.modifiers.ServerInit(this);
		}
		if (this.recentWaveTargets != null)
		{
			this.recentWaveTargets.Clear();
		}
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00080C0C File Offset: 0x0007EE0C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::BaseEntity.Query.Server.RemovePlayer(this);
		if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
		{
			if (global::ServerOcclusion.DisableNewOcclusionGroups)
			{
				base.OcclusionOldRemoveFromOcclusion();
			}
			else if (this.unoccludedSubscribers != null)
			{
				Facepunch.Pool.FreeUnmanaged<Network.Connection>(ref this.unoccludedSubscribers);
			}
		}
		this.lastPlayerVisibility.Clear();
		if (this.inventory)
		{
			this.inventory.DoDestroy();
		}
		global::BasePlayer.sleepingPlayerList.Remove(this);
		global::BasePlayer.sleepingPlayerLookup.Remove(this.userID);
		if (this.IsBot)
		{
			global::BasePlayer.bots.Remove(this);
			global::BasePlayer.botColliderWorkQueue.Remove(this);
			global::BasePlayer.freeBotIds.Add(this.userID);
		}
		this.SavePlayerState();
		if (this.cachedPersistantPlayer != null)
		{
			Facepunch.Pool.Free<PersistantPlayer>(ref this.cachedPersistantPlayer);
		}
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x00080CF0 File Offset: 0x0007EEF0
	public void ServerUpdate(float deltaTime)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		this.LifeStoryUpdate(deltaTime, this.IsOnGround() ? this.estimatedSpeed : 0f);
		this.FinalizeTick(deltaTime);
		if (global::ServerOcclusion.OcclusionEnabled)
		{
			this.ServerUpdateOcclusion();
		}
		if (global::BaseMission.missionsenabled)
		{
			this.ServerThinkMissions(deltaTime);
		}
		this.desyncTimeRaw = Mathf.Max(this.timeSinceLastTick - deltaTime, 0f);
		this.desyncTimeClamped = Mathf.Min(this.desyncTimeRaw, ConVar.AntiHack.maxdesync);
		if (ConVar.AntiHack.terrain_protection > 0 && (long)(UnityEngine.Time.frameCount % ConVar.AntiHack.terrain_timeslice) == (long)((ulong)((uint)this.net.ID.Value) % (ulong)((long)ConVar.AntiHack.terrain_timeslice)) && !global::AntiHack.ShouldIgnore(this))
		{
			bool flag = false;
			if (global::AntiHack.IsInsideTerrain(this))
			{
				flag = true;
				global::AntiHack.AddViolation(this, global::AntiHackType.InsideTerrain, ConVar.AntiHack.terrain_penalty, null);
			}
			else if (ConVar.AntiHack.terrain_check_geometry && global::AntiHack.IsInsideMesh(this.eyes.position))
			{
				flag = true;
				global::AntiHack.AddViolation(this, global::AntiHackType.InsideGeometry, ConVar.AntiHack.terrain_penalty, null);
				global::AntiHack.Log(this, global::AntiHackType.InsideGeometry, "Seems to be clipped inside " + global::AntiHack.isInsideRayHit.collider.name, true);
			}
			if (flag && ConVar.AntiHack.terrain_kill)
			{
				Facepunch.Rust.Analytics.Azure.OnTerrainHackViolation(this);
				base.Hurt(1000f, Rust.DamageType.Suicide, this, false);
				return;
			}
		}
		float serverTickInterval = ConVar.Player.serverTickInterval;
		if (UnityEngine.Time.realtimeSinceStartupAsDouble < this.lastPlayerTick + (double)serverTickInterval)
		{
			return;
		}
		if (this.lastPlayerTick < UnityEngine.Time.realtimeSinceStartupAsDouble - (double)(serverTickInterval * 100f))
		{
			this.lastPlayerTick = UnityEngine.Time.realtimeSinceStartupAsDouble - (double)UnityEngine.Random.Range(0f, serverTickInterval);
		}
		while (this.lastPlayerTick < UnityEngine.Time.realtimeSinceStartupAsDouble)
		{
			this.lastPlayerTick += (double)serverTickInterval;
		}
		if (this.IsConnected)
		{
			this.ConnectedPlayerUpdate(serverTickInterval);
		}
		if (!this.IsNpc)
		{
			this.TickPings();
		}
		using (TimeWarning.New("HeldEntityServerCycle", 0))
		{
			this.HeldEntityServerTick();
		}
		if (this.HasPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute) && UnityEngine.Time.realtimeSinceStartup > this.nextMuteCheckTime)
		{
			this.nextMuteCheckTime = UnityEngine.Time.realtimeSinceStartup + 60f;
			if (this.State.chatMuteExpiryTimestamp > 0.0 && (double)DateTimeOffset.UtcNow.ToUnixTimeSeconds() > this.State.chatMuteExpiryTimestamp)
			{
				this.State.chatMuted = false;
				this.State.chatMuteExpiryTimestamp = 0.0;
				this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, false);
				this.ChatMessage("You have been unmuted");
			}
		}
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x00080F80 File Offset: 0x0007F180
	internal static bool ServerUpdateParallel(float deltaTime, global::PlayerCache playerCache)
	{
		global::BasePlayer.OcclusionCanUseFrameCache = false;
		if (ConVar.Server.EmergencyDisablePlayerJobs && !global::BasePlayer.ValidatePlayerCache(playerCache))
		{
			return false;
		}
		playerCache.UpdateTransformAccessArray(global::BasePlayer.PlayerTransformsAccess);
		if (ConVar.Server.EmergencyDisablePlayerJobs && !global::BasePlayer.ValidateTransformCache(playerCache))
		{
			return false;
		}
		if (!Network.Net.sv.IsConnected())
		{
			return true;
		}
		global::BasePlayer.CachePlayerTransforms(playerCache.Players);
		global::BasePlayer.LifeStoryUpdate(playerCache, deltaTime);
		NativeList<int> nativeList = new NativeList<int>(playerCache.Count, Allocator.Temp);
		global::BasePlayer.FinalizeTickParallel(playerCache, deltaTime, nativeList);
		if (global::BaseMission.missionsenabled)
		{
			global::BasePlayer.ServerThinkMissionsParallel(playerCache, deltaTime);
		}
		if (ConVar.AntiHack.terrain_protection > 0)
		{
			global::AntiHack.ValidateAgainstTerrain(playerCache);
		}
		global::BasePlayer.FilterInvalidPlayers(nativeList, playerCache.Players);
		float serverTickInterval = ConVar.Player.serverTickInterval;
		global::BasePlayer.ConnectedPlayersUpdate(playerCache.Players, nativeList.AsReadOnly(), deltaTime, serverTickInterval);
		global::BasePlayer.FilterInvalidPlayers(nativeList, playerCache.Players);
		global::BasePlayer.ServerUpdatePlayerTickMisc(playerCache.Players, nativeList.AsReadOnly());
		global::BasePlayer.ServerUpdatePlayerMutes(playerCache);
		nativeList.Dispose();
		return true;
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x0008106C File Offset: 0x0007F26C
	public unsafe static void FilterInvalidPlayers(NativeList<int> indices, ReadOnlySpan<global::BasePlayer> players)
	{
		int num = 0;
		for (int i = 0; i < indices.Length; i++)
		{
			int num2 = indices[i];
			if (!(*players[num2]).IsRealNull())
			{
				indices[num++] = num2;
			}
		}
		if (num < indices.Length)
		{
			indices.ResizeUninitialized(num);
		}
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x000810C8 File Offset: 0x0007F2C8
	private static void CachePlayerTransforms(ReadOnlySpan<global::BasePlayer> players)
	{
		ref global::BasePlayer.PlayerLocalPos.Expand(players.Length, NativeArrayOptions.UninitializedMemory, true, false);
		ref global::BasePlayer.PlayerPos.Expand(players.Length, NativeArrayOptions.UninitializedMemory, true, false);
		ref global::BasePlayer.PlayerLocalRots.Expand(players.Length, NativeArrayOptions.UninitializedMemory, true, false);
		ref global::BasePlayer.PlayerRots.Expand(players.Length, NativeArrayOptions.UninitializedMemory, true, false);
		BasePlayerJobs.RecacheTransforms recacheTransforms = new BasePlayerJobs.RecacheTransforms
		{
			LocalPos = global::BasePlayer.PlayerLocalPos,
			Pos = global::BasePlayer.PlayerPos,
			LocalRots = global::BasePlayer.PlayerLocalRots,
			Rots = global::BasePlayer.PlayerRots
		};
		ref recacheTransforms.RunReadOnlyByRef(global::BasePlayer.PlayerTransformsAccess);
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x0008116C File Offset: 0x0007F36C
	private static void ServerUpdatePlayerMutes(global::PlayerCache playerCache)
	{
		using (TimeWarning.New("UpdatePlayerMutes", 0))
		{
			float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				if (basePlayer.HasPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute) && realtimeSinceStartup > basePlayer.nextMuteCheckTime)
				{
					basePlayer.nextMuteCheckTime = realtimeSinceStartup + 60f;
					if (basePlayer.State.chatMuteExpiryTimestamp > 0.0 && (double)num > basePlayer.State.chatMuteExpiryTimestamp)
					{
						basePlayer.State.chatMuted = false;
						basePlayer.State.chatMuteExpiryTimestamp = 0.0;
						basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, false);
						basePlayer.ChatMessage("You have been unmuted");
					}
				}
			}
		}
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x00081284 File Offset: 0x0007F484
	private unsafe static void ServerUpdatePlayerTickMisc(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices)
	{
		using (TimeWarning.New("ServerUpdatePlayerTickMisc", 0))
		{
			foreach (int index in indices)
			{
				global::BasePlayer basePlayer = *players[index];
				if (!basePlayer.IsNpc)
				{
					using (TimeWarning.New("TickPings", 0))
					{
						basePlayer.TickPings();
					}
				}
				using (TimeWarning.New("HeldEntityServerCycle", 0))
				{
					basePlayer.HeldEntityServerTick();
				}
			}
		}
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x0008135C File Offset: 0x0007F55C
	private static void GatherPlayersToUpdate(global::PlayerCache playerCache, float deltaTime, NativeList<int> indices)
	{
		using (TimeWarning.New("GatherPlayersToUpdate", 0))
		{
			double realtimeSinceStartupAsDouble = UnityEngine.Time.realtimeSinceStartupAsDouble;
			float serverTickInterval = ConVar.Player.serverTickInterval;
			float maxdesync = ConVar.AntiHack.maxdesync;
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				basePlayer.desyncTimeRaw = Mathf.Max(basePlayer.timeSinceLastTick - deltaTime, 0f);
				basePlayer.desyncTimeClamped = Mathf.Min(basePlayer.desyncTimeRaw, maxdesync);
				if (realtimeSinceStartupAsDouble >= basePlayer.lastPlayerTick + (double)serverTickInterval)
				{
					if (basePlayer.lastPlayerTick < realtimeSinceStartupAsDouble - (double)(serverTickInterval * 100f))
					{
						basePlayer.lastPlayerTick = realtimeSinceStartupAsDouble - (double)UnityEngine.Random.Range(0f, serverTickInterval);
					}
					while (basePlayer.lastPlayerTick < realtimeSinceStartupAsDouble)
					{
						basePlayer.lastPlayerTick += (double)serverTickInterval;
					}
					indices.AddNoResize(basePlayer.StableIndex);
				}
			}
		}
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x00081478 File Offset: 0x0007F678
	private void ServerUpdateBots(float deltaTime)
	{
		this.RefreshColliderSize(false);
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x00081484 File Offset: 0x0007F684
	private void ConnectedPlayerUpdate(float deltaTime)
	{
		if (this.IsReceivingSnapshot)
		{
			this.net.UpdateSubscriptions(int.MaxValue, int.MaxValue);
		}
		else if (UnityEngine.Time.realtimeSinceStartup > this.lastSubscriptionTick + ConVar.Server.entitybatchtime && this.net.UpdateSubscriptions(ConVar.Server.entitybatchsize * 2, ConVar.Server.entitybatchsize))
		{
			this.lastSubscriptionTick = UnityEngine.Time.realtimeSinceStartup;
		}
		this.SendEntityUpdate();
		if (this.IsReceivingSnapshot)
		{
			if (this.SnapshotQueue.Length == 0 && global::EACServer.IsAuthenticated(this.net.connection))
			{
				this.EnterGame();
			}
			return;
		}
		if (this.IsAlive())
		{
			this.metabolism.ServerUpdate(this, deltaTime);
			if (this.modifiers != null && !this.IsReceivingSnapshot)
			{
				this.modifiers.ServerUpdate(this);
			}
			if (this.InSafeZone() || this.InHostileWarningZone())
			{
				float num = 0f;
				global::HeldEntity heldEntity = this.GetHeldEntity();
				if (heldEntity && heldEntity.hostile)
				{
					num = deltaTime;
				}
				if (num == 0f)
				{
					this.MarkWeaponDrawnDuration(0f);
				}
				else
				{
					this.AddWeaponDrawnDuration(num);
				}
				if (this.weaponDrawnDuration >= 8f)
				{
					this.MarkHostileFor(30f);
				}
			}
			else
			{
				this.MarkWeaponDrawnDuration(0f);
			}
			if (this.PlayHeavyLandingAnimation && !this.modelState.mounted && this.modelState.onground && global::Parachute.LandingAnimations)
			{
				this.Server_StartGesture(global::GestureCollection.HeavyLandingId);
				this.PlayHeavyLandingAnimation = false;
			}
			if (this.timeSinceLastTick > (float)ConVar.Server.playertimeout)
			{
				this.lastTickTime = 0f;
				this.Kick("Unresponsive", true);
				return;
			}
		}
		if (this.stallProtectionTime > 0f)
		{
			this.stallProtectionTime -= UnityEngine.Time.deltaTime;
		}
		int num2 = (int)this.net.connection.GetSecondsConnected();
		int num3 = num2 - this.secondsConnected;
		if (num3 > 0)
		{
			this.stats.Add("time", num3, global::Stats.Server);
			this.secondsConnected = num2;
		}
		if (this.IsLoadingAfterTransfer())
		{
			Debug.LogWarning("Force removing loading flag for player (sanity check failed)", this);
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, false);
		}
		if (this.State != null)
		{
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, this.State.chatMuted);
		}
		this.RefreshColliderSize(false);
		this.SendModelState(false);
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x000816CC File Offset: 0x0007F8CC
	private unsafe static void ConnectedPlayersUpdate(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices, float deltaTime, float tickDeltaTime)
	{
		using (TimeWarning.New("ConnectedPlayersUpdate", 0))
		{
			global::BasePlayer.SendEntityUpdates(players, indices);
			foreach (int index in indices)
			{
				global::BasePlayer basePlayer = *players[index];
				if (basePlayer.IsReceivingSnapshot)
				{
					if (basePlayer.SnapshotQueue.Length == 0 && global::EACServer.IsAuthenticated(basePlayer.net.connection))
					{
						basePlayer.EnterGame();
					}
				}
				else
				{
					if (basePlayer.IsAlive())
					{
						basePlayer.metabolism.ServerUpdate(basePlayer, tickDeltaTime);
						if (basePlayer.modifiers != null)
						{
							basePlayer.modifiers.ServerUpdate(basePlayer);
						}
						if (basePlayer.InSafeZone() || basePlayer.InHostileWarningZone())
						{
							float num = 0f;
							global::HeldEntity heldEntity = basePlayer.GetHeldEntity();
							if (heldEntity && heldEntity.hostile)
							{
								num = tickDeltaTime;
							}
							if (num == 0f)
							{
								basePlayer.MarkWeaponDrawnDuration(0f);
							}
							else
							{
								basePlayer.AddWeaponDrawnDuration(num);
							}
							if (basePlayer.weaponDrawnDuration >= 8f)
							{
								basePlayer.MarkHostileFor(30f);
							}
						}
						else
						{
							basePlayer.MarkWeaponDrawnDuration(0f);
						}
						if (basePlayer.PlayHeavyLandingAnimation && !basePlayer.modelState.mounted && basePlayer.modelState.onground && global::Parachute.LandingAnimations)
						{
							basePlayer.Server_StartGesture(global::GestureCollection.HeavyLandingId);
							basePlayer.PlayHeavyLandingAnimation = false;
						}
						if (basePlayer.timeSinceLastTick > (float)ConVar.Server.playertimeout)
						{
							basePlayer.lastTickTime = 0f;
							basePlayer.Kick("Unresponsive", true);
							continue;
						}
					}
					if (basePlayer.stallProtectionTime > 0f)
					{
						basePlayer.stallProtectionTime -= deltaTime;
					}
					int num2 = (int)basePlayer.net.connection.GetSecondsConnected();
					int num3 = num2 - basePlayer.secondsConnected;
					if (num3 > 0)
					{
						basePlayer.stats.Add("time", num3, global::Stats.Server);
						basePlayer.secondsConnected = num2;
					}
					if (basePlayer.IsLoadingAfterTransfer())
					{
						Debug.LogWarning("Force removing loading flag for player (sanity check failed)", basePlayer);
						basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, false);
					}
					if (basePlayer.State != null)
					{
						basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, basePlayer.State.chatMuted);
					}
					basePlayer.RefreshColliderSize(false);
					basePlayer.SendModelState(false);
				}
			}
		}
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00081950 File Offset: 0x0007FB50
	private unsafe static void UpdateSubscriptions(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices)
	{
		using (TimeWarning.New("UpdateSubscriptions", 0))
		{
			foreach (int index in indices)
			{
				global::BasePlayer basePlayer = *players[index];
				Debug.Assert(basePlayer.IsConnected);
				if (basePlayer.IsReceivingSnapshot)
				{
					basePlayer.net.UpdateSubscriptions(int.MaxValue, int.MaxValue);
				}
				else if (UnityEngine.Time.realtimeSinceStartup > basePlayer.lastSubscriptionTick + ConVar.Server.entitybatchtime && basePlayer.net.UpdateSubscriptions(ConVar.Server.entitybatchsize * 2, ConVar.Server.entitybatchsize))
				{
					basePlayer.lastSubscriptionTick = UnityEngine.Time.realtimeSinceStartup;
				}
			}
		}
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00081A28 File Offset: 0x0007FC28
	internal void EnterGame()
	{
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot, false);
		bool flag = false;
		if (this.IsLoadingAfterTransfer())
		{
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, false);
			this.EndSleeping();
			flag = true;
		}
		if (base.IsTransferProtected())
		{
			global::BaseVehicle vehicleParent = this.GetVehicleParent();
			if (vehicleParent == null || vehicleParent.ShouldDisableTransferProtectionOnLoad(this))
			{
				this.DisableTransferProtection();
				flag = true;
			}
		}
		if (flag)
		{
			base.SendNetworkUpdateImmediate();
		}
		base.ClientRPC(global::RpcTarget.Player("FinishLoading", this));
		base.Invoke(new Action(this.DelayedTeamUpdate), 1f);
		if (this.State.IsSaveStale())
		{
			this.State.protocol = 281;
			this.State.seed = global::World.Seed;
			this.State.saveCreatedTime = Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime);
			Debug.Log("PlayerState was from old protocol or different seed, or not from a loaded save. Clearing player state");
			this.WipeMissions(true);
			this.OnFogOfWarStale();
		}
		else
		{
			this.LoadMissions(this.State.missions);
			this.MissionsDirty(true);
		}
		double num = this.State.unHostileTimestamp - TimeEx.currentTimestamp;
		if (num > 0.0)
		{
			base.ClientRPC(global::RpcTarget.Player("SetHostileLength", this), (float)num);
		}
		if (base.IsTransferProtected() && base.TransferProtectionRemaining > 0f)
		{
			base.ClientRPC(global::RpcTarget.Player("SetTransferProtectionDuration", this), base.TransferProtectionRemaining);
		}
		if ((ConVar.Server.deepSeaFogofwar || ConVar.Server.fogofwar) && !this.hasSentFogOfWar)
		{
			if (this.State.fogImageNetId != this.net.ID && this.State.fogImageNetId.Value != 0UL)
			{
				global::FileStorage.server.ReassignEntityId(this.State.fogImageNetId, this.net.ID);
			}
			this.State.fogImageNetId = this.net.ID;
			this.hasSentFogOfWar = true;
			this.SendFogImagesToClient();
		}
		if (this.modifiers != null)
		{
			this.modifiers.ResetTicking();
		}
		if (this.net != null)
		{
			global::EACServer.OnFinishLoading(this.net.connection);
		}
		Debug.Log(string.Format("{0} has spawned", this));
		if ((ConVar.Demo.recordlistmode == 0) ? ConVar.Demo.recordlist.Contains(this.UserIDString) : (!ConVar.Demo.recordlist.Contains(this.UserIDString)))
		{
			this.StartDemoRecording();
		}
		this.SendClientPetLink();
		base.ClientRPC(global::RpcTarget.Player("ForceViewAnglesTo", this), base.transform.forward);
		this.HandleTutorialOnGameEnter();
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00081CAC File Offset: 0x0007FEAC
	private void HandleTutorialOnGameEnter()
	{
		if (global::TutorialIsland.ShouldPlayerResumeTutorial(this) && global::TutorialIsland.RestoreOrCreateIslandForPlayer(this, false) == null)
		{
			this.ClearTutorial();
			base.Hurt(999999f);
			this.ClearTutorial_PostDeath();
		}
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x00081CDC File Offset: 0x0007FEDC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void ClientKeepConnectionAlive(global::BaseEntity.RPCMessage msg)
	{
		this.lastTickTime = UnityEngine.Time.time;
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x00081CEC File Offset: 0x0007FEEC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void ClientLoadingComplete(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00081CF0 File Offset: 0x0007FEF0
	public void PlayerInit(Network.Connection c)
	{
		using (TimeWarning.New("PlayerInit", 10))
		{
			base.CancelInvoke(new Action(base.KillMessage));
			base.CancelInvoke(new Action(this.OfflineMetabolism));
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Connected, true);
			global::BasePlayer.activePlayerList.Add(this);
			global::BasePlayer.activePlayerLookup[c.userid] = this;
			if (ConVar.Server.UsePlayerUpdateJobs > 0)
			{
				global::BasePlayer.PlayerCache.Add(this);
				global::BasePlayer.TickCache.Expand(global::BasePlayer.PlayerCache.Players.Length);
			}
			global::BasePlayer.bots.Remove(this);
			global::BasePlayer.botColliderWorkQueue.Remove(this);
			this.userID = c.userid;
			this.UserIDString = this.userID.Get().ToString();
			this.displayName = c.username;
			c.player = this;
			this.secondsConnected = 0;
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(this.userID);
			this.currentTeam = ((playerTeam != null) ? playerTeam.teamID : 0UL);
			SingletonComponent<global::ServerMgr>.Instance.persistance.SetPlayerName(this.userID, this.displayName);
			Vector3 position = base.transform.position;
			this.tickInterpolator.Reset(position);
			if (ConVar.Server.UsePlayerUpdateJobs > 0)
			{
				global::BasePlayer.TickCache.Reset(this, position);
			}
			this.tickHistory.Reset(position);
			this.eyeHistory.Clear();
			this.lastTickTime = 0f;
			this.lastInputTime = 0f;
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot, true);
			this.stats.Init();
			base.InvokeRandomized(new Action(this.StatSave), UnityEngine.Random.Range(5f, 10f), 30f, UnityEngine.Random.Range(0f, 6f));
			this.previousLifeStory = SingletonComponent<global::ServerMgr>.Instance.persistance.GetLastLifeStory(this.userID);
			if (this.previousLifeStory != null && this.previousLifeStory.wipeId != global::SaveRestore.WipeId)
			{
				this.previousLifeStory = null;
			}
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, c.authLevel > 0U);
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsDeveloper, global::DeveloperList.IsDeveloper(this));
			if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion() && !global::ServerOcclusion.DisableNewOcclusionGroups)
			{
				base.OcclusionInitGroup(false);
			}
			if (this.IsDead() && this.net.SwitchGroup(global::BaseNetworkable.LimboNetworkGroup))
			{
				base.SendNetworkGroupChange();
			}
			this.net.OnConnected(c);
			this.net.StartSubscriber();
			if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion() && global::ServerOcclusion.DisableNewOcclusionGroups)
			{
				base.OcclusionTransitionNetGroup(this.net.group, this.net.group);
			}
			base.SendAsSnapshot(this.net.connection, true);
			global::GlobalNetworkHandler.server.StartSendingSnapshot(this);
			base.ClientRPC(global::RpcTarget.Player("StartLoading", this));
			if (global::BaseGameMode.GetActiveGameMode(true))
			{
				global::BaseGameMode.GetActiveGameMode(true).OnPlayerConnected(this);
			}
			if (this.net != null)
			{
				global::EACServer.OnStartLoading(this.net.connection);
			}
			Interface.CallHook("IOnPlayerConnected", this);
			if (this.IsAdmin)
			{
				if (ConVar.AntiHack.noclip_protection <= 0)
				{
					this.ChatMessage("antihack.noclip_protection is disabled!");
				}
				if (ConVar.AntiHack.speedhack_protection <= 0)
				{
					this.ChatMessage("antihack.speedhack_protection is disabled!");
				}
				if (ConVar.AntiHack.flyhack_protection <= 0)
				{
					this.ChatMessage("antihack.flyhack_protection is disabled!");
				}
				if (ConVar.AntiHack.projectile_protection <= 0)
				{
					this.ChatMessage("antihack.projectile_protection is disabled!");
				}
				if (ConVar.AntiHack.melee_protection <= 0)
				{
					this.ChatMessage("antihack.melee_protection is disabled!");
				}
				if (ConVar.AntiHack.eye_protection <= 0)
				{
					this.ChatMessage("antihack.eye_protection is disabled!");
				}
				this.Command("debug.setinvis_ui", new object[]
				{
					this.isInvisible
				});
				if (this.isInvisible)
				{
					global::BasePlayer.invisPlayers.Add(this);
				}
			}
			this.inventory.crafting.SendToOwner();
			if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.OceanPatrolFar != null)
			{
				this.SendCargoPatrolPath();
			}
			ulong num;
			string arg;
			ulong arg2;
			if (this.currentTeam == 0UL && global::RelationshipManager.ServerInstance.HasPendingInvite(this.userID, out num) && global::RelationshipManager.ServerInstance.GetTeamLeaderInfo(num, out arg, out arg2))
			{
				base.ClientRPC(global::RpcTarget.Player("CLIENT_PendingInvite", this), arg, arg2, num);
			}
			this.requestingReputationUpdate = true;
		}
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00082178 File Offset: 0x00080378
	public void StatSave()
	{
		if (this.stats != null)
		{
			this.stats.Save(false);
		}
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x00082190 File Offset: 0x00080390
	public void SendDeathInformation()
	{
		base.ClientRPC(global::RpcTarget.Player("OnDied", this));
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x000821A4 File Offset: 0x000803A4
	public void SendRespawnOptions()
	{
		if (global::NexusServer.Started && global::ZoneController.Instance.CanRespawnAcrossZones(this))
		{
			this.<SendRespawnOptions>g__CollectExternalAndSend|572_0();
			return;
		}
		List<RespawnInformation.SpawnOptions> list = Facepunch.Pool.Get<List<RespawnInformation.SpawnOptions>>();
		global::BasePlayer.GetRespawnOptionsForPlayer(list, this.userID);
		Interface.CallHook("OnRespawnInformationGiven", this, list);
		this.<SendRespawnOptions>g__SendToPlayer|572_1(list, false);
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x000821F8 File Offset: 0x000803F8
	public static void GetRespawnOptionsForPlayer(List<RespawnInformation.SpawnOptions> spawnOptions, ulong userID)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(userID);
		using (PooledList<global::SleepingBag> pooledList = global::SleepingBag.FindForPlayer(userID, true))
		{
			foreach (global::SleepingBag sleepingBag in pooledList)
			{
				global::StaticRespawnArea staticRespawnArea = sleepingBag as global::StaticRespawnArea;
				if ((staticRespawnArea == null || staticRespawnArea.IsAuthed(userID)) && (!(basePlayer != null) || basePlayer.IsInTutorial == sleepingBag.IsTutorialBag))
				{
					RespawnInformation.SpawnOptions spawnOptions2 = Facepunch.Pool.Get<RespawnInformation.SpawnOptions>();
					spawnOptions2.id = sleepingBag.net.ID;
					spawnOptions2.name = sleepingBag.niceName;
					spawnOptions2.worldPosition = sleepingBag.transform.position;
					spawnOptions2.type = (sleepingBag.isStatic ? RespawnInformation.SpawnOptions.RespawnType.Static : sleepingBag.RespawnType);
					spawnOptions2.unlockSeconds = sleepingBag.GetUnlockSeconds(userID);
					spawnOptions2.respawnState = sleepingBag.GetRespawnState(userID);
					spawnOptions2.mobile = sleepingBag.IsMobile();
					spawnOptions2.corpse = sleepingBag.HasFlag(global::BaseEntity.Flags.Reserved14);
					spawnOptions.Add(spawnOptions2);
				}
			}
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00082330 File Offset: 0x00080530
	public bool HasRespawnOptions()
	{
		List<RespawnInformation.SpawnOptions> list = Facepunch.Pool.Get<List<RespawnInformation.SpawnOptions>>();
		global::BasePlayer.GetRespawnOptionsForPlayer(list, this.userID);
		bool result = list.Count > 0;
		Facepunch.Pool.Free<RespawnInformation.SpawnOptions>(ref list, true);
		return result;
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00082368 File Offset: 0x00080568
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void RequestRespawnInformation(global::BaseEntity.RPCMessage msg)
	{
		this.SendRespawnOptions();
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x0600162A RID: 5674 RVA: 0x00082370 File Offset: 0x00080570
	public float secondsSleeping
	{
		get
		{
			if (this.sleepStartTime == -1f || !this.IsSleeping())
			{
				return 0f;
			}
			return UnityEngine.Time.time - this.sleepStartTime;
		}
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x0008239C File Offset: 0x0008059C
	public void ScheduledDeath()
	{
		PlayerLifeStory.DeathInfo deathInfo = Facepunch.Pool.Get<PlayerLifeStory.DeathInfo>();
		deathInfo.attackerName = "safezone";
		base.Kill(global::BaseNetworkable.DestroyMode.None);
		this.lifeStory.deathInfo = deathInfo;
		this.lifeStory.timeDied = (uint)Epoch.Current;
		this.LifeStoryEnd();
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x000823E4 File Offset: 0x000805E4
	public virtual void StartSleeping()
	{
		if (this.IsSleeping())
		{
			return;
		}
		Interface.CallHook("OnPlayerSleep", this);
		if (this.IsRestrained)
		{
			this.inventory.SetLockedByRestraint(false);
		}
		if (this.InSafeZone() && !base.IsInvoking(new Action(this.ScheduledDeath)))
		{
			base.Invoke(new Action(this.ScheduledDeath), global::NPCAutoTurret.sleeperhostiledelay);
		}
		global::BaseMountable baseMountable = this.GetMounted();
		if (baseMountable != null && !this.AllowSleeperMounting(baseMountable))
		{
			this.EnsureDismounted();
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Sleeping, true);
		this.sleepStartTime = UnityEngine.Time.time;
		global::BasePlayer.sleepingPlayerList.TryAdd(this);
		global::BasePlayer.sleepingPlayerLookup[this.userID] = this;
		global::BasePlayer.bots.Remove(this);
		global::BasePlayer.botColliderWorkQueue.Remove(this);
		base.CancelInvoke(new Action(this.InventoryUpdate));
		base.CancelInvoke(new Action(this.TeamUpdate));
		base.CancelInvoke(new Action(this.UpdateClanLastSeen));
		this.inventory.loot.Clear();
		this.inventory.containerMain.OnChanged();
		this.inventory.containerBelt.OnChanged();
		this.inventory.containerWear.OnChanged();
		this.EnablePlayerCollider();
		if (!this.IsLoadingAfterTransfer())
		{
			this.RemovePlayerRigidbody();
			this.TurnOffAllLights();
		}
		this.SetServerFall(true);
		this.RunOfflineMetabolism(true);
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00082558 File Offset: 0x00080758
	private void TurnOffAllLights()
	{
		this.LightToggle(false);
		global::HeldEntity heldEntity = this.GetHeldEntity();
		if (heldEntity != null)
		{
			global::TorchWeapon component = heldEntity.GetComponent<global::TorchWeapon>();
			if (component != null)
			{
				component.SetIsOn(false);
			}
		}
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00082594 File Offset: 0x00080794
	private void OnPhysicsNeighbourChanged()
	{
		if (this.IsSleeping() || this.IsIncapacitated())
		{
			base.Invoke(new Action(this.DelayedServerFall), 0.05f);
		}
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x000825C0 File Offset: 0x000807C0
	private void DelayedServerFall()
	{
		this.SetServerFall(true);
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x000825CC File Offset: 0x000807CC
	public void SetServerFall(bool wantsOn)
	{
		if (wantsOn && ConVar.Server.playerserverfall)
		{
			if (!base.IsInvoking(new Action(this.ServerFall)))
			{
				this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ServerFall, true);
				this.lastFallTime = UnityEngine.Time.time - this.fallTickRate;
				base.InvokeRandomized(new Action(this.ServerFall), 0f, this.fallTickRate, this.fallTickRate * 0.1f);
				this.fallVelocity = this.estimatedVelocity.y;
				return;
			}
		}
		else
		{
			base.CancelInvoke(new Action(this.ServerFall));
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ServerFall, false);
		}
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x00082670 File Offset: 0x00080870
	public void ServerFall()
	{
		if (this.IsDead() || base.HasParent() || (!this.IsIncapacitated() && !this.IsSleeping()))
		{
			this.SetServerFall(false);
			return;
		}
		float num = UnityEngine.Time.time - this.lastFallTime;
		this.lastFallTime = UnityEngine.Time.time;
		float radius = global::BasePlayer.GetRadius();
		float num2 = global::BasePlayer.GetHeight(true) * 0.5f;
		float num3 = 2.5f;
		float num4 = 0.5f;
		this.fallVelocity += UnityEngine.Physics.gravity.y * num3 * num4 * num;
		float num5 = Mathf.Abs(this.fallVelocity * num);
		Vector3 origin = base.transform.position + Vector3.up * (radius + num2);
		Vector3 position = base.transform.position;
		Vector3 vector = base.transform.position;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(origin, radius, Vector3.down, out raycastHit, num5 + num2, 1537286401, QueryTriggerInteraction.Ignore))
		{
			this.SetServerFall(false);
			if (raycastHit.distance > num2)
			{
				vector += Vector3.down * (raycastHit.distance - num2);
			}
			this.ApplyFallDamageFromVelocity(this.fallVelocity);
			this.UpdateEstimatedVelocity(vector, vector, num);
			this.fallVelocity = 0f;
		}
		else if (UnityEngine.Physics.Raycast(origin, Vector3.down, out raycastHit, num5 + radius + num2, 1537286401, QueryTriggerInteraction.Ignore))
		{
			this.SetServerFall(false);
			if (raycastHit.distance > num2 - radius)
			{
				vector += Vector3.down * (raycastHit.distance - num2 - radius);
			}
			this.ApplyFallDamageFromVelocity(this.fallVelocity);
			this.UpdateEstimatedVelocity(vector, vector, num);
			this.fallVelocity = 0f;
		}
		else
		{
			vector += Vector3.down * num5;
			this.UpdateEstimatedVelocity(position, vector, num);
			if (global::WaterLevel.Test(vector, true, true, this) || global::AntiHack.TestInsideTerrain(vector))
			{
				this.SetServerFall(false);
			}
		}
		this.MovePosition(vector, false);
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x00082868 File Offset: 0x00080A68
	public void RunOfflineMetabolism(bool state)
	{
		if (state)
		{
			base.InvokeRandomized(new Action(this.OfflineMetabolism), ConVar.Server.metabolismtick, ConVar.Server.metabolismtick, ConVar.Server.metabolismtick / 10f);
			return;
		}
		base.CancelInvoke(new Action(this.OfflineMetabolism));
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x000828A8 File Offset: 0x00080AA8
	private void OfflineMetabolism()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		this.inventory.containerWear.OnCycle(ConVar.Server.metabolismtick);
		this.metabolism.ServerUpdate(this, ConVar.Server.metabolismtick);
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x000828DC File Offset: 0x00080ADC
	public void DelayedRigidbodyDisable()
	{
		this.RemovePlayerRigidbody();
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x000828E4 File Offset: 0x00080AE4
	public virtual void EndSleeping()
	{
		if (!this.IsSleeping())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerSleepEnd", this) != null)
		{
			return;
		}
		if (this.IsRestrained)
		{
			this.inventory.SetLockedByRestraint(true);
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Sleeping, false);
		this.sleepStartTime = -1f;
		global::BasePlayer.sleepingPlayerList.Remove(this);
		global::BasePlayer.sleepingPlayerLookup.Remove(this.userID);
		if (this.userID < 10000000UL && !global::BasePlayer.bots.Contains(this))
		{
			global::BasePlayer.bots.Add(this);
			global::BasePlayer.botColliderWorkQueue.Add(this);
		}
		base.CancelInvoke(new Action(this.ScheduledDeath));
		base.InvokeRepeating(new Action(this.InventoryUpdate), 1f, 0.1f * UnityEngine.Random.Range(0.99f, 1.01f));
		if (global::RelationshipManager.TeamsEnabled())
		{
			base.InvokeRandomized(new Action(this.TeamUpdate), 1f, 4f, 1f);
		}
		base.InvokeRandomized(new Action(this.UpdateClanLastSeen), 300f, 300f, 60f);
		this.EnablePlayerCollider();
		this.RefreshColliderSize(true);
		this.AddPlayerRigidbody();
		this.SetServerFall(false);
		this.RunOfflineMetabolism(false);
		if (base.HasParent())
		{
			base.SetParent(null, true, false);
			base.RemoveFromTriggers();
			base.ForceUpdateTriggers(true, true, true);
		}
		this.inventory.containerMain.OnChanged();
		this.inventory.containerBelt.OnChanged();
		this.inventory.containerWear.OnChanged();
		Interface.CallHook("OnPlayerSleepEnded", this);
		global::EACServer.LogPlayerSpawn(this);
		if (this.TotalPingCount > 0)
		{
			this.SendPingsToClient();
		}
		if (global::TutorialIsland.ShouldPlayerBeAskedToStartTutorial(this))
		{
			base.ClientRPC(global::RpcTarget.Player("PromptToStartTutorial", this));
		}
		Collider collider;
		if (global::AntiHack.TestNoClipping(this, base.transform.position, base.transform.position, global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin), ConVar.AntiHack.noclip_backtracking, out collider, false, null, false, false))
		{
			this.ForceCastNoClip(1f);
		}
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x00082AFC File Offset: 0x00080CFC
	public virtual void EndLooting()
	{
		if (this.inventory.loot)
		{
			this.inventory.loot.Clear();
		}
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x00082B20 File Offset: 0x00080D20
	public virtual void OnDisconnected()
	{
		this.startTutorialCooldown = 0f;
		this.stats.Save(true);
		this.EndLooting();
		this.ClearDesigningAIEntity();
		this.Server_CancelGesture();
		if (this.IsAlive() || this.IsSleeping())
		{
			this.UpdateActiveItem(default(ItemId));
			this.StartSleeping();
		}
		else
		{
			base.Invoke(new Action(base.KillMessage), 0f);
		}
		if (this.isInvisible)
		{
			global::BasePlayer.invisPlayers.Remove(this);
		}
		global::BasePlayer.activePlayerList.Remove(this);
		global::BasePlayer.activePlayerLookup.Remove(this.userID);
		if (ConVar.Server.UsePlayerUpdateJobs > 0 && this.StableIndex != -1)
		{
			global::BasePlayer.PlayerCache.Remove(this);
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Connected, false);
		this.StopDemoRecording();
		if (this.net != null)
		{
			if (global::ServerOcclusion.OcclusionEnabled && !global::ServerOcclusion.DisableNewOcclusionGroups && this.SupportsServerOcclusion())
			{
				base.OcclusionOnDisconnect();
			}
			this.net.OnDisconnected();
		}
		this.ResetAntiHack();
		this.RefreshColliderSize(true);
		if (global::BaseGameMode.GetActiveGameMode(true))
		{
			global::BaseGameMode.GetActiveGameMode(true).OnPlayerDisconnected(this);
		}
		global::BaseMission.PlayerDisconnected(this);
		global::ClanManager serverInstance = global::ClanManager.ServerInstance;
		if (this.clanId != 0L && serverInstance != null)
		{
			serverInstance.ClanMemberConnectionsChanged(this.clanId);
		}
		this.hasSentFogOfWar = false;
		this.UpdateClanLastSeen();
		this.DropSpectators();
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x00082C8C File Offset: 0x00080E8C
	private void InventoryUpdate()
	{
		if (this.IsConnected && !this.IsDead())
		{
			this.inventory.ServerUpdate(0.1f);
		}
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x00082CB0 File Offset: 0x00080EB0
	public void ApplyFallDamageFromVelocity(float velocity)
	{
		if (this.IsGod())
		{
			return;
		}
		float num = Mathf.InverseLerp(-15f, -100f, velocity);
		if (num == 0f)
		{
			return;
		}
		if (Interface.CallHook("OnPlayerLand", this, num) != null)
		{
			return;
		}
		float num2 = (this.modifiers != null) ? Mathf.Clamp01(1f - this.modifiers.GetValue(global::Modifier.ModifierType.Clotting, 0f)) : 1f;
		this.metabolism.bleeding.Add(num * 0.5f * num2);
		float num3 = num * 500f;
		Facepunch.Rust.Analytics.Azure.OnFallDamage(this, velocity, num3);
		base.Hurt(num3, Rust.DamageType.Fall, null, true);
		if (num3 > 20f && this.fallDamageEffect.isValid && !this.isInvisible)
		{
			global::Effect.server.Run(this.fallDamageEffect.resourcePath, base.transform.position, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		Interface.CallHook("OnPlayerLanded", this, num);
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00082DB0 File Offset: 0x00080FB0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void OnPlayerLanded(global::BaseEntity.RPCMessage msg)
	{
		float num = msg.read.Float();
		if (float.IsNaN(num) || float.IsInfinity(num))
		{
			return;
		}
		if (!ConVar.AntiHack.serverside_fall_damage)
		{
			this.ApplyFallDamageFromVelocity(num);
			this.fallVelocity = 0f;
		}
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x00082DF4 File Offset: 0x00080FF4
	public void SendGlobalSnapshot()
	{
		using (TimeWarning.New("SendGlobalSnapshot", 10))
		{
			this.EnterVisibility(global::BaseNetworkable.GlobalNetworkGroup);
		}
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x00082E38 File Offset: 0x00081038
	public void SendFullSnapshot()
	{
		using (TimeWarning.New("SendFullSnapshot", 0))
		{
			foreach (Group group in this.net.subscriber.subscribed)
			{
				if (group.ID != 0U)
				{
					this.EnterVisibility(group);
				}
			}
		}
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x00082EC0 File Offset: 0x000810C0
	public override void OnNetworkGroupLeave(Group group)
	{
		base.OnNetworkGroupLeave(group);
		this.LeaveVisibility(group);
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x00082ED0 File Offset: 0x000810D0
	private void LeaveVisibility(Group group)
	{
		global::ServerMgr.OnLeaveVisibility(this.net.connection, group);
		this.ClearEntityQueue(group);
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00082EEC File Offset: 0x000810EC
	public override void OnNetworkGroupEnter(Group group)
	{
		base.OnNetworkGroupEnter(group);
		this.EnterVisibility(group);
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x00082EFC File Offset: 0x000810FC
	private void EnterVisibility(Group group)
	{
		global::ServerMgr.OnEnterVisibility(this.net.connection, group);
		this.SendSnapshots(group.networkables);
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x00082F1C File Offset: 0x0008111C
	public void CheckDeathCondition(global::HitInfo info = null)
	{
		Assert.IsTrue(base.isServer, "CheckDeathCondition called on client!");
		if (this.IsSpectating())
		{
			return;
		}
		if (this.IsDead())
		{
			return;
		}
		if (this.metabolism.ShouldDie())
		{
			this.Die(info);
		}
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00082F54 File Offset: 0x00081154
	public virtual global::BaseCorpse CreateCorpse(global::BasePlayer.PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List<global::TriggerBase> triggersOnDeath, bool forceServerSide = false)
	{
		if (Interface.CallHook("OnPlayerCorpseSpawn", this) != null)
		{
			return null;
		}
		using (TimeWarning.New("Create corpse", 0))
		{
			string strCorpsePrefab;
			if (ConVar.Physics.serversideragdolls || forceServerSide)
			{
				strCorpsePrefab = "assets/prefabs/player/player_corpse_new.prefab";
			}
			else
			{
				strCorpsePrefab = "assets/prefabs/player/player_corpse.prefab";
			}
			bool flag = false;
			if (ConVar.Global.cinematicGingerbreadCorpses)
			{
				foreach (global::Item item in this.inventory.containerWear.itemList)
				{
					global::ItemCorpseOverride itemCorpseOverride;
					if (item != null && item.info.TryGetComponent<global::ItemCorpseOverride>(out itemCorpseOverride))
					{
						strCorpsePrefab = ((global::BasePlayer.<CreateCorpse>g__GetFloatBasedOnUserID|605_0(this.userID, 4332UL) > 0.5f) ? itemCorpseOverride.FemaleCorpse.resourcePath : itemCorpseOverride.MaleCorpse.resourcePath);
						flag = itemCorpseOverride.BlockWearableCopy;
						break;
					}
				}
			}
			global::PlayerCorpse playerCorpse = base.DropCorpse(strCorpsePrefab, posOnDeath, rotOnDeath, flagsOnDeath, this.modelState) as global::PlayerCorpse;
			if (playerCorpse)
			{
				playerCorpse.SetFlag(global::BaseEntity.Flags.Reserved5, this.HasPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash), false, true);
				if (!flag)
				{
					playerCorpse.TakeFrom(this, this.inventory.containerMain, this.inventory.containerWear, this.inventory.containerBelt);
				}
				playerCorpse.playerName = this.displayName;
				playerCorpse.streamerName = RandomUsernames.Get(this.userID);
				playerCorpse.playerSteamID = this.userID;
				playerCorpse.underwearSkin = this.GetUnderwearSkin();
				playerCorpse.paintballColor = this.server_paintballColor;
				if (!triggersOnDeath.IsNullOrEmpty<global::TriggerBase>())
				{
					foreach (global::TriggerBase triggerBase in triggersOnDeath)
					{
						global::TriggerParent triggerParent = triggerBase as global::TriggerParent;
						if (triggerParent != null)
						{
							triggerParent.ForceParentEarly(playerCorpse);
						}
					}
				}
				playerCorpse.Spawn();
				playerCorpse.TakeChildren(this);
				global::ResourceDispenser component = playerCorpse.GetComponent<global::ResourceDispenser>();
				int num = 2;
				if (this.lifeStory != null)
				{
					num += Mathf.Clamp(Mathf.FloorToInt(this.lifeStory.secondsAlive / 180f), 0, 20);
				}
				component.containedItems.Add(new global::ItemAmount(global::ItemManager.FindItemDefinition("fat.animal"), (float)num));
				Interface.CallHook("OnPlayerCorpseSpawned", this, playerCorpse);
				return playerCorpse;
			}
		}
		return null;
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x000831F4 File Offset: 0x000813F4
	public override void OnDied(global::HitInfo info)
	{
		global::BasePlayer.PlayerFlags flagsOnDeath = this.playerFlags;
		Vector3 position = base.transform.position;
		List<global::TriggerBase> list = Facepunch.Pool.Get<List<global::TriggerBase>>();
		if (this.triggers != null)
		{
			foreach (global::TriggerBase triggerBase in this.triggers)
			{
				if (triggerBase != null)
				{
					list.Add(triggerBase);
				}
			}
		}
		global::BaseMountable baseMountable = this.GetMounted();
		Vector3 b = Vector3.zero;
		Quaternion rotOnDeath;
		if (baseMountable.IsValid())
		{
			rotOnDeath = baseMountable.mountAnchor.rotation;
			b = baseMountable.GetMountRagdollVelocity(this);
		}
		else
		{
			rotOnDeath = Quaternion.Euler(base.transform.eulerAngles.x, this.eyes.bodyRotation.eulerAngles.y, base.transform.eulerAngles.z);
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Unused2, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Unused1, false);
		this.RemoveReceiveTickListenersOnDeath();
		this.EnsureDismounted();
		this.EndSleeping();
		this.EndLooting();
		this.stats.Add("deaths", 1, global::Stats.All);
		if (info != null && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc && !this.IsNpc)
		{
			global::RelationshipManager.ServerInstance.SetSeen(info.InitiatorPlayer, this);
			global::RelationshipManager.ServerInstance.SetSeen(this, info.InitiatorPlayer);
			global::RelationshipManager.ServerInstance.SetRelationship(this, info.InitiatorPlayer, global::RelationshipManager.RelationshipType.Enemy, 1, false);
			this.HandleClanPlayerKilled(info.InitiatorPlayer);
		}
		if (global::BaseGameMode.GetActiveGameMode(true))
		{
			global::BasePlayer instigator = (info == null) ? null : info.InitiatorPlayer;
			global::BaseGameMode.GetActiveGameMode(true).OnPlayerDeath(instigator, this, info);
		}
		this.inventory.DropBackpackOnDeath(false);
		this.DisablePlayerCollider();
		this.RemovePlayerRigidbody();
		List<global::BasePlayer> list2 = Facepunch.Pool.Get<List<global::BasePlayer>>();
		if (this.IsIncapacitated())
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (basePlayer != null && basePlayer.inventory != null && basePlayer.inventory.loot != null && basePlayer.inventory.loot.entitySource == this)
				{
					list2.Add(basePlayer);
				}
			}
		}
		bool flag = this.IsWounded();
		this.StopWounded(null);
		if (this.inventory.crafting != null)
		{
			this.inventory.crafting.CancelAll();
		}
		global::EACServer.LogPlayerDespawn(this);
		bool flag2 = this.eyes.HeadRay().direction.y > 0.8f;
		bool flag3 = false;
		if (flag2)
		{
			Vector3 direction = -this.eyes.MovementForward();
			RaycastHit raycastHit;
			if (global::GamePhysics.Trace(new Ray(this.eyes.position, direction), 0f, out raycastHit, 1f, 2097152, QueryTriggerInteraction.UseGlobal, null))
			{
				flag3 = true;
			}
		}
		if (!this.wantsSpectate)
		{
			global::BaseCorpse baseCorpse = this.CreateCorpse(flagsOnDeath, position, rotOnDeath, list, flag2 && flag3);
			if (baseCorpse != null)
			{
				if (baseCorpse.CorpseIsRagdoll && baseMountable != null)
				{
					global::BaseVehicle baseVehicle = baseMountable.VehicleParent();
					if (baseVehicle != null && baseVehicle.mountedPlayerRagdolls == global::BaseVehicle.RagdollMode.FallThrough)
					{
						baseCorpse.gameObject.SetIgnoreCollisions(baseVehicle.gameObject, true);
					}
				}
				if (info != null)
				{
					Rigidbody component = baseCorpse.GetComponent<Rigidbody>();
					if (component != null)
					{
						float d = baseCorpse.CorpseIsRagdoll ? 5f : 1f;
						Vector3 a = (info.attackNormal + Vector3.up * 0.5f).normalized * d;
						component.AddForce(a + b, ForceMode.VelocityChange);
					}
				}
				global::PlayerCorpse playerCorpse = baseCorpse as global::PlayerCorpse;
				if (playerCorpse != null && playerCorpse.containers != null)
				{
					foreach (global::BasePlayer basePlayer2 in list2)
					{
						if (!(basePlayer2 == null))
						{
							basePlayer2.inventory.loot.StartLootingEntity(playerCorpse, true);
							foreach (global::ItemContainer itemContainer in playerCorpse.containers)
							{
								if (itemContainer != null)
								{
									basePlayer2.inventory.loot.AddContainer(itemContainer);
								}
							}
							basePlayer2.inventory.loot.SendImmediate();
						}
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list2);
		this.inventory.Strip();
		global::BasePlayer.DeathBlow deathBlow;
		if (flag && this.lastDamage == Rust.DamageType.Suicide && this.cachedNonSuicideHit.IsValid)
		{
			deathBlow = this.cachedNonSuicideHit;
			global::BasePlayer.DeathBlow.Reset(ref this.cachedNonSuicideHit);
			this.lastDamage = info.damageTypes.GetMajorityDamageType();
		}
		else
		{
			global::BasePlayer.DeathBlow.From(info, out deathBlow);
		}
		if (this.lastDamage == Rust.DamageType.Fall)
		{
			this.stats.Add("death_fall", 1, global::Stats.Steam);
		}
		string message;
		string msg;
		if (info != null)
		{
			if (info.Initiator)
			{
				if (info.Initiator == this)
				{
					message = string.Concat(new string[]
					{
						this.ToString(),
						" was killed by ",
						this.lastDamage.ToString(),
						" at ",
						base.transform.position.ToString()
					});
					msg = "You died: killed by " + this.lastDamage.ToString();
					if (this.lastDamage == Rust.DamageType.Suicide)
					{
						this.stats.Add("death_suicide", 1, global::Stats.All);
					}
					else
					{
						this.stats.Add("death_selfinflicted", 1, global::Stats.Steam);
					}
				}
				else if (info.Initiator is global::BasePlayer)
				{
					global::BasePlayer basePlayer3 = info.Initiator.ToPlayer();
					message = string.Concat(new string[]
					{
						this.ToString(),
						" was killed by ",
						basePlayer3.ToString(),
						" at ",
						base.transform.position.ToString()
					});
					msg = string.Concat(new string[]
					{
						"You died: killed by ",
						basePlayer3.displayName,
						" (",
						basePlayer3.userID.Get().ToString(),
						")"
					});
					basePlayer3.stats.Add("kill_player", 1, global::Stats.All);
					basePlayer3.LifeStoryKill(this);
					this.OnKilledByPlayer(basePlayer3);
					if (this.lastDamage == Rust.DamageType.Fun_Water)
					{
						basePlayer3.GiveAchievement("SUMMER_LIQUIDATOR", false);
						global::LiquidWeapon liquidWeapon = basePlayer3.GetHeldEntity() as global::LiquidWeapon;
						if (liquidWeapon != null && liquidWeapon.RequiresPumping && liquidWeapon.PressureFraction <= liquidWeapon.MinimumPressureFraction)
						{
							basePlayer3.GiveAchievement("SUMMER_NO_PRESSURE", false);
						}
					}
					else if (GameInfo.HasAchievements && this.lastDamage == Rust.DamageType.Explosion && info.WeaponPrefab != null && info.WeaponPrefab.ShortPrefabName.Contains("mlrs") && basePlayer3 != null)
					{
						basePlayer3.stats.Add("mlrs_kills", 1, global::Stats.All);
						basePlayer3.stats.Save(true);
					}
					Facepunch.Rust.Analytics.Azure.OnPlayerDeath(this, basePlayer3);
				}
				else
				{
					message = string.Concat(new string[]
					{
						this.ToString(),
						" was killed by ",
						info.Initiator.ShortPrefabName,
						" (",
						info.Initiator.Categorize(),
						") at ",
						base.transform.position.ToString()
					});
					msg = "You died: killed by " + info.Initiator.Categorize();
					this.stats.Add("death_" + info.Initiator.Categorize(), 1, global::Stats.Steam);
				}
			}
			else if (this.lastDamage == Rust.DamageType.Fall)
			{
				message = this.ToString() + " was killed by fall at " + base.transform.position.ToString();
				msg = "You died: killed by fall";
			}
			else
			{
				message = string.Concat(new string[]
				{
					this.ToString(),
					" was killed by ",
					info.damageTypes.GetMajorityDamageType().ToString(),
					" at ",
					base.transform.position.ToString()
				});
				msg = "You died: " + info.damageTypes.GetMajorityDamageType().ToString();
			}
		}
		else
		{
			message = this.ToString() + " died (" + this.lastDamage.ToString() + ")";
			msg = "You died: " + this.lastDamage.ToString();
		}
		using (TimeWarning.New("LogMessage", 0))
		{
			DebugEx.Log(message, StackTraceLogType.None);
			this.ConsoleMessage(msg);
		}
		if (this.net.connection == null && ((info != null) ? info.Initiator : null) != null && info.Initiator != this)
		{
			CompanionServer.Util.SendDeathNotification(this, info.Initiator);
		}
		base.SendNetworkUpdateImmediate();
		this.LifeStoryLogDeath(deathBlow, this.lastDamage);
		this.Server_LogDeathMarker(base.transform.position);
		this.LifeStoryEnd();
		if (this.net.connection == null)
		{
			base.Invoke(new Action(base.KillMessage), 0f);
		}
		else
		{
			this.SendRespawnOptions();
			this.SendDeathInformation();
			this.stats.Save(false);
		}
		this.PlayerInjureState = this.GetInjureState();
		Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref list);
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x00083C2C File Offset: 0x00081E2C
	public void RespawnAt(Vector3 position, Quaternion rotation, global::BaseEntity spawnPointEntity = null)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode && !activeGameMode.CanPlayerRespawn(this))
		{
			return;
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Wounded, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Incapacitated, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Unused2, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Unused1, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot, true);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash, false);
		this.respawnId = Guid.NewGuid().ToString("N");
		global::ServerPerformance.spawns += 1UL;
		Vector3 position2 = base.transform.position;
		base.SetParent(null, true, false);
		base.transform.SetPositionAndRotation(position, rotation);
		this.tickInterpolator.Reset(position);
		if (ConVar.Server.UsePlayerUpdateJobs > 0 && this.StableIndex != -1)
		{
			global::BasePlayer.TickCache.Reset(this, position);
		}
		this.tickHistory.Reset(position);
		this.eyeHistory.Clear();
		base.ForceUpdateTriggers(true, true, true);
		this.estimatedVelocity = Vector3.zero;
		this.estimatedSpeed = 0f;
		this.estimatedSpeed2D = 0f;
		this.lastTickTime = 0f;
		this.lastStallTime = 0f;
		this.StopWounded(null);
		this.ResetWoundingVars();
		this.StopSpectating();
		this.UpdateNetworkGroup();
		this.EnablePlayerCollider();
		this.RemovePlayerRigidbody();
		this.StartSleeping();
		this.LifeStoryStart();
		this.metabolism.Reset();
		if (this.modifiers != null)
		{
			if (ConVar.Player.keepteaondeath)
			{
				this.modifiers.RemoveAllExceptFromSource(global::Modifier.ModifierSource.Tea);
			}
			else
			{
				this.modifiers.RemoveAll();
			}
		}
		this.InitializeHealth(this.StartHealth(), this.StartMaxHealth());
		bool flag = false;
		if (ConVar.Server.respawnWithLoadout)
		{
			string infoString = this.GetInfoString("client.respawnloadout", string.Empty);
			ConVar.Inventory.SavedLoadout savedLoadout;
			if (!string.IsNullOrEmpty(infoString) && ConVar.Inventory.LoadLoadout(infoString, out savedLoadout))
			{
				savedLoadout.LoadItemsOnTo(this);
				flag = true;
			}
		}
		if (!flag)
		{
			this.inventory.GiveDefaultItems();
		}
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.Player("StartLoading", this));
		if (ConVar.DeepSea.enabled && global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
		{
			bool flag2 = global::DeepSeaManager.IsInsideDeepSea(position2);
			bool flag3 = global::DeepSeaManager.IsInsideDeepSea(position);
			if (flag2 != flag3)
			{
				global::PointEntity<global::DeepSeaManager>.ServerInstance.ClientRPC(global::RpcTarget.Player("CLIENT_PlayerEnterOrLeaveDeepSea", this), flag3);
			}
		}
		Facepunch.Rust.Analytics.Azure.OnPlayerRespawned(this, spawnPointEntity);
		if (activeGameMode)
		{
			global::BaseGameMode.GetActiveGameMode(true).OnPlayerRespawn(this);
		}
		if (this.IsConnected)
		{
			global::EACServer.OnStartLoading(this.net.connection);
		}
		Interface.CallHook("OnPlayerRespawned", this);
		this.ProcessMissionEvent(global::BaseMission.MissionEventType.RESPAWN, 0, 0f);
		this.PlayerInjureState = this.GetInjureState();
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x00083EC4 File Offset: 0x000820C4
	public void Respawn()
	{
		global::BasePlayer.SpawnPoint spawnPoint = global::ServerMgr.FindSpawnPoint(this, 0UL);
		if (ConVar.Server.respawnAtDeathPosition && this.ServerCurrentDeathNote != null)
		{
			spawnPoint.pos = this.ServerCurrentDeathNote.worldPosition;
		}
		object obj = Interface.CallHook("OnPlayerRespawn", this, spawnPoint);
		if (obj is global::BasePlayer.SpawnPoint)
		{
			spawnPoint = (global::BasePlayer.SpawnPoint)obj;
		}
		this.RespawnAt(spawnPoint.pos, spawnPoint.rot, null);
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00083F2C File Offset: 0x0008212C
	public bool IsImmortalTo(global::HitInfo info)
	{
		if (this.IsGod())
		{
			return true;
		}
		if (this.WoundingCausingImmortality(info))
		{
			return true;
		}
		global::BaseVehicle mountedVehicle = this.GetMountedVehicle();
		if (mountedVehicle != null && mountedVehicle.ignoreDamageFromOutside)
		{
			global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
			if (initiatorPlayer != null && initiatorPlayer.GetMountedVehicle() != mountedVehicle)
			{
				return true;
			}
		}
		if (this.IsInTutorial)
		{
			info.InitiatorPlayer != this;
			return false;
		}
		return false;
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x00083FA0 File Offset: 0x000821A0
	public float TimeAlive()
	{
		return this.lifeStory.secondsAlive;
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x00083FB0 File Offset: 0x000821B0
	public override void Hurt(global::HitInfo info)
	{
		if (this.IsDead())
		{
			return;
		}
		if (base.IsTransferProtected())
		{
			return;
		}
		if (this.IsImmortalTo(info) && info.damageTypes.Total() >= 0f)
		{
			return;
		}
		if (Interface.CallHook("IOnBasePlayerHurt", this, info) != null)
		{
			return;
		}
		bool wasWounded = this.IsWounded();
		if (ConVar.Server.pve && !this.IsNpc && info.Initiator && info.Initiator is global::BasePlayer && info.Initiator != this)
		{
			(info.Initiator as global::BasePlayer).Hurt(info.damageTypes.Total(), Rust.DamageType.Generic, null, true);
			return;
		}
		if (info.damageTypes.Has(Rust.DamageType.Fun_Water))
		{
			bool flag = true;
			global::Item activeItem = this.GetActiveItem();
			if (activeItem != null && (activeItem.info.shortname == "gun.water" || activeItem.info.shortname == "pistol.water"))
			{
				float value = this.metabolism.wetness.value;
				this.metabolism.wetness.Add(ConVar.Server.funWaterWetnessGain);
				bool flag2 = this.metabolism.wetness.value >= ConVar.Server.funWaterDamageThreshold;
				flag = !flag2;
				if (info.InitiatorPlayer != null)
				{
					if (flag2 && value < ConVar.Server.funWaterDamageThreshold)
					{
						info.InitiatorPlayer.GiveAchievement("SUMMER_SOAKED", false);
					}
					if (this.metabolism.radiation_level.Fraction() > 0.2f && !string.IsNullOrEmpty("SUMMER_RADICAL"))
					{
						info.InitiatorPlayer.GiveAchievement("SUMMER_RADICAL", false);
					}
				}
			}
			if (flag)
			{
				info.damageTypes.Scale(Rust.DamageType.Fun_Water, 0f);
			}
		}
		if (info.damageTypes.Has(Rust.DamageType.BeeSting))
		{
			float num = Mathf.Abs(this.timeSinceLastStung - UnityEngine.Time.time);
			float amount;
			if (num < 2f)
			{
				amount = Mathf.Lerp(0.2f, 0.05f, Mathf.Exp(-num * 1.5f));
			}
			else
			{
				amount = 1f;
				this.timeSinceLastStung = UnityEngine.Time.time;
			}
			info.damageTypes.ScaleAll(amount);
			if (this.baseProtection.Get(Rust.DamageType.BeeSting) > 0f)
			{
				info.damageTypes.ScaleAll(0f);
			}
		}
		if (info.damageTypes.Get(Rust.DamageType.Drowned) > 5f && this.drownEffect.isValid)
		{
			global::Effect.server.Run(this.drownEffect.resourcePath, this, global::StringPool.Get("head"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (this.modifiers != null)
		{
			if (info.damageTypes.Has(Rust.DamageType.Radiation))
			{
				info.damageTypes.Scale(Rust.DamageType.Radiation, 1f - Mathf.Clamp01(this.modifiers.GetValue(global::Modifier.ModifierType.Radiation_Resistance, 0f)));
			}
			if (info.damageTypes.Has(Rust.DamageType.RadiationExposure))
			{
				info.damageTypes.Scale(Rust.DamageType.RadiationExposure, 1f - Mathf.Clamp01(this.modifiers.GetValue(global::Modifier.ModifierType.Radiation_Exposure_Resistance, 0f)));
			}
		}
		this.metabolism.pending_health.Subtract(info.damageTypes.Total() * 10f);
		global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
		if (initiatorPlayer && initiatorPlayer != this)
		{
			if (initiatorPlayer.InSafeZone() || this.InSafeZone())
			{
				initiatorPlayer.MarkHostileFor(300f);
			}
			if (initiatorPlayer.InSafeZone() && !initiatorPlayer.IsNpc)
			{
				info.damageTypes.ScaleAll(0f);
				return;
			}
			if (initiatorPlayer.IsNpc && initiatorPlayer.Family == global::BaseNpc.AiStatistics.FamilyEnum.Murderer && info.damageTypes.Get(Rust.DamageType.Explosion) > 0f)
			{
				info.damageTypes.ScaleAll(ConVar.Halloween.scarecrow_beancan_vs_player_dmg_modifier);
			}
		}
		if (initiatorPlayer != null && !initiatorPlayer.IsNpc && !this.IsNpc)
		{
			float num2 = 1f / Mathf.Max(float.MinValue, ConVar.Server.pvp_ttk_global);
			float num3 = 1f / Mathf.Max(float.MinValue, ConVar.Server.pvp_ttk_bullet);
			float num4 = 1f / Mathf.Max(float.MinValue, ConVar.Server.pvp_ttk_melee);
			if (num2 != 1f)
			{
				info.damageTypes.ScaleAll(num2);
			}
			if (num3 != 1f)
			{
				info.damageTypes.Scale(Rust.DamageType.Bullet, num3);
			}
			if (num4 != 1f)
			{
				info.damageTypes.Scale(Rust.DamageType.Slash, num4);
				info.damageTypes.Scale(Rust.DamageType.Blunt, num4);
				info.damageTypes.Scale(Rust.DamageType.Stab, num4);
			}
		}
		base.Hurt(info);
		if (global::BaseGameMode.GetActiveGameMode(true))
		{
			global::BasePlayer instigator = (info == null) ? null : info.InitiatorPlayer;
			global::BaseGameMode.GetActiveGameMode(true).OnPlayerHurt(instigator, this, info);
		}
		if (this.IsRestrained && info.damageTypes.GetMajorityDamageType().InterruptsRestraintMinigame())
		{
			global::Handcuffs handcuffs = this.GetHeldEntity() as global::Handcuffs;
			if (handcuffs != null)
			{
				handcuffs.InterruptUnlockMiniGame(true);
			}
		}
		global::EACServer.LogPlayerTakeDamage(this, info, wasWounded);
		this.PlayerInjureState = this.GetInjureState();
		this.metabolism.SendChangesToClient();
		if (info.PointStart != Vector3.zero && (info.damageTypes.Total() >= 0f || this.IsGod()))
		{
			int arg = (int)info.damageTypes.GetMajorityDamageType();
			if (info.Weapon != null && info.damageTypes.Has(Rust.DamageType.Bullet))
			{
				global::BaseProjectile component = info.Weapon.GetComponent<global::BaseProjectile>();
				if (component != null && component.IsSilenced())
				{
					arg = 12;
				}
			}
			base.ClientRPC(global::RpcTarget.PlayerAndSpectators("DirectionalDamage", this), info.PointStart, arg, Mathf.CeilToInt(info.damageTypes.Total()));
			if (info.damageTypes.Has(Rust.DamageType.BeeSting) && UnityEngine.Time.time > this.timeSinceLastStungRPC + 2f)
			{
				base.ClientRPC(global::RpcTarget.Player("OnStungByBees", this));
				this.timeSinceLastStungRPC = UnityEngine.Time.time;
			}
		}
		global::BasePlayer.DeathBlow.From(info, out this.cachedNonSuicideHit);
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x000845BC File Offset: 0x000827BC
	public override void Heal(float amount)
	{
		if (this.IsCrawling())
		{
			float health = base.health;
			base.Heal(amount);
			this.healingWhileCrawling += base.health - health;
		}
		else
		{
			base.Heal(amount);
		}
		this.ProcessMissionEvent(global::BaseMission.MissionEventType.HEAL, 0, amount);
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x0600164A RID: 5706 RVA: 0x00084608 File Offset: 0x00082808
	public static IEnumerable<global::BasePlayer> allPlayerList
	{
		get
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.sleepingPlayerList)
			{
				yield return basePlayer;
			}
			ListHashSet<global::BasePlayer>.Enumerator enumerator = default(ListHashSet<global::BasePlayer>.Enumerator);
			foreach (global::BasePlayer basePlayer2 in global::BasePlayer.activePlayerList)
			{
				yield return basePlayer2;
			}
			enumerator = default(ListHashSet<global::BasePlayer>.Enumerator);
			yield break;
			yield break;
		}
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x00084614 File Offset: 0x00082814
	public static global::BasePlayer FindBot(ulong userId)
	{
		foreach (global::BasePlayer basePlayer in global::BasePlayer.bots)
		{
			if (basePlayer.userID == userId)
			{
				return basePlayer;
			}
		}
		return global::BasePlayer.FindBotClosestMatch(userId.ToString());
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00084680 File Offset: 0x00082880
	public static global::BasePlayer FindBotClosestMatch(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		foreach (global::BasePlayer basePlayer in global::BasePlayer.bots)
		{
			if (basePlayer.displayName.Contains(name))
			{
				return basePlayer;
			}
		}
		return null;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x000846EC File Offset: 0x000828EC
	public static global::BasePlayer FindByID(ulong userID)
	{
		global::BasePlayer result;
		using (TimeWarning.New("BasePlayer.FindByID", 0))
		{
			global::BasePlayer basePlayer;
			global::BasePlayer.activePlayerLookup.TryGetValue(userID, out basePlayer);
			result = basePlayer;
		}
		return result;
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00084734 File Offset: 0x00082934
	public static bool TryFindByID(ulong userID, out global::BasePlayer basePlayer)
	{
		basePlayer = global::BasePlayer.FindByID(userID);
		return basePlayer != null;
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x00084748 File Offset: 0x00082948
	public static global::BasePlayer FindSleeping(ulong userID)
	{
		global::BasePlayer result;
		using (TimeWarning.New("BasePlayer.FindSleeping", 0))
		{
			global::BasePlayer basePlayer;
			global::BasePlayer.sleepingPlayerLookup.TryGetValue(userID, out basePlayer);
			result = basePlayer;
		}
		return result;
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00084790 File Offset: 0x00082990
	public static global::BasePlayer FindAwakeOrSleepingByID(ulong userID)
	{
		if (userID == 0UL)
		{
			return null;
		}
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(userID);
		if (!(basePlayer != null))
		{
			return global::BasePlayer.FindSleeping(userID);
		}
		return basePlayer;
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x000847BC File Offset: 0x000829BC
	public void Command(string strCommand, params object[] arguments)
	{
		if (this.IsBot)
		{
			this.BotCommand(strCommand, arguments);
		}
		if (this.net.connection == null)
		{
			return;
		}
		global::ConsoleNetwork.SendClientCommand(this.net.connection, strCommand, arguments);
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x000847F0 File Offset: 0x000829F0
	private void BotCommand(string strCommand, params object[] arguments)
	{
		ConsoleSystem.Option server = ConsoleSystem.Option.Server;
		server.Connection = new Network.Connection
		{
			player = this
		};
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsDeveloper, true);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, true);
		ConsoleSystem.Run(server, strCommand, arguments);
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x00084834 File Offset: 0x00082A34
	public override void OnInvalidPosition()
	{
		if (this.IsDead())
		{
			return;
		}
		this.Die(null);
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00084848 File Offset: 0x00082A48
	public static global::BasePlayer FindByNameOrIP(string strNameOrIDOrIP, IEnumerable<global::BasePlayer> list)
	{
		global::BasePlayer basePlayer = list.FirstOrDefault((global::BasePlayer x) => x.displayName.StartsWith(strNameOrIDOrIP, StringComparison.CurrentCultureIgnoreCase));
		if (basePlayer)
		{
			return basePlayer;
		}
		global::BasePlayer basePlayer2 = list.FirstOrDefault((global::BasePlayer x) => x.net != null && x.net.connection != null && x.net.connection.ipaddress == strNameOrIDOrIP);
		if (basePlayer2)
		{
			return basePlayer2;
		}
		return null;
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000848A0 File Offset: 0x00082AA0
	public static global::BasePlayer Find(string strNameOrIDOrIP)
	{
		ulong num;
		if (ulong.TryParse(strNameOrIDOrIP, out num))
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(num);
			if (basePlayer != null)
			{
				return basePlayer;
			}
		}
		return global::BasePlayer.FindByNameOrIP(strNameOrIDOrIP, global::BasePlayer.activePlayerList);
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x000848D4 File Offset: 0x00082AD4
	public static global::BasePlayer FindSleeping(string strNameOrIDOrIP)
	{
		ulong num;
		if (ulong.TryParse(strNameOrIDOrIP, out num))
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindSleeping(num);
			if (basePlayer != null)
			{
				return basePlayer;
			}
		}
		return global::BasePlayer.FindByNameOrIP(strNameOrIDOrIP, global::BasePlayer.sleepingPlayerList);
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00084908 File Offset: 0x00082B08
	public static global::BasePlayer FindAwakeOrSleeping(string strNameOrIDOrIP)
	{
		ulong num;
		if (ulong.TryParse(strNameOrIDOrIP, out num))
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(num);
			if (basePlayer != null)
			{
				return basePlayer;
			}
			global::BasePlayer basePlayer2 = global::BasePlayer.FindSleeping(num);
			if (basePlayer2 != null)
			{
				return basePlayer2;
			}
		}
		return global::BasePlayer.FindByNameOrIP(strNameOrIDOrIP, global::BasePlayer.allPlayerList);
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00084950 File Offset: 0x00082B50
	public void SendConsoleCommand(string command, params object[] obj)
	{
		global::ConsoleNetwork.SendClientCommand(this.net.connection, command, obj);
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00084964 File Offset: 0x00082B64
	public void UpdateRadiation(float fAmount)
	{
		this.metabolism.radiation_level.Increase(fAmount);
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00084978 File Offset: 0x00082B78
	public override float RadiationExposureFraction()
	{
		float num = Mathf.Clamp(this.baseProtection.amounts[17], -1f, global::Radiation.MaxExposureProtection);
		return 1f - num;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000849AC File Offset: 0x00082BAC
	public override float RadiationProtection()
	{
		return Mathf.Clamp(this.baseProtection.amounts[17], -1f, global::Radiation.MaxExposureProtection) * 100f;
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000849D4 File Offset: 0x00082BD4
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		if (Interface.CallHook("OnPlayerHealthChange", this, oldvalue, newvalue) != null)
		{
			return;
		}
		base.OnHealthChanged(oldvalue, newvalue);
		if (!base.isServer)
		{
			return;
		}
		if (oldvalue > newvalue)
		{
			this.LifeStoryHurt(oldvalue - newvalue);
		}
		else
		{
			this.LifeStoryHeal(newvalue - oldvalue);
		}
		this.metabolism.isDirty = true;
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00084A34 File Offset: 0x00082C34
	public void SV_ClothingChanged()
	{
		this.UpdateProtectionFromClothing();
		this.UpdateMoveSpeedFromClothing();
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00084A44 File Offset: 0x00082C44
	public bool IsNoob()
	{
		return !this.HasPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash);
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00084A54 File Offset: 0x00082C54
	public bool HasHostileItem()
	{
		bool result;
		using (TimeWarning.New("BasePlayer.HasHostileItem", 0))
		{
			foreach (global::Item item in this.inventory.containerBelt.itemList)
			{
				if (this.IsHostileItem(item))
				{
					return true;
				}
			}
			foreach (global::Item item2 in this.inventory.containerMain.itemList)
			{
				if (this.IsHostileItem(item2))
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00084B34 File Offset: 0x00082D34
	public override void GiveItem(global::Item item, global::BaseEntity.GiveItemReason reason = global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions options = global::GiveItemOptions.None)
	{
		if (reason == global::BaseEntity.GiveItemReason.ResourceHarvested)
		{
			this.stats.Add(string.Format("harvest.{0}", item.info.shortname), item.amount, (global::Stats)6);
		}
		if (reason == global::BaseEntity.GiveItemReason.ResourceHarvested || reason == global::BaseEntity.GiveItemReason.Crafted)
		{
			this.ProcessMissionEvent(global::BaseMission.MissionEventType.HARVEST, item.info.itemid, (float)item.amount);
		}
		int amount = item.amount;
		if (!this.inventory.GiveItem(item, null, options))
		{
			item.Drop(this.inventory.containerMain.dropPosition, this.inventory.containerMain.dropVelocity, default(Quaternion));
			return;
		}
		bool infoBool = this.GetInfoBool("global.streamermode", false);
		string name = item.GetName(new bool?(infoBool));
		if (!string.IsNullOrEmpty(name))
		{
			this.Command("note.inv", new object[]
			{
				item.info.itemid,
				amount,
				name,
				(int)reason
			});
			return;
		}
		this.Command("note.inv", new object[]
		{
			item.info.itemid,
			amount,
			string.Empty,
			(int)reason
		});
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x00084C74 File Offset: 0x00082E74
	public override void AttackerInfo(PlayerLifeStory.DeathInfo info)
	{
		info.attackerName = this.displayName;
		info.attackerSteamID = this.userID;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x00084C94 File Offset: 0x00082E94
	public void InvalidateWorkbenchCache()
	{
		this.nextCheckTime = 0f;
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x00084CA4 File Offset: 0x00082EA4
	public global::Workbench GetCachedCraftLevelWorkbench()
	{
		return this._cachedWorkbench;
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06001664 RID: 5732 RVA: 0x00084CAC File Offset: 0x00082EAC
	public float currentCraftLevel
	{
		get
		{
			if (this.triggers == null)
			{
				this._cachedWorkbench = null;
				return 0f;
			}
			if (this.nextCheckTime > UnityEngine.Time.realtimeSinceStartup)
			{
				return this.cachedCraftLevel;
			}
			this._cachedWorkbench = null;
			this.nextCheckTime = UnityEngine.Time.realtimeSinceStartup + UnityEngine.Random.Range(0.4f, 0.5f);
			float num = 0f;
			for (int i = 0; i < this.triggers.Count; i++)
			{
				global::TriggerWorkbench triggerWorkbench = this.triggers[i] as global::TriggerWorkbench;
				if (!(triggerWorkbench == null) && !(triggerWorkbench.parentBench == null) && triggerWorkbench.parentBench.IsVisible(this.eyes.position, float.PositiveInfinity))
				{
					this._cachedWorkbench = triggerWorkbench.parentBench;
					float num2 = triggerWorkbench.WorkbenchLevel();
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			this.cachedCraftLevel = num;
			return num;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06001665 RID: 5733 RVA: 0x00084D88 File Offset: 0x00082F88
	public float currentComfort
	{
		get
		{
			float num = 0f;
			if (this.isMounted)
			{
				num = this.GetMounted().GetComfort();
			}
			if (this.triggers != null)
			{
				for (int i = 0; i < this.triggers.Count; i++)
				{
					global::TriggerComfort triggerComfort = this.triggers[i] as global::TriggerComfort;
					if (!(triggerComfort == null))
					{
						float num2 = triggerComfort.CalculateComfort(base.transform.position, this);
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
			}
			float num3 = (this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.Comfort, 0f) : 0f;
			return num + num3;
		}
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00084E34 File Offset: 0x00083034
	public virtual bool ShouldDropActiveItem()
	{
		object obj = Interface.CallHook("CanDropActiveItem", this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00084E60 File Offset: 0x00083060
	public override void Die(global::HitInfo info = null)
	{
		using (TimeWarning.New("Player.Die", 0))
		{
			if (!this.IsDead())
			{
				global::Handcuffs restraintItem = this.Belt.GetRestraintItem();
				if (restraintItem != null)
				{
					restraintItem.HeldWhenOwnerDied(this);
				}
				if (this.InGesture)
				{
					this.Server_CancelGesture();
				}
				if (this.Belt != null && this.ShouldDropActiveItem())
				{
					Vector3 vector = new Vector3(UnityEngine.Random.Range(-2f, 2f), 0.2f, UnityEngine.Random.Range(-2f, 2f));
					this.Belt.DropActive(this.GetDropPosition(), this.GetInheritedDropVelocity() + vector.normalized * 3f);
				}
				if (!this.WoundInsteadOfDying(info))
				{
					if (Interface.CallHook("OnPlayerDeath", this, info) != null)
					{
						return;
					}
					global::SleepingBag.OnPlayerDeath(this);
					base.Die(info);
				}
			}
		}
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x00084F60 File Offset: 0x00083160
	public void Kick(string reason, bool reserveSlot = true)
	{
		if (!this.IsConnected)
		{
			return;
		}
		this.net.connection.canReserveSlot = reserveSlot;
		Network.Net.sv.Kick(this.net.connection, reason, false);
		Interface.CallHook("OnPlayerKicked", this, reason, reserveSlot);
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x00084FB4 File Offset: 0x000831B4
	public override Vector3 GetDropPosition()
	{
		return this.eyes.position;
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00084FC4 File Offset: 0x000831C4
	public override Vector3 GetDropVelocity()
	{
		return this.GetInheritedDropVelocity() + this.eyes.BodyForward() * 4f + Vector3Ex.Range(-0.5f, 0.5f);
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x00084FFC File Offset: 0x000831FC
	public override void ApplyInheritedVelocity(Vector3 velocity)
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			base.ClientRPC(global::RpcTarget.Player("SetInheritedVelocity", this), parentEntity.transform.InverseTransformDirection(velocity), parentEntity.net.ID);
		}
		else
		{
			base.ClientRPC(global::RpcTarget.Player("SetInheritedVelocity", this), velocity, default(NetworkableId));
		}
		this.PauseSpeedHackDetection(1f);
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x0008506C File Offset: 0x0008326C
	public virtual void SetInfo(string key, string val)
	{
		if (!this.IsConnected)
		{
			return;
		}
		Interface.CallHook("OnPlayerSetInfo", this.net.connection, key, val);
		this.net.connection.info.Set(key, val);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000850A8 File Offset: 0x000832A8
	public virtual int GetInfoInt(string key, int defaultVal)
	{
		if (!this.IsConnected)
		{
			return defaultVal;
		}
		return this.net.connection.info.GetInt(key, defaultVal);
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x000850CC File Offset: 0x000832CC
	public virtual bool GetInfoBool(string key, bool defaultVal)
	{
		if (!this.IsConnected)
		{
			return defaultVal;
		}
		return this.net.connection.info.GetBool(key, defaultVal);
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x000850F0 File Offset: 0x000832F0
	public virtual string GetInfoString(string key, string defaultVal)
	{
		if (!this.IsConnected)
		{
			return defaultVal;
		}
		return this.net.connection.info.GetString(key, defaultVal);
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x00085114 File Offset: 0x00083314
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void PerformanceReport(global::BaseEntity.RPCMessage msg)
	{
		string text = msg.read.String(256, false);
		string text2 = msg.read.StringRaw(8388608, false);
		global::ClientPerformanceReport clientPerformanceReport = JsonConvert.DeserializeObject<global::ClientPerformanceReport>(text2);
		if (clientPerformanceReport.user_id != this.UserIDString)
		{
			DebugEx.Log(string.Format("Client performance report from {0} has incorrect user_id ({1})", this, this.UserIDString), StackTraceLogType.None);
			return;
		}
		if (text == "json")
		{
			DebugEx.Log(text2, StackTraceLogType.None);
			return;
		}
		if (text == "legacy")
		{
			string text3 = (clientPerformanceReport.memory_managed_heap.ToString() + "MB").PadRight(9);
			string text4 = (clientPerformanceReport.memory_system.ToString() + "MB").PadRight(9);
			string text5 = (clientPerformanceReport.fps.ToString("0") + "FPS").PadRight(8);
			string text6 = ((long)clientPerformanceReport.fps).FormatSeconds().PadRight(9);
			string text7 = this.UserIDString.PadRight(20);
			string text8 = clientPerformanceReport.streamer_mode.ToString().PadRight(7);
			DebugEx.Log(string.Concat(new string[]
			{
				text3,
				text4,
				text5,
				text6,
				text8,
				text7,
				this.displayName
			}), StackTraceLogType.None);
			return;
		}
		if (!(text == "none"))
		{
			if (text == "rcon")
			{
				Facepunch.RCon.Broadcast(Facepunch.RCon.LogType.ClientPerf, text2);
				return;
			}
			Debug.LogError("Unknown PerformanceReport format '" + text + "'");
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x000852A4 File Offset: 0x000834A4
	public override bool ShouldNetworkTo(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanNetworkTo", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		bool flag = this.ShouldNetworkToSkipOcclusion(player);
		if (flag && global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion() && this != player)
		{
			if (global::BasePlayer.OcclusionCanUseFrameCache)
			{
				flag = global::BasePlayer.OcclusionFrameCache.Contains(new ValueTuple<ulong, ulong>(this.net.ID.Value, player.net.ID.Value));
			}
			else
			{
				using (TimeWarning.New("ServerOcclusion", 0))
				{
					flag = this.OcclusionLineOfSight(player, this.ShouldSkipServerOcclusion(player), true);
				}
			}
		}
		return flag;
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00085364 File Offset: 0x00083564
	private bool ShouldNetworkToSkipOcclusion(global::BasePlayer player)
	{
		if (player == this)
		{
			return true;
		}
		if (this.IsSpectating())
		{
			return false;
		}
		if (this.isInvisible)
		{
			return player.IsSpectating();
		}
		return player.OcclusionShouldSeeAllPlayers() || base.ShouldNetworkTo(player);
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x0008539C File Offset: 0x0008359C
	internal void GiveAchievement(string name, bool allowTutorial = false)
	{
		if (GameInfo.HasAchievements && (!this.IsInTutorial || allowTutorial))
		{
			base.ClientRPC(global::RpcTarget.Player("RecieveAchievement", this), name);
		}
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x000853C4 File Offset: 0x000835C4
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void OnPlayerReported(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer.<OnPlayerReported>d__670 <OnPlayerReported>d__;
		<OnPlayerReported>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<OnPlayerReported>d__.<>4__this = this;
		<OnPlayerReported>d__.msg = msg;
		<OnPlayerReported>d__.<>1__state = -1;
		<OnPlayerReported>d__.<>t__builder.Start<global::BasePlayer.<OnPlayerReported>d__670>(ref <OnPlayerReported>d__);
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00085404 File Offset: 0x00083604
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	public void OnFeedbackReport(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer.<OnFeedbackReport>d__671 <OnFeedbackReport>d__;
		<OnFeedbackReport>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<OnFeedbackReport>d__.<>4__this = this;
		<OnFeedbackReport>d__.msg = msg;
		<OnFeedbackReport>d__.<>1__state = -1;
		<OnFeedbackReport>d__.<>t__builder.Start<global::BasePlayer.<OnFeedbackReport>d__671>(ref <OnFeedbackReport>d__);
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x00085444 File Offset: 0x00083644
	public void StartDemoRecording()
	{
		if (this.net == null || this.net.connection == null)
		{
			return;
		}
		if (this.net.connection.IsRecording)
		{
			return;
		}
		string text = string.Format("demos/{0}/{1:yyyy-MM-dd-hhmmss}.dem", this.UserIDString, DateTime.Now);
		if (Interface.CallHook("OnDemoRecordingStart", text, this) != null)
		{
			return;
		}
		Debug.Log(this.ToString() + " recording started: " + text);
		this.net.connection.StartRecording(text, new ConVar.Demo.Header
		{
			version = ConVar.Demo.Version,
			level = UnityEngine.Application.loadedLevelName,
			levelSeed = global::World.Seed,
			levelSize = global::World.Size,
			checksum = global::World.Checksum,
			localclient = this.userID,
			position = this.eyes.position,
			rotation = this.eyes.HeadForward(),
			levelUrl = global::World.Url,
			recordedTime = DateTime.Now.ToBinary()
		});
		base.SendNetworkUpdateImmediate();
		this.SendGlobalSnapshot();
		this.SendFullSnapshot();
		this.SendEntityUpdate();
		global::TreeManager.SendSnapshot(this);
		global::ServerMgr.SendReplicatedVars(this.net.connection);
		base.InvokeRepeating(new Action(this.MonitorDemoRecording), 10f, 10f);
		Interface.CallHook("OnDemoRecordingStarted", text, this);
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x000855B4 File Offset: 0x000837B4
	public void StopDemoRecording()
	{
		if (this.net == null || this.net.connection == null)
		{
			return;
		}
		if (!this.net.connection.IsRecording)
		{
			return;
		}
		if (Interface.CallHook("OnDemoRecordingStop", this.net.connection.recordFilename, this) != null)
		{
			return;
		}
		Debug.Log(this.ToString() + " recording stopped: " + this.net.connection.RecordFilename);
		this.net.connection.StopRecording();
		base.CancelInvoke(new Action(this.MonitorDemoRecording));
		Interface.CallHook("OnDemoRecordingStopped", this.net.connection.recordFilename, this);
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x0008566C File Offset: 0x0008386C
	public void MonitorDemoRecording()
	{
		if (this.net == null || this.net.connection == null)
		{
			return;
		}
		if (!this.net.connection.IsRecording)
		{
			return;
		}
		if (this.net.connection.RecordTimeElapsed.TotalSeconds >= (double)ConVar.Demo.splitseconds || (float)this.net.connection.RecordFilesize >= ConVar.Demo.splitmegabytes * 1024f * 1024f)
		{
			this.StopDemoRecording();
			this.StartDemoRecording();
		}
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x000856F4 File Offset: 0x000838F4
	public void InvalidateCachedPeristantPlayer()
	{
		this.cachedPersistantPlayer = null;
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x0600167A RID: 5754 RVA: 0x00085700 File Offset: 0x00083900
	// (set) Token: 0x0600167B RID: 5755 RVA: 0x00085730 File Offset: 0x00083930
	public PersistantPlayer PersistantPlayerInfo
	{
		get
		{
			if (this.cachedPersistantPlayer == null)
			{
				this.cachedPersistantPlayer = SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerInfo(this.userID);
			}
			return this.cachedPersistantPlayer;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.cachedPersistantPlayer = value;
			SingletonComponent<global::ServerMgr>.Instance.persistance.SetPlayerInfo(this.userID, value);
		}
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00085764 File Offset: 0x00083964
	public bool IsPlayerVisibleToUs(global::BasePlayer otherPlayer, Vector3 fromOffset, int layerMask)
	{
		if (otherPlayer == null)
		{
			return false;
		}
		Vector3 vector;
		if (this.isMounted)
		{
			vector = this.eyes.worldMountedPosition;
		}
		else if (this.IsDucked())
		{
			vector = this.eyes.worldCrouchedPosition;
		}
		else if (this.IsCrawling())
		{
			vector = this.eyes.worldCrawlingPosition;
		}
		else
		{
			vector = this.eyes.worldStandingPosition;
		}
		vector += fromOffset;
		return (otherPlayer.IsVisibleSpecificLayers(vector, otherPlayer.CenterPoint(), layerMask, float.PositiveInfinity) || otherPlayer.IsVisibleSpecificLayers(vector, otherPlayer.transform.position, layerMask, float.PositiveInfinity) || otherPlayer.IsVisibleSpecificLayers(vector, otherPlayer.eyes.position, layerMask, float.PositiveInfinity)) && (base.IsVisibleSpecificLayers(otherPlayer.CenterPoint(), vector, layerMask, float.PositiveInfinity) || base.IsVisibleSpecificLayers(otherPlayer.transform.position, vector, layerMask, float.PositiveInfinity) || base.IsVisibleSpecificLayers(otherPlayer.eyes.position, vector, layerMask, float.PositiveInfinity));
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x0008586C File Offset: 0x00083A6C
	protected virtual void OnKilledByPlayer(global::BasePlayer p)
	{
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x00085870 File Offset: 0x00083A70
	public override void OnKilled()
	{
		base.CancelInvoke(new Action(this.OfflineMetabolism));
		base.OnKilled();
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x0008588C File Offset: 0x00083A8C
	public int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		if (container.HasFlag(global::ItemContainer.Flag.Clothing))
		{
			if (item.IsBackpack())
			{
				return 7;
			}
			if (item.info.isWearable)
			{
				using (List<global::Item>.Enumerator enumerator = container.itemList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						global::Item item2 = enumerator.Current;
						if (!item2.info.ItemModWearable.CanExistWith(item.info.ItemModWearable) && item2.position == 7 == item.IsBackpack())
						{
							return item2.position;
						}
					}
					return -1;
				}
				return -1;
			}
			return -1;
		}
		return -1;
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x00085934 File Offset: 0x00083B34
	public ItemContainerId GetIdealContainer(global::BasePlayer looter, global::Item item, ItemMoveModifier modifier)
	{
		bool flag = !modifier.HasFlag(ItemMoveModifier.Alt) && looter.inventory.loot.containers.Count > 0;
		global::ItemContainer parent = item.parent;
		global::Item activeItem = looter.GetActiveItem();
		global::Item backpackWithInventory = this.inventory.GetBackpackWithInventory();
		bool flag2 = backpackWithInventory != null && backpackWithInventory == item.parentItem;
		bool flag3 = false;
		if (modifier.HasFlag(ItemMoveModifier.BackpackOpen) && looter == this && backpackWithInventory != null)
		{
			if (backpackWithInventory.contents.HasSpaceFor(item))
			{
				if (!flag)
				{
					if (item.parentItem == null || !item.parentItem.IsBackpack() || item.parentItem.parent != this.inventory.containerWear)
					{
						return backpackWithInventory.contents.uid;
					}
				}
				else if (this.inventory.loot.FindItem(item.uid) != null && !this.inventory.containerMain.HasSpaceFor(item))
				{
					return backpackWithInventory.contents.uid;
				}
			}
			else
			{
				flag3 = true;
			}
		}
		if (activeItem != null && !flag3 && !flag && activeItem.contents != null && activeItem.contents != item.parent && activeItem.contents.capacity > 0 && activeItem.contents.CanAcceptItem(item, -1) == global::ItemContainer.CanAcceptResult.CanAccept)
		{
			return activeItem.contents.uid;
		}
		if (item.info.isWearable && item.info.ItemModWearable.equipOnRightClick && item.parent != this.inventory.containerWear && !flag && !flag2)
		{
			if (flag3)
			{
				return ItemContainerId.Invalid;
			}
			if (backpackWithInventory == null || item.parent != backpackWithInventory.contents)
			{
				return this.inventory.containerWear.uid;
			}
		}
		if (parent == this.inventory.containerMain)
		{
			if (flag)
			{
				return default(ItemContainerId);
			}
			return this.inventory.containerBelt.uid;
		}
		else
		{
			if (parent == this.inventory.containerWear)
			{
				return this.inventory.containerMain.uid;
			}
			if (parent == this.inventory.containerBelt)
			{
				return this.inventory.containerMain.uid;
			}
			return default(ItemContainerId);
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x00085B70 File Offset: 0x00083D70
	private global::BaseVehicle GetVehicleParent()
	{
		global::BaseVehicle mountedVehicle = this.GetMountedVehicle();
		if (mountedVehicle != null)
		{
			return mountedVehicle;
		}
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			global::BaseVehicle baseVehicle = parentEntity as global::BaseVehicle;
			if (baseVehicle != null)
			{
				return baseVehicle;
			}
		}
		return null;
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00085BAC File Offset: 0x00083DAC
	private void RemoveLoadingPlayerFlag()
	{
		if (!this.IsLoadingAfterTransfer())
		{
			return;
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.LoadingAfterTransfer, false);
		if (this.IsSleeping())
		{
			this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Sleeping, false);
			this.StartSleeping();
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00085BDC File Offset: 0x00083DDC
	public bool InNoRespawnZone()
	{
		bool flag = false;
		Vector3 position = base.transform.position;
		if (this.triggers != null)
		{
			for (int i = 0; i < this.triggers.Count; i++)
			{
				global::TriggerNoRespawnZone triggerNoRespawnZone = this.triggers[i] as global::TriggerNoRespawnZone;
				if (!(triggerNoRespawnZone == null))
				{
					flag = triggerNoRespawnZone.InNoRespawnZone(position, false);
					if (flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00085C40 File Offset: 0x00083E40
	private void SendCargoPatrolPath()
	{
		if (!global::BaseBoat.generate_paths)
		{
			return;
		}
		if (global::BasePlayer.cachedOceanPaths == null)
		{
			global::BasePlayer.cachedOceanPaths = Facepunch.Pool.Get<OceanPaths>();
			global::BasePlayer.cachedOceanPaths.cargoPatrolPath = global::TerrainMeta.Path.OceanPatrolFar;
			global::BasePlayer.cachedOceanPaths.harborApproaches = new List<VectorList>();
			for (int i = 0; i < global::CargoShip.TotalAvailableHarborDockingPaths; i++)
			{
				VectorList vectorList = new VectorList();
				vectorList.vectorPoints = global::CargoShip.GetCargoApproachPath(i);
				global::BasePlayer.cachedOceanPaths.harborApproaches.Add(vectorList);
			}
		}
		base.ClientRPCPlayer<OceanPaths>(null, this, "ReceiveCargoPatrolPath", global::BasePlayer.cachedOceanPaths);
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x00085CD0 File Offset: 0x00083ED0
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_ReqDoRestrainedPush(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsSleeping() || this.IsDead() || !this.IsRestrained)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (player == this)
		{
			return;
		}
		global::Handcuffs handcuffs = this.GetHeldEntity() as global::Handcuffs;
		if (handcuffs != null)
		{
			handcuffs.InterruptUnlockMiniGame(true);
			handcuffs.RepairOnPush();
		}
		if (this.isMounted)
		{
			global::BaseMountable baseMountable = this.GetMounted();
			if (baseMountable != null)
			{
				baseMountable.DismountPlayer(this, false);
				return;
			}
		}
		Vector3 vector = player.eyes.BodyForward() * 10f;
		vector.y = 0f;
		vector += Vector3.up * 3f;
		this.DoPush(vector, true);
		base.Hurt(global::Handcuffs.restrainedPushDamage, Rust.DamageType.Generic, player, false);
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x00085DA4 File Offset: 0x00083FA4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RPC_ReqRemoveCuffs(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsDead() || !this.IsRestrained)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (player == this)
		{
			return;
		}
		global::Handcuffs handcuffs = this.GetHeldEntity() as global::Handcuffs;
		if (handcuffs != null)
		{
			handcuffs.UnlockAndReturnToPlayer(player);
		}
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x00085DFC File Offset: 0x00083FFC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RPC_ReqRemoveHood(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (player == this)
		{
			return;
		}
		this.RemoveAndReturnPrisonerHood(player);
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x00085E2C File Offset: 0x0008402C
	private void RemoveAndReturnPrisonerHood(global::BasePlayer returnToPlayer)
	{
		if (returnToPlayer == null)
		{
			return;
		}
		if (this.IsDead() || !this.IsRestrained)
		{
			return;
		}
		global::Item equippedPrisonerHoodItem = this.inventory.GetEquippedPrisonerHoodItem();
		if (equippedPrisonerHoodItem == null)
		{
			return;
		}
		bool isLocked = this.inventory.containerWear.IsLocked();
		this.inventory.containerWear.SetLocked(false, false);
		returnToPlayer.GiveItem(equippedPrisonerHoodItem, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		this.inventory.containerWear.SetLocked(isLocked, false);
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00085EA4 File Offset: 0x000840A4
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void RPC_ReqEquipHood(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		this.EquipPrisonerHood(player);
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x00085ECC File Offset: 0x000840CC
	private void EquipPrisonerHood(global::BasePlayer placingPlayer)
	{
		if (placingPlayer == null)
		{
			return;
		}
		if (this.IsDead() || !this.IsRestrained)
		{
			return;
		}
		if (this.inventory == null)
		{
			return;
		}
		if (this.inventory.GetEquippedPrisonerHoodItem() != null)
		{
			return;
		}
		global::Item usableHoodItem = placingPlayer.inventory.GetUsableHoodItem();
		if (usableHoodItem == null)
		{
			return;
		}
		this.inventory.SetLockedByRestraint(false);
		if (!usableHoodItem.MoveToContainer(this.inventory.containerBelt, -1, true, false, null, true))
		{
			global::Item slot = this.inventory.containerBelt.GetSlot(0);
			if (slot != null)
			{
				global::Item item = slot;
				global::Handcuffs restraintItem = this.Belt.GetRestraintItem();
				if (item == ((restraintItem != null) ? restraintItem.GetItem() : null))
				{
					slot = this.inventory.containerBelt.GetSlot(1);
				}
			}
			if (slot != null)
			{
				if (!slot.MoveToContainer(this.inventory.containerMain, -1, true, false, null, true))
				{
					slot.DropAndTossUpwards(base.transform.position, 2f);
				}
				usableHoodItem.MoveToContainer(this.inventory.containerBelt, -1, true, false, null, true);
			}
		}
		this.inventory.SetLockedByRestraint(true);
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x00085FE0 File Offset: 0x000841E0
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_ReqForceMountNearest(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		this.ForceRestrainedMountNearest(player);
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x00086008 File Offset: 0x00084208
	private void ForceRestrainedMountNearest(global::BasePlayer forcingPlayer)
	{
		if (forcingPlayer == null)
		{
			return;
		}
		if (this.isMounted)
		{
			return;
		}
		if (!this.IsRestrained || this.IsDead() || this.IsSleeping() || this.IsWounded())
		{
			return;
		}
		List<global::BaseMountable> list = Facepunch.Pool.Get<List<global::BaseMountable>>();
		global::Vis.Entities<global::BaseMountable>(base.transform.position, 2f, list, -1, QueryTriggerInteraction.Collide);
		list.Sort((global::BaseMountable a, global::BaseMountable b) => (base.transform.position - a.transform.position).sqrMagnitude.CompareTo((base.transform.position - b.transform.position).sqrMagnitude));
		foreach (global::BaseMountable baseMountable in list)
		{
			if (!baseMountable.isClient && baseMountable.AllowForceMountWhenRestrained && !(baseMountable.VehicleParent() != null) && baseMountable.DirectlyMountable() && baseMountable.Distance(this.eyes.position) <= 3f && global::GamePhysics.LineOfSight(this.eyes.center, this.eyes.position, 1218519041, null) && (baseMountable.IsVisible(this.eyes.HeadRay(), 1218519041, 3f) || baseMountable.IsVisible(this.eyes.position, 3f)))
			{
				bool flag = false;
				global::ModularCar modularCar = baseMountable as global::ModularCar;
				if (modularCar != null && modularCar.CarLock.HasALock)
				{
					flag = !modularCar.CarLock.HasLockPermission(this);
					if (modularCar.CarLock.HasLockPermission(forcingPlayer))
					{
						modularCar.CarLock.TryAddPlayer(this.userID);
					}
				}
				baseMountable.AttemptMount(this, true);
				if (modularCar != null && modularCar.CarLock.HasALock && flag)
				{
					modularCar.CarLock.TryRemovePlayer(this.userID);
				}
				if (this.isMounted)
				{
					break;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseMountable>(ref list);
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x00086218 File Offset: 0x00084418
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void RPC_ReqForceSwapSeat(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.isMounted)
		{
			return;
		}
		if (!this.IsRestrained || this.IsDead() || this.IsSleeping() || this.IsWounded())
		{
			return;
		}
		if (rpc.player == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		global::BaseMountable baseMountable = this.GetMounted();
		if (baseMountable == null)
		{
			return;
		}
		global::BaseVehicle baseVehicle = baseMountable.GetComponent<global::BaseVehicle>();
		if (baseVehicle == null)
		{
			baseVehicle = baseMountable.VehicleParent();
		}
		if (baseVehicle == null)
		{
			return;
		}
		bool flag = false;
		global::ModularCar modularCar = baseVehicle as global::ModularCar;
		if (modularCar != null && modularCar.CarLock.HasALock)
		{
			flag = !modularCar.CarLock.HasLockPermission(this);
			if (modularCar.CarLock.HasLockPermission(player))
			{
				modularCar.CarLock.TryAddPlayer(this.userID);
			}
		}
		baseVehicle.SwapSeats(this, 0, true);
		if (modularCar != null && modularCar.CarLock.HasALock && flag)
		{
			modularCar.CarLock.TryRemovePlayer(this.userID);
		}
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x00086330 File Offset: 0x00084530
	public global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		if (this.IsRestrainedOrSurrendering)
		{
			global::ItemContainer itemContainer = (item != null) ? item.parent : null;
			if (itemContainer == null)
			{
				return global::PlayerInventory.CanMoveFromResponse.Success();
			}
			if (itemContainer.IsLocked())
			{
				return global::PlayerInventory.CanMoveFromResponse.Failure(global::PlayerInventoryErrors.InventoryLockedError);
			}
			if (itemContainer == this.inventory.containerBelt && item.IsOn() && item.info.GetComponent<global::ItemModRestraint>() != null)
			{
				return global::PlayerInventory.CanMoveFromResponse.Failure(global::BasePlayer.TakingRestraintItemError);
			}
		}
		return global::PlayerInventory.CanMoveFromResponse.Success();
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x000863A8 File Offset: 0x000845A8
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this.inventory.containerMain);
		list.Add(this.inventory.containerBelt);
		list.Add(this.inventory.containerWear);
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x000863E0 File Offset: 0x000845E0
	public void DoPush(Vector3 force, bool isRestrained = false)
	{
		this.AddTempSpeedHackBudget(5f, 2f);
		this.PauseTickDistanceDetection(2f);
		base.ClientRPC(global::RpcTarget.Player(isRestrained ? "RPC_DoRestrainedPush" : "RPC_DoPush", this), force);
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x0008641C File Offset: 0x0008461C
	public override bool SupportsServerOcclusion()
	{
		return !this.IsNpc && !this.IsBot;
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x00086434 File Offset: 0x00084634
	public void OnEnterDeepSea()
	{
		Facepunch.Rust.Analytics.Azure.OnDeepSeaTraverse(this, true, global::PointEntity<global::DeepSeaManager>.ServerInstance.TimeToWipe);
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x00086448 File Offset: 0x00084648
	public void OnExitDeepSea()
	{
		Facepunch.Rust.Analytics.Azure.OnDeepSeaTraverse(this, false, global::PointEntity<global::DeepSeaManager>.ServerInstance.TimeToWipe);
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06001694 RID: 5780 RVA: 0x0008645C File Offset: 0x0008465C
	public bool hasPreviousLife
	{
		get
		{
			return this.previousLifeStory != null;
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06001695 RID: 5781 RVA: 0x00086468 File Offset: 0x00084668
	// (set) Token: 0x06001696 RID: 5782 RVA: 0x00086470 File Offset: 0x00084670
	public int currentTimeCategory { get; private set; }

	// Token: 0x06001697 RID: 5783 RVA: 0x0008647C File Offset: 0x0008467C
	internal void LifeStoryStart()
	{
		if (this.lifeStory != null)
		{
			this.lifeStory = null;
		}
		this.lifeStory = new PlayerLifeStory
		{
			ShouldPool = false,
			wipeId = global::SaveRestore.WipeId
		};
		this.lifeStory.timeBorn = (uint)Epoch.Current;
		this.hasSentPresenceState = false;
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x000864CC File Offset: 0x000846CC
	public void LifeStoryEnd()
	{
		SingletonComponent<global::ServerMgr>.Instance.persistance.AddLifeStory(this.userID, this.lifeStory);
		if (this.lifeStory != null)
		{
			Facepunch.Rust.Analytics.Azure.OnPlayerLifeStoryEnd(this, this.lifeStory);
		}
		this.previousLifeStory = this.lifeStory;
		this.lifeStory = null;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00086520 File Offset: 0x00084720
	internal void LifeStoryUpdate(float deltaTime, float moveSpeed)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		this.lifeStory.secondsAlive += deltaTime;
		this.nextTimeCategoryUpdate -= deltaTime * ((moveSpeed > 0.1f) ? 1f : 0.25f);
		if (this.nextTimeCategoryUpdate <= 0f && !this.waitingForLifeStoryUpdate)
		{
			this.nextTimeCategoryUpdate = 7f + 7f * UnityEngine.Random.Range(0.2f, 1f);
			this.waitingForLifeStoryUpdate = true;
			global::BasePlayer.lifeStoryQueue.Add(this);
		}
		if (this.LifeStoryInWilderness)
		{
			this.lifeStory.secondsWilderness += deltaTime;
		}
		if (this.LifeStoryInMonument)
		{
			this.lifeStory.secondsInMonument += deltaTime;
		}
		if (this.LifeStoryInBase)
		{
			this.lifeStory.secondsInBase += deltaTime;
		}
		if (this.LifeStoryFlying)
		{
			this.lifeStory.secondsFlying += deltaTime;
		}
		if (this.LifeStoryBoating)
		{
			this.lifeStory.secondsBoating += deltaTime;
		}
		if (this.LifeStorySwimming)
		{
			this.lifeStory.secondsSwimming += deltaTime;
		}
		if (this.LifeStoryDriving)
		{
			this.lifeStory.secondsDriving += deltaTime;
		}
		if (this.IsSleeping())
		{
			this.lifeStory.secondsSleeping += deltaTime;
			return;
		}
		if (this.IsRunning())
		{
			this.lifeStory.metersRun += moveSpeed * deltaTime;
			return;
		}
		this.lifeStory.metersWalked += moveSpeed * deltaTime;
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x000866C0 File Offset: 0x000848C0
	private static void LifeStoryUpdate(global::PlayerCache playerCache, float deltaTime)
	{
		using (TimeWarning.New("LifeStoryUpdate", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				basePlayer.LifeStoryUpdate(deltaTime, basePlayer.IsOnGround() ? basePlayer.estimatedSpeed : 0f);
			}
		}
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x00086750 File Offset: 0x00084950
	public void UpdateTimeCategory()
	{
		using (TimeWarning.New("UpdateTimeCategory", 0))
		{
			this.waitingForLifeStoryUpdate = false;
			int currentTimeCategory = this.currentTimeCategory;
			this.currentTimeCategory = 1;
			if (this.IsBuildingAuthed(true, 45f))
			{
				this.currentTimeCategory = 4;
			}
			Vector3 position = base.transform.position;
			if (global::TerrainMeta.TopologyMap != null && (global::TerrainMeta.TopologyMap.GetTopology(position) & 1024) != 0 && global::TerrainMeta.Path != null)
			{
				foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
				{
					if (monumentInfo.shouldDisplayOnMap && monumentInfo.IsInBounds(position))
					{
						this.currentTimeCategory = 2;
						break;
					}
				}
			}
			if (this.IsSwimming())
			{
				this.currentTimeCategory |= 32;
			}
			if (this.isMounted)
			{
				global::BaseMountable baseMountable = this.GetMounted();
				if (baseMountable.mountTimeStatType == global::BaseMountable.MountStatType.Boating)
				{
					this.currentTimeCategory |= 16;
				}
				else if (baseMountable.mountTimeStatType == global::BaseMountable.MountStatType.Flying)
				{
					this.currentTimeCategory |= 8;
				}
				else if (baseMountable.mountTimeStatType == global::BaseMountable.MountStatType.Driving)
				{
					this.currentTimeCategory |= 64;
				}
			}
			else if (base.HasParent())
			{
				global::BaseMountable baseMountable2 = base.GetParentEntity() as global::BaseMountable;
				if (baseMountable2 != null)
				{
					if (baseMountable2.mountTimeStatType == global::BaseMountable.MountStatType.Boating)
					{
						this.currentTimeCategory |= 16;
					}
					else if (baseMountable2.mountTimeStatType == global::BaseMountable.MountStatType.Flying)
					{
						this.currentTimeCategory |= 8;
					}
					else if (baseMountable2.mountTimeStatType == global::BaseMountable.MountStatType.Driving)
					{
						this.currentTimeCategory |= 64;
					}
				}
			}
			if (currentTimeCategory != this.currentTimeCategory || !this.hasSentPresenceState)
			{
				this.LifeStoryInWilderness = ((1 & this.currentTimeCategory) != 0);
				this.LifeStoryInMonument = ((2 & this.currentTimeCategory) != 0);
				this.LifeStoryInBase = ((4 & this.currentTimeCategory) != 0);
				this.LifeStoryFlying = ((8 & this.currentTimeCategory) != 0);
				this.LifeStoryBoating = ((16 & this.currentTimeCategory) != 0);
				this.LifeStorySwimming = ((32 & this.currentTimeCategory) != 0);
				this.LifeStoryDriving = ((64 & this.currentTimeCategory) != 0);
				base.ClientRPC(global::RpcTarget.Player("UpdateRichPresenceState", this), this.currentTimeCategory);
				this.hasSentPresenceState = true;
			}
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x000869EC File Offset: 0x00084BEC
	public void LifeStoryShotFired(global::BaseEntity withWeapon)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		if (this.lifeStory.weaponStats == null)
		{
			this.lifeStory.weaponStats = Facepunch.Pool.Get<List<PlayerLifeStory.WeaponStats>>();
		}
		foreach (PlayerLifeStory.WeaponStats weaponStats in this.lifeStory.weaponStats)
		{
			if (weaponStats.weaponName == withWeapon.ShortPrefabName)
			{
				weaponStats.shotsFired += 1UL;
				return;
			}
		}
		PlayerLifeStory.WeaponStats weaponStats2 = Facepunch.Pool.Get<PlayerLifeStory.WeaponStats>();
		weaponStats2.weaponName = withWeapon.ShortPrefabName;
		weaponStats2.shotsFired += 1UL;
		this.lifeStory.weaponStats.Add(weaponStats2);
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x00086ABC File Offset: 0x00084CBC
	public void LifeStoryShotHit(global::BaseEntity withWeapon)
	{
		if (this.lifeStory == null || withWeapon == null)
		{
			return;
		}
		if (this.lifeStory.weaponStats == null)
		{
			this.lifeStory.weaponStats = Facepunch.Pool.Get<List<PlayerLifeStory.WeaponStats>>();
		}
		foreach (PlayerLifeStory.WeaponStats weaponStats in this.lifeStory.weaponStats)
		{
			if (weaponStats.weaponName == withWeapon.ShortPrefabName)
			{
				weaponStats.shotsHit += 1UL;
				return;
			}
		}
		PlayerLifeStory.WeaponStats weaponStats2 = Facepunch.Pool.Get<PlayerLifeStory.WeaponStats>();
		weaponStats2.weaponName = withWeapon.ShortPrefabName;
		weaponStats2.shotsHit += 1UL;
		this.lifeStory.weaponStats.Add(weaponStats2);
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00086B94 File Offset: 0x00084D94
	public void LifeStoryKill(global::BaseCombatEntity killed)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		if (killed is global::ScientistNPC || killed is Rust.Ai.Gen2.ScientistNPC2)
		{
			this.lifeStory.killedScientists++;
			return;
		}
		if (killed is global::BasePlayer)
		{
			this.lifeStory.killedPlayers++;
			return;
		}
		if (!(killed is global::BaseAnimalNPC))
		{
			Rust.Ai.Gen2.BaseNPC2 baseNPC = killed as Rust.Ai.Gen2.BaseNPC2;
			if ((baseNPC == null || !baseNPC.IsAnimal) && !(killed is global::SnakeHazard))
			{
				return;
			}
		}
		this.lifeStory.killedAnimals++;
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00086C20 File Offset: 0x00084E20
	public void LifeStoryGenericStat(string key, int value)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		if (this.lifeStory.genericStats == null)
		{
			this.lifeStory.genericStats = Facepunch.Pool.Get<List<PlayerLifeStory.GenericStat>>();
		}
		foreach (PlayerLifeStory.GenericStat genericStat in this.lifeStory.genericStats)
		{
			if (genericStat.key == key)
			{
				genericStat.value += value;
				return;
			}
		}
		PlayerLifeStory.GenericStat genericStat2 = Facepunch.Pool.Get<PlayerLifeStory.GenericStat>();
		genericStat2.key = key;
		genericStat2.value = value;
		this.lifeStory.genericStats.Add(genericStat2);
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00086CDC File Offset: 0x00084EDC
	public void LifeStoryHurt(float amount)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		this.lifeStory.totalDamageTaken += amount;
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x00086CFC File Offset: 0x00084EFC
	public void LifeStoryHeal(float amount)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		this.lifeStory.totalHealing += amount;
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x00086D1C File Offset: 0x00084F1C
	public void SetOverrideDeathBlow(PlayerLifeStory.DeathInfo info)
	{
		this.cachedOverrideDeathInfo = info;
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x00086D28 File Offset: 0x00084F28
	internal void LifeStoryLogDeath(in global::BasePlayer.DeathBlow deathBlow, Rust.DamageType lastDamage)
	{
		if (this.lifeStory == null)
		{
			return;
		}
		this.lifeStory.timeDied = (uint)Epoch.Current;
		PlayerLifeStory.DeathInfo deathInfo = this.cachedOverrideDeathInfo ?? Facepunch.Pool.Get<PlayerLifeStory.DeathInfo>();
		deathInfo.lastDamageType = (int)lastDamage;
		this.cachedOverrideDeathInfo = null;
		if (deathBlow.IsValid)
		{
			if (deathBlow.Initiator != null)
			{
				deathBlow.Initiator.AttackerInfo(deathInfo);
				deathInfo.attackerDistance = base.Distance(deathBlow.Initiator);
			}
			if (deathBlow.WeaponPrefab != null)
			{
				deathInfo.inflictorName = deathBlow.WeaponPrefab.ShortPrefabName;
			}
			if (deathBlow.HitBone > 0U)
			{
				deathInfo.hitBone = global::StringPool.Get(deathBlow.HitBone);
			}
			else
			{
				deathInfo.hitBone = "";
			}
		}
		else if (base.SecondsSinceAttacked <= 60f && this.lastAttacker != null)
		{
			this.lastAttacker.AttackerInfo(deathInfo);
		}
		this.lifeStory.deathInfo = deathInfo;
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x060016A4 RID: 5796 RVA: 0x00086E1C File Offset: 0x0008501C
	public static bool UseOcclusionV2
	{
		get
		{
			return ConVar.Server.UsePlayerUpdateJobs >= 2;
		}
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00086E2C File Offset: 0x0008502C
	protected override bool OcclusionLeavePlayersGroup(global::BaseNetworkable other)
	{
		bool result = base.OcclusionLeavePlayersGroup(other);
		global::BasePlayer basePlayer = other as global::BasePlayer;
		if (basePlayer != null)
		{
			this.lastPlayerVisibility.Remove(basePlayer.net.ID.Value);
		}
		return result;
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x00086E68 File Offset: 0x00085068
	private void ServerUpdateOcclusion()
	{
		this.SubGrid = global::ServerOcclusion.GetSubGrid(this.GetOcclusionOffset());
		this.Chunk = global::ServerOcclusion.GetGrid(this.GetOcclusionOffset());
		global::ServerOcclusion.Group occlusionGroup = base.OcclusionGroup;
		if (occlusionGroup != null && occlusionGroup.Count > 0)
		{
			foreach (global::BaseNetworkable baseNetworkable in occlusionGroup)
			{
				if (!(baseNetworkable == null))
				{
					global::BasePlayer basePlayer = baseNetworkable as global::BasePlayer;
					if (basePlayer != null && this != basePlayer)
					{
						if (basePlayer.IsConnected)
						{
							this.ShouldNetworkTo(basePlayer);
						}
						else
						{
							this.OcclusionLineOfSight(basePlayer, ConVar.AntiHack.server_occlusion_disable_sleeper_los, true);
						}
					}
				}
			}
		}
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x00086F20 File Offset: 0x00085120
	private static void ServerUpdateOcclusionParallel(global::PlayerCache playerCache, NativeArray<Vector3>.ReadOnly playerPos, float networkTime)
	{
		if (playerCache.Count == 0)
		{
			if (global::BasePlayer.UseOcclusionV2)
			{
				global::BasePlayer.OcclusionFrameCache.Clear();
			}
			return;
		}
		if (global::BasePlayer.UseOcclusionV2)
		{
			global::BasePlayer.<ServerUpdateOcclusionParallel>g__RunParallel|765_1(playerCache, playerPos, networkTime);
			return;
		}
		global::BasePlayer.<ServerUpdateOcclusionParallel>g__Run|765_0(playerCache, playerPos, networkTime);
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x00086F54 File Offset: 0x00085154
	private bool ShouldSkipServerOcclusion(global::BasePlayer player)
	{
		bool server_occlusion_disable_los = ConVar.AntiHack.server_occlusion_disable_los;
		bool flag = player.GetMounted() is global::ComputerStation;
		bool flag2 = player.OcclusionShouldSeeAllPlayers();
		bool flag3 = ConVar.DeepSea.enabled && global::DeepSeaManager.IsInsideDeepSea(player.transform.position);
		return server_occlusion_disable_los || flag || flag2 || flag3;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x00086FA0 File Offset: 0x000851A0
	public bool OcclusionLineOfSight(global::BasePlayer player, bool skip = false, bool send = true)
	{
		if (this.OcclusionGetRecentlySeen(player, this.GetNetworkTime()) == global::BasePlayer.OcclusionLastSeenStatus.Valid)
		{
			return true;
		}
		if (skip)
		{
			if (send)
			{
				global::BasePlayer.OcclusionPlayerFound(this, player, player.GetNetworkTime(), true);
			}
			return true;
		}
		if (this.SubGrid.GetDistance(player.SubGrid) < global::ServerOcclusion.MinOcclusionDistance)
		{
			if (send)
			{
				global::BasePlayer.OcclusionPlayerFound(this, player, player.GetNetworkTime(), true);
			}
			return true;
		}
		if (this.SubGrid.Equals(default(global::ServerOcclusion.SubGrid)) || player.SubGrid.Equals(default(global::ServerOcclusion.SubGrid)))
		{
			if (send)
			{
				global::BasePlayer.OcclusionPlayerFound(this, player, player.GetNetworkTime(), true);
			}
			return true;
		}
		bool flag;
		if (ConVar.AntiHack.server_occlusion_caching && global::ServerOcclusion.GetCachedVisibility(this.SubGrid, player.SubGrid, out flag))
		{
			if (flag)
			{
				if (send)
				{
					global::BasePlayer.OcclusionPlayerFound(this, player, player.GetNetworkTime(), true);
				}
				return true;
			}
			if (send)
			{
				global::BasePlayer.OcclusionPlayerLost(this, player);
			}
			return false;
		}
		else
		{
			bool flag2;
			global::ServerOcclusion.CalculatePathBetweenGrids(this.SubGrid, player.SubGrid, out flag2);
			if (ConVar.AntiHack.server_occlusion_caching)
			{
				global::ServerOcclusion.CacheVisibility(this.SubGrid, player.SubGrid, !flag2);
			}
			if (!flag2)
			{
				if (send)
				{
					global::BasePlayer.OcclusionPlayerFound(this, player, player.GetNetworkTime(), true);
				}
				return true;
			}
			if (send)
			{
				global::BasePlayer.OcclusionPlayerLost(this, player);
			}
			return false;
		}
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x000870D8 File Offset: 0x000852D8
	public static void OcclusionLineOfSight(ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> pairsToCheck, NativeArray<bool> results)
	{
		NativeList<ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid>> nativeList = new NativeList<ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid>>(pairsToCheck.Length, Allocator.TempJob);
		NativeList<int> nativeList2 = new NativeList<int>(pairsToCheck.Length, Allocator.Temp);
		NativeHashMap<long, int> nativeHashMap = new NativeHashMap<long, int>(pairsToCheck.Length, Allocator.Temp);
		NativeList<ValueTuple<int, int>> nativeList3 = new NativeList<ValueTuple<int, int>>(pairsToCheck.Length, Allocator.Temp);
		for (int i = 0; i < pairsToCheck.Length; i++)
		{
			global::BasePlayer from = pairsToCheck[i].from;
			global::BasePlayer to = pairsToCheck[i].to;
			bool value;
			if (ConVar.AntiHack.server_occlusion_caching && global::ServerOcclusion.GetCachedVisibility(from.SubGrid, to.SubGrid, out value))
			{
				results[i] = value;
			}
			else
			{
				int num = from.SubGrid.GetIndex();
				int num2 = to.SubGrid.GetIndex();
				if (num > num2)
				{
					int num3 = num2;
					int num4 = num;
					num = num3;
					num2 = num4;
				}
				long key = ((long)num << 32) + (long)num2;
				int item;
				if (nativeHashMap.TryGetValue(key, out item))
				{
					nativeList3.AddNoResize(new ValueTuple<int, int>(i, item));
				}
				else
				{
					nativeHashMap.Add(key, i);
					nativeList.AddNoResize(new ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid>(from.SubGrid, to.SubGrid));
					nativeList2.AddNoResize(i);
				}
			}
		}
		nativeHashMap.Dispose();
		NativeArray<bool> pathsBlocked = new NativeArray<bool>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		global::ServerOcclusion.CalculatePathsBetweenGridsJob(nativeList.AsReadOnly(), pathsBlocked).Complete();
		if (ConVar.AntiHack.server_occlusion_caching)
		{
			for (int j = 0; j < nativeList.Length; j++)
			{
				global::ServerOcclusion.SubGrid item2 = nativeList[j].Item1;
				global::ServerOcclusion.SubGrid item3 = nativeList[j].Item2;
				bool flag = pathsBlocked[j];
				global::ServerOcclusion.CacheVisibility(item2, item3, !flag);
			}
		}
		for (int k = 0; k < nativeList.Length; k++)
		{
			int index = nativeList2[k];
			bool flag2 = pathsBlocked[k];
			results[index] = !flag2;
		}
		nativeList.Dispose();
		pathsBlocked.Dispose();
		nativeList2.Dispose();
		foreach (ValueTuple<int, int> valueTuple in nativeList3)
		{
			int item4 = valueTuple.Item1;
			int item5 = valueTuple.Item2;
			bool value2 = results[item5];
			results[item4] = value2;
		}
		nativeList3.Dispose();
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00087364 File Offset: 0x00085564
	private static void OcclusionSendUpdates(ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> pairsFound, ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> pairsLost, float networkTime)
	{
		BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> bufferList = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
		global::BasePlayer.OcclusionGatherFoundPairsToSend(pairsFound, bufferList, networkTime);
		global::BasePlayer.SendEntityDestroyMessages_AsyncState sendEntityDestroyMessages_AsyncState = Facepunch.Pool.Get<global::BasePlayer.SendEntityDestroyMessages_AsyncState>();
		global::BasePlayer.OcclusionGatherLostPairsToSend(pairsLost, sendEntityDestroyMessages_AsyncState.Pairs);
		using (PooledList<Task> pooledList = Facepunch.Pool.Get<PooledList<Task>>())
		{
			global::BasePlayer.SendEntityDestroyMessages(sendEntityDestroyMessages_AsyncState, pooledList);
			global::BasePlayer.SendEntitySnapshotsWithChildren(bufferList.ContentReadOnlySpan(), pooledList);
			global::BasePlayer.WaitForTasks(pooledList);
			Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref bufferList);
			Facepunch.Pool.Free<global::BasePlayer.SendEntityDestroyMessages_AsyncState>(ref sendEntityDestroyMessages_AsyncState);
		}
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x000873DC File Offset: 0x000855DC
	private unsafe static void OcclusionGatherFoundPairsToSend(ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> pairsFound, BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> toSendPairs, float networkTime)
	{
		ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> readOnlySpan = pairsFound;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			global::BasePlayer.OcclusionPlayerPair occlusionPlayerPair = *readOnlySpan[i];
			occlusionPlayerPair.to.lastPlayerVisibility[occlusionPlayerPair.from.net.ID.Value] = networkTime;
			if (occlusionPlayerPair.lastSeenStatus == global::BasePlayer.OcclusionLastSeenStatus.None)
			{
				toSendPairs.Add(new ValueTuple<global::BaseEntity, global::BasePlayer>(occlusionPlayerPair.from, occlusionPlayerPair.to));
			}
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x00087450 File Offset: 0x00085650
	private unsafe static void OcclusionGatherLostPairsToSend(ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> pairsLost, BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> toSendPairs)
	{
		ReadOnlySpan<global::BasePlayer.OcclusionPlayerPair> readOnlySpan = pairsLost;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			global::BasePlayer.OcclusionPlayerPair occlusionPlayerPair = *readOnlySpan[i];
			if (occlusionPlayerPair.lastSeenStatus == global::BasePlayer.OcclusionLastSeenStatus.Expired)
			{
				occlusionPlayerPair.to.lastPlayerVisibility.Remove(occlusionPlayerPair.from.net.ID.Value);
				toSendPairs.Add(new ValueTuple<global::BaseEntity, global::BasePlayer>(occlusionPlayerPair.from, occlusionPlayerPair.to));
			}
		}
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x000874C8 File Offset: 0x000856C8
	private static bool OcclusionUpdateFoundVisibility(global::BasePlayer from, global::BasePlayer to, float networkTime)
	{
		ulong value = to.net.ID.Value;
		if (from.lastPlayerVisibility.TryAdd(value, networkTime))
		{
			if (from.net.connection != null)
			{
				return true;
			}
		}
		else
		{
			from.lastPlayerVisibility[value] = networkTime;
		}
		return false;
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x00087514 File Offset: 0x00085714
	private static bool OcclusionUpdateLostVisibility(global::BasePlayer src, global::BasePlayer dst)
	{
		ulong value = dst.net.ID.Value;
		float num;
		return src.lastPlayerVisibility.Remove(value, out num) && src.net.connection != null;
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x00087554 File Offset: 0x00085754
	private static void OcclusionPlayerFound(global::BasePlayer player1, global::BasePlayer player2, float networkTime, bool ordered = true)
	{
		using (TimeWarning.New("OcclusionPlayerFound", 0))
		{
			if (!player2.limitNetworking && (!player2.isInvisible || player1.IsSpectating()) && !player2.IsSpectating() && global::BasePlayer.OcclusionUpdateFoundVisibility(player1, player2, networkTime))
			{
				player2.SendAsSnapshotWithChildren(player1, ordered);
			}
			if (!player1.OcclusionShouldSeeAllPlayers() && global::BasePlayer.OcclusionUpdateFoundVisibility(player2, player1, networkTime))
			{
				player1.SendAsSnapshotWithChildren(player2, ordered);
			}
		}
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x000875D8 File Offset: 0x000857D8
	private static void OcclusionPlayerLost(global::BasePlayer player1, global::BasePlayer player2)
	{
		using (TimeWarning.New("OcclusionPlayerLost", 0))
		{
			if (global::BasePlayer.OcclusionUpdateLostVisibility(player1, player2))
			{
				player2.DestroyOnClient(player1.net.connection);
			}
			if (!player2.OcclusionShouldSeeAllPlayers() && global::BasePlayer.OcclusionUpdateLostVisibility(player2, player1))
			{
				player1.DestroyOnClient(player2.net.connection);
			}
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x0008764C File Offset: 0x0008584C
	private global::BasePlayer.OcclusionLastSeenStatus OcclusionGetRecentlySeen(global::BasePlayer player, float networkTime)
	{
		ulong value = player.net.ID.Value;
		float num;
		if (!this.lastPlayerVisibility.TryGetValue(value, out num))
		{
			return global::BasePlayer.OcclusionLastSeenStatus.None;
		}
		if (networkTime - num < global::ServerOcclusion.OcclusionPollRate)
		{
			return global::BasePlayer.OcclusionLastSeenStatus.Valid;
		}
		return global::BasePlayer.OcclusionLastSeenStatus.Expired;
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x0008768C File Offset: 0x0008588C
	private bool OcclusionShouldSeeAllPlayers()
	{
		return this.IsSpectating() || this.isInvisible || (ConVar.AntiHack.server_occlusion_admin_bypass && (this.IsAdmin || this.IsDeveloper));
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x000876BC File Offset: 0x000858BC
	public void OcclusionMakeSubscribersForget()
	{
		ulong value = this.net.ID.Value;
		foreach (Network.Connection connection in this.net.group.subscribers)
		{
			(connection.player as global::BasePlayer).lastPlayerVisibility.Remove(value);
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x060016B5 RID: 5813 RVA: 0x00087738 File Offset: 0x00085938
	// (set) Token: 0x060016B6 RID: 5814 RVA: 0x00087740 File Offset: 0x00085940
	public bool wantsSpectate { get; set; }

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x060016B7 RID: 5815 RVA: 0x0008774C File Offset: 0x0008594C
	public bool IsBeingSpectated
	{
		get
		{
			return this.net != null && this.net.SubStrategy is global::BasePlayer.SpectatedSubStrategy;
		}
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x0008776C File Offset: 0x0008596C
	public ReadOnlySpan<global::BasePlayer> GetSpectators()
	{
		if (this.IsBeingSpectated)
		{
			return (this.net.SubStrategy as global::BasePlayer.SpectatedSubStrategy).GetSpectators();
		}
		return default(ReadOnlySpan<global::BasePlayer>);
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x000877A0 File Offset: 0x000859A0
	public void SetSpectateTeamInfo(bool state)
	{
		this.IsSpectatingTeamInfo = state;
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x000877AC File Offset: 0x000859AC
	private void Tick_Spectator()
	{
		int num = 0;
		if (this.serverInput.WasJustPressed(global::BUTTON.JUMP))
		{
			num++;
		}
		if (this.serverInput.WasJustPressed(global::BUTTON.DUCK))
		{
			num--;
		}
		if (num != 0)
		{
			this.SpectateOffset += num;
			using (TimeWarning.New("UpdateSpectateTarget", 0))
			{
				this.UpdateSpectateTarget(this.spectateFilter, false);
			}
		}
		if (this.lastSpectateTeamInfoUpdate > 0.5f && this.IsSpectatingTeamInfo)
		{
			this.lastSpectateTeamInfoUpdate = 0f;
			SpectateTeamInfo spectateTeamInfo = Facepunch.Pool.Get<SpectateTeamInfo>();
			spectateTeamInfo.teams = Facepunch.Pool.Get<List<SpectateTeam>>();
			spectateTeamInfo.teams.Clear();
			foreach (KeyValuePair<ulong, global::RelationshipManager.PlayerTeam> keyValuePair in global::RelationshipManager.ServerInstance.teams)
			{
				SpectateTeam spectateTeam = Facepunch.Pool.Get<SpectateTeam>();
				spectateTeam.teamId = keyValuePair.Key;
				spectateTeam.teamMembers = Facepunch.Pool.Get<List<PlayerTeam.TeamMember>>();
				spectateTeam.teamMembers.Clear();
				foreach (ulong playerID in keyValuePair.Value.members)
				{
					PlayerTeam.TeamMember teamMember = Facepunch.Pool.Get<PlayerTeam.TeamMember>();
					teamMember.userID = playerID;
					global::BasePlayer basePlayer = global::RelationshipManager.FindByID(playerID);
					teamMember.displayName = ((basePlayer != null) ? basePlayer.displayName : (SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(playerID) ?? "DEAD"));
					teamMember.healthFraction = ((basePlayer != null && basePlayer.IsAlive()) ? basePlayer.healthFraction : 0f);
					teamMember.position = ((basePlayer != null) ? basePlayer.transform.position : Vector3.zero);
					teamMember.online = (basePlayer != null && !basePlayer.IsSleeping());
					teamMember.wounded = (basePlayer != null && basePlayer.IsWounded());
					spectateTeam.teamMembers.Add(teamMember);
				}
				spectateTeamInfo.teams.Add(spectateTeam);
			}
			base.ClientRPC(global::RpcTarget.Player("ReceiveSpectateTeamInfo", this), spectateTeamInfo);
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x00087A54 File Offset: 0x00085C54
	public void UpdateSpectateTarget(string strName, bool invalidateIfNone = false)
	{
		if (Interface.CallHook("CanSpectateTarget", this, strName) != null)
		{
			return;
		}
		this.spectateFilter = strName;
		IEnumerable<global::BasePlayer> source = from x in global::BasePlayer.activePlayerList
		where !x.IsSpectating() && !x.IsDead() && !x.IsSleeping()
		select x;
		if (strName.Length > 0)
		{
			source = from x in source
			where x.displayName.Contains(this.spectateFilter, CompareOptions.IgnoreCase) || x.UserIDString.Contains(this.spectateFilter)
			where x != this
			select x;
		}
		source = from x in source
		orderby x.displayName
		select x;
		global::BasePlayer[] array = source.ToArray<global::BasePlayer>();
		if (array.Length == 0)
		{
			this.ChatMessage("No valid spectate targets for filter " + this.spectateFilter + "!");
			if (invalidateIfNone)
			{
				this.SpectatePlayer(null);
			}
			return;
		}
		global::BasePlayer basePlayer = array[this.SpectateOffset % array.Length];
		if (basePlayer != null)
		{
			this.SpectatePlayer(basePlayer);
		}
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x00087B44 File Offset: 0x00085D44
	public void UpdateSpectateTarget(ulong id)
	{
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (basePlayer != null && basePlayer.userID == id)
			{
				this.spectateFilter = string.Empty;
				this.SpectatePlayer(basePlayer);
				break;
			}
		}
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x00087BBC File Offset: 0x00085DBC
	private unsafe void DropSpectators()
	{
		ISubscriberStrategy subStrategy = this.net.SubStrategy;
		global::BasePlayer.SpectatedSubStrategy spectatedSubStrategy = subStrategy as global::BasePlayer.SpectatedSubStrategy;
		if (spectatedSubStrategy != null)
		{
			ReadOnlySpan<global::BasePlayer> spectators = spectatedSubStrategy.GetSpectators();
			for (int i = 0; i < spectators.Length; i++)
			{
				object obj = *spectators[i];
				obj.UpdateSpectateTarget(obj.spectateFilter, true);
			}
			return;
		}
		if (!(subStrategy is global::BasePlayer.SpectatorSubStrategy))
		{
			return;
		}
		this.StopSpectating();
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x060016BE RID: 5822 RVA: 0x00087C20 File Offset: 0x00085E20
	public global::BasePlayer SpectatingTarget
	{
		get
		{
			return this.spectatingTarget;
		}
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x00087C28 File Offset: 0x00085E28
	private void SpectatePlayer(global::BasePlayer target)
	{
		if (target == this)
		{
			return;
		}
		if (this.spectatingTarget)
		{
			global::BasePlayer.SpectatedSubStrategy spectatedSubStrategy = this.spectatingTarget.net.SubStrategy as global::BasePlayer.SpectatedSubStrategy;
			if (spectatedSubStrategy.RemoveSpectator(this))
			{
				Facepunch.Pool.Free<global::BasePlayer.SpectatedSubStrategy>(ref spectatedSubStrategy);
				this.spectatingTarget.net.SubStrategy = Network.Server.DefaultSubscriberStrategy;
			}
		}
		if (target != null)
		{
			this.ChatMessage("Spectating: " + target.displayName);
			global::BasePlayer.SpectatedSubStrategy spectatedSubStrategy2 = target.net.SubStrategy as global::BasePlayer.SpectatedSubStrategy;
			if (spectatedSubStrategy2 != null)
			{
				spectatedSubStrategy2.AddSpectator(this);
			}
			else
			{
				global::BasePlayer.SpectatedSubStrategy spectatedSubStrategy3 = Facepunch.Pool.Get<global::BasePlayer.SpectatedSubStrategy>();
				spectatedSubStrategy3.AddSpectator(this);
				target.net.SubStrategy = spectatedSubStrategy3;
			}
			using (TimeWarning.New("SendEntitySnapshot", 0))
			{
				if (global::ServerOcclusion.OcclusionEnabled && global::BasePlayer.UseOcclusionV2)
				{
					global::BasePlayer.OcclusionFrameCache.Add(new ValueTuple<ulong, ulong>(target.net.ID.Value, this.net.ID.Value));
				}
				this.SendEntitySnapshot(target);
			}
			base.ClientRPC(global::RpcTarget.Player("SpectateTarget", this), target.net.ID);
		}
		else
		{
			NetworkableId arg = default(NetworkableId);
			base.ClientRPC(global::RpcTarget.Player("SpectateTarget", this), arg);
		}
		this.spectatingTarget = target;
		global::BasePlayer.SpectatorSubStrategy spectatorSubStrategy = this.net.SubStrategy as global::BasePlayer.SpectatorSubStrategy;
		if (spectatorSubStrategy != null)
		{
			spectatorSubStrategy.SpectatedPlayer = target;
		}
		else
		{
			global::BasePlayer.SpectatorSubStrategy spectatorSubStrategy2 = Facepunch.Pool.Get<global::BasePlayer.SpectatorSubStrategy>();
			spectatorSubStrategy2.SpectatedPlayer = target;
			this.net.SubStrategy = spectatorSubStrategy2;
		}
		if (this.spectatingTarget)
		{
			if (!this.net.subscriber.IsSubscribed(this.spectatingTarget.net.group))
			{
				this.ClearEntityQueue(null);
				this.SendEntitySnapshot(this);
				this.net.InvalidateSubscriptions(2);
				return;
			}
		}
		else if (!this.net.subscriber.IsSubscribed(this.net.group))
		{
			this.ClearEntityQueue(null);
			this.SendEntitySnapshot(this);
			this.net.InvalidateSubscriptions(2);
		}
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x00087E4C File Offset: 0x0008604C
	public void StartSpectating()
	{
		if (this.IsSpectating())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerSpectate", this, this.spectateFilter) != null)
		{
			return;
		}
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Spectating, true);
		base.gameObject.SetLayerRecursive(10);
		base.CancelInvoke(new Action(this.InventoryUpdate));
		this.ChatMessage("Becoming Spectator");
		this.UpdateSpectateTarget(this.spectateFilter, true);
		global::BaseEntity.Query.Server.RemovePlayer(this);
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00087EC4 File Offset: 0x000860C4
	public void StopSpectating()
	{
		if (!this.IsSpectating())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerSpectateEnd", this, this.spectateFilter) != null)
		{
			return;
		}
		if (this.spectatingTarget)
		{
			global::BasePlayer.SpectatedSubStrategy spectatedSubStrategy = this.spectatingTarget.net.SubStrategy as global::BasePlayer.SpectatedSubStrategy;
			if (spectatedSubStrategy.RemoveSpectator(this))
			{
				Facepunch.Pool.Free<global::BasePlayer.SpectatedSubStrategy>(ref spectatedSubStrategy);
				this.spectatingTarget.net.SubStrategy = Network.Server.DefaultSubscriberStrategy;
			}
		}
		this.spectatingTarget = null;
		global::BasePlayer.SpectatorSubStrategy spectatorSubStrategy = this.net.SubStrategy as global::BasePlayer.SpectatorSubStrategy;
		Facepunch.Pool.Free<global::BasePlayer.SpectatorSubStrategy>(ref spectatorSubStrategy);
		this.net.SubStrategy = Network.Server.DefaultSubscriberStrategy;
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Spectating, false);
		base.gameObject.SetLayerRecursive(17);
		global::BaseEntity.Query.Server.RemovePlayer(this);
		global::BaseEntity.Query.Server.AddPlayer(this);
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x00087F94 File Offset: 0x00086194
	public void Teleport(global::BasePlayer player)
	{
		this.Teleport(player.transform.position);
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x00087FA8 File Offset: 0x000861A8
	public void Teleport(string strName, bool playersOnly)
	{
		global::BaseEntity[] array = global::BaseEntity.Util.FindTargets(strName, playersOnly);
		if (array == null || array.Length == 0)
		{
			return;
		}
		global::BaseEntity baseEntity = array[UnityEngine.Random.Range(0, array.Length)];
		this.Teleport(baseEntity.transform.position);
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x00087FE4 File Offset: 0x000861E4
	public void TeleportToNearestTargetEntity(string entityName, int index)
	{
		global::BaseEntity[] array = global::BaseEntity.Util.FindTargets(entityName, false);
		if (array == null || array.Length == 0)
		{
			return;
		}
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			pooledList.AddRange(from entity in array
			orderby Vector3.SqrMagnitude(entity.transform.position - base.transform.position)
			select entity);
			Vector3 position = Vector3.zero;
			if (index <= 0)
			{
				position = pooledList[0].transform.position;
			}
			else if (index >= array.Length)
			{
				PooledList<global::BaseEntity> pooledList2 = pooledList;
				position = pooledList2[pooledList2.Count - 1].transform.position;
			}
			else
			{
				position = pooledList[index].transform.position;
			}
			this.Teleport(position);
		}
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x00088094 File Offset: 0x00086294
	public void Teleport(Vector3 position)
	{
		this.MovePosition(position, true);
		base.ClientRPC(global::RpcTarget.Player("ForcePositionTo", this), position);
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x000880B0 File Offset: 0x000862B0
	public void CopyRotation(global::BasePlayer player)
	{
		this.viewAngles = player.viewAngles;
		base.SendNetworkUpdate_Position();
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x000880C4 File Offset: 0x000862C4
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3)
	})]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void UpdateSpectatePositionFromDebugCamera(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsSpectating() || !ConVar.Global.updateNetworkPositionWithDebugCameraWhileSpectating)
		{
			return;
		}
		Vector3 position = msg.read.Vector3();
		base.transform.position = position;
		base.SetParent(null, false, false);
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x00088104 File Offset: 0x00086304
	[global::BaseEntity.RPC_Server]
	private void NotifyDebugCameraEnded(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsSpectating() || !ConVar.Global.updateNetworkPositionWithDebugCameraWhileSpectating)
		{
			return;
		}
		this.UpdateSpectateTarget(this.spectateFilter, false);
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00088124 File Offset: 0x00086324
	public TimeSince TimeSinceLastWaterSplash
	{
		get
		{
			return this.timeSinceLastWaterSplash;
		}
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x0008812C File Offset: 0x0008632C
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !this.IsSleeping() && this.IsAlive() && !this.InSafeZone() && !(splashType == null) && splashType.shortname != null && (splashType == global::WaterTypes.RadioactiveWaterItemDef || splashType == global::WaterTypes.WaterItemDef || splashType == global::WaterTypes.SaltWaterItemDef);
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x00088194 File Offset: 0x00086394
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		this.CheckWaterRadiation(splashType, amount);
		this.CheckWater(splashType, amount);
		return amount;
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x000881A8 File Offset: 0x000863A8
	public int DoSplashFunWater(global::ItemDefinition splashType, int amount)
	{
		this.CheckWaterRadiation(splashType, amount);
		return amount;
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x000881B4 File Offset: 0x000863B4
	private void CheckWaterRadiation(global::ItemDefinition splashType, int amount)
	{
		if (splashType == global::WaterTypes.RadioactiveWaterItemDef)
		{
			float num = (float)amount * global::Radiation.MaterialToRadsRatio;
			num = Mathf.Max(num, 0.5f);
			this.ApplyRadiation(num, true);
		}
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x000881EC File Offset: 0x000863EC
	private void CheckWater(global::ItemDefinition splashType, int amount)
	{
		if (splashType == global::WaterTypes.WaterItemDef || splashType == global::WaterTypes.SaltWaterItemDef)
		{
			float num = (float)amount * 0.01f;
			num = Mathf.Max(num, 5f);
			this.timeSinceLastWaterSplash = 0f;
			if (this.baseProtection.amounts[4] <= 0f)
			{
				this.metabolism.wetness.Add(num);
			}
		}
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00088260 File Offset: 0x00086460
	public void AddNeabyStash(global::StashContainer newStash)
	{
		if (newStash == null)
		{
			return;
		}
		using (List<global::BasePlayer.NearbyStash>.Enumerator enumerator = this.nearbyStashes.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Entity == newStash)
				{
					return;
				}
			}
		}
		if (this.nearbyStashes.Count == 0)
		{
			base.InvokeRepeating(new Action(this.CheckStashRevealInvoke), 0f, global::StashContainer.PlayerDetectionTickRate);
		}
		this.nearbyStashes.Add(new global::BasePlayer.NearbyStash(newStash));
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x00088300 File Offset: 0x00086500
	public void RemoveNearbyStash(global::StashContainer stash)
	{
		for (int i = 0; i < this.nearbyStashes.Count; i++)
		{
			if (!(this.nearbyStashes[i].Entity != stash))
			{
				this.nearbyStashes.RemoveAt(i);
				break;
			}
		}
		if (this.nearbyStashes.Count == 0)
		{
			base.CancelInvoke(new Action(this.CheckStashRevealInvoke));
		}
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x0008836C File Offset: 0x0008656C
	private void CheckStashRevealInvoke()
	{
		for (int i = 0; i < this.nearbyStashes.Count; i++)
		{
			global::BasePlayer.NearbyStash nearbyStash = this.nearbyStashes[i];
			if (nearbyStash.Entity == null || nearbyStash.Entity.IsDestroyed)
			{
				this.nearbyStashes.RemoveAt(i);
			}
			else if (nearbyStash.Entity.IsHidden() && nearbyStash.Entity.PlayerInRange(this))
			{
				nearbyStash.LookingAtTime += global::StashContainer.PlayerDetectionTickRate;
				if (nearbyStash.LookingAtTime >= nearbyStash.Entity.uncoverTime)
				{
					if (Interface.CallHook("CanSeeStash", this, nearbyStash.Entity) != null)
					{
						return;
					}
					nearbyStash.Entity.SetHidden(false);
					Facepunch.Rust.Analytics.Azure.OnStashRevealed(this, nearbyStash.Entity);
					Interface.CallHook("OnStashExposed", nearbyStash.Entity, this);
				}
			}
			else
			{
				nearbyStash.LookingAtTime = 0f;
			}
		}
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x0008845C File Offset: 0x0008665C
	public override float GetThreatLevel()
	{
		this.EnsureUpdated();
		return this.cachedThreatLevel;
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x0008846C File Offset: 0x0008666C
	public void EnsureUpdated()
	{
		if (UnityEngine.Time.realtimeSinceStartup - this.lastUpdateTime < 30f)
		{
			return;
		}
		this.lastUpdateTime = UnityEngine.Time.realtimeSinceStartup;
		this.cachedThreatLevel = 0f;
		if (!this.IsSleeping())
		{
			if (Interface.CallHook("OnThreatLevelUpdate", this) != null)
			{
				return;
			}
			if (this.inventory.containerWear.itemList.Count > 2)
			{
				this.cachedThreatLevel += 1f;
			}
			foreach (global::Item item in this.inventory.containerBelt.itemList)
			{
				global::BaseEntity heldEntity = item.GetHeldEntity();
				if (heldEntity && heldEntity is global::BaseProjectile && !(heldEntity is global::BowWeapon))
				{
					this.cachedThreatLevel += 2f;
					break;
				}
			}
		}
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x00088564 File Offset: 0x00086764
	public override bool IsHostile()
	{
		object obj = Interface.CallHook("CanEntityBeHostile", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.State.unHostileTimestamp > TimeEx.currentTimestamp;
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x000885A0 File Offset: 0x000867A0
	public virtual float GetHostileDuration()
	{
		return Mathf.Clamp((float)(this.State.unHostileTimestamp - TimeEx.currentTimestamp), 0f, float.PositiveInfinity);
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x000885C4 File Offset: 0x000867C4
	public void SetHostilePauseTime(float duration = 2f)
	{
		this.hostilePauseTime = UnityEngine.Time.realtimeSinceStartup + duration;
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x000885D4 File Offset: 0x000867D4
	private bool IsHostilePaused()
	{
		return UnityEngine.Time.realtimeSinceStartup < this.hostilePauseTime;
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x000885E4 File Offset: 0x000867E4
	public override void MarkHostileFor(float duration = 60f)
	{
		if (Interface.CallHook("OnEntityMarkHostile", this, duration) != null)
		{
			return;
		}
		if (this.IsHostilePaused())
		{
			return;
		}
		double currentTimestamp = TimeEx.currentTimestamp;
		double val = currentTimestamp + (double)duration;
		this.State.unHostileTimestamp = Math.Max(this.State.unHostileTimestamp, val);
		this.DirtyPlayerState();
		double num = Math.Max(this.State.unHostileTimestamp - currentTimestamp, 0.0);
		base.ClientRPC(global::RpcTarget.Player("SetHostileLength", this), (float)num);
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x0008866C File Offset: 0x0008686C
	public void MarkWeaponDrawnDuration(float newDuration)
	{
		float num = this.weaponDrawnDuration;
		this.weaponDrawnDuration = newDuration;
		if ((float)Mathf.FloorToInt(newDuration) != num)
		{
			base.ClientRPC(global::RpcTarget.Player("SetWeaponDrawnDuration", this), this.weaponDrawnDuration);
		}
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x000886A8 File Offset: 0x000868A8
	public void AddWeaponDrawnDuration(float duration)
	{
		this.MarkWeaponDrawnDuration(this.weaponDrawnDuration + duration);
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x060016DB RID: 5851 RVA: 0x000886B8 File Offset: 0x000868B8
	// (set) Token: 0x060016DC RID: 5852 RVA: 0x000886C0 File Offset: 0x000868C0
	public global::InputState serverInput { get; private set; } = new global::InputState();

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x060016DD RID: 5853 RVA: 0x000886CC File Offset: 0x000868CC
	// (set) Token: 0x060016DE RID: 5854 RVA: 0x000886D4 File Offset: 0x000868D4
	public int StableIndex { get; set; } = -1;

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x060016DF RID: 5855 RVA: 0x000886E0 File Offset: 0x000868E0
	public float timeSinceLastTick
	{
		get
		{
			if (this.lastTickTime == 0f)
			{
				return 0f;
			}
			return UnityEngine.Time.time - this.lastTickTime;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00088704 File Offset: 0x00086904
	public float timeSinceLastStall
	{
		get
		{
			if (this.lastStallTime == 0f)
			{
				return 60f;
			}
			return UnityEngine.Time.time - this.lastStallTime;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00088728 File Offset: 0x00086928
	public float IdleTime
	{
		get
		{
			if (this.lastInputTime == 0f)
			{
				return 0f;
			}
			return UnityEngine.Time.time - this.lastInputTime;
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x060016E2 RID: 5858 RVA: 0x0008874C File Offset: 0x0008694C
	public bool isStalled
	{
		get
		{
			if (this.IsDead() || this.IsSleeping())
			{
				this.lastStallTime = 0f;
				return false;
			}
			if (this.stallProtectionTime <= 0f && this.timeSinceLastTick != 0f && this.timeSinceLastTick > ConVar.AntiHack.rpcstallthreshold)
			{
				this.lastStallTime = UnityEngine.Time.time;
				return true;
			}
			return false;
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x060016E3 RID: 5859 RVA: 0x000887AC File Offset: 0x000869AC
	public bool wasStalled
	{
		get
		{
			return this.stallProtectionTime <= 0f && (this.isStalled || this.timeSinceLastStall < ConVar.AntiHack.rpcstallfade);
		}
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x000887D4 File Offset: 0x000869D4
	public void OnReceivedTick(NetRead read)
	{
		using (TimeWarning.New("OnReceiveTickFromStream", 0))
		{
			PlayerTick playerTick;
			using (TimeWarning.New("PlayerTick.Deserialize", 0))
			{
				playerTick = read.ProtoDelta<PlayerTick>(this.lastReceivedTick);
			}
			using (TimeWarning.New("RecordPacket", 0))
			{
				this.net.connection.RecordPacket(15, playerTick);
			}
			using (TimeWarning.New("PlayerTick.Copy", 0))
			{
				PlayerTick playerTick2 = this.lastReceivedTick;
				if (playerTick2 != null)
				{
					playerTick2.Dispose();
				}
				this.lastReceivedTick = playerTick.Copy();
			}
			using (TimeWarning.New("OnReceiveTick", 0))
			{
				this.OnReceiveTick(playerTick, this.wasStalled);
			}
			this.lastTickTime = UnityEngine.Time.time;
			this.rawTicksPerSecond.Increment();
			playerTick.Dispose();
		}
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x00088900 File Offset: 0x00086B00
	public void OnReceivedVoice(byte[] data)
	{
		if (Interface.CallHook("OnPlayerVoice", this, data) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.VoiceData);
		netWrite.EntityID(this.net.ID);
		netWrite.BytesWithSize(data, false);
		float num = 0f;
		if (this.HasPlayerFlag(global::BasePlayer.PlayerFlags.VoiceRangeBoost))
		{
			num = ConVar.Voice.voiceRangeBoostAmount;
		}
		List<Network.Connection> connectionsWithin = global::BaseNetworkable.GetConnectionsWithin(base.transform.position, 100f + num, true, true, true);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.VoiceData, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(connectionsWithin)
		{
			priority = Priority.Immediate
		});
		if (this.activeTelephone != null)
		{
			this.activeTelephone.OnReceivedVoiceFromUser(data);
		}
		if (SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance != null)
		{
			SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnVoiceChat(this);
		}
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x00088A20 File Offset: 0x00086C20
	public void ResetInputIdleTime()
	{
		this.lastInputTime = UnityEngine.Time.time;
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x00088A30 File Offset: 0x00086C30
	internal void EACStateUpdate(in global::BasePlayer.CachedState tickState)
	{
		if (this.IsReceivingSnapshot)
		{
			return;
		}
		global::EACServer.LogPlayerTick(this.net, tickState);
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x00088A48 File Offset: 0x00086C48
	public void AddReceiveTickListener(global::IReceivePlayerTickListener listener)
	{
		if (this.receiveTickListeners == null)
		{
			return;
		}
		if (this.receiveTickListeners.Contains(listener))
		{
			return;
		}
		this.receiveTickListeners.Add(listener);
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x00088A70 File Offset: 0x00086C70
	public void RemoveReceiveTickListener(global::IReceivePlayerTickListener listener)
	{
		this.receiveTickListeners.Remove(listener);
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x00088A80 File Offset: 0x00086C80
	private void OnReceiveTick(PlayerTick msg, bool wasPlayerStalled)
	{
		if (msg.inputState != null)
		{
			this.serverInput.Flip(msg.inputState);
		}
		if (Interface.CallHook("OnPlayerTick", this, msg, wasPlayerStalled) != null)
		{
			return;
		}
		if (this.serverInput.current.buttons != this.serverInput.previous.buttons)
		{
			this.ResetInputIdleTime();
		}
		if (Interface.CallHook("OnPlayerInput", this, this.serverInput) != null)
		{
			return;
		}
		if (this.IsReceivingSnapshot)
		{
			return;
		}
		if (this.IsSpectating())
		{
			using (TimeWarning.New("Tick_Spectator", 0))
			{
				this.Tick_Spectator();
			}
			return;
		}
		if (this.IsDead())
		{
			return;
		}
		if (this.IsSleeping())
		{
			if (this.serverInput.WasJustPressed(global::BUTTON.FIRE_PRIMARY) || this.serverInput.WasJustPressed(global::BUTTON.FIRE_SECONDARY) || this.serverInput.WasJustPressed(global::BUTTON.JUMP) || this.serverInput.WasJustPressed(global::BUTTON.DUCK))
			{
				this.EndSleeping();
				base.SendNetworkUpdateImmediate();
			}
			this.UpdateActiveItem(default(ItemId));
			return;
		}
		if (this.IsRestrained && this.restraintItemId != null && this.restraintItemId != null)
		{
			this.UpdateActiveItem(this.restraintItemId.Value);
		}
		else if (!this.Belt.CanHoldItem())
		{
			this.UpdateActiveItem(default(ItemId));
		}
		else
		{
			this.UpdateActiveItem(msg.activeItem);
		}
		this.UpdateModelStateFromTick(msg);
		if (float.IsNaN(this.modelState.ducking) || float.IsInfinity(this.modelState.ducking))
		{
			this.Kick("Kicked: invalid modelstate", true);
			return;
		}
		this.modelState.ducking = Mathf.Clamp01(this.modelState.ducking);
		if (this.IsIncapacitated())
		{
			return;
		}
		this.ForwardReceiveTickToListeners(msg);
		if (this.isMounted)
		{
			this.GetMounted().PlayerServerInput(this.serverInput, this);
		}
		this.UpdatePositionFromTick(msg, wasPlayerStalled);
		this.UpdateRotationFromTick(msg);
		global::BaseMission.MissionInstance missionInstance;
		if (this.TryGetActiveMissionInstance(out missionInstance) && missionInstance.status == global::BaseMission.MissionStatus.Active && missionInstance.NeedsPlayerInput())
		{
			this.ProcessMissionEvent(global::BaseMission.MissionEventType.PLAYER_TICK, this.net.ID, 0f);
		}
		if (global::TutorialIsland.EnforceTrespassChecks && !this.IsAdmin && !this.IsNpc && this.net != null && this.net.group != null)
		{
			if (this.net.group.restricted)
			{
				bool flag = false;
				if (!this.IsInTutorial)
				{
					flag = true;
				}
				else
				{
					global::TutorialIsland currentTutorialIsland = this.GetCurrentTutorialIsland();
					if (currentTutorialIsland == null || currentTutorialIsland.net.group != this.net.group)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					this.tutorialKickTime = 0f;
					return;
				}
				this.tutorialKickTime += UnityEngine.Time.deltaTime;
				if (this.tutorialKickTime > 3f)
				{
					Debug.LogWarning(string.Format("Killing player {0}/{1} as they are on a tutorial island that doesn't belong them", this.displayName, this.userID.Get()));
					base.Hurt(999f);
					this.tutorialKickTime = 0f;
					return;
				}
			}
			else if (this.IsInTutorial && !this.net.group.restricted)
			{
				bool flag2 = false;
				global::TutorialIsland currentTutorialIsland2 = this.GetCurrentTutorialIsland();
				if (currentTutorialIsland2 == null || currentTutorialIsland2.net.group != this.net.group)
				{
					flag2 = true;
				}
				if (flag2)
				{
					this.tutorialKickTime += UnityEngine.Time.deltaTime;
					if (this.tutorialKickTime > 3f)
					{
						Debug.LogWarning(string.Format("Killing player {0}/{1} as they are no longer on a tutorial island and are marked as being in a tutorial", this.displayName, this.userID.Get()));
						base.Hurt(999f);
						this.tutorialKickTime = 0f;
						return;
					}
				}
				else
				{
					this.tutorialKickTime = 0f;
				}
			}
		}
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x00088E78 File Offset: 0x00087078
	private void RemoveReceiveTickListenersOnDeath()
	{
		for (int i = this.receiveTickListeners.Count - 1; i >= 0; i--)
		{
			global::IReceivePlayerTickListener receivePlayerTickListener = this.receiveTickListeners[i];
			if (receivePlayerTickListener == null)
			{
				this.receiveTickListeners.RemoveAt(i);
			}
			else if (receivePlayerTickListener.ShouldRemoveOnPlayerDeath())
			{
				this.receiveTickListeners.Remove(receivePlayerTickListener);
			}
		}
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x00088ED0 File Offset: 0x000870D0
	private void ForwardReceiveTickToListeners(PlayerTick msg)
	{
		if (this.receiveTickListeners == null)
		{
			return;
		}
		for (int i = this.receiveTickListeners.Count - 1; i >= 0; i--)
		{
			global::IReceivePlayerTickListener receivePlayerTickListener = this.receiveTickListeners[i];
			if (receivePlayerTickListener == null)
			{
				this.receiveTickListeners.RemoveAt(i);
			}
			else
			{
				receivePlayerTickListener.OnReceivePlayerTick(this, msg);
			}
		}
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x00088F24 File Offset: 0x00087124
	public void ApplyStallProtection(float time)
	{
		this.stallProtectionTime = Mathf.Max(time, this.stallProtectionTime);
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x00088F38 File Offset: 0x00087138
	public void UpdateActiveItem(ItemId itemID)
	{
		Assert.IsTrue(base.isServer, "Realm should be server!");
		if (this.svActiveItemID == itemID)
		{
			return;
		}
		if (this.equippingBlocked)
		{
			itemID = default(ItemId);
		}
		global::Item item = this.inventory.containerBelt.FindItemByUID(itemID);
		if (this.IsItemHoldRestricted(item))
		{
			itemID = default(ItemId);
		}
		global::Item activeItem = this.GetActiveItem();
		if (Interface.CallHook("OnActiveItemChange", this, activeItem, itemID) != null)
		{
			return;
		}
		this.svActiveItemID = default(ItemId);
		if (activeItem != null)
		{
			global::HeldEntity heldEntity = activeItem.GetHeldEntity() as global::HeldEntity;
			if (heldEntity != null)
			{
				heldEntity.SetHeld(false);
			}
		}
		this.svActiveItemID = itemID;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		global::Item activeItem2 = this.GetActiveItem();
		if (activeItem2 != null)
		{
			global::HeldEntity heldEntity2 = activeItem2.GetHeldEntity() as global::HeldEntity;
			if (heldEntity2 != null)
			{
				heldEntity2.SetHeld(true);
			}
			this.NotifyGesturesNewItemEquipped();
		}
		this.inventory.UpdatedVisibleHolsteredItems();
		Interface.CallHook("OnActiveItemChanged", this, activeItem, activeItem2);
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x00089038 File Offset: 0x00087238
	internal void UpdateModelStateFromTick(PlayerTick tick)
	{
		if (tick.modelState == null)
		{
			return;
		}
		if (ModelState.Equal(this.modelStateTick, tick.modelState))
		{
			return;
		}
		if (this.modelStateTick != null)
		{
			this.modelStateTick.ResetToPool();
		}
		this.modelStateTick = tick.modelState;
		tick.modelState = null;
		this.tickNeedsFinalizing = true;
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x00089090 File Offset: 0x00087290
	internal void UpdatePositionFromTick(PlayerTick tick, bool wasPlayerStalled)
	{
		if (tick.position.IsNaNOrInfinity() || tick.eyePos.IsNaNOrInfinity())
		{
			this.Kick("Kicked: Invalid Position", true);
			return;
		}
		if (tick.parentID != this.parentEntity.uid)
		{
			return;
		}
		this.tickDistancePausetime = Mathf.Max(0f, this.tickDistancePausetime - this.tickDeltaTime);
		if (this.isMounted || (this.modelState != null && this.modelState.mounted) || (this.modelStateTick != null && this.modelStateTick.mounted))
		{
			return;
		}
		if (this.IsWounded() && this.IsRestrained)
		{
			return;
		}
		if (wasPlayerStalled)
		{
			float num = Vector3.Distance(tick.position, this.tickInterpolator.EndPoint);
			if (num > 0.01f)
			{
				global::AntiHack.ResetTimer(this);
			}
			if (num > 0.5f)
			{
				base.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", this), this.tickInterpolator.EndPoint, this.parentEntity.uid);
			}
			return;
		}
		if (!global::AntiHack.ShouldIgnore(this))
		{
			float num2 = Vector3.Distance(tick.position, this.tickInterpolator.EndPoint);
			float tick_max_distance = ConVar.AntiHack.tick_max_distance;
			float f = (ConVar.AntiHack.flyhack_protection <= 0 || this.isInAir || this.RecentlyInAir(1f)) ? ConVar.AntiHack.tick_max_distance_falling : tick_max_distance;
			float f2 = base.HasParent() ? ConVar.AntiHack.tick_max_distance_parented : tick_max_distance;
			float f3 = (this.tickDistancePausetime > 0f) ? ConVar.AntiHack.tick_distance_forgiveness : tick_max_distance;
			float num3 = Mathx.Max(tick_max_distance, f, f2, f3);
			if (num2 > num3)
			{
				global::AntiHack.Log(this, global::AntiHackType.Ticks, string.Concat(new string[]
				{
					"moved too far between ticks: ",
					num2.ToString(),
					" units. Max dist: ",
					num3.ToString(),
					" "
				}), true);
				global::AntiHack.ResetTimer(this);
				base.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", this), this.tickInterpolator.EndPoint, this.parentEntity.uid);
				return;
			}
		}
		this.tickInterpolator.AddPoint(tick.position);
		if (ConVar.Server.UsePlayerUpdateJobs > 0 && this.StableIndex != -1)
		{
			global::BasePlayer.TickCache.AddTick(this, tick.position);
		}
		this.tickNeedsFinalizing = true;
	}

	// Token: 0x060016F1 RID: 5873 RVA: 0x000892C4 File Offset: 0x000874C4
	internal void UpdateRotationFromTick(PlayerTick tick)
	{
		if (tick.inputState == null)
		{
			return;
		}
		if (tick.inputState.aimAngles.IsNaNOrInfinity())
		{
			this.Kick("Kicked: Invalid Rotation", true);
			return;
		}
		if (tick.inputState.mouseDelta.IsNaNOrInfinity())
		{
			this.Kick("Kicked: Invalid Rotation", true);
			return;
		}
		this.tickMouseDelta = tick.inputState.mouseDelta;
		this.tickViewAngles = tick.inputState.aimAngles;
		this.tickNeedsFinalizing = true;
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x00089344 File Offset: 0x00087544
	public void UpdateEstimatedVelocity(Vector3 lastPos, Vector3 currentPos, float deltaTime)
	{
		this.estimatedVelocity = (currentPos - lastPos) / deltaTime;
		this.estimatedSpeed = this.estimatedVelocity.magnitude;
		this.estimatedSpeed2D = this.estimatedVelocity.Magnitude2D();
		if (this.estimatedSpeed < 0.01f)
		{
			this.estimatedSpeed = 0f;
		}
		if (this.estimatedSpeed2D < 0.01f)
		{
			this.estimatedSpeed2D = 0f;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x060016F3 RID: 5875 RVA: 0x000893BC File Offset: 0x000875BC
	internal float TickDeltaTime
	{
		get
		{
			return this.tickDeltaTime;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x060016F4 RID: 5876 RVA: 0x000893C4 File Offset: 0x000875C4
	// (set) Token: 0x060016F5 RID: 5877 RVA: 0x000893CC File Offset: 0x000875CC
	public Vector3 tickViewAngles { get; private set; }

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x060016F6 RID: 5878 RVA: 0x000893D8 File Offset: 0x000875D8
	// (set) Token: 0x060016F7 RID: 5879 RVA: 0x000893E0 File Offset: 0x000875E0
	public Vector3 tickMouseDelta { get; private set; }

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x060016F8 RID: 5880 RVA: 0x000893EC File Offset: 0x000875EC
	internal global::TickInterpolator TickInterpolator
	{
		get
		{
			return this.tickInterpolator;
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x060016F9 RID: 5881 RVA: 0x000893F4 File Offset: 0x000875F4
	public int tickHistoryCapacity
	{
		get
		{
			return Mathf.Max(1, Mathf.CeilToInt(this.ticksPerSecond.Calculate() * ConVar.AntiHack.tickhistorytime));
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x060016FA RID: 5882 RVA: 0x00089414 File Offset: 0x00087614
	public Matrix4x4 tickHistoryMatrix
	{
		get
		{
			if (!base.transform.parent)
			{
				return Matrix4x4.identity;
			}
			return base.transform.parent.localToWorldMatrix;
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x060016FB RID: 5883 RVA: 0x00089440 File Offset: 0x00087640
	// (set) Token: 0x060016FC RID: 5884 RVA: 0x00089448 File Offset: 0x00087648
	public ulong rawTickCount { get; set; }

	// Token: 0x060016FD RID: 5885 RVA: 0x00089454 File Offset: 0x00087654
	private void CheckModelState()
	{
		using (TimeWarning.New("ModelState", 0))
		{
			if (this.modelStateTick != null)
			{
				if (this.modelStateTick.inheritedVelocity != Vector3.zero && base.FindTrigger<global::TriggerForce>() == null)
				{
					this.modelStateTick.inheritedVelocity = Vector3.zero;
				}
				if (this.modelState != null)
				{
					if (ConVar.AntiHack.modelstate && this.TriggeredAntiHack(1f, float.PositiveInfinity))
					{
						this.modelStateTick.ducked = this.modelState.ducked;
					}
					this.modelState.ResetToPool();
					this.modelState = null;
				}
				this.modelState = this.modelStateTick;
				this.modelStateTick = null;
				this.UpdateModelState();
			}
		}
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x0008952C File Offset: 0x0008772C
	public void FinalizeTick(float deltaTime)
	{
		this.tickDeltaTime += deltaTime;
		if (this.IsReceivingSnapshot)
		{
			return;
		}
		if (!this.tickNeedsFinalizing)
		{
			return;
		}
		this.tickNeedsFinalizing = false;
		this.rawTickCount = this.rawTicksPerSecond.Calculate();
		this.CheckModelState();
		global::BasePlayer.CachedState cachedState = default(global::BasePlayer.CachedState);
		using (TimeWarning.New("CachingPlayerState", 0))
		{
			cachedState.WaterFactor = this.WaterFactor(out cachedState.WaterInfo);
			cachedState.IsSwimming = global::BasePlayer.IsSwimming(cachedState.WaterFactor);
			cachedState.EyePos = this.eyes.position;
			cachedState.EyeRot = this.eyes.rotation;
			cachedState.Center = this.GetCenter();
			cachedState.IsCrawling = this.IsCrawling();
			cachedState.IsDucking = this.IsDucked();
			cachedState.IsFlying = this.IsFlying;
			cachedState.IsMounted = this.isMounted;
			cachedState.IsOnGround = this.IsOnGround();
			cachedState.IsOnLadder = this.OnLadder();
		}
		using (TimeWarning.New("Transform", 0))
		{
			this.UpdateEstimatedVelocity(this.tickInterpolator.StartPoint, this.tickInterpolator.EndPoint, this.tickDeltaTime);
			bool flag = this.tickInterpolator.StartPoint != this.tickInterpolator.EndPoint;
			bool flag2 = this.tickViewAngles != this.viewAngles;
			if (flag)
			{
				if (global::AntiHack.ValidateMove(this, this.tickInterpolator, this.tickDeltaTime, cachedState))
				{
					using (TimeWarning.New("SetPosition", 0))
					{
						base.transform.localPosition = this.tickInterpolator.EndPoint;
						this.ticksPerSecond.Increment();
						this.tickHistory.AddPoint(this.tickInterpolator.EndPoint, this.tickHistoryCapacity);
					}
					using (TimeWarning.New("RecachingPlayerState", 0))
					{
						cachedState.WaterFactor = this.WaterFactor(out cachedState.WaterInfo);
						cachedState.IsSwimming = global::BasePlayer.IsSwimming(cachedState.WaterFactor);
						cachedState.EyePos = this.eyes.position;
						cachedState.EyeRot = this.eyes.rotation;
						cachedState.Center = this.GetCenter();
					}
					global::AntiHack.FadeViolations(this, this.tickDeltaTime);
				}
				else
				{
					flag = false;
					if (ConVar.AntiHack.forceposition)
					{
						base.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", this), base.transform.localPosition, this.parentEntity.uid);
					}
				}
			}
			this.tickInterpolator.Reset(base.transform.localPosition);
			if (flag2)
			{
				this.viewAngles = this.tickViewAngles;
				if (!this.isMounted || !this.GetMounted().isMobile)
				{
					base.transform.rotation = Quaternion.identity;
				}
				base.transform.hasChanged = true;
			}
			if (flag || flag2)
			{
				this.eyes.NetworkUpdate(Quaternion.Euler(this.viewAngles));
				base.NetworkPositionTick();
				using (TimeWarning.New("AnalyticsTick", 0))
				{
					Facepunch.Rust.Analytics.Azure.OnPlayerTick(this, base.transform.position, cachedState);
				}
			}
			global::AntiHack.ValidateEyeHistory(this);
		}
		using (TimeWarning.New("ModelState", 0))
		{
			if (this.modelState != null)
			{
				this.modelState.waterLevel = cachedState.WaterFactor;
			}
		}
		using (TimeWarning.New("EACStateUpdate", 0))
		{
			this.EACStateUpdate(cachedState);
		}
		using (TimeWarning.New("AntiHack.EnforceViolations", 0))
		{
			global::AntiHack.EnforceViolations(this);
		}
		this.tickDeltaTime = 0f;
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x060016FF RID: 5887 RVA: 0x000899B4 File Offset: 0x00087BB4
	public static NativeArray<global::BasePlayer.CachedState>.ReadOnly ReadCachedStates
	{
		get
		{
			return global::BasePlayer.CachedStates.AsReadOnly();
		}
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x000899C0 File Offset: 0x00087BC0
	public static void InitInternalState(int initCap = 32)
	{
		global::BasePlayer.DisposeInternalState();
		global::BasePlayer.PlayerLocalPos = new NativeArray<Vector3>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.PlayerPos = new NativeArray<Vector3>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.PlayerLocalRots = new NativeArray<Quaternion>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.PlayerRots = new NativeArray<Quaternion>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.WaterInfos = new NativeArray<global::WaterLevel.WaterInfo>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.WaterFactors = new NativeArray<float>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.CachedStates = new NativeArray<global::BasePlayer.CachedState>(initCap, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::BasePlayer.TickCache = new global::TickInterpolatorCache(initCap);
		global::BasePlayer.PlayerTransformsAccess = new TransformAccessArray(initCap, -1);
		global::WaterLevel.InitInternalState(initCap);
		global::AntiHack.InitInternalState(initCap);
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x00089A50 File Offset: 0x00087C50
	public static void DisposeInternalState()
	{
		ref global::BasePlayer.PlayerLocalPos.SafeDispose<Vector3>();
		ref global::BasePlayer.PlayerPos.SafeDispose<Vector3>();
		ref global::BasePlayer.PlayerLocalRots.SafeDispose<Quaternion>();
		ref global::BasePlayer.PlayerRots.SafeDispose<Quaternion>();
		ref global::BasePlayer.WaterInfos.SafeDispose<global::WaterLevel.WaterInfo>();
		ref global::BasePlayer.WaterFactors.SafeDispose<float>();
		ref global::BasePlayer.CachedStates.SafeDispose<global::BasePlayer.CachedState>();
		global::TickInterpolatorCache tickCache = global::BasePlayer.TickCache;
		if (tickCache != null)
		{
			tickCache.Dispose();
		}
		if (global::BasePlayer.PlayerTransformsAccess.isCreated)
		{
			global::BasePlayer.PlayerTransformsAccess.Dispose();
		}
		global::WaterLevel.DisposeInternalState();
		global::AntiHack.DisposeInternalState();
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x00089AD4 File Offset: 0x00087CD4
	private static void FinalizeTickParallel(global::PlayerCache playerCache, float deltaTime, NativeList<int> toUpdate)
	{
		using (TimeWarning.New("FinalizeTickParallel", 0))
		{
			NativeList<int> indices = new NativeList<int>(playerCache.Count, Allocator.TempJob);
			global::BasePlayer.GatherPlayersToFinalize(playerCache, deltaTime, indices);
			ReadOnlySpan<global::BasePlayer> players = playerCache.Players;
			global::BasePlayer.ServerPreFinalize(playerCache.Players, indices.AsReadOnly());
			ref global::BasePlayer.CachedStates.Expand(players.Length, NativeArrayOptions.ClearMemory, true, false);
			ref global::BasePlayer.WaterInfos.Expand(players.Length, NativeArrayOptions.ClearMemory, true, false);
			ref global::BasePlayer.WaterFactors.Expand(players.Length, NativeArrayOptions.ClearMemory, true, false);
			global::BasePlayer.ServerCachePlayerInfo(playerCache, global::BasePlayer.PlayerPos.AsReadOnly(), global::BasePlayer.PlayerRots.AsReadOnly(), indices.AsReadOnly(), global::BasePlayer.CachedStates, global::BasePlayer.WaterInfos, global::BasePlayer.WaterFactors, true);
			global::TickInterpolatorCache.ReadOnlyState readOnly = global::BasePlayer.TickCache.ReadOnly;
			NativeArray<global::BasePlayer.PositionChange> nativeArray = new NativeArray<global::BasePlayer.PositionChange>(players.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			NativeList<int> toValidate = new NativeList<int>(indices.Length, Allocator.TempJob);
			GatherPosToValidateJob gatherPosToValidateJob = new GatherPosToValidateJob
			{
				Changes = nativeArray,
				ToValidate = toValidate,
				TickCache = readOnly,
				Indices = indices.AsReadOnly()
			};
			ref gatherPosToValidateJob.RunByRef<GatherPosToValidateJob>();
			global::AntiHack.ValidateMoves(players, readOnly, global::BasePlayer.CachedStates, toValidate.AsReadOnly(), nativeArray);
			NativeList<int> indicesToGather = new NativeList<int>(toValidate.Length, Allocator.TempJob);
			global::BasePlayer.GatherPlayersPosChanged(players, toValidate.AsReadOnly(), nativeArray.AsReadOnly(), indicesToGather);
			toValidate.Dispose();
			if (!indicesToGather.IsEmpty)
			{
				using (TimeWarning.New("RecachingPlayerState", 0))
				{
					global::BasePlayer.CachePlayerTransforms(players);
					global::BasePlayer.ServerCachePlayerInfo(playerCache, global::BasePlayer.PlayerPos.AsReadOnly(), global::BasePlayer.PlayerRots.AsReadOnly(), indicesToGather.AsReadOnly(), global::BasePlayer.CachedStates, global::BasePlayer.WaterInfos, global::BasePlayer.WaterFactors, false);
				}
			}
			indicesToGather.Dispose();
			NativeList<int> toBroadcastIndices = new NativeList<int>(indices.Length, Allocator.Temp);
			NativeList<int> validIndices = new NativeList<int>(indices.Length, Allocator.Temp);
			global::BasePlayer.ServerFinalizePlayers(players, global::BasePlayer.TickCache, global::BasePlayer.CachedStates, global::BasePlayer.PlayerLocalPos.AsReadOnly(), nativeArray.AsReadOnly(), indices.AsReadOnly(), toBroadcastIndices, validIndices);
			nativeArray.Dispose();
			indices.Dispose();
			global::BasePlayer.GatherPlayersToUpdate(playerCache, deltaTime, toUpdate);
			global::BasePlayer.UpdateSubscriptions(players, toUpdate.AsReadOnly());
			float time = UnityEngine.Time.time;
			if (global::ServerOcclusion.OcclusionEnabled)
			{
				global::BasePlayer.ServerUpdateOcclusionParallel(playerCache, global::BasePlayer.PlayerPos.AsReadOnly(), time);
			}
			if (ConVar.Server.UsePlayerTasks)
			{
				global::BasePlayer.ApplyChangesParallel(playerCache, validIndices.AsReadOnly(), toBroadcastIndices.AsReadOnly(), global::BasePlayer.CachedStates.AsReadOnly(), global::BasePlayer.PlayerPos.AsReadOnly(), time);
			}
			else
			{
				global::BasePlayer.<FinalizeTickParallel>g__ApplyChanges|923_0(players, validIndices.AsReadOnly(), toBroadcastIndices.AsReadOnly(), global::BasePlayer.CachedStates.AsReadOnly(), global::BasePlayer.PlayerPos.AsReadOnly());
			}
			toBroadcastIndices.Dispose();
			validIndices.Dispose();
		}
	}

	// Token: 0x06001703 RID: 5891 RVA: 0x00089DE0 File Offset: 0x00087FE0
	private static void ApplyChangesParallel(global::PlayerCache playerCache, NativeArray<int>.ReadOnly validPlayers, NativeArray<int>.ReadOnly toBroadcast, NativeArray<global::BasePlayer.CachedState>.ReadOnly cachedStates, NativeArray<Vector3>.ReadOnly playerPos, float networkTime)
	{
		using (TimeWarning.New("ApplyChangesParallel", 0))
		{
			global::BasePlayer.ApplyChangesParallel_AsyncState applyChangesParallel_AsyncState = Facepunch.Pool.Get<global::BasePlayer.ApplyChangesParallel_AsyncState>();
			applyChangesParallel_AsyncState.PlayerCache = playerCache;
			applyChangesParallel_AsyncState.ValidPlayers = validPlayers;
			applyChangesParallel_AsyncState.ToBroadcast = toBroadcast;
			applyChangesParallel_AsyncState.CachedStates = cachedStates;
			applyChangesParallel_AsyncState.PlayerPos = playerPos;
			Task task;
			Task task2;
			using (ExecutionContext.SuppressFlow())
			{
				task = Task.Factory.StartNew(global::BasePlayer.ApplyChangesParallel_AsyncState.UpdateEAC, applyChangesParallel_AsyncState);
				task2 = Task.Factory.StartNew(global::BasePlayer.ApplyChangesParallel_AsyncState.UpdateAnalytics, applyChangesParallel_AsyncState);
			}
			global::BasePlayer.NetworkPositionTick(playerCache.Players, toBroadcast, networkTime);
			global::BasePlayer.WaitForTasks(task, task2);
			Facepunch.Pool.FreeUnsafe<global::BasePlayer.ApplyChangesParallel_AsyncState>(ref applyChangesParallel_AsyncState);
		}
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x00089EA0 File Offset: 0x000880A0
	private static void GatherPlayersToFinalize(global::PlayerCache playerCache, float deltaTime, NativeList<int> indices)
	{
		using (TimeWarning.New("GatherPlayersToFinalize", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				basePlayer.tickDeltaTime += deltaTime;
				if (!basePlayer.IsReceivingSnapshot && basePlayer.tickNeedsFinalizing)
				{
					indices.AddNoResize(basePlayer.StableIndex);
					basePlayer.tickNeedsFinalizing = false;
				}
			}
		}
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x00089F44 File Offset: 0x00088144
	private unsafe static void GatherPlayersPosChanged(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indicesToCheck, NativeArray<global::BasePlayer.PositionChange>.ReadOnly posChanges, NativeList<int> indicesToGather)
	{
		using (TimeWarning.New("GatherPlayersPosChanged", 0))
		{
			foreach (int num in indicesToCheck)
			{
				if (posChanges[num] == global::BasePlayer.PositionChange.Valid)
				{
					indicesToGather.AddNoResize(num);
					global::BasePlayer basePlayer = *players[num];
					basePlayer.transform.localPosition = basePlayer.tickInterpolator.EndPoint;
					basePlayer.ticksPerSecond.Increment();
					basePlayer.tickHistory.AddPoint(basePlayer.tickInterpolator.EndPoint, basePlayer.tickHistoryCapacity);
					global::AntiHack.FadeViolations(basePlayer, basePlayer.tickDeltaTime);
				}
			}
		}
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x0008A014 File Offset: 0x00088214
	private unsafe static void ServerCachePlayerInfo(global::PlayerCache playerCache, NativeArray<Vector3>.ReadOnly posi, NativeArray<Quaternion>.ReadOnly rots, NativeArray<int>.ReadOnly indices, NativeArray<global::BasePlayer.CachedState> states, NativeArray<global::WaterLevel.WaterInfo> waterInfos, NativeArray<float> waterFactors, bool updateManaged)
	{
		using (TimeWarning.New("ServerCachePlayerInfo", 0))
		{
			global::BasePlayer.GetWaterFactors(playerCache.Objects, posi, rots, indices, waterInfos, waterFactors);
			UpdateWaterCache updateWaterCache = new UpdateWaterCache
			{
				States = states,
				Factors = waterFactors.AsReadOnly(),
				Infos = waterInfos.AsReadOnly(),
				Indices = indices
			};
			ref updateWaterCache.RunByRef<UpdateWaterCache>();
			if (updateManaged)
			{
				ReadOnlySpan<global::BasePlayer> players = playerCache.Players;
				Span<global::BasePlayer.CachedState> span = states;
				foreach (int index in indices)
				{
					global::BasePlayer basePlayer = *players[index];
					ref global::BasePlayer.CachedState ptr = ref span[index];
					ptr.EyePos = basePlayer.eyes.position;
					ptr.EyeRot = basePlayer.eyes.rotation;
					ptr.Center = basePlayer.GetCenter();
					ptr.IsCrawling = basePlayer.IsCrawling();
					ptr.IsDucking = basePlayer.IsDucked();
					ptr.IsFlying = basePlayer.IsFlying;
					ptr.IsMounted = basePlayer.isMounted;
					ptr.IsOnGround = basePlayer.IsOnGround();
					ptr.IsOnLadder = basePlayer.OnLadder();
				}
			}
		}
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x0008A19C File Offset: 0x0008839C
	private unsafe static void ServerPreFinalize(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices)
	{
		using (TimeWarning.New("ServerPreFinalize", 0))
		{
			foreach (int index in indices)
			{
				global::BasePlayer basePlayer = *players[index];
				basePlayer.rawTickCount = basePlayer.rawTicksPerSecond.Calculate();
				basePlayer.CheckModelState();
				basePlayer.UpdateEstimatedVelocity(basePlayer.tickInterpolator.StartPoint, basePlayer.tickInterpolator.EndPoint, basePlayer.tickDeltaTime);
			}
		}
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x0008A24C File Offset: 0x0008844C
	private unsafe static void ServerFinalizePlayers(ReadOnlySpan<global::BasePlayer> players, global::TickInterpolatorCache tickCache, NativeArray<global::BasePlayer.CachedState> cachedStates, NativeArray<Vector3>.ReadOnly localPosi, NativeArray<global::BasePlayer.PositionChange>.ReadOnly posChanges, NativeArray<int>.ReadOnly finalizeIndices, NativeList<int> toBroadcastIndices, NativeList<int> validIndices)
	{
		using (TimeWarning.New("ServerFinalizePlayers", 0))
		{
			Span<global::BasePlayer.CachedState> span = cachedStates;
			foreach (int num in finalizeIndices)
			{
				global::BasePlayer basePlayer = *players[num];
				if (!basePlayer.IsRealNull())
				{
					ref global::BasePlayer.CachedState ptr = ref span[num];
					Vector3 vector = localPosi[num];
					global::BasePlayer.PositionChange positionChange = posChanges[num];
					bool flag = positionChange == global::BasePlayer.PositionChange.Valid;
					if (positionChange == global::BasePlayer.PositionChange.Invalid && ConVar.AntiHack.forceposition)
					{
						basePlayer.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", basePlayer), vector, basePlayer.parentEntity.uid);
					}
					basePlayer.tickInterpolator.Reset(vector);
					tickCache.Reset(basePlayer, vector);
					if (basePlayer.tickViewAngles != basePlayer.viewAngles)
					{
						basePlayer.viewAngles = basePlayer.tickViewAngles;
						if (!basePlayer.isMounted || !basePlayer.GetMounted().isMobile)
						{
							basePlayer.transform.rotation = Quaternion.identity;
						}
						basePlayer.transform.hasChanged = true;
						flag = true;
					}
					if (basePlayer.modelState != null)
					{
						basePlayer.modelState.waterLevel = ptr.WaterFactor;
					}
					basePlayer.tickDeltaTime = 0f;
					using (TimeWarning.New("AntiHack.EnforceViolations", 0))
					{
						global::AntiHack.ValidateEyeHistory(basePlayer);
						global::AntiHack.EnforceViolations(basePlayer);
					}
					basePlayer = *players[num];
					if (!basePlayer.IsRealNull())
					{
						if (flag)
						{
							basePlayer.eyes.NetworkUpdate(Quaternion.Euler(basePlayer.viewAngles));
							ptr.EyePos = basePlayer.eyes.position;
							ptr.EyeRot = basePlayer.eyes.rotation;
							ptr.Center = basePlayer.GetCenter();
							toBroadcastIndices.AddNoResize(num);
							basePlayer.InvalidateNetworkCache();
						}
						validIndices.AddNoResize(num);
					}
				}
			}
		}
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x0008A498 File Offset: 0x00088698
	private unsafe static void NetworkPositionTick(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly toUpdate, float networkTime)
	{
		using (TimeWarning.New("NetworkPositionTick", 0))
		{
			NativeList<int> nativeList = new NativeList<int>(toUpdate.Length, Allocator.Temp);
			foreach (int num in toUpdate)
			{
				global::BasePlayer basePlayer = *players[num];
				basePlayer.transform.hasChanged = false;
				if (global::BaseEntity.Query.Server != null)
				{
					global::BaseEntity.Query.Server.Move(basePlayer);
				}
				SingletonComponent<global::NpcFireManager>.Instance.Move(basePlayer);
				if (basePlayer.net != null)
				{
					if (!basePlayer.globalBroadcast && !global::ValidBounds.Test(basePlayer, global::BasePlayer.PlayerPos[num]))
					{
						basePlayer.OnInvalidPosition();
					}
					else
					{
						basePlayer.TryScheduleUpdateNetworkGroup();
						nativeList.AddNoResize(num);
					}
				}
			}
			global::BasePlayer.SendNetworkPositions(players, nativeList.AsReadOnly(), networkTime);
			nativeList.Dispose();
		}
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x0008A5A4 File Offset: 0x000887A4
	private unsafe static void SendNetworkPositions(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly indices, float networkTime)
	{
		if (Rust.Application.isLoading || Rust.Application.isLoadingSave)
		{
			return;
		}
		using (TimeWarning.New("SendNetworkPositions", 0))
		{
			List<Network.Connection> list = Facepunch.Pool.Get<List<Network.Connection>>();
			foreach (int index in indices)
			{
				global::BasePlayer basePlayer = *players[index];
				if (!basePlayer.IsDestroyed && basePlayer.isSpawned)
				{
					List<Network.Connection> list2;
					if (global::ServerOcclusion.OcclusionEnabled)
					{
						if (global::BasePlayer.UseOcclusionV2)
						{
							list2 = basePlayer.unoccludedSubscribers;
						}
						else
						{
							list.Clear();
							List<Network.Connection> subscribers = basePlayer.GetSubscribers();
							if (subscribers != null)
							{
								foreach (Network.Connection connection in subscribers)
								{
									global::BasePlayer basePlayer2 = connection.player as global::BasePlayer;
									if (!(basePlayer2 == null) && basePlayer.ShouldNetworkTo(basePlayer2))
									{
										list.Add(basePlayer2.net.connection);
									}
								}
							}
							list2 = list;
						}
					}
					else
					{
						list2 = basePlayer.GetSubscribers();
						if (list2 == null)
						{
							continue;
						}
					}
					if (list2.Count > 0)
					{
						global::BasePlayer.<SendNetworkPositions>g__SendPos|932_0(basePlayer, global::BasePlayer.PlayerLocalPos[index], basePlayer.viewAngles, networkTime, list2);
					}
				}
			}
			Facepunch.Pool.FreeUnmanaged<Network.Connection>(ref list);
		}
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x0008A750 File Offset: 0x00088950
	private unsafe static bool ValidatePlayerCache(global::PlayerCache playerCache)
	{
		bool result;
		using (TimeWarning.New("ValidatePlayerCache", 0))
		{
			int num = 0;
			for (int i = 0; i < playerCache.Players.Length; i++)
			{
				global::BasePlayer basePlayer = *playerCache.Players[i];
				if (!basePlayer.IsRealNull())
				{
					if (basePlayer == null)
					{
						Debug.LogError("UsePlayerUpdateJobs: PlayerCache has a null player that hasn't been removed!");
						return false;
					}
					if (basePlayer.StableIndex == -1)
					{
						Debug.LogError("UsePlayerUpdateJobs: Player missing stable index!");
						return false;
					}
					num++;
				}
			}
			if (num != playerCache.Count)
			{
				Debug.LogError(string.Format("UsePlayerUpdateJobs: Player count desync, tracking {0} but found {1}!", playerCache.Count, num));
				result = false;
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x0008A824 File Offset: 0x00088A24
	private static bool ValidateTransformCache(global::PlayerCache playerCache)
	{
		return true;
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x0600170D RID: 5901 RVA: 0x0008A828 File Offset: 0x00088A28
	// (set) Token: 0x0600170E RID: 5902 RVA: 0x0008A830 File Offset: 0x00088A30
	public global::BasePlayer.TutorialItemAllowance CurrentTutorialAllowance { get; private set; }

	// Token: 0x0600170F RID: 5903 RVA: 0x0008A83C File Offset: 0x00088A3C
	public bool IsCraftingTutorialBlocked(global::ItemDefinition def, out bool forceUnlock)
	{
		forceUnlock = false;
		if (!this.IsInTutorial)
		{
			return false;
		}
		if (def.tutorialAllowance == global::BasePlayer.TutorialItemAllowance.None)
		{
			return true;
		}
		bool flag = this.CurrentTutorialAllowance >= def.tutorialAllowance;
		if (flag && def.Blueprint != null && !def.Blueprint.defaultBlueprint)
		{
			forceUnlock = true;
		}
		return !flag;
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x0008A898 File Offset: 0x00088A98
	public bool CanModifyCraftAmountDuringTutorial()
	{
		return this.IsInTutorial && this.CurrentTutorialAllowance >= global::BasePlayer.TutorialItemAllowance.Level4_Spear_Fire;
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x0008A8B4 File Offset: 0x00088AB4
	public global::TutorialIsland GetCurrentTutorialIsland()
	{
		if (!this.IsInTutorial)
		{
			return null;
		}
		foreach (global::TutorialIsland tutorialIsland in global::TutorialIsland.GetTutorialList(base.isServer))
		{
			if (tutorialIsland.ForPlayer.Get(base.isServer) == this)
			{
				return tutorialIsland;
			}
		}
		return null;
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x0008A930 File Offset: 0x00088B30
	public void ClearTutorial()
	{
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsInTutorial, false);
		global::SleepingBag.ClearTutorialBagsForPlayer(this.userID);
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x0008A950 File Offset: 0x00088B50
	public void ClearTutorial_PostDeath()
	{
		this.ClearAllPings();
		this.ClearDeathMarker(false);
		this.PrepareMissionsForTutorial();
		this.SendPingsToClient();
		this.SendMarkersToClient();
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x0008A974 File Offset: 0x00088B74
	public void OnStartedTutorial()
	{
		this.ClearAllPings();
		this.PrepareMissionsForTutorial();
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x0008A984 File Offset: 0x00088B84
	public void SetTutorialAllowance(global::BasePlayer.TutorialItemAllowance newAllowance)
	{
		if (newAllowance < this.CurrentTutorialAllowance)
		{
			return;
		}
		this.CurrentTutorialAllowance = newAllowance;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x0008A9A0 File Offset: 0x00088BA0
	[global::BaseEntity.RPC_Server]
	private void StartTutorial(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this)
		{
			return;
		}
		this.StartTutorial(true);
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x0008A9B8 File Offset: 0x00088BB8
	public void StartTutorial(bool triggerAnalytics)
	{
		if (!ConVar.Server.tutorialEnabled)
		{
			return;
		}
		if (!global::TutorialIsland.HasAvailableTutorialIsland)
		{
			this.ShowToast(global::GameTip.Styles.Red_Normal, global::TutorialIsland.NoTutorialIslandsAvailablePhrase, false, Array.Empty<string>());
			return;
		}
		if (this.startTutorialCooldown > UnityEngine.Time.realtimeSinceStartup)
		{
			int num = Mathf.CeilToInt(this.startTutorialCooldown - UnityEngine.Time.realtimeSinceStartup);
			this.ShowToast(global::GameTip.Styles.Red_Normal, global::TutorialIsland.TutorialIslandStartCooldown, false, new string[]
			{
				num.ToString()
			});
			return;
		}
		this.startTutorialCooldown = UnityEngine.Time.realtimeSinceStartup + (float)ConVar.Debugging.tutorial_start_cooldown;
		base.Hurt(99999f);
		this.Respawn();
		global::TutorialIsland.RestoreOrCreateIslandForPlayer(this, triggerAnalytics);
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x0008AA50 File Offset: 0x00088C50
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	private void PlayerRequestedTutorialStart(global::BaseEntity.RPCMessage msg)
	{
		if (!ConVar.Server.tutorialEnabled)
		{
			return;
		}
		if (!global::TutorialIsland.HasAvailableTutorialIsland)
		{
			this.ShowToast(global::GameTip.Styles.Red_Normal, global::TutorialIsland.NoTutorialIslandsAvailablePhrase, false, Array.Empty<string>());
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("PromptToStartTutorial", this));
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x0008AA88 File Offset: 0x00088C88
	public uint GetUnderwearSkin()
	{
		uint infoInt = (uint)this.GetInfoInt("client.underwearskin", 0);
		if (infoInt != this.lastValidUnderwearSkin && UnityEngine.Time.time > this.nextUnderwearValidationTime)
		{
			global::UnderwearManifest underwearManifest = global::UnderwearManifest.Get();
			this.nextUnderwearValidationTime = UnityEngine.Time.time + 0.2f;
			global::Underwear underwear = underwearManifest.GetUnderwear(infoInt);
			if (underwear == null)
			{
				this.lastValidUnderwearSkin = 0U;
			}
			else if (global::Underwear.Validate(underwear, this))
			{
				this.lastValidUnderwearSkin = infoInt;
			}
		}
		return this.lastValidUnderwearSkin;
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x0008AB00 File Offset: 0x00088D00
	[global::BaseEntity.RPC_Server]
	public void ServerRPC_UnderwearChange(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this)
		{
			return;
		}
		uint num = this.lastValidUnderwearSkin;
		uint underwearSkin = this.GetUnderwearSkin();
		if (num != underwearSkin)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x0008AB34 File Offset: 0x00088D34
	public bool IsWounded()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Wounded);
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x0008AB40 File Offset: 0x00088D40
	public bool IsCrawling()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Wounded) && !this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Incapacitated);
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x0008AB5C File Offset: 0x00088D5C
	public bool IsIncapacitated()
	{
		return this.HasPlayerFlag(global::BasePlayer.PlayerFlags.Incapacitated);
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x0600171E RID: 5918 RVA: 0x0008AB6C File Offset: 0x00088D6C
	// (set) Token: 0x0600171F RID: 5919 RVA: 0x0008AB74 File Offset: 0x00088D74
	public global::BasePlayer.InjureState PlayerInjureState
	{
		get
		{
			return this.playerInjureState;
		}
		set
		{
			if (this.playerInjureState != value)
			{
				Facepunch.Rust.Analytics.Azure.OnPlayerChangeInjureState(this, this.PlayerInjureState, value);
				this.playerInjureState = value;
			}
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06001720 RID: 5920 RVA: 0x0008AB94 File Offset: 0x00088D94
	public float TimeSinceWoundedStarted
	{
		get
		{
			return UnityEngine.Time.realtimeSinceStartup - this.lastWoundedStartTime;
		}
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x0008ABA4 File Offset: 0x00088DA4
	public bool WoundInsteadOfDying(global::HitInfo info)
	{
		if (!this.EligibleForWounding(info))
		{
			return false;
		}
		this.BecomeWounded(info);
		return true;
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x0008ABBC File Offset: 0x00088DBC
	public void ResetWoundingVars()
	{
		base.CancelInvoke(new Action(this.WoundingTick));
		this.woundedDuration = 0f;
		this.lastWoundedStartTime = float.NegativeInfinity;
		this.healingWhileCrawling = 0f;
		this.woundedByFallDamage = false;
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x0008ABF8 File Offset: 0x00088DF8
	public virtual bool EligibleForWounding(global::HitInfo info)
	{
		object obj = Interface.CallHook("CanBeWounded", this, info);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (!ConVar.Server.woundingenabled)
		{
			return false;
		}
		if (this.IsWounded())
		{
			return false;
		}
		if (this.IsSleeping())
		{
			return false;
		}
		if (this.isMounted)
		{
			return false;
		}
		if (info == null)
		{
			return false;
		}
		if (!this.IsWounded() && UnityEngine.Time.realtimeSinceStartup - this.lastWoundedStartTime < ConVar.Server.rewounddelay)
		{
			return false;
		}
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode && !activeGameMode.allowWounding)
		{
			return false;
		}
		if (this.triggers != null)
		{
			for (int i = 0; i < this.triggers.Count; i++)
			{
				if (this.triggers[i] is global::IHurtTrigger)
				{
					return false;
				}
			}
		}
		if (info.WeaponPrefab is global::BaseMelee)
		{
			return true;
		}
		if (info.WeaponPrefab is global::BaseProjectile)
		{
			return !info.isHeadshot;
		}
		Rust.DamageType majorityDamageType = info.damageTypes.GetMajorityDamageType();
		Rust.Ai.Gen2.BaseNPC2 baseNPC;
		return majorityDamageType != Rust.DamageType.Suicide && (majorityDamageType == Rust.DamageType.Fall || majorityDamageType == Rust.DamageType.Bite || majorityDamageType == Rust.DamageType.Bleeding || majorityDamageType == Rust.DamageType.Hunger || majorityDamageType == Rust.DamageType.Thirst || majorityDamageType == Rust.DamageType.Poison || (info.Initiator.Is(out baseNPC) && !baseNPC.IsAnimal));
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x0008AD34 File Offset: 0x00088F34
	public void BecomeWounded(global::HitInfo info)
	{
		if (this.IsWounded())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerWound", this, info) != null)
		{
			return;
		}
		bool flag = info != null && info.damageTypes.GetMajorityDamageType() == Rust.DamageType.Fall;
		if (this.IsCrawling())
		{
			this.woundedByFallDamage = (this.woundedByFallDamage || flag);
			this.GoToIncapacitated(info);
			return;
		}
		this.woundedByFallDamage = flag;
		if (flag || !ConVar.Server.crawlingenabled)
		{
			this.GoToIncapacitated(info);
			return;
		}
		this.GoToCrawling(info);
	}

	// Token: 0x06001725 RID: 5925 RVA: 0x0008ADB0 File Offset: 0x00088FB0
	public void StopWounded(global::BasePlayer source = null)
	{
		if (!this.IsWounded())
		{
			return;
		}
		this.RecoverFromWounded();
		base.CancelInvoke(new Action(this.WoundingTick));
		global::EACServer.LogPlayerRevive(source, this);
		this.PlayerInjureState = this.GetInjureState();
	}

	// Token: 0x06001726 RID: 5926 RVA: 0x0008ADE8 File Offset: 0x00088FE8
	public void ProlongWounding(float delay)
	{
		if (this.IsRestrained)
		{
			return;
		}
		this.woundedDuration = Mathf.Max(this.woundedDuration, Mathf.Min(this.TimeSinceWoundedStarted + delay, this.woundedDuration + delay));
		this.SendWoundedInformation(this.woundedDuration);
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x0008AE28 File Offset: 0x00089028
	public void SendWoundedInformation(float timeLeft)
	{
		float recoveryChance = this.GetRecoveryChance();
		base.ClientRPC(global::RpcTarget.Player("CLIENT_GetWoundedInformation", this), recoveryChance, timeLeft, this.woundedDuration);
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x0008AE58 File Offset: 0x00089058
	public float GetRecoveryChance()
	{
		float num = this.IsIncapacitated() ? ConVar.Server.incapacitatedrecoverchance : ConVar.Server.woundedrecoverchance;
		float t = (this.metabolism.hydration.Fraction() + this.metabolism.calories.Fraction()) / 2f;
		float num2 = Mathf.Lerp(0f, ConVar.Server.woundedmaxfoodandwaterbonus, t);
		float result = Mathf.Clamp01(num + num2);
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("largemedkit");
		if (this.inventory.containerBelt.FindItemByItemID(itemDefinition.itemid) != null && !this.woundedByFallDamage)
		{
			return 1f;
		}
		return result;
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x0008AEEC File Offset: 0x000890EC
	public void WoundingTick()
	{
		using (TimeWarning.New("WoundingTick", 0))
		{
			if (!this.IsDead())
			{
				if (!ConVar.Player.woundforever && this.TimeSinceWoundedStarted >= this.woundedDuration)
				{
					float num = this.IsIncapacitated() ? ConVar.Server.incapacitatedrecoverchance : ConVar.Server.woundedrecoverchance;
					float t = (this.metabolism.hydration.Fraction() + this.metabolism.calories.Fraction()) / 2f;
					float num2 = Mathf.Lerp(0f, ConVar.Server.woundedmaxfoodandwaterbonus, t);
					float num3 = Mathf.Clamp01(num + num2);
					if (UnityEngine.Random.value < num3)
					{
						this.RecoverFromWounded();
					}
					else if (this.woundedByFallDamage)
					{
						this.Die(null);
					}
					else
					{
						global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("largemedkit");
						global::Item item = this.inventory.containerBelt.FindItemByItemID(itemDefinition.itemid);
						if (item != null)
						{
							item.UseItem(1);
							this.RecoverFromWounded();
						}
						else
						{
							this.Die(null);
						}
					}
				}
				else
				{
					if (this.IsSwimming() && this.IsCrawling())
					{
						this.GoToIncapacitated(null);
					}
					base.Invoke(new Action(this.WoundingTick), 1f);
				}
			}
		}
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x0008B040 File Offset: 0x00089240
	public void GoToCrawling(global::HitInfo info)
	{
		base.health = (float)UnityEngine.Random.Range(ConVar.Server.crawlingminimumhealth, ConVar.Server.crawlingmaximumhealth);
		this.metabolism.bleeding.value = 0f;
		this.healingWhileCrawling = 0f;
		this.WoundedStartSharedCode(info);
		this.StartWoundedTick(40, 50);
		this.SendWoundedInformation(this.woundedDuration);
		base.SendNetworkUpdateImmediate();
		this.PlayerInjureState = this.GetInjureState();
		this.RefreshColliderSize(true);
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x0008B0BC File Offset: 0x000892BC
	public void GoToIncapacitated(global::HitInfo info)
	{
		if (!this.IsWounded())
		{
			this.WoundedStartSharedCode(info);
		}
		base.health = UnityEngine.Random.Range(2f, 6f);
		this.metabolism.bleeding.value = 0f;
		this.healingWhileCrawling = 0f;
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Incapacitated, true);
		this.SetServerFall(true);
		this.StartWoundedTick(10, 25);
		this.SendWoundedInformation(this.woundedDuration);
		base.SendNetworkUpdateImmediate();
		this.PlayerInjureState = this.GetInjureState();
		this.RefreshColliderSize(true);
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x0008B150 File Offset: 0x00089350
	public void WoundedStartSharedCode(global::HitInfo info)
	{
		this.stats.Add("wounded", 1, (global::Stats)5);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Wounded, true);
		if (global::BaseGameMode.GetActiveGameMode(base.isServer))
		{
			global::BaseGameMode.GetActiveGameMode(base.isServer).OnPlayerWounded(info.InitiatorPlayer, this, info);
		}
		this.inventory.DropBackpackOnDeath(true);
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x0008B1B0 File Offset: 0x000893B0
	public void StartWoundedTick(int minTime, int maxTime)
	{
		this.woundedDuration = (float)UnityEngine.Random.Range(minTime, maxTime + 1);
		this.ApplyWoundedStartTime();
		base.Invoke(new Action(this.WoundingTick), 1f);
	}

	// Token: 0x0600172E RID: 5934 RVA: 0x0008B1E0 File Offset: 0x000893E0
	public void ApplyWoundedStartTime()
	{
		this.lastWoundedStartTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x0600172F RID: 5935 RVA: 0x0008B1F0 File Offset: 0x000893F0
	public void RecoverFromWounded()
	{
		if (Interface.CallHook("OnPlayerRecover", this) != null)
		{
			return;
		}
		if (this.IsCrawling())
		{
			base.health = UnityEngine.Random.Range(2f, 6f) + this.healingWhileCrawling;
		}
		this.healingWhileCrawling = 0f;
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Wounded, false);
		this.SetPlayerFlag(global::BasePlayer.PlayerFlags.Incapacitated, false);
		if (global::BaseGameMode.GetActiveGameMode(base.isServer))
		{
			global::BaseGameMode.GetActiveGameMode(base.isServer).OnPlayerRevived(null, this);
		}
		Interface.CallHook("OnPlayerRecovered", this);
		this.RefreshColliderSize(true);
	}

	// Token: 0x06001730 RID: 5936 RVA: 0x0008B288 File Offset: 0x00089488
	public bool WoundingCausingImmortality(global::HitInfo info)
	{
		return this.IsWounded() && this.TimeSinceWoundedStarted <= 0.25f && (info == null || info.damageTypes.GetMajorityDamageType() != Rust.DamageType.Fall);
	}

	// Token: 0x06001731 RID: 5937 RVA: 0x0008B2B8 File Offset: 0x000894B8
	public global::BasePlayer.InjureState GetInjureState()
	{
		if (this.IsDead())
		{
			return global::BasePlayer.InjureState.Dead;
		}
		if (this.IsIncapacitated())
		{
			return global::BasePlayer.InjureState.Incapacitated;
		}
		if (this.IsCrawling())
		{
			return global::BasePlayer.InjureState.Crawling;
		}
		return global::BasePlayer.InjureState.Normal;
	}

	// Token: 0x06001732 RID: 5938 RVA: 0x0008B2DC File Offset: 0x000894DC
	public virtual void OnMedicalToolApplied(global::BasePlayer fromPlayer, global::ItemDefinition itemDef, global::ItemModConsumable consumable, global::MedicalTool medicalToolEntity, bool canRevive)
	{
		if (fromPlayer != this && this.IsWounded() && canRevive)
		{
			if (Interface.CallHook("OnPlayerRevive", fromPlayer, this) != null)
			{
				return;
			}
			this.StopWounded(fromPlayer);
		}
		foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in consumable.effects)
		{
			if (consumableEffect.type == global::MetabolismAttribute.Type.Health)
			{
				base.health += consumableEffect.amount;
				this.ProcessMissionEvent(global::BaseMission.MissionEventType.HEAL, medicalToolEntity.prefabID, consumableEffect.amount);
			}
			else
			{
				this.metabolism.ApplyChange(consumableEffect.type, consumableEffect.amount, consumableEffect.time);
			}
		}
	}

	// Token: 0x06001733 RID: 5939 RVA: 0x0008B3A8 File Offset: 0x000895A8
	public override global::BasePlayer ToPlayer()
	{
		return this;
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06001734 RID: 5940 RVA: 0x0008B3AC File Offset: 0x000895AC
	public Network.Connection Connection
	{
		get
		{
			if (this.net != null)
			{
				return this.net.connection;
			}
			return null;
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06001735 RID: 5941 RVA: 0x0008B3C4 File Offset: 0x000895C4
	public bool IsBot
	{
		get
		{
			return this.userID < 10000000UL;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06001736 RID: 5942 RVA: 0x0008B3DC File Offset: 0x000895DC
	// (set) Token: 0x06001737 RID: 5943 RVA: 0x0008B3F4 File Offset: 0x000895F4
	public global::PlayerEyes eyes
	{
		get
		{
			if (this.eyesValue == null)
			{
				return null;
			}
			return this.eyesValue.Get();
		}
		set
		{
			this.eyesValue.Set(value);
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06001738 RID: 5944 RVA: 0x0008B404 File Offset: 0x00089604
	public global::PlayerInventory inventory
	{
		get
		{
			if (this.inventoryValue == null)
			{
				return null;
			}
			return this.inventoryValue.Get();
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06001739 RID: 5945 RVA: 0x0008B41C File Offset: 0x0008961C
	public CapsuleCollider playerCollider
	{
		get
		{
			if (this.colliderValue == null)
			{
				return null;
			}
			return this.colliderValue.Get();
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x0600173A RID: 5946 RVA: 0x0008B434 File Offset: 0x00089634
	// (set) Token: 0x0600173B RID: 5947 RVA: 0x0008B454 File Offset: 0x00089654
	public virtual string displayName
	{
		get
		{
			return global::NameHelper.Get(this.userID, this._displayName, base.isClient, false);
		}
		set
		{
			if (this._lastSetName == value)
			{
				return;
			}
			this._lastSetName = value;
			this._displayName = global::BasePlayer.SanitizePlayerNameString(value, this.userID);
		}
	}

	// Token: 0x0600173C RID: 5948 RVA: 0x0008B484 File Offset: 0x00089684
	public static string SanitizePlayerNameString(string playerName, ulong userId)
	{
		playerName = playerName.ToPrintable(32).EscapeRichText(false).Trim();
		if (string.IsNullOrWhiteSpace(playerName))
		{
			playerName = userId.ToString();
		}
		return playerName;
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x0008B4B0 File Offset: 0x000896B0
	public bool IsGod()
	{
		return base.isServer && (this.IsAdmin || this.IsDeveloper) && this.IsConnected && this.net.connection != null && this.net.connection.info.GetBool("global.god", false);
	}

	// Token: 0x0600173E RID: 5950 RVA: 0x0008B50C File Offset: 0x0008970C
	public override Quaternion GetNetworkRotation()
	{
		if (base.isServer)
		{
			return Quaternion.Euler(this.viewAngles);
		}
		return Quaternion.identity;
	}

	// Token: 0x0600173F RID: 5951 RVA: 0x0008B528 File Offset: 0x00089728
	public bool CanInteract()
	{
		return this.CanInteract(false);
	}

	// Token: 0x06001740 RID: 5952 RVA: 0x0008B534 File Offset: 0x00089734
	public bool CanInteract(bool usableWhileCrawling)
	{
		bool flag = this.CurrentGestureIsSurrendering;
		if (!flag && this.IsRestrained)
		{
			global::Handcuffs restraintItem = this.Belt.GetRestraintItem();
			flag = (restraintItem != null && restraintItem.BlockUse);
		}
		return !this.IsDead() && !this.IsSleeping() && !this.IsSpectating() && (usableWhileCrawling ? (!this.IsIncapacitated()) : (!this.IsWounded())) && !this.HasActiveTelephone && !flag;
	}

	// Token: 0x06001741 RID: 5953 RVA: 0x0008B5B4 File Offset: 0x000897B4
	public override float StartHealth()
	{
		return UnityEngine.Random.Range(50f, 60f);
	}

	// Token: 0x06001742 RID: 5954 RVA: 0x0008B5C8 File Offset: 0x000897C8
	public override float StartMaxHealth()
	{
		return 100f;
	}

	// Token: 0x06001743 RID: 5955 RVA: 0x0008B5D0 File Offset: 0x000897D0
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this._maxHealth * (1f + ((this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.Max_Health, 0f) : 0f));
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x0008B624 File Offset: 0x00089824
	public override float AntiHackVelocity()
	{
		if (this.IsSleeping())
		{
			return 0f;
		}
		if (this.isMounted)
		{
			return this.GetMounted().AntiHackVelocity();
		}
		return this.GetMaxSpeed();
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x0008B650 File Offset: 0x00089850
	public override float AntiHackPadding()
	{
		if (this.isMounted)
		{
			return this.GetMounted().AntiHackPadding();
		}
		return base.AntiHackPadding();
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x0008B66C File Offset: 0x0008986C
	public override OBB WorldSpaceBounds()
	{
		if (this.IsSleeping())
		{
			Vector3 center = this.bounds.center;
			Vector3 size = this.bounds.size;
			center.y /= 2f;
			size.y /= 2f;
			return new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, new Bounds(center, size));
		}
		return base.WorldSpaceBounds();
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x0008B6F0 File Offset: 0x000898F0
	public Vector3 GetMountVelocity()
	{
		global::BaseMountable baseMountable = this.GetMounted();
		if (!(baseMountable != null))
		{
			return Vector3.zero;
		}
		return baseMountable.GetWorldVelocity();
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x0008B71C File Offset: 0x0008991C
	public override Vector3 GetInheritedProjectileVelocity(Vector3 direction)
	{
		global::BaseMountable baseMountable = this.GetMounted();
		if (!baseMountable)
		{
			return base.GetInheritedProjectileVelocity(direction);
		}
		return baseMountable.GetInheritedProjectileVelocity(direction);
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x0008B748 File Offset: 0x00089948
	public override Vector3 GetInheritedThrowVelocity(Vector3 direction)
	{
		global::BaseMountable baseMountable = this.GetMounted();
		if (!baseMountable)
		{
			return base.GetInheritedThrowVelocity(direction);
		}
		return baseMountable.GetInheritedThrowVelocity(direction);
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x0008B774 File Offset: 0x00089974
	public override Vector3 GetInheritedDropVelocity()
	{
		global::BaseMountable baseMountable = this.GetMounted();
		if (!baseMountable)
		{
			return base.GetInheritedDropVelocity();
		}
		return baseMountable.GetInheritedDropVelocity();
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x0008B7A0 File Offset: 0x000899A0
	public override void PreInitShared()
	{
		base.PreInitShared();
		this.cachedProtection = ScriptableObject.CreateInstance<global::ProtectionProperties>();
		this.baseProtection = ScriptableObject.CreateInstance<global::ProtectionProperties>();
		this.inventoryValue.Set(base.GetComponent<global::PlayerInventory>());
		this.blueprints = base.GetComponent<global::PlayerBlueprints>();
		this.metabolism = base.GetComponent<global::PlayerMetabolism>();
		this.modifiers = base.GetComponent<global::PlayerModifiers>();
		this.colliderValue.Set(base.GetComponent<CapsuleCollider>());
		this.eyesValue.Set(base.GetComponent<global::PlayerEyes>());
		this.playerColliderStanding = new global::BasePlayer.CapsuleColliderInfo(this.playerCollider.height, this.playerCollider.radius, this.playerCollider.center);
		this.playerColliderDucked = new global::BasePlayer.CapsuleColliderInfo(1.5f, this.playerCollider.radius, Vector3.up * 0.75f);
		this.playerColliderCrawling = new global::BasePlayer.CapsuleColliderInfo(this.playerCollider.radius, this.playerCollider.radius, Vector3.up * this.playerCollider.radius);
		this.playerColliderLyingDown = new global::BasePlayer.CapsuleColliderInfo(0f, this.playerCollider.radius - 0.1f, Vector3.up * (this.playerCollider.radius - 0.1f));
		this.Belt = new global::PlayerBelt(this);
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x0008B8F8 File Offset: 0x00089AF8
	public override void DestroyShared()
	{
		UnityEngine.Object.Destroy(this.cachedProtection);
		UnityEngine.Object.Destroy(this.baseProtection);
		base.DestroyShared();
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x0008B918 File Offset: 0x00089B18
	public override void ResetState()
	{
		base.ResetState();
		if (this.eyesValue != null)
		{
			this.eyesValue.Dispose();
			this.eyesValue = null;
		}
		if (this.inventoryValue != null)
		{
			this.inventoryValue.Dispose();
			this.inventoryValue = null;
		}
		if (this.colliderValue != null)
		{
			this.colliderValue.Dispose();
			this.colliderValue = null;
		}
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x0008B97C File Offset: 0x00089B7C
	public override bool InSafeZone()
	{
		return base.isServer && base.InSafeZone();
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x0008B990 File Offset: 0x00089B90
	public bool IsInNoRespawnZone()
	{
		return base.isServer && this.InNoRespawnZone();
	}

	// Token: 0x06001750 RID: 5968 RVA: 0x0008B9A4 File Offset: 0x00089BA4
	public bool IsOnATugboat()
	{
		return this.GetMountedVehicle() is global::Tugboat || base.GetParentEntity() is global::Tugboat;
	}

	// Token: 0x06001751 RID: 5969 RVA: 0x0008B9C8 File Offset: 0x00089BC8
	public bool IsInAHelicopter()
	{
		return this.GetMountedVehicle() is global::BaseHelicopter || base.GetParentEntity() is global::BaseHelicopter;
	}

	// Token: 0x06001752 RID: 5970 RVA: 0x0008B9EC File Offset: 0x00089BEC
	public static void ServerCycle(float deltaTime)
	{
		bool flag = ConVar.Server.UsePlayerUpdateJobs > 0;
		for (int i = 0; i < global::BasePlayer.activePlayerList.Values.Count; i++)
		{
			global::BasePlayer basePlayer = global::BasePlayer.activePlayerList[i];
			if (basePlayer == null)
			{
				global::BasePlayer.activePlayerList.RemoveAt(i--);
				if (flag && basePlayer.StableIndex != -1)
				{
					global::BasePlayer.PlayerCache.Remove(basePlayer);
				}
			}
		}
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		if (flag)
		{
			global::BasePlayer.TickCache.Expand(global::BasePlayer.activePlayerList.Count);
		}
		for (int j = 0; j < global::BasePlayer.activePlayerList.Count; j++)
		{
			global::BasePlayer basePlayer2 = global::BasePlayer.activePlayerList[j];
			list.Add(basePlayer2);
			if (flag && basePlayer2.StableIndex == -1)
			{
				global::BasePlayer.PlayerCache.Add(basePlayer2);
				global::BasePlayer.TickCache.Reset(basePlayer2, basePlayer2.tickInterpolator.StartPoint);
			}
		}
		if (flag)
		{
			using (TimeWarning.New("ServerUpdateParallel", 0))
			{
				if (ConVar.Server.EmergencyDisablePlayerJobs && global::BasePlayer.activePlayerList.Count != global::BasePlayer.PlayerCache.Count)
				{
					Debug.LogError("UsePlayerUpdateJobs: desync in player counts between activePlayerList and PlayerCache");
					flag = false;
					ConVar.Server.UsePlayerUpdateJobs = 0;
				}
				if (!global::BasePlayer.ServerUpdateParallel(deltaTime, global::BasePlayer.PlayerCache))
				{
					flag = false;
					ConVar.Server.UsePlayerUpdateJobs = 0;
				}
			}
		}
		if (!flag && global::BasePlayer.PlayerCache.Count > 0)
		{
			global::BasePlayer.PlayerCache.Clear();
		}
		if (!flag)
		{
			global::BasePlayer.OcclusionCanUseFrameCache = false;
			for (int k = 0; k < list.Count; k++)
			{
				if (!(list[k] == null))
				{
					list[k].ServerUpdate(deltaTime);
				}
			}
		}
		try
		{
			using (TimeWarning.New("BasePlayer.BotColliderWorkQueue", 0))
			{
				global::BasePlayer.botColliderWorkQueue.RunList((double)global::BasePlayer.botColliderFrameBudgetMs);
			}
		}
		catch (Exception exception)
		{
			Debug.LogWarning("Server Exception: BasePlayer.BotColliderWorkQueue");
			Debug.LogException(exception);
		}
		if (ConVar.Server.idlekick > 0 && ((SingletonComponent<global::ServerMgr>.Instance.AvailableSlots <= 0 && ConVar.Server.idlekickmode == 1) || ConVar.Server.idlekickmode == 2))
		{
			for (int l = 0; l < list.Count; l++)
			{
				if (list[l].IdleTime >= (float)(ConVar.Server.idlekick * 60) && (!list[l].IsAdmin || ConVar.Server.idlekickadmins != 0) && (!list[l].IsDeveloper || ConVar.Server.idlekickadmins != 0))
				{
					list[l].Kick("Idle for " + ConVar.Server.idlekick.ToString() + " minutes", true);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x06001753 RID: 5971 RVA: 0x0008BCA8 File Offset: 0x00089EA8
	private bool ManuallyCheckSafezone()
	{
		if (!base.isServer)
		{
			return false;
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::Vis.Colliders<Collider>(base.transform.position, 0f, list, -1, QueryTriggerInteraction.Collide);
		using (List<Collider>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<global::TriggerSafeZone>() != null)
				{
					Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
					return true;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return false;
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x0008BD38 File Offset: 0x00089F38
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		if ((baseEntity.InSafeZone() || this.InSafeZone() || this.ManuallyCheckSafezone()) && baseEntity.userID != this.userID)
		{
			return false;
		}
		if (global::RelationshipManager.ServerInstance != null)
		{
			if ((this.IsSleeping() || this.IsIncapacitated()) && !global::RelationshipManager.ServerInstance.HasRelations(baseEntity.userID, this.userID))
			{
				global::RelationshipManager.ServerInstance.SetRelationship(baseEntity, this, global::RelationshipManager.RelationshipType.Acquaintance, 1, false);
			}
			global::RelationshipManager.ServerInstance.SetSeen(baseEntity, this);
		}
		if (this.IsCrawling())
		{
			this.GoToIncapacitated(null);
		}
		if (this.inventory.crafting != null)
		{
			this.inventory.crafting.CancelAll();
		}
		return base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06001755 RID: 5973 RVA: 0x0008BE10 File Offset: 0x0008A010
	public Bounds GetBounds(bool ducked)
	{
		return new Bounds(base.transform.position + global::BasePlayer.GetOffset(ducked), global::BasePlayer.GetSize(ducked));
	}

	// Token: 0x06001756 RID: 5974 RVA: 0x0008BE34 File Offset: 0x0008A034
	public Bounds GetBounds()
	{
		return this.GetBounds(this.modelState.ducked);
	}

	// Token: 0x06001757 RID: 5975 RVA: 0x0008BE48 File Offset: 0x0008A048
	public Vector3 GetCenter(bool ducked)
	{
		return base.transform.position + global::BasePlayer.GetOffset(ducked);
	}

	// Token: 0x06001758 RID: 5976 RVA: 0x0008BE60 File Offset: 0x0008A060
	public Vector3 GetOcclusionOffset()
	{
		return base.transform.position + global::PlayerEyes.EyeOffset;
	}

	// Token: 0x06001759 RID: 5977 RVA: 0x0008BE78 File Offset: 0x0008A078
	public Vector3 GetCenter()
	{
		return this.GetCenter(this.modelState.ducked);
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x0008BE8C File Offset: 0x0008A08C
	public static Vector3 GetOffset(bool ducked)
	{
		if (ducked)
		{
			return new Vector3(0f, 0.55f, 0f);
		}
		return new Vector3(0f, 0.9f, 0f);
	}

	// Token: 0x0600175B RID: 5979 RVA: 0x0008BEBC File Offset: 0x0008A0BC
	public Vector3 GetOffset()
	{
		return global::BasePlayer.GetOffset(this.modelState.ducked);
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x0008BED0 File Offset: 0x0008A0D0
	public static Vector3 GetSize(bool ducked)
	{
		if (ducked)
		{
			return new Vector3(1f, 1.1f, 1f);
		}
		return new Vector3(1f, 1.8f, 1f);
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x0008BF00 File Offset: 0x0008A100
	public Vector3 GetSize()
	{
		return global::BasePlayer.GetSize(this.modelState.ducked);
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x0008BF14 File Offset: 0x0008A114
	public static float GetHeight(bool ducked)
	{
		if (ducked)
		{
			return 1.1f;
		}
		return 1.8f;
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x0008BF24 File Offset: 0x0008A124
	public float GetHeight()
	{
		return global::BasePlayer.GetHeight(this.modelState.ducked);
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x0008BF38 File Offset: 0x0008A138
	public static float GetRadius()
	{
		return 0.5f;
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x0008BF40 File Offset: 0x0008A140
	public static float GetJumpHeight()
	{
		return 1.5f;
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x0008BF48 File Offset: 0x0008A148
	public override Vector3 TriggerPoint()
	{
		return base.transform.position + global::BasePlayer.NoClipOffset();
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x0008BF60 File Offset: 0x0008A160
	public static Vector3 NoClipOffset()
	{
		return new Vector3(0f, global::BasePlayer.GetHeight(true) - global::BasePlayer.GetRadius(), 0f);
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x0008BF80 File Offset: 0x0008A180
	public static float NoClipRadius(float margin)
	{
		return global::BasePlayer.GetRadius() - margin;
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x0008BF8C File Offset: 0x0008A18C
	public float MaxDeployDistance(global::Item item)
	{
		return 8f;
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x0008BF94 File Offset: 0x0008A194
	public float GetMinSpeed()
	{
		return this.GetSpeed(0f, 0f, 1f);
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x0008BFAC File Offset: 0x0008A1AC
	public float GetMaxSpeed()
	{
		return this.GetSpeed(1f, 0f, 0f);
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x0008BFC4 File Offset: 0x0008A1C4
	public float GetSpeed(float running, float ducking, float crawling)
	{
		return this.GetSpeed(running, ducking, crawling, this.IsSwimming());
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x0008BFD8 File Offset: 0x0008A1D8
	internal float GetSpeed(float running, float ducking, float crawling, bool isSwimming)
	{
		float num = 1f;
		num -= this.clothingMoveSpeedReduction;
		if (isSwimming)
		{
			num += this.clothingWaterSpeedBonus;
		}
		if (crawling > 0f)
		{
			return Mathf.Lerp(2.8f, 0.72f, crawling) * num * this.GetModifiersMovementMultiplier();
		}
		return Mathf.Lerp(Mathf.Lerp(2.8f, 5.5f, running), 1.7f, ducking) * num * this.weaponMoveSpeedScale * this.GetModifiersMovementMultiplier();
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x0008C050 File Offset: 0x0008A250
	private float GetModifiersMovementMultiplier()
	{
		float num = (this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.MoveSpeed, 0f) : 0f;
		return 1f + num;
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x0008C08C File Offset: 0x0008A28C
	public unsafe override void OnAttacked(global::HitInfo info)
	{
		if (Interface.CallHook("IOnBasePlayerAttacked", this, info) != null)
		{
			return;
		}
		float health = base.health;
		if (this.InSafeZone() && !this.IsHostile() && info.Initiator != null && info.Initiator != this)
		{
			info.damageTypes.ScaleAll(0f);
		}
		if (base.isServer)
		{
			global::HitArea boneArea = info.boneArea;
			if (boneArea != (global::HitArea)-1)
			{
				List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
				list.AddRange(this.inventory.containerWear.itemList);
				for (int i = 0; i < list.Count; i++)
				{
					global::Item item = list[i];
					if (item != null)
					{
						global::ItemModWearable component = item.info.GetComponent<global::ItemModWearable>();
						if (!(component == null) && component.ProtectsArea(boneArea))
						{
							item.OnAttacked(info);
						}
					}
				}
				Facepunch.Pool.Free<global::Item>(ref list, false);
				this.inventory.ServerUpdate(0f);
			}
		}
		base.OnAttacked(info);
		if (base.isServer && base.isServer && info.hasDamage)
		{
			if (!info.damageTypes.Has(Rust.DamageType.Bleeding) && info.damageTypes.IsBleedCausing() && !this.IsWounded() && !this.IsImmortalTo(info) && !info.damageTypes.Has(Rust.DamageType.BeeSting))
			{
				float num = (this.modifiers != null) ? Mathf.Clamp01(1f - this.modifiers.GetValue(global::Modifier.ModifierType.Clotting, 0f)) : 1f;
				this.metabolism.bleeding.Add(info.damageTypes.Total() * 0.2f * num);
			}
			if (this.isMounted)
			{
				this.GetMounted().MounteeTookDamage(this, info);
			}
			this.CheckDeathCondition(info);
			if (this.net != null && this.net.connection != null)
			{
				base.ClientRPC(global::RpcTarget.Player("TakeDamageHit", this));
			}
			string a = global::StringPool.Get(info.HitBone);
			bool flag = Vector3.Dot((info.PointEnd - info.PointStart).normalized, this.eyes.BodyForward()) > 0.4f;
			global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
			if (initiatorPlayer && !info.damageTypes.IsMeleeType())
			{
				initiatorPlayer.LifeStoryShotHit(info.Weapon);
			}
			if (info.isHeadshot)
			{
				if (flag)
				{
					base.SignalBroadcast(global::BaseEntity.Signal.Flinch_RearHead, string.Empty, null);
				}
				else
				{
					base.SignalBroadcast(global::BaseEntity.Signal.Flinch_Head, string.Empty, null);
				}
				if (!initiatorPlayer || !initiatorPlayer.limitNetworking)
				{
					global::Effect.server.Run("assets/bundled/prefabs/fx/headshot.prefab", this, 0U, new Vector3(0f, 2f, 0f), Vector3.zero, (initiatorPlayer != null) ? initiatorPlayer.net.connection : null, false, null, 0, global::Effect.Type.Generic);
				}
				if (initiatorPlayer)
				{
					initiatorPlayer.stats.Add("headshot", 1, (global::Stats)5);
					if (initiatorPlayer.IsBeingSpectated)
					{
						ReadOnlySpan<global::BasePlayer> spectators = initiatorPlayer.GetSpectators();
						for (int j = 0; j < spectators.Length; j++)
						{
							global::BasePlayer basePlayer = *spectators[j];
							basePlayer.ClientRPC(global::RpcTarget.Player("SpectatedPlayerHeadshot", basePlayer));
						}
					}
				}
			}
			else if (flag)
			{
				base.SignalBroadcast(global::BaseEntity.Signal.Flinch_RearTorso, string.Empty, null);
			}
			else if (a == "spine" || a == "spine2")
			{
				base.SignalBroadcast(global::BaseEntity.Signal.Flinch_Stomach, string.Empty, null);
			}
			else
			{
				base.SignalBroadcast(global::BaseEntity.Signal.Flinch_Chest, string.Empty, null);
			}
		}
		if (this.stats != null)
		{
			if (this.IsWounded())
			{
				this.stats.combat.LogAttack(info, "wounded", health);
			}
			else if (this.IsDead())
			{
				this.stats.combat.LogAttack(info, "killed", health);
			}
			else
			{
				this.stats.combat.LogAttack(info, "", health);
			}
		}
		if (ConVar.Global.cinematicGingerbreadCorpses)
		{
			info.HitMaterial = ConVar.Global.GingerbreadMaterialID();
		}
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x0008C498 File Offset: 0x0008A698
	public void EnablePlayerCollider()
	{
		if (this.playerCollider.enabled)
		{
			return;
		}
		if (Interface.CallHook("OnPlayerColliderEnable", this, this.playerCollider) != null)
		{
			return;
		}
		if (base.isServer & this.isInvisible)
		{
			return;
		}
		this.RefreshColliderSize(true);
		this.playerCollider.enabled = true;
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x0008C4EC File Offset: 0x0008A6EC
	public void DisablePlayerCollider()
	{
		if (!this.playerCollider.enabled)
		{
			return;
		}
		base.RemoveFromTriggers();
		this.playerCollider.enabled = false;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x0008C510 File Offset: 0x0008A710
	public void RefreshColliderSize(bool forced)
	{
		if (this.playerCollider == null)
		{
			return;
		}
		if (!forced)
		{
			if (!this.playerCollider.enabled)
			{
				return;
			}
			if (UnityEngine.Time.time < this.nextColliderRefreshTime)
			{
				return;
			}
		}
		this.nextColliderRefreshTime = UnityEngine.Time.time + 0.25f + UnityEngine.Random.Range(-0.05f, 0.05f);
		global::BaseMountable baseMountable = this.GetMounted();
		global::BasePlayer.CapsuleColliderInfo customPlayerCollider;
		if (baseMountable != null && baseMountable.IsValid())
		{
			if (baseMountable.modifiesPlayerCollider)
			{
				customPlayerCollider = baseMountable.customPlayerCollider;
			}
			else
			{
				customPlayerCollider = this.playerColliderStanding;
			}
		}
		else if (this.IsIncapacitated() || this.IsSleeping())
		{
			customPlayerCollider = this.playerColliderLyingDown;
		}
		else if (this.IsCrawling())
		{
			customPlayerCollider = this.playerColliderCrawling;
		}
		else if (this.modelState.ducked || this.IsSwimming())
		{
			customPlayerCollider = this.playerColliderDucked;
		}
		else
		{
			customPlayerCollider = this.playerColliderStanding;
		}
		if (this.playerCollider.height != customPlayerCollider.height || this.playerCollider.radius != customPlayerCollider.radius || this.playerCollider.center != customPlayerCollider.center)
		{
			this.playerCollider.height = customPlayerCollider.height;
			this.playerCollider.radius = customPlayerCollider.radius;
			this.playerCollider.center = customPlayerCollider.center;
		}
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x0008C660 File Offset: 0x0008A860
	private void SetPlayerRigidbodyState(bool isEnabled)
	{
		if (isEnabled)
		{
			this.AddPlayerRigidbody();
			return;
		}
		this.RemovePlayerRigidbody();
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x0008C674 File Offset: 0x0008A874
	public void AddPlayerRigidbody()
	{
		if (this.playerRigidbody == null)
		{
			this.playerRigidbody = base.gameObject.GetComponent<Rigidbody>();
		}
		if (this.playerRigidbody == null)
		{
			this.playerRigidbody = base.gameObject.AddComponent<Rigidbody>();
			this.playerRigidbody.useGravity = false;
			this.playerRigidbody.isKinematic = true;
			this.playerRigidbody.mass = 1f;
			this.playerRigidbody.interpolation = RigidbodyInterpolation.None;
			this.playerRigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		}
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x0008C700 File Offset: 0x0008A900
	public void RemovePlayerRigidbody()
	{
		if (this.playerRigidbody == null)
		{
			this.playerRigidbody = base.gameObject.GetComponent<Rigidbody>();
		}
		if (this.playerRigidbody != null)
		{
			base.RemoveFromTriggers();
			UnityEngine.Object.DestroyImmediate(this.playerRigidbody);
			this.playerRigidbody = null;
		}
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x0008C754 File Offset: 0x0008A954
	public bool IsEnsnared()
	{
		if (this.triggers == null)
		{
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			if (this.triggers[i] is global::TriggerEnsnare)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x0008C798 File Offset: 0x0008A998
	public bool IsAttacking()
	{
		global::HeldEntity heldEntity = this.GetHeldEntity();
		if (heldEntity == null)
		{
			return false;
		}
		global::AttackEntity attackEntity = heldEntity as global::AttackEntity;
		return !(attackEntity == null) && attackEntity.NextAttackTime - UnityEngine.Time.time > attackEntity.repeatDelay - 1f;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x0008C7E4 File Offset: 0x0008A9E4
	public bool CanAttack()
	{
		global::HeldEntity heldEntity = this.GetHeldEntity();
		if (heldEntity == null)
		{
			return false;
		}
		bool flag = this.IsSwimming();
		bool flag2 = heldEntity.CanBeUsedInWater();
		return !this.modelState.onLadder && !this.modelState.blocking && (flag || this.modelState.onground) && (!flag || flag2) && !this.IsEnsnared();
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x0008C854 File Offset: 0x0008AA54
	public bool OnLadder()
	{
		return this.modelState.onLadder && !this.IsWounded() && base.FindTrigger<global::TriggerLadder>();
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x0008C878 File Offset: 0x0008AA78
	public bool IsSwimming()
	{
		return global::BasePlayer.IsSwimming(this.WaterFactor());
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x0008C888 File Offset: 0x0008AA88
	public static bool IsSwimming(float waterFactor)
	{
		return waterFactor >= 0.65f;
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0008C898 File Offset: 0x0008AA98
	public bool IsHeadUnderwater()
	{
		return this.WaterFactor() > 0.75f;
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x0008C8A8 File Offset: 0x0008AAA8
	public virtual bool IsOnGround()
	{
		return this.modelState.onground;
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x0008C8B8 File Offset: 0x0008AAB8
	public bool IsRunning()
	{
		return this.modelState != null && this.modelState.sprinting;
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x0008C8D0 File Offset: 0x0008AAD0
	public bool IsDucked()
	{
		return this.modelState != null && this.modelState.ducking > 0.5f;
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0008C8F0 File Offset: 0x0008AAF0
	public void ShowToast(global::GameTip.Styles style, Translate.Phrase phrase, bool overlay = false, params string[] arguments)
	{
		if (base.isServer)
		{
			this.SendConsoleCommand("gametip.showtoast_translated", new object[]
			{
				(int)style,
				phrase.token,
				phrase.english,
				overlay,
				arguments
			});
			return;
		}
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0008C940 File Offset: 0x0008AB40
	public void ShowBlockedByEntityToast(global::BaseEntity ent, Translate.Phrase fallbackError = null)
	{
		if (ent == null)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("CLIENT_ShowBlockedByToast", this), ent.net.ID, fallbackError.token, fallbackError.english);
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x0008C974 File Offset: 0x0008AB74
	public void ChatMessage(string msg)
	{
		if (!base.isServer)
		{
			return;
		}
		if (Interface.CallHook("OnMessagePlayer", msg, this) != null)
		{
			return;
		}
		this.SendConsoleCommand("chat.add", new object[]
		{
			2,
			0,
			msg
		});
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0008C9C4 File Offset: 0x0008ABC4
	public void ConsoleMessage(string msg)
	{
		if (base.isServer)
		{
			this.SendConsoleCommand("echo " + msg, Array.Empty<object>());
			return;
		}
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x0008C9E8 File Offset: 0x0008ABE8
	public override float PenetrationResistance(global::HitInfo info)
	{
		return 100f;
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x0008C9F0 File Offset: 0x0008ABF0
	public override void ScaleDamage(global::HitInfo info)
	{
		if (this.isMounted)
		{
			this.GetMounted().ScaleDamageForPlayer(this, info);
		}
		if (info.UseProtection)
		{
			global::HitArea boneArea = info.boneArea;
			if (boneArea != (global::HitArea)-1)
			{
				this.cachedProtection.Clear();
				this.cachedProtection.Add(this.inventory.containerWear.itemList, boneArea);
				this.cachedProtection.Multiply(Rust.DamageType.Arrow, ConVar.Server.arrowarmor);
				this.cachedProtection.Multiply(Rust.DamageType.Bullet, ConVar.Server.bulletarmor);
				this.cachedProtection.Multiply(Rust.DamageType.Slash, ConVar.Server.meleearmor);
				this.cachedProtection.Multiply(Rust.DamageType.Blunt, ConVar.Server.meleearmor);
				this.cachedProtection.Multiply(Rust.DamageType.Stab, ConVar.Server.meleearmor);
				this.cachedProtection.Multiply(Rust.DamageType.Bleeding, ConVar.Server.bleedingarmor);
				this.cachedProtection.Scale(info.damageTypes, 1f);
			}
			else
			{
				this.baseProtection.Scale(info.damageTypes, 1f);
			}
		}
		if (info.damageProperties)
		{
			info.damageProperties.ScaleDamage(info);
		}
		if (!this.IsNpc && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc)
		{
			info.damageTypes.Scale(Rust.DamageType.Bullet, ConVar.Server.pvpBulletDamageMultiplier);
		}
		if (this.IsNpc && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc)
		{
			info.damageTypes.Total();
			info.damageTypes.Scale(Rust.DamageType.Bullet, ConVar.Server.pveBulletDamageMultiplier);
		}
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x0008CB7C File Offset: 0x0008AD7C
	public void ResetWeaponMoveSpeedScale()
	{
		this.weaponMoveSpeedScale = 1f;
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x0008CB8C File Offset: 0x0008AD8C
	private void UpdateMoveSpeedFromClothing()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = false;
		bool flag2 = false;
		float num4 = 0f;
		this.eggVision = 0f;
		base.Weight = 0f;
		foreach (global::Item item in this.inventory.containerWear.itemList)
		{
			global::ItemModWearable component = item.info.GetComponent<global::ItemModWearable>();
			if (component)
			{
				if (component.blocksAiming)
				{
					flag = true;
				}
				if (component.blocksEquipping)
				{
					flag2 = true;
				}
				num4 += component.accuracyBonus;
				this.eggVision += component.eggVision;
				base.Weight += component.weight;
				float num5 = 0f;
				float num6 = 0f;
				global::ItemModContainerArmorSlot itemModContainerArmorSlot;
				if (item.info.TryGetComponent<global::ItemModContainerArmorSlot>(out itemModContainerArmorSlot))
				{
					num6 = itemModContainerArmorSlot.TotalSpeedReduction(item);
				}
				if (component.movementProperties != null)
				{
					num5 = component.movementProperties.speedReduction;
					num3 += component.movementProperties.waterSpeedBonus;
				}
				float num7 = num5 + num6;
				num = Mathf.Max(num, num7);
				num2 += num7;
			}
		}
		this.clothingAccuracyBonus = num4;
		this.clothingMoveSpeedReduction = Mathf.Max(num2, num);
		this.clothingBlocksAiming = flag;
		this.clothingWaterSpeedBonus = num3;
		this.equippingBlocked = flag2;
		if (base.isServer && this.equippingBlocked)
		{
			this.UpdateActiveItem(default(ItemId));
		}
		if (base.isServer && this.isMounted)
		{
			global::BaseVehicle mountedVehicle = this.GetMountedVehicle();
			if (mountedVehicle != null)
			{
				mountedVehicle.OnMountedPlayerWeightChanged(this);
			}
		}
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x0008CD64 File Offset: 0x0008AF64
	public virtual void UpdateProtectionFromClothing()
	{
		this.baseProtection.Clear();
		this.baseProtection.Add(this.inventory.containerWear.itemList, (global::HitArea)-1);
		float num = 0.16666667f;
		for (int i = 0; i < this.baseProtection.amounts.Length; i++)
		{
			if (i != 17 && i != 25)
			{
				if (i == 22)
				{
					this.baseProtection.amounts[i] = 1f;
				}
				else
				{
					this.baseProtection.amounts[i] *= num;
				}
			}
		}
		float value = this.baseProtection.amounts[17];
		this.baseProtection.amounts[17] = Mathf.Clamp(value, -1f, global::Radiation.MaxExposureProtection);
		if (!this.IsNpc)
		{
			this.baseProtection.amounts[16] = Mathf.Clamp(this.baseProtection.amounts[16], 0f, ConVar.Server.max_explosive_protection);
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x0008CE50 File Offset: 0x0008B050
	public override string Categorize()
	{
		return "player";
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x0008CE58 File Offset: 0x0008B058
	public override string ToString()
	{
		if (this._name == null)
		{
			if (base.isServer)
			{
				this._name = string.Format("{0}[{1}]", this.displayName, this.userID.Get());
			}
			else
			{
				this._name = base.ShortPrefabName;
			}
		}
		return this._name;
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x0008CEB0 File Offset: 0x0008B0B0
	public string GetDebugStatus()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Entity: {0}\n", this.ToString());
		stringBuilder.AppendFormat("Name: {0}\n", this.displayName);
		stringBuilder.AppendFormat("SteamID: {0}\n", this.userID.Get());
		foreach (object obj in Enum.GetValues(typeof(global::BasePlayer.PlayerFlags)))
		{
			global::BasePlayer.PlayerFlags playerFlags = (global::BasePlayer.PlayerFlags)obj;
			stringBuilder.AppendFormat("{1}: {0}\n", this.HasPlayerFlag(playerFlags), playerFlags);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x0008CF78 File Offset: 0x0008B178
	public override global::Item GetItem(ItemId itemId)
	{
		if (this.inventory == null)
		{
			return null;
		}
		return this.inventory.FindItemByUID(itemId);
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x06001789 RID: 6025 RVA: 0x0008CF98 File Offset: 0x0008B198
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return base.Traits | global::BaseEntity.TraitFlag.Human | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat | global::BaseEntity.TraitFlag.Alive;
		}
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x0008CFAC File Offset: 0x0008B1AC
	public override float WaterFactor()
	{
		global::WaterLevel.WaterInfo waterInfo;
		return this.WaterFactor(out waterInfo);
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x0008CFC4 File Offset: 0x0008B1C4
	public float WaterFactor(out global::WaterLevel.WaterInfo info)
	{
		if (this.GetMounted().IsValid())
		{
			return this.GetMounted().WaterFactorForPlayer(this, out info);
		}
		return this.GetUnmountedWaterFactor(out info);
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x0008CFE8 File Offset: 0x0008B1E8
	public float GetUnmountedWaterFactor(out global::WaterLevel.WaterInfo info)
	{
		if (base.GetParentEntity() != null && base.GetParentEntity().BlocksWaterFor(this))
		{
			info = default(global::WaterLevel.WaterInfo);
			return 0f;
		}
		Vector3 a = this.playerCollider.transform.TransformPoint(this.playerCollider.center);
		float radius = this.playerCollider.radius;
		float d = (this.playerCollider.height <= 2f * radius || this.IsSleeping()) ? 0f : (this.playerCollider.height * 0.5f - radius);
		Vector3 start = a - this.playerCollider.transform.up * d;
		Vector3 end = a + this.playerCollider.transform.up * d;
		info = global::WaterLevel.GetWaterInfo(start, end, radius, true, true, this);
		return global::WaterLevel.Factor(info, start, end, radius);
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x0008D0D0 File Offset: 0x0008B2D0
	public unsafe static void GetWaterFactors(global::BasePlayer[] playerCache, NativeArray<Vector3>.ReadOnly posi, NativeArray<Quaternion>.ReadOnly rots, NativeArray<int>.ReadOnly indices, NativeArray<global::WaterLevel.WaterInfo> infos, NativeArray<float> factors)
	{
		using (TimeWarning.New("GetWaterFactors", 0))
		{
			ReadOnlySpan<global::BasePlayer> readOnlySpan = playerCache;
			NativeList<int> nativeList = new NativeList<int>(indices.Length, Allocator.TempJob);
			foreach (int num in indices)
			{
				global::BasePlayer basePlayer = *readOnlySpan[num];
				global::BaseMountable baseMountable = basePlayer.GetMounted();
				if (baseMountable.IsValid())
				{
					global::WaterLevel.WaterInfo value;
					factors[num] = baseMountable.WaterFactorForPlayer(basePlayer, out value);
					infos[num] = value;
				}
				else if (basePlayer.GetParentEntity() != null && basePlayer.GetParentEntity().BlocksWaterFor(basePlayer))
				{
					infos[num] = default(global::WaterLevel.WaterInfo);
					factors[num] = 0f;
				}
				else
				{
					nativeList.AddNoResize(num);
				}
			}
			if (!nativeList.IsEmpty)
			{
				NativeArray<Vector3> starts = new NativeArray<Vector3>(readOnlySpan.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> ends = new NativeArray<Vector3>(readOnlySpan.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<float> radii = new NativeArray<float>(readOnlySpan.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<int>.ReadOnly indices2 = nativeList.AsReadOnly();
				foreach (int index in indices2)
				{
					CapsuleCollider playerCollider = readOnlySpan[index]->playerCollider;
					starts[index] = playerCollider.center;
					ends[index] = new Vector2(playerCollider.radius, playerCollider.height);
				}
				BasePlayerJobs.GetWaterFactorsParamsJobIndirect getWaterFactorsParamsJobIndirect = new BasePlayerJobs.GetWaterFactorsParamsJobIndirect
				{
					Starts = starts,
					Ends = ends,
					Radii = radii,
					Pos = posi,
					Rots = rots,
					Indices = indices2
				};
				ref getWaterFactorsParamsJobIndirect.RunByRef<BasePlayerJobs.GetWaterFactorsParamsJobIndirect>();
				global::WaterLevel.GetWaterInfos(starts.AsReadOnly(), ends.AsReadOnly(), radii.AsReadOnly(), new ReadOnlySpan<global::BaseEntity>(playerCache), indices2, true, true, infos);
				BasePlayerJobs.CalcWaterFactorsJobIndirect calcWaterFactorsJobIndirect = new BasePlayerJobs.CalcWaterFactorsJobIndirect
				{
					Factors = factors,
					Indices = indices2,
					Infos = infos.AsReadOnly(),
					Starts = starts.AsReadOnly(),
					Ends = ends.AsReadOnly(),
					Radii = radii.AsReadOnly()
				};
				ref calcWaterFactorsJobIndirect.RunByRef<BasePlayerJobs.CalcWaterFactorsJobIndirect>();
				starts.Dispose();
				ends.Dispose();
				radii.Dispose();
			}
			nativeList.Dispose();
		}
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x0008D3B4 File Offset: 0x0008B5B4
	public override float AirFactor()
	{
		float num = (this.WaterFactor() >= 1f) ? 0f : 1f;
		global::BaseMountable baseMountable = this.GetMounted();
		if (baseMountable.IsValid() && baseMountable.BlocksWaterFor(this))
		{
			float num2 = baseMountable.AirFactor();
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x0008D404 File Offset: 0x0008B604
	public float GetOxygenTime(out global::ItemModGiveOxygen.AirSupplyType airSupplyType)
	{
		global::BaseVehicle mountedVehicle = this.GetMountedVehicle();
		if (mountedVehicle.IsValid())
		{
			global::IAirSupply airSupply = mountedVehicle as global::IAirSupply;
			if (airSupply != null)
			{
				float airTimeRemaining = airSupply.GetAirTimeRemaining(null);
				if (airTimeRemaining > 0f)
				{
					airSupplyType = airSupply.AirType;
					return airTimeRemaining;
				}
			}
		}
		foreach (global::Item item in this.inventory.containerWear.itemList)
		{
			global::IAirSupply componentInChildren = item.info.GetComponentInChildren<global::IAirSupply>();
			if (componentInChildren != null)
			{
				float airTimeRemaining2 = componentInChildren.GetAirTimeRemaining(item);
				if (airTimeRemaining2 > 0f)
				{
					airSupplyType = componentInChildren.AirType;
					return airTimeRemaining2;
				}
			}
		}
		airSupplyType = global::ItemModGiveOxygen.AirSupplyType.Lungs;
		if (this.metabolism.oxygen.value > 0.5f)
		{
			float num = 5f;
			float num2 = Mathf.InverseLerp(0.5f, 1f, this.metabolism.oxygen.value);
			return num * num2;
		}
		return 0f;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0008D510 File Offset: 0x0008B710
	public override bool ShouldInheritNetworkGroup()
	{
		return false;
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x0008D514 File Offset: 0x0008B714
	public static bool AnyPlayersVisibleToEntity(Vector3 pos, float radius, global::BaseEntity source, Vector3 entityEyePos, bool ignorePlayersWithPriv = false)
	{
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		List<global::BasePlayer> list2 = Facepunch.Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(pos, radius, list2, 131072, QueryTriggerInteraction.Collide);
		bool flag = false;
		foreach (global::BasePlayer basePlayer in list2)
		{
			if (!basePlayer.IsSleeping() && basePlayer.IsAlive() && (!basePlayer.IsBuildingAuthed() || !ignorePlayersWithPriv))
			{
				list.Clear();
				global::GamePhysics.TraceAll(new Ray(basePlayer.eyes.position, (entityEyePos - basePlayer.eyes.position).normalized), 0f, list, 9f, 1218519297, QueryTriggerInteraction.UseGlobal, null);
				for (int i = 0; i < list.Count; i++)
				{
					global::BaseEntity entity = list[i].GetEntity();
					if (entity != null && (entity == source || entity.EqualNetID(source)))
					{
						flag = true;
						break;
					}
					if (!(entity != null) || entity.ShouldBlockProjectiles())
					{
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list2);
		return flag;
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x0008D65C File Offset: 0x0008B85C
	public bool IsStandingOnEntity(global::BaseEntity standingOn, int layerMask)
	{
		global::BaseEntity standingOnEntity = this.GetStandingOnEntity(layerMask);
		if (standingOnEntity == null)
		{
			return false;
		}
		if (standingOnEntity.EqualNetID(standingOn))
		{
			return true;
		}
		global::BaseEntity parentEntity = standingOnEntity.GetParentEntity();
		return parentEntity != null && parentEntity.EqualNetID(standingOn);
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x0008D6A4 File Offset: 0x0008B8A4
	public global::BaseEntity GetStandingOnEntity(int layerMask)
	{
		if (!this.IsOnGround())
		{
			return null;
		}
		RaycastHit hit;
		if (UnityEngine.Physics.SphereCast(base.transform.position + Vector3.up * (0.25f + global::BasePlayer.GetRadius()), global::BasePlayer.GetRadius() * 0.95f, Vector3.down, out hit, 4f, layerMask))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity != null)
			{
				return entity;
			}
		}
		return null;
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x0008D714 File Offset: 0x0008B914
	public void SetActiveTelephone(global::PhoneController t)
	{
		this.activeTelephone = t;
		Interface.CallHook("OnActiveTelephoneUpdated", this, t);
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06001795 RID: 6037 RVA: 0x0008D72C File Offset: 0x0008B92C
	public bool HasActiveTelephone
	{
		get
		{
			return this.activeTelephone != null;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06001796 RID: 6038 RVA: 0x0008D73C File Offset: 0x0008B93C
	public bool IsDesigningAI
	{
		get
		{
			return this.designingAIEntity != null;
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x0008D74C File Offset: 0x0008B94C
	public void ClearDesigningAIEntity()
	{
		if (this.IsDesigningAI)
		{
			IAIDesign component = this.designingAIEntity.GetComponent<IAIDesign>();
			if (component != null)
			{
				component.StopDesigning();
			}
		}
		this.designingAIEntity = null;
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x0008DC84 File Offset: 0x0008BE84
	[CompilerGenerated]
	internal static void <SendEntityUpdates>g__GatherFromQueue|73_0(global::BasePlayer player, global::BasePlayer.NetworkQueueList queue, int batchSize, HashSet<global::BaseEntity> alreadyScheduledPairs, [TupleElementNames(new string[]
	{
		"from",
		"to"
	})] BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> shouldNetworkToPairs)
	{
		if (queue.queueInternal.IsEmpty<global::BaseNetworkable>())
		{
			return;
		}
		using (TimeWarning.New("GatherFromQueue", 0))
		{
			using (PooledList<global::BaseNetworkable> pooledList = Facepunch.Pool.Get<PooledList<global::BaseNetworkable>>())
			{
				int num = 0;
				foreach (global::BaseNetworkable baseNetworkable in queue.queueInternal)
				{
					pooledList.Add(baseNetworkable);
					if (!(baseNetworkable == null) && baseNetworkable.net != null)
					{
						global::BaseEntity baseEntity = baseNetworkable as global::BaseEntity;
						if (!alreadyScheduledPairs.Contains(baseEntity))
						{
							alreadyScheduledPairs.Add(baseEntity);
							shouldNetworkToPairs.Add(new ValueTuple<global::BaseEntity, global::BasePlayer>(baseEntity, player));
							if (++num > batchSize)
							{
								break;
							}
						}
					}
				}
				if (pooledList.Count == queue.queueInternal.Count)
				{
					queue.queueInternal.Clear();
					if (queue.MaxLength > 2048)
					{
						queue.queueInternal = new HashSet<global::BaseNetworkable>();
						queue.MaxLength = 0;
					}
				}
				else
				{
					foreach (global::BaseNetworkable item in pooledList)
					{
						queue.queueInternal.Remove(item);
					}
				}
			}
		}
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x0008DE28 File Offset: 0x0008C028
	[CompilerGenerated]
	internal static void <SendEntityUpdates>g__BuildDependencyChains|73_1([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> queuePairs, int indexOffset, BufferList<int> depChains)
	{
		using (TimeWarning.New("BuildDependencyChains", 0))
		{
			Dictionary<ulong, int> dictionary = Facepunch.Pool.Get<Dictionary<ulong, int>>();
			for (int i = 0; i < queuePairs.Length; i++)
			{
				ulong value = queuePairs[i].Item1.net.ID.Value;
				dictionary.Add(value, i);
			}
			Dictionary<ulong, List<int>> dictionary2 = Facepunch.Pool.Get<Dictionary<ulong, List<int>>>();
			for (int j = 0; j < queuePairs.Length; j++)
			{
				List<int> list;
				global::BasePlayer.<SendEntityUpdates>g__AccumulateParents|73_2(queuePairs[j].Item1, j, dictionary, dictionary2, out list);
			}
			foreach (KeyValuePair<ulong, List<int>> keyValuePair in dictionary2)
			{
				List<int> list;
				ulong num;
				keyValuePair.Deconstruct(out num, out list);
				List<int> list2 = list;
				depChains.Add(list2.Count);
				foreach (int num2 in list2)
				{
					int element = num2 + indexOffset;
					depChains.Add(element);
				}
				List<int> list3 = list2;
				Facepunch.Pool.FreeUnmanaged<int>(ref list3);
			}
			Facepunch.Pool.FreeUnmanaged<ulong, List<int>>(ref dictionary2);
			Facepunch.Pool.FreeUnmanaged<ulong, int>(ref dictionary);
		}
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x0008DFA8 File Offset: 0x0008C1A8
	[CompilerGenerated]
	internal static void <SendEntityUpdates>g__AccumulateParents|73_2(global::BaseEntity ent, int index, Dictionary<ulong, int> parentIndMap, Dictionary<ulong, List<int>> chainsPerRoot, out List<int> chain)
	{
		global::BaseEntity parentEntity = ent.GetParentEntity();
		if (!parentEntity.IsRealNull())
		{
			ulong value = parentEntity.net.ID.Value;
			int index2;
			if (parentIndMap.TryGetValue(value, out index2))
			{
				global::BasePlayer.<SendEntityUpdates>g__AccumulateParents|73_2(parentEntity, index2, parentIndMap, chainsPerRoot, out chain);
			}
			else
			{
				ulong value2 = ent.net.ID.Value;
				if (!chainsPerRoot.TryGetValue(value2, out chain))
				{
					chain = Facepunch.Pool.Get<List<int>>();
					chainsPerRoot.Add(ent.net.ID.Value, chain);
				}
			}
		}
		else
		{
			ulong value3 = ent.net.ID.Value;
			if (!chainsPerRoot.TryGetValue(value3, out chain))
			{
				chain = Facepunch.Pool.Get<List<int>>();
				chainsPerRoot.Add(ent.net.ID.Value, chain);
			}
		}
		chain.Add(index);
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x0008E074 File Offset: 0x0008C274
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshots>g__FilterPairsForThreads|75_0([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> allPairs, ReadOnlySpan<int> chains, BufferList<int> toSerializeAndSend, BufferList<int> toSend)
	{
		using (TimeWarning.New("FilterPairsForThreads", 0))
		{
			for (int i = 0; i < chains.Length; i++)
			{
				int num = *chains[i];
				int num2 = i + 1;
				int num3 = num2 + num;
				bool flag = false;
				for (int j = num2; j < num3; j++)
				{
					int index = *chains[j];
					ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = *allPairs[index];
					global::BaseEntity item = valueTuple.Item1;
					global::BasePlayer item2 = valueTuple.Item2;
					if (global::BasePlayer.<SendEntitySnapshots>g__NeedsSerialization|75_1(item, item2.net.connection))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					toSerializeAndSend.Add(i);
				}
				else
				{
					toSend.Add(i);
				}
				i += num;
			}
		}
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x0008E140 File Offset: 0x0008C340
	[CompilerGenerated]
	internal static bool <SendEntitySnapshots>g__NeedsSerialization|75_1(global::BaseEntity from, Network.Connection to)
	{
		return !from.HasNetworkCache || !from.CanUseNetworkCache(to);
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x0008E158 File Offset: 0x0008C358
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshots>g__SendSnapshotsMain|75_2([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> allPairs, ReadOnlySpan<int> chains, ReadOnlySpan<int> chainIndices, ReadOnlySpan<NetWrite> netWrites)
	{
		using (TimeWarning.New("SendSnapshotsMain", 0))
		{
			int num = 0;
			ReadOnlySpan<int> readOnlySpan = chainIndices;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				int num2 = *readOnlySpan[i];
				int num3 = *chains[num2];
				int num4 = num2 + 1;
				int num5 = num4 + num3;
				for (int j = num4; j < num5; j++)
				{
					int index = *chains[j];
					ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = *allPairs[index];
					global::BaseEntity item = valueTuple.Item1;
					global::BasePlayer item2 = valueTuple.Item2;
					NetWrite write = *netWrites[num++];
					item.SendAsSnapshot(item2.net.connection, write, true);
				}
			}
		}
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x0008E228 File Offset: 0x0008C428
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshots>g__MergeDepsChains|75_3(ReadOnlySpan<int> chains, ReadOnlySpan<int> chainIndices, int mergeLimit, BufferList<int> newChains, BufferList<int> newChainIndices)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < chainIndices.Length; i++)
		{
			int index = *chainIndices[i];
			int num3 = *chains[index];
			num2 += num3;
			if (num2 > mergeLimit)
			{
				int count = newChains.Count;
				newChains.Add(num2);
				for (int j = num; j <= i; j++)
				{
					int num4 = *chainIndices[j];
					int length = *chains[num4];
					int start = num4 + 1;
					newChains.AddSpan(chains.Slice(start, length));
				}
				newChainIndices.Add(count);
				num = i + 1;
				num2 = 0;
			}
		}
		if (num2 > 0)
		{
			int count2 = newChains.Count;
			newChains.Add(num2);
			for (int k = num; k < chainIndices.Length; k++)
			{
				int num5 = *chainIndices[k];
				int length2 = *chains[num5];
				int start2 = num5 + 1;
				newChains.AddSpan(chains.Slice(start2, length2));
			}
			newChainIndices.Add(count2);
		}
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x0008E32C File Offset: 0x0008C52C
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshots>g__PreallocNetWrites|75_4(ReadOnlySpan<int> chains, ReadOnlySpan<int> chainIndices, BufferList<NetWrite> netWrites)
	{
		Network.Server sv = Network.Net.sv;
		ReadOnlySpan<int> readOnlySpan = chainIndices;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			int index = *readOnlySpan[i];
			int num = *chains[index];
			for (int j = 0; j < num; j++)
			{
				netWrites.Add(sv.StartWrite());
			}
		}
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x0008E388 File Offset: 0x0008C588
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshotsWithChildren>g__FilterPairsForThreads|77_0([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> allPairs, BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> toSerializeAndSend, BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> toSend, [TupleElementNames(new string[]
	{
		"start",
		"count"
	})] BufferList<ValueTuple<int, int>> toSendBatches, int snapshotsPerBatch)
	{
		using (TimeWarning.New("FilterPairsForThreads", 0))
		{
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				int num = 0;
				ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> readOnlySpan = allPairs;
				int i = 0;
				while (i < readOnlySpan.Length)
				{
					ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = *readOnlySpan[i];
					if (global::BasePlayer.<SendEntitySnapshotsWithChildren>g__NeedsSerializationWithChildren|77_1(valueTuple.Item1, valueTuple.Item2, pooledList))
					{
						using (List<global::BaseEntity>.Enumerator enumerator = pooledList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								global::BaseEntity item = enumerator.Current;
								toSerializeAndSend.Add(new ValueTuple<global::BaseEntity, global::BasePlayer>(item, valueTuple.Item2));
							}
							goto IL_E9;
						}
						goto IL_84;
					}
					goto IL_84;
					IL_E9:
					pooledList.Clear();
					i++;
					continue;
					IL_84:
					foreach (global::BaseEntity item2 in pooledList)
					{
						toSend.Add(new ValueTuple<global::BaseEntity, global::BasePlayer>(item2, valueTuple.Item2));
					}
					int num2 = toSend.Count - num;
					if (num2 >= snapshotsPerBatch)
					{
						toSendBatches.Add(new ValueTuple<int, int>(num, num2));
						num = toSend.Count;
						goto IL_E9;
					}
					goto IL_E9;
				}
				if (num != toSend.Count)
				{
					toSendBatches.Add(new ValueTuple<int, int>(num, toSend.Count - num));
				}
			}
		}
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x0008E530 File Offset: 0x0008C730
	[CompilerGenerated]
	internal static bool <SendEntitySnapshotsWithChildren>g__NeedsSerializationWithChildren|77_1(global::BaseEntity from, global::BasePlayer to, List<global::BaseEntity> visited)
	{
		bool flag = global::BasePlayer.<SendEntitySnapshotsWithChildren>g__NeedsSerialization|77_2(from, to.net.connection);
		visited.Add(from);
		foreach (global::BaseEntity baseEntity in from.children)
		{
			if (baseEntity.ShouldNetworkTo(to))
			{
				flag |= global::BasePlayer.<SendEntitySnapshotsWithChildren>g__NeedsSerializationWithChildren|77_1(baseEntity, to, visited);
			}
		}
		return flag;
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x0008E5AC File Offset: 0x0008C7AC
	[CompilerGenerated]
	internal static bool <SendEntitySnapshotsWithChildren>g__NeedsSerialization|77_2(global::BaseEntity from, Network.Connection to)
	{
		return !from.HasNetworkCache || !from.CanUseNetworkCache(to);
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x0008E5C4 File Offset: 0x0008C7C4
	[CompilerGenerated]
	internal unsafe static void <SendEntitySnapshotsWithChildren>g__SendSnapshotsMain|77_3([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> pairs)
	{
		using (TimeWarning.New("SendSnapshotsMain", 0))
		{
			ReadOnlySpan<ValueTuple<global::BaseEntity, global::BasePlayer>> readOnlySpan = pairs;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = *readOnlySpan[i];
				global::BaseEntity item = valueTuple.Item1;
				global::BasePlayer item2 = valueTuple.Item2;
				item.SendAsSnapshot(item2.net.connection, true);
			}
		}
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x0008E63C File Offset: 0x0008C83C
	[CompilerGenerated]
	private void <ServerClearFog>g__ClearFogList|126_0(ref List<uint> fog)
	{
		if (fog == null || fog.Count != 16)
		{
			fog = Facepunch.Pool.Get<PooledList<uint>>();
			for (int i = 0; i < 16; i++)
			{
				fog.Add(0U);
			}
			return;
		}
		for (int j = 0; j < fog.Count; j++)
		{
			if (fog[j] != 0U)
			{
				global::FileStorage.server.Remove(fog[j], global::FileStorage.Type.png, this.net.ID);
				fog[j] = 0U;
			}
		}
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x0008E6B8 File Offset: 0x0008C8B8
	[CompilerGenerated]
	internal static void <OnFogOfWarStale>g__ClearFogList|128_0(List<uint> l)
	{
		l.Clear();
		for (int i = 0; i < 16; i++)
		{
			l.Add(0U);
		}
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x0008E6E0 File Offset: 0x0008C8E0
	[CompilerGenerated]
	private bool <CountWaveTargets>g__CheckPlayer|165_0(global::BasePlayer player, ref global::BasePlayer.<>c__DisplayClass165_0 A_2)
	{
		return !(player == null) && !(player == this) && player.SqrDistance(A_2.position) <= A_2.sqrDistance && Vector3.Dot((player.transform.position - A_2.position).normalized, A_2.forward) >= A_2.minimumDot && !A_2.workingList.Contains(player.net.ID);
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x0008E768 File Offset: 0x0008C968
	[CompilerGenerated]
	private bool <FindUnusedPointOfInterestColour>g__HasColour|210_0(int index)
	{
		using (List<MapNote>.Enumerator enumerator = this.State.pointsOfInterest.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.colourIndex == index)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x0008E7C8 File Offset: 0x0008C9C8
	[CompilerGenerated]
	private ArraySegment<byte> <SaveSecondaryData>g__GetPoolableMugshotData|299_0(global::RelationshipManager.PlayerRelationshipInfo relationshipInfo)
	{
		ArraySegment<byte> arraySegment;
		if (relationshipInfo.mugshotCrc == 0U)
		{
			arraySegment = default(ArraySegment<byte>);
			return arraySegment;
		}
		try
		{
			uint steamIdHash = global::RelationshipManager.GetSteamIdHash(this.userID, relationshipInfo.player);
			byte[] array = global::FileStorage.server.Get(relationshipInfo.mugshotCrc, global::FileStorage.Type.jpg, global::RelationshipManager.ServerInstance.net.ID, steamIdHash);
			if (array == null)
			{
				arraySegment = default(ArraySegment<byte>);
				arraySegment = arraySegment;
			}
			else
			{
				byte[] array2 = BufferStream.Shared.ArrayPool.Rent(array.Length);
				new Span<byte>(array).CopyTo(array2);
				arraySegment = new ArraySegment<byte>(array2, 0, array.Length);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			arraySegment = default(ArraySegment<byte>);
		}
		return arraySegment;
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x0008E884 File Offset: 0x0008CA84
	[CompilerGenerated]
	private void <SendRespawnOptions>g__CollectExternalAndSend|572_0()
	{
		global::BasePlayer.<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d <<SendRespawnOptions>g__CollectExternalAndSend|572_0>d;
		<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
		<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d.<>4__this = this;
		<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d.<>1__state = -1;
		<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d.<>t__builder.Start<global::BasePlayer.<<SendRespawnOptions>g__CollectExternalAndSend|572_0>d>(ref <<SendRespawnOptions>g__CollectExternalAndSend|572_0>d);
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x0008E8BC File Offset: 0x0008CABC
	[CompilerGenerated]
	private void <SendRespawnOptions>g__SendToPlayer|572_1(List<RespawnInformation.SpawnOptions> spawnOptions, bool loading)
	{
		using (RespawnInformation respawnInformation = Facepunch.Pool.Get<RespawnInformation>())
		{
			respawnInformation.spawnOptions = spawnOptions;
			respawnInformation.loading = loading;
			if (global::LegacyShelter.max_shelters == global::LegacyShelter.FpShelterDefault && global::LegacyShelter.SheltersPerPlayer.ContainsKey(this.userID) && global::LegacyShelter.SheltersPerPlayer[this.userID].Count > 0)
			{
				respawnInformation.shelterPositions = Facepunch.Pool.Get<List<Vector3>>();
				foreach (global::LegacyShelter legacyShelter in global::LegacyShelter.SheltersPerPlayer[this.userID])
				{
					respawnInformation.shelterPositions.Add(legacyShelter.transform.position);
				}
			}
			if (this.IsDead())
			{
				respawnInformation.previousLife = this.previousLifeStory;
				if (!ConVar.Server.skipDeathScreenFade)
				{
					respawnInformation.fadeIn = (this.previousLifeStory != null && (ulong)this.previousLifeStory.timeDied > (ulong)((long)(Epoch.Current - 5)));
				}
				else
				{
					respawnInformation.fadeIn = false;
				}
			}
			base.ClientRPC(global::RpcTarget.Player("OnRespawnInformation", this), respawnInformation);
		}
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x0008EA1C File Offset: 0x0008CC1C
	[CompilerGenerated]
	internal static float <CreateCorpse>g__GetFloatBasedOnUserID|605_0(ulong steamid, ulong seed)
	{
		UnityEngine.Random.State state = UnityEngine.Random.state;
		UnityEngine.Random.InitState((int)(seed + steamid));
		float result = UnityEngine.Random.Range(0f, 1f);
		UnityEngine.Random.state = state;
		return result;
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x0008EAAC File Offset: 0x0008CCAC
	[CompilerGenerated]
	internal static void <ServerUpdateOcclusionParallel>g__Run|765_0(global::PlayerCache playerCache, NativeArray<Vector3>.ReadOnly playerPos, float networkTime)
	{
		using (TimeWarning.New("Gather Occlusion Pairs For Checking", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				Vector3 position = playerPos[basePlayer.StableIndex] + global::PlayerEyes.EyeOffset;
				basePlayer.SubGrid = global::ServerOcclusion.GetSubGrid(position);
				basePlayer.Chunk = global::ServerOcclusion.GetGrid(position);
				global::ServerOcclusion.Group occlusionGroup = basePlayer.OcclusionGroup;
				if (occlusionGroup != null && occlusionGroup.Count > 0)
				{
					foreach (global::BaseNetworkable baseNetworkable in occlusionGroup)
					{
						if (!(baseNetworkable == null))
						{
							global::BasePlayer basePlayer2 = baseNetworkable as global::BasePlayer;
							if (basePlayer2 != null && basePlayer != basePlayer2)
							{
								bool flag = true;
								bool skip = ConVar.AntiHack.server_occlusion_disable_sleeper_los;
								if (basePlayer2.IsConnected)
								{
									flag = basePlayer.ShouldNetworkToSkipOcclusion(basePlayer2);
									skip = basePlayer.ShouldSkipServerOcclusion(basePlayer2);
								}
								if (flag)
								{
									basePlayer.OcclusionLineOfSight(basePlayer2, skip, true);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x0008EC28 File Offset: 0x0008CE28
	[CompilerGenerated]
	internal static void <ServerUpdateOcclusionParallel>g__RunParallel|765_1(global::PlayerCache playerCache, NativeArray<Vector3>.ReadOnly playerPos, float networkTime)
	{
		global::BasePlayer.OcclusionFrameCache.Clear();
		global::BasePlayer.OcclusionCanUseFrameCache = true;
		global::BasePlayer.<ServerUpdateOcclusionParallel>g__RecalculateOcclusionPositions|765_2(playerCache, playerPos);
		int num = playerCache.Count * 8;
		BufferList<global::BasePlayer.OcclusionPlayerPair> bufferList = Facepunch.Pool.Get<BufferList<global::BasePlayer.OcclusionPlayerPair>>();
		if (bufferList.Capacity < num)
		{
			bufferList.Resize(num);
		}
		BufferList<global::BasePlayer.OcclusionPlayerPair> bufferList2 = Facepunch.Pool.Get<BufferList<global::BasePlayer.OcclusionPlayerPair>>();
		global::BasePlayer.<ServerUpdateOcclusionParallel>g__GatherPairs|765_3(playerCache, bufferList, bufferList2, networkTime);
		BufferList<global::BasePlayer.OcclusionPlayerPair> bufferList3 = Facepunch.Pool.Get<BufferList<global::BasePlayer.OcclusionPlayerPair>>();
		if (bufferList.Count > 0)
		{
			using (TimeWarning.New("Run Occlusion Checks", 0))
			{
				NativeArray<bool> results = new NativeArray<bool>(bufferList.Count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				global::BasePlayer.OcclusionLineOfSight(bufferList.ContentReadOnlySpan(), results);
				for (int i = 0; i < bufferList.Count; i++)
				{
					global::BasePlayer.OcclusionPlayerPair occlusionPlayerPair = bufferList[i];
					if (results[i])
					{
						if (occlusionPlayerPair.from.IsConnected)
						{
							occlusionPlayerPair.from.unoccludedSubscribers.Add(occlusionPlayerPair.to.net.connection);
						}
						global::BasePlayer.OcclusionFrameCache.Add(new ValueTuple<ulong, ulong>(occlusionPlayerPair.from.net.ID.Value, occlusionPlayerPair.to.net.ID.Value));
						bufferList2.Add(occlusionPlayerPair);
					}
					else
					{
						bufferList3.Add(occlusionPlayerPair);
					}
				}
				results.Dispose();
			}
		}
		if (bufferList2.Count + bufferList3.Count > 0)
		{
			global::BasePlayer.OcclusionSendUpdates(bufferList2.ContentReadOnlySpan(), bufferList3.ContentReadOnlySpan(), networkTime);
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer.OcclusionPlayerPair>(ref bufferList);
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer.OcclusionPlayerPair>(ref bufferList2);
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer.OcclusionPlayerPair>(ref bufferList3);
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x0008EDC0 File Offset: 0x0008CFC0
	[CompilerGenerated]
	internal static void <ServerUpdateOcclusionParallel>g__RecalculateOcclusionPositions|765_2(global::PlayerCache playerCache, NativeArray<Vector3>.ReadOnly playerPos)
	{
		using (TimeWarning.New("Recalculate player grid positions", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				Vector3 position = playerPos[basePlayer.StableIndex] + global::PlayerEyes.EyeOffset;
				basePlayer.SubGrid = global::ServerOcclusion.GetSubGrid(position);
				basePlayer.Chunk = global::ServerOcclusion.GetGrid(position);
				if (basePlayer.unoccludedSubscribers == null)
				{
					basePlayer.unoccludedSubscribers = Facepunch.Pool.Get<List<Network.Connection>>();
				}
				else
				{
					basePlayer.unoccludedSubscribers.Clear();
				}
			}
		}
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x0008EE84 File Offset: 0x0008D084
	[CompilerGenerated]
	internal static void <ServerUpdateOcclusionParallel>g__GatherPairs|765_3(global::PlayerCache playerCache, BufferList<global::BasePlayer.OcclusionPlayerPair> pairsToCheck, BufferList<global::BasePlayer.OcclusionPlayerPair> pairsFound, float networkTime)
	{
		using (TimeWarning.New("Gather Occlusion Pairs For Checking", 0))
		{
			foreach (global::BasePlayer basePlayer in playerCache.ValidPlayers)
			{
				if (basePlayer.IsSpectating())
				{
					if (!(basePlayer.spectatingTarget != null))
					{
						continue;
					}
					global::ServerOcclusion.Group occlusionGroup = basePlayer.spectatingTarget.OcclusionGroup;
					if (occlusionGroup == null)
					{
						continue;
					}
					using (ListHashSet<global::BaseNetworkable>.Enumerator enumerator2 = occlusionGroup.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							global::BaseNetworkable baseNetworkable = enumerator2.Current;
							global::BasePlayer basePlayer2 = baseNetworkable as global::BasePlayer;
							if (!(basePlayer2 == null) && !(basePlayer == basePlayer2))
							{
								if (basePlayer2.IsConnected)
								{
									basePlayer2.unoccludedSubscribers.Add(basePlayer.net.connection);
								}
								global::BasePlayer.OcclusionFrameCache.Add(new ValueTuple<ulong, ulong>(basePlayer2.net.ID.Value, basePlayer.net.ID.Value));
							}
						}
						continue;
					}
				}
				global::ServerOcclusion.Group occlusionGroup2 = basePlayer.OcclusionGroup;
				if (occlusionGroup2 != null && occlusionGroup2.Count > 1)
				{
					foreach (global::BaseNetworkable baseNetworkable2 in occlusionGroup2)
					{
						global::BasePlayer basePlayer3 = baseNetworkable2 as global::BasePlayer;
						if (!(basePlayer3 == null) && !(basePlayer == basePlayer3))
						{
							bool flag = true;
							bool flag2 = ConVar.AntiHack.server_occlusion_disable_sleeper_los;
							if (basePlayer3.IsConnected)
							{
								flag = global::BasePlayer.<ServerUpdateOcclusionParallel>g__CustomShouldNetworkTo|765_4(basePlayer3, basePlayer);
								flag2 = false;
								if (flag)
								{
									flag2 = global::BasePlayer.<ServerUpdateOcclusionParallel>g__CustomShouldSkipServerOcclusion|765_5(basePlayer3, basePlayer);
								}
							}
							if (flag)
							{
								global::BasePlayer.OcclusionLastSeenStatus occlusionLastSeenStatus = basePlayer.OcclusionGetRecentlySeen(basePlayer3, networkTime);
								global::BasePlayer.OcclusionPlayerPair occlusionPlayerPair = new global::BasePlayer.OcclusionPlayerPair
								{
									from = basePlayer3,
									to = basePlayer,
									lastSeenStatus = occlusionLastSeenStatus
								};
								if (occlusionLastSeenStatus == global::BasePlayer.OcclusionLastSeenStatus.Valid)
								{
									if (occlusionPlayerPair.from.IsConnected)
									{
										occlusionPlayerPair.from.unoccludedSubscribers.Add(occlusionPlayerPair.to.net.connection);
									}
									global::BasePlayer.OcclusionFrameCache.Add(new ValueTuple<ulong, ulong>(occlusionPlayerPair.from.net.ID.Value, occlusionPlayerPair.to.net.ID.Value));
								}
								else if (flag2)
								{
									if (occlusionPlayerPair.from.IsConnected)
									{
										occlusionPlayerPair.from.unoccludedSubscribers.Add(occlusionPlayerPair.to.net.connection);
									}
									pairsFound.Add(occlusionPlayerPair);
									global::BasePlayer.OcclusionFrameCache.Add(new ValueTuple<ulong, ulong>(occlusionPlayerPair.from.net.ID.Value, occlusionPlayerPair.to.net.ID.Value));
								}
								else
								{
									pairsToCheck.Add(occlusionPlayerPair);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x0008F1DC File Offset: 0x0008D3DC
	[CompilerGenerated]
	internal static bool <ServerUpdateOcclusionParallel>g__CustomShouldNetworkTo|765_4(global::BasePlayer from, global::BasePlayer to)
	{
		if (from.IsSpectating())
		{
			return false;
		}
		if (from.isInvisible)
		{
			return to.IsSpectating();
		}
		if (from.limitNetworking)
		{
			global::BaseEntity parentEntity = from.GetParentEntity();
			if (parentEntity == null)
			{
				return false;
			}
			if (parentEntity != to)
			{
				return false;
			}
		}
		if (from.ShouldInheritNetworkGroup())
		{
			global::BaseEntity parentEntity2 = from.GetParentEntity();
			if (parentEntity2 != null)
			{
				return parentEntity2.ShouldNetworkTo(to);
			}
		}
		return true;
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x0008F248 File Offset: 0x0008D448
	[CompilerGenerated]
	internal static bool <ServerUpdateOcclusionParallel>g__CustomShouldSkipServerOcclusion|765_5(global::BasePlayer from, global::BasePlayer to)
	{
		return from.SubGrid.Equals(default(global::ServerOcclusion.SubGrid)) || to.SubGrid.Equals(default(global::ServerOcclusion.SubGrid)) || from.SubGrid.GetDistance(to.SubGrid) < global::ServerOcclusion.MinOcclusionDistance || from.ShouldSkipServerOcclusion(to);
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x0008F310 File Offset: 0x0008D510
	[CompilerGenerated]
	internal unsafe static void <FinalizeTickParallel>g__ApplyChanges|923_0(ReadOnlySpan<global::BasePlayer> players, NativeArray<int>.ReadOnly validPlayers, NativeArray<int>.ReadOnly toBroadcast, NativeArray<global::BasePlayer.CachedState>.ReadOnly cachedStates, NativeArray<Vector3>.ReadOnly playerPos)
	{
		using (TimeWarning.New("ApplyChanges", 0))
		{
			foreach (int index in toBroadcast)
			{
				object obj = *players[index];
				obj.NetworkPositionTick();
				Vector3 pos = playerPos[index];
				global::BasePlayer.CachedState cachedState = cachedStates[index];
				Facepunch.Rust.Analytics.Azure.OnPlayerTick(obj, pos, cachedState);
			}
			foreach (int index2 in validPlayers)
			{
				global::BasePlayer basePlayer = *players[index2];
				global::BasePlayer basePlayer2 = basePlayer;
				global::BasePlayer.CachedState cachedState = cachedStates[basePlayer.StableIndex];
				basePlayer2.EACStateUpdate(cachedState);
			}
		}
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x0008F400 File Offset: 0x0008D600
	[CompilerGenerated]
	internal static void <SendNetworkPositions>g__SendPos|932_0(global::BasePlayer player, Vector3 networkPos, Vector3 networkRotEuler, float networkTime, List<Network.Connection> dest)
	{
		player.LogEntry(global::RustLog.EntryType.Network, 3, "SendNetworkPositions");
		player.SendDemoTransientEntity();
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.EntityPosition);
		netWrite.EntityID(player.net.ID);
		netWrite.Vector3(networkPos);
		netWrite.Vector3(networkRotEuler);
		netWrite.Float(networkTime);
		NetworkableId uid = player.parentEntity.uid;
		if (uid.IsValid)
		{
			netWrite.EntityID(uid);
		}
		SendInfo info = new SendInfo(dest)
		{
			method = SendMethod.ReliableUnordered,
			priority = Priority.Immediate
		};
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.EntityPosition, player.net.ID, (player != null) ? player.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(info);
	}

	// Token: 0x04000760 RID: 1888
	[NonSerialized]
	public bool isInAir;

	// Token: 0x04000761 RID: 1889
	[NonSerialized]
	public bool isOnPlayer;

	// Token: 0x04000762 RID: 1890
	[NonSerialized]
	public float violationLevel;

	// Token: 0x04000763 RID: 1891
	[NonSerialized]
	public float lastViolationTime;

	// Token: 0x04000764 RID: 1892
	[NonSerialized]
	public float lastMovementViolationTime;

	// Token: 0x04000765 RID: 1893
	[NonSerialized]
	public float lastAdminCheatTime;

	// Token: 0x04000766 RID: 1894
	[NonSerialized]
	public global::AntiHackType lastViolationType;

	// Token: 0x04000767 RID: 1895
	[NonSerialized]
	public float vehiclePauseTime;

	// Token: 0x04000768 RID: 1896
	[NonSerialized]
	public float forceCastTime;

	// Token: 0x04000769 RID: 1897
	[NonSerialized]
	public float speedhackPauseTime;

	// Token: 0x0400076A RID: 1898
	[NonSerialized]
	public float speedhackExtraSpeedTime;

	// Token: 0x0400076B RID: 1899
	[NonSerialized]
	public float speedhackDistance;

	// Token: 0x0400076C RID: 1900
	[NonSerialized]
	public float speedhackExtraSpeed;

	// Token: 0x0400076D RID: 1901
	[NonSerialized]
	public float flyhackPauseTime;

	// Token: 0x0400076E RID: 1902
	[NonSerialized]
	public float flyhackDistanceVertical;

	// Token: 0x0400076F RID: 1903
	[NonSerialized]
	public float flyhackDistanceHorizontal;

	// Token: 0x04000770 RID: 1904
	[NonSerialized]
	public Vector3 lastGroundedPosition;

	// Token: 0x04000771 RID: 1905
	[NonSerialized]
	public float fallingVelocity;

	// Token: 0x04000772 RID: 1906
	[NonSerialized]
	public float fallingDistance;

	// Token: 0x04000773 RID: 1907
	[NonSerialized]
	public float timeInAir;

	// Token: 0x04000774 RID: 1908
	[NonSerialized]
	public float waterDelay;

	// Token: 0x04000775 RID: 1909
	[NonSerialized]
	public Vector3 initialVelocity;

	// Token: 0x04000776 RID: 1910
	[NonSerialized]
	public float tickDistancePausetime;

	// Token: 0x04000777 RID: 1911
	[NonSerialized]
	public float lastInAirTime;

	// Token: 0x04000778 RID: 1912
	[NonSerialized]
	public TimeAverageValueLookup<uint> rpcHistory = new TimeAverageValueLookup<uint>();

	// Token: 0x04000779 RID: 1913
	[NonSerialized]
	public float unparentTime;

	// Token: 0x0400077A RID: 1914
	public static readonly Translate.Phrase ClanInviteSuccess = new Translate.Phrase("clan.action.invite.success", "Invited {name} to your clan.");

	// Token: 0x0400077B RID: 1915
	public static readonly Translate.Phrase ClanInviteFailure = new Translate.Phrase("clan.action.invite.failure", "Failed to invite {name} to your clan. Please wait a minute and try again.");

	// Token: 0x0400077C RID: 1916
	public static readonly Translate.Phrase ClanInviteFull = new Translate.Phrase("clan.action.invite.full", "Cannot invite {name} to your clan because your clan is full.");

	// Token: 0x0400077D RID: 1917
	[NonSerialized]
	public long clanId;

	// Token: 0x0400077E RID: 1918
	[NonSerialized]
	public IClan serverClan;

	// Token: 0x0400077F RID: 1919
	public global::ViewModel GestureViewModel;

	// Token: 0x04000780 RID: 1920
	public const float drinkRange = 1.5f;

	// Token: 0x04000781 RID: 1921
	public const float drinkMovementSpeed = 0.1f;

	// Token: 0x04000782 RID: 1922
	[NonSerialized]
	private global::BasePlayer.NetworkQueueList[] networkQueue = new global::BasePlayer.NetworkQueueList[]
	{
		new global::BasePlayer.NetworkQueueList(),
		new global::BasePlayer.NetworkQueueList()
	};

	// Token: 0x04000783 RID: 1923
	[NonSerialized]
	private global::BasePlayer.NetworkQueueList SnapshotQueue = new global::BasePlayer.NetworkQueueList();

	// Token: 0x04000784 RID: 1924
	private const int FogImagesCount = 16;

	// Token: 0x04000785 RID: 1925
	private bool hasSentFogOfWar;

	// Token: 0x04000786 RID: 1926
	public const string GestureCancelString = "cancel";

	// Token: 0x04000787 RID: 1927
	public TimeUntil gestureFinishedTime;

	// Token: 0x04000788 RID: 1928
	public TimeSince blockHeldInputTimer;

	// Token: 0x04000789 RID: 1929
	public global::GestureConfig currentGesture;

	// Token: 0x0400078A RID: 1930
	public static Translate.Phrase WinRPSPhrase = new Translate.Phrase("rps_win", "You win the game!");

	// Token: 0x0400078B RID: 1931
	public static Translate.Phrase LoseRPSPhrase = new Translate.Phrase("rps_lose", "You lose the game!");

	// Token: 0x0400078C RID: 1932
	public static Translate.Phrase DrawRPSPhrase = new Translate.Phrase("rps_draw", "The game was a draw!");

	// Token: 0x0400078D RID: 1933
	private HashSet<NetworkableId> recentWaveTargets = new HashSet<NetworkableId>();

	// Token: 0x0400078E RID: 1934
	public const string WAVED_PLAYERS_STAT = "waved_at_players";

	// Token: 0x0400078F RID: 1935
	private NetworkableId rpsTarget;

	// Token: 0x04000790 RID: 1936
	private int selectedRpsOption = -1;

	// Token: 0x04000791 RID: 1937
	public const float RPSWaitTime = 10f;

	// Token: 0x04000792 RID: 1938
	private TimeSince interactiveGestureStartTime;

	// Token: 0x04000793 RID: 1939
	public ulong currentTeam;

	// Token: 0x04000794 RID: 1940
	public static readonly Translate.Phrase MaxTeamSizeToast = new Translate.Phrase("maxteamsizetip", "Your team is full. Remove a member to invite another player.");

	// Token: 0x04000795 RID: 1941
	private bool sentInstrumentTeamAchievement;

	// Token: 0x04000796 RID: 1942
	private bool sentSummerTeamAchievement;

	// Token: 0x04000797 RID: 1943
	private const int TEAMMATE_INSTRUMENT_COUNT_ACHIEVEMENT = 4;

	// Token: 0x04000798 RID: 1944
	private const int TEAMMATE_SUMMER_FLOATING_COUNT_ACHIEVEMENT = 4;

	// Token: 0x04000799 RID: 1945
	private const string TEAMMATE_INSTRUMENT_ACHIEVEMENT = "TEAM_INSTRUMENTS";

	// Token: 0x0400079A RID: 1946
	private const string TEAMMATE_SUMMER_ACHIEVEMENT = "SUMMER_INFLATABLE";

	// Token: 0x0400079B RID: 1947
	public static Translate.Phrase MarkerLimitPhrase = new Translate.Phrase("map.marker.limited", "Cannot place more than {0} markers.");

	// Token: 0x0400079C RID: 1948
	public const int MaxMapNoteLabelLength = 10;

	// Token: 0x0400079D RID: 1949
	public static readonly Translate.Phrase NoSpaceInInventoryPhrase = new Translate.Phrase("no_space_mission_reward", "No space for rewards in inventory, please clear some space");

	// Token: 0x0400079E RID: 1950
	public static readonly Translate.Phrase FailedToCheckRewardsSpace = new Translate.Phrase("failed_check_rewards_space", "Failed to get required rewards space");

	// Token: 0x0400079F RID: 1951
	private bool _missionsDirty;

	// Token: 0x040007A0 RID: 1952
	private Action _actionAssignFollowUpMission;

	// Token: 0x040007A1 RID: 1953
	private Action _actionCheckValidMissionsUpdateComplete;

	// Token: 0x040007A2 RID: 1954
	[NonSerialized]
	public BufferList<global::BaseMission.MissionInstance> acceptedMissions = new BufferList<global::BaseMission.MissionInstance>();

	// Token: 0x040007A3 RID: 1955
	private int _activeMissionIndex = -1;

	// Token: 0x040007A4 RID: 1956
	private float timeSinceServerMissionThink;

	// Token: 0x040007A5 RID: 1957
	private global::BaseMission followupMission;

	// Token: 0x040007A6 RID: 1958
	private global::IMissionProvider followupMissionProvider;

	// Token: 0x040007A7 RID: 1959
	private static ListHashSet<global::BasePlayer> playersRequestingValidStatesUpdate = new ListHashSet<global::BasePlayer>();

	// Token: 0x040007A8 RID: 1960
	private static float lastServerValidMissionsUpdate;

	// Token: 0x040007A9 RID: 1961
	[NonSerialized]
	public ModelState modelState = new ModelState();

	// Token: 0x040007AB RID: 1963
	[NonSerialized]
	private bool wantsSendModelState;

	// Token: 0x040007AC RID: 1964
	[NonSerialized]
	public float nextModelStateUpdate;

	// Token: 0x040007AD RID: 1965
	[NonSerialized]
	public global::EntityRef mounted;

	// Token: 0x040007AE RID: 1966
	public float nextSeatSwapTime;

	// Token: 0x040007AF RID: 1967
	public global::BaseEntity PetEntity;

	// Token: 0x040007B0 RID: 1968
	[NonSerialized]
	public global::IPet Pet;

	// Token: 0x040007B1 RID: 1969
	private float lastPetCommandIssuedTime;

	// Token: 0x040007B2 RID: 1970
	private static readonly Translate.Phrase HostileTitle = new Translate.Phrase("ping_hostile", "Hostile");

	// Token: 0x040007B3 RID: 1971
	private static readonly Translate.Phrase HostileDesc = new Translate.Phrase("ping_hostile_desc", "Danger in area");

	// Token: 0x040007B4 RID: 1972
	private static readonly global::BasePlayer.PingStyle HostileMarker = new global::BasePlayer.PingStyle(4, 3, global::BasePlayer.HostileTitle, global::BasePlayer.HostileDesc, global::BasePlayer.PingType.Hostile);

	// Token: 0x040007B5 RID: 1973
	private static readonly Translate.Phrase GoToTitle = new Translate.Phrase("ping_goto", "Go To");

	// Token: 0x040007B6 RID: 1974
	private static readonly Translate.Phrase GoToDesc = new Translate.Phrase("ping_goto_desc", "Look at this");

	// Token: 0x040007B7 RID: 1975
	private static readonly global::BasePlayer.PingStyle GoToMarker = new global::BasePlayer.PingStyle(0, 2, global::BasePlayer.GoToTitle, global::BasePlayer.GoToDesc, global::BasePlayer.PingType.GoTo);

	// Token: 0x040007B8 RID: 1976
	private static readonly Translate.Phrase DollarTitle = new Translate.Phrase("ping_dollar", "Value");

	// Token: 0x040007B9 RID: 1977
	private static readonly Translate.Phrase DollarDesc = new Translate.Phrase("ping_dollar_desc", "Something valuable is here");

	// Token: 0x040007BA RID: 1978
	private static readonly global::BasePlayer.PingStyle DollarMarker = new global::BasePlayer.PingStyle(1, 1, global::BasePlayer.DollarTitle, global::BasePlayer.DollarDesc, global::BasePlayer.PingType.Dollar);

	// Token: 0x040007BB RID: 1979
	private static readonly Translate.Phrase LootTitle = new Translate.Phrase("ping_loot", "Loot");

	// Token: 0x040007BC RID: 1980
	private static readonly Translate.Phrase LootDesc = new Translate.Phrase("ping_loot_desc", "Loot is here");

	// Token: 0x040007BD RID: 1981
	private static readonly global::BasePlayer.PingStyle LootMarker = new global::BasePlayer.PingStyle(11, 0, global::BasePlayer.LootTitle, global::BasePlayer.LootDesc, global::BasePlayer.PingType.Loot);

	// Token: 0x040007BE RID: 1982
	private static readonly Translate.Phrase NodeTitle = new Translate.Phrase("ping_node", "Node");

	// Token: 0x040007BF RID: 1983
	private static readonly Translate.Phrase NodeDesc = new Translate.Phrase("ping_node_desc", "An ore node is here");

	// Token: 0x040007C0 RID: 1984
	private static readonly global::BasePlayer.PingStyle NodeMarker = new global::BasePlayer.PingStyle(10, 4, global::BasePlayer.NodeTitle, global::BasePlayer.NodeDesc, global::BasePlayer.PingType.Node);

	// Token: 0x040007C1 RID: 1985
	private static readonly Translate.Phrase GunTitle = new Translate.Phrase("ping_gun", "Weapon");

	// Token: 0x040007C2 RID: 1986
	private static readonly Translate.Phrase GunDesc = new Translate.Phrase("ping_weapon_desc", "A dropped weapon is here");

	// Token: 0x040007C3 RID: 1987
	private static readonly global::BasePlayer.PingStyle GunMarker = new global::BasePlayer.PingStyle(9, 5, global::BasePlayer.GunTitle, global::BasePlayer.GunDesc, global::BasePlayer.PingType.Gun);

	// Token: 0x040007C4 RID: 1988
	private static readonly global::BasePlayer.PingStyle BuildMarker = new global::BasePlayer.PingStyle(12, 5, new Translate.Phrase("", ""), new Translate.Phrase("", ""), global::BasePlayer.PingType.Build);

	// Token: 0x040007C5 RID: 1989
	private TimeSince lastTick;

	// Token: 0x040007C6 RID: 1990
	[TupleElementNames(new string[]
	{
		"item",
		"pingType"
	})]
	private List<ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>> tutorialDesiredResource = new List<ValueTuple<global::ItemDefinition, global::BasePlayer.PingType>>();

	// Token: 0x040007C7 RID: 1991
	[TupleElementNames(new string[]
	{
		"id",
		"pingType"
	})]
	private List<ValueTuple<NetworkableId, global::BasePlayer.PingType>> pingedEntities = new List<ValueTuple<NetworkableId, global::BasePlayer.PingType>>();

	// Token: 0x040007C8 RID: 1992
	private TimeSince lastResourcePingUpdate;

	// Token: 0x040007C9 RID: 1993
	private bool _playerStateDirty;

	// Token: 0x040007CA RID: 1994
	private string _wipeId;

	// Token: 0x040007CB RID: 1995
	private float cachedVehicleBuildingPrivilegeTime;

	// Token: 0x040007CC RID: 1996
	private global::BaseEntity cachedVehicleBuildingPrivilege;

	// Token: 0x040007CD RID: 1997
	private bool cachedVehicleBuildingPrivilegeBlocked;

	// Token: 0x040007CE RID: 1998
	private float cachedEntityBuildingPrivilegeTime;

	// Token: 0x040007CF RID: 1999
	private global::BaseEntity cachedEntityBuildingPrivilege;

	// Token: 0x040007D0 RID: 2000
	private bool cachedEntityBuildingPrivilegeBlocked;

	// Token: 0x040007D1 RID: 2001
	[NonSerialized]
	public Dictionary<int, global::BasePlayer.FiredProjectile> firedProjectiles = new Dictionary<int, global::BasePlayer.FiredProjectile>();

	// Token: 0x040007D2 RID: 2002
	private const float radiationDamageTime = 1f;

	// Token: 0x040007D3 RID: 2003
	private const float radiationDamageThreshold = 2500f;

	// Token: 0x040007D4 RID: 2004
	private const float radiationRatioAdjustment = 0.05f;

	// Token: 0x040007D5 RID: 2005
	private const float containerCheckRadTime = 2500f;

	// Token: 0x040007D6 RID: 2006
	private const float containerRadRatioAdjustment = 0.05f;

	// Token: 0x040007D7 RID: 2007
	private Action inflictInventoryRadsAction;

	// Token: 0x040007D8 RID: 2008
	private float inventoryRads;

	// Token: 0x040007D9 RID: 2009
	private bool hasOpenedLoot;

	// Token: 0x040007DA RID: 2010
	private List<global::ItemContainer> radiationCheckContainers = new List<global::ItemContainer>();

	// Token: 0x040007DB RID: 2011
	private float containerRads;

	// Token: 0x040007DC RID: 2012
	private Action inflictRadsAction;

	// Token: 0x040007DD RID: 2013
	private Action checkRadsAction;

	// Token: 0x040007DE RID: 2014
	private const string RagdollPath = "assets/prefabs/player/player_temp_ragdoll.prefab";

	// Token: 0x040007DF RID: 2015
	[NonSerialized]
	public global::PlayerStatistics stats;

	// Token: 0x040007E0 RID: 2016
	[NonSerialized]
	public global::GameObjectRef DeathIconOverride;

	// Token: 0x040007E1 RID: 2017
	[NonSerialized]
	public ItemId svActiveItemID;

	// Token: 0x040007E2 RID: 2018
	[NonSerialized]
	public float NextChatTime;

	// Token: 0x040007E3 RID: 2019
	[NonSerialized]
	public float nextSuicideTime;

	// Token: 0x040007E4 RID: 2020
	[NonSerialized]
	public float nextRespawnTime;

	// Token: 0x040007E5 RID: 2021
	[NonSerialized]
	public string respawnId;

	// Token: 0x040007E6 RID: 2022
	[NonSerialized]
	public float nextMuteCheckTime;

	// Token: 0x040007E7 RID: 2023
	[NonSerialized]
	public int server_paintballColor;

	// Token: 0x040007E8 RID: 2024
	[NonSerialized]
	public bool isInvisible;

	// Token: 0x040007E9 RID: 2025
	public static ListHashSet<global::BasePlayer> invisPlayers = new ListHashSet<global::BasePlayer>();

	// Token: 0x040007EA RID: 2026
	private RealTimeUntil timeUntilLoadingExpires;

	// Token: 0x040007ED RID: 2029
	public Dictionary<ulong, float> lastPlayerVisibility = new Dictionary<ulong, float>();

	// Token: 0x040007F8 RID: 2040
	public Vector3 viewAngles;

	// Token: 0x040007F9 RID: 2041
	private static ulong botIdCounter = 1UL;

	// Token: 0x040007FA RID: 2042
	private static List<ulong> freeBotIds = new List<ulong>();

	// Token: 0x040007FB RID: 2043
	public float lastSubscriptionTick;

	// Token: 0x040007FC RID: 2044
	public double lastPlayerTick;

	// Token: 0x040007FD RID: 2045
	public float sleepStartTime = -1f;

	// Token: 0x040007FE RID: 2046
	public float fallTickRate = 0.1f;

	// Token: 0x040007FF RID: 2047
	public float lastFallTime;

	// Token: 0x04000800 RID: 2048
	public float fallVelocity;

	// Token: 0x04000801 RID: 2049
	private global::BasePlayer.DeathBlow cachedNonSuicideHit;

	// Token: 0x04000802 RID: 2050
	private float timeSinceLastStung;

	// Token: 0x04000803 RID: 2051
	private float timeSinceLastStungRPC;

	// Token: 0x04000804 RID: 2052
	public static ListHashSet<global::BasePlayer> activePlayerList = new ListHashSet<global::BasePlayer>();

	// Token: 0x04000805 RID: 2053
	public static ListHashSet<global::BasePlayer> sleepingPlayerList = new ListHashSet<global::BasePlayer>();

	// Token: 0x04000806 RID: 2054
	public static Dictionary<ulong, global::BasePlayer> activePlayerLookup = new Dictionary<ulong, global::BasePlayer>();

	// Token: 0x04000807 RID: 2055
	public static Dictionary<ulong, global::BasePlayer> sleepingPlayerLookup = new Dictionary<ulong, global::BasePlayer>();

	// Token: 0x04000808 RID: 2056
	public static ListHashSet<global::BasePlayer> bots = new ListHashSet<global::BasePlayer>();

	// Token: 0x04000809 RID: 2057
	public float cachedCraftLevel;

	// Token: 0x0400080A RID: 2058
	public float nextCheckTime;

	// Token: 0x0400080B RID: 2059
	private global::Workbench _cachedWorkbench;

	// Token: 0x0400080C RID: 2060
	public PersistantPlayer cachedPersistantPlayer;

	// Token: 0x0400080D RID: 2061
	private static OceanPaths cachedOceanPaths = null;

	// Token: 0x0400080E RID: 2062
	private static readonly Translate.Phrase TakingRestraintItemError = new Translate.Phrase("error.takingrestraintitem", "Cannot take the item keeping the player restrained!");

	// Token: 0x0400080F RID: 2063
	[ServerVar]
	public static float botColliderFrameBudgetMs = 0.05f;

	// Token: 0x04000810 RID: 2064
	public static global::BasePlayer.BotColliderWorkQueue botColliderWorkQueue = new global::BasePlayer.BotColliderWorkQueue();

	// Token: 0x04000811 RID: 2065
	[ServerVar]
	public static float relationshipUpdateQueueFrameBudgetMs = 0.05f;

	// Token: 0x04000812 RID: 2066
	[ServerVar(Saved = true)]
	public static bool allowRelationshipServerOcclusion = true;

	// Token: 0x04000813 RID: 2067
	public static global::BasePlayer.RelationshipUpdateQueue relationshipUpdateQueue = new global::BasePlayer.RelationshipUpdateQueue();

	// Token: 0x04000814 RID: 2068
	private TimeSince lastAcquaintanceUpdate;

	// Token: 0x04000815 RID: 2069
	private const int WILDERNESS = 1;

	// Token: 0x04000816 RID: 2070
	private const int MONUMENT = 2;

	// Token: 0x04000817 RID: 2071
	private const int BASE = 4;

	// Token: 0x04000818 RID: 2072
	private const int FLYING = 8;

	// Token: 0x04000819 RID: 2073
	private const int BOATING = 16;

	// Token: 0x0400081A RID: 2074
	private const int SWIMMING = 32;

	// Token: 0x0400081B RID: 2075
	private const int DRIVING = 64;

	// Token: 0x0400081C RID: 2076
	[ServerVar]
	[Help("How many milliseconds to budget for processing life story updates per frame")]
	public static float lifeStoryFramebudgetms = 0.25f;

	// Token: 0x0400081D RID: 2077
	[NonSerialized]
	public PlayerLifeStory lifeStory;

	// Token: 0x0400081E RID: 2078
	[NonSerialized]
	public PlayerLifeStory previousLifeStory;

	// Token: 0x0400081F RID: 2079
	public const float TimeCategoryUpdateFrequency = 7f;

	// Token: 0x04000820 RID: 2080
	public float nextTimeCategoryUpdate;

	// Token: 0x04000822 RID: 2082
	private bool hasSentPresenceState;

	// Token: 0x04000823 RID: 2083
	private bool LifeStoryInWilderness;

	// Token: 0x04000824 RID: 2084
	private bool LifeStoryInMonument;

	// Token: 0x04000825 RID: 2085
	private bool LifeStoryInBase;

	// Token: 0x04000826 RID: 2086
	private bool LifeStoryFlying;

	// Token: 0x04000827 RID: 2087
	private bool LifeStoryBoating;

	// Token: 0x04000828 RID: 2088
	private bool LifeStorySwimming;

	// Token: 0x04000829 RID: 2089
	private bool LifeStoryDriving;

	// Token: 0x0400082A RID: 2090
	private bool waitingForLifeStoryUpdate;

	// Token: 0x0400082B RID: 2091
	public static global::BasePlayer.LifeStoryWorkQueue lifeStoryQueue = new global::BasePlayer.LifeStoryWorkQueue();

	// Token: 0x0400082C RID: 2092
	[CanBeNull]
	private PlayerLifeStory.DeathInfo cachedOverrideDeathInfo;

	// Token: 0x0400082D RID: 2093
	[TupleElementNames(new string[]
	{
		"fromId",
		"toId"
	})]
	private static HashSet<ValueTuple<ulong, ulong>> OcclusionFrameCache = new HashSet<ValueTuple<ulong, ulong>>();

	// Token: 0x0400082E RID: 2094
	private static bool OcclusionCanUseFrameCache = false;

	// Token: 0x0400082F RID: 2095
	public List<Network.Connection> unoccludedSubscribers;

	// Token: 0x04000830 RID: 2096
	private bool IsSpectatingTeamInfo;

	// Token: 0x04000831 RID: 2097
	private TimeSince lastSpectateTeamInfoUpdate;

	// Token: 0x04000832 RID: 2098
	public int SpectateOffset = 1000000;

	// Token: 0x04000833 RID: 2099
	public string spectateFilter = "";

	// Token: 0x04000835 RID: 2101
	private global::BasePlayer spectatingTarget;

	// Token: 0x04000836 RID: 2102
	private TimeSince timeSinceLastWaterSplash;

	// Token: 0x04000837 RID: 2103
	private List<global::BasePlayer.NearbyStash> nearbyStashes = new List<global::BasePlayer.NearbyStash>();

	// Token: 0x04000838 RID: 2104
	public float lastUpdateTime = float.NegativeInfinity;

	// Token: 0x04000839 RID: 2105
	public float cachedThreatLevel;

	// Token: 0x0400083A RID: 2106
	private float hostilePauseTime = float.NegativeInfinity;

	// Token: 0x0400083B RID: 2107
	[NonSerialized]
	public float weaponDrawnDuration;

	// Token: 0x0400083D RID: 2109
	[NonSerialized]
	public float lastTickTime;

	// Token: 0x0400083E RID: 2110
	[NonSerialized]
	public float lastStallTime;

	// Token: 0x0400083F RID: 2111
	[NonSerialized]
	private float stallProtectionTime;

	// Token: 0x04000840 RID: 2112
	[NonSerialized]
	public float lastInputTime;

	// Token: 0x04000841 RID: 2113
	[NonSerialized]
	private float tutorialKickTime;

	// Token: 0x04000842 RID: 2114
	[NonSerialized]
	public ItemId? restraintItemId;

	// Token: 0x04000844 RID: 2116
	public PlayerTick lastReceivedTick = new PlayerTick();

	// Token: 0x04000845 RID: 2117
	private List<global::IReceivePlayerTickListener> receiveTickListeners = new List<global::IReceivePlayerTickListener>();

	// Token: 0x04000846 RID: 2118
	private float tickDeltaTime;

	// Token: 0x04000847 RID: 2119
	private bool tickNeedsFinalizing;

	// Token: 0x0400084A RID: 2122
	private readonly TimeAverageValue ticksPerSecond = new TimeAverageValue();

	// Token: 0x0400084B RID: 2123
	private readonly TimeAverageValue rawTicksPerSecond = new TimeAverageValue();

	// Token: 0x0400084C RID: 2124
	private readonly global::TickInterpolator tickInterpolator = new global::TickInterpolator();

	// Token: 0x0400084D RID: 2125
	public Deque<Vector3> eyeHistory = new Deque<Vector3>(16);

	// Token: 0x0400084E RID: 2126
	public global::TickHistory tickHistory = new global::TickHistory(16);

	// Token: 0x04000850 RID: 2128
	private static NativeArray<Vector3> PlayerLocalPos;

	// Token: 0x04000851 RID: 2129
	private static NativeArray<Vector3> PlayerPos;

	// Token: 0x04000852 RID: 2130
	private static NativeArray<Quaternion> PlayerLocalRots;

	// Token: 0x04000853 RID: 2131
	private static NativeArray<Quaternion> PlayerRots;

	// Token: 0x04000854 RID: 2132
	private static NativeArray<global::WaterLevel.WaterInfo> WaterInfos;

	// Token: 0x04000855 RID: 2133
	private static NativeArray<float> WaterFactors;

	// Token: 0x04000856 RID: 2134
	private static NativeArray<global::BasePlayer.CachedState> CachedStates;

	// Token: 0x04000857 RID: 2135
	private static global::TickInterpolatorCache TickCache;

	// Token: 0x04000858 RID: 2136
	private static TransformAccessArray PlayerTransformsAccess;

	// Token: 0x0400085A RID: 2138
	private float startTutorialCooldown;

	// Token: 0x0400085B RID: 2139
	public float nextUnderwearValidationTime;

	// Token: 0x0400085C RID: 2140
	public uint lastValidUnderwearSkin;

	// Token: 0x0400085D RID: 2141
	private global::BasePlayer.InjureState playerInjureState;

	// Token: 0x0400085E RID: 2142
	public float woundedDuration;

	// Token: 0x0400085F RID: 2143
	public float lastWoundedStartTime = float.NegativeInfinity;

	// Token: 0x04000860 RID: 2144
	public float healingWhileCrawling;

	// Token: 0x04000861 RID: 2145
	public bool woundedByFallDamage;

	// Token: 0x04000862 RID: 2146
	private const float INCAPACITATED_HEALTH_MIN = 2f;

	// Token: 0x04000863 RID: 2147
	private const float INCAPACITATED_HEALTH_MAX = 6f;

	// Token: 0x04000864 RID: 2148
	public const int MaxBotIdRange = 10000000;

	// Token: 0x04000865 RID: 2149
	[Header("BasePlayer")]
	public global::GameObjectRef fallDamageEffect;

	// Token: 0x04000866 RID: 2150
	public global::GameObjectRef drownEffect;

	// Token: 0x04000867 RID: 2151
	[global::InspectorFlags]
	public global::BasePlayer.PlayerFlags playerFlags;

	// Token: 0x04000868 RID: 2152
	private global::HiddenValue<global::PlayerEyes> eyesValue = Facepunch.Pool.Get<global::HiddenValue<global::PlayerEyes>>();

	// Token: 0x04000869 RID: 2153
	private global::HiddenValue<global::PlayerInventory> inventoryValue = Facepunch.Pool.Get<global::HiddenValue<global::PlayerInventory>>();

	// Token: 0x0400086A RID: 2154
	[NonSerialized]
	public global::PlayerBlueprints blueprints;

	// Token: 0x0400086B RID: 2155
	[NonSerialized]
	public global::PlayerMetabolism metabolism;

	// Token: 0x0400086C RID: 2156
	[NonSerialized]
	public global::PlayerModifiers modifiers;

	// Token: 0x0400086D RID: 2157
	private global::HiddenValue<CapsuleCollider> colliderValue = Facepunch.Pool.Get<global::HiddenValue<CapsuleCollider>>();

	// Token: 0x0400086E RID: 2158
	public global::PlayerBelt Belt;

	// Token: 0x0400086F RID: 2159
	public Rigidbody playerRigidbody;

	// Token: 0x04000870 RID: 2160
	[NonSerialized]
	public global::EncryptedValue<ulong> userID = 0UL;

	// Token: 0x04000871 RID: 2161
	[NonSerialized]
	public string UserIDString;

	// Token: 0x04000872 RID: 2162
	[NonSerialized]
	public int gamemodeteam = -1;

	// Token: 0x04000873 RID: 2163
	[NonSerialized]
	public int reputation;

	// Token: 0x04000874 RID: 2164
	protected string _displayName;

	// Token: 0x04000875 RID: 2165
	public string _lastSetName;

	// Token: 0x04000876 RID: 2166
	public const float crouchSpeed = 1.7f;

	// Token: 0x04000877 RID: 2167
	public const float walkSpeed = 2.8f;

	// Token: 0x04000878 RID: 2168
	public const float runSpeed = 5.5f;

	// Token: 0x04000879 RID: 2169
	public const float crawlSpeed = 0.72f;

	// Token: 0x0400087A RID: 2170
	public global::BasePlayer.CapsuleColliderInfo playerColliderStanding;

	// Token: 0x0400087B RID: 2171
	public global::BasePlayer.CapsuleColliderInfo playerColliderDucked;

	// Token: 0x0400087C RID: 2172
	public global::BasePlayer.CapsuleColliderInfo playerColliderCrawling;

	// Token: 0x0400087D RID: 2173
	public global::BasePlayer.CapsuleColliderInfo playerColliderLyingDown;

	// Token: 0x0400087E RID: 2174
	public global::ProtectionProperties cachedProtection;

	// Token: 0x0400087F RID: 2175
	private static readonly global::PlayerCache PlayerCache = new global::PlayerCache(128);

	// Token: 0x04000880 RID: 2176
	public const float DuckedHeight = 1.1f;

	// Token: 0x04000881 RID: 2177
	public const float Height = 1.8f;

	// Token: 0x04000882 RID: 2178
	public const float Radius = 0.5f;

	// Token: 0x04000883 RID: 2179
	public const float JumpHeight = 1.5f;

	// Token: 0x04000884 RID: 2180
	public float nextColliderRefreshTime = -1f;

	// Token: 0x04000885 RID: 2181
	public float weaponMoveSpeedScale = 1f;

	// Token: 0x04000886 RID: 2182
	public bool clothingBlocksAiming;

	// Token: 0x04000887 RID: 2183
	public float clothingMoveSpeedReduction;

	// Token: 0x04000888 RID: 2184
	public float clothingWaterSpeedBonus;

	// Token: 0x04000889 RID: 2185
	public float clothingAccuracyBonus;

	// Token: 0x0400088A RID: 2186
	public bool equippingBlocked;

	// Token: 0x0400088B RID: 2187
	public float eggVision;

	// Token: 0x0400088C RID: 2188
	public global::PhoneController activeTelephone;

	// Token: 0x0400088D RID: 2189
	public global::BaseEntity designingAIEntity;

	// Token: 0x0400088E RID: 2190
	[NonSerialized]
	public IPlayer IPlayer;

	// Token: 0x02000105 RID: 261
	public enum CameraMode
	{
		// Token: 0x04000890 RID: 2192
		FirstPerson,
		// Token: 0x04000891 RID: 2193
		ThirdPerson,
		// Token: 0x04000892 RID: 2194
		Eyes,
		// Token: 0x04000893 RID: 2195
		FirstPersonWithArms,
		// Token: 0x04000894 RID: 2196
		DeathCamClassic,
		// Token: 0x04000895 RID: 2197
		Last = 3
	}

	// Token: 0x02000106 RID: 262
	public enum NetworkQueue
	{
		// Token: 0x04000897 RID: 2199
		Update,
		// Token: 0x04000898 RID: 2200
		UpdateDistance,
		// Token: 0x04000899 RID: 2201
		Count
	}

	// Token: 0x02000107 RID: 263
	private class NetworkQueueList
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x0008F4D8 File Offset: 0x0008D6D8
		public bool Contains(global::BaseNetworkable ent)
		{
			return this.queueInternal.Contains(ent);
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0008F4E8 File Offset: 0x0008D6E8
		public void Add(global::BaseNetworkable ent)
		{
			if (!this.Contains(ent))
			{
				this.queueInternal.Add(ent);
			}
			this.MaxLength = Mathf.Max(this.MaxLength, this.queueInternal.Count);
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0008F51C File Offset: 0x0008D71C
		public void Add(global::BaseNetworkable[] ent)
		{
			foreach (global::BaseNetworkable ent2 in ent)
			{
				this.Add(ent2);
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x0008F544 File Offset: 0x0008D744
		public int Length
		{
			get
			{
				return this.queueInternal.Count;
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0008F554 File Offset: 0x0008D754
		public void Clear(Group group)
		{
			using (TimeWarning.New("NetworkQueueList.Clear", 0))
			{
				if (group != null)
				{
					if (!group.isGlobal)
					{
						List<global::BaseNetworkable> list = Facepunch.Pool.Get<List<global::BaseNetworkable>>();
						foreach (global::BaseNetworkable baseNetworkable in this.queueInternal)
						{
							if (!(baseNetworkable == null))
							{
								Networkable net = baseNetworkable.net;
								if (((net != null) ? net.group : null) != null && baseNetworkable.net.group != group)
								{
									continue;
								}
							}
							list.Add(baseNetworkable);
						}
						foreach (global::BaseNetworkable item in list)
						{
							this.queueInternal.Remove(item);
						}
						Facepunch.Pool.FreeUnmanaged<global::BaseNetworkable>(ref list);
					}
				}
				else
				{
					this.queueInternal.RemoveWhere(delegate(global::BaseNetworkable x)
					{
						if (!(x == null))
						{
							Networkable net2 = x.net;
							if (((net2 != null) ? net2.group : null) != null)
							{
								return !x.net.group.isGlobal;
							}
						}
						return true;
					});
				}
			}
		}

		// Token: 0x0400089A RID: 2202
		public HashSet<global::BaseNetworkable> queueInternal = new HashSet<global::BaseNetworkable>();

		// Token: 0x0400089B RID: 2203
		public int MaxLength;
	}

	// Token: 0x02000109 RID: 265
	private class SendEntitySnapshots_AsyncState : Facepunch.Pool.IPooled
	{
		// Token: 0x060017C3 RID: 6083 RVA: 0x0008F6E8 File Offset: 0x0008D8E8
		void Facepunch.Pool.IPooled.EnterPool()
		{
			Debug.Assert(this.ChainCounter == 0 || this.ChainCounter == this.ChainIndices.Count, "Releasing before all work started!");
			Facepunch.Pool.FreeUnmanaged<int>(ref this.Chains);
			Facepunch.Pool.FreeUnmanaged<int>(ref this.ChainIndices);
			Facepunch.Pool.FreeUnmanaged<NetWrite>(ref this.NetWrites);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0008F740 File Offset: 0x0008D940
		void Facepunch.Pool.IPooled.LeavePool()
		{
			this.NetWrites = Facepunch.Pool.Get<BufferList<NetWrite>>();
			this.Chains = Facepunch.Pool.Get<BufferList<int>>();
			this.ChainIndices = Facepunch.Pool.Get<BufferList<int>>();
			this.ChainCounter = 0;
		}

		// Token: 0x0400089E RID: 2206
		[TupleElementNames(new string[]
		{
			"from",
			"to"
		})]
		public BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> Pairs;

		// Token: 0x0400089F RID: 2207
		public BufferList<NetWrite> NetWrites;

		// Token: 0x040008A0 RID: 2208
		public BufferList<int> Chains;

		// Token: 0x040008A1 RID: 2209
		public BufferList<int> ChainIndices;

		// Token: 0x040008A2 RID: 2210
		public int ChainCounter;

		// Token: 0x040008A3 RID: 2211
		public static Action<object> ProcessBatch = delegate(object asyncState)
		{
			using (TimeWarning.New("SendEntitySnapshots - Process Batch", 0))
			{
				global::BasePlayer.SendEntitySnapshots_AsyncState sendEntitySnapshots_AsyncState = (global::BasePlayer.SendEntitySnapshots_AsyncState)asyncState;
				int num = Interlocked.Increment(ref sendEntitySnapshots_AsyncState.ChainCounter) - 1;
				Debug.Assert(num < sendEntitySnapshots_AsyncState.ChainIndices.Count, "Too many tasks spawned!");
				int num2 = sendEntitySnapshots_AsyncState.ChainIndices[num];
				Debug.Assert(num2 < sendEntitySnapshots_AsyncState.Chains.Count, "Went out of bounds of snapshot chain!");
				int num3 = sendEntitySnapshots_AsyncState.Chains[num2];
				num2++;
				int num4 = num2 + num3;
				int num5 = num2 - 1 - num;
				for (int i = num2; i < num4; i++)
				{
					int index = sendEntitySnapshots_AsyncState.Chains[i];
					ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = sendEntitySnapshots_AsyncState.Pairs[index];
					global::BaseEntity item = valueTuple.Item1;
					global::BasePlayer item2 = valueTuple.Item2;
					NetWrite write = sendEntitySnapshots_AsyncState.NetWrites[num5++];
					item.SendAsSnapshot(item2.net.connection, write, false);
				}
			}
		};

		// Token: 0x040008A4 RID: 2212
		public static Action<Task, object> Free = delegate(Task _, object asyncState)
		{
			global::BasePlayer.SendEntitySnapshots_AsyncState sendEntitySnapshots_AsyncState = (global::BasePlayer.SendEntitySnapshots_AsyncState)asyncState;
			Facepunch.Pool.Free<global::BasePlayer.SendEntitySnapshots_AsyncState>(ref sendEntitySnapshots_AsyncState);
		};
	}

	// Token: 0x0200010B RID: 267
	private class SendEntitySnapshotsWithChildren_AsyncState : Facepunch.Pool.IPooled
	{
		// Token: 0x060017CB RID: 6091 RVA: 0x0008F8DC File Offset: 0x0008DADC
		void Facepunch.Pool.IPooled.EnterPool()
		{
			Debug.Assert(this.BatchCounter == this.Batches.Count, "Releasing before all work started!");
			Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref this.Pairs);
			Facepunch.Pool.FreeUnmanaged<ValueTuple<int, int>>(ref this.Batches);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0008F914 File Offset: 0x0008DB14
		void Facepunch.Pool.IPooled.LeavePool()
		{
			this.Pairs = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
			this.Batches = Facepunch.Pool.Get<BufferList<ValueTuple<int, int>>>();
			this.BatchCounter = 0;
		}

		// Token: 0x040008A6 RID: 2214
		[TupleElementNames(new string[]
		{
			"from",
			"to"
		})]
		public BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> Pairs;

		// Token: 0x040008A7 RID: 2215
		[TupleElementNames(new string[]
		{
			"start",
			"count"
		})]
		public BufferList<ValueTuple<int, int>> Batches;

		// Token: 0x040008A8 RID: 2216
		public int BatchCounter;

		// Token: 0x040008A9 RID: 2217
		public static Action<object> ProcessBatch = delegate(object asyncState)
		{
			using (TimeWarning.New("SendEntitySnapshotsWithChildren - Process Batch", 0))
			{
				global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState sendEntitySnapshotsWithChildren_AsyncState = (global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState)asyncState;
				int num = Interlocked.Increment(ref sendEntitySnapshotsWithChildren_AsyncState.BatchCounter) - 1;
				Debug.Assert(num < sendEntitySnapshotsWithChildren_AsyncState.Batches.Count, "Too many tasks spawned!");
				ValueTuple<int, int> valueTuple = sendEntitySnapshotsWithChildren_AsyncState.Batches[num];
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				for (int i = item; i < item + item2; i++)
				{
					ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple2 = sendEntitySnapshotsWithChildren_AsyncState.Pairs[i];
					global::BaseEntity item3 = valueTuple2.Item1;
					global::BasePlayer item4 = valueTuple2.Item2;
					item3.SendAsSnapshot(item4.net.connection, false);
				}
			}
		};

		// Token: 0x040008AA RID: 2218
		public static Action<Task, object> Free = delegate(Task _, object asyncState)
		{
			global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState sendEntitySnapshotsWithChildren_AsyncState = (global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState)asyncState;
			Facepunch.Pool.Free<global::BasePlayer.SendEntitySnapshotsWithChildren_AsyncState>(ref sendEntitySnapshotsWithChildren_AsyncState);
		};
	}

	// Token: 0x0200010D RID: 269
	private class SendEntityDestroyMessages_AsyncState : Facepunch.Pool.IPooled
	{
		// Token: 0x060017D3 RID: 6099 RVA: 0x0008FA58 File Offset: 0x0008DC58
		void Facepunch.Pool.IPooled.EnterPool()
		{
			Debug.Assert(this.BatchCount == 0 || this.BatchCounter == this.BatchCount, "Releasing before all work started!");
			Facepunch.Pool.FreeUnmanaged<ValueTuple<global::BaseEntity, global::BasePlayer>>(ref this.Pairs);
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0008FA88 File Offset: 0x0008DC88
		void Facepunch.Pool.IPooled.LeavePool()
		{
			this.Pairs = Facepunch.Pool.Get<BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>>>();
			this.BatchSize = 0;
			this.BatchCount = 0;
			this.BatchCounter = 0;
		}

		// Token: 0x040008AC RID: 2220
		[TupleElementNames(new string[]
		{
			"from",
			"to"
		})]
		public BufferList<ValueTuple<global::BaseEntity, global::BasePlayer>> Pairs;

		// Token: 0x040008AD RID: 2221
		public int BatchSize;

		// Token: 0x040008AE RID: 2222
		public int BatchCount;

		// Token: 0x040008AF RID: 2223
		public int BatchCounter;

		// Token: 0x040008B0 RID: 2224
		public static Action<object> ProcessBatch = delegate(object asyncState)
		{
			global::BasePlayer.SendEntityDestroyMessages_AsyncState sendEntityDestroyMessages_AsyncState = (global::BasePlayer.SendEntityDestroyMessages_AsyncState)asyncState;
			int num = Interlocked.Increment(ref sendEntityDestroyMessages_AsyncState.BatchCounter) - 1;
			Debug.Assert(num < sendEntityDestroyMessages_AsyncState.BatchCount, "Too many tasks spawned!");
			int num2 = num * sendEntityDestroyMessages_AsyncState.BatchSize;
			int num3 = num2 + Math.Min(sendEntityDestroyMessages_AsyncState.BatchSize, sendEntityDestroyMessages_AsyncState.Pairs.Count - num2);
			for (int i = num2; i < num3; i++)
			{
				ValueTuple<global::BaseEntity, global::BasePlayer> valueTuple = sendEntityDestroyMessages_AsyncState.Pairs[i];
				global::BaseEntity item = valueTuple.Item1;
				global::BasePlayer item2 = valueTuple.Item2;
				item.DestroyOnClient(item2.net.connection);
			}
		};
	}

	// Token: 0x0200010F RID: 271
	[Flags]
	public enum PlayerFlags
	{
		// Token: 0x040008B3 RID: 2227
		Unused1 = 1,
		// Token: 0x040008B4 RID: 2228
		Unused2 = 2,
		// Token: 0x040008B5 RID: 2229
		IsAdmin = 4,
		// Token: 0x040008B6 RID: 2230
		ReceivingSnapshot = 8,
		// Token: 0x040008B7 RID: 2231
		Sleeping = 16,
		// Token: 0x040008B8 RID: 2232
		Spectating = 32,
		// Token: 0x040008B9 RID: 2233
		Wounded = 64,
		// Token: 0x040008BA RID: 2234
		IsDeveloper = 128,
		// Token: 0x040008BB RID: 2235
		Connected = 256,
		// Token: 0x040008BC RID: 2236
		ThirdPersonViewmode = 1024,
		// Token: 0x040008BD RID: 2237
		EyesViewmode = 2048,
		// Token: 0x040008BE RID: 2238
		ChatMute = 4096,
		// Token: 0x040008BF RID: 2239
		NoSprint = 8192,
		// Token: 0x040008C0 RID: 2240
		Aiming = 16384,
		// Token: 0x040008C1 RID: 2241
		DisplaySash = 32768,
		// Token: 0x040008C2 RID: 2242
		Relaxed = 65536,
		// Token: 0x040008C3 RID: 2243
		SafeZone = 131072,
		// Token: 0x040008C4 RID: 2244
		ServerFall = 262144,
		// Token: 0x040008C5 RID: 2245
		Incapacitated = 524288,
		// Token: 0x040008C6 RID: 2246
		Workbench1 = 1048576,
		// Token: 0x040008C7 RID: 2247
		Workbench2 = 2097152,
		// Token: 0x040008C8 RID: 2248
		Workbench3 = 4194304,
		// Token: 0x040008C9 RID: 2249
		VoiceRangeBoost = 8388608,
		// Token: 0x040008CA RID: 2250
		ModifyClan = 16777216,
		// Token: 0x040008CB RID: 2251
		LoadingAfterTransfer = 33554432,
		// Token: 0x040008CC RID: 2252
		NoRespawnZone = 67108864,
		// Token: 0x040008CD RID: 2253
		IsInTutorial = 134217728,
		// Token: 0x040008CE RID: 2254
		IsRestrained = 268435456,
		// Token: 0x040008CF RID: 2255
		CreativeMode = 536870912,
		// Token: 0x040008D0 RID: 2256
		WaitingForGestureInteraction = 1073741824,
		// Token: 0x040008D1 RID: 2257
		Ragdolling = -2147483648
	}

	// Token: 0x02000110 RID: 272
	public enum FogMode
	{
		// Token: 0x040008D3 RID: 2259
		Mainland = 1,
		// Token: 0x040008D4 RID: 2260
		DeepSea = 32
	}

	// Token: 0x02000111 RID: 273
	private enum RPSWinState
	{
		// Token: 0x040008D6 RID: 2262
		Win,
		// Token: 0x040008D7 RID: 2263
		Loss,
		// Token: 0x040008D8 RID: 2264
		Draw
	}

	// Token: 0x02000112 RID: 274
	public static class GestureIds
	{
		// Token: 0x040008D9 RID: 2265
		public const uint FlashBlindId = 235662700U;
	}

	// Token: 0x02000113 RID: 275
	public enum GestureStartSource
	{
		// Token: 0x040008DB RID: 2267
		ServerAction,
		// Token: 0x040008DC RID: 2268
		Player
	}

	// Token: 0x02000114 RID: 276
	public enum MapNoteType
	{
		// Token: 0x040008DE RID: 2270
		Death,
		// Token: 0x040008DF RID: 2271
		PointOfInterest
	}

	// Token: 0x02000115 RID: 277
	public enum PingType
	{
		// Token: 0x040008E1 RID: 2273
		Hostile,
		// Token: 0x040008E2 RID: 2274
		GoTo,
		// Token: 0x040008E3 RID: 2275
		Dollar,
		// Token: 0x040008E4 RID: 2276
		Loot,
		// Token: 0x040008E5 RID: 2277
		Node,
		// Token: 0x040008E6 RID: 2278
		Gun,
		// Token: 0x040008E7 RID: 2279
		Build,
		// Token: 0x040008E8 RID: 2280
		LAST = 6
	}

	// Token: 0x02000116 RID: 278
	public struct PingStyle
	{
		// Token: 0x060017DA RID: 6106 RVA: 0x0008FB74 File Offset: 0x0008DD74
		public PingStyle(int icon, int colour, Translate.Phrase title, Translate.Phrase desc, global::BasePlayer.PingType pType)
		{
			this.IconIndex = icon;
			this.ColourIndex = colour;
			this.PingTitle = title;
			this.PingDescription = desc;
			this.Type = pType;
		}

		// Token: 0x040008E9 RID: 2281
		public int IconIndex;

		// Token: 0x040008EA RID: 2282
		public int ColourIndex;

		// Token: 0x040008EB RID: 2283
		public Translate.Phrase PingTitle;

		// Token: 0x040008EC RID: 2284
		public Translate.Phrase PingDescription;

		// Token: 0x040008ED RID: 2285
		public global::BasePlayer.PingType Type;
	}

	// Token: 0x02000117 RID: 279
	[JsonModel]
	public struct FiredProjectileUpdate
	{
		// Token: 0x040008EE RID: 2286
		public Vector3 OldPosition;

		// Token: 0x040008EF RID: 2287
		public Vector3 NewPosition;

		// Token: 0x040008F0 RID: 2288
		public Vector3 OldVelocity;

		// Token: 0x040008F1 RID: 2289
		public Vector3 NewVelocity;

		// Token: 0x040008F2 RID: 2290
		public float Mismatch;

		// Token: 0x040008F3 RID: 2291
		public float PartialTime;
	}

	// Token: 0x02000118 RID: 280
	public class FiredProjectile : Facepunch.Pool.IPooled
	{
		// Token: 0x060017DB RID: 6107 RVA: 0x0008FB9C File Offset: 0x0008DD9C
		public void EnterPool()
		{
			this.itemDef = null;
			this.itemMod = null;
			this.projectilePrefab = null;
			this.firedTime = 0f;
			this.travelTime = 0f;
			this.partialTime = 0f;
			this.weaponSource = null;
			this.weaponPrefab = null;
			this.projectileModifier = default(global::Projectile.Modifier);
			this.pickupItem = null;
			this.integrity = 0f;
			this.trajectoryMismatch = 0f;
			this.startPointMismatch = 0f;
			this.endPointMismatch = 0f;
			this.entityDistance = 0f;
			this.position = default(Vector3);
			this.velocity = default(Vector3);
			this.initialPosition = default(Vector3);
			this.initialVelocity = default(Vector3);
			this.inheritedVelocity = default(Vector3);
			this.protection = 0;
			this.ricochets = 0;
			this.hits = 0;
			this.lastEntityHit = null;
			this.desyncLifeTime = 0f;
			this.id = 0;
			this.attacker = null;
			this.invalid = false;
			this.updates.Clear();
			this.simulatedPositions.Clear();
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0008FCC8 File Offset: 0x0008DEC8
		public void LeavePool()
		{
		}

		// Token: 0x040008F4 RID: 2292
		public global::ItemDefinition itemDef;

		// Token: 0x040008F5 RID: 2293
		public global::ItemModProjectile itemMod;

		// Token: 0x040008F6 RID: 2294
		public global::Projectile projectilePrefab;

		// Token: 0x040008F7 RID: 2295
		public float firedTime;

		// Token: 0x040008F8 RID: 2296
		public float travelTime;

		// Token: 0x040008F9 RID: 2297
		public float partialTime;

		// Token: 0x040008FA RID: 2298
		public global::AttackEntity weaponSource;

		// Token: 0x040008FB RID: 2299
		public global::AttackEntity weaponPrefab;

		// Token: 0x040008FC RID: 2300
		public global::Projectile.Modifier projectileModifier;

		// Token: 0x040008FD RID: 2301
		public global::Item pickupItem;

		// Token: 0x040008FE RID: 2302
		public float integrity;

		// Token: 0x040008FF RID: 2303
		public float trajectoryMismatch;

		// Token: 0x04000900 RID: 2304
		public float startPointMismatch;

		// Token: 0x04000901 RID: 2305
		public float endPointMismatch;

		// Token: 0x04000902 RID: 2306
		public float entityDistance;

		// Token: 0x04000903 RID: 2307
		public Vector3 position;

		// Token: 0x04000904 RID: 2308
		public Vector3 initialPositionOffset;

		// Token: 0x04000905 RID: 2309
		public Vector3 positionOffset;

		// Token: 0x04000906 RID: 2310
		public Vector3 velocity;

		// Token: 0x04000907 RID: 2311
		public Vector3 initialPosition;

		// Token: 0x04000908 RID: 2312
		public Vector3 initialVelocity;

		// Token: 0x04000909 RID: 2313
		public Vector3 inheritedVelocity;

		// Token: 0x0400090A RID: 2314
		public int protection;

		// Token: 0x0400090B RID: 2315
		public int ricochets;

		// Token: 0x0400090C RID: 2316
		public int hits;

		// Token: 0x0400090D RID: 2317
		public global::BaseEntity lastEntityHit;

		// Token: 0x0400090E RID: 2318
		public float desyncLifeTime;

		// Token: 0x0400090F RID: 2319
		public int id;

		// Token: 0x04000910 RID: 2320
		public global::BasePlayer attacker;

		// Token: 0x04000911 RID: 2321
		public bool invalid;

		// Token: 0x04000912 RID: 2322
		public List<global::BasePlayer.FiredProjectileUpdate> updates = new List<global::BasePlayer.FiredProjectileUpdate>();

		// Token: 0x04000913 RID: 2323
		public List<Vector3> simulatedPositions = new List<Vector3>();
	}

	// Token: 0x02000119 RID: 281
	public class SpawnPoint
	{
		// Token: 0x04000914 RID: 2324
		public Vector3 pos;

		// Token: 0x04000915 RID: 2325
		public Quaternion rot;

		// Token: 0x04000916 RID: 2326
		public bool isProcedualSpawn;
	}

	// Token: 0x0200011A RID: 282
	internal struct DeathBlow
	{
		// Token: 0x060017DF RID: 6111 RVA: 0x0008FCF4 File Offset: 0x0008DEF4
		public static void From(global::HitInfo hitInfo, out global::BasePlayer.DeathBlow deathBlow)
		{
			deathBlow = default(global::BasePlayer.DeathBlow);
			deathBlow.IsValid = (hitInfo != null);
			if (deathBlow.IsValid)
			{
				deathBlow.Initiator = hitInfo.Initiator;
				deathBlow.WeaponPrefab = hitInfo.WeaponPrefab;
				deathBlow.HitBone = hitInfo.HitBone;
				return;
			}
			deathBlow.IsValid = false;
			deathBlow.Initiator = null;
			deathBlow.WeaponPrefab = null;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0008FD54 File Offset: 0x0008DF54
		public static void Reset(ref global::BasePlayer.DeathBlow deathBlow)
		{
			deathBlow.IsValid = false;
			deathBlow.Initiator = null;
			deathBlow.WeaponPrefab = null;
			deathBlow.HitBone = 0U;
		}

		// Token: 0x04000917 RID: 2327
		public global::BaseEntity Initiator;

		// Token: 0x04000918 RID: 2328
		public global::BaseEntity WeaponPrefab;

		// Token: 0x04000919 RID: 2329
		public uint HitBone;

		// Token: 0x0400091A RID: 2330
		public bool IsValid;
	}

	// Token: 0x0200011B RID: 283
	public class BotColliderWorkQueue : PersistentObjectWorkQueue<global::BasePlayer>
	{
		// Token: 0x060017E1 RID: 6113 RVA: 0x0008FD74 File Offset: 0x0008DF74
		protected override void RunJob(global::BasePlayer entity)
		{
			entity.ServerUpdateBots(UnityEngine.Time.deltaTime);
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0008FD84 File Offset: 0x0008DF84
		protected override void OnRemoved(global::BasePlayer entity)
		{
			base.OnRemoved(entity);
			if (entity.IsSleeping())
			{
				entity.RefreshColliderSize(true);
			}
		}
	}

	// Token: 0x0200011C RID: 284
	public class RelationshipUpdateQueue : PersistentObjectWorkQueueListBacked<global::BasePlayer>
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0008FDA4 File Offset: 0x0008DFA4
		public override BufferList<global::BasePlayer> AssignedList
		{
			get
			{
				return global::BasePlayer.activePlayerList.Values;
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0008FDB0 File Offset: 0x0008DFB0
		protected override void RunJob(global::BasePlayer entity)
		{
			if (entity.lastAcquaintanceUpdate < 1f)
			{
				return;
			}
			global::RelationshipManager.ServerInstance.UpdateAcquaintancesFor(entity, entity.lastAcquaintanceUpdate);
			entity.lastAcquaintanceUpdate = 0f;
		}
	}

	// Token: 0x0200011D RID: 285
	public enum TimeCategory
	{
		// Token: 0x0400091C RID: 2332
		Wilderness = 1,
		// Token: 0x0400091D RID: 2333
		Monument,
		// Token: 0x0400091E RID: 2334
		Base = 4,
		// Token: 0x0400091F RID: 2335
		Flying = 8,
		// Token: 0x04000920 RID: 2336
		Boating = 16,
		// Token: 0x04000921 RID: 2337
		Swimming = 32,
		// Token: 0x04000922 RID: 2338
		Driving = 64
	}

	// Token: 0x0200011E RID: 286
	public class LifeStoryWorkQueue : ObjectWorkQueue<global::BasePlayer>
	{
		// Token: 0x060017E7 RID: 6119 RVA: 0x0008FDF4 File Offset: 0x0008DFF4
		protected override void RunJob(global::BasePlayer entity)
		{
			entity.UpdateTimeCategory();
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0008FDFC File Offset: 0x0008DFFC
		protected override bool ShouldAdd(global::BasePlayer entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}

	// Token: 0x0200011F RID: 287
	public struct OcclusionPlayerPair
	{
		// Token: 0x04000923 RID: 2339
		public global::BasePlayer from;

		// Token: 0x04000924 RID: 2340
		public global::BasePlayer to;

		// Token: 0x04000925 RID: 2341
		public global::BasePlayer.OcclusionLastSeenStatus lastSeenStatus;
	}

	// Token: 0x02000120 RID: 288
	public enum OcclusionLastSeenStatus : byte
	{
		// Token: 0x04000927 RID: 2343
		None,
		// Token: 0x04000928 RID: 2344
		Expired,
		// Token: 0x04000929 RID: 2345
		Valid
	}

	// Token: 0x02000121 RID: 289
	public class SpectatorSubStrategy : ISubscriberStrategy, Facepunch.Pool.IPooled
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x0008FE24 File Offset: 0x0008E024
		// (set) Token: 0x060017EA RID: 6122 RVA: 0x0008FE18 File Offset: 0x0008E018
		public global::BasePlayer SpectatedPlayer { get; set; }

		// Token: 0x060017EC RID: 6124 RVA: 0x0008FE2C File Offset: 0x0008E02C
		public void GatherHighPrioSubscriptions(Networkable net, ListHashSet<Group> visible)
		{
			Networkable net2 = (this.SpectatedPlayer != null) ? this.SpectatedPlayer.net : net;
			Network.Server.DefaultSubscriberStrategy.GatherHighPrioSubscriptions(net2, visible);
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0008FE64 File Offset: 0x0008E064
		public void GatherSubscriptions(Networkable net, ListHashSet<Group> visible)
		{
			Networkable net2 = (this.SpectatedPlayer != null) ? this.SpectatedPlayer.net : net;
			Network.Server.DefaultSubscriberStrategy.GatherSubscriptions(net2, visible);
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0008FE9C File Offset: 0x0008E09C
		void Facepunch.Pool.IPooled.EnterPool()
		{
			this.SpectatedPlayer = null;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0008FEA8 File Offset: 0x0008E0A8
		void Facepunch.Pool.IPooled.LeavePool()
		{
		}
	}

	// Token: 0x02000122 RID: 290
	public class SpectatedSubStrategy : ISubscriberStrategy, Facepunch.Pool.IPooled
	{
		// Token: 0x060017F1 RID: 6129 RVA: 0x0008FEB4 File Offset: 0x0008E0B4
		public void AddSpectator(global::BasePlayer spectator)
		{
			this.spectators.Add(spectator);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0008FEC4 File Offset: 0x0008E0C4
		public bool RemoveSpectator(global::BasePlayer spectator)
		{
			this.spectators.Remove(spectator);
			return this.spectators.IsEmpty<global::BasePlayer>();
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0008FEE0 File Offset: 0x0008E0E0
		public ReadOnlySpan<global::BasePlayer> GetSpectators()
		{
			return this.spectators.ListAsReadOnlySpan<global::BasePlayer>();
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x0008FEF0 File Offset: 0x0008E0F0
		public bool IsEmpty
		{
			get
			{
				return this.spectators == null;
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0008FEFC File Offset: 0x0008E0FC
		public void GatherHighPrioSubscriptions(Networkable net, ListHashSet<Group> visible)
		{
			Network.Server.DefaultSubscriberStrategy.GatherHighPrioSubscriptions(net, visible);
			foreach (global::BasePlayer basePlayer in this.spectators)
			{
				basePlayer.net.OnSubscriptionChange();
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0008FF60 File Offset: 0x0008E160
		public void GatherSubscriptions(Networkable net, ListHashSet<Group> visible)
		{
			Network.Server.DefaultSubscriberStrategy.GatherSubscriptions(net, visible);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0008FF70 File Offset: 0x0008E170
		void Facepunch.Pool.IPooled.EnterPool()
		{
			Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref this.spectators);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0008FF80 File Offset: 0x0008E180
		void Facepunch.Pool.IPooled.LeavePool()
		{
			this.spectators = Facepunch.Pool.Get<List<global::BasePlayer>>();
		}

		// Token: 0x0400092B RID: 2347
		private List<global::BasePlayer> spectators;
	}

	// Token: 0x02000123 RID: 291
	private class NearbyStash
	{
		// Token: 0x060017FA RID: 6138 RVA: 0x0008FF98 File Offset: 0x0008E198
		public NearbyStash(global::StashContainer stash)
		{
			this.Entity = stash;
			this.LookingAtTime = 0f;
		}

		// Token: 0x0400092C RID: 2348
		public global::StashContainer Entity;

		// Token: 0x0400092D RID: 2349
		public float LookingAtTime;
	}

	// Token: 0x02000124 RID: 292
	public struct CachedState
	{
		// Token: 0x0400092E RID: 2350
		public global::WaterLevel.WaterInfo WaterInfo;

		// Token: 0x0400092F RID: 2351
		public float WaterFactor;

		// Token: 0x04000930 RID: 2352
		public bool IsSwimming;

		// Token: 0x04000931 RID: 2353
		public Quaternion EyeRot;

		// Token: 0x04000932 RID: 2354
		public Vector3 EyePos;

		// Token: 0x04000933 RID: 2355
		public Vector3 Center;

		// Token: 0x04000934 RID: 2356
		public float Health;

		// Token: 0x04000935 RID: 2357
		public bool IsDucking;

		// Token: 0x04000936 RID: 2358
		public bool IsMounted;

		// Token: 0x04000937 RID: 2359
		public bool IsCrawling;

		// Token: 0x04000938 RID: 2360
		public bool IsOnGround;

		// Token: 0x04000939 RID: 2361
		public bool IsOnLadder;

		// Token: 0x0400093A RID: 2362
		public bool IsFlying;
	}

	// Token: 0x02000125 RID: 293
	public enum PositionChange
	{
		// Token: 0x0400093C RID: 2364
		Same,
		// Token: 0x0400093D RID: 2365
		Valid,
		// Token: 0x0400093E RID: 2366
		Invalid
	}

	// Token: 0x02000126 RID: 294
	private class ApplyChangesParallel_AsyncState
	{
		// Token: 0x0400093F RID: 2367
		public global::PlayerCache PlayerCache;

		// Token: 0x04000940 RID: 2368
		public NativeArray<global::BasePlayer.CachedState>.ReadOnly CachedStates;

		// Token: 0x04000941 RID: 2369
		public NativeArray<Vector3>.ReadOnly PlayerPos;

		// Token: 0x04000942 RID: 2370
		public NativeArray<int>.ReadOnly ValidPlayers;

		// Token: 0x04000943 RID: 2371
		public NativeArray<int>.ReadOnly ToBroadcast;

		// Token: 0x04000944 RID: 2372
		public static Action<object> UpdateEAC = delegate(object asyncState)
		{
			using (TimeWarning.New("EACStateUpdateJob", 0))
			{
				global::BasePlayer.ApplyChangesParallel_AsyncState applyChangesParallel_AsyncState = (global::BasePlayer.ApplyChangesParallel_AsyncState)asyncState;
				ReadOnlySpan<global::BasePlayer> players = applyChangesParallel_AsyncState.PlayerCache.Players;
				foreach (int index in applyChangesParallel_AsyncState.ValidPlayers)
				{
					global::BasePlayer basePlayer = *players[index];
					global::BasePlayer.CachedState cachedState = applyChangesParallel_AsyncState.CachedStates[index];
					basePlayer.EACStateUpdate(cachedState);
				}
			}
		};

		// Token: 0x04000945 RID: 2373
		public static Action<object> UpdateAnalytics = delegate(object asyncState)
		{
			using (TimeWarning.New("RunAnalyticsJob", 0))
			{
				global::BasePlayer.ApplyChangesParallel_AsyncState applyChangesParallel_AsyncState = (global::BasePlayer.ApplyChangesParallel_AsyncState)asyncState;
				ReadOnlySpan<global::BasePlayer> players = applyChangesParallel_AsyncState.PlayerCache.Players;
				foreach (int index in applyChangesParallel_AsyncState.ToBroadcast)
				{
					global::BasePlayer player = *players[index];
					Vector3 pos = applyChangesParallel_AsyncState.PlayerPos[index];
					global::BasePlayer.CachedState cachedState = applyChangesParallel_AsyncState.CachedStates[index];
					Facepunch.Rust.Analytics.Azure.OnPlayerTick(player, pos, cachedState);
				}
			}
		};
	}

	// Token: 0x02000128 RID: 296
	public enum TutorialItemAllowance
	{
		// Token: 0x04000948 RID: 2376
		AlwaysAllowed = -1,
		// Token: 0x04000949 RID: 2377
		None,
		// Token: 0x0400094A RID: 2378
		Level1_HatchetPickaxe = 10,
		// Token: 0x0400094B RID: 2379
		Level2_Planner = 20,
		// Token: 0x0400094C RID: 2380
		Level3_Bag_TC_Door = 30,
		// Token: 0x0400094D RID: 2381
		Level3_Hammer = 35,
		// Token: 0x0400094E RID: 2382
		Level4_Spear_Fire = 40,
		// Token: 0x0400094F RID: 2383
		Level5_PrepareForCombat = 50,
		// Token: 0x04000950 RID: 2384
		Level6_Furnace = 60,
		// Token: 0x04000951 RID: 2385
		Level7_WorkBench = 70,
		// Token: 0x04000952 RID: 2386
		Level8_Kayak = 80
	}

	// Token: 0x02000129 RID: 297
	public enum InjureState
	{
		// Token: 0x04000954 RID: 2388
		Normal,
		// Token: 0x04000955 RID: 2389
		Crawling,
		// Token: 0x04000956 RID: 2390
		Incapacitated,
		// Token: 0x04000957 RID: 2391
		Dead
	}

	// Token: 0x0200012A RID: 298
	[Serializable]
	public struct CapsuleColliderInfo
	{
		// Token: 0x06001801 RID: 6145 RVA: 0x00090150 File Offset: 0x0008E350
		public CapsuleColliderInfo(float height, float radius, Vector3 center)
		{
			this.height = height;
			this.radius = radius;
			this.center = center;
		}

		// Token: 0x04000958 RID: 2392
		public float height;

		// Token: 0x04000959 RID: 2393
		public float radius;

		// Token: 0x0400095A RID: 2394
		public Vector3 center;
	}
}
