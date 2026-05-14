using System;
using UnityEngine;

// Token: 0x02000BBD RID: 3005
public class WearableHolsterOffset : MonoBehaviour
{
	// Token: 0x0400473D RID: 18237
	public global::WearableHolsterOffset.offsetInfo[] Offsets;

	// Token: 0x02000BBE RID: 3006
	[Serializable]
	public class offsetInfo
	{
		// Token: 0x0400473E RID: 18238
		public global::HeldEntity.HolsterInfo.HolsterSlot type;

		// Token: 0x0400473F RID: 18239
		public Vector3 offset;

		// Token: 0x04004740 RID: 18240
		public Vector3 rotationOffset;

		// Token: 0x04004741 RID: 18241
		public int priority;

		// Token: 0x04004742 RID: 18242
		public Vector3 rightBackpackSlotOffset;

		// Token: 0x04004743 RID: 18243
		public Vector3 rightBackpackSlotRotationOffset;

		// Token: 0x04004744 RID: 18244
		public global::WearableHolsterOffset.offsetInfo.OverrideBone overrideBone;

		// Token: 0x02000BBF RID: 3007
		public enum OverrideBone
		{
			// Token: 0x04004746 RID: 18246
			None,
			// Token: 0x04004747 RID: 18247
			Spine4
		}
	}
}
