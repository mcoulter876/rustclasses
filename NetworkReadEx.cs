using System;
using Network;

// Token: 0x0200128B RID: 4747
public static class NetworkReadEx
{
	// Token: 0x06006F13 RID: 28435 RVA: 0x00276974 File Offset: 0x00274B74
	public static global::BasePlayer Player(this NetRead read)
	{
		return global::BasePlayer.FindByID(read.UInt64());
	}

	// Token: 0x06006F14 RID: 28436 RVA: 0x00276984 File Offset: 0x00274B84
	public static global::BaseEntity Entity(this NetRead read)
	{
		NetworkableId uid = read.EntityID();
		return global::BaseNetworkable.serverEntities.Find(uid) as global::BaseEntity;
	}
}
