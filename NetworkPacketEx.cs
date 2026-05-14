using System;
using Network;

namespace UnityEngine
{
	// Token: 0x020014EB RID: 5355
	public static class NetworkPacketEx
	{
		// Token: 0x06007821 RID: 30753 RVA: 0x002A42D4 File Offset: 0x002A24D4
		public static global::BasePlayer Player(this Message v)
		{
			if (v.connection == null)
			{
				return null;
			}
			return v.connection.player as global::BasePlayer;
		}
	}
}
