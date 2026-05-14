using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001876 RID: 6262
	public class Trans_Bark : FSMTransitionBase
	{
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060090D2 RID: 37074 RVA: 0x003371AC File Offset: 0x003353AC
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

		// Token: 0x060090D3 RID: 37075 RVA: 0x003371D8 File Offset: 0x003353D8
		protected override bool EvaluateInternal()
		{
			return true;
		}

		// Token: 0x060090D4 RID: 37076 RVA: 0x003371DC File Offset: 0x003353DC
		public override void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
			this.BarkComponent.PlayVoicelineFromCategory(this.category, null);
		}

		// Token: 0x04008AC1 RID: 35521
		public ENPCVoicelineCategory category;

		// Token: 0x04008AC2 RID: 35522
		private NpcBarkComponent _barkComponent;
	}
}
