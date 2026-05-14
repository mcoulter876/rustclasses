using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001850 RID: 6224
	public class Crocodile : BaseNPC2
	{
		// Token: 0x0600901C RID: 36892 RVA: 0x003323E4 File Offset: 0x003305E4
		public override string Categorize()
		{
			return "Crocodile";
		}

		// Token: 0x04008A31 RID: 35377
		[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
		public static float Population = 1f;
	}
}
