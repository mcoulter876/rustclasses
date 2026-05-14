using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E5 RID: 5861
	public class FSimpleFitter : FGroundFitter_Base_RootMotion
	{
		// Token: 0x06008671 RID: 34417 RVA: 0x002F7940 File Offset: 0x002F5B40
		protected override void Reset()
		{
			base.Reset();
			this.RelativeLookUp = false;
			this.RelativeLookUpBias = 0f;
		}

		// Token: 0x06008672 RID: 34418 RVA: 0x002F795C File Offset: 0x002F5B5C
		private void LateUpdate()
		{
			this.deltaTime = Time.deltaTime;
			this.FitToGround();
		}

		// Token: 0x06008673 RID: 34419 RVA: 0x002F7970 File Offset: 0x002F5B70
		protected override void FitToGround()
		{
			this.HandleRootMotionSupport();
			base.FitToGround();
		}

		// Token: 0x06008674 RID: 34420 RVA: 0x002F7980 File Offset: 0x002F5B80
		protected override void HandleRootMotionSupport()
		{
			base.HandleRootMotionSupport();
		}
	}
}
