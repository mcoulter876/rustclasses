using System;
using System.Net;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Rust;
using Rust.Platform.Common;

// Token: 0x02000F2F RID: 3887
public class RustPlatformHooks : IPlatformHooks
{
	// Token: 0x170007F7 RID: 2039
	// (get) Token: 0x06006663 RID: 26211 RVA: 0x0024DA98 File Offset: 0x0024BC98
	public uint SteamAppId
	{
		get
		{
			return Rust.Defines.appID;
		}
	}

	// Token: 0x06006664 RID: 26212 RVA: 0x0024DAA0 File Offset: 0x0024BCA0
	public void Abort()
	{
		Rust.Application.Quit();
	}

	// Token: 0x06006665 RID: 26213 RVA: 0x0024DAA8 File Offset: 0x0024BCA8
	public void OnItemDefinitionsChanged()
	{
		global::ItemManager.InvalidateWorkshopSkinCache();
	}

	// Token: 0x170007F8 RID: 2040
	// (get) Token: 0x06006666 RID: 26214 RVA: 0x0024DAB0 File Offset: 0x0024BCB0
	public ServerParameters? ServerParameters
	{
		get
		{
			if (Network.Net.sv == null)
			{
				return null;
			}
			IPAddress address = null;
			if (!string.IsNullOrEmpty(ConVar.Server.ip))
			{
				address = IPAddress.Parse(ConVar.Server.ip);
			}
			if (ConVar.Server.queryport <= 0 || ConVar.Server.queryport == ConVar.Server.port)
			{
				ConVar.Server.queryport = Math.Max(ConVar.Server.port, Facepunch.RCon.Port) + 1;
			}
			return new ServerParameters?(new ServerParameters("rust", "Rust", 2621.ToString(), Network.Net.sv.secure, CommandLine.HasSwitch("-sdrnet"), address, (ushort)Network.Net.sv.port, (ushort)ConVar.Server.queryport));
		}
	}

	// Token: 0x06006667 RID: 26215 RVA: 0x0024DB58 File Offset: 0x0024BD58
	public void AuthSessionValidated(ulong userId, ulong ownerUserId, AuthResponse response, string rawResponse)
	{
		Facepunch.Rust.Analytics.Azure.OnSteamAuth(userId, ownerUserId, rawResponse);
		SingletonComponent<global::ServerMgr>.Instance.OnValidateAuthTicketResponse(userId, ownerUserId, response);
	}

	// Token: 0x040056A9 RID: 22185
	public static readonly global::RustPlatformHooks Instance = new global::RustPlatformHooks();
}
