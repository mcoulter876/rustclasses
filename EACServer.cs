using System;
using System.Collections.Concurrent;
using ConVar;
using Epic.OnlineServices;
using Epic.OnlineServices.AntiCheatCommon;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Reports;
using Facepunch.Math;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000F4C RID: 3916
public static class EACServer
{
	// Token: 0x17000809 RID: 2057
	// (get) Token: 0x06006704 RID: 26372 RVA: 0x00253BDC File Offset: 0x00251DDC
	private static bool CanEnableGameplayData
	{
		get
		{
			return ConVar.Server.official && ConVar.Server.stats;
		}
	}

	// Token: 0x1700080A RID: 2058
	// (get) Token: 0x06006705 RID: 26373 RVA: 0x00253BEC File Offset: 0x00251DEC
	private static bool CanSendAnalytics
	{
		get
		{
			return global::EACServer.CanEnableGameplayData && global::EACServer.Interface != null;
		}
	}

	// Token: 0x1700080B RID: 2059
	// (get) Token: 0x06006706 RID: 26374 RVA: 0x00253C04 File Offset: 0x00251E04
	private static bool CanSendReports
	{
		get
		{
			return global::EACServer.Reports != null;
		}
	}

	// Token: 0x06006707 RID: 26375 RVA: 0x00253C14 File Offset: 0x00251E14
	private static IntPtr GenerateCompatibilityClient()
	{
		return (IntPtr)((long)((ulong)(global::EACServer.clientHandleCounter += 1U)));
	}

	// Token: 0x06006708 RID: 26376 RVA: 0x00253C2C File Offset: 0x00251E2C
	public static void Encrypt(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst)
	{
		uint count = (uint)dst.Count;
		dst = new ArraySegment<byte>(dst.Array, dst.Offset, 0);
		if (global::EACServer.Interface != null)
		{
			IntPtr client = global::EACServer.GetClient(connection);
			if (client != IntPtr.Zero)
			{
				ProtectMessageOptions protectMessageOptions = new ProtectMessageOptions
				{
					ClientHandle = client,
					Data = src,
					OutBufferSizeBytes = count
				};
				uint count2;
				Result result = global::EACServer.Interface.ProtectMessage(ref protectMessageOptions, dst, out count2);
				if (result == Result.Success)
				{
					dst = new ArraySegment<byte>(dst.Array, dst.Offset, (int)count2);
					return;
				}
				Debug.LogWarning("[EAC] ProtectMessage failed: " + result.ToString());
			}
		}
	}

	// Token: 0x06006709 RID: 26377 RVA: 0x00253CF0 File Offset: 0x00251EF0
	public static void Decrypt(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst)
	{
		uint count = (uint)dst.Count;
		dst = new ArraySegment<byte>(dst.Array, dst.Offset, 0);
		if (global::EACServer.Interface != null)
		{
			IntPtr client = global::EACServer.GetClient(connection);
			if (client != IntPtr.Zero)
			{
				UnprotectMessageOptions unprotectMessageOptions = new UnprotectMessageOptions
				{
					ClientHandle = client,
					Data = src,
					OutBufferSizeBytes = count
				};
				uint count2;
				Result result = global::EACServer.Interface.UnprotectMessage(ref unprotectMessageOptions, dst, out count2);
				if (result == Result.Success)
				{
					dst = new ArraySegment<byte>(dst.Array, dst.Offset, (int)count2);
					return;
				}
				Debug.LogWarning("[EAC] UnprotectMessage failed: " + result.ToString());
			}
		}
	}

	// Token: 0x0600670A RID: 26378 RVA: 0x00253DB4 File Offset: 0x00251FB4
	private static IntPtr GetClient(Connection connection)
	{
		uint num;
		global::EACServer.connection2client.TryGetValue(connection, out num);
		return (IntPtr)((long)((ulong)num));
	}

	// Token: 0x0600670B RID: 26379 RVA: 0x00253DD8 File Offset: 0x00251FD8
	private static Connection GetConnection(IntPtr client)
	{
		Connection result;
		global::EACServer.client2connection.TryGetValue((uint)((int)client), out result);
		return result;
	}

