using System;
using Facepunch.BurstCloth;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000BC5 RID: 3013
public class WearableNotifyTrophyMounted : global::WearableNotify
{
	// Token: 0x04004753 RID: 18259
	public UnityEvent OnMounted = new UnityEvent();

	// Token: 0x04004754 RID: 18260
	public Renderer[] EmissionToggles;

	// Token: 0x04004755 RID: 18261
	public BurstCloth[] BurstCloths;
}
