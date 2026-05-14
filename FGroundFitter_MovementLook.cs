using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016EA RID: 5866
	public class FGroundFitter_MovementLook : FGroundFitter_Movement
	{
		// Token: 0x0600869A RID: 34458 RVA: 0x002F8620 File Offset: 0x002F6820
		protected override void HandleTransforming()
		{
			base.HandleTransforming();
			if (this.MoveVector != Vector3.zero)
			{
				this.SetLookAtPosition(base.transform.position + Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y + this.RotationOffset, 0f) * Vector3.forward * 10f);
			}
			if (this.targetOfLook)
			{
				Vector3 vector = this.targetPos;
				if (this.localOffset)
				{
					vector = base.transform.TransformPoint(this.targetPos);
				}
				if (this.FollowSpeed >= 1f)
				{
					this.targetOfLook.position = vector;
					return;
				}
				this.targetOfLook.position = Vector3.Lerp(this.targetOfLook.position, vector, Mathf.Lerp(1f, 30f, this.FollowSpeed) * Time.deltaTime);
			}
		}

		// Token: 0x0600869B RID: 34459 RVA: 0x002F8718 File Offset: 0x002F6918
		private void SetLookAtPosition(Vector3 tPos)
		{
			if (!this.localOffset)
			{
				this.targetPos = tPos + Vector3.up;
				return;
			}
			this.targetPos = base.transform.InverseTransformPoint(tPos + Vector3.up);
		}

		// Token: 0x04007FFC RID: 32764
		[Header("Movement Look Options")]
		public Transform targetOfLook;

		// Token: 0x04007FFD RID: 32765
		[Range(0f, 1f)]
		public float FollowSpeed = 1f;

		// Token: 0x04007FFE RID: 32766
		public bool localOffset;

		// Token: 0x04007FFF RID: 32767
		private Vector3 targetPos;
	}
}
