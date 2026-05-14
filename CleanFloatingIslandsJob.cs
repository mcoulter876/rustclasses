using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;

// Token: 0x0200091B RID: 2331
[BurstCompile]
internal struct CleanFloatingIslandsJob : IJob
{
	// Token: 0x06004D45 RID: 19781 RVA: 0x001C1118 File Offset: 0x001BF318
	public void Execute()
	{
		NativeBitArray nativeBitArray = new NativeBitArray(this.Sampler.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);
		CleanFloatingIslandsJob.NativeStack nativeStack = new CleanFloatingIslandsJob.NativeStack(Allocator.Temp);
		int width = this.Sampler.Width;
		int depth = this.Sampler.Depth;
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < depth; j++)
			{
				int3 @int = new int3(i, 1, j);
				int num = this.Sampler.ToIndex(@int);
				if (this.Sampler[num])
				{
					nativeStack.Push(@int);
					nativeBitArray.Set(num, true);
				}
			}
		}
		int3 int2;
		while (nativeStack.TryPop(out int2))
		{
			int num2 = int2.x - 1;
			int3 int3 = new int3(num2, int2.yz);
			int pos;
			while (this.Sampler.InBounds(int3) && this.Sampler[pos = this.Sampler.ToIndex(int3)] && !nativeBitArray.IsSet(pos))
			{
				nativeBitArray.Set(pos, true);
				int3 = new int3(--num2, int2.yz);
			}
			int num3 = int2.x + 1;
			int3 = new int3(num3, int2.yz);
			while (this.Sampler.InBounds(int3) && this.Sampler[pos = this.Sampler.ToIndex(int3)] && !nativeBitArray.IsSet(pos))
			{
				nativeBitArray.Set(pos, true);
				int3 = new int3(++num3, int2.yz);
			}
			int num4 = int2.z - 1;
			int3 = new int3(int2.xy, num4);
			while (this.Sampler.InBounds(int3) && this.Sampler[pos = this.Sampler.ToIndex(int3)] && !nativeBitArray.IsSet(pos))
			{
				nativeBitArray.Set(pos, true);
				int3 = new int3(int2.xy, --num4);
			}
			int num5 = int2.z + 1;
			int3 = new int3(int2.xy, num5);
			while (this.Sampler.InBounds(int3) && this.Sampler[pos = this.Sampler.ToIndex(int3)] && !nativeBitArray.IsSet(pos))
			{
				nativeBitArray.Set(pos, true);
				int3 = new int3(int2.xy, ++num5);
			}
			for (int k = num2; k < num3; k++)
			{
				for (int l = num4; l < num5; l++)
				{
					for (int m = -1; m <= 1; m += 2)
					{
						int3 = new int3(k, int2.y + m, l);
						if (this.Sampler.InBounds(int3) && this.Sampler[pos = this.Sampler.ToIndex(int3)] && !nativeBitArray.IsSet(pos))
						{
							nativeStack.Push(int3);
							nativeBitArray.Set(pos, true);
						}
					}
				}
			}
		}
		this.Sampler.CopyFromNativeBitArray(ref nativeBitArray);
	}

	// Token: 0x04003A8A RID: 14986
	public Facepunch.MarchingCubes.Point3DGrid Sampler;

	// Token: 0x04003A8B RID: 14987
	public static readonly ProfilerMarker k_Init = new ProfilerMarker("Init");

	// Token: 0x04003A8C RID: 14988
	public static readonly ProfilerMarker k_Flood = new ProfilerMarker("Flood");

	// Token: 0x04003A8D RID: 14989
	public static readonly ProfilerMarker k_Copy = new ProfilerMarker("CopyBack");

	// Token: 0x0200091C RID: 2332
	private struct NativeStack : IDisposable
	{
		// Token: 0x06004D47 RID: 19783 RVA: 0x001C1474 File Offset: 0x001BF674
		public NativeStack(Allocator allocator)
		{
			this.arr = new NativeList<int3>(allocator);
		}

		// Token: 0x06004D48 RID: 19784 RVA: 0x001C1488 File Offset: 0x001BF688
		public void Dispose()
		{
			this.arr.Dispose();
		}

		// Token: 0x06004D49 RID: 19785 RVA: 0x001C1498 File Offset: 0x001BF698
		public void Push(int3 v)
		{
			this.arr.Add(v);
		}

		// Token: 0x06004D4A RID: 19786 RVA: 0x001C14A8 File Offset: 0x001BF6A8
		public bool TryPop(out int3 v)
		{
			v = default(int3);
			if (this.arr.Length == 0)
			{
				return false;
			}
			v = this.arr[this.arr.Length - 1];
			this.arr.RemoveAtSwapBack(this.arr.Length - 1);
			return true;
		}

		// Token: 0x04003A8E RID: 14990
		public NativeList<int3> arr;
	}
}
