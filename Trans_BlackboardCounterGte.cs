using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E4 RID: 6372
	[Serializable]
	public class Trans_BlackboardCounterGte : FSMTransitionBase
	{
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x0600929B RID: 37531 RVA: 0x00342284 File Offset: 0x00340484
		private BlackboardComponent Blackboard
		{
			get
			{
				BlackboardComponent result;
				if ((result = this._blackboard) == null)
				{
					result = (this._blackboard = this.Owner.GetComponent<BlackboardComponent>());
				}
				return result;
			}
		}

		// Token: 0x0600929C RID: 37532 RVA: 0x003422B0 File Offset: 0x003404B0
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_HasBlackboardBool", 0))
			{
				int num;
				if (!this.Blackboard.Count(this.Key, out num))
				{
					result = false;
				}
				else
				{
					result = (num >= this.MinValue);
				}
			}
			return result;
		}

		// Token: 0x0600929D RID: 37533 RVA: 0x0034230C File Offset: 0x0034050C
		public override string GetName()
		{
			return string.Format("{0} {1} >= {2}", base.GetName(), this.Key, this.MinValue);
		}

		// Token: 0x04008C3E RID: 35902
		[SerializeField]
		public string Key;

		// Token: 0x04008C3F RID: 35903
		[SerializeField]
		public int MinValue;

		// Token: 0x04008C40 RID: 35904
		private BlackboardComponent _blackboard;
	}
}
