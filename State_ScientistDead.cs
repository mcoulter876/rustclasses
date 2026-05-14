using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001884 RID: 6276
	[Serializable]
	public class State_ScientistDead : State_Dead
	{
		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06009101 RID: 37121 RVA: 0x00338150 File Offset: 0x00336350
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = this.Owner.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009102 RID: 37122 RVA: 0x0033817C File Offset: 0x0033637C
		public override EFSMStateStatus OnStateEnter()
		{
			if (this.DeathEffect != null)
			{
				global::Effect.server.Run(this.DeathEffect.resourcePath, this.Owner.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			return base.OnStateEnter();
		}

		// Token: 0x04008AD9 RID: 35545
		public global::GameObjectRef DeathEffect;

		// Token: 0x04008ADA RID: 35546
		private NpcBarkComponent _barkComponent;
	}
}
