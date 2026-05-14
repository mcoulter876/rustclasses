using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B9 RID: 6329
	[Serializable]
	public class State_Circle : FSMStateBase, IParametrized<global::BaseEntity>
	{
		// Token: 0x060091D6 RID: 37334 RVA: 0x0033F030 File Offset: 0x0033D230
		public void SetParameter(global::BaseEntity target)
		{
			base.Senses.TrySetTarget(target, true);
		}

		// Token: 0x060091D7 RID: 37335 RVA: 0x0033F040 File Offset: 0x0033D240
		public override EFSMStateStatus OnStateEnter()
		{
			base.Agent.SetSpeed(this.speed);
			this.radiusOffset = UnityEngine.Random.Range(-1f, 1f);
			this.clockWise = (UnityEngine.Random.value > 0.5f);
			base.Agent.shouldStopAtDestination = false;
			return base.OnStateEnter();
		}

		// Token: 0x060091D8 RID: 37336 RVA: 0x0033F098 File Offset: 0x0033D298
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x060091D9 RID: 37337 RVA: 0x0033F0AC File Offset: 0x0033D2AC
		protected virtual bool GetCircleOrigin(out Vector3 origin)
		{
			return base.Senses.FindTargetPosition(out origin);
		}

		// Token: 0x060091DA RID: 37338 RVA: 0x0033F0BC File Offset: 0x0033D2BC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			Vector3 vector;
			if (!this.GetCircleOrigin(out vector))
			{
				return EFSMStateStatus.Failure;
			}
			float num = this.radius + this.radiusOffset;
			float f = (Quaternion.LookRotation(this.Owner.transform.position - vector).eulerAngles.y + 5f * (float)(this.clockWise ? 1 : -1)) * 0.017453292f;
			Vector3 vector2 = vector + new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * num;
			vector2.y = Mathf.Lerp(vector.y, this.Owner.transform.position.y, Mathf.InverseLerp(0f, Vector3.Distance(vector, this.Owner.transform.position), num));
			NavMeshHit navMeshHit;
			if (NavMesh.Raycast(this.Owner.transform.position, vector2, out navMeshHit, -1))
			{
				return EFSMStateStatus.Failure;
			}
			if (!base.Agent.SetDestination(vector2, false))
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x04008BC8 RID: 35784
		[SerializeField]
		public float radius = 16f;

		// Token: 0x04008BC9 RID: 35785
		[SerializeField]
		public LimitedTurnNavAgent.Speeds speed = LimitedTurnNavAgent.Speeds.Sprint;

		// Token: 0x04008BCA RID: 35786
		private bool clockWise = true;

		// Token: 0x04008BCB RID: 35787
		private float radiusOffset;
	}
}
