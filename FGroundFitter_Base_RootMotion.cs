using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E7 RID: 5863
	public abstract class FGroundFitter_Base_RootMotion : FGroundFitter_Base
	{
		// Token: 0x0600868A RID: 34442 RVA: 0x002F8198 File Offset: 0x002F6398
		protected override void Reset()
		{
			base.Reset();
			this.parentTransform = base.transform;
		}

		// Token: 0x0600868B RID: 34443 RVA: 0x002F81AC File Offset: 0x002F63AC
		protected override void Start()
		{
			base.Start();
		}

		// Token: 0x0600868C RID: 34444 RVA: 0x002F81B4 File Offset: 0x002F63B4
		protected virtual void HandleRootMotionSupport()
		{
			if (this.HandleRootMotion)
			{
				if (!this.rootMAnimator)
				{
					this.rootMAnimator = base.GetComponentInChildren<Animator>();
				}
				if (this.rootMAnimator.gameObject != base.gameObject && !this.rootMAnimator.applyRootMotion && !this.rootMAnimator.GetComponent<FGroundFitter_RootMotionHelper>())
				{
					this.rootMAnimator.gameObject.AddComponent<FGroundFitter_RootMotionHelper>().OptionalFitter = this;
				}
				this.rootMAnimator.applyRootMotion = true;
			}
		}

		// Token: 0x0600868D RID: 34445 RVA: 0x002F823C File Offset: 0x002F643C
		internal virtual void OnAnimatorMove()
		{
			if (!this.rootMAnimator)
			{
				return;
			}
			if (this.optionalCharContr)
			{
				if (this.rootMAnimator.deltaPosition != Vector3.zero)
				{
					if (this.TransformToRotate != base.transform)
					{
						this.optionalCharContr.Move(this.TransformToRotate.rotation * this.rootMAnimator.deltaPosition);
					}
					else
					{
						this.optionalCharContr.Move(this.rootMAnimator.deltaPosition);
					}
				}
				this.rootMAnimator.rootPosition = this.TransformToRotate.position;
			}
			else if (this.TransformToRotate != base.transform)
			{
				this.parentTransform.position += this.TransformToRotate.rotation * this.rootMAnimator.deltaPosition;
			}
			else
			{
				this.parentTransform.position += this.rootMAnimator.deltaPosition;
			}
			this.rootMAnimator.rootPosition = this.TransformToRotate.position;
			this.rootMAnimator.rootRotation = base.LastRotation;
			if (this.rootMotionRotation)
			{
				this.rootMAnimator.rootRotation = base.LastRotation;
				float d;
				Vector3 a;
				this.rootMAnimator.deltaRotation.ToAngleAxis(out d, out a);
				float y = (a * d * 0.017453292f).y;
				this.UpAxisRotation += y * 57.290154f;
			}
		}

		// Token: 0x04007FF2 RID: 32754
		[Tooltip("Making ground fitter translate with root motion")]
		[HideInInspector]
		public bool HandleRootMotion;

		// Token: 0x04007FF3 RID: 32755
		[SerializeField]
		[HideInInspector]
		protected Transform parentTransform;

		// Token: 0x04007FF4 RID: 32756
		[HideInInspector]
		[SerializeField]
		protected CharacterController optionalCharContr;

		// Token: 0x04007FF5 RID: 32757
		[SerializeField]
		[HideInInspector]
		protected bool rootMotionRotation = true;

		// Token: 0x04007FF6 RID: 32758
		protected Animator rootMAnimator;
	}
}
