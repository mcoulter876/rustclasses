using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187F RID: 6271
	public class Trans_IsTargetLkpInOurZone : FSMTransitionBase
	{
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060090E8 RID: 37096 RVA: 0x003376B8 File Offset: 0x003358B8
		private NpcZoneComponent NpcZoneComponent
		{
			get
			{
				NpcZoneComponent result;
				if ((result = this._npcZoneComponent) == null)
				{
					result = (this._npcZoneComponent = this.Owner.GetComponent<NpcZoneComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060090E9 RID: 37097 RVA: 0x003376E4 File Offset: 0x003358E4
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

		// Token: 0x060090EA RID: 37098 RVA: 0x00337710 File Offset: 0x00335910
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetLkpInOurZone", 0))
			{
				Vector3 point;
				if (!base.Senses.FindTargetLKP(out point, false, false, true))
				{
					result = false;
				}
				else if (this.NpcZoneComponent.IsPointInsideZone(point))
				{
					result = true;
				}
				else
				{
					this.BarkComponent.PlayVoicelineFromCategory(ENPCVoicelineCategory.Hold, null);
					result = false;
				}
			}
			return result;
		}

		// Token: 0x04008ACB RID: 35531
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008ACC RID: 35532
		private NpcBarkComponent _barkComponent;
	}
}
