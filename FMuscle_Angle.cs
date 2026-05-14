using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x0200167B RID: 5755
	public class FMuscle_Angle : FMuscle_Motor
	{
		// Token: 0x060081CC RID: 33228 RVA: 0x002DD224 File Offset: 0x002DB424
		protected override float GetDiff(float current, float desired)
		{
			return Mathf.DeltaAngle(current, desired);
		}
	}
}
