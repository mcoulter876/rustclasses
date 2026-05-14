using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000588 RID: 1416
public class MusicZone : MonoBehaviour, IClientComponent
{
	// Token: 0x04002A21 RID: 10785
	public List<global::MusicTheme> themes;

	// Token: 0x04002A22 RID: 10786
	public float priority;

	// Token: 0x04002A23 RID: 10787
	public bool suppressAutomaticMusic;

	// Token: 0x04002A24 RID: 10788
	public bool startOnEnter;
}
