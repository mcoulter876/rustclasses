using System;
using FIMSpace.Basics;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E2 RID: 5858
	public class FGroundFitter : FGroundFitter_Base_RootMotion
	{
		// Token: 0x06008651 RID: 34385 RVA: 0x002F684C File Offset: 0x002F4A4C
		protected override void Reset()
		{
			base.Reset();
			this.RelativeLookUp = true;
			this.RelativeLookUpBias = 0.25f;
		}

		// Token: 0x06008652 RID: 34386 RVA: 0x002F6868 File Offset: 0x002F4A68
		private void Update()
		{
			if (this.UpdateClock != FIMSpace.Basics.EFUpdateClock.Update)
			{
				return;
			}
			this.deltaTime = Time.deltaTime;
			this.FitToGround();
		}

		// Token: 0x06008653 RID: 34387 RVA: 0x002F6884 File Offset: 0x002F4A84
		private void FixedUpdate()
		{
			if (this.UpdateClock != FIMSpace.Basics.EFUpdateClock.FixedUpdate)
			{
				return;
			}
			this.deltaTime = Time.fixedDeltaTime;
			this.FitToGround();
		}

		// Token: 0x06008654 RID: 34388 RVA: 0x002F68A4 File Offset: 0x002F4AA4
		private void LateUpdate()
		{
			if (this.UpdateClock != FIMSpace.Basics.EFUpdateClock.LateUpdate)
			{
				return;
			}
			this.deltaTime = Time.deltaTime;
			this.FitToGround();
		}

		// Token: 0x06008655 RID: 34389 RVA: 0x002F68C4 File Offset: 0x002F4AC4
		public void RefreshDelta()
		{
			switch (this.UpdateClock)
			{
			case FIMSpace.Basics.EFUpdateClock.Update:
				this.deltaTime = Time.deltaTime;
				return;
			case FIMSpace.Basics.EFUpdateClock.LateUpdate:
				this.deltaTime = Time.deltaTime;
				return;
			case FIMSpace.Basics.EFUpdateClock.FixedUpdate:
				this.deltaTime = Time.fixedDeltaTime;
				return;
			default:
				return;
			}
		}

		// Token: 0x06008656 RID: 34390 RVA: 0x002F6910 File Offset: 0x002F4B10
		protected override void FitToGround()
		{
			this.HandleRootMotionSupport();
			base.FitToGround();
		}

		// Token: 0x06008657 RID: 34391 RVA: 0x002F6920 File Offset: 0x002F4B20
		protected override void HandleRootMotionSupport()
		{
			base.HandleRootMotionSupport();
			if (this.HandleRootMotion)
			{
				this.UpdateClock = FIMSpace.Basics.EFUpdateClock.LateUpdate;
			}
		}

		// Token: 0x04007FA0 RID: 32672
		[Header("< Specific Parameters >")]
		public FIMSpace.Basics.EFUpdateClock UpdateClock;
	}
}
