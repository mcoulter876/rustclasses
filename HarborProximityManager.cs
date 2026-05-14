using System;
using UnityEngine;

// Token: 0x02000CDE RID: 3294
public class HarborProximityManager : MonoBehaviour, IServerComponent
{
	// Token: 0x06005E0A RID: 24074 RVA: 0x002146E8 File Offset: 0x002128E8
	public void StartMovement()
	{
		this.localNormalisedState = 0f;
		this.Apply(0f);
	}

	// Token: 0x06005E0B RID: 24075 RVA: 0x00214700 File Offset: 0x00212900
	public void UpdateNormalisedState(float f)
	{
		this.localNormalisedState = Mathf.Max(this.localNormalisedState, f);
		this.localNormalisedState = f;
		this.Apply(this.localNormalisedState);
	}

	// Token: 0x06005E0C RID: 24076 RVA: 0x00214728 File Offset: 0x00212928
	public void EndMovement()
	{
		this.Apply(0f);
		global::HarborProximityManager.MoveToMake[] moves = this.Moves;
		for (int i = 0; i < moves.Length; i++)
		{
			moves[i].OnDockingEnded();
		}
	}

	// Token: 0x06005E0D RID: 24077 RVA: 0x00214760 File Offset: 0x00212960
	private void Apply(float f)
	{
		global::HarborProximityManager.MoveToMake[] moves = this.Moves;
		for (int i = 0; i < moves.Length; i++)
		{
			moves[i].Apply(f);
		}
	}

	// Token: 0x04004CC6 RID: 19654
	public global::HarborProximityManager.MoveToMake[] Moves;

	// Token: 0x04004CC7 RID: 19655
	public bool DebugCargo;

	// Token: 0x04004CC8 RID: 19656
	[Range(0f, 1f)]
	public float DebugVisPoint;

	// Token: 0x04004CC9 RID: 19657
	private float localNormalisedState;

	// Token: 0x02000CDF RID: 3295
	[Serializable]
	public class MoveToMake
	{
		// Token: 0x06005E0F RID: 24079 RVA: 0x00214794 File Offset: 0x00212994
		public void Apply(float normalisedTime)
		{
			if (this.cachedEntity == null)
			{
				this.cachedEntity = global::HarborProximityEntity.GetEntity(this.EntityReferencePoint.position);
			}
			if (this.cachedEntity == null)
			{
				return;
			}
			Quaternion quaternion;
			Vector3 vector;
			this.EvaluatePositionRotation(normalisedTime, out quaternion, out vector);
			if (this.cachedEntity.transform.position != vector || this.cachedEntity.transform.rotation != quaternion)
			{
				if (!this.isMoving)
				{
					this.isMoving = true;
					global::HarborProximityEntity harborProximityEntity = this.cachedEntity as global::HarborProximityEntity;
					if (harborProximityEntity != null)
					{
						harborProximityEntity.NotifyStart();
					}
				}
				this.cachedEntity.transform.SetPositionAndRotation(vector, quaternion);
				return;
			}
			if (this.isMoving)
			{
				this.isMoving = false;
				global::HarborProximityEntity harborProximityEntity2 = this.cachedEntity as global::HarborProximityEntity;
				if (harborProximityEntity2 != null)
				{
					harborProximityEntity2.NotifyEnd();
				}
			}
		}

		// Token: 0x06005E10 RID: 24080 RVA: 0x0021486C File Offset: 0x00212A6C
		public void OnDockingEnded()
		{
			if (this.isMoving)
			{
				this.isMoving = false;
				global::HarborProximityEntity harborProximityEntity = this.cachedEntity as global::HarborProximityEntity;
				if (harborProximityEntity != null)
				{
					harborProximityEntity.NotifyEnd();
				}
			}
		}

		// Token: 0x06005E11 RID: 24081 RVA: 0x002148A0 File Offset: 0x00212AA0
		public void EvaluatePositionRotation(float normalisedTime, out Quaternion rotToApply, out Vector3 posToApply)
		{
			float num = this.Animation.Evaluate(normalisedTime);
			if (this.UseToggleMode)
			{
				if (Application.isPlaying)
				{
					this.toggleState = Mathf.MoveTowards(this.toggleState, num, Time.deltaTime * this.ToggleSpeed);
				}
				else
				{
					this.toggleState = num;
				}
				num = this.toggleState;
			}
			rotToApply = Quaternion.Lerp(this.MinimumPoint.rotation, this.MaximumPoint.rotation, num);
			posToApply = Vector3.Lerp(this.MinimumPoint.position, this.MaximumPoint.position, num);
		}

		// Token: 0x04004CCA RID: 19658
		public Transform EntityReferencePoint;

		// Token: 0x04004CCB RID: 19659
		public Transform MinimumPoint;

		// Token: 0x04004CCC RID: 19660
		public Transform MaximumPoint;

		// Token: 0x04004CCD RID: 19661
		public AnimationCurve Animation = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		// Token: 0x04004CCE RID: 19662
		public bool UseToggleMode;

		// Token: 0x04004CCF RID: 19663
		public float ToggleSpeed = 1f;

		// Token: 0x04004CD0 RID: 19664
		private float toggleState;

		// Token: 0x04004CD1 RID: 19665
		private global::BaseEntity cachedEntity;

		// Token: 0x04004CD2 RID: 19666
		private bool isMoving;
	}
}
