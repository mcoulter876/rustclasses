using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E1 RID: 5857
	public class FGroundFitter_Demo_RootMotionExample : FGroundFitter_Movement
	{
		// Token: 0x0600864E RID: 34382 RVA: 0x002F6708 File Offset: 0x002F4908
		protected override void Start()
		{
			base.Start();
			this.clips.AddClip("RotateL", false);
			this.clips.AddClip("RotateR", false);
		}

		// Token: 0x0600864F RID: 34383 RVA: 0x002F6734 File Offset: 0x002F4934
		protected override void HandleAnimations()
		{
			if (Input.GetKey(KeyCode.A))
			{
				this.CrossfadeTo("RotateL", 0.25f);
				this.MoveVector = Vector3.zero;
			}
			else if (Input.GetKey(KeyCode.D))
			{
				this.CrossfadeTo("RotateR", 0.25f);
				this.MoveVector = Vector3.zero;
			}
			else if (this.ActiveSpeed > 0.15f)
			{
				if (this.Sprint)
				{
					this.CrossfadeTo("Run", 0.25f);
				}
				else
				{
					this.CrossfadeTo("Walk", 0.25f);
				}
			}
			else
			{
				this.CrossfadeTo("Idle", 0.25f);
			}
			if (this.animatorHaveAnimationSpeedProp)
			{
				if (this.inAir)
				{
					this.animator.LerpFloatValue("AnimationSpeed", 0f, 8f);
					return;
				}
				this.animator.LerpFloatValue("AnimationSpeed", this.MultiplySprintAnimation ? (this.ActiveSpeed / this.BaseSpeed) : Mathf.Min(1f, this.ActiveSpeed / this.BaseSpeed), 8f);
			}
		}
	}
}
