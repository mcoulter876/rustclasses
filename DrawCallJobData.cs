using System;
using System.Runtime.InteropServices;

namespace Instancing
{
	// Token: 0x02001461 RID: 5217
	[StructLayout(LayoutKind.Explicit)]
	public struct DrawCallJobData
	{
		// Token: 0x04007022 RID: 28706
		[FieldOffset(0)]
		public int DrawCallIndex;

		// Token: 0x04007023 RID: 28707
		[FieldOffset(4)]
		public int RendererIndex;

		// Token: 0x04007024 RID: 28708
		[FieldOffset(8)]
		public uint IndexCount;

		// Token: 0x04007025 RID: 28709
		[FieldOffset(12)]
		public uint IndexStart;

		// Token: 0x04007026 RID: 28710
		[FieldOffset(16)]
		public uint VertexStart;

		// Token: 0x04007027 RID: 28711
		[FieldOffset(20)]
		public uint MultidrawIndexStart;

		// Token: 0x04007028 RID: 28712
		[FieldOffset(24)]
		public uint MultidrawVertexStart;

		// Token: 0x04007029 RID: 28713
		[FieldOffset(28)]
		public int Padding1;
	}
}
