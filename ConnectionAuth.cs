using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Math;
using Facepunch.Models;
using Network;
using Newtonsoft.Json.Linq;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000F48 RID: 3912
public class ConnectionAuth : MonoBehaviour
{
	// Token: 0x060066DC RID: 26332 RVA: 0x00252FF0 File Offset: 0x002511F0
	public bool IsAuthed(ulong iSteamID)
	{
		return global::BasePlayer.FindByID(iSteamID) || SingletonComponent<global::ServerMgr>.Instance.connectionQueue.IsJoining(iSteamID) || SingletonComponent<global::ServerMgr>.Instance.connectionQueue.IsQueued(iSteamID);
	}

	// Token: 0x060066DD RID: 26333 RVA: 0x0025302C File Offset: 0x0025122C
	public static void Reject(Connection connection, string strReason, string strReasonPrivate = null)
	{
		DebugEx.Log(connection.ToString() + " Rejecting connection - " + (string.IsNullOrEmpty(strReasonPrivate) ? strReason : strReasonPrivate), StackTraceLogType.None);
		Net.sv.Kick(connection, strReason, false);
		global::ConnectionAuth.m_AuthConnection.Remove(connection);
	}

	// Token: 0x060066DE RID: 26334 RVA: 0x0025306C File Offset: 0x0025126C
	public static void OnDisconnect(Connection connection)
	{
		global::ConnectionAuth.m_AuthConnection.Remove(connection);
	}

	// Token: 0x060066DF RID: 26335 RVA: 0x0025307C File Offset: 0x0025127C
	public void Approve(Connection connection)
	{
		global::ConnectionAuth.m_AuthConnection.Remove(connection);
		SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Join(connection);
	}

	// Token: 0x060066E0 RID: 26336 RVA: 0x0025309C File Offset: 0x0025129C
	public void OnNewConnection(Connection connection)
	{
		connection.connected = false;
		if (connection.token == null || connection.token.Length < 32)
		{
			global::ConnectionAuth.Reject(connection, "Invalid Token", null);
			return;
		}
		if (connection.userid == 0UL)
		{
			global::ConnectionAuth.Reject(connection, "Invalid SteamID", null);
			return;
		}
		if (connection.protocol != 2621U)
		{
			if (!global::DeveloperList.Contains(connection.userid))
			{
				global::ConnectionAuth.Reject(connection, "Incompatible Version", null);
				return;
			}
			DebugEx.Log("Not kicking " + connection.userid.ToString() + " for incompatible protocol (is a developer)", StackTraceLogType.None);
		}
		if (global::ServerUsers.Is(connection.userid, global::ServerUsers.UserGroup.Banned))
		{
			global::ServerUsers.User user = global::ServerUsers.Get(connection.userid);
			string text = ((user != null) ? user.notes : null) ?? "no reason given";
			string text2 = (user != null && user.expiry > 0L) ? (" for " + (user.expiry - (long)Epoch.Current).FormatSecondsLong()) : "";
			global::ConnectionAuth.Reject(connection, string.Concat(new string[]
			{
				"You are banned from this server",
				text2,
				" (",
				text,
				")"
			}), null);
			return;
		}
		if (global::ServerUsers.Is(connection.userid, global::ServerUsers.UserGroup.Moderator))
		{
			DebugEx.Log(connection.ToString() + " has auth level 1", StackTraceLogType.None);
			connection.authLevel = 1U;
		}
		if (global::ServerUsers.Is(connection.userid, global::ServerUsers.UserGroup.Owner))
		{
			DebugEx.Log(connection.ToString() + " has auth level 2", StackTraceLogType.None);
			connection.authLevel = 2U;
		}
		if (global::DeveloperList.Contains(connection.userid))
		{
			DebugEx.Log(connection.ToString() + " is a developer", StackTraceLogType.None);
			connection.authLevel = 3U;
		}
		if (Interface.CallHook("IOnUserApprove", connection) != null)
		{
			return;
		}
		global::ConnectionAuth.m_AuthConnection.Add(connection);
		base.StartCoroutine(this.AuthorisationRoutine(connection));
	}

