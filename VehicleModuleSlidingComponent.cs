using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001821 RID: 6177
	[Serializable]
	public class VehicleModuleSlidingComponent
	{
		// Token: 0x06008F46 RID: 36678 RVA: 0x0032DD30 File Offset: 0x0032BF30
		public bool WantsOpenPos(global::BaseEntity parentEntity)
		{
			return parentEntity.HasFlag(this.flag_SliderOpen);
		}

		// Token: 0x06008F47 RID: 36679 RVA: 0x0032DD40 File Offset: 0x0032BF40
		public void Use(global::BaseVehicleModule parentModule)
		{
			parentModule.SetFlag(this.flag_SliderOpen, !this.WantsOpenPos(parentModule), false, true);
		}

		// Token: 0x06008F48 RID: 36680 RVA: 0x0032DD5C File Offset: 0x0032BF5C
		public void ServerUpdateTick(global::BaseVehicleModule parentModule)
		{
			this.CheckPosition(parentModule, Time.fixedDeltaTime);
		}

		// Token: 0x06008F49 RID: 36681 RVA: 0x0032DD6C File Offset: 0x0032BF6C
		private void CheckPosition(global::BaseEntity parentEntity, float dt)
		{
			bool flag = this.WantsOpenPos(parentEntity);
			if (flag && this.positionPercent == 1f)
			{
				return;
			}
			if (!flag && this.positionPercent == 0f)
			{
				return;
			}
			float num = flag ? (dt / this.moveTime) : (-(dt / this.moveTime));
			this.positionPercent = Mathf.Clamp01(this.positionPercent + num);
			foreach (VehicleModuleSlidingComponent.SlidingPart slidingPart in this.slidingParts)
			{
				if (!(slidingPart.transform == null))
				{
					slidingPart.transform.localPosition = Vector3.Lerp(slidingPart.closedPosition, slidingPart.openPosition, this.positionPercent);
				}
			}
		}

		// Token: 0x04008928 RID: 35112
		public string interactionColliderName = "MyCollider";

		// Token: 0x04008929 RID: 35113
		public global::BaseEntity.Flags flag_SliderOpen = global::BaseEntity.Flags.Reserved3;

		// Token: 0x0400892A RID: 35114
		public float moveTime = 1f;

		// Token: 0x0400892B RID: 35115
		public VehicleModuleSlidingComponent.SlidingPart[] slidingParts;

		// Token: 0x0400892C RID: 35116
		public global::SoundDefinition openSoundDef;

		// Token: 0x0400892D RID: 35117
		public global::SoundDefinition closeSoundDef;

		// Token: 0x0400892E RID: 35118
		private float positionPercent;

		// Token: 0x02001822 RID: 6178
		[Serializable]
		public class SlidingPart
		{
			// Token: 0x0400892F RID: 35119
			public Transform transform;

			// Token: 0x04008930 RID: 35120
			public Vector3 openPosition;

			// Token: 0x04008931 RID: 35121
			public Vector3 closedPosition;
		}
	}
}
