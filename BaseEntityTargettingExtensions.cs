using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001909 RID: 6409
	public static class BaseEntityTargettingExtensions
	{
		// Token: 0x060093AE RID: 37806 RVA: 0x00348C38 File Offset: 0x00346E38
		public static bool InSameNpcTeam(this global::BaseEntity entity, global::BaseEntity other)
		{
			return !(entity == null) && !(other == null) && entity.GetType() == other.GetType();
		}

		// Token: 0x060093AF RID: 37807 RVA: 0x00348C60 File Offset: 0x00346E60
		public static bool IsNonNpcPlayer(this global::BaseEntity entity)
		{
			global::BasePlayer basePlayer = entity.ToPlayer();
			return basePlayer != null && !basePlayer.IsNpc;
		}

		// Token: 0x060093B0 RID: 37808 RVA: 0x00348C88 File Offset: 0x00346E88
		public static bool IsNpcPlayer(this global::BaseEntity entity)
		{
			global::BasePlayer basePlayer = entity.ToPlayer();
			return basePlayer != null && basePlayer.IsNpc;
		}

		// Token: 0x060093B1 RID: 37809 RVA: 0x00348CB0 File Offset: 0x00346EB0
		public static bool ToNonNpcPlayer(this global::BaseEntity entity, out global::BasePlayer player)
		{
			global::BasePlayer basePlayer = entity.ToPlayer();
			if (basePlayer == null || basePlayer.IsNpc)
			{
				player = null;
				return false;
			}
			player = basePlayer;
			return true;
		}
	}
}
