using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FSpine
{
	// Token: 0x0200170C RID: 5900
	[DefaultExecutionOrder(-12)]
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/Spine Animator Queuer")]
	public class SpineAnimatorQueuer : MonoBehaviour
	{
		// Token: 0x06008814 RID: 34836 RVA: 0x0030497C File Offset: 0x00302B7C
		private void Update()
		{
			for (int i = this.updateOrder.Count - 1; i >= 0; i--)
			{
				if (this.updateOrder[i] == null)
				{
					this.updateOrder.RemoveAt(i);
				}
				else
				{
					if (this.updateOrder[i].enabled)
					{
						this.updateOrder[i].enabled = false;
					}
					this.updateOrder[i].Tick();
				}
			}
		}

		// Token: 0x06008815 RID: 34837 RVA: 0x003049FC File Offset: 0x00302BFC
		private void FixedUpdate()
		{
			for (int i = this.updateOrder.Count - 1; i >= 0; i--)
			{
				if (this.updateOrder[i] == null)
				{
					this.updateOrder.RemoveAt(i);
				}
				else
				{
					if (this.updateOrder[i].enabled)
					{
						this.updateOrder[i].enabled = false;
					}
					this.updateOrder[i].FixedTick();
				}
			}
		}

		// Token: 0x06008816 RID: 34838 RVA: 0x00304A7C File Offset: 0x00302C7C
		private void LateUpdate()
		{
			for (int i = 0; i < this.updateOrder.Count; i++)
			{
				if (this.SpineAnimatorsAmount < 1f)
				{
					this.updateOrder[i].SpineAnimatorAmount = this.SpineAnimatorsAmount;
				}
				this.updateOrder[i].LateTick();
			}
		}

		// Token: 0x0400821E RID: 33310
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		[Tooltip("Can be used to fade out all spine animators")]
		public float SpineAnimatorsAmount = 1f;

		// Token: 0x0400821F RID: 33311
		[SerializeField]
		internal List<FSpineAnimator> updateOrder;
	}
}
