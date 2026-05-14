using System;
using Development.Attributes;
using Facepunch;

// Token: 0x02000FCD RID: 4045
[Development.Attributes.ResetStaticFields]
public static class NameHelper
{
	// Token: 0x060069A3 RID: 27043 RVA: 0x00267854 File Offset: 0x00265A54
	public static string FilterGenericName(string name)
	{
		return name;
	}

	// Token: 0x060069A4 RID: 27044 RVA: 0x00267858 File Offset: 0x00265A58
	public static string Get(ulong userId, string name, bool isClient = true, bool forceFriendly = false)
	{
		return name;
	}

	// Token: 0x060069A5 RID: 27045 RVA: 0x0026785C File Offset: 0x00265A5C
	public static string Get(IPlayerInfo playerInfo, bool isClient = true)
	{
		return global::NameHelper.Get(playerInfo.UserId, playerInfo.UserName, isClient, false);
	}

	// Token: 0x060069A6 RID: 27046 RVA: 0x00267874 File Offset: 0x00265A74
	public static string GetPlayerNameStreamSafe(global::BasePlayer from, global::BasePlayer target)
	{
		if (from == null || target == null)
		{
			return string.Empty;
		}
		if (!from.net.connection.info.GetBool("global.streamermode", false))
		{
			return target.displayName;
		}
		return RandomUsernames.Get(target.userID);
	}
}
