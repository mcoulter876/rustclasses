using System;
using UnityEngine;

// Token: 0x020008D5 RID: 2261
public class ExcavatorEffects : MonoBehaviour
{
	// Token: 0x040038E3 RID: 14563
	public static global::ExcavatorEffects instance;

	// Token: 0x040038E4 RID: 14564
	public global::ParticleSystemContainer[] miningParticles;

	// Token: 0x040038E5 RID: 14565
	public global::SoundPlayer[] miningSounds;

	// Token: 0x040038E6 RID: 14566
	public global::SoundFollowCollider[] beltSounds;

	// Token: 0x040038E7 RID: 14567
	public global::SoundPlayer[] miningStartSounds;

	// Token: 0x040038E8 RID: 14568
	public GameObject[] ambientMetalRattles;

	// Token: 0x040038E9 RID: 14569
	public bool wasMining;
}
