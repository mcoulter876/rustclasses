using System;

namespace Rust
{
	// Token: 0x020017E1 RID: 6113
	public static class DamageTypeEx
	{
		// Token: 0x06008E56 RID: 36438 RVA: 0x00329D78 File Offset: 0x00327F78
		public static bool IsMeleeType(this DamageType damageType)
		{
			return damageType == DamageType.Blunt || damageType == DamageType.Slash || damageType == DamageType.Stab;
		}

		// Token: 0x06008E57 RID: 36439 RVA: 0x00329D8C File Offset: 0x00327F8C
		public static bool IsBleedCausing(this DamageType damageType)
		{
			return damageType == DamageType.Bite || damageType == DamageType.Slash || damageType == DamageType.Stab || damageType == DamageType.Bullet || damageType == DamageType.Arrow;
		}

		// Token: 0x06008E58 RID: 36440 RVA: 0x00329DAC File Offset: 0x00327FAC
		public static bool IsConsideredAnAttack(this DamageType damageType)
		{
			return damageType != DamageType.Decay && damageType != DamageType.Collision;
		}

		// Token: 0x06008E59 RID: 36441 RVA: 0x00329DC0 File Offset: 0x00327FC0
		public static bool InterruptsRestraintMinigame(this DamageType damageType)
		{
			return damageType == DamageType.Fall || damageType == DamageType.Blunt || damageType == DamageType.Slash || damageType == DamageType.Stab || damageType == DamageType.Bullet || damageType == DamageType.Explosion || damageType == DamageType.Arrow;
		}
	}
}
