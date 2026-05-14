using System;
using UnityEngine;

// Token: 0x020003AD RID: 941
[CreateAssetMenu(menuName = "Rust/Slot Machine Payouts")]
public class SlotMachinePayoutSettings : ScriptableObject
{
	// Token: 0x040020D0 RID: 8400
	public global::ItemAmount SpinCost;

	// Token: 0x040020D1 RID: 8401
	public global::SlotMachinePayoutSettings.PayoutInfo[] Payouts;

	// Token: 0x040020D2 RID: 8402
	public int[] VirtualFaces = new int[16];

	// Token: 0x040020D3 RID: 8403
	public global::SlotMachinePayoutSettings.IndividualPayouts[] FacePayouts = new global::SlotMachinePayoutSettings.IndividualPayouts[0];

	// Token: 0x040020D4 RID: 8404
	public int TotalStops;

	// Token: 0x040020D5 RID: 8405
	public global::GameObjectRef DefaultWinEffect;

	// Token: 0x020003AE RID: 942
	[Serializable]
	public struct PayoutInfo
	{
		// Token: 0x040020D6 RID: 8406
		public global::ItemAmount Item;

		// Token: 0x040020D7 RID: 8407
		[Range(0f, 15f)]
		public int Result1;

		// Token: 0x040020D8 RID: 8408
		[Range(0f, 15f)]
		public int Result2;

		// Token: 0x040020D9 RID: 8409
		[Range(0f, 15f)]
		public int Result3;

		// Token: 0x040020DA RID: 8410
		public global::GameObjectRef OverrideWinEffect;
	}

	// Token: 0x020003AF RID: 943
	[Serializable]
	public struct IndividualPayouts
	{
		// Token: 0x040020DB RID: 8411
		public global::ItemAmount Item;

		// Token: 0x040020DC RID: 8412
		[Range(0f, 15f)]
		public int Result;
	}
}
