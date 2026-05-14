using System;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Facepunch;
using Facepunch.Math;
using Facepunch.Rust;
using Facepunch.Rust.Profiling;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000730 RID: 1840
public static class ConsoleNetwork
{
	// Token: 0x060043AF RID: 17327 RVA: 0x0019635C File Offset: 0x0019455C
	internal static void Init()
	{
	}

	// Token: 0x060043B0 RID: 17328 RVA: 0x00196360 File Offset: 0x00194560
	internal static void OnClientCommand(Message packet)
	{
		if (packet.read.Unread > ConVar.Server.maxpacketsize_command)
		{
			UnityEngine.Debug.LogWarning("Dropping client command due to size");
			return;
		}
		global::ConsoleNetwork.timer.Restart();
		string text = packet.read.StringRaw(8388608, false);
		if (packet.connection == null || !packet.connection.connected)
		{
			UnityEngine.Debug.LogWarning("Client without connection tried to run command: " + text);
			return;
		}
		if (Interface.CallHook("OnClientCommand", packet.connection, text) != null)
		{
			return;
		}
		ConsoleSystem.CommandResult commandResult = ConsoleSystem.RunWithResult(ConsoleSystem.Option.Server.FromConnection(packet.connection).Quiet(), text, Array.Empty<object>());
		if (commandResult.Result == ConsoleSystem.CommandResultType.Success && (packet.connection.authLevel > 0U || (commandResult.Command.ServerAdmin && !commandResult.Command.ServerUser)))
		{
			Facepunch.Rust.Analytics.Azure.OnClientRanCommand(packet.connection, text);
		}
		if (!string.IsNullOrEmpty(commandResult.Output))
		{
			global::ConsoleNetwork.SendClientReply(packet.connection, commandResult.Output);
		}
		if (global::ConsoleNetwork.timer.Elapsed > Facepunch.Rust.Profiling.RuntimeProfiler.ConsoleCommandWarningThreshold)
		{
			Facepunch.Rust.Profiling.LagSpikeProfiler.ConsoleCommand(global::ConsoleNetwork.timer.Elapsed, packet, text);
		}
	}

	// Token: 0x060043B1 RID: 17329 RVA: 0x0019648C File Offset: 0x0019468C
	internal static void SendClientReply(Connection cn, string strCommand)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleMessage);
		netWrite.String(strCommand, false);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.ConsoleMessage, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, strCommand);
		}
		netWrite.Send(new SendInfo(cn));
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x001964F0 File Offset: 0x001946F0
	public static void SendClientCommand(Connection cn, string strCommand, params object[] args)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (Interface.CallHook("OnSendCommand", cn, strCommand, args) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleCommand);
		string val = ConsoleSystem.BuildCommand(strCommand, args);
		netWrite.String(val, false);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.ConsoleCommand, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, strCommand);
		}
		netWrite.Send(new SendInfo(cn));
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x00196570 File Offset: 0x00194770
	public static void SendClientCommandImmediate(Connection cn, string strCommand, params object[] args)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleCommand);
		string text = ConsoleSystem.BuildCommand(strCommand, args);
		netWrite.String(text, false);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.ConsoleCommand, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, text);
		}
		netWrite.SendImmediate(new SendInfo(cn)
		{
			priority = Priority.Immediate
		});
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x001965E8 File Offset: 0x001947E8
	public static void SendClientCommand(List<Connection> cn, string strCommand, params object[] args)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (Interface.CallHook("OnSendCommand", cn, strCommand, args) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleCommand);
		netWrite.String(ConsoleSystem.BuildCommand(strCommand, args), false);
		netWrite.Send(new SendInfo(cn));
	}

	// Token: 0x060043B5 RID: 17333 RVA: 0x00196640 File Offset: 0x00194840
	public static void BroadcastToAllClients(string strCommand, params object[] args)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (Interface.CallHook("OnBroadcastCommand", strCommand, args) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleCommand);
		netWrite.String(ConsoleSystem.BuildCommand(strCommand, args), false);
		netWrite.Send(new SendInfo(Network.Net.sv.connections));
	}

	// Token: 0x060043B6 RID: 17334 RVA: 0x001966A0 File Offset: 0x001948A0
	public static void BroadcastToAdmins(string strCommand, params object[] args)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		List<Connection> list = Facepunch.Pool.Get<List<Connection>>();
		foreach (Connection connection in Network.Net.sv.connections)
		{
			if (connection.authLevel > 0U)
			{
				list.Add(connection);
			}
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.ConsoleCommand);
		netWrite.String(ConsoleSystem.BuildCommand(strCommand, args), false);
		netWrite.Send(new SendInfo(list));
		Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
	}

	// Token: 0x0400313C RID: 12604
	private static Stopwatch timer = new Stopwatch();
}
