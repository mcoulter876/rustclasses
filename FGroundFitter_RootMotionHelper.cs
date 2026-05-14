using System;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016EB RID: 5867
	public class FGroundFitter_RootMotionHelper : MonoBehaviour
	{
		// Token: 0x0600869D RID: 34461 RVA: 0x002F8764 File Offset: 0x002F6964
		private void OnAnimatorMove()
		{
			if (this.MovementController)
			{
				this.MovementController.OnAnimatorMove();
				return;
			}
			if (this.OptionalFitter)
			{
				this.OptionalFitter.OnAnimatorMove();
				return;
			}
			UnityEngine.Object.Destroy(this);
		}

		// Token: 0x04008000 RID: 32768
		public FGroundFitter_Movement MovementController;

		// Token: 0x04008001 RID: 32769
		public FGroundFitter_Base_RootMotion OptionalFitter;
	}
}
