using System;
using Facepunch.Math;
using ProtoBuf;

// Token: 0x020008E6 RID: 2278
public static class PlayerStateEx
{
	// Token: 0x06004C63 RID: 19555 RVA: 0x001BCDB0 File Offset: 0x001BAFB0
	public static bool IsSaveStale(this PlayerState state)
	{
		int protocol = state.protocol;
		uint seed = state.seed;
		int saveCreatedTime = state.saveCreatedTime;
		int num = Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime);
		return 281 != protocol || global::World.Seed != seed || num != saveCreatedTime;
	}
}
