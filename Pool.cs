using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using Facepunch.Extend;
using Network;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017A9 RID: 6057
	[ConsoleSystem.Factory("pool")]
	public class Pool : ConsoleSystem
	{
		// Token: 0x06008C67 RID: 35943 RVA: 0x003228DC File Offset: 0x00320ADC
		[ServerVar]
		[ClientVar]
		public static void print_memory(ConsoleSystem.Arg arg)
		{
			if (Pool.Directory.Count == 0)
			{
				arg.ReplyWith("Memory pool is empty.");
				return;
			}
			bool flag = arg.HasArg("--raw", true);
			bool flag2 = arg.HasArg("--json", true);
			string @string = arg.GetString(0, null);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag2;
				textTable.AddColumn("type");
				textTable.AddColumn("capacity");
				textTable.AddColumn("pooled");
				textTable.AddColumn("active");
				textTable.AddColumn("max");
				textTable.AddColumn("hits");
				textTable.AddColumn("misses");
				textTable.AddColumn("spills");
				foreach (KeyValuePair<Type, Pool.IPoolCollection> keyValuePair in from x in Pool.Directory
				orderby x.Value.ItemsCreated descending
				select x)
				{
					Type key = keyValuePair.Key;
					Pool.IPoolCollection value = keyValuePair.Value;
					if (@string == null || key.ToString().Contains(@string))
					{
						textTable.AddRow(new string[]
						{
							key.ToString().Replace("System.Collections.Generic.", ""),
							flag ? value.ItemsCapacity.ToString() : value.ItemsCapacity.FormatNumberShort(),
							flag ? value.ItemsInStack.ToString() : value.ItemsInStack.FormatNumberShort(),
							flag ? value.ItemsInUse.ToString() : value.ItemsInUse.FormatNumberShort(),
							flag ? value.MaxItemsInUse.ToString() : value.MaxItemsInUse.FormatNumberShort(),
							flag ? value.ItemsTaken.ToString() : value.ItemsTaken.FormatNumberShort(),
							flag ? value.ItemsCreated.ToString() : value.ItemsCreated.FormatNumberShort(),
							flag ? value.ItemsSpilled.ToString() : value.ItemsSpilled.FormatNumberShort()
						});
					}
				}
				arg.ReplyWith(flag2 ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008C68 RID: 35944 RVA: 0x00322B84 File Offset: 0x00320D84
		[ClientVar]
		[ServerVar]
		public static void reset_max_pool_counter(ConsoleSystem.Arg arg)
		{
			if (Pool.Directory.Count == 0)
			{
				arg.ReplyWith("Memory pool is empty.");
				return;
			}
			foreach (Pool.IPoolCollection poolCollection in Pool.Directory.Values)
			{
				poolCollection.ResetMaxUsageCounter();
			}
			arg.ReplyWith("Reset max item counter of pool");
		}

		// Token: 0x06008C69 RID: 35945 RVA: 0x00322BF8 File Offset: 0x00320DF8
		[ClientVar]
		[ServerVar]
		public static void print_arraypool(ConsoleSystem.Arg arg)
		{
			bool flag = arg.HasArg("--json", false);
			string text = flag ? "[" : string.Empty;
			string table = Pool.<print_arraypool>g__PrintArrayPool|6_1<byte>(BaseNetwork.ArrayPool, flag);
			text += Pool.<print_arraypool>g__FormatTable|6_0("BaseNetwork.ArrayPool", table, flag);
			text += (flag ? "," : "\n");
			string table2 = Pool.<print_arraypool>g__PrintArrayPool|6_1<byte>(BufferStream.Shared.ArrayPool, flag);
			text += Pool.<print_arraypool>g__FormatTable|6_0("ProtocolParser.ArrayPool", table2, flag);
			if (flag)
			{
				text += "]";
			}
			arg.ReplyWith(text);
		}

		// Token: 0x06008C6A RID: 35946 RVA: 0x00322C8C File Offset: 0x00320E8C
		[ClientVar]
		[ServerVar]
		public static void print_prefabs(ConsoleSystem.Arg arg)
		{
			global::PrefabPoolCollection pool = global::GameManager.server.pool;
			if (pool.storage.Count == 0)
			{
				arg.ReplyWith("Prefab pool is empty.");
				return;
			}
			string @string = arg.GetString(0, string.Empty);
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("id");
				textTable.AddColumn("name");
				textTable.AddColumn("missed");
				textTable.AddColumn("count");
				textTable.AddColumn("target");
				textTable.AddColumn("added");
				textTable.AddColumn("removed");
				foreach (global::PrefabPool prefabPool in from x in pool.storage.Values
				orderby x.Missed descending
				select x)
				{
					string text = global::StringPool.Get(prefabPool.PrefabName).ToString();
					string prefabName = prefabPool.PrefabName;
					string text2 = prefabPool.Count.ToString();
					if (string.IsNullOrEmpty(@string) || prefabName.Contains(@string, CompareOptions.IgnoreCase))
					{
						textTable.AddRow(new string[]
						{
							text,
							Path.GetFileNameWithoutExtension(prefabName),
							text2,
							prefabPool.TargetCapacity.ToString(),
							prefabPool.Missed.ToString(),
							prefabPool.Pushed.ToString(),
							prefabPool.Popped.ToString()
						});
					}
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008C6B RID: 35947 RVA: 0x00322E9C File Offset: 0x0032109C
		[ServerVar]
		[ClientVar]
		public static void print_assets(ConsoleSystem.Arg arg)
		{
			if (AssetPool.storage.Count == 0)
			{
				arg.ReplyWith("Asset pool is empty.");
				return;
			}
			string @string = arg.GetString(0, string.Empty);
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("type");
				textTable.AddColumn("allocated");
				textTable.AddColumn("available");
				foreach (KeyValuePair<Type, AssetPool.Pool> keyValuePair in AssetPool.storage)
				{
					string text = keyValuePair.Key.ToString();
					string text2 = keyValuePair.Value.allocated.ToString();
					string text3 = keyValuePair.Value.available.ToString();
					if (string.IsNullOrEmpty(@string) || text.Contains(@string, CompareOptions.IgnoreCase))
					{
						textTable.AddRow(new string[]
						{
							text,
							text2,
							text3
						});
					}
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x06008C6C RID: 35948 RVA: 0x00322FE0 File Offset: 0x003211E0
		[ServerVar]
		[ClientVar]
		public static void clear_memory(ConsoleSystem.Arg arg)
		{
			Pool.Clear(arg.GetString(0, string.Empty));
		}

		// Token: 0x06008C6D RID: 35949 RVA: 0x00322FF4 File Offset: 0x003211F4
		[ServerVar]
		[ClientVar]
		public static void clear_prefabs(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, string.Empty);
			global::GameManager.server.pool.Clear(@string);
		}

		// Token: 0x06008C6E RID: 35950 RVA: 0x00323020 File Offset: 0x00321220
		[ClientVar]
		[ServerVar]
		public static void clear_assets(ConsoleSystem.Arg arg)
		{
			AssetPool.Clear(arg.GetString(0, string.Empty));
		}

		// Token: 0x06008C6F RID: 35951 RVA: 0x00323034 File Offset: 0x00321234
		[ClientVar]
		[ServerVar]
		public static void export_prefabs(ConsoleSystem.Arg arg)
		{
			global::PrefabPoolCollection pool = global::GameManager.server.pool;
			if (pool.storage.Count == 0)
			{
				arg.ReplyWith("Prefab pool is empty.");
				return;
			}
			string @string = arg.GetString(0, string.Empty);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<uint, global::PrefabPool> keyValuePair in pool.storage)
			{
				string arg2 = keyValuePair.Key.ToString();
				string text = global::StringPool.Get(keyValuePair.Key);
				string arg3 = keyValuePair.Value.Count.ToString();
				if (string.IsNullOrEmpty(@string) || text.Contains(@string, CompareOptions.IgnoreCase))
				{
					stringBuilder.AppendLine(string.Format("{0},{1},{2}", arg2, Path.GetFileNameWithoutExtension(text), arg3));
				}
			}
			File.WriteAllText("prefabs.csv", stringBuilder.ToString());
		}

		// Token: 0x06008C70 RID: 35952 RVA: 0x00323130 File Offset: 0x00321330
		[ClientVar]
		[ServerVar]
		public static void fill_prefabs(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, string.Empty);
			int @int = arg.GetInt(1, 0);
			global::PrefabPoolWarmup.Run(@string, @int);
		}

		// Token: 0x06008C73 RID: 35955 RVA: 0x0032317C File Offset: 0x0032137C
		[CompilerGenerated]
		internal static string <print_arraypool>g__FormatTable|6_0(string name, string table, bool toJson)
		{
			if (!toJson)
			{
				return name + "\n" + table;
			}
			return string.Concat(new string[]
			{
				"{\"name\":\"",
				name,
				"\",\"content\":",
				table,
				"}"
			});
		}

		// Token: 0x06008C74 RID: 35956 RVA: 0x003231BC File Offset: 0x003213BC
		[CompilerGenerated]
		internal static string <print_arraypool>g__PrintArrayPool|6_1<[IsUnmanaged] T>(ArrayPool<T> pool, bool toJson) where T : struct, ValueType
		{
			ConcurrentQueue<T[]>[] buffer = pool.GetBuffer();
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !toJson;
				textTable.ResizeColumns(5);
				textTable.AddColumn("index");
				textTable.AddColumn("size");
				textTable.AddColumn("bytes");
				textTable.AddColumn("count");
				textTable.AddColumn("memory");
				textTable.ResizeRows(buffer.Length);
				int num = sizeof(T);
				for (int i = 0; i < buffer.Length; i++)
				{
					int num2 = pool.IndexToSize(i);
					int num3 = num2 * num;
					int count = buffer[i].Count;
					int input = num3 * count;
					textTable.AddValue(i);
					textTable.AddValue(num2);
					textTable.AddValue(num2.FormatBytes(false));
					textTable.AddValue(count);
					textTable.AddValue(input.FormatBytes(false));
				}
				result = (toJson ? textTable.ToJson(false) : textTable.ToString());
			}
			return result;
		}

		// Token: 0x0400867A RID: 34426
		[ClientVar(ClientAdmin = true)]
		[ServerVar]
		public static int mode = 2;

		// Token: 0x0400867B RID: 34427
		[ClientVar]
		[ServerVar]
		public static bool prewarm = true;

		// Token: 0x0400867C RID: 34428
		[ServerVar]
		[ClientVar]
		public static bool enabled = true;

		// Token: 0x0400867D RID: 34429
		[ClientVar]
		[ServerVar]
		public static bool debug = false;
	}
}
