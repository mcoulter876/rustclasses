using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187B RID: 6267
	public class Trans_IsTargetRunning : FSMTransitionBase
	{
		// Token: 0x060090DF RID: 37087 RVA: 0x00337500 File Offset: 0x00335700
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetRunning", 0))
			{
				global::BaseEntity entity;
				global::BasePlayer basePlayer;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!entity.ToNonNpcPlayer(out basePlayer))
				{
					result = false;
				}
				else
				{
					result = basePlayer.IsRunning();
				}
			}
			return result;
		}
	}
}
