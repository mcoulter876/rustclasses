using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200165D RID: 5725
	public static class FAnimatorMethods
	{
		// Token: 0x0600802D RID: 32813 RVA: 0x002D39F8 File Offset: 0x002D1BF8
		public static void LerpFloatValue(this Animator animator, string name = "RunWalk", float value = 0f, float deltaSpeed = 8f)
		{
			float num = animator.GetFloat(name);
			num = Mathf.Lerp(num, value, Time.deltaTime * deltaSpeed);
			animator.SetFloat(name, num);
		}

		// Token: 0x0600802E RID: 32814 RVA: 0x002D3A24 File Offset: 0x002D1C24
		public static bool CheckAnimationEnd(this Animator animator, int layer = 0, bool reverse = false, bool checkAnimLoop = true)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(layer);
			if (!animator.IsInTransition(layer))
			{
				if (checkAnimLoop)
				{
					if (!currentAnimatorStateInfo.loop && !reverse)
					{
						if (currentAnimatorStateInfo.normalizedTime > 0.98f)
						{
							return true;
						}
						if (currentAnimatorStateInfo.normalizedTime < 0.02f)
						{
							return true;
						}
					}
				}
				else if (!reverse)
				{
					if (currentAnimatorStateInfo.normalizedTime > 0.98f)
					{
						return true;
					}
					if (currentAnimatorStateInfo.normalizedTime < 0.02f)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600802F RID: 32815 RVA: 0x002D3A98 File Offset: 0x002D1C98
		public static void ResetLayersWeights(this Animator animator, float speed = 10f)
		{
			for (int i = 1; i < animator.layerCount; i++)
			{
				animator.SetLayerWeight(i, animator.GetLayerWeight(i).Lerp(0f, Time.deltaTime * speed));
			}
		}

		// Token: 0x06008030 RID: 32816 RVA: 0x002D3AD8 File Offset: 0x002D1CD8
		public static void LerpLayerWeight(this Animator animator, int layer = 0, float newValue = 1f, float speed = 8f)
		{
			float num = animator.GetLayerWeight(layer);
			num.Lerp(newValue, Time.deltaTime * speed);
			if (newValue == 1f && num > 0.999f)
			{
				num = 1f;
			}
			if (newValue == 0f && num < 0.01f)
			{
				num = 0f;
			}
			animator.SetLayerWeight(layer, num);
		}

		// Token: 0x06008031 RID: 32817 RVA: 0x002D3B30 File Offset: 0x002D1D30
		public static bool StateExists(this Animator animator, string clipName, int layer = 0)
		{
			int stateID = Animator.StringToHash(clipName);
			return animator.HasState(layer, stateID);
		}
	}
}
