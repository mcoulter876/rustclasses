using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188B RID: 6283
	[Serializable]
	public class State_StayInCover : FSMStateBase
	{
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06009133 RID: 37171 RVA: 0x00339BAC File Offset: 0x00337DAC
		private global::NPCHumanoidAnimController ClientAnim
		{
			get
			{
				global::NPCHumanoidAnimController result;
				if ((result = this._clientAnim) == null)
				{
					result = (this._clientAnim = this.Owner.GetComponentInChildren<global::NPCHumanoidAnimController>());
				}
				return result;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06009134 RID: 37172 RVA: 0x00339BD8 File Offset: 0x00337DD8
		private NavMeshPath PathToLkp
		{
			get
			{
				NavMeshPath result;
				if ((result = this._pathToLkp) == null)
				{
					result = (this._pathToLkp = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x06009135 RID: 37173 RVA: 0x00339C00 File Offset: 0x00337E00
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity entity;
			if (!base.Senses.FindTarget(out entity))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 position = this.Owner.transform.position;
			Vector3 vector;
			if (base.Senses.FindLKP(entity, out vector, true, false, true) && (base.Senses.CanBeSeenAtFrom(position + 1.1f * Vector3.up, vector, "navigation") || base.Senses.CanBeSeenAtFrom(position + 0.1f * Vector3.up, vector, "navigation")))
			{
				return EFSMStateStatus.Failure;
			}
			this.ClientAnim.IsCrouching = true;
			Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
			Vector3 vector2;
			if (base.Senses.FindLKP(entity, out vector2, false, false, true) && Vector3.Distance(vector2, position) < 40f && Mathf.Abs(vector2.y - position.y) < 10f)
			{
				Vector3 position2 = this.Owner.WorldToNavMeshSpace.MultiplyPoint(vector2);
				Vector3 destination;
				if (base.Agent.SamplePosition(position2, out destination, 3.5f) && base.Agent.CalculatePathCustom(destination, this.PathToLkp))
				{
					using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
					{
						this.PathToLkp.GetCornersNonAllocAsList(pooledList);
						if (pooledList.Count >= 2)
						{
							Vector3 a = navMeshToWorldSpace.MultiplyPoint(pooledList[1]);
							base.Agent.overrideDirection = new Vector3?((a - position).normalized);
						}
					}
				}
			}
			if (base.Agent.overrideDirection == null && base.Agent.lastValidPath.Count >= 2)
			{
				List<Vector3> lastValidPath = base.Agent.lastValidPath;
				Vector3 a2 = lastValidPath[lastValidPath.Count - 1];
				List<Vector3> lastValidPath2 = base.Agent.lastValidPath;
				Vector3 normalized = (a2 - lastValidPath2[lastValidPath2.Count - 2]).normalized;
				Vector3 value = navMeshToWorldSpace.MultiplyVector(normalized);
				base.Agent.overrideDirection = new Vector3?(value);
				Vector3 normalized2 = (vector - base.Senses.EyePosition).normalized;
				if (Vector3.Dot(base.Agent.overrideDirection.Value, normalized2) < 0f)
				{
					base.Agent.overrideDirection = new Vector3?(normalized2);
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009136 RID: 37174 RVA: 0x00339E84 File Offset: 0x00338084
		public override void OnStateExit()
		{
			this.ClientAnim.IsCrouching = false;
			base.Agent.overrideDirection = null;
			base.OnStateExit();
		}

		// Token: 0x04008B02 RID: 35586
		private global::NPCHumanoidAnimController _clientAnim;

		// Token: 0x04008B03 RID: 35587
		private NavMeshPath _pathToLkp;
	}
}