	// Token: 0x060066E1 RID: 26337 RVA: 0x00253270 File Offset: 0x00251470
	public IEnumerator AuthorisationRoutine(Connection connection)
	{
		yield return base.StartCoroutine(global::Auth_Steam.Run(connection));
		yield return base.StartCoroutine(global::Auth_EAC.Run(connection));
		yield return base.StartCoroutine(global::Auth_CentralizedBans.Run(connection));
		yield return base.StartCoroutine(global::Auth_Nexus.Run(connection));
		yield return base.StartCoroutine(global::Auth_PremiumServer.Run(connection));
		if (connection.rejected || !connection.active)
		{
			yield break;
		}
		if (this.IsAuthed(connection.userid))
		{
			global::ConnectionAuth.Reject(connection, "You are already connected as a player!", null);
			yield break;
		}
		if (connection.authLevel == 0U)
		{
			ValueTuple<int, int>? minClientRequirement = global::ConnectionAuth.GetMinClientRequirement();
			if (minClientRequirement != null && (connection.clientChangeset < minClientRequirement.Value.Item1 || connection.clientBuildTime < (long)minClientRequirement.Value.Item2))
			{
				global::ConnectionAuth.Reject(connection, global::ConnectionAuth.GetClientVersionMismatchMessage(), null);
				yield break;
			}
		}
		this.Approve(connection);
		yield break;
	}

	// Token: 0x060066E2 RID: 26338 RVA: 0x00253288 File Offset: 0x00251488
	[return: TupleElementNames(new string[]
	{
		"Changeset",
		"BuildTime"
	})]
	private static ValueTuple<int, int>? GetMinClientRequirement()
	{
		if (global::ConnectionAuth._sinceClientRequirementRefresh < 10f)
		{
			return global::ConnectionAuth._clientRequirementCache;
		}
		global::ConnectionAuth._sinceClientRequirementRefresh = 0f;
		global::ConnectionAuth._clientRequirementCache = null;
		try
		{
			BuildInfo buildInfo = BuildInfo.Current;
			string text;
			if (buildInfo == null)
			{
				text = null;
			}
			else
			{
				BuildInfo.ScmInfo scm = buildInfo.Scm;
				text = ((scm != null) ? scm.Branch : null);
			}
			string text2 = text ?? "";
			if (!string.IsNullOrWhiteSpace(text2))
			{
				Facepunch.Models.Manifest manifest = Facepunch.Application.Manifest;
				JObject jobject = (manifest != null) ? manifest.Metadata : null;
				JToken jtoken;
				if (jobject == null)
				{
					jtoken = null;
				}
				else
				{
					JToken jtoken2 = jobject["ClientVersions"];
					jtoken = ((jtoken2 != null) ? jtoken2[text2] : null);
				}
				JToken jtoken3 = jtoken;
				if (jtoken3 != null && jtoken3.Type == JTokenType.Object)
				{
					int item = jtoken3.Value<int>("Changeset");
					int item2 = jtoken3.Value<int>("Timestamp");
					global::ConnectionAuth._clientRequirementCache = new ValueTuple<int, int>?(new ValueTuple<int, int>(item, item2));
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			global::ConnectionAuth._clientRequirementCache = null;
		}
		return global::ConnectionAuth._clientRequirementCache;
	}

	// Token: 0x060066E3 RID: 26339 RVA: 0x00253384 File Offset: 0x00251584
	private static string GetClientVersionMismatchMessage()
	{
		if (!string.IsNullOrEmpty(global::ConnectionAuth._clientVersionMismatchMessage))
		{
			return global::ConnectionAuth._clientVersionMismatchMessage;
		}
		BuildInfo buildInfo = BuildInfo.Current;
		string text;
		if (buildInfo == null)
		{
			text = null;
		}
		else
		{
			BuildInfo.ScmInfo scm = buildInfo.Scm;
			text = ((scm != null) ? scm.Branch : null);
		}
		string text2 = text ?? "unknown";
		string a = text2.ToLowerInvariant();
		string clientVersionMismatchMessage;
		if (!(a == "release"))
		{
			if (!(a == "main"))
			{
				clientVersionMismatchMessage = "Client update required. Apply \"Rust - Staging Branch\" (" + text2 + " beta) update from Steam.";
			}
			else
			{
				clientVersionMismatchMessage = "Client update required. Apply \"Rust - Staging Branch\" update from Steam.";
			}
		}
		else
		{
			clientVersionMismatchMessage = "Client update required. Close Rust and apply update from Steam.";
		}
		global::ConnectionAuth._clientVersionMismatchMessage = clientVersionMismatchMessage;
		return global::ConnectionAuth._clientVersionMismatchMessage;
	}

	// Token: 0x04005716 RID: 22294
	[NonSerialized]
	public static List<Connection> m_AuthConnection = new List<Connection>();

	// Token: 0x04005717 RID: 22295
	private static RealTimeSince _sinceClientRequirementRefresh;

	// Token: 0x04005718 RID: 22296
	private static ValueTuple<int, int>? _clientRequirementCache;

	// Token: 0x04005719 RID: 22297
	private static string _clientVersionMismatchMessage;
}
