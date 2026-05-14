using System;
using UnityEngine;

// Token: 0x02000CDB RID: 3291
public class HarborCraneSounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04004CB4 RID: 19636
	public global::HarborCrane crane;

	// Token: 0x04004CB5 RID: 19637
	public global::SoundDefinition rootRotationLoopDef;

	// Token: 0x04004CB6 RID: 19638
	public global::SoundDefinition rootRotationStartDef;

	// Token: 0x04004CB7 RID: 19639
	public global::SoundDefinition rootRotationStopDef;

	// Token: 0x04004CB8 RID: 19640
	public global::SoundDefinition armRotationLoopDef;

	// Token: 0x04004CB9 RID: 19641
	public global::SoundDefinition armRotationStartDef;

	// Token: 0x04004CBA RID: 19642
	public global::SoundDefinition armRotationStopDef;

	// Token: 0x04004CBB RID: 19643
	public Transform grabSoundPosition;

	// Token: 0x04004CBC RID: 19644
	public global::SoundDefinition grabMoveLoopDef;

	// Token: 0x04004CBD RID: 19645
	public global::SoundDefinition grabMoveStartDef;

	// Token: 0x04004CBE RID: 19646
	public global::SoundDefinition grabMoveStopDef;
}
