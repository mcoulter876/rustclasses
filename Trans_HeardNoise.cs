using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E5 RID: 6373
	[Serializable]
	public class Trans_HeardNoise : FSMTransitionBase
	{
		// Token: 0x0600929F RID: 37535 RVA: 0x00342338 File Offset: 0x00340538
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_HeardNoise", 0))
			{
				this.noise = null;
				NpcNoiseEvent value;
				if (base.Senses.FindMostRelevantNoise(out value))
				{
					this.noise = new NpcNoiseEvent?(value);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060092A0 RID: 37536 RVA: 0x0034239C File Offset: 0x0034059C
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			base.OnTransitionTaken(from, to);
			if (this.noise == null)
			{
				return;
			}
			IParametrized<Vector3> parametrized = to as IParametrized<Vector3>;
			if (parametrized != null)
			{
				base.Senses.TrySetTarget(this.noise.Value.Initiator, true);
				parametrized.SetParameter(this.noise.Value.GuessedInitiatorPosition);
				base.Senses.ForgetAllNoises();
			}
		}

		// Token: 0x04008C41 RID: 35905
		private NpcNoiseEvent? noise;
	}
}
