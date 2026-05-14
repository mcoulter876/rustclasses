using System;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x020017FF RID: 6143
	public ref struct DebugStats
	{
		// Token: 0x06008EB4 RID: 36532 RVA: 0x0032B16C File Offset: 0x0032936C
		public bool IsSet(int bit)
		{
			return (((bit < 64) ? this.cull_result_bits_0 : this.cull_result_bits_1) & 1L << bit) != 0L;
		}

		// Token: 0x0400883E RID: 34878
		public int calls_submitted;

		// Token: 0x0400883F RID: 34879
		public int commands_submitted;

		// Token: 0x04008840 RID: 34880
		public uint instances_submitted;

		// Token: 0x04008841 RID: 34881
		public int num_transparent_calls;

		// Token: 0x04008842 RID: 34882
		public int num_graphics_calls_multi_draw;

		// Token: 0x04008843 RID: 34883
		public int num_graphics_calls_mesh_draw;

		// Token: 0x04008844 RID: 34884
		public long cull_result_bits_0;

		// Token: 0x04008845 RID: 34885
		public long cull_result_bits_1;

		// Token: 0x04008846 RID: 34886
		public const int cull_result_bits = 128;
	}
}
