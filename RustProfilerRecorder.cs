using System;
using Unity.Profiling;

namespace Facepunch.Rust.Profiling
{
	// Token: 0x02001650 RID: 5712
	public struct RustProfilerRecorder
	{
		// Token: 0x0600801D RID: 32797 RVA: 0x002D31FC File Offset: 0x002D13FC
		public RustProfilerRecorder(string column, ProfilerCategory category, string sample, int sampleCount = 1, ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
		{
			this.ColumnName = column;
			this.Recorder = ProfilerRecorder.StartNew(category, sample, sampleCount, options);
		}

		// Token: 0x04007A40 RID: 31296
		public string ColumnName;

		// Token: 0x04007A41 RID: 31297
		public ProfilerRecorder Recorder;
	}
}
