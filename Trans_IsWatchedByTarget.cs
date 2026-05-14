using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A0 RID: 6304
	[Serializable]
	public class Trans_IsWatchedByTarget : FSMTransitionBase
	{
		// Token: 0x06009189 RID: 37257 RVA: 0x0033C9EC File Offset: 0x0033ABEC
		protected override bool EvaluateInternal()
		{
			global::BaseEntity entity;
			SenseComponent.VisibilityStatus visibilityStatus;
			return base.Senses.FindTarget(out entity) && base.Senses.GetVisibilityStatus(entity, out visibilityStatus) && (this.wantsWatched ? (this.requireAiming ? visibilityStatus.timeAimedAt : visibilityStatus.timeWatched) : (this.requireAiming ? visibilityStatus.timeNotAimedAt : visibilityStatus.timeNotWatched)) > this.minTime;
		}

		// Token: 0x04008B6C RID: 35692
		public float minTime = 1.5f;

		// Token: 0x04008B6D RID: 35693
		public bool requireAiming = true;

		// Token: 0x04008B6E RID: 35694
		public bool wantsWatched = true;
	}
}
