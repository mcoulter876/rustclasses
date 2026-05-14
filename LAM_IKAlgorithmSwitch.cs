using System;
using System.Collections.Generic;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D9 RID: 5849
	public class LAM_IKAlgorithmSwitch : LegsAnimatorControlModuleBase
	{
		// Token: 0x0600861E RID: 34334 RVA: 0x002F5768 File Offset: 0x002F3968
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.OnInit(helper);
			this.playmodeIKProcessors = new List<AxisLockableIK>();
			for (int i = 0; i < base.LegsAnim.Legs.Count; i++)
			{
				LegsAnimator.Leg leg = base.LegsAnim.Legs[i];
				AxisLockableIK axisLockableIK = new AxisLockableIK();
				this.playmodeIKProcessors.Add(axisLockableIK);
				leg.AssignCustomIKProcessor(axisLockableIK);
			}
			this.OnValidateAfterManualChanges(helper);
		}

		// Token: 0x0600861F RID: 34335 RVA: 0x002F57D4 File Offset: 0x002F39D4
		private AxisLockableIK.EIKAxisLock GetLock()
		{
			AxisLockableIK.EIKAxisLock eikaxisLock = AxisLockableIK.EIKAxisLock.None;
			if (this.lockX)
			{
				eikaxisLock |= AxisLockableIK.EIKAxisLock.X;
			}
			if (this.lockY)
			{
				eikaxisLock |= AxisLockableIK.EIKAxisLock.Y;
			}
			if (this.lockZ)
			{
				eikaxisLock |= AxisLockableIK.EIKAxisLock.Z;
			}
			return eikaxisLock;
		}

		// Token: 0x06008620 RID: 34336 RVA: 0x002F5808 File Offset: 0x002F3A08
		private void OnValidate()
		{
			this.OnValidateAfterManualChanges(null);
		}

		// Token: 0x06008621 RID: 34337 RVA: 0x002F5814 File Offset: 0x002F3A14
		public override void OnValidateAfterManualChanges(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (helper != null)
			{
				base.OnValidateAfterManualChanges(helper);
			}
			if (this.playmodeIKProcessors == null)
			{
				return;
			}
			for (int i = 0; i < this.playmodeIKProcessors.Count; i++)
			{
				this.playmodeIKProcessors[i].FirstBoneAxisLock = this.GetLock();
			}
		}

		// Token: 0x04007F79 RID: 32633
		public bool lockX = true;

		// Token: 0x04007F7A RID: 32634
		public bool lockY;

		// Token: 0x04007F7B RID: 32635
		public bool lockZ;

		// Token: 0x04007F7C RID: 32636
		[NonSerialized]
		private List<AxisLockableIK> playmodeIKProcessors;
	}
}
