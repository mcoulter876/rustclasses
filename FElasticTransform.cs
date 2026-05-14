using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001678 RID: 5752
	public class FElasticTransform
	{
		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x060081AB RID: 33195 RVA: 0x002DCCA4 File Offset: 0x002DAEA4
		// (set) Token: 0x060081AC RID: 33196 RVA: 0x002DCCAC File Offset: 0x002DAEAC
		public FMuscle_Vector3 PositionMuscle { get; private set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x060081AD RID: 33197 RVA: 0x002DCCB8 File Offset: 0x002DAEB8
		// (set) Token: 0x060081AE RID: 33198 RVA: 0x002DCCC0 File Offset: 0x002DAEC0
		public Vector3 ProceduralPosition { get; private set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x060081AF RID: 33199 RVA: 0x002DCCCC File Offset: 0x002DAECC
		// (set) Token: 0x060081B0 RID: 33200 RVA: 0x002DCCD4 File Offset: 0x002DAED4
		public Vector3 sourceAnimationPosition { get; private set; }

		// Token: 0x060081B1 RID: 33201 RVA: 0x002DCCE0 File Offset: 0x002DAEE0
		public void Initialize(Transform transform)
		{
			if (transform == null)
			{
				return;
			}
			this.transform = transform;
			this.ProceduralPosition = transform.position;
			this.proceduralRotation = transform.rotation;
			this.sourceAnimationPosition = transform.position;
			this.PositionMuscle = new FMuscle_Vector3();
			this.PositionMuscle.Initialize(transform.position);
		}

		// Token: 0x060081B2 RID: 33202 RVA: 0x002DCD40 File Offset: 0x002DAF40
		public void OverrideProceduralPosition(Vector3 newPos)
		{
			this.ProceduralPosition = newPos;
		}

		// Token: 0x060081B3 RID: 33203 RVA: 0x002DCD4C File Offset: 0x002DAF4C
		public void OverrideProceduralPositionHard(Vector3 newPos)
		{
			this.ProceduralPosition = newPos;
			this.PositionMuscle.OverrideProceduralPosition(newPos);
			this.sourceAnimationPosition = newPos;
		}

		// Token: 0x060081B4 RID: 33204 RVA: 0x002DCD68 File Offset: 0x002DAF68
		public void OverrideProceduralRotation(Quaternion newRot)
		{
			this.proceduralRotation = newRot;
		}

		// Token: 0x060081B5 RID: 33205 RVA: 0x002DCD74 File Offset: 0x002DAF74
		public void CaptureSourceAnimation()
		{
			this.sourceAnimationPosition = this.transform.position;
		}

		// Token: 0x060081B6 RID: 33206 RVA: 0x002DCD88 File Offset: 0x002DAF88
		public void SetChild(FElasticTransform child)
		{
			this.elChild = child;
		}

		// Token: 0x060081B7 RID: 33207 RVA: 0x002DCD94 File Offset: 0x002DAF94
		public FElasticTransform GetElasticChild()
		{
			return this.elChild;
		}

		// Token: 0x060081B8 RID: 33208 RVA: 0x002DCD9C File Offset: 0x002DAF9C
		public void SetParent(FElasticTransform parent)
		{
			this.elParent = parent;
		}

		// Token: 0x060081B9 RID: 33209 RVA: 0x002DCDA8 File Offset: 0x002DAFA8
		public void UpdateElasticPosition(float delta)
		{
			this.delta = delta;
			if (this.elParent != null)
			{
				FElasticTransform felasticTransform = (this.elParent.transform == null) ? this.elParent.elParent : this.elParent;
				Quaternion rotation = felasticTransform.transform.rotation;
				Vector3 desired = felasticTransform.ProceduralPosition + rotation * this.transform.localPosition;
				this.PositionMuscle.Update(delta, desired);
				this.ProceduralPosition = this.PositionMuscle.ProceduralPosition;
				return;
			}
			this.ProceduralPosition = this.transform.position;
		}

		// Token: 0x060081BA RID: 33210 RVA: 0x002DCE44 File Offset: 0x002DB044
		public void UpdateElasticPosition(float delta, Vector3 influenceOffset)
		{
			this.delta = delta;
			if (this.elParent != null)
			{
				this.PositionMuscle.MotionInfluence(influenceOffset);
				this.UpdateElasticPosition(delta);
				return;
			}
			this.ProceduralPosition = this.transform.position;
		}

		// Token: 0x060081BB RID: 33211 RVA: 0x002DCE7C File Offset: 0x002DB07C
		public void UpdateElasticRotation(float blending)
		{
			if (this.elChild != null)
			{
				Quaternion targetRotation;
				if (blending < 1f)
				{
					targetRotation = this.GetTargetRotation(this.elChild.BlendVector(this.elChild.ProceduralPosition, blending), this.transform.TransformDirection(this.elChild.transform.localPosition), blending);
				}
				else
				{
					targetRotation = this.GetTargetRotation(this.elChild.ProceduralPosition, this.transform.TransformDirection(this.elChild.transform.localPosition), this.ProceduralPosition);
				}
				if (this.RotationRapidness < 1f)
				{
					this.proceduralRotation = Quaternion.Lerp(this.proceduralRotation, targetRotation, Mathf.Min(1f, this.delta * (10f + this.RotationRapidness * 50f)));
					this.transform.rotation = this.proceduralRotation;
					return;
				}
				this.transform.rotation = targetRotation;
			}
		}

		// Token: 0x060081BC RID: 33212 RVA: 0x002DCF6C File Offset: 0x002DB16C
		public Vector3 BlendVector(Vector3 target, float blend)
		{
			return Vector3.LerpUnclamped(this.sourceAnimationPosition, target, blend);
		}

		// Token: 0x060081BD RID: 33213 RVA: 0x002DCF7C File Offset: 0x002DB17C
		public Quaternion GetTargetRotation(Vector3 lookPos, Vector3 localOffset, float blending)
		{
			return Quaternion.FromToRotation(localOffset, (lookPos - this.BlendVector(this.ProceduralPosition, blending)).normalized) * this.transform.rotation;
		}

		// Token: 0x060081BE RID: 33214 RVA: 0x002DCFBC File Offset: 0x002DB1BC
		public Quaternion GetTargetRotation(Vector3 lookPos, Vector3 localOffset, Vector3 pos)
		{
			return Quaternion.FromToRotation(localOffset, (lookPos - pos).normalized) * this.transform.rotation;
		}

		// Token: 0x04007B7C RID: 31612
		public Transform transform;

		// Token: 0x04007B7D RID: 31613
		private FElasticTransform elChild;

		// Token: 0x04007B7E RID: 31614
		private FElasticTransform elParent;

		// Token: 0x04007B7F RID: 31615
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float RotationRapidness = 0.1f;

		// Token: 0x04007B82 RID: 31618
		private Quaternion proceduralRotation;

		// Token: 0x04007B84 RID: 31620
		private float delta = 0.01f;
	}
}
