using System;
using System.Text;
using Unity.Collections;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001460 RID: 5216
	public class CullingManager
	{
		// Token: 0x0600769D RID: 30365 RVA: 0x0029BA6C File Offset: 0x00299C6C
		public void Initialize()
		{
			this.AllocateNativeMemory();
		}

		// Token: 0x0600769E RID: 30366 RVA: 0x0029BA74 File Offset: 0x00299C74
		public void OnDestroy()
		{
			this.FreeNativeMemory();
		}

		// Token: 0x0600769F RID: 30367 RVA: 0x0029BA7C File Offset: 0x00299C7C
		private void AllocateNativeMemory()
		{
			int length = 512;
			this.RenderSlicesArray = new NativeArray<RenderSlice>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.RenderSlicesBuffer = new GPUBuffer<RenderSlice>(length, GPUBuffer.Target.Structured);
		}

		// Token: 0x060076A0 RID: 30368 RVA: 0x0029BAAC File Offset: 0x00299CAC
		private void FreeNativeMemory()
		{
			ref this.RenderSlicesArray.SafeDispose<RenderSlice>();
			GPUBuffer<RenderSlice> renderSlicesBuffer = this.RenderSlicesBuffer;
			if (renderSlicesBuffer != null)
			{
				renderSlicesBuffer.Dispose();
			}
			this.RenderSlicesBuffer = null;
		}

		// Token: 0x060076A1 RID: 30369 RVA: 0x0029BAD4 File Offset: 0x00299CD4
		public void EnsureCapacity(int rendererCount)
		{
			if (this.RenderSlicesArray.Length < rendererCount + 1)
			{
				int newCapacity = Mathf.ClosestPowerOfTwo(rendererCount) * 2;
				ref this.RenderSlicesArray.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
				this.RenderSlicesBuffer.Expand(newCapacity, false);
				this.RenderSlicesBuffer.SetData(this.RenderSlicesArray);
			}
		}

		// Token: 0x060076A2 RID: 30370 RVA: 0x0029BB28 File Offset: 0x00299D28
		public void PrintMemoryUsage(StringBuilder builder)
		{
			builder.AppendLine("### CullingManager ###");
			builder.MemoryUsage("PostCullInstanceCounts", this.RenderSlicesArray, -1);
		}

		// Token: 0x060076A3 RID: 30371 RVA: 0x0029BB4C File Offset: 0x00299D4C
		public void UpdateComputeBuffers()
		{
			this.RenderSlicesBuffer.SetData(this.RenderSlicesArray);
		}

		// Token: 0x04007020 RID: 28704
		public NativeArray<RenderSlice> RenderSlicesArray;

		// Token: 0x04007021 RID: 28705
		public GPUBuffer<RenderSlice> RenderSlicesBuffer;
	}
}
