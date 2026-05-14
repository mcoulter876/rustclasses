using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E6 RID: 6374
	[Serializable]
	public class Trans_SeesFood : FSMTransitionBase
	{
		// Token: 0x060092A2 RID: 37538 RVA: 0x00342410 File Offset: 0x00340610
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_SeesFood", 0))
			{
				global::BaseEntity baseEntity;
				result = base.Senses.FindFood(out baseEntity);
			}
			return result;
		}
	}
}
