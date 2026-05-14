using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001883 RID: 6275
	[Serializable]
	public class State_PatrolIdle : FSMStateBase
	{
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x060090FC RID: 37116 RVA: 0x0033804C File Offset: 0x0033624C
		private global::NPCHumanoidAnimController ClientAnim
		{
			get
			{
				global::NPCHumanoidAnimController result;
				if ((result = this._clientAnim) == null)
				{
					result = (this._clientAnim = this.Owner.GetComponentInChildren<global::NPCHumanoidAnimController>());
				}
				return result;
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x060090FD RID: 37117 RVA: 0x00338078 File Offset: 0x00336278
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x060090FE RID: 37118 RVA: 0x003380A4 File Offset: 0x003362A4
		public override EFSMStateStatus OnStateEnter()
		{
			this.ClientAnim.IsRelaxed = true;
			this.ClientAnim.IsAiming = false;
			this.Shooting.AllowShooting = false;
			base.Agent.overrideDirection = new Vector3?(this.Owner.transform.forward);
			return base.OnStateEnter();
		}

		// Token: 0x060090FF RID: 37119 RVA: 0x003380FC File Offset: 0x003362FC
		public override void OnStateExit()
		{
			this.ClientAnim.IsRelaxed = false;
			this.ClientAnim.IsAiming = true;
			this.Shooting.AllowShooting = true;
			base.Agent.overrideDirection = null;
			base.OnStateExit();
		}

		// Token: 0x04008AD7 RID: 35543
		private global::NPCHumanoidAnimController _clientAnim;

		// Token: 0x04008AD8 RID: 35544
		private NpcShootingComponent _shooting;
	}
}
