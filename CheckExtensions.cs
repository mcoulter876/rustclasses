using System;

namespace Rust.Safety
{
	// Token: 0x020017FD RID: 6141
	public static class CheckExtensions
	{
		// Token: 0x06008EB1 RID: 36529 RVA: 0x0032B148 File Offset: 0x00329348
		public static bool IsValidAttackTarget(this global::BasePlayer ply)
		{
			return Check.IsValidAttackTarget(ply);
		}

		// Token: 0x06008EB2 RID: 36530 RVA: 0x0032B150 File Offset: 0x00329350
		public static bool IsInsideDeepSea(this global::BaseNetworkable entity)
		{
			return global::DeepSeaManager.IsInsideDeepSea(entity.transform.position);
		}
	}
}
