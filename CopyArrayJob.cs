using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GenerateErosionJobs
{
	// Token: 0x02001482 RID: 5250
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct CopyArrayJob<[IsUnmanaged] T> : IJob where T : struct, ValueType
	{
		// Token: 0x0600772E RID: 30510 RVA: 0x0029E578 File Offset: 0x0029C778
		public void Execute()
		{
			this.CopyTarget.CopyFrom(this.CopySource);
		}

		// Token: 0x040070DB RID: 28891
		[WriteOnly]
		public NativeArray<T> CopyTarget;

		// Token: 0x040070DC RID: 28892
		[Unity.Collections.ReadOnly]
		public NativeArray<T> CopySource;
	}
}
