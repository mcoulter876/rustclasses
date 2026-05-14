using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001894 RID: 6292
	[global::SoftRequireComponent(typeof(TigerFSM))]
	public class Panther : BaseNPC2
	{
		// Token: 0x06009166 RID: 37222 RVA: 0x0033B94C File Offset: 0x00339B4C
		public override string Categorize()
		{
			return "Panther";
		}

		// Token: 0x04008B44 RID: 35652
		[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
		public static float Population = 0.5f;
	}
}
