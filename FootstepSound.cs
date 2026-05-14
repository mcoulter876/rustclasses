using System;
using UnityEngine;

// Token: 0x02000575 RID: 1397
public class FootstepSound : MonoBehaviour, IClientComponent
{
	// Token: 0x04002992 RID: 10642
	public global::SoundDefinition lightSound;

	// Token: 0x04002993 RID: 10643
	public global::SoundDefinition medSound;

	// Token: 0x04002994 RID: 10644
	public global::SoundDefinition hardSound;

	// Token: 0x04002995 RID: 10645
	private const float panAmount = 0.05f;

	// Token: 0x02000576 RID: 1398
	public enum Hardness
	{
		// Token: 0x04002997 RID: 10647
		Light = 1,
		// Token: 0x04002998 RID: 10648
		Medium,
		// Token: 0x04002999 RID: 10649
		Hard
	}
}
