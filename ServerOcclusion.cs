using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using ConVar;
using Facepunch;
using Network;
using Network.Visibility;
using ServerOcclusionJobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000CED RID: 3309
public static class ServerOcclusion
{
	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x06005E47 RID: 24135 RVA: 0x00215A74 File Offset: 0x00213C74
	// (set) Token: 0x06005E48 RID: 24136 RVA: 0x00215A7C File Offset: 0x00213C7C
	public static bool OcclusionEnabled { get; set; } = true;

	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x06005E49 RID: 24137 RVA: 0x00215A84 File Offset: 0x00213C84
	// (set) Token: 0x06005E4A RID: 24138 RVA: 0x00215A8C File Offset: 0x00213C8C
	public static bool OcclusionIncludeRocks { get; set; } = true;

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x06005E4B RID: 24139 RVA: 0x00215A94 File Offset: 0x00213C94
	public static float OcclusionPollRate
	{
		get
		{
			return 2f;
		}
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x06005E4C RID: 24140 RVA: 0x00215A9C File Offset: 0x00213C9C
	public static int MinOcclusionDistance
	{
		get
		{
			return 25;
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x06005E4D RID: 24141 RVA: 0x00215AA0 File Offset: 0x00213CA0
	// (set) Token: 0x06005E4E RID: 24142 RVA: 0x00215AA8 File Offset: 0x00213CA8
	public static bool DisableNewOcclusionGroups { get; set; } = true;

	// Token: 0x06005E4F RID: 24143 RVA: 0x00215AB0 File Offset: 0x00213CB0
	public static int GetGridIndex(int x, int y, int z)
	{
		return z * global::ServerOcclusion.ChunkCountX * global::ServerOcclusion.ChunkCountY + y * global::ServerOcclusion.ChunkCountX + x;
	}

	// Token: 0x06005E50 RID: 24144 RVA: 0x00215ACC File Offset: 0x00213CCC
	public static int GetSubGridIndex(int x, int y, int z)
	{
		return z * global::ServerOcclusion.SubChunkCountX * global::ServerOcclusion.SubChunkCountY + y * global::ServerOcclusion.SubChunkCountX + x;
	}

	// Token: 0x06005E51 RID: 24145 RVA: 0x00215AE8 File Offset: 0x00213CE8
	public static int GetGrid(float position, float axis)
	{
		return Mathf.RoundToInt(position / 16f + axis / 16f);
	}

	// Token: 0x06005E52 RID: 24146 RVA: 0x00215B00 File Offset: 0x00213D00
	public static global::ServerOcclusion.Grid GetGrid(Vector3 position)
	{
		int grid = global::ServerOcclusion.GetGrid(position.x, global::ServerOcclusion.AxisX);
		int grid2 = global::ServerOcclusion.GetGrid(position.y, global::ServerOcclusion.AxisY);
		int grid3 = global::ServerOcclusion.GetGrid(position.z, global::ServerOcclusion.AxisZ);
		if (global::ServerOcclusion.IsValidGrid(grid, grid2, grid3))
		{
			return new global::ServerOcclusion.Grid(grid, grid2, grid3);
		}
		return default(global::ServerOcclusion.Grid);
	}

	// Token: 0x06005E53 RID: 24147 RVA: 0x00215B5C File Offset: 0x00213D5C
	public static int GetSubGrid(float position, float axis)
	{
		return Mathf.RoundToInt(position / 2f + axis / 2f);
	}

	// Token: 0x06005E54 RID: 24148 RVA: 0x00215B74 File Offset: 0x00213D74
	public static global::ServerOcclusion.SubGrid GetSubGrid(Vector3 position)
	{
		int subGrid = global::ServerOcclusion.GetSubGrid(position.x, global::ServerOcclusion.AxisX);
		int subGrid2 = global::ServerOcclusion.GetSubGrid(position.y, global::ServerOcclusion.AxisY);
		int subGrid3 = global::ServerOcclusion.GetSubGrid(position.z, global::ServerOcclusion.AxisZ);
		if (global::ServerOcclusion.IsValidSubGrid(subGrid, subGrid2, subGrid3))
		{
			return new global::ServerOcclusion.SubGrid(subGrid, subGrid2, subGrid3);
		}
		return default(global::ServerOcclusion.SubGrid);
	}

	// Token: 0x06005E55 RID: 24149 RVA: 0x00215BD0 File Offset: 0x00213DD0
	public static bool IsBlocked(int x, int y, int z)
	{
		int num;
		int x2 = Math.DivRem(x, 8, out num);
		int num2;
		int y2 = Math.DivRem(y, 8, out num2);
		int num3;
		int z2 = Math.DivRem(z, 8, out num3);
		int gridIndex = global::ServerOcclusion.GetGridIndex(x2, y2, z2);
		NativeBitArray nativeBitArray = global::ServerOcclusion.IsValidGrid(x2, y2, z2) ? global::ServerOcclusion.OcclusionSubGridBlocked[gridIndex] : default(NativeBitArray);
		int pos = num3 * 8 * 8 + num2 * 8 + num;
		return nativeBitArray.IsCreated && nativeBitArray.IsSet(pos);
	}

	// Token: 0x06005E56 RID: 24150 RVA: 0x00215C4C File Offset: 0x00213E4C
	public static bool IsBlocked(global::ServerOcclusion.SubGrid sub)
	{
		return global::ServerOcclusion.IsBlocked(sub.x, sub.y, sub.z);
	}

	// Token: 0x06005E57 RID: 24151 RVA: 0x00215C68 File Offset: 0x00213E68
	public static bool IsValidGrid(int x, int y, int z)
	{
		return x >= 0 && y >= 0 && z >= 0 && x < global::ServerOcclusion.ChunkCountX && y < global::ServerOcclusion.ChunkCountY && z < global::ServerOcclusion.ChunkCountZ;
	}

	// Token: 0x06005E58 RID: 24152 RVA: 0x00215C94 File Offset: 0x00213E94
	public static bool IsValidSubGrid(int x, int y, int z)
	{
		return x >= 0 && y >= 0 && z >= 0 && x < global::ServerOcclusion.SubChunkCountX && y < global::ServerOcclusion.SubChunkCountY && z < global::ServerOcclusion.SubChunkCountZ;
	}

	// Token: 0x06005E59 RID: 24153 RVA: 0x00215CC0 File Offset: 0x00213EC0
	public static void CalculatePathBetweenGrids(global::ServerOcclusion.SubGrid grid1, global::ServerOcclusion.SubGrid grid2, out bool pathBlocked)
	{
		pathBlocked = false;
		NativeReference<bool> returnHolder = global::ServerOcclusion.ReturnHolder;
		ServerOcclusionJobs.CalculatePathBetweenGridsJob calculatePathBetweenGridsJob = new ServerOcclusionJobs.CalculatePathBetweenGridsJob
		{
			From = grid1,
			To = grid2,
			PathBlocked = returnHolder,
			Grid = new ServerOcclusionJobs.GridDefinition
			{
				OcclusionSubGridBlocked = global::ServerOcclusion.OcclusionSubGridBlocked.AsReadOnly(),
				ChunkCount = new int3(global::ServerOcclusion.ChunkCountX, global::ServerOcclusion.ChunkCountY, global::ServerOcclusion.ChunkCountZ),
				SubChunkCount = new int3(global::ServerOcclusion.SubChunkCountX, global::ServerOcclusion.SubChunkCountY, global::ServerOcclusion.SubChunkCountZ)
			},
			BlockedGridThreshold = ConVar.AntiHack.server_occlusion_blocked_grid_threshold,
			NeighbourThreshold = ConVar.AntiHack.server_occlusion_neighbour_threshold,
			UseNeighbourThresholds = ConVar.AntiHack.server_occlusion_use_neighbour_thresholds
		};
		ref calculatePathBetweenGridsJob.RunByRef<ServerOcclusionJobs.CalculatePathBetweenGridsJob>();
		pathBlocked = returnHolder.Value;
	}

	// Token: 0x06005E5A RID: 24154 RVA: 0x00215D84 File Offset: 0x00213F84
	public static JobHandle CalculatePathsBetweenGridsJob([TupleElementNames(new string[]
	{
		"from",
		"to"
	})] NativeArray<ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid>>.ReadOnly paths, NativeArray<bool> pathsBlocked)
	{
		ServerOcclusionJobs.CalculatePathsBetweenGridsJob calculatePathsBetweenGridsJob = new ServerOcclusionJobs.CalculatePathsBetweenGridsJob
		{
			Paths = paths,
			PathsBlocked = pathsBlocked,
			Grid = new ServerOcclusionJobs.GridDefinition
			{
				OcclusionSubGridBlocked = global::ServerOcclusion.OcclusionSubGridBlocked.AsReadOnly(),
				ChunkCount = new int3(global::ServerOcclusion.ChunkCountX, global::ServerOcclusion.ChunkCountY, global::ServerOcclusion.ChunkCountZ),
				SubChunkCount = new int3(global::ServerOcclusion.SubChunkCountX, global::ServerOcclusion.SubChunkCountY, global::ServerOcclusion.SubChunkCountZ)
			},
			BlockedGridThreshold = ConVar.AntiHack.server_occlusion_blocked_grid_threshold,
			NeighbourThreshold = ConVar.AntiHack.server_occlusion_neighbour_threshold,
			UseNeighbourThresholds = ConVar.AntiHack.server_occlusion_use_neighbour_thresholds
		};
		return ref calculatePathsBetweenGridsJob.ScheduleBatchByRef(paths.Length, 64, default(JobHandle));
	}

	// Token: 0x06005E5B RID: 24155 RVA: 0x00215E40 File Offset: 0x00214040
	public static void SetupGrid()
	{
		Vector3 size = global::TerrainMeta.Size;
		global::ServerOcclusion.ChunkCountX = Mathf.Max(Mathf.CeilToInt(size.x / 16f), 1);
		global::ServerOcclusion.ChunkCountY = Mathf.Max(Mathf.CeilToInt((float)global::ServerOcclusion.MaxY / 16f), 1);
		global::ServerOcclusion.ChunkCountZ = Mathf.Max(Mathf.CeilToInt(size.z / 16f), 1);
		global::ServerOcclusion.SubChunkCountX = Mathf.Max(Mathf.CeilToInt(size.x / 2f), 1);
		global::ServerOcclusion.SubChunkCountY = Mathf.Max(Mathf.CeilToInt((float)global::ServerOcclusion.MaxY / 2f), 1);
		global::ServerOcclusion.SubChunkCountZ = Mathf.Max(Mathf.CeilToInt(size.z / 2f), 1);
		global::ServerOcclusion.AxisX = global::TerrainMeta.Size.x / 2f;
		global::ServerOcclusion.AxisY = (float)(global::ServerOcclusion.MaxY / 2);
		global::ServerOcclusion.AxisZ = global::TerrainMeta.Size.z / 2f;
		ref global::ServerOcclusion.ReturnHolder.SafeDispose<bool>();
		global::ServerOcclusion.ReturnHolder = new NativeReference<bool>(Allocator.Persistent, NativeArrayOptions.ClearMemory);
		bool server_occlusion_save_grid = ConVar.AntiHack.server_occlusion_save_grid;
		if (!server_occlusion_save_grid || !global::ServerOcclusion.ReadGridFromFile(global::ServerOcclusion.SubGridFilePath))
		{
			global::ServerOcclusion.GenerateOcclusionGrid();
			if (server_occlusion_save_grid)
			{
				global::ServerOcclusion.WriteGridToFile(global::ServerOcclusion.ChunkCountX * global::ServerOcclusion.ChunkCountY * global::ServerOcclusion.ChunkCountZ, global::ServerOcclusion.OcclusionSubGridBlocked);
			}
		}
		foreach (global::BasePlayer basePlayer in global::BasePlayer.allPlayerList)
		{
			if (global::ServerOcclusion.OcclusionEnabled && basePlayer.SupportsServerOcclusion())
			{
				basePlayer.SubGrid = global::ServerOcclusion.GetSubGrid(basePlayer.GetOcclusionOffset());
				if (global::ServerOcclusion.DisableNewOcclusionGroups)
				{
					ListHashSet<Network.Visibility.Group> listHashSet = Facepunch.Pool.Get<ListHashSet<Network.Visibility.Group>>();
					Network.Net.sv.visibility.GetVisibleFromFar(basePlayer.net.group, listHashSet);
					basePlayer.OcclusionSubscribedTo(basePlayer.net.group);
					for (int i = 0; i < listHashSet.Count; i++)
					{
						basePlayer.OcclusionSubscribedTo(listHashSet[i]);
					}
					Facepunch.Pool.FreeUnmanaged<Network.Visibility.Group>(ref listHashSet);
				}
			}
		}
	}

	// Token: 0x06005E5C RID: 24156 RVA: 0x00216044 File Offset: 0x00214244
	public static void Dispose()
	{
		if (global::ServerOcclusion.OcclusionSubGridBlocked.IsCreated)
		{
			for (int i = 0; i < global::ServerOcclusion.OcclusionSubGridBlocked.Length; i++)
			{
				NativeBitArray nativeBitArray = global::ServerOcclusion.OcclusionSubGridBlocked[i];
				if (nativeBitArray.IsCreated)
				{
					nativeBitArray.Dispose();
				}
			}
			global::ServerOcclusion.OcclusionSubGridBlocked.Dispose();
		}
		if (global::ServerOcclusion.ReturnHolder.IsCreated)
		{
			global::ServerOcclusion.ReturnHolder.Dispose();
		}
	}

	// Token: 0x06005E5D RID: 24157 RVA: 0x002160B0 File Offset: 0x002142B0
	private static void WriteGridToFile(int length, NativeArray<NativeBitArray> data)
	{
		try
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(global::ServerOcclusion.SubGridFilePath, FileMode.Create)))
			{
				binaryWriter.Write(length);
				binaryWriter.Write(global::ServerOcclusion.OcclusionIncludeRocks);
				foreach (NativeBitArray nativeBitArray in data)
				{
					if (!nativeBitArray.IsCreated)
					{
						binaryWriter.Write(0);
					}
					else
					{
						binaryWriter.Write(nativeBitArray.Length);
						byte[] array = new byte[(nativeBitArray.Length + 7) / 8];
						nativeBitArray.AsNativeArray<byte>().CopyTo(array);
						binaryWriter.Write(array);
					}
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
		}
	}

	// Token: 0x06005E5E RID: 24158 RVA: 0x00216198 File Offset: 0x00214398
	public static bool ReadGridFromFile(string path)
	{
		bool result;
		try
		{
			if (!File.Exists(path))
			{
				result = false;
			}
			else
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				using (BinaryReader binaryReader = new BinaryReader(File.Open(path, FileMode.Open)))
				{
					int num = binaryReader.ReadInt32();
					if (binaryReader.ReadBoolean() != global::ServerOcclusion.OcclusionIncludeRocks)
					{
						UnityEngine.Debug.LogWarning("Grid file and occlusion parameters don't match, rebuilding grid");
						binaryReader.Close();
						File.Delete(path);
						return false;
					}
					global::ServerOcclusion.OcclusionSubGridBlocked = new NativeArray<NativeBitArray>(num, Allocator.Persistent, NativeArrayOptions.ClearMemory);
					for (int i = 0; i < num; i++)
					{
						int num2 = binaryReader.ReadInt32();
						if (num2 != 0)
						{
							byte[] array = binaryReader.ReadBytes((num2 + 7) / 8);
							global::ServerOcclusion.OcclusionSubGridBlocked[i] = new NativeBitArray(num2, Allocator.Persistent, NativeArrayOptions.ClearMemory);
							global::ServerOcclusion.OcclusionSubGridBlocked[i].AsNativeArray<byte>().CopyFrom(array);
						}
					}
					UnityEngine.Debug.Log(string.Format("Loaded {0} occlusion sub-chunks from file - took {1} seconds", num, stopwatch.Elapsed.TotalMilliseconds / 1000.0));
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
			result = false;
		}
		return result;
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x06005E5F RID: 24159 RVA: 0x002162F8 File Offset: 0x002144F8
	public static string SubGridFilePath
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return string.Format("{0}/{1}_occlusion_{2}.dat", ConVar.Server.rootFolder, global::World.MapFileName.Replace(".map", ""), 3);
		}
	}

	// Token: 0x06005E60 RID: 24160 RVA: 0x00216324 File Offset: 0x00214524
	[ServerVar(Help = "Tests occlusion visibility between two positions")]
	public static string serverocclusiondebug(ConsoleSystem.Arg arg)
	{
		Vector3 vector = arg.GetVector3(0, default(Vector3)) + global::PlayerEyes.EyeOffset;
		Vector3 vector2 = arg.GetVector3(1, default(Vector3)) + global::PlayerEyes.EyeOffset;
		global::ServerOcclusion.SubGrid subGrid = global::ServerOcclusion.GetSubGrid(vector);
		global::ServerOcclusion.SubGrid subGrid2 = global::ServerOcclusion.GetSubGrid(vector2);
		if (subGrid.Equals(default(global::ServerOcclusion.SubGrid)) || subGrid2.Equals(default(global::ServerOcclusion.SubGrid)))
		{
			return "Path not blocked due to one of positions being outside of grid";
		}
		NativeList<ValueTuple<int3, Color>> cells = new NativeList<ValueTuple<int3, Color>>(Allocator.Temp);
		bool flag = global::ServerOcclusion.DebugPath(vector, vector2, cells);
		cells.Dispose();
		return string.Format("Grid 1: {0}, Grid 2: {1}\nPath blocked: {2}", subGrid, subGrid2, flag);
	}

	// Token: 0x06005E61 RID: 24161 RVA: 0x002163E0 File Offset: 0x002145E0
	[ServerVar]
	public static void OcclusionValidateGroups(ConsoleSystem.Arg arg)
	{
		if (!global::ServerOcclusion.OcclusionEnabled)
		{
			arg.ReplyWith("ServerOcclusion disabled");
			return;
		}
		if (global::ServerOcclusion.DisableNewOcclusionGroups)
		{
			arg.ReplyWith("New OcclusionGroups logic disabled, can't validate");
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Network.Visibility.Group, global::ServerOcclusion.Group> keyValuePair in global::ServerOcclusion.Occludees)
		{
			Network.Visibility.Group group;
			global::ServerOcclusion.Group group2;
			keyValuePair.Deconstruct(out group, out group2);
			Network.Visibility.Group arg2 = group;
			global::ServerOcclusion.Group group3 = group2;
			if (stringBuilder.Length > 1024)
			{
				break;
			}
			if (group3.IsEmpty<global::BaseNetworkable>())
			{
				stringBuilder.AppendLine(string.Format("Occlusion group for {0} is empty - it should've been cleaned up!", arg2));
			}
			else
			{
				foreach (global::BaseNetworkable baseNetworkable in group3)
				{
					if (stringBuilder.Length > 1024)
					{
						break;
					}
					if (baseNetworkable == null)
					{
						stringBuilder.AppendLine(string.Format("Occlusion group for {0} has a null networkable!", arg2));
					}
					else if (!baseNetworkable.SupportsServerOcclusion())
					{
						stringBuilder.AppendLine(string.Format("Occlusion group for {0} has a {1} that doesn't support server occlusion!", arg2, baseNetworkable));
					}
					else
					{
						foreach (global::BaseNetworkable baseNetworkable2 in baseNetworkable.OcclusionGroupRefs)
						{
							if (stringBuilder.Length > 1024)
							{
								break;
							}
							if (baseNetworkable2 == null)
							{
								stringBuilder.AppendLine(string.Format("Occlusion group for {0} had a null referrer!", baseNetworkable));
							}
							else if (!baseNetworkable2.OcclusionGroup.Contains(baseNetworkable))
							{
								stringBuilder.AppendLine(string.Format("Occlusion group for referrer-{0} of {1} was desynced!", baseNetworkable2, baseNetworkable));
							}
						}
						global::ServerOcclusion.Group occlusionGroup = baseNetworkable.OcclusionGroup;
						if (baseNetworkable.net.connection == null)
						{
							if (occlusionGroup.Count != 1 || !occlusionGroup.Contains(baseNetworkable))
							{
								stringBuilder.AppendLine(string.Format("Occlusion group for sleeper-{0} has other participants!", baseNetworkable));
							}
						}
						else
						{
							bool flag = false;
							foreach (global::BaseNetworkable baseNetworkable3 in occlusionGroup)
							{
								if (stringBuilder.Length > 1024)
								{
									break;
								}
								if (baseNetworkable3 == null)
								{
									stringBuilder.AppendLine(string.Format("Occlusion group for {0} has a null!", baseNetworkable));
								}
								else if (baseNetworkable3 == baseNetworkable)
								{
									flag = true;
								}
								else if (!baseNetworkable.net.subscriber.IsSubscribed(baseNetworkable3.net.group))
								{
									stringBuilder.AppendLine(string.Format("Occlusion group for {0} has a stale participant!", baseNetworkable));
								}
							}
							if (!flag)
							{
								stringBuilder.AppendLine(string.Format("Occlusion group for {0} doesn't have an owner!", baseNetworkable));
							}
						}
					}
				}
			}
		}
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (stringBuilder.Length > 1024)
			{
				break;
			}
			if (!(basePlayer == null))
			{
				bool flag2 = basePlayer.SupportsServerOcclusion();
				bool flag3 = basePlayer.OcclusionGroup != null;
				if (flag2 != flag3)
				{
					stringBuilder.AppendLine(string.Format("Active {0} SupportsServerOcclusion:{1} but hasLocalGroup: {2}", basePlayer, flag2, flag3));
				}
			}
		}
		foreach (global::BasePlayer basePlayer2 in global::BasePlayer.sleepingPlayerList)
		{
			if (stringBuilder.Length > 1024)
			{
				break;
			}
			if (!(basePlayer2 == null))
			{
				bool flag4 = basePlayer2.SupportsServerOcclusion();
				bool flag5 = basePlayer2.OcclusionGroup != null;
				if (flag4 != flag5)
				{
					stringBuilder.AppendLine(string.Format("Sleeper {0} SupportsServerOcclusion:{1} but hasLocalGroup: {2}", basePlayer2, flag4, flag5));
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			arg.ReplyWith(stringBuilder.ToString());
			return;
		}
		arg.ReplyWith(string.Format("All {0} server occlusion groups are valid", global::ServerOcclusion.Occludees.Count));
	}

	// Token: 0x06005E62 RID: 24162 RVA: 0x00216874 File Offset: 0x00214A74
	public static bool DebugPath(Vector3 p1, Vector3 p2, NativeList<ValueTuple<int3, Color>> cells)
	{
		global::ServerOcclusion.SubGrid subGrid = global::ServerOcclusion.GetSubGrid(p1);
		global::ServerOcclusion.SubGrid subGrid2 = global::ServerOcclusion.GetSubGrid(p2);
		ServerOcclusionJobs.GridDefinition gridDefinition = new ServerOcclusionJobs.GridDefinition
		{
			OcclusionSubGridBlocked = global::ServerOcclusion.OcclusionSubGridBlocked.AsReadOnly(),
			ChunkCount = new int3(global::ServerOcclusion.ChunkCountX, global::ServerOcclusion.ChunkCountY, global::ServerOcclusion.ChunkCountZ),
			SubChunkCount = new int3(global::ServerOcclusion.SubChunkCountX, global::ServerOcclusion.SubChunkCountY, global::ServerOcclusion.SubChunkCountZ)
		};
		int3 from = new int3(subGrid.x, subGrid.y, subGrid.z);
		int3 to = new int3(subGrid2.x, subGrid2.y, subGrid2.z);
		int server_occlusion_blocked_grid_threshold = ConVar.AntiHack.server_occlusion_blocked_grid_threshold;
		int server_occlusion_neighbour_threshold = ConVar.AntiHack.server_occlusion_neighbour_threshold;
		bool server_occlusion_use_neighbour_thresholds = ConVar.AntiHack.server_occlusion_use_neighbour_thresholds;
		return ServerOcclusionJobs.Algorithm.Gather(from, to, gridDefinition, server_occlusion_blocked_grid_threshold, server_occlusion_neighbour_threshold, server_occlusion_use_neighbour_thresholds, cells);
	}

	// Token: 0x06005E63 RID: 24163 RVA: 0x00216938 File Offset: 0x00214B38
	public static bool GetCachedVisibility(global::ServerOcclusion.SubGrid from, global::ServerOcclusion.SubGrid to, out bool isVisible)
	{
		int num = from.GetIndex();
		int num2 = to.GetIndex();
		if (num > num2)
		{
			int num3 = num2;
			int num4 = num;
			num = num3;
			num2 = num4;
		}
		return global::ServerOcclusion.OcclusionCache.TryGetValue(new ValueTuple<int, int>(num, num2), out isVisible);
	}

	// Token: 0x06005E64 RID: 24164 RVA: 0x00216974 File Offset: 0x00214B74
	public static void CacheVisibility(global::ServerOcclusion.SubGrid from, global::ServerOcclusion.SubGrid to, bool isVisible)
	{
		int num = from.GetIndex();
		int num2 = to.GetIndex();
		if (num > num2)
		{
			int num3 = num2;
			int num4 = num;
			num = num3;
			num2 = num4;
		}
		global::ServerOcclusion.OcclusionCache.TryAdd(new ValueTuple<int, int>(num, num2), isVisible);
	}

	// Token: 0x06005E65 RID: 24165 RVA: 0x002169B0 File Offset: 0x00214BB0
	private static void GenerateOcclusionGrid()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		int num = global::ServerOcclusion.ChunkCountX * global::ServerOcclusion.ChunkCountY * global::ServerOcclusion.ChunkCountZ;
		global::ServerOcclusion.OcclusionSubGridBlocked = new NativeArray<NativeBitArray>(num, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		UnityEngine.Debug.Log(string.Format("Preparing Occlusion Grid ({0}, {1}, {2})", global::ServerOcclusion.SubChunkCountX, global::ServerOcclusion.SubChunkCountY, global::ServerOcclusion.SubChunkCountZ));
		NativeList<int> cellsToCheck = new NativeList<int>(1024, Allocator.TempJob);
		global::ServerOcclusion.GenerateOcclusionBroadPhase(cellsToCheck, num);
		int num2 = (cellsToCheck.Length + 32000 - 1) / 32000;
		NativeList<global::ServerOcclusion.SubGrid> subGridCells = new NativeList<global::ServerOcclusion.SubGrid>(16384000, Allocator.TempJob);
		UnityEngine.Debug.Log(string.Format("Processing {0} batches({1} broadphase cells total)...", num2, cellsToCheck.Length));
		for (int i = 0; i < num2; i++)
		{
			double totalSeconds = stopwatch.Elapsed.TotalSeconds;
			subGridCells.Clear();
			int num3 = i * 32000;
			int num4 = Math.Min(num3 + 32000, cellsToCheck.Length);
			for (int j = num3; j < num4; j++)
			{
				global::ServerOcclusion.Grid grid = global::ServerOcclusion.Grid.FromIndex(cellsToCheck[j]);
				int num5 = grid.x * 8;
				int num6 = grid.y * 8;
				int num7 = grid.z * 8;
				for (int k = 0; k < 8; k++)
				{
					for (int l = 0; l < 8; l++)
					{
						for (int m = 0; m < 8; m++)
						{
							global::ServerOcclusion.SubGrid value = new global::ServerOcclusion.SubGrid(m + num5, l + num6, k + num7);
							subGridCells.AddNoResize(value);
						}
					}
				}
			}
			global::ServerOcclusion.GenerateOcclusionNarrowPhase(subGridCells);
		}
		subGridCells.Dispose();
		cellsToCheck.Dispose();
		UnityEngine.Debug.Log(string.Format("Initialized {0} occlusion sub-chunks - took {1}s", global::ServerOcclusion.SubChunkCountX * global::ServerOcclusion.SubChunkCountY * global::ServerOcclusion.SubChunkCountZ, stopwatch.Elapsed.TotalSeconds));
	}

	// Token: 0x06005E66 RID: 24166 RVA: 0x00216BA0 File Offset: 0x00214DA0
	private static void GenerateOcclusionBroadPhase(NativeList<int> cellsToCheck, int chunkTotalCount)
	{
		NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(chunkTotalCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<Vector3> nativeArray2 = new NativeArray<Vector3>(chunkTotalCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<int> nativeArray3 = new NativeArray<int>(chunkTotalCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		Vector3 value = new Vector3(8f, 8f, 8f);
		for (int i = 0; i < chunkTotalCount; i++)
		{
			nativeArray[i] = global::ServerOcclusion.Grid.FromIndex(i).GetCenterPoint();
			nativeArray2[i] = value;
			nativeArray3[i] = 8388608;
		}
		NativeArray<bool> results = new NativeArray<bool>(chunkTotalCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		global::GamePhysics.CheckBounds(nativeArray.AsReadOnly(), nativeArray2.AsReadOnly(), nativeArray3.AsReadOnly(), results, QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate.Terrain);
		nativeArray3.Dispose();
		nativeArray2.Dispose();
		nativeArray.Dispose();
		for (int j = 0; j < results.Length; j++)
		{
			global::ServerOcclusion.Grid grid = global::ServerOcclusion.Grid.FromIndex(j);
			bool flag = results[j];
			bool flag2 = false;
			if (grid.y < global::ServerOcclusion.ChunkCountY - 1)
			{
				int index = new global::ServerOcclusion.Grid(grid.x, grid.y + 1, grid.z).GetIndex();
				flag2 = results[index];
			}
			if (global::ServerOcclusion.OcclusionSubGridBlocked[j].IsCreated)
			{
				global::ServerOcclusion.OcclusionSubGridBlocked[j].Dispose();
			}
			if (flag || flag2)
			{
				global::ServerOcclusion.OcclusionSubGridBlocked[j] = new NativeBitArray(512, Allocator.Persistent, NativeArrayOptions.ClearMemory);
				cellsToCheck.Add(j);
			}
		}
		results.Dispose();
	}

	// Token: 0x06005E67 RID: 24167 RVA: 0x00216D30 File Offset: 0x00214F30
	private unsafe static void GenerateOcclusionNarrowPhase(NativeList<global::ServerOcclusion.SubGrid> subGridCells)
	{
		int num = global::ServerOcclusion.GridOffsets.Length;
		NativeArray<Vector3> posi = new NativeArray<Vector3>(subGridCells.Length * num, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(global::ServerOcclusion.GridOffsets, Allocator.TempJob);
		if (!subGridCells.IsEmpty)
		{
			ServerOcclusionJobs.CalculateSubGridSamplePointsJob jobData = new ServerOcclusionJobs.CalculateSubGridSamplePointsJob
			{
				Posi = posi,
				SubGridCells = subGridCells.AsReadOnly(),
				GridOffsets = nativeArray.AsReadOnly(),
				CellOffset = new Vector3((float)global::ServerOcclusion.SubGrid.GetOffset(global::TerrainMeta.Size.x), (float)global::ServerOcclusion.SubGrid.GetOffset((float)global::ServerOcclusion.MaxY), (float)global::ServerOcclusion.SubGrid.GetOffset(global::TerrainMeta.Size.z))
			};
			int batchSize = global::GamePhysics.GetBatchSize(subGridCells.Length, 4, 64);
			jobData.ScheduleParallel(subGridCells.Length, batchSize, default(JobHandle)).Complete();
			NativeArray<bool> results = new NativeArray<bool>(posi.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::AntiHack.TestInsideTerrain(posi.AsReadOnly(), results);
			int length = 0;
			for (int i = 0; i < subGridCells.Length; i++)
			{
				global::ServerOcclusion.SubGrid subGrid = subGridCells[i];
				bool flag = true;
				for (int j = 0; j < num; j++)
				{
					int index = i * num + j;
					flag &= results[index];
				}
				if (flag)
				{
					int num2;
					int x = Math.DivRem(subGrid.x, 8, out num2);
					int num3;
					int y = Math.DivRem(subGrid.y, 8, out num3);
					int num4;
					int z = Math.DivRem(subGrid.z, 8, out num4);
					int gridIndex = global::ServerOcclusion.GetGridIndex(x, y, z);
					int pos = num4 * 8 * 8 + num3 * 8 + num2;
					global::ServerOcclusion.OcclusionSubGridBlocked[gridIndex].Set(pos, true);
				}
				else
				{
					int num5 = length++;
					subGridCells[num5] = subGrid;
					for (int k = 0; k < num; k++)
					{
						posi[num5 * num + k] = posi[i * num + k];
					}
				}
			}
			subGridCells.ResizeUninitialized(length);
			results.Dispose();
		}
		if (global::ServerOcclusion.OcclusionIncludeRocks && !subGridCells.IsEmpty)
		{
			NativeArray<Vector3> subArray = posi.GetSubArray(0, subGridCells.Length * num);
			NativeArray<RaycastHit> hits = new NativeArray<RaycastHit>(subArray.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::AntiHack.AreInsideMesh(subArray.AsReadOnly(), hits);
			int num6 = num;
			Span<int> span = new Span<int>(stackalloc byte[checked(unchecked((UIntPtr)num6) * 4)], num6);
			int num7 = 0;
			for (int l = 0; l < subGridCells.Length; l++)
			{
				bool flag2 = true;
				for (int m = 0; m < num; m++)
				{
					RaycastHit raycastHit = hits[l * num + m];
					int colliderInstanceID = raycastHit.colliderInstanceID;
					flag2 &= (colliderInstanceID != 0);
					if (!flag2)
					{
						break;
					}
					bool flag3 = false;
					for (int n = 0; n < num7; n++)
					{
						if (*span[n] == colliderInstanceID)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						GameObject gameObject = raycastHit.collider.gameObject;
						flag2 &= gameObject.HasCustomTag(global::GameObjectTag.AllowBarricadePlacement);
						if (!flag2)
						{
							break;
						}
						*span[num7++] = colliderInstanceID;
					}
				}
				num7 = 0;
				if (flag2)
				{
					global::ServerOcclusion.SubGrid subGrid2 = subGridCells[l];
					int num8;
					int x2 = Math.DivRem(subGrid2.x, 8, out num8);
					int num9;
					int y2 = Math.DivRem(subGrid2.y, 8, out num9);
					int num10;
					int z2 = Math.DivRem(subGrid2.z, 8, out num10);
					int gridIndex2 = global::ServerOcclusion.GetGridIndex(x2, y2, z2);
					int pos2 = num10 * 8 * 8 + num9 * 8 + num8;
					global::ServerOcclusion.OcclusionSubGridBlocked[gridIndex2].Set(pos2, true);
				}
			}
			hits.Dispose();
		}
		nativeArray.Dispose();
		posi.Dispose();
	}

	// Token: 0x04004D11 RID: 19729
	public const int CacheVersion = 3;

	// Token: 0x04004D12 RID: 19730
	public static int MaxY = 200;

	// Token: 0x04004D13 RID: 19731
	public static int ChunkCountX;

	// Token: 0x04004D14 RID: 19732
	public static int ChunkCountY;

	// Token: 0x04004D15 RID: 19733
	public static int ChunkCountZ;

	// Token: 0x04004D16 RID: 19734
	public static int SubChunkCountX;

	// Token: 0x04004D17 RID: 19735
	public static int SubChunkCountY;

	// Token: 0x04004D18 RID: 19736
	public static int SubChunkCountZ;

	// Token: 0x04004D19 RID: 19737
	public static float AxisX;

	// Token: 0x04004D1A RID: 19738
	public static float AxisY;

	// Token: 0x04004D1B RID: 19739
	public static float AxisZ;

	// Token: 0x04004D1C RID: 19740
	public static LimitDictionary<ValueTuple<int, int>, bool> OcclusionCache = new LimitDictionary<ValueTuple<int, int>, bool>(32768);

	// Token: 0x04004D1D RID: 19741
	public static NativeArray<NativeBitArray> OcclusionSubGridBlocked;

	// Token: 0x04004D1E RID: 19742
	public static NativeReference<bool> ReturnHolder;

	// Token: 0x04004D21 RID: 19745
	public const int OcclusionChunkSize = 16;

	// Token: 0x04004D22 RID: 19746
	public const int OcclusionChunkResolution = 8;

	// Token: 0x04004D24 RID: 19748
	public static Dictionary<Network.Visibility.Group, global::ServerOcclusion.Group> Occludees = new Dictionary<Network.Visibility.Group, global::ServerOcclusion.Group>();

	// Token: 0x04004D25 RID: 19749
	public static readonly Vector3[] GridOffsets = new Vector3[]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 1f, 0f)
	};

	// Token: 0x04004D26 RID: 19750
	public static readonly ValueTuple<int, int, int>[] neighbours = new ValueTuple<int, int, int>[]
	{
		new ValueTuple<int, int, int>(1, 0, 0),
		new ValueTuple<int, int, int>(-1, 0, 0),
		new ValueTuple<int, int, int>(0, 1, 0),
		new ValueTuple<int, int, int>(0, -1, 0),
		new ValueTuple<int, int, int>(0, 0, 1),
		new ValueTuple<int, int, int>(0, 0, -1)
	};

	// Token: 0x02000CEE RID: 3310
	public class Group : ListHashSet<global::BaseNetworkable>, Facepunch.Pool.IPooled
	{
		// Token: 0x06005E69 RID: 24169 RVA: 0x002171B8 File Offset: 0x002153B8
		void Facepunch.Pool.IPooled.EnterPool()
		{
			base.Clear();
		}

		// Token: 0x06005E6A RID: 24170 RVA: 0x002171C0 File Offset: 0x002153C0
		void Facepunch.Pool.IPooled.LeavePool()
		{
		}
	}

	// Token: 0x02000CEF RID: 3311
	public readonly struct Grid : IEquatable<global::ServerOcclusion.Grid>
	{
		// Token: 0x06005E6C RID: 24172 RVA: 0x002171CC File Offset: 0x002153CC
		public Grid(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x06005E6D RID: 24173 RVA: 0x002171E4 File Offset: 0x002153E4
		public static global::ServerOcclusion.Grid FromIndex(int index)
		{
			int num = index / (global::ServerOcclusion.ChunkCountX * global::ServerOcclusion.ChunkCountY);
			index -= num * (global::ServerOcclusion.ChunkCountX * global::ServerOcclusion.ChunkCountY);
			int num2 = index / global::ServerOcclusion.ChunkCountX;
			index -= num2 * global::ServerOcclusion.ChunkCountX;
			return new global::ServerOcclusion.Grid(index, num2, num);
		}

		// Token: 0x06005E6E RID: 24174 RVA: 0x0021722C File Offset: 0x0021542C
		public static int GetOffset(float axis)
		{
			return Mathf.RoundToInt(axis / 2f / 16f);
		}

		// Token: 0x06005E6F RID: 24175 RVA: 0x00217240 File Offset: 0x00215440
		public Vector3 GetCenterPoint()
		{
			return new Vector3((float)(this.x - global::ServerOcclusion.Grid.GetOffset(global::TerrainMeta.Size.x)) * 16f, (float)(this.y - global::ServerOcclusion.Grid.GetOffset((float)global::ServerOcclusion.MaxY)) * 16f, (float)(this.z - global::ServerOcclusion.Grid.GetOffset(global::TerrainMeta.Size.z)) * 16f);
		}

		// Token: 0x06005E70 RID: 24176 RVA: 0x002172A8 File Offset: 0x002154A8
		public override string ToString()
		{
			return string.Format("(x: {0}, y: {1}, z: {2})", this.x, this.y, this.z);
		}

		// Token: 0x06005E71 RID: 24177 RVA: 0x002172D8 File Offset: 0x002154D8
		public bool Equals(global::ServerOcclusion.Grid other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x06005E72 RID: 24178 RVA: 0x00217308 File Offset: 0x00215508
		public override int GetHashCode()
		{
			return HashCode.Combine<int, int, int>(this.x, this.y, this.z);
		}

		// Token: 0x06005E73 RID: 24179 RVA: 0x00217324 File Offset: 0x00215524
		public bool IsBlocked()
		{
			return global::GamePhysics.CheckBounds(new Bounds(this.GetCenterPoint(), new Vector3(16f, 16f, 16f)), 8388608, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06005E74 RID: 24180 RVA: 0x00217350 File Offset: 0x00215550
		public int GetIndex()
		{
			return global::ServerOcclusion.GetGridIndex(this.x, this.y, this.z);
		}

		// Token: 0x04004D27 RID: 19751
		public readonly int x;

		// Token: 0x04004D28 RID: 19752
		public readonly int y;

		// Token: 0x04004D29 RID: 19753
		public readonly int z;

		// Token: 0x04004D2A RID: 19754
		public const float Resolution = 16f;

		// Token: 0x04004D2B RID: 19755
		public const float HalfResolution = 8f;
	}

	// Token: 0x02000CF0 RID: 3312
	public readonly struct SubGrid : IEquatable<global::ServerOcclusion.SubGrid>
	{
		// Token: 0x06005E75 RID: 24181 RVA: 0x0021736C File Offset: 0x0021556C
		public SubGrid(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x06005E76 RID: 24182 RVA: 0x00217384 File Offset: 0x00215584
		public SubGrid(int3 p)
		{
			this.x = p.x;
			this.y = p.y;
			this.z = p.z;
		}

		// Token: 0x06005E77 RID: 24183 RVA: 0x002173AC File Offset: 0x002155AC
		public static int GetOffset(float axis)
		{
			return Mathf.RoundToInt(axis / 2f / 2f);
		}

		// Token: 0x06005E78 RID: 24184 RVA: 0x002173C0 File Offset: 0x002155C0
		public Vector3 GetCenterPoint()
		{
			return new Vector3((float)(this.x - global::ServerOcclusion.SubGrid.GetOffset(global::TerrainMeta.Size.x)) * 2f, (float)(this.y - global::ServerOcclusion.SubGrid.GetOffset((float)global::ServerOcclusion.MaxY)) * 2f, (float)(this.z - global::ServerOcclusion.SubGrid.GetOffset(global::TerrainMeta.Size.z)) * 2f);
		}

		// Token: 0x06005E79 RID: 24185 RVA: 0x00217428 File Offset: 0x00215628
		public override string ToString()
		{
			return string.Format("(x: {0}, y: {1}, z: {2}) - {3}, {4}", new object[]
			{
				this.x,
				this.y,
				this.z,
				this.GetCenterPoint(),
				this.IsBlocked()
			});
		}

		// Token: 0x06005E7A RID: 24186 RVA: 0x0021748C File Offset: 0x0021568C
		public bool Equals(global::ServerOcclusion.SubGrid other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x06005E7B RID: 24187 RVA: 0x002174BC File Offset: 0x002156BC
		public override int GetHashCode()
		{
			return HashCode.Combine<int, int, int>(this.x, this.y, this.z);
		}

		// Token: 0x06005E7C RID: 24188 RVA: 0x002174D8 File Offset: 0x002156D8
		public bool IsBlocked()
		{
			if (global::ServerOcclusion.OcclusionIncludeRocks)
			{
				bool flag = true;
				foreach (Vector3 b in global::ServerOcclusion.GridOffsets)
				{
					if (!flag)
					{
						break;
					}
					Vector3 pos = this.GetCenterPoint() + b;
					flag &= global::AntiHack.IsInsideMesh(pos);
					if (flag)
					{
						GameObject gameObject = global::AntiHack.isInsideRayHit.collider.gameObject;
						flag &= gameObject.HasCustomTag(global::GameObjectTag.AllowBarricadePlacement);
					}
				}
				if (flag)
				{
					return true;
				}
			}
			foreach (Vector3 b2 in global::ServerOcclusion.GridOffsets)
			{
				if (global::AntiHack.TestInsideTerrain(this.GetCenterPoint() + b2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005E7D RID: 24189 RVA: 0x00217580 File Offset: 0x00215780
		public int GetIndex()
		{
			return global::ServerOcclusion.GetSubGridIndex(this.x, this.y, this.z);
		}

		// Token: 0x06005E7E RID: 24190 RVA: 0x0021759C File Offset: 0x0021579C
		public int GetDistance(global::ServerOcclusion.SubGrid other)
		{
			return Mathf.Abs(this.x - other.x) + Mathf.Abs(this.y - other.y) + Mathf.Abs(this.z - other.z);
		}

		// Token: 0x04004D2C RID: 19756
		public readonly int x;

		// Token: 0x04004D2D RID: 19757
		public readonly int y;

		// Token: 0x04004D2E RID: 19758
		public readonly int z;

		// Token: 0x04004D2F RID: 19759
		public const float Resolution = 2f;

		// Token: 0x04004D30 RID: 19760
		public const float HalfResolution = 1f;
	}
}
