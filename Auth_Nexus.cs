using System;
using System.Collections;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using Network;
using UnityEngine;

// Token: 0x02000F3E RID: 3902
public static class Auth_Nexus
{
	// Token: 0x060066BB RID: 26299 RVA: 0x00252404 File Offset: 0x00250604
	public static IEnumerator Run(Connection connection)
	{
		global::Auth_Nexus.<>c__DisplayClass0_0 CS$<>8__locals1 = new global::Auth_Nexus.<>c__DisplayClass0_0();
		CS$<>8__locals1.connection = connection;
		CS$<>8__locals1.connection.authStatusNexus = string.Empty;
		if (!CS$<>8__locals1.connection.active)
		{
			yield break;
		}
		if (CS$<>8__locals1.connection.rejected)
		{
			yield break;
		}
		if (!global::NexusServer.Started)
		{
			CS$<>8__locals1.connection.authStatusNexus = "ok";
			yield break;
		}
		CS$<>8__locals1.loginTask = global::NexusServer.Login(CS$<>8__locals1.connection.userid);
		yield return new WaitUntil(() => CS$<>8__locals1.loginTask.IsCompleted);
		if (CS$<>8__locals1.loginTask.IsFaulted || CS$<>8__locals1.loginTask.IsCanceled)
		{
			CS$<>8__locals1.<Run>g__Reject|1("Nexus login failure");
			if (CS$<>8__locals1.loginTask.Exception != null)
			{
				Debug.LogException(CS$<>8__locals1.loginTask.Exception);
			}
			CS$<>8__locals1.connection.authStatusNexus = "nexus_login_fail";
			yield break;
		}
		NexusLoginResult result = CS$<>8__locals1.loginTask.Result;
		if (result.IsRedirect)
		{
			string text;
			if (result.AssignedZoneKey == null)
			{
				text = null;
			}
			else
			{
				NexusZoneDetails nexusZoneDetails = global::NexusServer.FindZone(result.AssignedZoneKey);
				text = ((nexusZoneDetails != null) ? nexusZoneDetails.ConnectionProtocol() : null);
			}
			string text2 = text;
			global::ConsoleNetwork.SendClientCommandImmediate(CS$<>8__locals1.connection, "nexus.redirect", new object[]
			{
				result.RedirectIpAddress,
				result.RedirectGamePort,
				text2 ?? ""
			});
			CS$<>8__locals1.<Run>g__Reject|1("Redirecting to another zone...");
			CS$<>8__locals1.connection.authStatusNexus = "nexus_login_redirect";
			yield break;
		}
		if (result.AssignedZoneKey == null)
		{
			global::Auth_Nexus.<>c__DisplayClass0_1 CS$<>8__locals2 = new global::Auth_Nexus.<>c__DisplayClass0_1();
			string spawnZoneKey;
			NexusZoneDetails spawnZone;
			try
			{
				spawnZoneKey = global::ZoneController.Instance.ChooseSpawnZone(CS$<>8__locals1.connection.userid, false);
				if (string.IsNullOrWhiteSpace(spawnZoneKey))
				{
					throw new Exception("ZoneController did not choose a spawn zone (returned '" + (spawnZoneKey ?? "<null>") + "')");
				}
				spawnZone = global::NexusServer.FindZone(spawnZoneKey);
				if (spawnZone == null)
				{
					throw new Exception("ZoneController picked a spawn zone which we don't know about (" + spawnZoneKey + ")");
				}
			}
			catch (Exception exception)
			{
				CS$<>8__locals1.<Run>g__Reject|1("Nexus spawn - exception while choosing spawn zone");
				Debug.LogException(exception);
				CS$<>8__locals1.connection.authStatusNexus = "nexus_zone_pick_fail";
				yield break;
			}
			CS$<>8__locals2.assignTask = global::NexusServer.AssignInitialZone(CS$<>8__locals1.connection.userid, spawnZoneKey);
			yield return new WaitUntil(() => CS$<>8__locals2.assignTask.IsCompleted);
			if (CS$<>8__locals2.assignTask.IsFaulted || CS$<>8__locals2.assignTask.IsCanceled)
			{
				CS$<>8__locals1.<Run>g__Reject|1("Nexus spawn - exception while registering transfer to spawn zone");
				if (CS$<>8__locals2.assignTask.Exception != null)
				{
					Debug.LogException(CS$<>8__locals2.assignTask.Exception);
				}
				CS$<>8__locals1.connection.authStatusNexus = "nexus_zone_transfer_fail";
				yield break;
			}
			if (spawnZoneKey != global::NexusServer.ZoneKey)
			{
				global::ConsoleNetwork.SendClientCommandImmediate(CS$<>8__locals1.connection, "nexus.redirect", new object[]
				{
					spawnZone.IpAddress,
					spawnZone.GamePort,
					spawnZone.ConnectionProtocol()
				});
				CS$<>8__locals1.<Run>g__Reject|1("Redirecting to another zone...");
				CS$<>8__locals1.connection.authStatusNexus = "nexus_zone_redirect";
				yield break;
			}
			CS$<>8__locals2 = null;
			spawnZoneKey = null;
			spawnZone = null;
		}
		NexusPlayer nexusPlayer;
		if (global::NexusServer.TryGetPlayer(CS$<>8__locals1.connection.userid, out nexusPlayer))
		{
			Variable variable;
			if (!nexusPlayer.TryGetVariable("appKey", out variable) || variable.Type != VariableType.String || string.IsNullOrWhiteSpace(variable.GetAsString()))
			{
				nexusPlayer.SetVariable("appKey", Guid.NewGuid().ToString("N"), false, false);
			}
		}
		else
		{
			Debug.LogWarning(string.Format("Couldn't find NexusPlayer for {0}, skipping setting up their app key", CS$<>8__locals1.connection.userid));
		}
		CS$<>8__locals1.connection.authStatusNexus = "ok";
		yield break;
	}
}
