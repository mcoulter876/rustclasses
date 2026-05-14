using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace ServerOcclusionJobs
{
	// Token: 0x020014A2 RID: 5282
	public struct GridDefinition
	{
		// Token: 0x06007751 RID: 30545 RVA: 0x0029FEA8 File Offset: 0x0029E0A8
		public bool IsValidGrid(int3 p)
		{
			return p.x >= 0 && p.y >= 0 && p.z >= 0 && p.x < this.ChunkCount.x && p.y < this.ChunkCount.y && p.z < this.ChunkCount.z;
		}

		// Token: 0x06007752 RID: 30546 RVA: 0x0029FF10 File Offset: 0x0029E110
		public bool IsValidSubGrid(int3 p)
		{
			return p.x >= 0 && p.y >= 0 && p.z >= 0 && p.x < this.SubChunkCount.x && p.y < this.SubChunkCount.y && p.z < this.SubChunkCount.z;
		}

		// Token: 0x06007753 RID: 30547 RVA: 0x0029FF78 File Offset: 0x0029E178
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetGridIndex(int x, int y, int z)
		{
			return z * this.ChunkCount.x * this.ChunkCount.y + y * this.ChunkCount.z + x;
		}

		// Token: 0x06007754 RID: 30548 RVA: 0x0029FFA4 File Offset: 0x0029E1A4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsBlocked(int3 p)
		{
			return this.IsBlocked(p.x, p.y, p.z);
		}

		// Token: 0x06007755 RID: 30549 RVA: 0x0029FFC0 File Offset: 0x0029E1C0
		private bool IsBlocked(int x, int y, int z)
		{
			int num;
			int x2 = Math.DivRem(x, 8, out num);
			int num2;
			int y2 = Math.DivRem(y, 8, out num2);
			int num3;
			int z2 = Math.DivRem(z, 8, out num3);
			int gridIndex = this.GetGridIndex(x2, y2, z2);
			NativeBitArray nativeBitArray = this.IsValidGrid(math.int3(x2, y2, z2)) ? this.OcclusionSubGridBlocked[gridIndex] : default(NativeBitArray);
			int pos = num3 * 8 * 8 + num2 * 8 + num;
			return nativeBitArray.IsCreated && nativeBitArray.IsSet(pos);
		}

		// Token: 0x04007192 RID: 29074
		[NativeDisableContainerSafetyRestriction]
		public NativeArray<NativeBitArray>.ReadOnly OcclusionSubGridBlocked;

		// Token: 0x04007193 RID: 29075
		public int3 ChunkCount;

		// Token: 0x04007194 RID: 29076
		public int3 SubChunkCount;
	}
}
