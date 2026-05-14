using System;
using FIMSpace.AnimationTools;
using FIMSpace.FTools;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D7 RID: 5847
	[Serializable]
	public class AxisLockableIK : FIMSpace.FTools.FimpIK_Limb
	{
		// Token: 0x0600861B RID: 34331 RVA: 0x002F5450 File Offset: 0x002F3650
		public override void Update()
		{
			if (!base.Initialized)
			{
				return;
			}
			this.Refresh();
			float num = this.IKPositionWeight * this.IKWeight;
			base.StartIKBone.sqrMagn = (base.MiddleIKBone.transform.position - base.StartIKBone.transform.position).sqrMagnitude;
			base.MiddleIKBone.sqrMagn = (base.EndIKBone.transform.position - base.MiddleIKBone.transform.position).sqrMagnitude;
			this.targetElbowNormal = base.GetDefaultFlexNormal();
			if (this.ExtraHintAdjustementOffset != Vector3.zero)
			{
				this.targetElbowNormal = Vector3.Lerp(this.targetElbowNormal, base.CalculateElbowNormalToPosition(base.EndIKBone.transform.position + base.EndIKBone.transform.rotation * this.ExtraHintAdjustementOffset), this.ExtraHintAdjustementOffset.magnitude).normalized;
			}
			Vector3 vector = base.GetOrientationDirection(this.IKTargetPosition, this.InverseHint ? (-this.targetElbowNormal) : this.targetElbowNormal);
			if (vector == Vector3.zero)
			{
				vector = base.MiddleIKBone.transform.position - base.StartIKBone.transform.position;
			}
			if (num > 0f)
			{
				Quaternion quaternion = base.StartIKBone.GetRotation(vector, this.targetElbowNormal) * base.StartBoneRotationOffset;
				if (num < 1f)
				{
					quaternion = Quaternion.LerpUnclamped(base.StartIKBone.srcRotation, quaternion, num);
				}
				if (this.FirstBoneAxisLock != AxisLockableIK.EIKAxisLock.None)
				{
					this.ApplyAxisLock(this.FirstBoneAxisLock, base.StartIKBone, ref quaternion);
				}
				base.StartIKBone.transform.rotation = quaternion;
				Quaternion quaternion2 = base.MiddleIKBone.GetRotation(this.IKTargetPosition - base.MiddleIKBone.transform.position, base.MiddleIKBone.GetCurrentOrientationNormal());
				if (num < 1f)
				{
					quaternion2 = Quaternion.LerpUnclamped(base.MiddleIKBone.srcRotation, quaternion2, num);
				}
				base.MiddleIKBone.transform.rotation = quaternion2;
			}
			this.postIKAnimatorEndBoneRot = base.EndIKBone.transform.rotation;
			this.EndBoneRotation();
		}

		// Token: 0x0600861C RID: 34332 RVA: 0x002F56AC File Offset: 0x002F38AC
		private void ApplyAxisLock(AxisLockableIK.EIKAxisLock axisLock, FIMSpace.FTools.FimpIK_Limb.IKBone ikBone, ref Quaternion targetRotation)
		{
			Vector3 eulerAngles = ikBone.transform.parent.rotation.QToLocal(targetRotation).eulerAngles;
			if ((axisLock & AxisLockableIK.EIKAxisLock.X) != AxisLockableIK.EIKAxisLock.None)
			{
				eulerAngles.x = ikBone.LastKeyLocalRotation.eulerAngles.x;
			}
			if ((axisLock & AxisLockableIK.EIKAxisLock.Y) != AxisLockableIK.EIKAxisLock.None)
			{
				eulerAngles.y = ikBone.LastKeyLocalRotation.eulerAngles.y;
			}
			if ((axisLock & AxisLockableIK.EIKAxisLock.Z) != AxisLockableIK.EIKAxisLock.None)
			{
				eulerAngles.z = ikBone.LastKeyLocalRotation.eulerAngles.z;
			}
			targetRotation = ikBone.transform.parent.rotation.QToWorld(FIMSpace.AnimationTools.AnimationGenerateUtils.EnsureQuaternionContinuity(targetRotation, Quaternion.Euler(eulerAngles), false));
		}

		// Token: 0x04007F73 RID: 32627
		public AxisLockableIK.EIKAxisLock FirstBoneAxisLock;

		// Token: 0x020016D8 RID: 5848
		public enum EIKAxisLock
		{
			// Token: 0x04007F75 RID: 32629
			None,
			// Token: 0x04007F76 RID: 32630
			X = 2,
			// Token: 0x04007F77 RID: 32631
			Y = 4,
			// Token: 0x04007F78 RID: 32632
			Z = 8
		}
	}
}
