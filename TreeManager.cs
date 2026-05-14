using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002F0 RID: 752
public class TreeManager : global::BaseEntity
{
	// Token: 0x060030B7 RID: 12471 RVA: 0x00136F04 File Offset: 0x00135104
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TreeManager.OnRpcMessage", 0))
		{
			if (rpc == 1907121457U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestTrees ");
				}
				using (TimeWarning.New("SERVER_RequestTrees", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1907121457U, "SERVER_RequestTrees", this, player, 0UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_RequestTrees(msg2);
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_RequestTrees", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060030B8 RID: 12472 RVA: 0x001370B4 File Offset: 0x001352B4
	public static Vector3 ProtoHalf3ToVec3(ProtoBuf.Half3 half3)
	{
		return new Vector3
		{
			x = Mathf.HalfToFloat((ushort)half3.x),
			y = Mathf.HalfToFloat((ushort)half3.y),
			z = Mathf.HalfToFloat((ushort)half3.z)
		};
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x00137104 File Offset: 0x00135304
	public static ProtoBuf.Half3 Vec3ToProtoHalf3(Vector3 vec3)
	{
		return new ProtoBuf.Half3
		{
			x = (uint)Mathf.FloatToHalf(vec3.x),
			y = (uint)Mathf.FloatToHalf(vec3.y),
			z = (uint)Mathf.FloatToHalf(vec3.z)
		};
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x00137150 File Offset: 0x00135350
	public int GetTreeCount()
	{
		if (global::TreeManager.server == this)
		{
			return global::TreeManager.entities.Count;
		}
		return -1;
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x0013716C File Offset: 0x0013536C
	public override void ServerInit()
	{
		base.ServerInit();
		global::TreeManager.server = this;
		this.InitTreeGrid();
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x00137180 File Offset: 0x00135380
	private void InitTreeGrid()
	{
		if (global::TreeManager.CellSize <= 0)
		{
			global::TreeManager.CellSize = 100;
		}
		this.gridSize = (int)Mathf.Ceil(global::World.Size / (float)global::TreeManager.CellSize);
		this.gridSize = Math.Clamp(this.gridSize, 1, 512);
		if (this.gridSize == 512)
		{
			global::TreeManager.CellSize = (int)Mathf.Ceil(global::World.Size / (float)this.gridSize);
		}
		global::RustLog.Log<int, int>(global::RustLog.EntryType.Network, 1, null, "TreeManager: using {0}x{0} grid with cell size {1}", this.gridSize, global::TreeManager.CellSize);
		this.treesGrid = new List<global::TreeManager.TreeCell>(this.gridSize * this.gridSize);
		for (int i = 0; i < this.gridSize * this.gridSize; i++)
		{
			global::TreeManager.TreeCell treeCell = default(global::TreeManager.TreeCell);
			treeCell.TreeList = new TreeList();
			treeCell.TreeList.trees = new List<ProtoBuf.Tree>();
			treeCell.SerializedCell = new MemoryStream();
			this.treesGrid.Add(treeCell);
		}
		foreach (global::BaseEntity baseEntity in global::TreeManager.entities)
		{
			Vector2i vector2i = global::TreeManager.ToCellIndices(baseEntity.ServerWorldPosition);
			ProtoBuf.Tree tree = Facepunch.Pool.Get<ProtoBuf.Tree>();
			global::TreeManager.ExtractTreeNetworkData(baseEntity, tree);
			this.treesGrid[vector2i.y * this.gridSize + vector2i.x].TreeList.trees.Add(tree);
		}
		foreach (global::TreeManager.TreeCell treeCell2 in this.treesGrid)
		{
			treeCell2.TreeList.WriteToStream(treeCell2.SerializedCell, false, 2097152);
		}
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x00137358 File Offset: 0x00135558
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.InitTreeGrid();
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x00137368 File Offset: 0x00135568
	public void SendPendingTrees()
	{
		this.playersToProcess.RemoveAll((global::TreeManager.ToProcess record) => record.Player == null);
		if (this.playersToProcess.IsEmpty<global::TreeManager.ToProcess>())
		{
			return;
		}
		this.playersToProcess.Sort((global::TreeManager.ToProcess left, global::TreeManager.ToProcess right) => right.Left - left.Left);
		Stopwatch stopwatch = Facepunch.Pool.Get<Stopwatch>();
		Stopwatch stopwatch2 = Facepunch.Pool.Get<Stopwatch>();
		stopwatch.Start();
		int num = 0;
		while (num < this.playersToProcess.Count && stopwatch.Elapsed.TotalMilliseconds <= (double)global::TreeManager.UpdateBudgetMS)
		{
			using (TimeWarning.New("Player", 0))
			{
				stopwatch2.Restart();
				global::TreeManager.ToProcess toProcess = this.playersToProcess[num];
				Vector2i vector2i = global::TreeManager.ToCellIndices(toProcess.Player.ServerWorldPosition);
				if (toProcess.OldCellIndex != vector2i.y * this.gridSize + vector2i.x)
				{
					toProcess.LastProcessedIndex = -1;
					toProcess.Range = 1;
					toProcess.OldCellIndex = vector2i.y * this.gridSize + vector2i.x;
				}
				int num2 = toProcess.Range;
				while (stopwatch2.Elapsed.TotalMilliseconds < (double)global::TreeManager.PlayerBudgetMS && toProcess.Left > 0)
				{
					int num3 = Math.Max(vector2i.x - num2 / 2, 0);
					int num4 = Math.Max(vector2i.y - num2 / 2, 0);
					int num5 = Math.Min(num3 + num2, this.gridSize - 1);
					int num6 = Math.Min(num4 + num2, this.gridSize - 1);
					for (int i = num3; i <= num5; i++)
					{
						if (global::TreeManager.<SendPendingTrees>g__SendToPlayer|21_3(num4 * this.gridSize + i, ref toProcess) && stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
						{
							stopwatch2.Stop();
							break;
						}
					}
					if (stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
					{
						stopwatch2.Stop();
						break;
					}
					if (num6 - num4 > 1)
					{
						for (int j = num4 + 1; j <= num6 - 1; j++)
						{
							if (global::TreeManager.<SendPendingTrees>g__SendToPlayer|21_3(j * this.gridSize + num3, ref toProcess) && stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
							{
								stopwatch2.Stop();
								break;
							}
							if (num5 != num3 && global::TreeManager.<SendPendingTrees>g__SendToPlayer|21_3(j * this.gridSize + num5, ref toProcess) && stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
							{
								stopwatch2.Stop();
								break;
							}
						}
					}
					if (stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
					{
						stopwatch2.Stop();
						break;
					}
					if (num6 != num4)
					{
						for (int k = num3; k <= num5; k++)
						{
							if (global::TreeManager.<SendPendingTrees>g__SendToPlayer|21_3(num6 * this.gridSize + k, ref toProcess) && stopwatch2.Elapsed.TotalMilliseconds >= (double)global::TreeManager.PlayerBudgetMS)
							{
								stopwatch2.Stop();
								break;
							}
						}
					}
					if (stopwatch2.IsRunning)
					{
						num2++;
						toProcess.LastProcessedIndex = -1;
					}
				}
				toProcess.Range = num2;
				stopwatch2.Stop();
				global::TreeManager.ToProcess.Telemetry stats = toProcess.Stats;
				stats.IterativeTime += stopwatch2.Elapsed;
				stats.FramesToComplete++;
				toProcess.Stats = stats;
				this.playersToProcess[num] = toProcess;
			}
			num++;
		}
		Facepunch.Pool.FreeUnmanaged(ref stopwatch2);
		Facepunch.Pool.FreeUnmanaged(ref stopwatch);
		this.playersToProcess.RemoveAll(delegate(global::TreeManager.ToProcess record)
		{
			if (record.Left == 0)
			{
				record.Stats.Report(record.Player);
				return true;
			}
			return false;
		});
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x00137758 File Offset: 0x00135958
	public static void StartTreesBatch(global::BasePlayer player)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num = global::TreeManager.server.gridSize * global::TreeManager.server.gridSize;
		BitArray bitArray = new BitArray(num);
		Vector2i vector2i = global::TreeManager.ToCellIndices(player.ServerWorldPosition);
		int num2 = Math.Max(vector2i.x - 1, 0);
		int num3 = Math.Max(vector2i.y - 1, 0);
		int num4 = Math.Min(num2 + 3, global::TreeManager.server.gridSize - 1);
		int num5 = Math.Min(num3 + 3, global::TreeManager.server.gridSize - 1);
		for (int i = num3; i <= num5; i++)
		{
			for (int j = num2; j <= num4; j++)
			{
				int index = i * global::TreeManager.server.gridSize + j;
				global::TreeManager.TreeCell treeCell = global::TreeManager.server.treesGrid[index];
				if (!treeCell.TreeList.trees.IsEmpty<ProtoBuf.Tree>())
				{
					if (global::TreeManager.UseLazySerialization && treeCell.IsDirty)
					{
						using (TimeWarning.New("LazySerialize", 0))
						{
							treeCell.SerializedCell.SetLength(0L);
							treeCell.TreeList.WriteToStream(treeCell.SerializedCell, false, 2097152);
							treeCell.IsDirty = false;
							global::TreeManager.server.treesGrid[index] = treeCell;
						}
					}
					global::TreeManager.server.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveTrees", player), treeCell.SerializedCell);
				}
				bitArray[index] = true;
				num--;
			}
		}
		stopwatch.Stop();
		global::TreeManager.ToProcess item = new global::TreeManager.ToProcess
		{
			Player = player,
			SentCells = bitArray,
			Left = num,
			Range = 4,
			OldCellIndex = vector2i.y * global::TreeManager.server.gridSize + vector2i.x,
			LastProcessedIndex = -1,
			Stats = new global::TreeManager.ToProcess.Telemetry
			{
				InitialTime = stopwatch.Elapsed,
				FramesToComplete = 1
			}
		};
		global::TreeManager.server.playersToProcess.Add(item);
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x00137984 File Offset: 0x00135B84
	private static Vector2i ToCellIndices(Vector3 worldPos)
	{
		float num = global::World.Size / 2f;
		Vector2 vector = worldPos.XZ2D() + new Vector2(num, num);
		vector.x = Mathf.Clamp(vector.x, 0f, global::World.Size - 1U);
		vector.y = Mathf.Clamp(vector.y, 0f, global::World.Size - 1U);
		return new Vector2i((int)(vector.x / (float)global::TreeManager.CellSize), (int)(vector.y / (float)global::TreeManager.CellSize));
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x00137A14 File Offset: 0x00135C14
	public static void OnTreeDestroyed(global::BaseEntity billboardEntity)
	{
		global::TreeManager.entities.Remove(billboardEntity);
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isQuitting)
		{
			return;
		}
		using (TimeWarning.New("TreeManager.OnTreeDestroyed", 0))
		{
			Vector2i vector2i = global::TreeManager.ToCellIndices(billboardEntity.ServerWorldPosition);
			int index = vector2i.y * global::TreeManager.server.gridSize + vector2i.x;
			global::TreeManager.TreeCell treeCell = global::TreeManager.server.treesGrid[index];
			List<ProtoBuf.Tree> trees = treeCell.TreeList.trees;
			int i = 0;
			while (i < trees.Count)
			{
				if (trees[i].netId == billboardEntity.net.ID)
				{
					ProtoBuf.Tree tree = trees[i];
					Facepunch.Pool.Free<ProtoBuf.Tree>(ref tree);
					trees.RemoveAt(i);
					if (global::TreeManager.UseLazySerialization)
					{
						treeCell.IsDirty = true;
						global::TreeManager.server.treesGrid[index] = treeCell;
						break;
					}
					treeCell.SerializedCell.SetLength(0L);
					treeCell.TreeList.WriteToStream(treeCell.SerializedCell, false, 2097152);
					break;
				}
				else
				{
					i++;
				}
			}
			global::TreeManager.server.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_TreeDestroyed"), billboardEntity.net.ID);
		}
	}

	// Token: 0x060030C2 RID: 12482 RVA: 0x00137B74 File Offset: 0x00135D74
	public static void OnTreeSpawned(global::BaseEntity billboardEntity)
	{
		if (billboardEntity.net.group != null && billboardEntity.net.group.restricted)
		{
			return;
		}
		global::TreeManager.entities.Add(billboardEntity);
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isQuitting)
		{
			return;
		}
		using (TimeWarning.New("TreeManager.OnTreeSpawned", 0))
		{
			Vector2i vector2i = global::TreeManager.ToCellIndices(billboardEntity.ServerWorldPosition);
			int index = vector2i.y * global::TreeManager.server.gridSize + vector2i.x;
			ProtoBuf.Tree tree = Facepunch.Pool.Get<ProtoBuf.Tree>();
			global::TreeManager.ExtractTreeNetworkData(billboardEntity, tree);
			global::TreeManager.TreeCell treeCell = global::TreeManager.server.treesGrid[index];
			treeCell.TreeList.trees.Add(tree);
			if (global::TreeManager.UseLazySerialization)
			{
				treeCell.IsDirty = true;
				global::TreeManager.server.treesGrid[index] = treeCell;
			}
			else
			{
				treeCell.SerializedCell.SetLength(0L);
				treeCell.TreeList.WriteToStream(treeCell.SerializedCell, false, 2097152);
			}
			List<Connection> list = Facepunch.Pool.Get<List<Connection>>();
			foreach (Connection connection in global::TreeManager.server.net.group.subscribers)
			{
				bool flag = true;
				for (int i = 0; i < global::TreeManager.server.playersToProcess.Count; i++)
				{
					global::TreeManager.ToProcess toProcess = global::TreeManager.server.playersToProcess[i];
					if (toProcess.Player.Connection == connection && !toProcess.SentCells[index])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(connection);
				}
			}
			if (!list.IsEmpty<Connection>())
			{
				using (ProtoBuf.Tree tree2 = Facepunch.Pool.Get<ProtoBuf.Tree>())
				{
					global::TreeManager.ExtractTreeNetworkData(billboardEntity, tree2);
					global::TreeManager.server.ClientRPC(global::RpcTarget.Players("CLIENT_TreeSpawned", list), tree2);
				}
			}
			Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
		}
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x00137DB0 File Offset: 0x00135FB0
	private static void ExtractTreeNetworkData(global::BaseEntity billboardEntity, ProtoBuf.Tree tree)
	{
		tree.netId = billboardEntity.net.ID;
		tree.prefabId = billboardEntity.prefabID;
		tree.position = global::TreeManager.Vec3ToProtoHalf3(billboardEntity.transform.position);
		tree.scale = billboardEntity.transform.lossyScale.y;
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x00137E08 File Offset: 0x00136008
	public static void SendSnapshot(global::BasePlayer player)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		BufferList<global::BaseEntity> values = global::TreeManager.entities.Values;
		TreeList treeList = null;
		for (int i = 0; i < values.Count; i++)
		{
			global::BaseEntity billboardEntity = values[i];
			ProtoBuf.Tree tree = Facepunch.Pool.Get<ProtoBuf.Tree>();
			global::TreeManager.ExtractTreeNetworkData(billboardEntity, tree);
			if (treeList == null)
			{
				treeList = Facepunch.Pool.Get<TreeList>();
				treeList.trees = Facepunch.Pool.Get<List<ProtoBuf.Tree>>();
			}
			treeList.trees.Add(tree);
			if (treeList.trees.Count >= ConVar.Server.maxpacketsize_globaltrees)
			{
				global::TreeManager.server.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveTrees", player), treeList);
				treeList.Dispose();
				treeList = null;
			}
		}
		if (treeList != null)
		{
			global::TreeManager.server.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveTrees", player), treeList);
			treeList.Dispose();
		}
		stopwatch.Stop();
		global::RustLog.Log<double, int, global::BasePlayer>(global::RustLog.EntryType.Network, 1, player.gameObject, "Took {0}ms to send {1} global trees to {2}", stopwatch.Elapsed.TotalMilliseconds, values.Count, player);
	}

	// Token: 0x060030C5 RID: 12485 RVA: 0x00137EF0 File Offset: 0x001360F0
	[global::BaseEntity.RPC_Server.CallsPerSecond(0UL)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_RequestTrees(global::BaseEntity.RPCMessage msg)
	{
		if (global::TreeManager.EnableTreeStreaming)
		{
			global::TreeManager.StartTreesBatch(msg.player);
			return;
		}
		global::TreeManager.SendSnapshot(msg.player);
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x00137F64 File Offset: 0x00136164
	[CompilerGenerated]
	internal static bool <SendPendingTrees>g__SendToPlayer|21_3(int index, ref global::TreeManager.ToProcess record)
	{
		if (record.LastProcessedIndex >= index || record.SentCells[index])
		{
			return false;
		}
		record.LastProcessedIndex = index;
		record.SentCells[index] = true;
		record.Left--;
		UnityEngine.Debug.Assert(record.Left >= 0);
		global::TreeManager.TreeCell treeCell = global::TreeManager.server.treesGrid[index];
		if (treeCell.TreeList.trees.IsEmpty<ProtoBuf.Tree>())
		{
			return false;
		}
		if (global::TreeManager.UseLazySerialization && treeCell.IsDirty)
		{
			using (TimeWarning.New("LazySerialize", 0))
			{
				treeCell.SerializedCell.SetLength(0L);
				treeCell.TreeList.WriteToStream(treeCell.SerializedCell, false, 2097152);
				treeCell.IsDirty = false;
				global::TreeManager.server.treesGrid[index] = treeCell;
			}
		}
		bool result;
		using (TimeWarning.New("RPC", 0))
		{
			global::TreeManager.server.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveTrees", record.Player), treeCell.SerializedCell);
			result = true;
		}
		return result;
	}

	// Token: 0x04001C2A RID: 7210
	public static ListHashSet<global::BaseEntity> entities = new ListHashSet<global::BaseEntity>();

	// Token: 0x04001C2B RID: 7211
	public static global::TreeManager server;

	// Token: 0x04001C2C RID: 7212
	[ServerVar]
	public static bool EnableTreeStreaming = true;

	// Token: 0x04001C2D RID: 7213
	[ServerVar]
	public static float PlayerBudgetMS = 0.01f;

	// Token: 0x04001C2E RID: 7214
	[ServerVar]
	public static float UpdateBudgetMS = 1f;

	// Token: 0x04001C2F RID: 7215
	private const string CellSizeHelp = "Define cell size(in m) of a grid for trees  - only has effect on world load and must be > 1. This affects how much data we send per tree cell(bigger the cell - more trees we have to send). The smaller the cell, the more cells we have to process and the more memory we need per player to track what's left to send(gridSize ^ 2 / 8 bytes). We readjust CellSize to ensure gridSize never exceeds 512.";

	// Token: 0x04001C30 RID: 7216
	[ServerVar(Help = "Define cell size(in m) of a grid for trees  - only has effect on world load and must be > 1. This affects how much data we send per tree cell(bigger the cell - more trees we have to send). The smaller the cell, the more cells we have to process and the more memory we need per player to track what's left to send(gridSize ^ 2 / 8 bytes). We readjust CellSize to ensure gridSize never exceeds 512.")]
	public static int CellSize = 100;

	// Token: 0x04001C31 RID: 7217
	private const string UseLazySerializationHelp = "Instead of reserializing grid cell on every tree add/removal(which can cost 0.25ms on 4.5k world), defer it to the streaming update. This reduces amount of times we need to serialize the tree list, but causes the player queue to take longer to process, as that's where evaluation happens.";

	// Token: 0x04001C32 RID: 7218
	[ServerVar(Help = "Instead of reserializing grid cell on every tree add/removal(which can cost 0.25ms on 4.5k world), defer it to the streaming update. This reduces amount of times we need to serialize the tree list, but causes the player queue to take longer to process, as that's where evaluation happens.")]
	public static bool UseLazySerialization = true;

	// Token: 0x04001C33 RID: 7219
	private List<global::TreeManager.ToProcess> playersToProcess = new List<global::TreeManager.ToProcess>(100);

	// Token: 0x04001C34 RID: 7220
	private int gridSize = 64;

	// Token: 0x04001C35 RID: 7221
	[NonSerialized]
	public List<global::TreeManager.TreeCell> treesGrid;

	// Token: 0x020002F1 RID: 753
	private struct ToProcess
	{
		// Token: 0x04001C36 RID: 7222
		public global::BasePlayer Player;

		// Token: 0x04001C37 RID: 7223
		public BitArray SentCells;

		// Token: 0x04001C38 RID: 7224
		public int Left;

		// Token: 0x04001C39 RID: 7225
		public int Range;

		// Token: 0x04001C3A RID: 7226
		public int OldCellIndex;

		// Token: 0x04001C3B RID: 7227
		public int LastProcessedIndex;

		// Token: 0x04001C3C RID: 7228
		public global::TreeManager.ToProcess.Telemetry Stats;

		// Token: 0x020002F2 RID: 754
		public struct Telemetry
		{
			// Token: 0x060030C9 RID: 12489 RVA: 0x0013809C File Offset: 0x0013629C
			public void Report(global::BasePlayer player)
			{
				TimeSpan timeSpan = this.InitialTime + this.IterativeTime;
				TimeSpan t = new TimeSpan((long)(global::TreeManager.PlayerBudgetMS * 10000f * (float)this.FramesToComplete));
				TimeSpan timeSpan2 = timeSpan - t;
				TimeSpan timeSpan3 = timeSpan / (double)this.FramesToComplete;
				global::RustLog.Log<double, double, double, double, double>(global::RustLog.EntryType.Network, 1, player.gameObject, "TreeManager: Initial: {0}ms, Iterative: {1}ms, Total: {2}ms({3}ms/frame), Overspent: {4}ms", this.InitialTime.TotalMilliseconds, this.IterativeTime.TotalMilliseconds, timeSpan.TotalMilliseconds, timeSpan3.TotalMilliseconds, timeSpan2.TotalMilliseconds);
			}

			// Token: 0x04001C3D RID: 7229
			public TimeSpan InitialTime;

			// Token: 0x04001C3E RID: 7230
			public TimeSpan IterativeTime;

			// Token: 0x04001C3F RID: 7231
			public int FramesToComplete;
		}
	}

	// Token: 0x020002F3 RID: 755
	public struct TreeCell
	{
		// Token: 0x04001C40 RID: 7232
		public TreeList TreeList;

		// Token: 0x04001C41 RID: 7233
		public MemoryStream SerializedCell;

		// Token: 0x04001C42 RID: 7234
		public bool IsDirty;
	}
}