	// Token: 0x0600670C RID: 26380 RVA: 0x00253DFC File Offset: 0x00251FFC
	public static bool IsAuthenticated(Connection connection)
	{
		AntiCheatCommonClientAuthStatus antiCheatCommonClientAuthStatus;
		global::EACServer.connection2status.TryGetValue(connection, out antiCheatCommonClientAuthStatus);
		return antiCheatCommonClientAuthStatus == AntiCheatCommonClientAuthStatus.RemoteAuthComplete;
	}

	// Token: 0x0600670D RID: 26381 RVA: 0x00253E1C File Offset: 0x0025201C
	private static void OnAuthenticatedLocal(Connection connection)
	{
		if (!ConVar.Server.strictauth_eac && connection.authStatusEAC == string.Empty)
		{
			connection.authStatusEAC = "ok";
		}
		global::EACServer.connection2status[connection] = AntiCheatCommonClientAuthStatus.LocalAuthComplete;
	}

	// Token: 0x0600670E RID: 26382 RVA: 0x00253E50 File Offset: 0x00252050
	private static void OnAuthenticatedRemote(Connection connection)
	{
		if (ConVar.Server.strictauth_eac && connection.authStatusEAC == string.Empty)
		{
			connection.authStatusEAC = "ok";
		}
		global::EACServer.connection2status[connection] = AntiCheatCommonClientAuthStatus.RemoteAuthComplete;
	}

	// Token: 0x0600670F RID: 26383 RVA: 0x00253E84 File Offset: 0x00252084
	private static void OnVerifyIdToken(ref VerifyIdTokenCallbackInfo data)
	{
		if (!ConVar.Server.anticheattoken)
		{
			Debug.LogWarning("[EAC] Verify ID token skipped: server.anticheattoken == false");
			return;
		}
		IntPtr client = (IntPtr)data.ClientData;
		Connection connection = global::EACServer.GetConnection(client);
		if (connection == null)
		{
			Debug.LogError("[EAC] Verify ID token for invalid client: " + client.ToString());
			return;
		}
		if (connection.IsDevelopmentBuild())
		{
			Debug.LogWarning("[EAC] Verify ID token skipped for unprotected client: " + connection.ToString());
			return;
		}
		if (data.ResultCode != Result.Success)
		{
			string text = "Verify ID token " + data.ResultCode.ToString();
			Debug.Log(string.Format("[EAC] Kicking {0} / {1} ({2})", connection.userid, connection.username, text));
			connection.authStatusEAC = "eactoken";
			Network.Net.sv.Kick(connection, "EAC: " + text, false);
			return;
		}
		string text2 = data.AccountId.ToString();
		string text3 = connection.userid.ToString();
		if (text2 != text3)
		{
			string text4 = "Verify ID token account mismatch with " + text2 + " != " + text3;
			Debug.Log(string.Format("[EAC] Kicking {0} / {1} ({2})", connection.userid, connection.username, text4));
			connection.authStatusEAC = "eactoken";
			Network.Net.sv.Kick(connection, "EAC: " + text4, false);
			return;
		}
	}

	// Token: 0x06006710 RID: 26384 RVA: 0x00253FD8 File Offset: 0x002521D8
	private static void OnClientAuthStatusChanged(ref OnClientAuthStatusChangedCallbackInfo data)
	{
		using (TimeWarning.New("AntiCheatKickPlayer", 10))
		{
			IntPtr clientHandle = data.ClientHandle;
			Connection connection = global::EACServer.GetConnection(clientHandle);
			if (connection == null)
			{
				Debug.LogError("[EAC] Status update for invalid client: " + clientHandle.ToString());
			}
			else if (data.ClientAuthStatus == AntiCheatCommonClientAuthStatus.LocalAuthComplete)
			{
				global::EACServer.OnAuthenticatedLocal(connection);
				SetClientNetworkStateOptions setClientNetworkStateOptions = new SetClientNetworkStateOptions
				{
					ClientHandle = clientHandle,
					IsNetworkActive = false
				};
				global::EACServer.Interface.SetClientNetworkState(ref setClientNetworkStateOptions);
			}
			else if (data.ClientAuthStatus == AntiCheatCommonClientAuthStatus.RemoteAuthComplete)
			{
				global::EACServer.OnAuthenticatedRemote(connection);
				IdToken token = new IdToken
				{
					ProductUserId = ProductUserId.FromString(connection.anticheatId),
					JsonWebToken = connection.anticheatToken
				};
				EOS.VerifyIdToken(clientHandle, token, new OnVerifyIdTokenCallback(global::EACServer.OnVerifyIdToken));
			}
		}
	}

