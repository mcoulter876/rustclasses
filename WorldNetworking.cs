using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Math;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000E98 RID: 3736
public class WorldNetworking
{
	// Token: 0x06006497 RID: 25751 RVA: 0x00243D90 File Offset: 0x00241F90
	public static void OnMessageReceived(Message message)
	{
		WorldSerialization serialization = global::World.Serialization;
		using (WorldMessage worldMessage = message.read.Proto<WorldMessage>(null))
		{
			switch (worldMessage.status)
			{
			case WorldMessage.MessageType.Request:
				global::WorldNetworking.SendWorldData(message.connection);
				return;
			}
			if (worldMessage.prefabs != null)
			{
				serialization.world.prefabs.AddRange(worldMessage.prefabs);
				worldMessage.prefabs.Clear();
			}
			if (worldMessage.paths != null)
			{
				serialization.world.paths.AddRange(worldMessage.paths);
				worldMessage.paths.Clear();
			}
			if (PacketProfiler.shouldCaptureDetailedProfiling)
			{
				PacketProfiler.LogDetailedInbound(Message.Type.World, NetworkableId.EmptyId, null, (int)message.read.Length, null, Epoch.Current, false, "");
			}
		}
	}

	// Token: 0x06006498 RID: 25752 RVA: 0x00243E78 File Offset: 0x00242078
	private static void SendWorldData(Connection connection)
	{
		if (connection.hasRequestedWorld)
		{
			DebugEx.LogWarning(string.Format("{0} requested world data more than once", connection), StackTraceLogType.None);
			return;
		}
		connection.hasRequestedWorld = true;
		WorldSerialization serialization = global::World.Serialization;
		WorldMessage worldMessage = Pool.Get<WorldMessage>();
		for (int i = 0; i < serialization.world.prefabs.Count; i++)
		{
			if (worldMessage.prefabs != null && worldMessage.prefabs.Count >= 100)
			{
				worldMessage.status = WorldMessage.MessageType.Receive;
				global::WorldNetworking.SendWorldData(connection, ref worldMessage);
				worldMessage = Pool.Get<WorldMessage>();
			}
			if (worldMessage.prefabs == null)
			{
				worldMessage.prefabs = Pool.Get<List<PrefabData>>();
			}
			worldMessage.prefabs.Add(serialization.world.prefabs[i]);
		}
		for (int j = 0; j < serialization.world.paths.Count; j++)
		{
			if (worldMessage.paths != null && worldMessage.paths.Count >= 10)
			{
				worldMessage.status = WorldMessage.MessageType.Receive;
				global::WorldNetworking.SendWorldData(connection, ref worldMessage);
				worldMessage = Pool.Get<WorldMessage>();
			}
			if (worldMessage.paths == null)
			{
				worldMessage.paths = Pool.Get<List<PathData>>();
			}
			worldMessage.paths.Add(serialization.world.paths[j]);
		}
		if (worldMessage != null)
		{
			worldMessage.status = WorldMessage.MessageType.Done;
			global::WorldNetworking.SendWorldData(connection, ref worldMessage);
		}
	}

	// Token: 0x06006499 RID: 25753 RVA: 0x00243FB0 File Offset: 0x002421B0
	private static void SendWorldData(Connection connection, ref WorldMessage data)
	{
		NetWrite netWrite = Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.World);
		netWrite.Proto<WorldMessage>(data);
		netWrite.Send(new SendInfo(connection));
		if (data.prefabs != null)
		{
			data.prefabs.Clear();
		}
		if (data.paths != null)
		{
			data.paths.Clear();
		}
		data.Dispose();
		data = null;
	}

	// Token: 0x040053A7 RID: 21415
	private const int prefabsPerPacket = 100;

	// Token: 0x040053A8 RID: 21416
	private const int pathsPerPacket = 10;
}
