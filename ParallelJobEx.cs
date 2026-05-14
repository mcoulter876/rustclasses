using System;
using Unity.Jobs;

namespace UnityEngine.Jobs
{
	// Token: 0x020014F4 RID: 5364
	public static class ParallelJobEx
	{
		// Token: 0x0600784F RID: 30799 RVA: 0x002A4EE0 File Offset: 0x002A30E0
		public static JobHandle ScheduleParallel<T>(this T jobData, int arrayLength, JobHandle dependsOn) where T : struct, IJobParallelFor
		{
			return jobData.Schedule(arrayLength, JobEx.GetBatchSize(arrayLength), dependsOn);
		}

		// Token: 0x06007850 RID: 30800 RVA: 0x002A4EF8 File Offset: 0x002A30F8
		public static JobHandle ScheduleParallelByRef<T>(this T jobData, int arrayLength, JobHandle dependsOn) where T : struct, IJobParallelFor
		{
			return ref jobData.ScheduleByRef(arrayLength, JobEx.GetBatchSize(arrayLength), dependsOn);
		}
	}
}
