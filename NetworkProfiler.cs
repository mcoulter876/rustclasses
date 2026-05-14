using System;
using ConVar;
using Network;
using UnityEngine;

// Token: 0x02000CE9 RID: 3305
public static class NetworkProfiler
{
	// Token: 0x06005E26 RID: 24102 RVA: 0x00214E58 File Offset: 0x00213058
	private static void SetupProfile()
	{
		PacketProfiler.enabled = true;
		PacketProfiler.detailedProfiling = true;
		PacketProfiler.Reset();
	}

	// Token: 0x06005E27 RID: 24103 RVA: 0x00214E6C File Offset: 0x0021306C
	private static void ExportProfile()
	{
		PacketProfiler.Export.ToFile(PacketProfiler.Export.CreateSnapshot());
		PacketProfiler.enabled = false;
		PacketProfiler.detailedProfiling = false;
		PacketProfiler.Reset();
	}

	// Token: 0x06005E28 RID: 24104 RVA: 0x00214E8C File Offset: 0x0021308C
	[ServerVar(Help = "networkprofiler.serverprofile [time to profile(in seconds), min(0.1), max(1000), float]", ServerAdmin = true)]
	public static void ServerProfile(ConsoleSystem.Arg arg)
	{
		float num = arg.GetFloat(0, 0f);
		num = Mathf.Clamp(num, 0.1f, 1000f);
		global::NetworkProfiler.SetupProfile();
		ConVar.Chat.Broadcast(string.Format("Server is taking a network snapshot for {0} seconds...", num), "SERVER", "#eee", 0UL);
		InvokeHandler.Invoke(SingletonComponent<InvokeHandler>.Instance, delegate()
		{
			ConVar.Chat.Broadcast("Done!", "SERVER", "#eee", 0UL);
			global::NetworkProfiler.ExportProfile();
		}, num);
	}
}
