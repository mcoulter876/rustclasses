using System;

namespace ConVar
{
	// Token: 0x02001733 RID: 5939
	[ConsoleSystem.Factory("batching")]
	public class Batching : ConsoleSystem
	{
		// Token: 0x04008482 RID: 33922
		[ClientVar(ClientAdmin = true)]
		public static bool enabled = true;

		// Token: 0x04008483 RID: 33923
		[ClientVar(ClientAdmin = true)]
		public static bool renderer_threading = true;

		// Token: 0x04008484 RID: 33924
		[ClientVar(ClientAdmin = true)]
		public static int renderer_capacity = 30000;

		// Token: 0x04008485 RID: 33925
		[ClientVar(ClientAdmin = true)]
		public static int renderer_vertices = 1000;

		// Token: 0x04008486 RID: 33926
		[ClientVar(ClientAdmin = true)]
		public static int renderer_submeshes = 1;

		// Token: 0x04008487 RID: 33927
		[ClientVar]
		public static bool batch_industrial_pipes = false;

		// Token: 0x04008488 RID: 33928
		[ServerVar]
		[ClientVar]
		public static int verbose = 0;
	}
}
