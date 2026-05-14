using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DE RID: 6366
	[Serializable]
	public class Trans_CanReachTarget_Slow : FSMSlowTransitionBase
	{
		// Token: 0x0600928C RID: 37516 RVA: 0x00341F68 File Offset: 0x00340168
		protected override bool EvaluateAtInterval()
		{
			bool result;
			using (TimeWarning.New("Trans_CanReachTarget_Slow", 0))
			{
				Vector3 location;
				if (!base.Senses.FindTargetPosition(out location))
				{
					result = false;
				}
				else
				{
					result = base.Agent.CanReach(location, false);
				}
			}
			return result;
		}
	}
}
