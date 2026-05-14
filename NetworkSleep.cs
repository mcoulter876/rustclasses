using System;
using UnityEngine;

// Token: 0x02001263 RID: 4707
public class NetworkSleep : MonoBehaviour
{
	// Token: 0x040067F2 RID: 26610
	public static int totalBehavioursDisabled;

	// Token: 0x040067F3 RID: 26611
	public static int totalCollidersDisabled;

	// Token: 0x040067F4 RID: 26612
	public Behaviour[] behaviours;

	// Token: 0x040067F5 RID: 26613
	public Collider[] colliders;

	// Token: 0x040067F6 RID: 26614
	internal int BehavioursDisabled;

	// Token: 0x040067F7 RID: 26615
	internal int CollidersDisabled;
}
