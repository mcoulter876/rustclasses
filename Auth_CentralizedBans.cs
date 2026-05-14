using System;
using System.Collections;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch.Extend;
using Facepunch.Math;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000F38 RID: 3896
public static class Auth_CentralizedBans
{
	// Token: 0x060066A9 RID: 26281 RVA: 0x00251DF0 File Offset: 0x0024FFF0
	public static IEnumerator Run(Connection connection)
	{
		UnityWebRequest userRequest;
		for (;;)
		{
			object obj = Interface.CallHook("OnCentralizedBanCheck", this.connection);
			if (obj != null)
			{
				break;
			}
			int num;
			switch (num)
			{
			case 0:
				connection.authStatusCentralizedBans = string.Empty;
				if (!connection.active)
				{
					goto Block_2;
				}
				if (connection.rejected)
				{
					goto Block_3;
				}
				if (string.IsNullOrWhiteSpace(ConVar.Server.bansServerEndpoint) || !ConVar.Server.bansServerEndpoint.StartsWith("http"))
				{
					goto IL_84;
				}
				if (!ConVar.Server.bansServerEndpoint.EndsWith("/") && !ConVar.Server.bansServerEndpoint.EndsWith("="))
				{
					ConVar.Server.bansServerEndpoint += "/";
				}
				if (connection.ownerid != 0UL && connection.ownerid != connection.userid)
				{
					string uri = ConVar.Server.bansServerEndpoint + connection.ownerid.ToString();
					UnityWebRequest ownerRequest = UnityWebRequest.Get(uri);
					ownerRequest.timeout = ConVar.Server.bansServerTimeout;
					yield return ownerRequest.SendWebRequest();
					continue;
				}
				goto IL_186;
			case 1:
			{
				UnityWebRequest ownerRequest;
				if (global::Auth_CentralizedBans.CheckIfPlayerBanned(connection.ownerid, connection, ownerRequest))
				{
					goto Block_9;
				}
				ownerRequest = null;
				goto IL_186;
			}
			case 2:
				goto IL_1D7;
			}
			goto Block_1;
			IL_186:
			string uri2 = ConVar.Server.bansServerEndpoint + connection.userid.ToString();
			userRequest = UnityWebRequest.Get(uri2);
			userRequest.timeout = ConVar.Server.bansServerTimeout;
			yield return userRequest.SendWebRequest();
		}
		yield break;
		Block_1:
		yield break;
		Block_2:
		yield break;
		Block_3:
		yield break;
		IL_84:
		connection.authStatusCentralizedBans = "ok";
		yield break;
		Block_9:
		connection.authStatusCentralizedBans = "banned_account_owner";
		yield break;
		IL_1D7:
		if (global::Auth_CentralizedBans.CheckIfPlayerBanned(connection.userid, connection, userRequest))
		{
			connection.authStatusCentralizedBans = "banned_account_player";
			yield break;
		}
		connection.authStatusCentralizedBans = "ok";
		yield break;
	}

