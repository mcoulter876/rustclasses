using System;
using UnityEngine.Audio;

// Token: 0x0200057A RID: 1402
public class MixerSnapshotManager : SingletonComponent<global::MixerSnapshotManager>, IClientComponent
{
	// Token: 0x040029BA RID: 10682
	public AudioMixerSnapshot defaultSnapshot;

	// Token: 0x040029BB RID: 10683
	public AudioMixerSnapshot underwaterSnapshot;

	// Token: 0x040029BC RID: 10684
	public AudioMixerSnapshot loadingSnapshot;

	// Token: 0x040029BD RID: 10685
	public AudioMixerSnapshot woundedSnapshot;

	// Token: 0x040029BE RID: 10686
	public AudioMixerSnapshot cctvSnapshot;

	// Token: 0x040029BF RID: 10687
	public AudioMixerSnapshot fadeToBlackSnapshot;

	// Token: 0x040029C0 RID: 10688
	public global::SoundDefinition underwaterInSound;

	// Token: 0x040029C1 RID: 10689
	public global::SoundDefinition underwaterOutSound;

	// Token: 0x040029C2 RID: 10690
	public AudioMixerSnapshot recordingSnapshot;

	// Token: 0x040029C3 RID: 10691
	public global::SoundDefinition woundedLoop;

	// Token: 0x040029C4 RID: 10692
	private global::Sound woundedLoopSound;

	// Token: 0x040029C5 RID: 10693
	public global::SoundDefinition cctvModeLoopDef;

	// Token: 0x040029C6 RID: 10694
	private global::Sound cctvModeLoop;

	// Token: 0x040029C7 RID: 10695
	public global::SoundDefinition cctvModeStartDef;

	// Token: 0x040029C8 RID: 10696
	public global::SoundDefinition cctvModeStopDef;

	// Token: 0x040029C9 RID: 10697
	public AudioMixerSnapshot predatorNearbySnapshot;

	// Token: 0x040029CA RID: 10698
	public float deafness;
}