	// Token: 0x06006711 RID: 26385 RVA: 0x002540CC File Offset: 0x002522CC
	private static void OnClientActionRequired(ref OnClientActionRequiredCallbackInfo data)
	{
		using (TimeWarning.New("OnClientActionRequired", 10))
		{
			IntPtr clientHandle = data.ClientHandle;
			Connection connection = global::EACServer.GetConnection(clientHandle);
			if (connection == null)
			{
				Debug.LogError("[EAC] Status update for invalid client: " + clientHandle.ToString());
			}
			else if (data.ClientAction == AntiCheatCommonClientAction.RemovePlayer)
			{
				Utf8String actionReasonDetailsString = data.ActionReasonDetailsString;
				if (connection.IsDevelopmentBuild())
				{
					Debug.LogWarning("[EAC] Remove player action skipped for unprotected client: " + connection.ToString());
				}
				else
				{
					Debug.Log(string.Format("[EAC] Kicking {0} / {1} ({2})", connection.userid, connection.username, actionReasonDetailsString));
					connection.authStatusEAC = "eac";
					Network.Net.sv.Kick(connection, "EAC: " + actionReasonDetailsString, false);
					Oxide.Core.Interface.CallHook("OnPlayerKicked", connection, actionReasonDetailsString.ToString());
					if (data.ActionReasonCode == AntiCheatCommonClientActionReason.PermanentBanned || data.ActionReasonCode == AntiCheatCommonClientActionReason.TemporaryBanned)
					{
						connection.authStatusEAC = "eacbanned";
						global::ConsoleNetwork.BroadcastToAllClients("chat.add", new object[]
						{
							2,
							0,
							"<color=#fff>SERVER</color> Kicking " + connection.username + " (banned by anticheat)"
						});
						Oxide.Core.Interface.CallHook("OnPlayerBanned", connection, actionReasonDetailsString.ToString());
						if (data.ActionReasonCode == AntiCheatCommonClientActionReason.PermanentBanned)
						{
							ConVar.Entity.DeleteBy(connection.userid);
						}
					}
					UnregisterClientOptions unregisterClientOptions = new UnregisterClientOptions
					{
						ClientHandle = clientHandle
					};
					global::EACServer.Interface.UnregisterClient(ref unregisterClientOptions);
					Connection connection2;
					global::EACServer.client2connection.TryRemove((uint)((int)clientHandle), out connection2);
					uint num;
					global::EACServer.connection2client.TryRemove(connection, out num);
					AntiCheatCommonClientAuthStatus antiCheatCommonClientAuthStatus;
					global::EACServer.connection2status.TryRemove(connection, out antiCheatCommonClientAuthStatus);
				}
			}
		}
	}

