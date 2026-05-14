using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch.Extend;
using Facepunch.Utility;
using Ionic.Zlib;
using UnityEngine;

// Token: 0x02000739 RID: 1849
public static class ProfileExporter
{
	// Token: 0x060043EF RID: 17391 RVA: 0x001975E8 File Offset: 0x001957E8
	private unsafe static void Preprocess(IList<global::ServerProfiler.Profile> profiles, out global::ProfileExporter.MainThreadInfo mainInfo, out uint totalBytes)
	{
		mainInfo = default(global::ProfileExporter.MainThreadInfo);
		totalBytes = 0U;
		uint num = 0U;
		foreach (global::ServerProfiler.Profile profile in profiles)
		{
			if (profile.ThreadId == global::ServerProfiler.GetMainThreadId())
			{
				mainInfo.SyncIndices = new List<uint>(10);
				mainInfo.FrameStarts = new List<uint>(10);
				sbyte b = 0;
				sbyte b2 = 0;
				uint num2 = 0U;
				uint num3 = 0U;
				uint num4 = 0U;
				while (num4 < profile.WriteEnd)
				{
					global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(profile.Data + num4));
					switch (mark.Event)
					{
					case global::ServerProfiler.Mark.Type.Sync:
						mainInfo.SyncIndices.Add(num4);
						mainInfo.FrameStarts.Add(num3);
						mainInfo.Frames++;
						b = 0;
						b2 = 0;
						break;
					case global::ServerProfiler.Mark.Type.Enter:
						b += 1;
						if (num3 <= num2)
						{
							num3 = num4;
						}
						break;
					case global::ServerProfiler.Mark.Type.Exit:
					case global::ServerProfiler.Mark.Type.Exception:
						b -= 1;
						if (b < b2)
						{
							b2 = b;
							num2 = num4;
						}
						break;
					}
					global::ProfileExporter.AdvanceReadInd(mark, profile.Data, ref num4);
				}
				uint num5 = 0U;
				long num6 = profile.Timestamp;
				for (int i = 0; i < mainInfo.Frames; i++)
				{
					uint num7 = mainInfo.SyncIndices[i];
					long timestamp = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(profile.Data + num7)).Timestamp;
					double totalMilliseconds = global::ServerProfiler.TimestampToTimespan(timestamp - num6).TotalMilliseconds;
					uint num8 = num7 - num5;
					num += num8;
					num6 = timestamp;
					num5 = num7;
				}
				if (mainInfo.Frames == 0)
				{
					num = profile.WriteEnd;
				}
				totalBytes += num;
			}
			else
			{
				totalBytes += profile.WriteEnd;
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			"Total data: ",
			totalBytes.FormatBytes(false),
			" (main: ",
			num.FormatBytes(false),
			", workers: ",
			(totalBytes - num).FormatBytes(false),
			")"
		}));
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x00197800 File Offset: 0x00195A00
	public unsafe static bool AdvanceReadInd(in global::ServerProfiler.Mark mark, byte* data, ref uint readInd)
	{
		readInd += (uint)sizeof(global::ServerProfiler.Mark);
		switch (mark.Event)
		{
		case global::ServerProfiler.Mark.Type.Sync:
		case global::ServerProfiler.Mark.Type.Exit:
		case global::ServerProfiler.Mark.Type.Exception:
		case global::ServerProfiler.Mark.Type.GCBegin:
		case global::ServerProfiler.Mark.Type.GCEnd:
			break;
		case global::ServerProfiler.Mark.Type.Enter:
			readInd += (uint)sizeof(global::ServerProfiler.Native.MonoMethod*);
			break;
		case global::ServerProfiler.Mark.Type.Alloc:
			readInd += (uint)sizeof(global::ServerProfiler.Alloc);
			break;
		case global::ServerProfiler.Mark.Type.AllocWithStack:
		{
			readInd += (uint)sizeof(global::ServerProfiler.Alloc);
			byte b = data[readInd];
			readInd += 1U;
			readInd += (uint)((int)b * sizeof(global::ServerProfiler.Native.MonoMethod*));
			break;
		}
		default:
			Debug.LogError("Unhandled ServerProfiler.Mark.Type!");
			return false;
		}
		return true;
	}

	// Token: 0x04003162 RID: 12642
	private const string OutputDir = "profiler";

	// Token: 0x0200073A RID: 1850
	private struct MainThreadInfo
	{
		// Token: 0x04003163 RID: 12643
		public List<uint> SyncIndices;

		// Token: 0x04003164 RID: 12644
		public List<uint> FrameStarts;

		// Token: 0x04003165 RID: 12645
		public int Frames;
	}

	// Token: 0x0200073B RID: 1851
	public static class JSON
	{
		// Token: 0x060043F1 RID: 17393 RVA: 0x00197898 File Offset: 0x00195A98
		public static bool Export(string filename, IList<global::ServerProfiler.Profile> profiles, global::ServerProfiler.MemoryState memState)
		{
			bool result;
			try
			{
				Debug.Log("Starting JSON snapshot generation...");
				global::ProfileExporter.MainThreadInfo mainThreadInfo;
				uint num;
				global::ProfileExporter.Preprocess(profiles, out mainThreadInfo, out num);
				string text = Path.Join(ConVar.Server.rootFolder, "profiler");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				using (FileStream fileStream = new FileStream(Path.Join(text, filename + ".json.gz"), FileMode.Create, FileAccess.Write, FileShare.None, 20480))
				{
					using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Compress))
					{
						gzipStream.FlushMode = FlushType.Sync;
						using (global::ProfileExporter.JSON.StringStream stringStream = new global::ProfileExporter.JSON.StringStream(16384, gzipStream))
						{
							stringStream.Append('[');
							int num2 = 0;
							foreach (global::ServerProfiler.Profile profile in profiles)
							{
								num2 = Math.Max(num2, profile.ThreadId);
							}
							List<global::ProfileExporter.JSON.ThreadMetadata> list = new List<global::ProfileExporter.JSON.ThreadMetadata>();
							for (int i = 0; i < profiles.Count; i++)
							{
								global::ServerProfiler.Profile profile2 = profiles[i];
								global::ProfileExporter.JSON.ThreadMetadata item = default(global::ProfileExporter.JSON.ThreadMetadata);
								item.ThreadId = profile2.ThreadId;
								num2 = (item.AllocationThreadId = num2 + 1);
								if (i != 0)
								{
									stringStream.Append(',');
								}
								item.Emit(stringStream);
								list.Add(item);
							}
							long firstMarkTimestamp = 0L;
							int j = 0;
							while (j < profiles.Count)
							{
								global::ServerProfiler.Profile profile3 = profiles[j];
								if (profile3.ThreadId == global::ServerProfiler.GetMainThreadId())
								{
									global::ProfileExporter.JSON.ThreadMetadata threadMetadata = list[j];
									if (!global::ProfileExporter.JSON.ProcessMainProfile(profile3, mainThreadInfo, threadMetadata, stringStream, out firstMarkTimestamp))
									{
										return false;
									}
									break;
								}
								else
								{
									j++;
								}
							}
							for (int k = 0; k < profiles.Count; k++)
							{
								global::ServerProfiler.Profile profile4 = profiles[k];
								if (profile4.ThreadId != global::ServerProfiler.GetMainThreadId())
								{
									global::ProfileExporter.JSON.ThreadMetadata threadMetadata = list[k];
									if (!global::ProfileExporter.JSON.ProcessWorkerProfile(profile4, threadMetadata, firstMarkTimestamp, stringStream))
									{
										return false;
									}
								}
							}
							global::ProfileExporter.JSON.ProcessMemoryState(memState, firstMarkTimestamp, stringStream);
							stringStream.Append("]");
							stringStream.Flush();
							Debug.Log("Generation done, flushing...");
						}
					}
				}
				Debug.Log("Snapshot json export done!");
				result = true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = false;
			}
			return result;
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x00197B64 File Offset: 0x00195D64
		private unsafe static bool ProcessMainProfile(in global::ServerProfiler.Profile mainProfile, in global::ProfileExporter.MainThreadInfo info, in global::ProfileExporter.JSON.ThreadMetadata metadata, global::ProfileExporter.JSON.StringStream builder, out long firstMarkTimestamp)
		{
			int i = 0;
			byte* data = mainProfile.Data;
			uint num = (info.Frames > 0) ? info.FrameStarts[0] : 0U;
			firstMarkTimestamp = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(data + num)).Timestamp;
			long num2 = 0L;
			bool flag = true;
			int num3 = 0;
			while (flag || num3 < info.Frames)
			{
				uint num4 = (info.Frames > 0) ? info.FrameStarts[num3] : num;
				global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(data + num4));
				uint num5 = mainProfile.WriteEnd;
				if (num3 < info.Frames - 1)
				{
					num5 = info.FrameStarts[num3 + 1];
				}
				global::ProfileExporter.JSON.AddMark(new global::ServerProfiler.Mark
				{
					Event = global::ServerProfiler.Mark.Type.Enter,
					Timestamp = mark.Timestamp
				}, string.Format("UnityFrame{0}", num3), mainProfile.ThreadId, firstMarkTimestamp, builder);
				uint num6 = 0U;
				long offset = global::ServerProfiler.TimestampToMicros(mark.Timestamp - firstMarkTimestamp);
				global::ProfileExporter.JSON.EmitCounter("Main Thread", offset, "Total(B)", (ulong)num6, builder);
				uint num7 = num4;
				while (num7 < num5)
				{
					global::ServerProfiler.Mark mark2 = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(data + num7));
					num2 = mark2.Timestamp;
					i += global::ProfileExporter.JSON.AdjustCallstackDepth(mark2);
					if (i < 0)
					{
						Debug.LogError(string.Format("ServerProfiler: Unexpected callstack depth: {0}, offset: {1}, frame: {2}", i, num7, num3));
						return false;
					}
					global::ProfileExporter.JSON.AddMark(mainProfile, metadata, num7, ref num6, firstMarkTimestamp, builder);
					if (!global::ProfileExporter.AdvanceReadInd(mark2, data, ref num7))
					{
						return false;
					}
				}
				long timestamp = (num3 < info.Frames - 1) ? Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(data + num5)).Timestamp : num2;
				global::ProfileExporter.JSON.AddMark(new global::ServerProfiler.Mark
				{
					Event = global::ServerProfiler.Mark.Type.Exit,
					Timestamp = timestamp
				}, null, mainProfile.ThreadId, firstMarkTimestamp, builder);
				num3++;
				flag = false;
			}
			while (i > 0)
			{
				global::ProfileExporter.JSON.AddMark(new global::ServerProfiler.Mark
				{
					Event = global::ServerProfiler.Mark.Type.Exit,
					Timestamp = num2
				}, null, mainProfile.ThreadId, firstMarkTimestamp, builder);
				i--;
			}
			return true;
		}

		// Token: 0x060043F3 RID: 17395 RVA: 0x00197D78 File Offset: 0x00195F78
		private unsafe static bool ProcessWorkerProfile(in global::ServerProfiler.Profile workerProfile, in global::ProfileExporter.JSON.ThreadMetadata metadata, long firstMarkTimestamp, global::ProfileExporter.JSON.StringStream builder)
		{
			uint num = 0U;
			int num2 = 0;
			while (num < workerProfile.WriteEnd)
			{
				global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(workerProfile.Data + num));
				if (mark.Timestamp >= firstMarkTimestamp)
				{
					break;
				}
				if (mark.Event == global::ServerProfiler.Mark.Type.Sync)
				{
					Debug.LogError("Unexpected mark in worker stream, aborting!");
					return false;
				}
				num2 += global::ProfileExporter.JSON.AdjustCallstackDepth(mark);
				if (!global::ProfileExporter.AdvanceReadInd(mark, workerProfile.Data, ref num))
				{
					return false;
				}
			}
			if (num >= workerProfile.WriteEnd)
			{
				return true;
			}
			bool flag = false;
			uint num3 = num;
			while (num3 < workerProfile.WriteEnd)
			{
				global::ServerProfiler.Mark mark2 = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(workerProfile.Data + num3));
				if (mark2.Event == global::ServerProfiler.Mark.Type.Sync)
				{
					Debug.LogError("Unexpected mark in worker stream, aborting!");
					return false;
				}
				if (mark2.Event != global::ServerProfiler.Mark.Type.Alloc)
				{
					flag = true;
					break;
				}
				if (!global::ProfileExporter.AdvanceReadInd(mark2, workerProfile.Data, ref num3))
				{
					return false;
				}
			}
			if (!flag)
			{
				return true;
			}
			int i;
			if (!global::ProfileExporter.JSON.FindStartingDepth(workerProfile, 0U, workerProfile.WriteEnd, out i))
			{
				return false;
			}
			i = num2 - i;
			for (int j = i; j > 0; j--)
			{
				global::ProfileExporter.JSON.AddMark(new global::ServerProfiler.Mark
				{
					Event = global::ServerProfiler.Mark.Type.Enter,
					Timestamp = firstMarkTimestamp
				}, "Unknown", workerProfile.ThreadId, firstMarkTimestamp, builder);
			}
			uint num4 = 0U;
			long timestamp = 0L;
			uint num5 = num;
			while (num5 < workerProfile.WriteEnd)
			{
				global::ServerProfiler.Mark mark3 = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(workerProfile.Data + num5));
				timestamp = mark3.Timestamp;
				i += global::ProfileExporter.JSON.AdjustCallstackDepth(mark3);
				if (i < 0)
				{
					Debug.LogError(string.Format("ServerProfiler: Unexpected callstack depth: {0}, offset: {1}, thread: {2}", i, num5, workerProfile.ThreadId));
					return false;
				}
				if (mark3.Event == global::ServerProfiler.Mark.Type.Alloc || (mark3.Event == global::ServerProfiler.Mark.Type.AllocWithStack && num4 == 0U))
				{
					global::ProfileExporter.JSON.EmitCounter("Thread", metadata.ThreadId, 0L, "Total(B)", 0UL, builder);
				}
				global::ProfileExporter.JSON.AddMark(workerProfile, metadata, num5, ref num4, firstMarkTimestamp, builder);
				if (!global::ProfileExporter.AdvanceReadInd(mark3, workerProfile.Data, ref num5))
				{
					return false;
				}
			}
			while (i > 0)
			{
				global::ProfileExporter.JSON.AddMark(new global::ServerProfiler.Mark
				{
					Event = global::ServerProfiler.Mark.Type.Exit,
					Timestamp = timestamp
				}, null, workerProfile.ThreadId, firstMarkTimestamp, builder);
				i--;
			}
			return true;
		}

		// Token: 0x060043F4 RID: 17396 RVA: 0x00197F90 File Offset: 0x00196190
		private unsafe static void ProcessMemoryState(in global::ServerProfiler.MemoryState memState, long firstMarkTimestamp, global::ProfileExporter.JSON.StringStream builder)
		{
			ulong num = 0UL;
			ulong num2 = 0UL;
			for (uint num3 = 0U; num3 < memState.Created; num3 += 1U)
			{
				global::ServerProfiler.MemoryReading memoryReading = memState.Readings[(ulong)num3 * (ulong)((long)sizeof(global::ServerProfiler.MemoryReading)) / (ulong)sizeof(global::ServerProfiler.MemoryReading)];
				long timestamp = memoryReading.Timestamp;
				if (timestamp >= firstMarkTimestamp)
				{
					ulong num4 = memoryReading.WorkingSet / 1024UL;
					if (num4 != num)
					{
						long offset = (num == 0UL) ? 0L : global::ServerProfiler.TimestampToMicros(timestamp - firstMarkTimestamp);
						global::ProfileExporter.JSON.EmitCounter("ws", offset, "WorkingSet(KB)", num4, builder);
						num = num4;
					}
					ulong num5 = memoryReading.VirtualSet / 1024UL;
					if (num5 != num2)
					{
						long offset2 = (num2 == 0UL) ? 0L : global::ServerProfiler.TimestampToMicros(timestamp - firstMarkTimestamp);
						global::ProfileExporter.JSON.EmitCounter("vs", offset2, "VirtualSet(KB)", num5, builder);
						num2 = num5;
					}
				}
			}
		}

		// Token: 0x060043F5 RID: 17397 RVA: 0x0019805C File Offset: 0x0019625C
		private unsafe static void AddMark(in global::ServerProfiler.Profile threadProfile, in global::ProfileExporter.JSON.ThreadMetadata metadata, uint markInd, ref uint totalMem, long startTimestamp, global::ProfileExporter.JSON.StringStream builder)
		{
			byte* ptr = threadProfile.Data + markInd;
			global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)ptr);
			ptr += sizeof(global::ServerProfiler.Mark);
			switch (mark.Event)
			{
			case global::ServerProfiler.Mark.Type.Enter:
				builder.Append(",{\"name\":\"");
				global::ServerProfiler.AppendNameTo(*(IntPtr*)ptr, builder);
				builder.Append("\",\"cat\":\"P\",\"ph\":\"B\",\"ts\":");
				builder.Append(global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp));
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(threadProfile.ThreadId);
				builder.Append("}");
				return;
			case global::ServerProfiler.Mark.Type.Exit:
			case global::ServerProfiler.Mark.Type.Exception:
			case global::ServerProfiler.Mark.Type.GCEnd:
				builder.Append(",{\"ph\":\"E\",\"ts\":");
				builder.Append(global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp));
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(threadProfile.ThreadId);
				builder.Append("}");
				return;
			case global::ServerProfiler.Mark.Type.Alloc:
			{
				global::ServerProfiler.Alloc alloc = Unsafe.ReadUnaligned<global::ServerProfiler.Alloc>((void*)ptr);
				long num = global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp);
				builder.Append(",{\"name\":\"");
				builder.Append("Alloc ");
				builder.Append((long)((ulong)alloc.AlignedSize));
				builder.Append("b\",\"ph\":\"i\",\"ts\":");
				builder.Append(num);
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(threadProfile.ThreadId);
				builder.Append(",\"s\":\"t\",\"cat\":\"A\",\"args\":{\"size\":");
				builder.Append((long)((ulong)alloc.AlignedSize));
				builder.Append(",\"type\":\"");
				global::ServerProfiler.AppendNameTo(alloc, builder);
				builder.Append("\",\"lastMethod\":\"");
				if (alloc.LastMethod != null)
				{
					global::ServerProfiler.AppendNameTo(alloc.LastMethod, builder);
				}
				else
				{
					builder.Append("<mono-native-runtime>");
				}
				builder.Append("\"}}");
				builder.Append(",{\"name\":\"");
				builder.Append("Alloc ");
				builder.Append((long)((ulong)alloc.AlignedSize));
				builder.Append("b\",\"ph\":\"i\",\"ts\":");
				builder.Append(num);
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(metadata.AllocationThreadId);
				builder.Append(",\"s\":\"t\",\"cat\":\"A\",\"args\":{\"size\":");
				builder.Append((long)((ulong)alloc.AlignedSize));
				builder.Append(",\"type\":\"");
				global::ServerProfiler.AppendNameTo(alloc, builder);
				builder.Append("\",\"lastMethod\":\"");
				if (alloc.LastMethod != null)
				{
					global::ServerProfiler.AppendNameTo(alloc.LastMethod, builder);
				}
				else
				{
					builder.Append("<mono-native-runtime>");
				}
				builder.Append("\"}}");
				totalMem += alloc.AlignedSize;
				if (metadata.ThreadId == global::ServerProfiler.GetMainThreadId())
				{
					global::ProfileExporter.JSON.EmitCounter("Main Thread", num, "Total(B)", (ulong)totalMem, builder);
					return;
				}
				global::ProfileExporter.JSON.EmitCounter("Thread", metadata.ThreadId, num, "Total(B)", (ulong)totalMem, builder);
				return;
			}
			case global::ServerProfiler.Mark.Type.GCBegin:
				builder.Append(",{\"name\":\"");
				builder.Append("GC.Collect");
				builder.Append("\",\"cat\":\"P\",\"ph\":\"B\",\"ts\":");
				builder.Append(global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp));
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(threadProfile.ThreadId);
				builder.Append("}");
				return;
			case global::ServerProfiler.Mark.Type.AllocWithStack:
			{
				global::ServerProfiler.Alloc alloc2 = Unsafe.ReadUnaligned<global::ServerProfiler.Alloc>((void*)ptr);
				ptr += sizeof(global::ServerProfiler.Alloc);
				long num2 = global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp);
				builder.Append(",{\"name\":\"");
				builder.Append("Alloc ");
				builder.Append((long)((ulong)alloc2.AlignedSize));
				builder.Append("b\",\"ph\":\"i\",\"ts\":");
				builder.Append(num2);
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(metadata.ThreadId);
				builder.Append(",\"s\":\"t\",\"cat\":\"A\",\"args\":{\"size\":");
				builder.Append((long)((ulong)alloc2.AlignedSize));
				builder.Append(",\"type\":\"");
				global::ServerProfiler.AppendNameTo(alloc2, builder);
				builder.Append("\",\"lastMethod\":\"");
				if (alloc2.LastMethod != null)
				{
					global::ServerProfiler.AppendNameTo(alloc2.LastMethod, builder);
				}
				else
				{
					builder.Append("<mono-native-runtime>");
				}
				builder.Append('"');
				byte b = *ptr;
				ptr++;
				if (b > 0)
				{
					builder.Append(",\"callstack\":{");
					global::ServerProfiler.Native.MonoMethod** ptr2 = (global::ServerProfiler.Native.MonoMethod**)ptr;
					for (byte b2 = 0; b2 < b; b2 += 1)
					{
						global::ServerProfiler.Native.MonoMethod* method = *(IntPtr*)(ptr2 + (IntPtr)b2 * (IntPtr)sizeof(global::ServerProfiler.Native.MonoMethod*) / (IntPtr)sizeof(global::ServerProfiler.Native.MonoMethod*));
						builder.Append('"');
						char c = (char)(b2 + 32);
						if (c >= '"')
						{
							c += '\u0001';
						}
						if (c >= '.')
						{
							c += '\u0001';
						}
						if (c >= '\\')
						{
							c += '\u0001';
						}
						if (c < '\u007f')
						{
							builder.Append(c);
						}
						else
						{
							builder.Append((int)b2);
						}
						builder.Append("\":\"");
						global::ServerProfiler.AppendNameTo(method, builder);
						builder.Append('"');
						if (b2 != b - 1)
						{
							builder.Append(',');
						}
					}
					builder.Append('}');
				}
				builder.Append("}}");
				totalMem += alloc2.AlignedSize;
				if (metadata.ThreadId == global::ServerProfiler.GetMainThreadId())
				{
					global::ProfileExporter.JSON.EmitCounter("Main Thread", num2, "Total(B)", (ulong)totalMem, builder);
					return;
				}
				global::ProfileExporter.JSON.EmitCounter("Thread", metadata.ThreadId, num2, "Total(B)", (ulong)totalMem, builder);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x0019859C File Offset: 0x0019679C
		private static void AddMark(global::ServerProfiler.Mark mark, string name, int threadId, long startTimestamp, global::ProfileExporter.JSON.StringStream builder)
		{
			global::ServerProfiler.Mark.Type @event = mark.Event;
			if (@event == global::ServerProfiler.Mark.Type.Enter)
			{
				builder.Append(",{\"name\":\"");
				builder.Append(name);
				builder.Append("\",\"cat\":\"P\",\"ph\":\"B\",\"ts\":");
				builder.Append(global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp));
				builder.Append(",\"pid\":0,\"tid\":");
				builder.Append(threadId);
				builder.Append("}");
				return;
			}
			if (@event - global::ServerProfiler.Mark.Type.Exit > 1)
			{
				return;
			}
			builder.Append(",{\"ph\":\"E\",\"ts\":");
			builder.Append(global::ServerProfiler.TimestampToMicros(mark.Timestamp - startTimestamp));
			builder.Append(",\"pid\":0,\"tid\":");
			builder.Append(threadId);
			builder.Append("}");
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x00198650 File Offset: 0x00196850
		private static void EmitCounter(string markName, long offset, string counterName, ulong value, global::ProfileExporter.JSON.StringStream builder)
		{
			builder.Append(",{\"name\":\"");
			builder.Append(markName);
			builder.Append("\",\"ph\":\"C\",\"ts\":");
			builder.Append(offset);
			builder.Append(",\"args\":{\"");
			builder.Append(counterName);
			builder.Append("\":");
			builder.Append(value);
			builder.Append("}}");
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x001986BC File Offset: 0x001968BC
		private static void EmitCounter(string markName, int threadId, long offset, string counterName, ulong value, global::ProfileExporter.JSON.StringStream builder)
		{
			builder.Append(",{\"name\":\"");
			builder.Append(markName);
			builder.Append(" ");
			builder.Append(threadId);
			builder.Append("\",\"ph\":\"C\",\"ts\":");
			builder.Append(offset);
			builder.Append(",\"args\":{\"");
			builder.Append(counterName);
			builder.Append("\":");
			builder.Append(value);
			builder.Append("}}");
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x0019873C File Offset: 0x0019693C
		private unsafe static bool FindStartingDepth(in global::ServerProfiler.Profile threadProfile, uint start, uint end, out int minDepth)
		{
			int num = 0;
			minDepth = 0;
			uint num2 = start;
			while (num2 < end)
			{
				global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)(threadProfile.Data + num2));
				num += global::ProfileExporter.JSON.AdjustCallstackDepth(mark);
				if (mark.Event == global::ServerProfiler.Mark.Type.Exit || mark.Event == global::ServerProfiler.Mark.Type.Exception)
				{
					minDepth = Math.Min(num, minDepth);
				}
				if (!global::ProfileExporter.AdvanceReadInd(mark, threadProfile.Data, ref num2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x001987A0 File Offset: 0x001969A0
		private static int AdjustCallstackDepth(in global::ServerProfiler.Mark mark)
		{
			global::ServerProfiler.Mark.Type @event = mark.Event;
			if (@event == global::ServerProfiler.Mark.Type.Enter)
			{
				return 1;
			}
			if (@event - global::ServerProfiler.Mark.Type.Exit > 1)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x0200073C RID: 1852
		private struct ThreadMetadata
		{
			// Token: 0x060043FB RID: 17403 RVA: 0x001987C8 File Offset: 0x001969C8
			internal void Emit(global::ProfileExporter.JSON.StringStream builder)
			{
				bool isMainThread = this.ThreadId == global::ServerProfiler.GetMainThreadId();
				global::ProfileExporter.JSON.ThreadMetadata.EmitThreadName(isMainThread, false, this.ThreadId, this.ThreadId, builder);
				builder.Append(',');
				global::ProfileExporter.JSON.ThreadMetadata.EmitThreadName(isMainThread, true, this.AllocationThreadId, this.ThreadId, builder);
			}

			// Token: 0x060043FC RID: 17404 RVA: 0x00198808 File Offset: 0x00196A08
			private static void EmitThreadName(bool isMainThread, bool isAllocThread, int id, int origId, global::ProfileExporter.JSON.StringStream builder)
			{
				builder.Append("{\"name\":\"thread_name\",\"ph\":\"M\",\"pid\":0,\"tid\":");
				builder.Append(id);
				builder.Append(",\"args\":{\"name\":\"");
				if (isMainThread)
				{
					builder.Append("Main Thread");
				}
				else
				{
					builder.Append("Thread");
				}
				if (isAllocThread)
				{
					if (!isMainThread)
					{
						builder.Append(' ');
						builder.Append(origId);
					}
					builder.Append(" Allocations");
				}
				builder.Append("\"}}");
			}

			// Token: 0x04003166 RID: 12646
			internal int ThreadId;

			// Token: 0x04003167 RID: 12647
			internal int AllocationThreadId;
		}

		// Token: 0x0200073D RID: 1853
		public class StringStream : MemoryStream
		{
			// Token: 0x060043FD RID: 17405 RVA: 0x00198884 File Offset: 0x00196A84
			public StringStream(int capacity, GZipStream outputStream) : base(capacity)
			{
				this.outputStream = outputStream;
			}

			// Token: 0x060043FE RID: 17406 RVA: 0x00198894 File Offset: 0x00196A94
			public override void Write(byte[] buffer, int offset, int count)
			{
				if (base.Position + (long)count < (long)base.Capacity)
				{
					base.Write(buffer, offset, count);
					return;
				}
				int num = base.Capacity - (int)base.Position;
				if (num > 0)
				{
					base.Write(buffer, offset, num);
				}
				this.Flush();
				if (count - num > 0)
				{
					base.Write(buffer, offset + num, count - num);
				}
			}

			// Token: 0x060043FF RID: 17407 RVA: 0x001988F4 File Offset: 0x00196AF4
			public override void Write(ReadOnlySpan<byte> source)
			{
				throw new NotSupportedException("Write(ReadOnlySpan<byte>) not implemented!");
			}

			// Token: 0x06004400 RID: 17408 RVA: 0x00198900 File Offset: 0x00196B00
			public override void WriteByte(byte value)
			{
				if (base.Position + 1L < (long)base.Capacity)
				{
					base.WriteByte(value);
					return;
				}
				this.Flush();
				base.WriteByte(value);
			}

			// Token: 0x06004401 RID: 17409 RVA: 0x0019892C File Offset: 0x00196B2C
			public void Append(char c)
			{
				this.WriteByte((byte)c);
			}

			// Token: 0x06004402 RID: 17410 RVA: 0x00198938 File Offset: 0x00196B38
			public void Append(string text)
			{
				foreach (char c in text)
				{
					this.Append(c);
				}
			}

			// Token: 0x06004403 RID: 17411 RVA: 0x00198968 File Offset: 0x00196B68
			public unsafe void Append(int num)
			{
				Span<char> destination = new Span<char>(stackalloc byte[(UIntPtr)64], 32);
				int length;
				num.TryFormat(destination, out length, default(ReadOnlySpan<char>), null);
				this.Append(destination.Slice(0, length));
			}

			// Token: 0x06004404 RID: 17412 RVA: 0x001989AC File Offset: 0x00196BAC
			public unsafe void Append(long num)
			{
				Span<char> destination = new Span<char>(stackalloc byte[(UIntPtr)64], 32);
				int length;
				num.TryFormat(destination, out length, default(ReadOnlySpan<char>), null);
				this.Append(destination.Slice(0, length));
			}

			// Token: 0x06004405 RID: 17413 RVA: 0x001989F0 File Offset: 0x00196BF0
			public unsafe void Append(ulong num)
			{
				Span<char> destination = new Span<char>(stackalloc byte[(UIntPtr)64], 32);
				int length;
				num.TryFormat(destination, out length, default(ReadOnlySpan<char>), null);
				this.Append(destination.Slice(0, length));
			}

			// Token: 0x06004406 RID: 17414 RVA: 0x00198A34 File Offset: 0x00196C34
			public unsafe void Append(ReadOnlySpan<char> chars)
			{
				ReadOnlySpan<char> readOnlySpan = chars;
				for (int i = 0; i < readOnlySpan.Length; i++)
				{
					char c = (char)(*readOnlySpan[i]);
					this.Append(c);
				}
			}

			// Token: 0x06004407 RID: 17415 RVA: 0x00198A68 File Offset: 0x00196C68
			public override void Flush()
			{
				long position = this.Position;
				if (position > 0L)
				{
					byte[] buffer = this.GetBuffer();
					this.outputStream.Write(buffer, 0, (int)position);
					this.Position = 0L;
				}
			}

			// Token: 0x04003168 RID: 12648
			private GZipStream outputStream;
		}
	}

	// Token: 0x0200073E RID: 1854
	public static class Binary
	{
		// Token: 0x06004408 RID: 17416 RVA: 0x00198AA0 File Offset: 0x00196CA0
		public unsafe static void Export(string filename, IList<global::ServerProfiler.Profile> profiles)
		{
			Debug.Log("Starting BIN snapshot generation...");
			MemoryStream memoryStream = new MemoryStream(134217728);
			using (global::ProfileExporter.Binary.SectionBlock sectionBlock = global::ProfileExporter.Binary.SectionBlock.New(global::ProfileExporter.Binary.Section.Info, memoryStream))
			{
				sectionBlock.Write("Nothing");
			}
			foreach (global::ServerProfiler.Profile profile in profiles)
			{
				using (global::ProfileExporter.Binary.SectionBlock sectionBlock2 = global::ProfileExporter.Binary.SectionBlock.New(global::ProfileExporter.Binary.Section.Thread, memoryStream))
				{
					sectionBlock2.Write((uint)profile.ThreadId);
					using (global::ProfileExporter.Binary.SectionBlock sectionBlock3 = global::ProfileExporter.Binary.SectionBlock.New(global::ProfileExporter.Binary.Section.Marks, memoryStream))
					{
						uint num = 0U;
						while (num < profile.WriteEnd)
						{
							byte* ptr = profile.Data + num;
							global::ServerProfiler.Mark mark = Unsafe.ReadUnaligned<global::ServerProfiler.Mark>((void*)ptr);
							sectionBlock3.Write((byte)mark.Event);
							sectionBlock3.Write((ulong)mark.Timestamp);
							global::ServerProfiler.Mark.Type @event = mark.Event;
							if (@event != global::ServerProfiler.Mark.Type.Enter)
							{
								if (@event == global::ServerProfiler.Mark.Type.Alloc)
								{
									global::ServerProfiler.Alloc alloc = Unsafe.ReadUnaligned<global::ServerProfiler.Alloc>((void*)(ptr + sizeof(global::ServerProfiler.Mark)));
									global::ServerProfiler.SerializeNameTo(alloc, memoryStream);
									sectionBlock3.Write(alloc.AlignedSize);
								}
							}
							else
							{
								global::ServerProfiler.SerializeNameTo(*(IntPtr*)(ptr + sizeof(global::ServerProfiler.Mark)), memoryStream);
							}
							global::ProfileExporter.AdvanceReadInd(mark, profile.Data, ref num);
						}
					}
				}
			}
			Debug.Log("Generation done, compressing...");
			byte[] array = new byte[memoryStream.Position];
			Buffer.BlockCopy(memoryStream.GetBuffer(), 0, array, 0, (int)memoryStream.Position);
			string text = Path.Join(ConVar.Server.rootFolder, "profiler");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllBytes(Path.Join(text, filename + ".bin.gz"), Facepunch.Utility.Compression.Compress(array));
			Debug.Log("Snapshot bin export done!");
		}

		// Token: 0x0200073F RID: 1855
		private enum Section : byte
		{
			// Token: 0x0400316A RID: 12650
			Info,
			// Token: 0x0400316B RID: 12651
			Thread,
			// Token: 0x0400316C RID: 12652
			Marks
		}

		// Token: 0x02000740 RID: 1856
		private struct SectionBlock : IDisposable
		{
			// Token: 0x06004409 RID: 17417 RVA: 0x00198CE4 File Offset: 0x00196EE4
			public static global::ProfileExporter.Binary.SectionBlock New(global::ProfileExporter.Binary.Section section, MemoryStream stream)
			{
				global::ProfileExporter.Binary.SectionBlock result = default(global::ProfileExporter.Binary.SectionBlock);
				result.stream = stream;
				result.startPos = stream.Position;
				result.Begin(section);
				return result;
			}

			// Token: 0x0600440A RID: 17418 RVA: 0x00198D18 File Offset: 0x00196F18
			private void Begin(global::ProfileExporter.Binary.Section section)
			{
				this.Write(4276993775U);
				this.Write((byte)section);
				this.Write(ulong.MaxValue);
			}

			// Token: 0x0600440B RID: 17419 RVA: 0x00198D34 File Offset: 0x00196F34
			private void End()
			{
				long num = this.startPos + 5L;
				long num2 = this.stream.Position - num - 8L;
				byte[] buffer = this.stream.GetBuffer();
				for (byte b = 0; b < 8; b += 1)
				{
					buffer[(int)(checked((IntPtr)(unchecked(num + (long)((ulong)b)))))] = (byte)(num2 >> (int)(56 - b * 8));
				}
				this.Write(3735928559U);
			}

			// Token: 0x0600440C RID: 17420 RVA: 0x00198D94 File Offset: 0x00196F94
			public void Write(string text)
			{
				this.Write((ushort)text.Length);
				for (int i = 0; i < text.Length; i++)
				{
					this.stream.WriteByte((byte)text[i]);
				}
			}

			// Token: 0x0600440D RID: 17421 RVA: 0x00198DD4 File Offset: 0x00196FD4
			public void Write(ulong value)
			{
				for (byte b = 0; b < 8; b += 1)
				{
					this.stream.WriteByte((byte)(value >> (int)(56 - b * 8)));
				}
			}

			// Token: 0x0600440E RID: 17422 RVA: 0x00198E08 File Offset: 0x00197008
			public void Write(uint value)
			{
				for (byte b = 0; b < 4; b += 1)
				{
					this.stream.WriteByte((byte)(value >> (int)(24 - b * 8)));
				}
			}

			// Token: 0x0600440F RID: 17423 RVA: 0x00198E3C File Offset: 0x0019703C
			public void Write(ushort value)
			{
				this.stream.WriteByte((byte)(value >> 8));
				this.stream.WriteByte((byte)value);
			}

			// Token: 0x06004410 RID: 17424 RVA: 0x00198E5C File Offset: 0x0019705C
			public void Write(byte value)
			{
				this.stream.WriteByte(value);
			}

			// Token: 0x06004411 RID: 17425 RVA: 0x00198E6C File Offset: 0x0019706C
			void IDisposable.Dispose()
			{
				this.End();
			}

			// Token: 0x0400316D RID: 12653
			private MemoryStream stream;

			// Token: 0x0400316E RID: 12654
			private long startPos;
		}
	}
}
