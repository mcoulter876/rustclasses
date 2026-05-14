using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Rust.Water5
{
	// Token: 0x02001808 RID: 6152
	internal struct NativeOceanDisplacementShort3 : IDisposable
	{
		// Token: 0x06008EC5 RID: 36549 RVA: 0x0032B5B8 File Offset: 0x003297B8
		public static NativeOceanDisplacementShort3 Create(int x, int y, int z)
		{
			return new NativeOceanDisplacementShort3
			{
				_arr = new NativeArray<OceanDisplacementShort3>(x * y * z, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
				spectrumCount = x,
				frameCount = y
			};
		}

		// Token: 0x06008EC6 RID: 36550 RVA: 0x0032B5F4 File Offset: 0x003297F4
		public static NativeOceanDisplacementShort3 Create(OceanDisplacementShort3[,,] simData)
		{
			NativeOceanDisplacementShort3 nativeOceanDisplacementShort = default(NativeOceanDisplacementShort3);
			nativeOceanDisplacementShort._arr = new NativeArray<OceanDisplacementShort3>(simData.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			nativeOceanDisplacementShort.spectrumCount = simData.GetLength(0);
			nativeOceanDisplacementShort.frameCount = simData.GetLength(1);
			for (int i = 0; i < nativeOceanDisplacementShort.spectrumCount; i++)
			{
				for (int j = 0; j < nativeOceanDisplacementShort.frameCount; j++)
				{
					for (int k = 0; k < simData.GetLength(2); k++)
					{
						nativeOceanDisplacementShort._arr[i * nativeOceanDisplacementShort.spectrumCount + j * nativeOceanDisplacementShort.frameCount + k] = simData[i, j, k];
					}
				}
			}
			return nativeOceanDisplacementShort;
		}

		// Token: 0x17000D52 RID: 3410
		public OceanDisplacementShort3 this[int x, int y, int z]
		{
			get
			{
				return this._arr[z * this.spectrumCount * this.frameCount + y * this.spectrumCount + x];
			}
			set
			{
				this._arr[z * this.spectrumCount * this.frameCount + y * this.spectrumCount + x] = value;
			}
		}

		// Token: 0x06008EC9 RID: 36553 RVA: 0x0032B6EC File Offset: 0x003298EC
		public unsafe OceanDisplacementShort3* GetUnsafePtr()
		{
			if (!this._arr.IsCreated)
			{
				return null;
			}
			return (OceanDisplacementShort3*)this._arr.GetUnsafePtr<OceanDisplacementShort3>();
		}

		// Token: 0x06008ECA RID: 36554 RVA: 0x0032B70C File Offset: 0x0032990C
		public NativeArray<OceanDisplacementShort3>.ReadOnly GetNativeRawReadOnly()
		{
			return this._arr.AsReadOnly();
		}

		// Token: 0x06008ECB RID: 36555 RVA: 0x0032B71C File Offset: 0x0032991C
		public NativeArray<OceanDisplacementShort3> GetNativeRaw()
		{
			return this._arr;
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06008ECC RID: 36556 RVA: 0x0032B724 File Offset: 0x00329924
		public int Length
		{
			get
			{
				return this._arr.Length;
			}
		}

		// Token: 0x06008ECD RID: 36557 RVA: 0x0032B734 File Offset: 0x00329934
		public void Dispose()
		{
			this._arr.Dispose();
		}

		// Token: 0x06008ECE RID: 36558 RVA: 0x0032B744 File Offset: 0x00329944
		public NativeOceanDisplacementShort3.ReadOnly AsReadOnly()
		{
			return new NativeOceanDisplacementShort3.ReadOnly(this._arr.AsReadOnly(), this.spectrumCount, this.frameCount);
		}

		// Token: 0x0400886B RID: 34923
		[NativeDisableParallelForRestriction]
		private NativeArray<OceanDisplacementShort3> _arr;

		// Token: 0x0400886C RID: 34924
		private int spectrumCount;

		// Token: 0x0400886D RID: 34925
		private int frameCount;

		// Token: 0x02001809 RID: 6153
		public readonly struct ReadOnly
		{
			// Token: 0x06008ECF RID: 36559 RVA: 0x0032B764 File Offset: 0x00329964
			public ReadOnly(NativeArray<OceanDisplacementShort3>.ReadOnly oceanDisplacementShort3s, int spectrumCount, int frameCount)
			{
				this.oceanDisplacementShort3S = oceanDisplacementShort3s;
				this.spectrumCount = spectrumCount;
				this.frameCount = frameCount;
			}

			// Token: 0x17000D54 RID: 3412
			public OceanDisplacementShort3 this[int x, int y, int z]
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this.oceanDisplacementShort3S[z * this.spectrumCount * this.frameCount + y * this.spectrumCount + x];
				}
			}

			// Token: 0x0400886E RID: 34926
			private readonly NativeArray<OceanDisplacementShort3>.ReadOnly oceanDisplacementShort3S;

			// Token: 0x0400886F RID: 34927
			private readonly int spectrumCount;

			// Token: 0x04008870 RID: 34928
			private readonly int frameCount;
		}
	}
}
