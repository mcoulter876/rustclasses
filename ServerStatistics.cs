using System;
using System.Collections.Generic;

// Token: 0x02000900 RID: 2304
public class ServerStatistics
{
	// Token: 0x06004CDB RID: 19675 RVA: 0x001BEE2C File Offset: 0x001BD02C
	public ServerStatistics(global::BasePlayer player)
	{
		this.player = player;
	}

	// Token: 0x06004CDC RID: 19676 RVA: 0x001BEE3C File Offset: 0x001BD03C
	public void Init()
	{
		this.storage = global::ServerStatistics.Get(this.player.userID);
	}

	// Token: 0x06004CDD RID: 19677 RVA: 0x001BEE5C File Offset: 0x001BD05C
	public void Save()
	{
	}

	// Token: 0x06004CDE RID: 19678 RVA: 0x001BEE60 File Offset: 0x001BD060
	public void Add(string name, int val)
	{
		if (this.storage != null)
		{
			this.storage.Add(name, val);
		}
	}

	// Token: 0x06004CDF RID: 19679 RVA: 0x001BEE78 File Offset: 0x001BD078
	public static global::ServerStatistics.Storage Get(ulong id)
	{
		global::ServerStatistics.Storage storage;
		if (global::ServerStatistics.players.TryGetValue(id, out storage))
		{
			return storage;
		}
		storage = new global::ServerStatistics.Storage();
		global::ServerStatistics.players.Add(id, storage);
		return storage;
	}

	// Token: 0x04003A2F RID: 14895
	private global::BasePlayer player;

	// Token: 0x04003A30 RID: 14896
	private global::ServerStatistics.Storage storage;

	// Token: 0x04003A31 RID: 14897
	private static Dictionary<ulong, global::ServerStatistics.Storage> players = new Dictionary<ulong, global::ServerStatistics.Storage>();

	// Token: 0x02000901 RID: 2305
	public class Storage
	{
		// Token: 0x06004CE1 RID: 19681 RVA: 0x001BEEB8 File Offset: 0x001BD0B8
		public int Get(string name)
		{
			int result;
			this.dict.TryGetValue(name, out result);
			return result;
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x001BEED8 File Offset: 0x001BD0D8
		public void Add(string name, int val)
		{
			if (this.dict.ContainsKey(name))
			{
				Dictionary<string, int> dictionary = this.dict;
				dictionary[name] += val;
				return;
			}
			this.dict.Add(name, val);
		}

		// Token: 0x04003A32 RID: 14898
		private Dictionary<string, int> dict = new Dictionary<string, int>();
	}
}
