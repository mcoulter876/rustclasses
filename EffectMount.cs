using System;
using UnityEngine;

// Token: 0x02000489 RID: 1161
public class EffectMount : global::EntityComponent<global::BaseEntity>, IClientComponent
{
	// Token: 0x04002554 RID: 9556
	public bool firstPerson;

	// Token: 0x04002555 RID: 9557
	public GameObject effectPrefab;

	// Token: 0x04002556 RID: 9558
	public GameObject spawnedEffect;

	// Token: 0x04002557 RID: 9559
	public GameObject mountBone;

	// Token: 0x04002558 RID: 9560
	public global::SoundDefinition onSoundDef;

	// Token: 0x04002559 RID: 9561
	public global::SoundDefinition offSoundDef;

	// Token: 0x0400255A RID: 9562
	public bool blockOffSoundWhenGettingDisabled;
}
