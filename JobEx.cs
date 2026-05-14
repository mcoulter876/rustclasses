using System;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine.Jobs
{
	// Token: 0x020014F3 RID: 5363
	public static class JobEx
	{
		// Token: 0x0600784A RID: 30794 RVA: 0x002A4E74 File Offset: 0x002A3074
		public static int GetBatchSize(int length)
		{
			return Mathf.Max(length / JobsUtility.JobWorkerCount, 64);
		}

		// Token: 0x0600784B RID: 30795 RVA: 0x002A4E84 File Offset: 0x002A3084
		public static JobHandle ScheduleParallel<T>(this T jobData, int arrayLength, JobHandle dependsOn) where T : struct, IJobFor
		{
			return jobData.ScheduleParallel(arrayLength, JobEx.GetBatchSize(arrayLength), dependsOn);
		}

		// Token: 0x0600784C RID: 30796 RVA: 0x002A4E9C File Offset: 0x002A309C
		public static JobHandle ScheduleParallelByRef<T>(this T jobData, int arrayLength, JobHandle dependsOn) where T : struct, IJobFor
		{
			return ref jobData.ScheduleParallelByRef(arrayLength, JobEx.GetBatchSize(arrayLength), dependsOn);
		}

		// Token: 0x0600784D RID: 30797 RVA: 0x002A4EAC File Offset: 0x002A30AC
		public static JobHandle ScheduleParallelReadOnly<T>(this T jobData, TransformAccessArray transforms, JobHandle dependsOn = default(JobHandle)) where T : struct, IJobParallelForTransform
		{
			return jobData.ScheduleReadOnly(transforms, JobEx.GetBatchSize(transforms.length), dependsOn);
		}

		// Token: 0x0600784E RID: 30798 RVA: 0x002A4EC8 File Offset: 0x002A30C8
		public static JobHandle ScheduleParallelReadOnlyByRef<T>(this T jobData, TransformAccessArray transforms, JobHandle dependsOn = default(JobHandle)) where T : struct, IJobParallelForTransform
		{
			return ref jobData.ScheduleReadOnlyByRef(transforms, JobEx.GetBatchSize(transforms.length), dependsOn);
		}
	}
}
