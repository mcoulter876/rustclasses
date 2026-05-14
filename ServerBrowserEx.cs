using System;

// Token: 0x0200119A RID: 4506
public static class ServerBrowserEx
{
	// Token: 0x06006CD7 RID: 27863 RVA: 0x0027039C File Offset: 0x0026E59C
	public static string GetPingString(this ServerInfo server)
	{
		if (server.Ping != 2147483647)
		{
			return server.Ping.ToString();
		}
		return "?";
	}
}
