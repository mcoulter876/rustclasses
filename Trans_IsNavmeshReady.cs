using System;
using ConVar;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E1 RID: 6369
	[Serializable]
	public class Trans_IsNavmeshReady : FSMTransitionBase
	{
		// Token: 0x06009293 RID: 37523 RVA: 0x003420C0 File Offset: 0x003402C0
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsNavmeshReady", 0))
			{
				result = (ConVar.AI.move && base.Agent.IsNavmeshReady);
			}
			return result;
		}
	}
}
