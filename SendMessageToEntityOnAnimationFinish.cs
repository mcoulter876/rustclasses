using System;
using UnityEngine;

// Token: 0x02000F33 RID: 3891
public class SendMessageToEntityOnAnimationFinish : StateMachineBehaviour
{
	// Token: 0x06006675 RID: 26229 RVA: 0x0024DE94 File Offset: 0x0024C094
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (0f + this.repeatRate > Time.time)
		{
			return;
		}
		if (animator.IsInTransition(layerIndex))
		{
			return;
		}
		if (stateInfo.normalizedTime < 1f)
		{
			return;
		}
		for (int i = 0; i < animator.layerCount; i++)
		{
			if (i != layerIndex)
			{
				if (animator.IsInTransition(i))
				{
					return;
				}
				AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
				if (currentAnimatorStateInfo.speed > 0f && currentAnimatorStateInfo.normalizedTime < 1f)
				{
					return;
				}
			}
		}
		global::BaseEntity baseEntity = animator.gameObject.ToBaseEntity(false);
		if (baseEntity)
		{
			baseEntity.SendMessage(this.messageToSendToEntity, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x040056B2 RID: 22194
	public string messageToSendToEntity;

	// Token: 0x040056B3 RID: 22195
	public float repeatRate = 0.1f;

	// Token: 0x040056B4 RID: 22196
	private const float lastMessageSent = 0f;
}
