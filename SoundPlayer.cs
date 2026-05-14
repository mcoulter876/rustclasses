using System;
using UnityEngine;

// Token: 0x0200059E RID: 1438
public class SoundPlayer : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x04002AA5 RID: 10917
	public global::SoundDefinition soundDefinition;

	// Token: 0x04002AA6 RID: 10918
	public bool playImmediately = true;

	// Token: 0x04002AA7 RID: 10919
	public float minStartDelay;

	// Token: 0x04002AA8 RID: 10920
	public float maxStartDelay;

	// Token: 0x04002AA9 RID: 10921
	public bool debugRepeat;

	// Token: 0x04002AAA RID: 10922
	public bool pending;

	// Token: 0x04002AAB RID: 10923
	public Vector3 soundOffset = Vector3.zero;
}
