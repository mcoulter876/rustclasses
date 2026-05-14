using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001853 RID: 6227
	[Serializable]
	public class State_LandOrSwimAttack : State_Attack
	{
		// Token: 0x06009025 RID: 36901 RVA: 0x00332DE0 File Offset: 0x00330FE0
		protected override global::RootMotionData GetAnimation()
		{
			if (global::WaterLevel.GetWaterDepth(this.Owner.transform.position, false, false, null) > 0f)
			{
				return this.swimAttack;
			}
			return this.Animation;
		}

		// Token: 0x04008A45 RID: 35397
		public global::RootMotionData swimAttack;
	}
}
