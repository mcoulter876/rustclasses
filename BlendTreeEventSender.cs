using System;
using UnityEngine;

// Token: 0x0200060E RID: 1550
public class BlendTreeEventSender : StateMachineBehaviour
{
	// Token: 0x0600402E RID: 16430 RVA: 0x00184E48 File Offset: 0x00183048
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		float @float = animator.GetFloat(this.blendParameter);
		if (@float >= this.triggerThreshold && (!this.fireOnce || !this.eventTriggered))
		{
			this.FireEvent(animator);
			this.eventTriggered = true;
		}
		if (@float < this.triggerThreshold)
		{
			this.eventTriggered = false;
		}
	}

	// Token: 0x0600402F RID: 16431 RVA: 0x00184E98 File Offset: 0x00183098
	private void FireEvent(Animator animator)
	{
		animator.gameObject.SendMessage(this.eventName, this.eventParameter, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x04002CA6 RID: 11430
	[Tooltip("The name of the Blend Parameter to monitor.")]
	public string blendParameter = "BlendParameter";

	// Token: 0x04002CA7 RID: 11431
	[Tooltip("The blend value threshold to trigger the event.")]
	public float triggerThreshold = 0.5f;

	// Token: 0x04002CA8 RID: 11432
	[Tooltip("The event name that will be sent via SendMessage.")]
	public string eventName = "OnAnimationEvent";

	// Token: 0x04002CA9 RID: 11433
	[Tooltip("Custom string parameter to send along with the event.")]
	public string eventParameter = "";

	// Token: 0x04002CAA RID: 11434
	[Tooltip("Should the event only fire once per entry?")]
	public bool fireOnce = true;

	// Token: 0x04002CAB RID: 11435
	private bool eventTriggered;
}
