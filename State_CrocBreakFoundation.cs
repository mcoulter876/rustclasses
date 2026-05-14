using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185B RID: 6235
	[Serializable]
	public class State_CrocBreakFoundation : State_AttackWithTracking
	{
		// Token: 0x0600904A RID: 36938 RVA: 0x00333B88 File Offset: 0x00331D88
		private static bool FindBuildingBlockNearby(LimitedTurnNavAgent agent, Vector3 position, out global::BuildingBlock buildingBlock)
		{
			RaycastHit hit;
			if (agent.SampleGroundPositionWithPhysics(position, out hit, 2f, global::BasePlayer.GetRadius(), 2097152))
			{
				global::BuildingBlock buildingBlock2 = hit.GetEntity() as global::BuildingBlock;
				if (buildingBlock2 != null)
				{
					buildingBlock = buildingBlock2;
					return true;
				}
			}
			bool result;
			using (PooledList<global::BuildingBlock> pooledList = Pool.Get<PooledList<global::BuildingBlock>>())
			{
				global::Vis.Entities<global::BuildingBlock>(position, 4f, pooledList, 2097152, QueryTriggerInteraction.Collide);
				if (pooledList.Count > 0)
				{
					buildingBlock = pooledList[0];
					result = true;
				}
				else
				{
					buildingBlock = null;
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600904B RID: 36939 RVA: 0x00333C14 File Offset: 0x00331E14
		public static global::BuildingBlock FindNearestTwigFoundationOnTargetBuilding(LimitedTurnNavAgent agent, global::BasePlayer targetPlayer, float? maxDistance = null)
		{
			global::BuildingBlock buildingBlock;
			if (!State_CrocBreakFoundation.FindBuildingBlockNearby(agent, targetPlayer.transform.position, out buildingBlock))
			{
				return null;
			}
			global::BuildingManager.Building building = global::BuildingManager.server.GetBuilding(buildingBlock.buildingID);
			global::BuildingBlock result = null;
			float num = float.MaxValue;
			foreach (global::BuildingBlock buildingBlock2 in building.buildingBlocks)
			{
				if (buildingBlock2.grade == global::BuildingGrade.Enum.Twigs && buildingBlock2.parentEntity.Get(true) == null && (buildingBlock2.ShortPrefabName == "foundation" || buildingBlock2.ShortPrefabName == "foundation.triangle"))
				{
					float num2 = buildingBlock2.Distance(agent.transform.position);
					if ((maxDistance == null || num2 <= maxDistance.Value) && num2 < num)
					{
						result = buildingBlock2;
						num = num2;
					}
				}
			}
			return result;
		}

		// Token: 0x0600904C RID: 36940 RVA: 0x00333D10 File Offset: 0x00331F10
		protected override void DoDamage()
		{
			global::BaseEntity entity;
			if (!base.Senses.FindTarget(out entity))
			{
				return;
			}
			global::BasePlayer targetPlayer;
			if (!entity.ToNonNpcPlayer(out targetPlayer))
			{
				return;
			}
			global::BuildingBlock buildingBlock = State_CrocBreakFoundation.FindNearestTwigFoundationOnTargetBuilding(base.Agent, targetPlayer, null);
			if (buildingBlock == null)
			{
				base.DoDamage();
				return;
			}
			buildingBlock.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}

		// Token: 0x04008A60 RID: 35424
		public const float attackRange = 3f;
	}
}
