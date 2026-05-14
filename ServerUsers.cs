using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ConVar;
using Facepunch.Math;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000FA1 RID: 4001
public static class ServerUsers
{
	// Token: 0x06006906 RID: 26886 RVA: 0x0026401C File Offset: 0x0026221C
	public static void Remove(ulong uid)
	{
		Interface.CallHook("OnServerUserRemove", uid);
		global::ServerUsers.users.Remove(uid);
	}

	// Token: 0x06006907 RID: 26887 RVA: 0x0026403C File Offset: 0x0026223C
	public static void Set(ulong uid, global::ServerUsers.UserGroup group, string username, string notes, long expiry = -1L)
	{
		global::ServerUsers.Remove(uid);
		global::ServerUsers.User value = new global::ServerUsers.User
		{
			steamid = uid,
			group = group,
			username = username,
			notes = notes,
			expiry = expiry
		};
		Interface.CallHook("OnServerUserSet", uid, group, username, notes, expiry);
		global::ServerUsers.users.Add(uid, value);
	}

	// Token: 0x06006908 RID: 26888 RVA: 0x002640A8 File Offset: 0x002622A8
	public static global::ServerUsers.User Get(ulong uid)
	{
		global::ServerUsers.User user;
		if (!global::ServerUsers.users.TryGetValue(uid, out user))
		{
			return null;
		}
		if (!user.IsExpired)
		{
			return user;
		}
		global::ServerUsers.Remove(uid);
		return null;
	}

	// Token: 0x06006909 RID: 26889 RVA: 0x002640D8 File Offset: 0x002622D8
	public static bool Is(ulong uid, global::ServerUsers.UserGroup group)
	{
		global::ServerUsers.User user = global::ServerUsers.Get(uid);
		return user != null && user.group == group;
	}

	// Token: 0x0600690A RID: 26890 RVA: 0x002640FC File Offset: 0x002622FC
	public static IEnumerable<global::ServerUsers.User> GetAll(global::ServerUsers.UserGroup group)
	{
		return from x in global::ServerUsers.users.Values
		where x.@group == @group
		where !x.IsExpired
		select x;
	}

	// Token: 0x0600690B RID: 26891 RVA: 0x00264158 File Offset: 0x00262358
	public static void Clear()
	{
		global::ServerUsers.users.Clear();
	}

	// Token: 0x0600690C RID: 26892 RVA: 0x00264164 File Offset: 0x00262364
	public static void Load()
	{
		global::ServerUsers.Clear();
		string serverFolder = ConVar.Server.GetServerFolder("cfg");
		if (File.Exists(serverFolder + "/bans.cfg"))
		{
			string text = File.ReadAllText(serverFolder + "/bans.cfg");
			if (!string.IsNullOrEmpty(text))
			{
				Debug.Log("Running " + serverFolder + "/bans.cfg");
				ConsoleSystem.RunFile(ConsoleSystem.Option.Server.Quiet(), text);
			}
		}
		if (File.Exists(serverFolder + "/users.cfg"))
		{
			string text2 = File.ReadAllText(serverFolder + "/users.cfg");
			if (!string.IsNullOrEmpty(text2))
			{
				Debug.Log("Running " + serverFolder + "/users.cfg");
				ConsoleSystem.RunFile(ConsoleSystem.Option.Server.Quiet(), text2);
			}
		}
	}