	// Token: 0x06006712 RID: 26386 RVA: 0x002542A4 File Offset: 0x002524A4
	private static void SendToClient(ref OnMessageToClientCallbackInfo data)
	{
		IntPtr clientHandle = data.ClientHandle;
		Connection connection = global::EACServer.GetConnection(clientHandle);
		if (connection == null)
		{
			Debug.LogError("[EAC] Network packet for invalid client: " + clientHandle.ToString());
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.EAC);
		netWrite.UInt32((uint)data.MessageData.Count);
		netWrite.Write(data.MessageData.Array, data.MessageData.Offset, data.MessageData.Count);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.EAC, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(connection));
	}

	// Token: 0x06006713 RID: 26387 RVA: 0x00254364 File Offset: 0x00252564
	public static void DoStartup()
	{
		if (Network.Net.sv.secure && !Application.isEditor)
		{
			global::EACServer.client2connection.Clear();
			global::EACServer.connection2client.Clear();
			global::EACServer.connection2status.Clear();
			AddNotifyClientActionRequiredOptions addNotifyClientActionRequiredOptions = default(AddNotifyClientActionRequiredOptions);
			AddNotifyClientAuthStatusChangedOptions addNotifyClientAuthStatusChangedOptions = default(AddNotifyClientAuthStatusChangedOptions);
			AddNotifyMessageToClientOptions addNotifyMessageToClientOptions = default(AddNotifyMessageToClientOptions);
			BeginSessionOptions beginSessionOptions = new BeginSessionOptions
			{
				LocalUserId = null,
				EnableGameplayData = global::EACServer.CanEnableGameplayData,
				RegisterTimeoutSeconds = 20U,
				ServerName = ConVar.Server.hostname
			};
			LogGameRoundStartOptions logGameRoundStartOptions = new LogGameRoundStartOptions
			{
				LevelName = global::World.Name
			};
			EOS.Initialize(true, ConVar.Server.anticheatid, ConVar.Server.anticheatkey, ConVar.Server.rootFolder + "/Log.EAC.txt");
			global::EACServer.Interface = EOS.Interface.GetAntiCheatServerInterface();
			global::EACServer.Interface.AddNotifyClientActionRequired(ref addNotifyClientActionRequiredOptions, null, new OnClientActionRequiredCallback(global::EACServer.OnClientActionRequired));
			global::EACServer.Interface.AddNotifyClientAuthStatusChanged(ref addNotifyClientAuthStatusChangedOptions, null, new OnClientAuthStatusChangedCallback(global::EACServer.OnClientAuthStatusChanged));
			global::EACServer.Interface.AddNotifyMessageToClient(ref addNotifyMessageToClientOptions, null, new OnMessageToClientCallback(global::EACServer.SendToClient));
			global::EACServer.Interface.BeginSession(ref beginSessionOptions);
			global::EACServer.Interface.LogGameRoundStart(ref logGameRoundStartOptions);
			return;
		}
		global::EACServer.client2connection.Clear();
		global::EACServer.connection2client.Clear();
		global::EACServer.connection2status.Clear();
	}

	// Token: 0x06006714 RID: 26388 RVA: 0x002544D4 File Offset: 0x002526D4
	public static void DoUpdate()
	{
		if (Network.Net.sv.secure && !Application.isEditor)
		{
			EOS.Tick();
		}
	}

	// Token: 0x06006715 RID: 26389 RVA: 0x002544F0 File Offset: 0x002526F0
	public static void DoShutdown()
	{
		if (Network.Net.sv.secure && !Application.isEditor)
		{
			global::EACServer.client2connection.Clear();
			global::EACServer.connection2client.Clear();
			global::EACServer.connection2status.Clear();
			if (global::EACServer.Interface != null)
			{
				Debug.Log("EasyAntiCheat Server Shutting Down");
				EndSessionOptions endSessionOptions = default(EndSessionOptions);
				global::EACServer.Interface.EndSession(ref endSessionOptions);
				global::EACServer.Interface = null;
				EOS.Shutdown();
				return;
			}
		}
		else
		{
			global::EACServer.client2connection.Clear();
			global::EACServer.connection2client.Clear();
			global::EACServer.connection2status.Clear();
		}
	}

	// Token: 0x06006716 RID: 26390 RVA: 0x00254588 File Offset: 0x00252788
	public static void OnLeaveGame(Connection connection)
	{
		if (Network.Net.sv.secure && !Application.isEditor)
		{
			if (global::EACServer.Interface != null)
			{
				IntPtr client = global::EACServer.GetClient(connection);
				if (client != IntPtr.Zero)
				{
					UnregisterClientOptions unregisterClientOptions = new UnregisterClientOptions
					{
						ClientHandle = client
					};
					global::EACServer.Interface.UnregisterClient(ref unregisterClientOptions);
					Connection connection2;
					global::EACServer.client2connection.TryRemove((uint)((int)client), out connection2);
				}
				uint num;
				global::EACServer.connection2client.TryRemove(connection, out num);
				AntiCheatCommonClientAuthStatus antiCheatCommonClientAuthStatus;
				global::EACServer.connection2status.TryRemove(connection, out antiCheatCommonClientAuthStatus);
				return;
			}
		}
		else
		{
			AntiCheatCommonClientAuthStatus antiCheatCommonClientAuthStatus;
			global::EACServer.connection2status.TryRemove(connection, out antiCheatCommonClientAuthStatus);
		}
	}

	// Token: 0x06006717 RID: 26391 RVA: 0x00254628 File Offset: 0x00252828
	public static void OnJoinGame(Connection connection)
	{
		if (Network.Net.sv.secure && !Application.isEditor)
		{
			if (global::EACServer.Interface != null)
			{
				IntPtr intPtr = global::EACServer.GenerateCompatibilityClient();
				if (intPtr == IntPtr.Zero)
				{
					Debug.LogError("[EAC] GenerateCompatibilityClient returned invalid client: " + intPtr.ToString());
					return;
				}
				RegisterClientOptions registerClientOptions = new RegisterClientOptions
				{
					ClientHandle = intPtr,
					UserId = ProductUserId.FromString(connection.anticheatId),
					IpAddress = connection.IPAddressWithoutPort(),
					ClientType = (connection.IsDevelopmentBuild() ? AntiCheatCommonClientType.UnprotectedClient : AntiCheatCommonClientType.ProtectedClient),
					ClientPlatform = ((connection.os == "windows") ? AntiCheatCommonClientPlatform.Windows : ((connection.os == "linux") ? AntiCheatCommonClientPlatform.Linux : ((connection.os == "mac") ? AntiCheatCommonClientPlatform.Mac : AntiCheatCommonClientPlatform.Unknown)))
				};
				if (registerClientOptions.ClientType == AntiCheatCommonClientType.UnprotectedClient)
				{
					Debug.LogWarning("[EAC] Joining game as unprotected client: " + connection.ToString());
				}
				SetClientDetailsOptions setClientDetailsOptions = new SetClientDetailsOptions
				{
					ClientHandle = intPtr,
					ClientFlags = ((connection.authLevel > 0U) ? AntiCheatCommonClientFlags.Admin : AntiCheatCommonClientFlags.None)
				};
				global::EACServer.Interface.RegisterClient(ref registerClientOptions);
				global::EACServer.Interface.SetClientDetails(ref setClientDetailsOptions);
				global::EACServer.client2connection.TryAdd((uint)((int)intPtr), connection);
				global::EACServer.connection2client.TryAdd(connection, (uint)((int)intPtr));
				global::EACServer.connection2status.TryAdd(connection, AntiCheatCommonClientAuthStatus.Invalid);
				return;
			}
		}
		else
		{
			global::EACServer.connection2status.TryAdd(connection, AntiCheatCommonClientAuthStatus.Invalid);
			global::EACServer.OnAuthenticatedLocal(connection);
			global::EACServer.OnAuthenticatedRemote(connection);
		}
	}

	// Token: 0x06006718 RID: 26392 RVA: 0x002547C8 File Offset: 0x002529C8
	public static void OnStartLoading(Connection connection)
	{
		if (global::EACServer.Interface != null)
		{
			IntPtr client = global::EACServer.GetClient(connection);
			if (client != IntPtr.Zero)
			{
				SetClientNetworkStateOptions setClientNetworkStateOptions = new SetClientNetworkStateOptions
				{
					ClientHandle = client,
					IsNetworkActive = false
				};
				global::EACServer.Interface.SetClientNetworkState(ref setClientNetworkStateOptions);
			}
		}
	}

	// Token: 0x06006719 RID: 26393 RVA: 0x00254820 File Offset: 0x00252A20
	public static void OnFinishLoading(Connection connection)
	{
		if (global::EACServer.Interface != null)
		{
			IntPtr client = global::EACServer.GetClient(connection);
			if (client != IntPtr.Zero)
			{
				SetClientNetworkStateOptions setClientNetworkStateOptions = new SetClientNetworkStateOptions
				{
					ClientHandle = client,
					IsNetworkActive = true
				};
				global::EACServer.Interface.SetClientNetworkState(ref setClientNetworkStateOptions);
			}
		}
	}

	// Token: 0x0600671A RID: 26394 RVA: 0x00254878 File Offset: 0x00252A78
	public static void OnMessageReceived(Message message)
	{
		IntPtr client = global::EACServer.GetClient(message.connection);
		if (client == IntPtr.Zero)
		{
			Debug.LogError("EAC network packet from invalid connection: " + message.connection.userid.ToString());
			return;
		}
		byte[] array;
		int count;
		if (!message.read.TemporaryBytesWithSize(out array, out count))
		{
			return;
		}
		ReceiveMessageFromClientOptions receiveMessageFromClientOptions = new ReceiveMessageFromClientOptions
		{
			ClientHandle = client,
			Data = new ArraySegment<byte>(array, 0, count)
		};
		global::EACServer.Interface.ReceiveMessageFromClient(ref receiveMessageFromClientOptions);
	}

	// Token: 0x0600671B RID: 26395 RVA: 0x00254900 File Offset: 0x00252B00
	public static void LogPlayerUseWeapon(global::BasePlayer player, global::BaseProjectile weapon)
	{
		if (global::EACServer.CanSendAnalytics && player.net.connection != null)
		{
			using (TimeWarning.New("EAC.LogPlayerShooting", 0))
			{
				Vector3 networkPosition = player.GetNetworkPosition();
				Quaternion networkRotation = player.GetNetworkRotation();
				global::Item item = weapon.GetItem();
				string other = (item != null) ? item.info.shortname : "unknown";
				LogPlayerUseWeaponOptions logPlayerUseWeaponOptions = default(LogPlayerUseWeaponOptions);
				logPlayerUseWeaponOptions.UseWeaponData = new LogPlayerUseWeaponData?(new LogPlayerUseWeaponData
				{
					PlayerHandle = global::EACServer.GetClient(player.net.connection),
					PlayerPosition = new Vec3f?(new Vec3f
					{
						x = networkPosition.x,
						y = networkPosition.y,
						z = networkPosition.z
					}),
					PlayerViewRotation = new Quat?(new Quat
					{
						w = networkRotation.w,
						x = networkRotation.x,
						y = networkRotation.y,
						z = networkRotation.z
					}),
					WeaponName = other
				});
				global::EACServer.Interface.LogPlayerUseWeapon(ref logPlayerUseWeaponOptions);
			}
		}
	}

	// Token: 0x0600671C RID: 26396 RVA: 0x00254A60 File Offset: 0x00252C60
	public static void LogPlayerSpawn(global::BasePlayer player)
	{
		if (global::EACServer.CanSendAnalytics && player.net.connection != null)
		{
			using (TimeWarning.New("EAC.LogPlayerSpawn", 0))
			{
				LogPlayerSpawnOptions logPlayerSpawnOptions = default(LogPlayerSpawnOptions);
				logPlayerSpawnOptions.SpawnedPlayerHandle = global::EACServer.GetClient(player.net.connection);
				global::EACServer.Interface.LogPlayerSpawn(ref logPlayerSpawnOptions);
			}
		}
	}

	// Token: 0x0600671D RID: 26397 RVA: 0x00254AD8 File Offset: 0x00252CD8
	public static void LogPlayerDespawn(global::BasePlayer player)
	{
		if (global::EACServer.CanSendAnalytics && player.net.connection != null)
		{
			using (TimeWarning.New("EAC.LogPlayerDespawn", 0))
			{
				LogPlayerDespawnOptions logPlayerDespawnOptions = default(LogPlayerDespawnOptions);
				logPlayerDespawnOptions.DespawnedPlayerHandle = global::EACServer.GetClient(player.net.connection);
				global::EACServer.Interface.LogPlayerDespawn(ref logPlayerDespawnOptions);
			}
		}
	}

	// Token: 0x0600671E RID: 26398 RVA: 0x00254B50 File Offset: 0x00252D50
	public static void LogPlayerTakeDamage(global::BasePlayer player, global::HitInfo info, bool wasWounded)
	{
		if (global::EACServer.CanSendAnalytics && info.Initiator != null && info.Initiator is global::BasePlayer)
		{
			global::BasePlayer basePlayer = info.Initiator.ToPlayer();
			if (player.net.connection != null && basePlayer.net.connection != null)
			{
				using (TimeWarning.New("EAC.LogPlayerTakeDamage", 0))
				{
					LogPlayerTakeDamageOptions logPlayerTakeDamageOptions = default(LogPlayerTakeDamageOptions);
					LogPlayerUseWeaponData value = default(LogPlayerUseWeaponData);
					logPlayerTakeDamageOptions.AttackerPlayerHandle = global::EACServer.GetClient(basePlayer.net.connection);
					logPlayerTakeDamageOptions.VictimPlayerHandle = global::EACServer.GetClient(player.net.connection);
					logPlayerTakeDamageOptions.DamageTaken = info.damageTypes.Total();
					logPlayerTakeDamageOptions.DamagePosition = new Vec3f?(new Vec3f
					{
						x = info.HitPositionWorld.x,
						y = info.HitPositionWorld.y,
						z = info.HitPositionWorld.z
					});
					logPlayerTakeDamageOptions.IsCriticalHit = info.isHeadshot;
					if (player.IsDead())
					{
						logPlayerTakeDamageOptions.DamageResult = (wasWounded ? AntiCheatCommonPlayerTakeDamageResult.DownedToEliminated : AntiCheatCommonPlayerTakeDamageResult.NormalToEliminated);
					}
					else if (player.IsWounded())
					{
						logPlayerTakeDamageOptions.DamageResult = AntiCheatCommonPlayerTakeDamageResult.NormalToDowned;
					}
					if (info.Weapon != null)
					{
						global::Item item = info.Weapon.GetItem();
						if (item != null)
						{
							value.WeaponName = item.info.shortname;
						}
						else
						{
							value.WeaponName = "unknown";
						}
					}
					else
					{
						value.WeaponName = "unknown";
					}
					Vector3 position = basePlayer.eyes.position;
					Quaternion rotation = basePlayer.eyes.rotation;
					Vector3 position2 = player.eyes.position;
					Quaternion rotation2 = player.eyes.rotation;
					logPlayerTakeDamageOptions.AttackerPlayerPosition = new Vec3f?(new Vec3f
					{
						x = position.x,
						y = position.y,
						z = position.z
					});
					logPlayerTakeDamageOptions.AttackerPlayerViewRotation = new Quat?(new Quat
					{
						w = rotation.w,
						x = rotation.x,
						y = rotation.y,
						z = rotation.z
					});
					logPlayerTakeDamageOptions.VictimPlayerPosition = new Vec3f?(new Vec3f
					{
						x = position2.x,
						y = position2.y,
						z = position2.z
					});
					logPlayerTakeDamageOptions.VictimPlayerViewRotation = new Quat?(new Quat
					{
						w = rotation2.w,
						x = rotation2.x,
						y = rotation2.y,
						z = rotation2.z
					});
					logPlayerTakeDamageOptions.PlayerUseWeaponData = new LogPlayerUseWeaponData?(value);
					global::EACServer.Interface.LogPlayerTakeDamage(ref logPlayerTakeDamageOptions);
				}
			}
		}
	}

	// Token: 0x0600671F RID: 26399 RVA: 0x00254E80 File Offset: 0x00253080
	internal static void LogPlayerTick(Networkable playerNet, in global::BasePlayer.CachedState tickState)
	{
		if (global::EACServer.CanSendAnalytics && playerNet != null && playerNet.connection != null)
		{
			using (TimeWarning.New("EAC.LogPlayerTick", 0))
			{
				LogPlayerTickOptions logPlayerTickOptions = default(LogPlayerTickOptions);
				logPlayerTickOptions.PlayerHandle = global::EACServer.GetClient(playerNet.connection);
				Vector3 center = tickState.Center;
				logPlayerTickOptions.PlayerPosition = new Vec3f?(new Vec3f
				{
					x = center.x,
					y = center.y,
					z = center.z
				});
				Vector3 eyePos = tickState.EyePos;
				logPlayerTickOptions.PlayerViewPosition = new Vec3f?(new Vec3f
				{
					x = eyePos.x,
					y = eyePos.y,
					z = eyePos.z
				});
				Quaternion eyeRot = tickState.EyeRot;
				logPlayerTickOptions.PlayerViewRotation = new Quat?(new Quat
				{
					w = eyeRot.w,
					x = eyeRot.x,
					y = eyeRot.y,
					z = eyeRot.z
				});
				logPlayerTickOptions.PlayerHealth = tickState.Health;
				if (tickState.IsDucking)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Crouching;
				}
				if (tickState.IsMounted)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Mounted;
				}
				if (tickState.IsCrawling)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Prone;
				}
				if (tickState.IsSwimming)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Swimming;
				}
				if (!tickState.IsOnGround)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Falling;
				}
				if (tickState.IsOnLadder)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.OnLadder;
				}
				if (tickState.IsFlying)
				{
					logPlayerTickOptions.PlayerMovementState |= AntiCheatCommonPlayerMovementState.Flying;
				}
				global::EACServer.Interface.LogPlayerTick(ref logPlayerTickOptions);
			}
		}
	}

	// Token: 0x06006720 RID: 26400 RVA: 0x00255090 File Offset: 0x00253290
	public static void LogPlayerRevive(global::BasePlayer source, global::BasePlayer target)
	{
		if (global::EACServer.CanSendAnalytics && target.net.connection != null && source != null && source.net.connection != null)
		{
			using (TimeWarning.New("EAC.LogPlayerRevive", 0))
			{
				LogPlayerReviveOptions logPlayerReviveOptions = default(LogPlayerReviveOptions);
				logPlayerReviveOptions.RevivedPlayerHandle = global::EACServer.GetClient(target.net.connection);
				logPlayerReviveOptions.ReviverPlayerHandle = global::EACServer.GetClient(source.net.connection);
				global::EACServer.Interface.LogPlayerRevive(ref logPlayerReviveOptions);
			}
		}
	}

	// Token: 0x06006721 RID: 26401 RVA: 0x00255134 File Offset: 0x00253334
	public static void SendPlayerBehaviorReport(global::BasePlayer reporter, PlayerReportsCategory reportCategory, string reportedID, string reportText)
	{
		if (global::EACServer.CanSendReports)
		{
			SendPlayerBehaviorReportOptions sendPlayerBehaviorReportOptions = new SendPlayerBehaviorReportOptions
			{
				ReportedUserId = ProductUserId.FromString(reportedID),
				ReporterUserId = ProductUserId.FromString(reporter.UserIDString),
				Category = reportCategory,
				Message = reportText
			};
			global::EACServer.Reports.SendPlayerBehaviorReport(ref sendPlayerBehaviorReportOptions, null, null);
		}
	}

	// Token: 0x06006722 RID: 26402 RVA: 0x002551A0 File Offset: 0x002533A0
	public static void SendPlayerBehaviorReport(PlayerReportsCategory reportCategory, string reportedID, string reportText)
	{
		if (global::EACServer.CanSendReports)
		{
			SendPlayerBehaviorReportOptions sendPlayerBehaviorReportOptions = new SendPlayerBehaviorReportOptions
			{
				ReportedUserId = ProductUserId.FromString(reportedID),
				Category = reportCategory,
				Message = reportText
			};
			global::EACServer.Reports.SendPlayerBehaviorReport(ref sendPlayerBehaviorReportOptions, null, null);
		}
	}

	// Token: 0x04005725 RID: 22309
	private static AntiCheatServerInterface Interface = null;

	// Token: 0x04005726 RID: 22310
	private static ReportsInterface Reports = null;

	// Token: 0x04005727 RID: 22311
	private static ConcurrentDictionary<uint, Connection> client2connection = new ConcurrentDictionary<uint, Connection>();

	// Token: 0x04005728 RID: 22312
	private static ConcurrentDictionary<Connection, uint> connection2client = new ConcurrentDictionary<Connection, uint>();

	// Token: 0x04005729 RID: 22313
	private static ConcurrentDictionary<Connection, AntiCheatCommonClientAuthStatus> connection2status = new ConcurrentDictionary<Connection, AntiCheatCommonClientAuthStatus>();

	// Token: 0x0400572A RID: 22314
	private static uint clientHandleCounter = 0U;
}
