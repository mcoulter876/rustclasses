using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018DB RID: 6363
	[Serializable]
	public class Trans_TargetIsNearFire : FSMTransitionBase
	{
		// Token: 0x06009284 RID: 37508 RVA: 0x00341D84 File Offset: 0x0033FF84
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetIsNearFire", 0))
			{
				result = Trans_TargetIsNearFire.Test(this.Owner, base.Senses, this.onlySeeFireWhenClose);
			}
			return result;
		}

		// Token: 0x06009285 RID: 37509 RVA: 0x00341DD4 File Offset: 0x0033FFD4
		public static bool Test(global::BaseEntity owner, SenseComponent senses, bool onlySeeFireWhenClose = false)
		{
			bool result;
			using (TimeWarning.New("Test", 0))
			{
				global::BaseEntity baseEntity;
				global::BasePlayer targetPlayer;
				global::BaseEntity baseEntity2;
				if (!senses.FindTarget(out baseEntity))
				{
					result = false;
				}
				else if (baseEntity.ToNonNpcPlayer(out targetPlayer) && SingletonComponent<NpcNoiseManager>.Instance.HasPlayerSpokenNear(owner, targetPlayer, 16f))
				{
					result = true;
				}
				else if (!senses.FindFire(out baseEntity2))
				{
					result = false;
				}
				else
				{
					bool flag = Vector3.Distance(baseEntity.transform.position, baseEntity2.transform.position) < 16f;
					bool flag2 = Vector3.Distance(owner.transform.position, baseEntity.transform.position) < 18f;
					if (onlySeeFireWhenClose)
					{
						result = (flag && flag2);
					}
					else
					{
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x04008C36 RID: 35894
		public bool onlySeeFireWhenClose;
	}
}
