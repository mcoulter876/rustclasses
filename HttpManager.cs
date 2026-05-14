using System;
using System.Net;
using ConVar;

namespace Facepunch.Rust
{
	// Token: 0x0200164A RID: 5706
	public static class HttpManager
	{
		// Token: 0x06007FC9 RID: 32713 RVA: 0x002D10C8 File Offset: 0x002CF2C8
		public static void UpdateMaxConnections()
		{
			ServicePointManager.DefaultConnectionLimit = ConVar.Server.http_connection_limit;
		}
	}
}
