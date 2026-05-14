using System;
using System.Collections.Generic;
using Facepunch;

namespace CompanionServer
{
	// Token: 0x020013D4 RID: 5076
	public class ChatLog
	{
		// Token: 0x0600748A RID: 29834 RVA: 0x00290B4C File Offset: 0x0028ED4C
		public void Record(ulong teamId, ulong steamId, string name, string message, string color, uint time)
		{
			ChatLog.ChatState chatState;
			if (!this.States.TryGetValue(teamId, out chatState))
			{
				chatState = Pool.Get<ChatLog.ChatState>();
				chatState.History = Pool.Get<List<ChatLog.Entry>>();
				this.States.Add(teamId, chatState);
			}
			while (chatState.History.Count >= 20)
			{
				chatState.History.RemoveAt(0);
			}
			chatState.History.Add(new ChatLog.Entry
			{
				SteamId = steamId,
				Name = name,
				Message = message,
				Color = color,
				Time = time
			});
		}

		// Token: 0x0600748B RID: 29835 RVA: 0x00290BE4 File Offset: 0x0028EDE4
		public void Remove(ulong teamId)
		{
			ChatLog.ChatState chatState;
			if (!this.States.TryGetValue(teamId, out chatState))
			{
				return;
			}
			this.States.Remove(teamId);
			Pool.Free<ChatLog.ChatState>(ref chatState);
		}

		// Token: 0x0600748C RID: 29836 RVA: 0x00290C18 File Offset: 0x0028EE18
		public IReadOnlyList<ChatLog.Entry> GetHistory(ulong teamId)
		{
			ChatLog.ChatState chatState;
			if (!this.States.TryGetValue(teamId, out chatState))
			{
				return null;
			}
			return chatState.History;
		}

		// Token: 0x04006DF5 RID: 28149
		private const int MaxBacklog = 20;

		// Token: 0x04006DF6 RID: 28150
		private readonly Dictionary<ulong, ChatLog.ChatState> States = new Dictionary<ulong, ChatLog.ChatState>();

		// Token: 0x020013D5 RID: 5077
		public struct Entry
		{
			// Token: 0x04006DF7 RID: 28151
			public ulong SteamId;

			// Token: 0x04006DF8 RID: 28152
			public string Name;

			// Token: 0x04006DF9 RID: 28153
			public string Message;

			// Token: 0x04006DFA RID: 28154
			public string Color;

			// Token: 0x04006DFB RID: 28155
			public uint Time;
		}

		// Token: 0x020013D6 RID: 5078
		private class ChatState : Pool.IPooled
		{
			// Token: 0x0600748E RID: 29838 RVA: 0x00290C54 File Offset: 0x0028EE54
			public void EnterPool()
			{
				if (this.History != null)
				{
					Pool.FreeUnmanaged<ChatLog.Entry>(ref this.History);
				}
			}

			// Token: 0x0600748F RID: 29839 RVA: 0x00290C6C File Offset: 0x0028EE6C
			public void LeavePool()
			{
			}

			// Token: 0x04006DFC RID: 28156
			public List<ChatLog.Entry> History;
		}
	}
}
