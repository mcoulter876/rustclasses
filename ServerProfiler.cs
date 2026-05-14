using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000741 RID: 1857
[SuppressUnmanagedCodeSecurity]
public static class ServerProfiler
{
	// Token: 0x06004412 RID: 17426 RVA: 0x00198E74 File Offset: 0x00197074
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	public static void Init()
	{
		if (!Environment.CommandLine.Contains("-enableProfiler"))
		{
			Debug.Log("Profiler Disabled!");
			return;
		}
		global::ServerProfiler.mainThreadId = Environment.CurrentManagedThreadId;
		global::ServerProfiler.Native.Install();
		global::ServerProfiler.canBeActivated = true;
		global::ServerProfiler.ImmediateModeEnabled = true;
		Debug.Log("Profiler Initialized!");
		global::PostUpdateHook.EndOfFrame = (Action)Delegate.Combine(global::PostUpdateHook.EndOfFrame, new Action(global::ServerProfiler.OnFrameEnd));
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x00198EE4 File Offset: 0x001970E4
	public static void RecordNextFrames(int frames, Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> onDone)
	{
		if (onDone == null || !global::ServerProfiler.IsEnabled())
		{
			return;
		}
		global::ServerProfiler.onDoneCallback = onDone;
		global::ServerProfiler.Native.SetStorageType(0);
		global::ServerProfiler.Native.SetFramesToRecord((byte)Math.Clamp(frames, 1, 10));
		global::ServerProfiler.Native.TakeSnapshot();
		global::ServerProfiler.isContinuous = false;
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x00198F18 File Offset: 0x00197118
	public static void RecordIntoBuffer(uint mainThreadCap, uint workerThreadCap, Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> onDone)
	{
		if (onDone == null || !global::ServerProfiler.IsEnabled())
		{
			return;
		}
		global::ServerProfiler.onDoneCallback = onDone;
		global::ServerProfiler.Native.SetStorageType(1);
		global::ServerProfiler.Native.SetFixedBufferCap(mainThreadCap, workerThreadCap);
		global::ServerProfiler.Native.TakeSnapshot();
		global::ServerProfiler.isContinuous = false;
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x00198F44 File Offset: 0x00197144
	public static void StartContinuousRecording(byte maxStackDepth, Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> onDone)
	{
		if (onDone == null || !global::ServerProfiler.IsEnabled())
		{
			return;
		}
		global::ServerProfiler.onDoneCallback = onDone;
		global::ServerProfiler.Native.SetStorageType(1);
		global::ServerProfiler.Native.SetFixedBufferCap(33554432U, 8388608U);
		global::ServerProfiler.Native.StartContinuousProfiling(maxStackDepth);
		global::ServerProfiler.isContinuous = true;
	}

	// Token: 0x06004416 RID: 17430 RVA: 0x00198F7C File Offset: 0x0019717C
	public static void StopContinuousRecording()
	{
		global::ServerProfiler.Native.StopContinuousProfiling();
		global::ServerProfiler.onDoneCallback = null;
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x00198F8C File Offset: 0x0019718C
	public static void ResumeContinuousRecording()
	{
		global::ServerProfiler.Native.ResumeContinuousProfiling();
	}

	// Token: 0x06004418 RID: 17432 RVA: 0x00198F94 File Offset: 0x00197194
	public static void ReleaseResources()
	{
		global::ServerProfiler.Native.ReleaseResources();
	}

	// Token: 0x06004419 RID: 17433 RVA: 0x00198F9C File Offset: 0x0019719C
	public static bool IsEnabled()
	{
		return global::ServerProfiler.canBeActivated;
	}

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x0600441A RID: 17434 RVA: 0x00198FA4 File Offset: 0x001971A4
	public static bool IsRunning
	{
		get
		{
			return global::ServerProfiler.onDoneCallback != null;
		}
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x00198FB0 File Offset: 0x001971B0
	public unsafe static void OnFrameEnd()
	{
		if (global::ServerProfiler.Native.OnFrameEnd())
		{
			global::ServerProfiler.Profile** ptr;
			byte b;
			global::ServerProfiler.Native.GetData(out ptr, out b);
			List<global::ServerProfiler.Profile> list = new List<global::ServerProfiler.Profile>((int)b);
			for (byte b2 = 0; b2 < b; b2 += 1)
			{
				if (((IntPtr*)(ptr + (IntPtr)b2 * (IntPtr)sizeof(global::ServerProfiler.Profile*) / (IntPtr)sizeof(global::ServerProfiler.Profile*)))->WriteEnd > 0U)
				{
					list.Add(*(*(IntPtr*)(ptr + (IntPtr)b2 * (IntPtr)sizeof(global::ServerProfiler.Profile*) / (IntPtr)sizeof(global::ServerProfiler.Profile*))));
				}
			}
			global::ServerProfiler.MemoryState* ptr2;
			global::ServerProfiler.Native.GetMemoryUsage(out ptr2);
			global::ServerProfiler.MemoryState arg = *ptr2;
			global::ServerProfiler.onDoneCallback(list, arg);
			if (!global::ServerProfiler.isContinuous)
			{
				global::ServerProfiler.onDoneCallback = null;
			}
		}
		global::ServerProfiler.canExportThisFrame = (global::ServerProfiler.nextExportUnlock <= 0f);
	}

	// Token: 0x0600441C RID: 17436 RVA: 0x00199058 File Offset: 0x00197258
	public static TimeSpan TimestampToTimespan(long stamp)
	{
		return TimeSpan.FromMilliseconds((double)stamp / 1000000.0);
	}

	// Token: 0x0600441D RID: 17437 RVA: 0x0019906C File Offset: 0x0019726C
	public static long TimestampToMicros(long stamp)
	{
		return stamp / 1000L;
	}

	// Token: 0x0600441E RID: 17438 RVA: 0x00199078 File Offset: 0x00197278
	public unsafe static void AppendNameTo(global::ServerProfiler.Native.MonoMethod* method, StringBuilder builder)
	{
		byte* ptr = method->Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append('!');
		ptr = method->Class->Name;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append("::");
		ptr = method->Name;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x001990F8 File Offset: 0x001972F8
	public unsafe static void AppendNameTo(global::ServerProfiler.Native.MonoMethod* method, global::ProfileExporter.JSON.StringStream builder)
	{
		byte* ptr = method->Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append('!');
		ptr = method->Class->Name;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append("::");
		ptr = method->Name;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
	}

	// Token: 0x06004420 RID: 17440 RVA: 0x00199174 File Offset: 0x00197374
	public unsafe static void SerializeNameTo(global::ServerProfiler.Native.MonoMethod* method, MemoryStream stream)
	{
		long position = stream.Position;
		ushort num = 0;
		stream.WriteByte(0);
		stream.WriteByte(0);
		byte* ptr = method->Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			stream.WriteByte(*ptr);
			ptr++;
			num += 1;
		}
		stream.WriteByte(33);
		num += 1;
		ptr = method->Class->Name;
		while (*ptr != 0)
		{
			stream.WriteByte(*ptr);
			ptr++;
			num += 1;
		}
		stream.WriteByte(58);
		stream.WriteByte(58);
		num += 2;
		ptr = method->Name;
		while (*ptr != 0)
		{
			stream.WriteByte(*ptr);
			ptr++;
			num += 1;
		}
		byte[] buffer = stream.GetBuffer();
		buffer[(int)(checked((IntPtr)position))] = (byte)(num >> 8);
		buffer[(int)(checked((IntPtr)(unchecked(position + 1L))))] = (byte)num;
	}

	// Token: 0x06004421 RID: 17441 RVA: 0x0019923C File Offset: 0x0019743C
	public unsafe static void AppendNameTo(global::ServerProfiler.Alloc alloc, StringBuilder builder)
	{
		byte* ptr = alloc.Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append('!');
		ptr = alloc.Class->Name;
		while (*ptr != 0)
		{
			char c = (char)(*ptr);
			builder.Append(c);
			if (alloc.FlatArraySize > 0U && c == '[')
			{
				builder.Append(alloc.FlatArraySize);
			}
			ptr++;
		}
	}

	// Token: 0x06004422 RID: 17442 RVA: 0x001992B4 File Offset: 0x001974B4
	public unsafe static void AppendNameTo(global::ServerProfiler.Alloc alloc, global::ProfileExporter.JSON.StringStream builder)
	{
		byte* ptr = alloc.Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			builder.Append((char)(*ptr));
			ptr++;
		}
		builder.Append('!');
		ptr = alloc.Class->Name;
		while (*ptr != 0)
		{
			char c = (char)(*ptr);
			builder.Append(c);
			if (alloc.FlatArraySize > 0U && c == '[')
			{
				builder.Append((long)((ulong)alloc.FlatArraySize));
			}
			ptr++;
		}
	}

	// Token: 0x06004423 RID: 17443 RVA: 0x00199328 File Offset: 0x00197528
	public unsafe static void SerializeNameTo(global::ServerProfiler.Alloc alloc, MemoryStream stream)
	{
		long position = stream.Position;
		ushort num = 0;
		stream.WriteByte(0);
		stream.WriteByte(0);
		byte* ptr = alloc.Class->Image->AssemblyName;
		while (*ptr != 0)
		{
			stream.WriteByte(*ptr);
			ptr++;
			num += 1;
		}
		stream.WriteByte(33);
		num += 1;
		ptr = alloc.Class->Name;
		while (*ptr != 0)
		{
			stream.WriteByte(*ptr);
			ptr++;
			num += 1;
		}
		byte[] buffer = stream.GetBuffer();
		buffer[(int)(checked((IntPtr)position))] = (byte)(num >> 8);
		buffer[(int)(checked((IntPtr)(unchecked(position + 1L))))] = (byte)num;
	}

	// Token: 0x06004424 RID: 17444 RVA: 0x001993BC File Offset: 0x001975BC
	public static int GetMainThreadId()
	{
		return global::ServerProfiler.mainThreadId;
	}

	// Token: 0x06004425 RID: 17445 RVA: 0x001993C4 File Offset: 0x001975C4
	private unsafe static global::ServerProfiler.RecorderHandle CreateRecorder()
	{
		global::ServerProfiler.ValidateIsOnMainThread();
		byte b;
		if (global::ServerProfiler.Native.AllocateRecorder(&b))
		{
			return new global::ServerProfiler.RecorderHandle(b + 1);
		}
		return default(global::ServerProfiler.RecorderHandle);
	}

	// Token: 0x06004426 RID: 17446 RVA: 0x001993F4 File Offset: 0x001975F4
	public static void StartRecording(out global::ServerProfiler.RecorderHandle handle, bool shouldRecord = true)
	{
		handle = default(global::ServerProfiler.RecorderHandle);
		if (!global::ServerProfiler.ImmediateModeEnabled || !shouldRecord || global::ServerProfiler.alreadyRecording || !global::ServerProfiler.canExportThisFrame)
		{
			return;
		}
		handle = global::ServerProfiler.CreateRecorder();
		if (!handle.IsValid)
		{
			return;
		}
		global::ServerProfiler.alreadyRecording = true;
		global::ServerProfiler.Native.ConfigureRecorderStorage(handle.Id, 12582912U, 1048576U);
		global::ServerProfiler.Native.ConfigureRecorderType(handle.Id, global::ServerProfiler.Native.RecordingType.Forward);
		global::ServerProfiler.Native.StartRecording(handle.Id);
	}

	// Token: 0x06004427 RID: 17447 RVA: 0x00199468 File Offset: 0x00197668
	public static void EndRecording(global::ServerProfiler.RecorderHandle handle)
	{
		if (!handle.IsValid)
		{
			return;
		}
		global::ServerProfiler.ValidateIsOnMainThread();
		global::ServerProfiler.Native.StopRecording(handle.Id);
		global::ServerProfiler.alreadyRecording = false;
	}

	// Token: 0x06004428 RID: 17448 RVA: 0x0019948C File Offset: 0x0019768C
	public unsafe static global::ServerProfiler.RecorderState GetRecorderState(global::ServerProfiler.RecorderHandle handle)
	{
		if (!handle.IsValid)
		{
			return default(global::ServerProfiler.RecorderState);
		}
		long timestamp;
		if (!global::ServerProfiler.Native.GetRecordingTimestamp(handle.Id, &timestamp))
		{
			return default(global::ServerProfiler.RecorderState);
		}
		global::ServerProfiler.Native.ThreadData* ptr;
		byte b;
		global::ServerProfiler.Native.MemoryData memoryData;
		global::ServerProfiler.Native.GetRecordedData(handle.Id, &ptr, &b, &memoryData);
		List<global::ServerProfiler.Profile> list = new List<global::ServerProfiler.Profile>((int)b);
		for (int i = 0; i < (int)b; i++)
		{
			global::ServerProfiler.Native.ThreadData threadData = ptr[i];
			global::ServerProfiler.Profile item = new global::ServerProfiler.Profile
			{
				Data = threadData.Storage,
				WriteEnd = threadData.StorageEnd,
				ThreadId = threadData.ThreadId,
				Timestamp = timestamp
			};
			list.Add(item);
		}
		global::ServerProfiler.MemoryState memState = new global::ServerProfiler.MemoryState
		{
			Readings = memoryData.Storage,
			Created = (uint)(memoryData.StorageEnd / (ulong)sizeof(global::ServerProfiler.Native.MemoryData))
		};
		return new global::ServerProfiler.RecorderState(list, memState);
	}

	// Token: 0x06004429 RID: 17449 RVA: 0x0019958C File Offset: 0x0019778C
	public static void ReleaseState(global::ServerProfiler.RecorderHandle handle)
	{
		if (!handle.IsValid)
		{
			return;
		}
		global::ServerProfiler.Native.FreeRecorder(handle.Id);
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x001995A4 File Offset: 0x001977A4
	public static global::ServerProfiler.ScopeRecorder RecordScope(string name, bool shouldRecord = true)
	{
		global::ServerProfiler.RecorderHandle recorderHandle;
		return global::ServerProfiler.RecordScope(name, shouldRecord, out recorderHandle);
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x001995BC File Offset: 0x001977BC
	public static global::ServerProfiler.ScopeRecorder RecordScope(string name, bool shouldRecord, out global::ServerProfiler.RecorderHandle handle)
	{
		global::ServerProfiler.StartRecording(out handle, shouldRecord);
		return new global::ServerProfiler.ScopeRecorder(handle, name);
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x001995D4 File Offset: 0x001977D4
	public static global::ServerProfiler.SlowScopeRecorder RecordScopeIfSlow(string name, TimeSpan slowLimit, bool shouldRecord = true)
	{
		global::ServerProfiler.RecorderHandle recorderHandle;
		return global::ServerProfiler.RecordScopeIfSlow(name, slowLimit, shouldRecord, out recorderHandle);
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x001995EC File Offset: 0x001977EC
	public static global::ServerProfiler.SlowScopeRecorder RecordScopeIfSlow(string name, TimeSpan slowLimit, bool shouldRecord, out global::ServerProfiler.RecorderHandle handle)
	{
		global::ServerProfiler.StartRecording(out handle, shouldRecord);
		return new global::ServerProfiler.SlowScopeRecorder(handle, name, slowLimit);
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x00199604 File Offset: 0x00197804
	public static void ResetExportInterval()
	{
		global::ServerProfiler.nextExportUnlock = 0f;
		global::ServerProfiler.canExportThisFrame = true;
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x0019961C File Offset: 0x0019781C
	private static void ExportRecording(global::ServerProfiler.RecorderHandle handle, string name)
	{
		if (!handle.IsValid)
		{
			return;
		}
		global::ServerProfiler.nextExportUnlock = (float)global::ServerProfiler.ExportIntervalS;
		if (global::ServerProfiler.ExportAsync)
		{
			global::ServerProfiler.RecordTaskState recordTaskState = new global::ServerProfiler.RecordTaskState
			{
				handle = handle,
				name = name
			};
			Task.Factory.StartNew(delegate(object stateBox)
			{
				global::ServerProfiler.RecordTaskState recordTaskState2 = (global::ServerProfiler.RecordTaskState)stateBox;
				global::ServerProfiler.RecorderState recorderState2 = global::ServerProfiler.GetRecorderState(recordTaskState2.handle);
				global::ProfileExporter.JSON.Export(recordTaskState2.name, recorderState2.ThreadProfiles, recorderState2.MemoryState);
				global::ServerProfiler.ReleaseState(recordTaskState2.handle);
			}, recordTaskState);
			return;
		}
		global::ServerProfiler.RecorderState recorderState = global::ServerProfiler.GetRecorderState(handle);
		global::ProfileExporter.JSON.Export(name, recorderState.ThreadProfiles, recorderState.MemoryState);
		global::ServerProfiler.ReleaseState(handle);
	}

	// Token: 0x06004430 RID: 17456 RVA: 0x001996B8 File Offset: 0x001978B8
	private static void ValidateIsOnMainThread()
	{
	}

	// Token: 0x0400316F RID: 12655
	public const byte MaxFrames = 10;

	// Token: 0x04003170 RID: 12656
	private static bool canBeActivated = false;

	// Token: 0x04003171 RID: 12657
	private static Action<IList<global::ServerProfiler.Profile>, global::ServerProfiler.MemoryState> onDoneCallback;

	// Token: 0x04003172 RID: 12658
	private static bool isContinuous = false;

	// Token: 0x04003173 RID: 12659
	private static int mainThreadId;

	// Token: 0x04003174 RID: 12660
	public static bool ImmediateModeEnabled = false;

	// Token: 0x04003175 RID: 12661
	public static bool ExportAsync = true;

	// Token: 0x04003176 RID: 12662
	public static int ExportIntervalS = 1800;

	// Token: 0x04003177 RID: 12663
	private static bool canExportThisFrame = true;

	// Token: 0x04003178 RID: 12664
	private static RealTimeUntil nextExportUnlock = 0f;

	// Token: 0x04003179 RID: 12665
	private static bool alreadyRecording;

	// Token: 0x02000742 RID: 1858
	[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 9)]
	public struct Mark
	{
		// Token: 0x0400317A RID: 12666
		public long Timestamp;

		// Token: 0x0400317B RID: 12667
		public global::ServerProfiler.Mark.Type Event;

		// Token: 0x02000743 RID: 1859
		public enum Type : byte
		{
			// Token: 0x0400317D RID: 12669
			Sync,
			// Token: 0x0400317E RID: 12670
			Enter,
			// Token: 0x0400317F RID: 12671
			Exit,
			// Token: 0x04003180 RID: 12672
			Exception,
			// Token: 0x04003181 RID: 12673
			Alloc,
			// Token: 0x04003182 RID: 12674
			GCBegin,
			// Token: 0x04003183 RID: 12675
			GCEnd,
			// Token: 0x04003184 RID: 12676
			AllocWithStack
		}
	}

	// Token: 0x02000744 RID: 1860
	public struct Alloc
	{
		// Token: 0x04003185 RID: 12677
		public unsafe global::ServerProfiler.Native.MonoClass* Class;

		// Token: 0x04003186 RID: 12678
		public unsafe global::ServerProfiler.Native.MonoMethod* LastMethod;

		// Token: 0x04003187 RID: 12679
		public uint AlignedSize;

		// Token: 0x04003188 RID: 12680
		public uint FlatArraySize;
	}

	// Token: 0x02000745 RID: 1861
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	public struct Profile
	{
		// Token: 0x04003189 RID: 12681
		[FieldOffset(0)]
		public unsafe byte* Data;

		// Token: 0x0400318A RID: 12682
		[FieldOffset(16)]
		public uint WriteEnd;

		// Token: 0x0400318B RID: 12683
		[FieldOffset(20)]
		public int ThreadId;

		// Token: 0x0400318C RID: 12684
		[FieldOffset(24)]
		public long Timestamp;
	}

	// Token: 0x02000746 RID: 1862
	[StructLayout(LayoutKind.Sequential, Size = 64)]
	public struct MemoryReading
	{
		// Token: 0x0400318D RID: 12685
		public long Timestamp;

		// Token: 0x0400318E RID: 12686
		public ulong WorkingSet;

		// Token: 0x0400318F RID: 12687
		public ulong VirtualSet;
	}

	// Token: 0x02000747 RID: 1863
	[StructLayout(LayoutKind.Sequential, Size = 16)]
	public struct MemoryState
	{
		// Token: 0x04003190 RID: 12688
		public unsafe global::ServerProfiler.MemoryReading* Readings;

		// Token: 0x04003191 RID: 12689
		public uint Created;
	}

	// Token: 0x02000748 RID: 1864
	public enum NotifyMetric : byte
	{
		// Token: 0x04003193 RID: 12691
		TotalAllocCount,
		// Token: 0x04003194 RID: 12692
		TotalMem,
		// Token: 0x04003195 RID: 12693
		MainAllocCount,
		// Token: 0x04003196 RID: 12694
		MainMem,
		// Token: 0x04003197 RID: 12695
		WorkerAllocCount,
		// Token: 0x04003198 RID: 12696
		WorkerMem,
		// Token: 0x04003199 RID: 12697
		Count
	}

	// Token: 0x02000749 RID: 1865
	public static class Native
	{
		// Token: 0x06004432 RID: 17458
		[DllImport("ServerProfiler.Core")]
		public static extern void Install();

		// Token: 0x06004433 RID: 17459
		[DllImport("ServerProfiler.Core")]
		public static extern void SetStorageType(byte aStorageType);

		// Token: 0x06004434 RID: 17460
		[DllImport("ServerProfiler.Core")]
		public static extern bool SetFramesToRecord(byte aFrameCount);

		// Token: 0x06004435 RID: 17461
		[DllImport("ServerProfiler.Core")]
		public static extern bool SetFixedBufferCap(uint aMainThreadCap, uint aWorkerThreadCap);

		// Token: 0x06004436 RID: 17462
		[DllImport("ServerProfiler.Core")]
		public static extern void TakeSnapshot();

		// Token: 0x06004437 RID: 17463
		[DllImport("ServerProfiler.Core")]
		public static extern void StartContinuousProfiling(byte aMaxStackDepth);

		// Token: 0x06004438 RID: 17464
		[DllImport("ServerProfiler.Core")]
		public static extern void StopContinuousProfiling();

		// Token: 0x06004439 RID: 17465
		[DllImport("ServerProfiler.Core")]
		public static extern void ResumeContinuousProfiling();

		// Token: 0x0600443A RID: 17466
		[DllImport("ServerProfiler.Core")]
		public static extern void SetContinuousProfilerNotifySettings(global::ServerProfiler.NotifyMetric aSetting, uint aValue);

		// Token: 0x0600443B RID: 17467
		[DllImport("ServerProfiler.Core")]
		public static extern bool OnFrameEnd();

		// Token: 0x0600443C RID: 17468
		[DllImport("ServerProfiler.Core")]
		public unsafe static extern void GetData(out global::ServerProfiler.Profile** profiles, out byte count);

		// Token: 0x0600443D RID: 17469
		[DllImport("ServerProfiler.Core")]
		public unsafe static extern void GetMemoryUsage(out global::ServerProfiler.MemoryState* state);

		// Token: 0x0600443E RID: 17470
		[DllImport("ServerProfiler.Core")]
		public static extern bool ReleaseResources();

		// Token: 0x0600443F RID: 17471
		[DllImport("ServerProfiler.Core")]
		public unsafe static extern bool AllocateRecorder(byte* handle);

		// Token: 0x06004440 RID: 17472
		[DllImport("ServerProfiler.Core")]
		public static extern void FreeRecorder(byte handle);

		// Token: 0x06004441 RID: 17473
		[DllImport("ServerProfiler.Core")]
		public static extern void ConfigureRecorderStorage(byte handle, uint mainThreadCapacity, uint workerThreadCapacity);

		// Token: 0x06004442 RID: 17474
		[DllImport("ServerProfiler.Core")]
		public static extern void ConfigureRecorderType(byte handle, global::ServerProfiler.Native.RecordingType type);

		// Token: 0x06004443 RID: 17475
		[DllImport("ServerProfiler.Core")]
		public static extern void ConfigureRecorderFramesToRecord(byte handle, ushort aFrameCount);

		// Token: 0x06004444 RID: 17476
		[DllImport("ServerProfiler.Core")]
		public static extern void StartRecording(byte handle);

		// Token: 0x06004445 RID: 17477
		[DllImport("ServerProfiler.Core")]
		public static extern void StopRecording(byte handle);

		// Token: 0x06004446 RID: 17478
		[DllImport("ServerProfiler.Core")]
		public unsafe static extern bool GetRecordedData(byte handle, global::ServerProfiler.Native.ThreadData** threadDatas, byte* count, global::ServerProfiler.Native.MemoryData* aMemState);

		// Token: 0x06004447 RID: 17479
		[DllImport("ServerProfiler.Core")]
		public unsafe static extern bool GetRecordingTimestamp(byte handle, long* timestamp);

		// Token: 0x0200074A RID: 1866
		[StructLayout(LayoutKind.Explicit)]
		public struct MonoImage
		{
			// Token: 0x0400319A RID: 12698
			[FieldOffset(48)]
			public unsafe byte* AssemblyName;
		}

		// Token: 0x0200074B RID: 1867
		[StructLayout(LayoutKind.Explicit)]
		public struct MonoClass
		{
			// Token: 0x0400319B RID: 12699
			private const int ImageOffset = 64;

			// Token: 0x0400319C RID: 12700
			[FieldOffset(64)]
			public unsafe global::ServerProfiler.Native.MonoImage* Image;

			// Token: 0x0400319D RID: 12701
			[FieldOffset(72)]
			public unsafe byte* Name;

			// Token: 0x0400319E RID: 12702
			[FieldOffset(80)]
			public unsafe byte* Namespace;
		}

		// Token: 0x0200074C RID: 1868
		[StructLayout(LayoutKind.Explicit)]
		public struct MonoMethod
		{
			// Token: 0x0400319F RID: 12703
			[FieldOffset(8)]
			public unsafe global::ServerProfiler.Native.MonoClass* Class;

			// Token: 0x040031A0 RID: 12704
			[FieldOffset(24)]
			public unsafe byte* Name;
		}

		// Token: 0x0200074D RID: 1869
		[StructLayout(LayoutKind.Explicit)]
		public struct MonoVTable
		{
			// Token: 0x040031A1 RID: 12705
			[FieldOffset(0)]
			public unsafe global::ServerProfiler.Native.MonoClass* Class;
		}

		// Token: 0x0200074E RID: 1870
		[StructLayout(LayoutKind.Explicit)]
		public struct MonoObject
		{
			// Token: 0x040031A2 RID: 12706
			[FieldOffset(0)]
			public unsafe global::ServerProfiler.Native.MonoVTable* VTable;
		}

		// Token: 0x0200074F RID: 1871
		public enum StorageType : byte
		{
			// Token: 0x040031A4 RID: 12708
			FrameLimited,
			// Token: 0x040031A5 RID: 12709
			FixedBuffer
		}

		// Token: 0x02000750 RID: 1872
		[StructLayout(LayoutKind.Explicit)]
		public struct ThreadData
		{
			// Token: 0x040031A6 RID: 12710
			[FieldOffset(0)]
			public unsafe byte* Storage;

			// Token: 0x040031A7 RID: 12711
			[FieldOffset(8)]
			public uint StorageEnd;

			// Token: 0x040031A8 RID: 12712
			[FieldOffset(12)]
			public int ThreadId;
		}

		// Token: 0x02000751 RID: 1873
		[StructLayout(LayoutKind.Explicit, Size = 16)]
		public struct MemoryData
		{
			// Token: 0x040031A9 RID: 12713
			[FieldOffset(0)]
			public unsafe global::ServerProfiler.MemoryReading* Storage;

			// Token: 0x040031AA RID: 12714
			[FieldOffset(8)]
			public ulong StorageEnd;
		}

		// Token: 0x02000752 RID: 1874
		public enum RecordingType : byte
		{
			// Token: 0x040031AC RID: 12716
			Forward,
			// Token: 0x040031AD RID: 12717
			Continuous
		}
	}

	// Token: 0x02000753 RID: 1875
	public struct RecorderHandle
	{
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06004448 RID: 17480 RVA: 0x001996F8 File Offset: 0x001978F8
		public byte Id
		{
			get
			{
				return this.id - 1;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06004449 RID: 17481 RVA: 0x00199704 File Offset: 0x00197904
		public bool IsValid
		{
			get
			{
				return this.id > 0;
			}
		}

		// Token: 0x0600444A RID: 17482 RVA: 0x00199710 File Offset: 0x00197910
		public RecorderHandle(byte id)
		{
			this.id = id;
		}

		// Token: 0x040031AE RID: 12718
		private byte id;
	}

	// Token: 0x02000754 RID: 1876
	public struct RecorderState
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600444B RID: 17483 RVA: 0x0019971C File Offset: 0x0019791C
		public bool IsValid
		{
			get
			{
				return this.ThreadProfiles != null;
			}
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x00199728 File Offset: 0x00197928
		public RecorderState(List<global::ServerProfiler.Profile> threadProfiles, global::ServerProfiler.MemoryState memState)
		{
			this.ThreadProfiles = threadProfiles;
			this.MemoryState = memState;
		}

		// Token: 0x040031AF RID: 12719
		public readonly List<global::ServerProfiler.Profile> ThreadProfiles;

		// Token: 0x040031B0 RID: 12720
		public readonly global::ServerProfiler.MemoryState MemoryState;
	}

	// Token: 0x02000755 RID: 1877
	public struct ScopeRecorder : IDisposable
	{
		// Token: 0x0600444D RID: 17485 RVA: 0x00199738 File Offset: 0x00197938
		public ScopeRecorder(global::ServerProfiler.RecorderHandle handle, string name)
		{
			this.handle = handle;
			this.name = name;
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x00199748 File Offset: 0x00197948
		void IDisposable.Dispose()
		{
			global::ServerProfiler.EndRecording(this.handle);
			if (this.handle.IsValid)
			{
				global::ServerProfiler.ExportRecording(this.handle, this.name);
			}
		}

		// Token: 0x040031B1 RID: 12721
		private global::ServerProfiler.RecorderHandle handle;

		// Token: 0x040031B2 RID: 12722
		private string name;
	}

	// Token: 0x02000756 RID: 1878
	public struct SlowScopeRecorder : IDisposable
	{
		// Token: 0x0600444F RID: 17487 RVA: 0x00199774 File Offset: 0x00197974
		public SlowScopeRecorder(global::ServerProfiler.RecorderHandle handle, string name, TimeSpan slowLimit)
		{
			this.handle = handle;
			this.timeLimit = DateTime.Now + slowLimit;
			this.name = name;
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x00199798 File Offset: 0x00197998
		void IDisposable.Dispose()
		{
			global::ServerProfiler.EndRecording(this.handle);
			if (this.handle.IsValid && DateTime.Now > this.timeLimit)
			{
				global::ServerProfiler.ExportRecording(this.handle, this.name);
				return;
			}
			global::ServerProfiler.ReleaseState(this.handle);
		}

		// Token: 0x040031B3 RID: 12723
		private global::ServerProfiler.RecorderHandle handle;

		// Token: 0x040031B4 RID: 12724
		private DateTime timeLimit;

		// Token: 0x040031B5 RID: 12725
		private string name;
	}

	// Token: 0x02000757 RID: 1879
	private struct RecordTaskState
	{
		// Token: 0x040031B6 RID: 12726
		public global::ServerProfiler.RecorderHandle handle;

		// Token: 0x040031B7 RID: 12727
		public string name;
	}
}
