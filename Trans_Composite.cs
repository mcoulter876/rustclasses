using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018CF RID: 6351
	[Serializable]
	public abstract class Trans_Composite : FSMTransitionBase, IEnumerable<FSMTransitionBase>, IEnumerable
	{
		// Token: 0x06009252 RID: 37458 RVA: 0x003414E4 File Offset: 0x0033F6E4
		public IEnumerator<FSMTransitionBase> GetEnumerator()
		{
			return this.transitions.GetEnumerator();
		}

		// Token: 0x06009253 RID: 37459 RVA: 0x003414F8 File Offset: 0x0033F6F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06009254 RID: 37460 RVA: 0x00341500 File Offset: 0x0033F700
		public void Add(FSMTransitionBase transition)
		{
			this.transitions.Add(transition);
		}

		// Token: 0x06009255 RID: 37461 RVA: 0x00341510 File Offset: 0x0033F710
		public Trans_Composite()
		{
		}

		// Token: 0x06009256 RID: 37462 RVA: 0x00341524 File Offset: 0x0033F724
		public override void Init(global::BaseEntity owner)
		{
			base.Init(owner);
			foreach (FSMTransitionBase fsmtransitionBase in this.transitions)
			{
				fsmtransitionBase.Init(owner);
			}
		}

		// Token: 0x06009257 RID: 37463 RVA: 0x0034157C File Offset: 0x0033F77C
		public Trans_Composite(List<FSMTransitionBase> transitions)
		{
			this.transitions = transitions;
		}

		// Token: 0x06009258 RID: 37464 RVA: 0x00341598 File Offset: 0x0033F798
		public override void OnStateEnter()
		{
			foreach (FSMTransitionBase fsmtransitionBase in this.transitions)
			{
				fsmtransitionBase.OnStateEnter();
			}
		}

		// Token: 0x06009259 RID: 37465 RVA: 0x003415E8 File Offset: 0x0033F7E8
		public override void OnStateExit()
		{
			foreach (FSMTransitionBase fsmtransitionBase in this.transitions)
			{
				fsmtransitionBase.OnStateExit();
			}
		}

		// Token: 0x0600925A RID: 37466 RVA: 0x00341638 File Offset: 0x0033F838
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			foreach (FSMTransitionBase fsmtransitionBase in this.transitions)
			{
				fsmtransitionBase.OnTransitionTaken(from, to);
			}
		}

		// Token: 0x0600925B RID: 37467 RVA: 0x0034168C File Offset: 0x0033F88C
		protected virtual string GetNameSeparator()
		{
			return " ";
		}

		// Token: 0x0600925C RID: 37468 RVA: 0x00341694 File Offset: 0x0033F894
		public override string GetName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			for (int i = 0; i < this.transitions.Count; i++)
			{
				stringBuilder.Append(this.transitions[i].GetName());
				if (i < this.transitions.Count - 1)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(this.GetNameSeparator());
					stringBuilder.Append(" ");
				}
			}
			stringBuilder.Append(" )");
			return stringBuilder.ToString();
		}

		// Token: 0x0600925D RID: 37469 RVA: 0x00341728 File Offset: 0x0033F928
		public override FSMTransitionBase Clone()
		{
			Trans_Composite trans_Composite = base.Clone() as Trans_Composite;
			trans_Composite.transitions = new List<FSMTransitionBase>();
			return trans_Composite;
		}

		// Token: 0x04008C27 RID: 35879
		[SerializeField]
		protected List<FSMTransitionBase> transitions = new List<FSMTransitionBase>();
	}
}
