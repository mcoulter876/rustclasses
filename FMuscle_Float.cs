using System;

namespace FIMSpace.FTools
{
	// Token: 0x0200167A RID: 5754
	public class FMuscle_Float : FMuscle_Motor
	{
		// Token: 0x060081CA RID: 33226 RVA: 0x002DD214 File Offset: 0x002DB414
		protected override float GetDiff(float current, float desired)
		{
			return desired - current;
		}
	}
}
