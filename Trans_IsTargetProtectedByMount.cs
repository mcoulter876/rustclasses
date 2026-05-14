using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001860 RID: 6240
	[Serializable]
	internal class Trans_IsTargetProtectedByMount : FSMTransitionBase
	{
		// Token: 0x06009059 RID: 36953 RVA: 0x003341D4 File Offset: 0x003323D4
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetProtectedByMount", 0))
			{
				global::BaseEntity entity;
				global::BasePlayer basePlayer;
				if (!base.Senses.FindTarget(out entity) || !entity.ToNonNpcPlayer(out basePlayer))
				{
					result = false;
				}
				else
				{
					global::BaseMountable baseMountable;
					result = (basePlayer.GetMounted().Is(out baseMountable) && baseMountable.ProtectsFromAnimals);
				}
			}
			return result;
		}
	}
}
