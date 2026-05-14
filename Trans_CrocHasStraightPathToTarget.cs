using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185F RID: 6239
	[Serializable]
	internal class Trans_CrocHasStraightPathToTarget : FSMTransitionBase
	{
		// Token: 0x06009057 RID: 36951 RVA: 0x00334110 File Offset: 0x00332310
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_CrocHasStraightPathToTarget", 0))
			{
				global::BaseEntity baseEntity;
				if (!base.Senses.FindTarget(out baseEntity))
				{
					result = false;
				}
				else
				{
					Vector3 targetPosition = baseEntity.transform.position;
					SenseComponent.VisibilityStatus visibilityStatus;
					if (baseEntity.IsNonNpcPlayer() && base.Agent.canSwim && base.Senses.GetVisibilityStatus(baseEntity, out visibilityStatus) && visibilityStatus.isInWaterCached)
					{
						targetPosition = baseEntity.transform.position.WithY(visibilityStatus.lastWaterInfo.Value.terrainHeight);
					}
					NavMeshHit navMeshHit;
					result = !base.Agent.Raycast(targetPosition, out navMeshHit);
				}
			}
			return result;
		}
	}
}
