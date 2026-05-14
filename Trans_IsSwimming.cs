using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E8 RID: 6376
	[Serializable]
	public class Trans_IsSwimming : FSMTransitionBase
	{
		// Token: 0x060092A6 RID: 37542 RVA: 0x003424DC File Offset: 0x003406DC
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsSwimming", 0))
			{
				result = (base.Agent.canSwim && base.Agent.IsSwimming);
			}
			return result;
		}
	}
}
