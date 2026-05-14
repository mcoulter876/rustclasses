using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DF RID: 6367
	[Serializable]
	internal class Trans_IsTargetOnNavmesh_Slow : FSMSlowTransitionBase
	{
		// Token: 0x0600928E RID: 37518 RVA: 0x00341FC8 File Offset: 0x003401C8
		protected override bool EvaluateAtInterval()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetOnNavmesh_Slow", 0))
			{
				Vector3 position;
				if (!base.Senses.FindTargetPosition(out position))
				{
					result = false;
				}
				else
				{
					Vector3 vector;
					result = base.Agent.SamplePosition(position, out vector, 2f);
				}
			}
			return result;
		}
	}
}
