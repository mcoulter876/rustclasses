using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;

// Token: 0x02000F45 RID: 3909
public static class Auth_Steam
{
	// Token: 0x060066D1 RID: 26321 RVA: 0x00252B90 File Offset: 0x00250D90
	public static IEnumerator Run(Connection connection)
	{
		connection.authStatusSteam = string.Empty;
		if (!connection.active)
		{
			yield break;
		}
		if (connection.rejected)
		{
			yield break;
		}
		if (!PlatformService.Instance.BeginPlayerSession(connection.userid, connection.token))
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth Failed", null);
			yield break;
		}
		global::Auth_Steam.waitingList.Add(connection);
		Stopwatch timeout = Stopwatch.StartNew();
		while (timeout.Elapsed.TotalSeconds < 30.0 && connection.active && !(connection.authStatusSteam != string.Empty))
		{
			yield return null;
		}
		global::Auth_Steam.waitingList.Remove(connection);
		if (!connection.active)
		{
			yield break;
		}
		if (connection.authStatusSteam.Length == 0)
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth Timeout: No auth response", null);
			PlatformService.Instance.EndPlayerSession(connection.userid);
			yield break;
		}
		if (connection.authStatusSteam == "banned")
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth: " + connection.authStatusSteam, null);
			PlatformService.Instance.EndPlayerSession(connection.userid);
			yield break;
		}
		if (connection.authStatusSteam == "gamebanned")
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth: " + connection.authStatusSteam, null);
			PlatformService.Instance.EndPlayerSession(connection.userid);
			yield break;
		}
		if (connection.authStatusSteam == "vacbanned")
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth: " + connection.authStatusSteam, null);
			PlatformService.Instance.EndPlayerSession(connection.userid);
			yield break;
		}
		if (connection.authStatusSteam != "ok")
		{
			global::ConnectionAuth.Reject(connection, "Steam Auth Failed", "Steam Auth Error: " + connection.authStatusSteam);
			PlatformService.Instance.EndPlayerSession(connection.userid);
			yield break;
		}
		string userName = ConVar.Server.censorplayerlist ? RandomUsernames.Get(connection.userid + (ulong)((long)UnityEngine.Random.Range(0, 100000))) : connection.username;
		PlatformService.Instance.UpdatePlayerSession(connection.userid, userName);
		yield break;
	}

	// Token: 0x060066D2 RID: 26322 RVA: 0x00252BA0 File Offset: 0x00250DA0
	public static bool ValidateConnecting(ulong steamid, ulong ownerSteamID, AuthResponse response)
	{
		Connection connection = global::Auth_Steam.waitingList.Find((Connection x) => x.userid == steamid);
		if (connection == null)
		{
			return false;
		}
		connection.ownerid = ownerSteamID;
		if (global::ServerUsers.Is(ownerSteamID, global::ServerUsers.UserGroup.Banned) || global::ServerUsers.Is(steamid, global::ServerUsers.UserGroup.Banned))
		{
			connection.authStatusSteam = "banned";
			return true;
		}
		if (response == AuthResponse.OK)
		{
			connection.authStatusSteam = "ok";
			return true;
		}
		if (response == AuthResponse.VACBanned)
		{
			connection.authStatusSteam = "vacbanned";
			return true;
		}
		if (response == AuthResponse.PublisherBanned)
		{
			connection.authStatusSteam = "gamebanned";
			return true;
		}
		if (response == AuthResponse.TimedOut && !ConVar.Server.strictauth_steam && connection.authLevel == 0U && connection.os != "editor")
		{
			UnityEngine.Debug.LogWarning(string.Concat(new string[]
			{
				"Steam Auth Timeout: AuthResponse.TimedOut for ",
				steamid.ToString(),
				" / ",
				ownerSteamID.ToString(),
				" - bypassing since strictauth_steam is false"
			}));
			connection.authStatusSteam = "ok";
			return true;
		}
		connection.authStatusSteam = response.ToString();
		return true;
	}

	// Token: 0x04005710 RID: 22288
	internal static List<Connection> waitingList = new List<Connection>();
}
