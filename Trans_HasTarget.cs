using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DC RID: 6364
	[Serializable]
	public class Trans_HasTarget : FSMTransitionBase
	{
		// Token: 0x06009287 RID: 37511 RVA: 0x00341EB0 File Offset: 0x003400B0
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_HasTarget", 0))
			{
				global::BaseEntity baseEntity;
				result = base.Senses.FindTarget(out baseEntity);
			}
			return result;
		}
	}
}
