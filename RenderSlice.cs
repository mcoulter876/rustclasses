using System;
using System.Runtime.InteropServices;

namespace Instancing
{
	// Token: 0x0200145F RID: 5215
	[StructLayout(LayoutKind.Explicit)]
	public struct RenderSlice
	{
		// Token: 0x0400701E RID: 28702
		[FieldOffset(0)]
		public uint StartIndex;

		// Token: 0x0400701F RID: 28703
		[FieldOffset(4)]
		public uint Length;
	}
}
