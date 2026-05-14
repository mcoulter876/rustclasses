using System;
using System.Linq;
using Facepunch;
using Facepunch.Models;

// Token: 0x020006E2 RID: 1762
public static class DeveloperList
{
	// Token: 0x06004315 RID: 17173 RVA: 0x00193794 File Offset: 0x00191994
	public static bool Contains(string steamid)
	{
		return Application.Manifest != null && Application.Manifest.Administrators != null && Application.Manifest.Administrators.Any((Facepunch.Models.Manifest.Administrator x) => x.UserId == steamid);
	}

	// Token: 0x06004316 RID: 17174 RVA: 0x001937E0 File Offset: 0x001919E0
	public static bool Contains(ulong steamid)
	{
		return global::DeveloperList.Contains(steamid.ToString());
	}

	// Token: 0x06004317 RID: 17175 RVA: 0x001937F0 File Offset: 0x001919F0
	public static bool IsDeveloper(global::BasePlayer ply)
	{
		return ply != null && global::DeveloperList.Contains(ply.UserIDString);
	}
}
