using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000186 RID: 390
public class ClanManager : global::BaseEntity
{
	// Token: 0x06001D65 RID: 7525 RVA: 0x000B23B0 File Offset: 0x000B05B0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ClanManager.OnRpcMessage", 0))
		{
			if (rpc == 3593616087U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AcceptInvitation ");
				}
				using (TimeWarning.New("Server_AcceptInvitation", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3593616087U, "Server_AcceptInvitation", this, player, 3UL))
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
							this.Server_AcceptInvitation(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_AcceptInvitation", true);
					}
				}
				return true;
			}
			if (rpc == 73135447U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_CancelInvitation ");
				}
				using (TimeWarning.New("Server_CancelInvitation", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(73135447U, "Server_CancelInvitation", this, player, 3UL))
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
							this.Server_CancelInvitation(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_CancelInvitation", true);
					}
				}
				return true;
			}
			if (rpc == 785874715U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_CancelInvite ");
				}
				using (TimeWarning.New("Server_CancelInvite", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(785874715U, "Server_CancelInvite", this, player, 3UL))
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
							this.Server_CancelInvite(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in Server_CancelInvite", true);
					}
				}
				return true;
			}
			if (rpc == 4017901233U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_CreateClan ");
				}
				using (TimeWarning.New("Server_CreateClan", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4017901233U, "Server_CreateClan", this, player, 3UL))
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
							this.Server_CreateClan(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in Server_CreateClan", true);
					}
				}
				return true;
			}
			if (rpc == 835697933U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_CreateRole ");
				}
				using (TimeWarning.New("Server_CreateRole", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(835697933U, "Server_CreateRole", this, player, 3UL))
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
							this.Server_CreateRole(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in Server_CreateRole", true);
					}
				}
				return true;
			}
			if (rpc == 3966624879U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_DeleteRole ");
				}
				using (TimeWarning.New("Server_DeleteRole", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3966624879U, "Server_DeleteRole", this, player, 3UL))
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
							this.Server_DeleteRole(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in Server_DeleteRole", true);
					}
				}
				return true;
			}
			if (rpc == 4071826018U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetClan ");
				}
				using (TimeWarning.New("Server_GetClan", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4071826018U, "Server_GetClan", this, player, 3UL))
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
							this.Server_GetClan(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in Server_GetClan", true);
					}
				}
				return true;
			}
			if (rpc == 2338234158U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetClanMetadata ");
				}
				using (TimeWarning.New("Server_GetClanMetadata", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2338234158U, "Server_GetClanMetadata", this, player, 3UL))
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
							this.Server_GetClanMetadata(msg9);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in Server_GetClanMetadata", true);
					}
				}
				return true;
			}
			if (rpc == 507204008U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetInvitations ");
				}
				using (TimeWarning.New("Server_GetInvitations", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(507204008U, "Server_GetInvitations", this, player, 3UL))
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
							this.Server_GetInvitations(msg10);
						}
					}
					catch (Exception exception9)
					{
						Debug.LogException(exception9);
						player.Kick("RPC Error in Server_GetInvitations", true);
					}
				}
				return true;
			}
			if (rpc == 1953068009U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetLeaderboard ");
				}
				using (TimeWarning.New("Server_GetLeaderboard", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1953068009U, "Server_GetLeaderboard", this, player, 3UL))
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
							this.Server_GetLeaderboard(msg11);
						}
					}
					catch (Exception exception10)
					{
						Debug.LogException(exception10);
						player.Kick("RPC Error in Server_GetLeaderboard", true);
					}
				}
				return true;
			}
			if (rpc == 3858074978U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetLogs ");
				}
				using (TimeWarning.New("Server_GetLogs", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3858074978U, "Server_GetLogs", this, player, 3UL))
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
							this.Server_GetLogs(msg12);
						}
					}
					catch (Exception exception11)
					{
						Debug.LogException(exception11);
						player.Kick("RPC Error in Server_GetLogs", true);
					}
				}
				return true;
			}
			if (rpc == 558876504U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_GetScoreEvents ");
				}
				using (TimeWarning.New("Server_GetScoreEvents", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(558876504U, "Server_GetScoreEvents", this, player, 3UL))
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
							this.Server_GetScoreEvents(msg13);
						}
					}
					catch (Exception exception12)
					{
						Debug.LogException(exception12);
						player.Kick("RPC Error in Server_GetScoreEvents", true);
					}
				}
				return true;
			}
			if (rpc == 1782867876U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Invite ");
				}
				using (TimeWarning.New("Server_Invite", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1782867876U, "Server_Invite", this, player, 3UL))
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
							this.Server_Invite(msg14);
						}
					}
					catch (Exception exception13)
					{
						Debug.LogException(exception13);
						player.Kick("RPC Error in Server_Invite", true);
					}
				}
				return true;
			}
			if (rpc == 3093528332U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Kick ");
				}
				using (TimeWarning.New("Server_Kick", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3093528332U, "Server_Kick", this, player, 3UL))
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
							this.Server_Kick(msg15);
						}
					}
					catch (Exception exception14)
					{
						Debug.LogException(exception14);
						player.Kick("RPC Error in Server_Kick", true);
					}
				}
				return true;
			}
			if (rpc == 2235419116U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetColor ");
				}
				using (TimeWarning.New("Server_SetColor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2235419116U, "Server_SetColor", this, player, 3UL))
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
							this.Server_SetColor(msg16);
						}
					}
					catch (Exception exception15)
					{
						Debug.LogException(exception15);
						player.Kick("RPC Error in Server_SetColor", true);
					}
				}
				return true;
			}
			if (rpc == 1189444132U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetLogo ");
				}
				using (TimeWarning.New("Server_SetLogo", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1189444132U, "Server_SetLogo", this, player, 3UL))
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
							this.Server_SetLogo(msg17);
						}
					}
					catch (Exception exception16)
					{
						Debug.LogException(exception16);
						player.Kick("RPC Error in Server_SetLogo", true);
					}
				}
				return true;
			}
			if (rpc == 4088477037U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetMotd ");
				}
				using (TimeWarning.New("Server_SetMotd", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4088477037U, "Server_SetMotd", this, player, 3UL))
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
							this.Server_SetMotd(msg18);
						}
					}
					catch (Exception exception17)
					{
						Debug.LogException(exception17);
						player.Kick("RPC Error in Server_SetMotd", true);
					}
				}
				return true;
			}
			if (rpc == 285489852U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetPlayerNotes ");
				}
				using (TimeWarning.New("Server_SetPlayerNotes", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(285489852U, "Server_SetPlayerNotes", this, player, 3UL))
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
							this.Server_SetPlayerNotes(msg19);
						}
					}
					catch (Exception exception18)
					{
						Debug.LogException(exception18);
						player.Kick("RPC Error in Server_SetPlayerNotes", true);
					}
				}
				return true;
			}
			if (rpc == 3232449870U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetPlayerRole ");
				}
				using (TimeWarning.New("Server_SetPlayerRole", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3232449870U, "Server_SetPlayerRole", this, player, 3UL))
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
							this.Server_SetPlayerRole(msg20);
						}
					}
					catch (Exception exception19)
					{
						Debug.LogException(exception19);
						player.Kick("RPC Error in Server_SetPlayerRole", true);
					}
				}
				return true;
			}
			if (rpc == 738181899U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SwapRoles ");
				}
				using (TimeWarning.New("Server_SwapRoles", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(738181899U, "Server_SwapRoles", this, player, 3UL))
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
							this.Server_SwapRoles(msg21);
						}
					}
					catch (Exception exception20)
					{
						Debug.LogException(exception20);
						player.Kick("RPC Error in Server_SwapRoles", true);
					}
				}
				return true;
			}
			if (rpc == 1548667516U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateRole ");
				}
				using (TimeWarning.New("Server_UpdateRole", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1548667516U, "Server_UpdateRole", this, player, 3UL))
						{
							return true;
						}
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
							this.Server_UpdateRole(msg22);
						}
					}
					catch (Exception exception21)
					{
						Debug.LogException(exception21);
						player.Kick("RPC Error in Server_UpdateRole", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x000B4144 File Offset: 0x000B2344
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_CreateClan(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_CreateClan>d__1 <Server_CreateClan>d__;
		<Server_CreateClan>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_CreateClan>d__.<>4__this = this;
		<Server_CreateClan>d__.msg = msg;
		<Server_CreateClan>d__.<>1__state = -1;
		<Server_CreateClan>d__.<>t__builder.Start<global::ClanManager.<Server_CreateClan>d__1>(ref <Server_CreateClan>d__);
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x000B4184 File Offset: 0x000B2384
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_GetClan(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetClan>d__2 <Server_GetClan>d__;
		<Server_GetClan>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetClan>d__.<>4__this = this;
		<Server_GetClan>d__.msg = msg;
		<Server_GetClan>d__.<>1__state = -1;
		<Server_GetClan>d__.<>t__builder.Start<global::ClanManager.<Server_GetClan>d__2>(ref <Server_GetClan>d__);
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x000B41C4 File Offset: 0x000B23C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_GetLogs(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetLogs>d__3 <Server_GetLogs>d__;
		<Server_GetLogs>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetLogs>d__.<>4__this = this;
		<Server_GetLogs>d__.msg = msg;
		<Server_GetLogs>d__.<>1__state = -1;
		<Server_GetLogs>d__.<>t__builder.Start<global::ClanManager.<Server_GetLogs>d__3>(ref <Server_GetLogs>d__);
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x000B4204 File Offset: 0x000B2404
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_GetScoreEvents(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetScoreEvents>d__4 <Server_GetScoreEvents>d__;
		<Server_GetScoreEvents>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetScoreEvents>d__.<>4__this = this;
		<Server_GetScoreEvents>d__.msg = msg;
		<Server_GetScoreEvents>d__.<>1__state = -1;
		<Server_GetScoreEvents>d__.<>t__builder.Start<global::ClanManager.<Server_GetScoreEvents>d__4>(ref <Server_GetScoreEvents>d__);
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000B4244 File Offset: 0x000B2444
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_GetInvitations(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetInvitations>d__5 <Server_GetInvitations>d__;
		<Server_GetInvitations>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetInvitations>d__.<>4__this = this;
		<Server_GetInvitations>d__.msg = msg;
		<Server_GetInvitations>d__.<>1__state = -1;
		<Server_GetInvitations>d__.<>t__builder.Start<global::ClanManager.<Server_GetInvitations>d__5>(ref <Server_GetInvitations>d__);
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x000B4284 File Offset: 0x000B2484
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_GetLeaderboard(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetLeaderboard>d__8 <Server_GetLeaderboard>d__;
		<Server_GetLeaderboard>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetLeaderboard>d__.<>4__this = this;
		<Server_GetLeaderboard>d__.msg = msg;
		<Server_GetLeaderboard>d__.<>1__state = -1;
		<Server_GetLeaderboard>d__.<>t__builder.Start<global::ClanManager.<Server_GetLeaderboard>d__8>(ref <Server_GetLeaderboard>d__);
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x000B42C4 File Offset: 0x000B24C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_SetLogo(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SetLogo>d__9 <Server_SetLogo>d__;
		<Server_SetLogo>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SetLogo>d__.<>4__this = this;
		<Server_SetLogo>d__.msg = msg;
		<Server_SetLogo>d__.<>1__state = -1;
		<Server_SetLogo>d__.<>t__builder.Start<global::ClanManager.<Server_SetLogo>d__9>(ref <Server_SetLogo>d__);
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x000B4304 File Offset: 0x000B2504
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_SetColor(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SetColor>d__10 <Server_SetColor>d__;
		<Server_SetColor>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SetColor>d__.<>4__this = this;
		<Server_SetColor>d__.msg = msg;
		<Server_SetColor>d__.<>1__state = -1;
		<Server_SetColor>d__.<>t__builder.Start<global::ClanManager.<Server_SetColor>d__10>(ref <Server_SetColor>d__);
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x000B4344 File Offset: 0x000B2544
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_SetMotd(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SetMotd>d__11 <Server_SetMotd>d__;
		<Server_SetMotd>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SetMotd>d__.<>4__this = this;
		<Server_SetMotd>d__.msg = msg;
		<Server_SetMotd>d__.<>1__state = -1;
		<Server_SetMotd>d__.<>t__builder.Start<global::ClanManager.<Server_SetMotd>d__11>(ref <Server_SetMotd>d__);
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x000B4384 File Offset: 0x000B2584
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_Invite(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_Invite>d__12 <Server_Invite>d__;
		<Server_Invite>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_Invite>d__.<>4__this = this;
		<Server_Invite>d__.msg = msg;
		<Server_Invite>d__.<>1__state = -1;
		<Server_Invite>d__.<>t__builder.Start<global::ClanManager.<Server_Invite>d__12>(ref <Server_Invite>d__);
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x000B43C4 File Offset: 0x000B25C4
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_CancelInvite(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_CancelInvite>d__13 <Server_CancelInvite>d__;
		<Server_CancelInvite>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_CancelInvite>d__.<>4__this = this;
		<Server_CancelInvite>d__.msg = msg;
		<Server_CancelInvite>d__.<>1__state = -1;
		<Server_CancelInvite>d__.<>t__builder.Start<global::ClanManager.<Server_CancelInvite>d__13>(ref <Server_CancelInvite>d__);
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x000B4404 File Offset: 0x000B2604
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_AcceptInvitation(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_AcceptInvitation>d__14 <Server_AcceptInvitation>d__;
		<Server_AcceptInvitation>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_AcceptInvitation>d__.<>4__this = this;
		<Server_AcceptInvitation>d__.msg = msg;
		<Server_AcceptInvitation>d__.<>1__state = -1;
		<Server_AcceptInvitation>d__.<>t__builder.Start<global::ClanManager.<Server_AcceptInvitation>d__14>(ref <Server_AcceptInvitation>d__);
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x000B4444 File Offset: 0x000B2644
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_CancelInvitation(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_CancelInvitation>d__15 <Server_CancelInvitation>d__;
		<Server_CancelInvitation>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_CancelInvitation>d__.<>4__this = this;
		<Server_CancelInvitation>d__.msg = msg;
		<Server_CancelInvitation>d__.<>1__state = -1;
		<Server_CancelInvitation>d__.<>t__builder.Start<global::ClanManager.<Server_CancelInvitation>d__15>(ref <Server_CancelInvitation>d__);
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x000B4484 File Offset: 0x000B2684
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_Kick(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_Kick>d__16 <Server_Kick>d__;
		<Server_Kick>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_Kick>d__.<>4__this = this;
		<Server_Kick>d__.msg = msg;
		<Server_Kick>d__.<>1__state = -1;
		<Server_Kick>d__.<>t__builder.Start<global::ClanManager.<Server_Kick>d__16>(ref <Server_Kick>d__);
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x000B44C4 File Offset: 0x000B26C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_SetPlayerRole(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SetPlayerRole>d__17 <Server_SetPlayerRole>d__;
		<Server_SetPlayerRole>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SetPlayerRole>d__.<>4__this = this;
		<Server_SetPlayerRole>d__.msg = msg;
		<Server_SetPlayerRole>d__.<>1__state = -1;
		<Server_SetPlayerRole>d__.<>t__builder.Start<global::ClanManager.<Server_SetPlayerRole>d__17>(ref <Server_SetPlayerRole>d__);
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x000B4504 File Offset: 0x000B2704
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_SetPlayerNotes(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SetPlayerNotes>d__18 <Server_SetPlayerNotes>d__;
		<Server_SetPlayerNotes>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SetPlayerNotes>d__.<>4__this = this;
		<Server_SetPlayerNotes>d__.msg = msg;
		<Server_SetPlayerNotes>d__.<>1__state = -1;
		<Server_SetPlayerNotes>d__.<>t__builder.Start<global::ClanManager.<Server_SetPlayerNotes>d__18>(ref <Server_SetPlayerNotes>d__);
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x000B4544 File Offset: 0x000B2744
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_CreateRole(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_CreateRole>d__19 <Server_CreateRole>d__;
		<Server_CreateRole>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_CreateRole>d__.<>4__this = this;
		<Server_CreateRole>d__.msg = msg;
		<Server_CreateRole>d__.<>1__state = -1;
		<Server_CreateRole>d__.<>t__builder.Start<global::ClanManager.<Server_CreateRole>d__19>(ref <Server_CreateRole>d__);
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x000B4584 File Offset: 0x000B2784
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_UpdateRole(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_UpdateRole>d__20 <Server_UpdateRole>d__;
		<Server_UpdateRole>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_UpdateRole>d__.<>4__this = this;
		<Server_UpdateRole>d__.msg = msg;
		<Server_UpdateRole>d__.<>1__state = -1;
		<Server_UpdateRole>d__.<>t__builder.Start<global::ClanManager.<Server_UpdateRole>d__20>(ref <Server_UpdateRole>d__);
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000B45C4 File Offset: 0x000B27C4
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_DeleteRole(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_DeleteRole>d__21 <Server_DeleteRole>d__;
		<Server_DeleteRole>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_DeleteRole>d__.<>4__this = this;
		<Server_DeleteRole>d__.msg = msg;
		<Server_DeleteRole>d__.<>1__state = -1;
		<Server_DeleteRole>d__.<>t__builder.Start<global::ClanManager.<Server_DeleteRole>d__21>(ref <Server_DeleteRole>d__);
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000B4604 File Offset: 0x000B2804
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void Server_SwapRoles(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_SwapRoles>d__22 <Server_SwapRoles>d__;
		<Server_SwapRoles>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_SwapRoles>d__.<>4__this = this;
		<Server_SwapRoles>d__.msg = msg;
		<Server_SwapRoles>d__.<>1__state = -1;
		<Server_SwapRoles>d__.<>t__builder.Start<global::ClanManager.<Server_SwapRoles>d__22>(ref <Server_SwapRoles>d__);
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000B4644 File Offset: 0x000B2844
	private bool CheckClanResult(int requestId, global::BasePlayer player, ClanValueResult<IClan> result, out IClan clan)
	{
		if (result.IsSuccess)
		{
			clan = result.Value;
			return true;
		}
		base.ClientRPC(global::RpcTarget.Player("Client_ReceiveActionResult", player), global::ClanManager.BuildActionResult(requestId, result.Result, null, true));
		clan = null;
		return false;
	}

	// Token: 0x06001D7B RID: 7547 RVA: 0x000B4680 File Offset: 0x000B2880
	private static ClanActionResult BuildActionResult(int requestId, ClanResult result, IClan clan, bool hasClanInfo = true)
	{
		ClanActionResult clanActionResult = Facepunch.Pool.Get<ClanActionResult>();
		clanActionResult.requestId = requestId;
		clanActionResult.result = (int)result;
		clanActionResult.hasClanInfo = hasClanInfo;
		clanActionResult.clanInfo = clan.ToProto();
		return clanActionResult;
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000B46A8 File Offset: 0x000B28A8
	// (set) Token: 0x06001D7D RID: 7549 RVA: 0x000B46B0 File Offset: 0x000B28B0
	public static global::ClanManager ServerInstance { get; private set; }

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06001D7E RID: 7550 RVA: 0x000B46B8 File Offset: 0x000B28B8
	// (set) Token: 0x06001D7F RID: 7551 RVA: 0x000B46C0 File Offset: 0x000B28C0
	public IClanBackend Backend { get; private set; }

	// Token: 0x06001D80 RID: 7552 RVA: 0x000B46CC File Offset: 0x000B28CC
	public Task Initialize()
	{
		global::ClanManager.<Initialize>d__37 <Initialize>d__;
		<Initialize>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<Initialize>d__.<>4__this = this;
		<Initialize>d__.<>1__state = -1;
		<Initialize>d__.<>t__builder.Start<global::ClanManager.<Initialize>d__37>(ref <Initialize>d__);
		return <Initialize>d__.<>t__builder.Task;
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000B4710 File Offset: 0x000B2910
	public void Shutdown()
	{
		if (this.Backend == null)
		{
			return;
		}
		try
		{
			this.Backend.Dispose();
			this.Backend = null;
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Clan backend failed to shutdown (threw exception)", innerException);
		}
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000B4758 File Offset: 0x000B2958
	public override void Spawn()
	{
		base.Spawn();
		if (base.isServer)
		{
			if (Rust.Application.isLoadingSave)
			{
				if (!ConVar.Clan.enabled)
				{
					Debug.LogWarning("Clan manager was loaded from a save, but the server has the clan system disabled - destroying clan manager!");
					base.Invoke(delegate()
					{
						base.Kill(global::BaseNetworkable.DestroyMode.None);
					}, 0.1f);
					return;
				}
			}
			else if (!Rust.Application.isLoadingSave)
			{
				this._backendType = global::ClanManager.ChooseBackendType();
				if (string.IsNullOrWhiteSpace(this._backendType))
				{
					Debug.LogError("Clan manager did not choose a backend type!");
					return;
				}
				Debug.Log("Clan manager will use backend type: " + this._backendType);
			}
		}
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000B47E4 File Offset: 0x000B29E4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.clanManager = Facepunch.Pool.Get<ProtoBuf.ClanManager>();
			info.msg.clanManager.backendType = this._backendType;
		}
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000B481C File Offset: 0x000B2A1C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.clanManager != null)
		{
			this._backendType = info.msg.clanManager.backendType;
		}
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x000B4848 File Offset: 0x000B2A48
	private static string ChooseBackendType()
	{
		if (global::NexusServer.Started)
		{
			return "nexus";
		}
		return "local";
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000B485C File Offset: 0x000B2A5C
	private static IClanBackend CreateBackendInstance(string type)
	{
		if (type == "local")
		{
			return new LocalClanBackend(ConVar.Server.rootFolder, ConVar.Clan.maxMemberCount);
		}
		if (!(type == "nexus"))
		{
			throw new NotSupportedException("Clan backend '" + type + "' is not supported");
		}
		return new global::NexusClanBackend();
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x000B48B0 File Offset: 0x000B2AB0
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			if (global::ClanManager.ServerInstance != null)
			{
				Debug.LogError("Major fuckup! Server ClanManager spawned twice, contact Developers!");
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::ClanManager.ServerInstance = this;
		}
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x000B48EC File Offset: 0x000B2AEC
	public void OnDestroy()
	{
		if (base.isServer)
		{
			if (global::ClanManager.ServerInstance == this)
			{
				global::ClanManager.ServerInstance = null;
			}
			this.Shutdown();
		}
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x000B4910 File Offset: 0x000B2B10
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void Server_GetClanMetadata(global::BaseEntity.RPCMessage msg)
	{
		global::ClanManager.<Server_GetClanMetadata>d__49 <Server_GetClanMetadata>d__;
		<Server_GetClanMetadata>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<Server_GetClanMetadata>d__.<>4__this = this;
		<Server_GetClanMetadata>d__.msg = msg;
		<Server_GetClanMetadata>d__.<>1__state = -1;
		<Server_GetClanMetadata>d__.<>t__builder.Start<global::ClanManager.<Server_GetClanMetadata>d__49>(ref <Server_GetClanMetadata>d__);
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000B4950 File Offset: 0x000B2B50
	public void AddScore(IClan clan, ClanScoreEvent entry)
	{
		global::ClanManager.<>c__DisplayClass50_0 CS$<>8__locals1 = new global::ClanManager.<>c__DisplayClass50_0();
		CS$<>8__locals1.clan = clan;
		Assert.IsNotNull<IClan>(CS$<>8__locals1.clan, "clan != null");
		ValueTask<ClanResult> task = CS$<>8__locals1.clan.AddScoreEvent(entry);
		if (task.IsCompletedSuccessfully)
		{
			CS$<>8__locals1.<AddScore>g__CheckResult|1(task.Result);
			return;
		}
		CS$<>8__locals1.<AddScore>g__AwaitResult|0(task);
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x000B49A8 File Offset: 0x000B2BA8
	public void SendClanChanged(IClan clan)
	{
		List<Connection> list = Facepunch.Pool.Get<List<Connection>>();
		foreach (ClanMember clanMember in clan.Members)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(clanMember.SteamId);
			if (basePlayer != null && basePlayer.IsConnected)
			{
				list.Add(basePlayer.net.connection);
			}
		}
		base.ClientRPC(global::RpcTarget.Players("Client_CurrentClanChanged", list));
		Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x000B4A38 File Offset: 0x000B2C38
	public void SendClanInvitation(ulong steamId, long clanId)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(steamId);
		if (basePlayer == null || !basePlayer.IsConnected)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("Client_ReceiveClanInvitation", basePlayer), clanId);
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x000B4A70 File Offset: 0x000B2C70
	public bool TryGetClanMemberConnections(long clanId, out List<Connection> connections)
	{
		if (this._clanMemberConnections.TryGetValue(clanId, out connections))
		{
			return true;
		}
		IClan clan;
		if (!this.Backend.TryGet(clanId, out clan))
		{
			return false;
		}
		connections = Facepunch.Pool.Get<List<Connection>>();
		foreach (ClanMember clanMember in clan.Members)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(clanMember.SteamId);
			if (basePlayer == null)
			{
				basePlayer = global::BasePlayer.FindSleeping(clanMember.SteamId);
			}
			if (!(basePlayer == null) && basePlayer.IsConnected)
			{
				connections.Add(basePlayer.Connection);
			}
		}
		this._clanMemberConnections.Add(clanId, connections);
		return true;
	}

	// Token: 0x06001D8E RID: 7566 RVA: 0x000B4B30 File Offset: 0x000B2D30
	public void ClanMemberConnectionsChanged(long clanId)
	{
		List<Connection> list;
		if (!this._clanMemberConnections.TryGetValue(clanId, out list))
		{
			return;
		}
		this._clanMemberConnections.Remove(clanId);
		Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x000B4B64 File Offset: 0x000B2D64
	public void LoadClanInfoForSleepers()
	{
		global::ClanManager.<LoadClanInfoForSleepers>d__56 <LoadClanInfoForSleepers>d__;
		<LoadClanInfoForSleepers>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<LoadClanInfoForSleepers>d__.<>4__this = this;
		<LoadClanInfoForSleepers>d__.<>1__state = -1;
		<LoadClanInfoForSleepers>d__.<>t__builder.Start<global::ClanManager.<LoadClanInfoForSleepers>d__56>(ref <LoadClanInfoForSleepers>d__);
	}

	// Token: 0x04000D85 RID: 3461
	private RealTimeSince _sinceLastLeaderboardUpdate;

	// Token: 0x04000D86 RID: 3462
	private List<ClanLeaderboardEntry> _leaderboardCache;

	// Token: 0x04000D87 RID: 3463
	public static readonly global::TokenisedPhrase InvitationToast = new global::TokenisedPhrase("clan.invitation.toast", "You were invited to {clanName}! Press [clan.toggleclan] to manage your clan invitations.");

	// Token: 0x04000D88 RID: 3464
	public const int LogoSize = 512;

	// Token: 0x04000D8A RID: 3466
	private string _backendType;

	// Token: 0x04000D8B RID: 3467
	private global::ClanChangeTracker _changeTracker;

	// Token: 0x04000D8D RID: 3469
	private const int MaxMetadataRequestsPerSecond = 3;

	// Token: 0x04000D8E RID: 3470
	private const float MaxMetadataRequestInterval = 0.5f;

	// Token: 0x04000D8F RID: 3471
	private const float MetadataExpiry = 300f;

	// Token: 0x04000D90 RID: 3472
	private readonly Dictionary<long, List<Connection>> _clanMemberConnections = new Dictionary<long, List<Connection>>();
}
