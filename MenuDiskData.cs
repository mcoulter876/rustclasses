using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Facepunch.Math;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000038 RID: 56
public static class MenuDiskData
{
	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004FC8 File Offset: 0x000031C8
	public static global::MenuDiskData.MenuData Data
	{
		get
		{
			if (global::MenuDiskData._menuData == null)
			{
				global::MenuDiskData.Load();
			}
			return global::MenuDiskData._menuData;
		}
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00004FDC File Offset: 0x000031DC
	public static void Load()
	{
		try
		{
			if (File.Exists(global::MenuDiskData._menuDataPath))
			{
				global::MenuDiskData._menuData = JsonConvert.DeserializeObject<global::MenuDiskData.MenuData>(File.ReadAllText(global::MenuDiskData._menuDataPath));
				if (global::MenuDiskData._menuData == null)
				{
					global::MenuDiskData._menuData = new global::MenuDiskData.MenuData();
				}
			}
			else
			{
				global::MenuDiskData._menuData = new global::MenuDiskData.MenuData();
			}
		}
		catch (NullReferenceException ex)
		{
			Debug.LogWarning("Menu data file corrupted (NRE): " + ex.Message + ". Deleting file and creating a new one.");
			try
			{
				if (File.Exists(global::MenuDiskData._menuDataPath))
				{
					File.Delete(global::MenuDiskData._menuDataPath);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			finally
			{
				global::MenuDiskData._menuData = new global::MenuDiskData.MenuData();
			}
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
			global::MenuDiskData._menuData = new global::MenuDiskData.MenuData();
		}
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000050B8 File Offset: 0x000032B8
	public static Task Save()
	{
		global::MenuDiskData.<Save>d__7 <Save>d__;
		<Save>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<Save>d__.<>1__state = -1;
		<Save>d__.<>t__builder.Start<global::MenuDiskData.<Save>d__7>(ref <Save>d__);
		return <Save>d__.<>t__builder.Task;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000050F4 File Offset: 0x000032F4
	public static void AddRecentServer(string name, string address, int queryPort)
	{
		global::MenuDiskData.ServerSaveData item = new global::MenuDiskData.ServerSaveData
		{
			Name = name,
			Address = address,
			QueryPort = queryPort,
			LastConnected = (uint)Epoch.Current
		};
		global::MenuDiskData.Data.SavedServers.RemoveAll((global::MenuDiskData.ServerSaveData s) => s.Address.Equals(address, StringComparison.OrdinalIgnoreCase) && s.QueryPort == queryPort);
		global::MenuDiskData.Data.SavedServers.Insert(0, item);
		if (global::MenuDiskData.Data.SavedServers.Count > 3)
		{
			global::MenuDiskData.Data.SavedServers.RemoveRange(3, global::MenuDiskData.Data.SavedServers.Count - 3);
		}
	}

	// Token: 0x040000A3 RID: 163
	private static global::MenuDiskData.MenuData _menuData;

	// Token: 0x040000A4 RID: 164
	private static readonly string _menuDataPath = Path.Combine(Application.persistentDataPath, "menu_data.json");

	// Token: 0x02000039 RID: 57
	[JsonModel]
	public struct ServerSaveData
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000051C8 File Offset: 0x000033C8
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000051D0 File Offset: 0x000033D0
		public string Name { readonly get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000051DC File Offset: 0x000033DC
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000051E4 File Offset: 0x000033E4
		public string Address { readonly get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000051F0 File Offset: 0x000033F0
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000051F8 File Offset: 0x000033F8
		public int QueryPort { readonly get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005204 File Offset: 0x00003404
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x0000520C File Offset: 0x0000340C
		public uint LastConnected { readonly get; set; }
	}

	// Token: 0x0200003A RID: 58
	[JsonModel]
	public class MenuData
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005218 File Offset: 0x00003418
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00005220 File Offset: 0x00003420
		public List<int> ReadNotifications { get; set; } = new List<int>();

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000522C File Offset: 0x0000342C
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00005234 File Offset: 0x00003434
		public List<global::MenuDiskData.ServerSaveData> SavedServers { get; set; } = new List<global::MenuDiskData.ServerSaveData>();
	}
}