	// Token: 0x060066AA RID: 26282 RVA: 0x00251E00 File Offset: 0x00250000
	private static bool CheckIfPlayerBanned(ulong steamId, Connection connection, UnityWebRequest request)
	{
		global::Auth_CentralizedBans.<>c__DisplayClass2_0 CS$<>8__locals1;
		CS$<>8__locals1.connection = connection;
		if (request.isNetworkError)
		{
			Debug.LogError("Failed to check centralized bans due to a network error (" + request.error + ")");
			if (ConVar.Server.bansServerFailureMode == 1)
			{
				global::Auth_CentralizedBans.<CheckIfPlayerBanned>g__Reject|2_0("Centralized Ban Error: Network Error", ref CS$<>8__locals1);
				return true;
			}
			return false;
		}
		else
		{
			if (request.responseCode == 404L)
			{
				return false;
			}
			if (!request.isHttpError)
			{
				bool result;
				try
				{
					global::Auth_CentralizedBans.payloadData.steamId = 0UL;
					global::Auth_CentralizedBans.payloadData.reason = null;
					global::Auth_CentralizedBans.payloadData.expiryDate = 0L;
					global::Auth_CentralizedBans.payloadData.isMute = false;
					JsonUtility.FromJsonOverwrite(request.downloadHandler.text, global::Auth_CentralizedBans.payloadData);
					if (global::Auth_CentralizedBans.payloadData.expiryDate > 0L && (long)Epoch.Current >= global::Auth_CentralizedBans.payloadData.expiryDate)
					{
						result = false;
					}
					else if (global::Auth_CentralizedBans.payloadData.steamId != steamId)
					{
						Debug.LogError(string.Format("Failed to check centralized bans due to SteamID mismatch (expected {0}, got {1})", steamId, global::Auth_CentralizedBans.payloadData.steamId));
						if (ConVar.Server.bansServerFailureMode == 1)
						{
							global::Auth_CentralizedBans.<CheckIfPlayerBanned>g__Reject|2_0("Centralized Ban Error: SteamID Mismatch", ref CS$<>8__locals1);
							result = true;
						}
						else
						{
							result = false;
						}
					}
					else
					{
						string text = global::Auth_CentralizedBans.payloadData.reason ?? "no reason given";
						string text2 = (global::Auth_CentralizedBans.payloadData.expiryDate > 0L) ? (" for " + (global::Auth_CentralizedBans.payloadData.expiryDate - (long)Epoch.Current).FormatSecondsLong()) : "";
						if (global::Auth_CentralizedBans.payloadData.isMute)
						{
							PlayerState playerState = SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Get(steamId);
							playerState.chatMuted = true;
							if (global::Auth_CentralizedBans.payloadData.expiryDate > 0L)
							{
								playerState.chatMuteExpiryTimestamp = (double)global::Auth_CentralizedBans.payloadData.expiryDate;
							}
							else
							{
								playerState.chatMuteExpiryTimestamp = 0.0;
							}
						}
						else
						{
							global::Auth_CentralizedBans.<CheckIfPlayerBanned>g__Reject|2_0(string.Concat(new string[]
							{
								"You are banned from this server",
								text2,
								" (",
								text,
								")"
							}), ref CS$<>8__locals1);
						}
						result = true;
					}
				}
				catch (Exception exception)
				{
					Debug.LogError("Failed to check centralized bans due to a malformed response: " + request.downloadHandler.text);
					Debug.LogException(exception);
					if (ConVar.Server.bansServerFailureMode == 1)
					{
						global::Auth_CentralizedBans.<CheckIfPlayerBanned>g__Reject|2_0("Centralized Ban Error: Malformed Response", ref CS$<>8__locals1);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}
			Debug.LogError(string.Format("Failed to check centralized bans due to a server error ({0}: {1})", request.responseCode, request.error));
			if (ConVar.Server.bansServerFailureMode == 1)
			{
				global::Auth_CentralizedBans.<CheckIfPlayerBanned>g__Reject|2_0("Centralized Ban Error: Server Error", ref CS$<>8__locals1);
				return true;
			}
			return false;
		}
	}

	// Token: 0x060066AC RID: 26284 RVA: 0x0025209C File Offset: 0x0025029C
	[CompilerGenerated]
	internal static void <CheckIfPlayerBanned>g__Reject|2_0(string reason, ref global::Auth_CentralizedBans.<>c__DisplayClass2_0 A_1)
	{
		global::ConnectionAuth.Reject(A_1.connection, reason, null);
		PlatformService.Instance.EndPlayerSession(A_1.connection.userid);
	}

	// Token: 0x040056F3 RID: 22259
	private static readonly global::Auth_CentralizedBans.BanPayload payloadData = new global::Auth_CentralizedBans.BanPayload();

	// Token: 0x02000F39 RID: 3897
	[JsonModel]
	private class BanPayload
	{
		// Token: 0x040056F4 RID: 22260
		public ulong steamId;

		// Token: 0x040056F5 RID: 22261
		public string reason;

		// Token: 0x040056F6 RID: 22262
		public long expiryDate;

		// Token: 0x040056F7 RID: 22263
		public bool isMute;
	}
}
