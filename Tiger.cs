using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001895 RID: 6293
	[global::SoftRequireComponent(typeof(TigerFSM))]
	public class Tiger : BaseNPC2
	{
		// Token: 0x06009169 RID: 37225 RVA: 0x0033B968 File Offset: 0x00339B68
		public override string Categorize()
		{
			return "Tiger";
		}

		// Token: 0x04008B45 RID: 35653
		[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
		public static float Population = 0.5f;
	}
}
