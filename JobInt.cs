using System;
using Unity.Collections;

namespace Instancing
{
	// Token: 0x02001453 RID: 5203
	public struct JobInt
	{
		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06007649 RID: 30281 RVA: 0x0029A1BC File Offset: 0x002983BC
		// (set) Token: 0x0600764A RID: 30282 RVA: 0x0029A1E4 File Offset: 0x002983E4
		public int Value
		{
			get
			{
				if (!this.Array.IsCreated)
				{
					throw new InvalidOperationException("You must call 'JobInt.Create()' before using this in a job");
				}
				return this.Array[0];
			}
			set
			{
				if (!this.Array.IsCreated)
				{
					throw new InvalidOperationException("You must call 'JobInt.Create()' before using this in a job");
				}
				this.Array[0] = value;
			}
		}

		// Token: 0x0600764B RID: 30283 RVA: 0x0029A20C File Offset: 0x0029840C
		public static JobInt Create()
		{
			return new JobInt
			{
				Array = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory)
			};
		}

		// Token: 0x0600764C RID: 30284 RVA: 0x0029A234 File Offset: 0x00298434
		public static void Destroy(JobInt instance)
		{
			ref instance.Array.SafeDispose<int>();
		}

		// Token: 0x04006FD1 RID: 28625
		private NativeArray<int> Array;
	}
}
