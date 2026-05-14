using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185A RID: 6234
	[Serializable]
	public class State_MoveToBreakFoundation : State_CrocCharge
	{
		// Token: 0x06009046 RID: 36934 RVA: 0x00333A04 File Offset: 0x00331C04
		private bool FindReachableLocation(out Vector3 location)
		{
			location = default(Vector3);
			global::BaseEntity baseEntity;
			global::BasePlayer targetPlayer;
			if (!base.Senses.FindTarget(out baseEntity) || !baseEntity.ToNonNpcPlayer(out targetPlayer))
			{
				return false;
			}
			Vector3 position = baseEntity.transform.position;
			if (Vector3.Distance(this.Owner.transform.position, position) > 50f)
			{
				return false;
			}
			global::BuildingBlock buildingBlock;
			Vector3 vector;
			if (State_CrocBreakFoundation.FindNearestTwigFoundationOnTargetBuilding(base.Agent, targetPlayer, null).Is(out buildingBlock) && base.Agent.SamplePosition(buildingBlock.ClosestPoint(this.Owner.transform.position), out vector, 10f))
			{
				location = vector;
				return true;
			}
			Vector3 vector2;
			if (base.Agent.SamplePosition(position, out vector2, 3f))
			{
				location = vector2;
				return true;
			}
			return false;
		}

		// Token: 0x06009047 RID: 36935 RVA: 0x00333AD4 File Offset: 0x00331CD4
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			global::BasePlayer basePlayer;
			if (!base.Senses.FindTarget(out baseEntity) || !baseEntity.ToNonNpcPlayer(out basePlayer))
			{
				return EFSMStateStatus.Failure;
			}
			if (!this.FindReachableLocation(out this.attackLocation))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 vector = this.attackLocation + this.Owner.bounds.extents.y * Vector3.up;
			Vector3 direction = baseEntity.CenterPoint() - vector;
			RaycastHit raycastHit;
			if (global::GamePhysics.Trace(new Ray(vector, direction), 0f, out raycastHit, direction.magnitude, 1503731969, QueryTriggerInteraction.UseGlobal, null))
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009048 RID: 36936 RVA: 0x00333B70 File Offset: 0x00331D70
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			destination = this.attackLocation;
			return true;
		}

		// Token: 0x04008A5E RID: 35422
		private const float maxHorizontalDist = 10f;

		// Token: 0x04008A5F RID: 35423
		private Vector3 attackLocation;
	}
}
