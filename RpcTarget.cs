using System;
using System.Collections.Generic;
using Facepunch;
using Network;

// Token: 0x020007CB RID: 1995
public struct RpcTarget
{
	// Token: 0x06004653 RID: 18003 RVA: 0x0019FC64 File Offset: 0x0019DE64
	public static global::RpcTarget NetworkGroup(string funcName)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			ToNetworkGroup = true
		};
	}

	// Token: 0x06004654 RID: 18004 RVA: 0x0019FC8C File Offset: 0x0019DE8C
	public static global::RpcTarget NetworkGroup(string funcName, global::BaseNetworkable entity)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(entity.net.group.subscribers)
		};
	}

	// Token: 0x06004655 RID: 18005 RVA: 0x0019FCC8 File Offset: 0x0019DEC8
	public static global::RpcTarget NetworkGroup(string funcName, global::BaseNetworkable entity, SendMethod method, Priority priority)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(entity.net.group.subscribers)
			{
				method = method,
				priority = priority
			}
		};
	}

	// Token: 0x06004656 RID: 18006 RVA: 0x0019FD18 File Offset: 0x0019DF18
	public static global::RpcTarget Player(string funcName, global::BasePlayer target)
	{
		return global::RpcTarget.Player(funcName, target.IsValid() ? target.net.connection : null);
	}

	// Token: 0x06004657 RID: 18007 RVA: 0x0019FD38 File Offset: 0x0019DF38
	public static global::RpcTarget Player(string funcName, Connection connection)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(connection)
		};
	}

	// Token: 0x06004658 RID: 18008 RVA: 0x0019FD64 File Offset: 0x0019DF64
	public static global::RpcTarget Players(string funcName, List<Connection> connections)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(connections)
		};
	}

	// Token: 0x06004659 RID: 18009 RVA: 0x0019FD90 File Offset: 0x0019DF90
	public static global::RpcTarget Players(string funcName, List<Connection> connections, SendMethod method, Priority priority)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(connections)
			{
				method = method,
				priority = priority
			}
		};
	}

	// Token: 0x0600465A RID: 18010 RVA: 0x0019FDD0 File Offset: 0x0019DFD0
	public static global::RpcTarget SendInfo(string funcName, SendInfo sendInfo)
	{
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = sendInfo
		};
	}

	// Token: 0x0600465B RID: 18011 RVA: 0x0019FDF8 File Offset: 0x0019DFF8
	public unsafe static global::RpcTarget PlayerAndSpectators(string funcName, global::BasePlayer player)
	{
		List<Connection> list = Pool.Get<List<Connection>>();
		if (player.IsValid())
		{
			if (player.net.connection != null)
			{
				list.Add(player.net.connection);
			}
			if (player.IsBeingSpectated)
			{
				ReadOnlySpan<global::BasePlayer> spectators = player.GetSpectators();
				for (int i = 0; i < spectators.Length; i++)
				{
					global::BasePlayer basePlayer = *spectators[i];
					list.Add(basePlayer.net.connection);
				}
			}
		}
		return new global::RpcTarget
		{
			Function = funcName,
			Connections = new SendInfo(list),
			UsingPooledConnections = true
		};
	}

	// Token: 0x04003376 RID: 13174
	public string Function;

	// Token: 0x04003377 RID: 13175
	public SendInfo Connections;

	// Token: 0x04003378 RID: 13176
	public bool ToNetworkGroup;

	// Token: 0x04003379 RID: 13177
	public bool UsingPooledConnections;
}
