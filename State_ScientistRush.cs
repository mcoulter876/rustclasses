using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001886 RID: 6278
	[Serializable]
	public class State_ScientistRush : State_MoveToTarget, IParametrized<ValueTuple<global::BaseEntity, Vector3>>
	{
		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06009110 RID: 37136 RVA: 0x00338564 File Offset: 0x00336764
		private NpcZoneComponent NpcZoneComponent
		{
			get
			{
				NpcZoneComponent result;
				if ((result = this._npcZoneComponent) == null)
				{
					result = (this._npcZoneComponent = this.Owner.GetComponent<NpcZoneComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06009111 RID: 37137 RVA: 0x00338590 File Offset: 0x00336790
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009112 RID: 37138 RVA: 0x003385BC File Offset: 0x003367BC
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			destination = default(Vector3);
			Vector3 point;
			if (!base.Senses.FindTargetLKP(out point, false, true, true))
			{
				return false;
			}
			Vector3 position = this.Owner.WorldToNavMeshSpace.MultiplyPoint(point);
			Vector3 vector;
			if (!base.Agent.SamplePosition(position, out vector, 3.5f) && !base.Agent.SamplePosition(position, out vector, 20f))
			{
				return false;
			}
			destination = vector;
			return true;
		}

		// Token: 0x06009113 RID: 37139 RVA: 0x00338630 File Offset: 0x00336830
		void IParametrized<ValueTuple<global::BaseEntity, Vector3>>.SetParameter(ValueTuple<global::BaseEntity, Vector3> parameter)
		{
			this.assistRequest = new ValueTuple<global::BaseEntity, Vector3>?(parameter);
		}

		// Token: 0x06009114 RID: 37140 RVA: 0x00338640 File Offset: 0x00336840
		public override EFSMStateStatus OnStateEnter()
		{
			this.Shooting.OnlyShootIfTargetIsVisible = !this.useSuppressiveFire;
			if (this.assistRequest != null)
			{
				global::BaseEntity item = this.assistRequest.Value.Item1;
				Vector3 item2 = this.assistRequest.Value.Item2;
				base.Senses.SimulateSighting(item, item2);
				base.Senses.TrySetTarget(item, true);
			}
			else
			{
				NpcPushHelper.CoordinatePush(this.Owner, 50f);
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009115 RID: 37141 RVA: 0x003386C4 File Offset: 0x003368C4
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			Vector3 vector;
			if (this.useSuppressiveFire && base.Senses.FindTargetLKP(out vector, true, true, true))
			{
				if (!base.Senses.IsLineOccluded(base.Senses.EyePosition, vector, 1218519041, "sight"))
				{
					base.Agent.overrideDirection = new Vector3?((vector - base.Senses.EyePosition).normalized);
					this.Shooting.OnlyShootIfTargetIsVisible = true;
				}
				else
				{
					base.Agent.overrideDirection = null;
					this.Shooting.OnlyShootIfTargetIsVisible = false;
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009116 RID: 37142 RVA: 0x00338770 File Offset: 0x00336970
		public override void OnStateExit()
		{
			if (!this.NpcZoneComponent.IsPointInsideZone(this.Owner.transform.position))
			{
				this.NpcZoneComponent.AbandonZone();
			}
			this.Shooting.OnlyShootIfTargetIsVisible = true;
			base.Agent.overrideDirection = null;
			this.assistRequest = null;
			base.OnStateExit();
		}

		// Token: 0x04008AE5 RID: 35557
		public bool useSuppressiveFire;

		// Token: 0x04008AE6 RID: 35558
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008AE7 RID: 35559
		private NpcShootingComponent _shooting;

		// Token: 0x04008AE8 RID: 35560
		private ValueTuple<global::BaseEntity, Vector3>? assistRequest;
	}
}
