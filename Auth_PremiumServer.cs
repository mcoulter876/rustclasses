using System;
using System.Collections;
using System.Threading.Tasks;
using ConVar;
using Network;
using UnityEngine;

// Token: 0x02000F42 RID: 3906
public static class Auth_PremiumServer
{
	// Token: 0x060066C7 RID: 26311 RVA: 0x00252980 File Offset: 0x00250B80
	public static IEnumerator Run(Connection connection)
	{
		connection.authStatusPremiumServer = string.Empty;
		if (!connection.active)
		{
			yield break;
		}
		if (connection.rejected)
		{
			yield break;
		}
		if (!ConVar.Server.premium)
		{
			connection.authStatusPremiumServer = "ok";
			yield break;
		}
		Task<global::PremiumUtil.PremiumCheckResult> checkTask = global::PremiumUtil.CheckIfPlayerIsPremium(connection.userid);
		yield return new WaitUntil(() => checkTask.IsCompleted);
		if (checkTask.IsFaulted || checkTask.IsCanceled)
		{
			global::Auth_PremiumServer.Reject(connection, "Failed to validate premium status: Faulted/Canceled");
			if (checkTask.Exception != null)
			{
				Debug.LogException(checkTask.Exception);
			}
			connection.authStatusNexus = "premium_error";
			yield break;
		}
		if (!checkTask.Result.IsPremium)
		{
			global::Auth_PremiumServer.Reject(connection, checkTask.Result.FailReason ?? "Failed to validate premium status: Unknown Fail Reason");
			connection.authStatusPremiumServer = "account_not_premium";
			yield break;
		}
		connection.authStatusPremiumServer = "ok";
		connection.lastPremiumCheckTime = UnityEngine.Time.realtimeSinceStartupAsDouble;
		yield break;
	}

	// Token: 0x060066C8 RID: 26312 RVA: 0x00252990 File Offset: 0x00250B90
	private static void Reject(Connection connection, string reason)
	{
		global::ConnectionAuth.Reject(connection, reason, null);
		PlatformService.Instance.EndPlayerSession(connection.userid);
	}
}
