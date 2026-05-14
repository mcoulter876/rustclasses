using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000F9E RID: 3998
public static class ServerPlayers
{
	// Token: 0x060068F9 RID: 26873 RVA: 0x00263B94 File Offset: 0x00261D94
	public static bool IsOnline(ulong userId)
	{
		global::ServerPlayers.RebuildIfNecessary();
		return global::ServerPlayers.OnlineUserIdSet.Contains(userId);
	}

	// Token: 0x060068FA RID: 26874 RVA: 0x00263BA8 File Offset: 0x00261DA8
	public static void GetAll(List<ulong> userIds)
	{
		global::ServerPlayers.RebuildIfNecessary();
		foreach (ulong item in global::ServerPlayers.OnlineUserIdSet)
		{
			userIds.Add(item);
		}
	}

	// Token: 0x060068FB RID: 26875 RVA: 0x00263C00 File Offset: 0x00261E00
	private static void RebuildIfNecessary()
	{
		int frameCount = Time.frameCount;
		if (frameCount == global::ServerPlayers._currentFrame)
		{
			return;
		}
		global::ServerPlayers._currentFrame = frameCount;
		global::ServerPlayers.OnlineUserIdSet.Clear();
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			global::ServerPlayers.OnlineUserIdSet.Add(basePlayer.userID);
		}
	}

	// Token: 0x040058E2 RID: 22754
	private static readonly HashSet<ulong> OnlineUserIdSet = new HashSet<ulong>();

	// Token: 0x040058E3 RID: 22755
	private static int _currentFrame;
}