	// Token: 0x0600690D RID: 26893 RVA: 0x00264228 File Offset: 0x00262428
	public static void Save()
	{
		foreach (ulong uid in (from kv in global::ServerUsers.users
		where kv.Value.IsExpired
		select kv.Key).ToList<ulong>())
		{
			global::ServerUsers.Remove(uid);
		}
		string serverFolder = ConVar.Server.GetServerFolder("cfg");
		global::ServerUsers.sb.Clear();
		foreach (global::ServerUsers.User user in global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Banned))
		{
			if (!(user.notes == "EAC"))
			{
				global::ServerUsers.sb.Append("banid ");
				global::ServerUsers.sb.Append(user.steamid);
				global::ServerUsers.sb.Append(' ');
				global::ServerUsers.sb.QuoteSafe(user.username);
				global::ServerUsers.sb.Append(' ');
				global::ServerUsers.sb.QuoteSafe(user.notes);
				global::ServerUsers.sb.Append(' ');
				global::ServerUsers.sb.Append(user.expiry);
				global::ServerUsers.sb.Append("\r\n");
			}
		}
		File.WriteAllText(serverFolder + "/bans.cfg", global::ServerUsers.sb.ToString());
		global::ServerUsers.sb.Clear();
		foreach (global::ServerUsers.User user2 in global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Owner))
		{
			global::ServerUsers.sb.Append("ownerid ");
			global::ServerUsers.sb.Append(user2.steamid);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user2.username);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user2.notes);
			global::ServerUsers.sb.Append("\r\n");
		}
		foreach (global::ServerUsers.User user3 in global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Moderator))
		{
			global::ServerUsers.sb.Append("moderatorid ");
			global::ServerUsers.sb.Append(user3.steamid);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user3.username);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user3.notes);
			global::ServerUsers.sb.Append("\r\n");
		}
		foreach (global::ServerUsers.User user4 in global::ServerUsers.GetAll(global::ServerUsers.UserGroup.SkipQueue))
		{
			global::ServerUsers.sb.Append("skipqueueid ");
			global::ServerUsers.sb.Append(user4.steamid);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user4.username);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user4.notes);
			global::ServerUsers.sb.Append("\r\n");
		}
		File.WriteAllText(serverFolder + "/users.cfg", global::ServerUsers.sb.ToString());
	}

	// Token: 0x0600690E RID: 26894 RVA: 0x002645E8 File Offset: 0x002627E8
	public static string BanListString(bool bHeader = false)
	{
		List<global::ServerUsers.User> list = global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Banned).ToList<global::ServerUsers.User>();
		global::ServerUsers.sb.Clear();
		if (bHeader)
		{
			if (list.Count == 0)
			{
				return "ID filter list: empty\n";
			}
			if (list.Count == 1)
			{
				global::ServerUsers.sb.Append("ID filter list: 1 entry\n");
			}
			else
			{
				global::ServerUsers.sb.Append(string.Format("ID filter list: {0} entries\n", list.Count));
			}
		}
		int num = 1;
		foreach (global::ServerUsers.User user in list)
		{
			global::ServerUsers.sb.Append(num);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.Append(user.steamid);
			global::ServerUsers.sb.Append(" : ");
			if (user.expiry > 0L)
			{
				double num2 = (double)(user.expiry - (long)Epoch.Current) / 60.0;
				global::ServerUsers.sb.Append(num2.ToString("F3"));
				global::ServerUsers.sb.Append(" min");
			}
			else
			{
				global::ServerUsers.sb.Append("permanent");
			}
			global::ServerUsers.sb.Append('\n');
			num++;
		}
		return global::ServerUsers.sb.ToString();
	}

	// Token: 0x0600690F RID: 26895 RVA: 0x0026474C File Offset: 0x0026294C
	public static string BanListStringEx()
	{
		IEnumerable<global::ServerUsers.User> all = global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Banned);
		global::ServerUsers.sb.Clear();
		int num = 1;
		foreach (global::ServerUsers.User user in all)
		{
			global::ServerUsers.sb.Append(num);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.Append(user.steamid);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user.username);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.QuoteSafe(user.notes);
			global::ServerUsers.sb.Append(' ');
			global::ServerUsers.sb.Append(user.expiry);
			global::ServerUsers.sb.Append('\n');
			num++;
		}
		return global::ServerUsers.sb.ToString();
	}

	// Token: 0x040058E7 RID: 22759
	private static StringBuilder sb = new StringBuilder(65536);

	// Token: 0x040058E8 RID: 22760
	public static Dictionary<ulong, global::ServerUsers.User> users = new Dictionary<ulong, global::ServerUsers.User>();

	// Token: 0x02000FA2 RID: 4002
	public enum UserGroup
	{
		// Token: 0x040058EA RID: 22762
		None,
		// Token: 0x040058EB RID: 22763
		Owner,
		// Token: 0x040058EC RID: 22764
		Moderator,
		// Token: 0x040058ED RID: 22765
		Banned,
		// Token: 0x040058EE RID: 22766
		SkipQueue
	}

	// Token: 0x02000FA3 RID: 4003
	[JsonModel]
	public class User
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06006911 RID: 26897 RVA: 0x00264860 File Offset: 0x00262A60
		[JsonIgnore]
		public bool IsExpired
		{
			get
			{
				return this.expiry > 0L && (long)Epoch.Current > this.expiry;
			}
		}

		// Token: 0x040058EF RID: 22767
		public ulong steamid;

		// Token: 0x040058F0 RID: 22768
		[JsonConverter(typeof(StringEnumConverter))]
		public global::ServerUsers.UserGroup group;

		// Token: 0x040058F1 RID: 22769
		public string username;

		// Token: 0x040058F2 RID: 22770
		public string notes;

		// Token: 0x040058F3 RID: 22771
		public long expiry;
	}
}
