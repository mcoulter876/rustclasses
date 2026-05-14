using System;
using UnityEngine;

namespace VacuumBreather
{
	// Token: 0x020013AE RID: 5038
	public static class QuaternionExtensions
	{
		// Token: 0x060073BF RID: 29631 RVA: 0x0028DC40 File Offset: 0x0028BE40
		public static Quaternion Multiply(this Quaternion quaternion, float scalar)
		{
			return new Quaternion((float)((double)quaternion.x * (double)scalar), (float)((double)quaternion.y * (double)scalar), (float)((double)quaternion.z * (double)scalar), (float)((double)quaternion.w * (double)scalar));
		}

		// Token: 0x060073C0 RID: 29632 RVA: 0x0028DC74 File Offset: 0x0028BE74
		public static Quaternion RequiredRotation(Quaternion from, Quaternion to)
		{
			Quaternion quaternion = to * Quaternion.Inverse(from);
			if (quaternion.w < 0f)
			{
				quaternion.x *= -1f;
				quaternion.y *= -1f;
				quaternion.z *= -1f;
				quaternion.w *= -1f;
			}
			return quaternion;
		}

		// Token: 0x060073C1 RID: 29633 RVA: 0x0028DCDC File Offset: 0x0028BEDC
		public static Quaternion Subtract(this Quaternion lhs, Quaternion rhs)
		{
			return new Quaternion((float)((double)lhs.x - (double)rhs.x), (float)((double)lhs.y - (double)rhs.y), (float)((double)lhs.z - (double)rhs.z), (float)((double)lhs.w - (double)rhs.w));
		}
	}
}
