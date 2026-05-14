using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x02001651 RID: 5713
	public static class UnityProfiler
	{
		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x0600801E RID: 32798 RVA: 0x002D3218 File Offset: 0x002D1418
		// (set) Token: 0x0600801F RID: 32799 RVA: 0x002D3220 File Offset: 0x002D1420
		public static bool enabled
		{
			get
			{
				return UnityProfiler._enabled;
			}
			set
			{
				UnityProfiler.SetEnabled(value);
			}
		}

		// Token: 0x06008020 RID: 32800 RVA: 0x002D3228 File Offset: 0x002D1428
		private static void SetEnabled(bool state)
		{
			UnityProfiler._enabled = state;
			UnityProfiler.Unload();
			if (!state)
			{
				return;
			}
			List<ProfilerRecorderHandle> list = new List<ProfilerRecorderHandle>();
			ProfilerRecorderHandle.GetAvailable(list);
			foreach (ProfilerRecorderDescription profilerRecorderDescription in (from x in list
			select ProfilerRecorderHandle.GetDescription(x)).ToList<ProfilerRecorderDescription>())
			{
				if (profilerRecorderDescription.UnitType == ProfilerMarkerDataUnit.TimeNanoseconds && profilerRecorderDescription.Category == ProfilerCategory.Scripts)
				{
					ProfilerRecorder recorder = ProfilerRecorder.StartNew(profilerRecorderDescription.Category, profilerRecorderDescription.Name, 2, ProfilerRecorderOptions.Default);
					UnityProfiler.RecorderInfo item = new UnityProfiler.RecorderInfo
					{
						MethodName = profilerRecorderDescription.Name,
						Recorder = recorder
					};
					UnityProfiler.ActiveRecorders.Add(item);
				}
			}
		}

		// Token: 0x06008021 RID: 32801 RVA: 0x002D3318 File Offset: 0x002D1518
		public static void Unload()
		{
			foreach (UnityProfiler.RecorderInfo recorderInfo in UnityProfiler.ActiveRecorders)
			{
				ProfilerRecorder recorder = recorderInfo.Recorder;
				recorder.Dispose();
			}
			UnityProfiler.ActiveRecorders.Clear();
		}

		// Token: 0x06008022 RID: 32802 RVA: 0x002D337C File Offset: 0x002D157C
		public static void Serialize(AzureAnalyticsUploader uploader, AnalyticsTable table, DateTime timestamp, int frameIndex)
		{
			if (!UnityProfiler.enabled)
			{
				return;
			}
			try
			{
				foreach (UnityProfiler.RecorderInfo recorderInfo in UnityProfiler.ActiveRecorders)
				{
					ProfilerRecorder recorder = recorderInfo.Recorder;
					if (recorder.LastValue != 0L)
					{
						EventRecord eventRecord = EventRecord.CSV();
						EventRecord eventRecord2 = eventRecord.AddField("", frameIndex).AddField("", timestamp).AddField("", recorderInfo.MethodName);
						string key = "";
						recorder = recorderInfo.Recorder;
						eventRecord2.AddField(key, recorder.LastValue).AddField("", ConVar.Server.server_id);
						if (Analytics.UseV2)
						{
							table.Append(eventRecord);
						}
						else
						{
							uploader.Append(eventRecord);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to serialize profiler data: " + ex.Message);
			}
		}

		// Token: 0x04007A42 RID: 31298
		private static List<UnityProfiler.RecorderInfo> ActiveRecorders = new List<UnityProfiler.RecorderInfo>();

		// Token: 0x04007A43 RID: 31299
		private static bool _enabled;

		// Token: 0x02001652 RID: 5714
		private struct RecorderInfo
		{
			// Token: 0x04007A44 RID: 31300
			public string MethodName;

			// Token: 0x04007A45 RID: 31301
			public ProfilerRecorder Recorder;
		}
	}
}
