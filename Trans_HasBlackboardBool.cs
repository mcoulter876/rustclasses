using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E3 RID: 6371
	[Serializable]
	public class Trans_HasBlackboardBool : FSMTransitionBase
	{
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06009297 RID: 37527 RVA: 0x003421F0 File Offset: 0x003403F0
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

		// Token: 0x06009298 RID: 37528 RVA: 0x0034221C File Offset: 0x0034041C
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_HasBlackboardBool", 0))
			{
				result = this.Blackboard.Has(this.Key);
			}
			return result;
		}

		// Token: 0x06009299 RID: 37529 RVA: 0x00342264 File Offset: 0x00340464
		public override string GetName()
		{
			return base.GetName() + " " + this.Key;
		}

		// Token: 0x04008C3C RID: 35900
		[SerializeField]
		public string Key;

		// Token: 0x04008C3D RID: 35901
		private BlackboardComponent _blackboard;
	}
}
