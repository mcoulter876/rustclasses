using System;
using UnityEngine;

namespace FIMSpace.FLook
{
	// Token: 0x0200171B RID: 5915
	public class SM_SwitchLookAnimator : StateMachineBehaviour
	{
		// Token: 0x060088B5 RID: 34997 RVA: 0x0030A43C File Offset: 0x0030863C
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateEnter(animator, stateInfo, layerIndex);
			this.SwitchLook(animator, false);
			this.enableBackTriggered = false;
		}

		// Token: 0x060088B6 RID: 34998 RVA: 0x0030A458 File Offset: 0x00308658
		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateUpdate(animator, stateInfo, layerIndex);
			if (animator.IsInTransition(layerIndex))
			{
				return;
			}
			if (stateInfo.normalizedTime > this.EnableBackAfter && !this.enableBackTriggered)
			{
				this.SwitchLook(animator, true);
				this.enableBackTriggered = true;
			}
		}

		// Token: 0x060088B7 RID: 34999 RVA: 0x0030A494 File Offset: 0x00308694
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			base.OnStateExit(animator, stateInfo, layerIndex);
			if (!this.enableBackTriggered)
			{
				this.SwitchLook(animator, true);
				this.enableBackTriggered = true;
			}
		}

		// Token: 0x060088B8 RID: 35000 RVA: 0x0030A4B8 File Offset: 0x003086B8
		private void SwitchLook(Animator animator, bool enable)
		{
			animator.GetComponentInChildren<FLookAnimator>().SwitchLooking(new bool?(enable), this.TransitionDuration, null);
		}

		// Token: 0x04008334 RID: 33588
		[Tooltip("Time of animation")]
		[Range(0f, 1f)]
		public float EnableBackAfter = 0.9f;

		// Token: 0x04008335 RID: 33589
		public float TransitionDuration = 0.3f;

		// Token: 0x04008336 RID: 33590
		private bool enableBackTriggered;
	}
}
