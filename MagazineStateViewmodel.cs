using System;
using UnityEngine;

// Token: 0x02001307 RID: 4871
public class MagazineStateViewmodel : MonoBehaviour, IClientComponent, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x040069B6 RID: 27062
	public Animator TargetAnimator;

	// Token: 0x040069B7 RID: 27063
	[Tooltip("This gameobject will be toggled active if the gun has > 1 bullet")]
	public GameObject ShellRoot;

	// Token: 0x040069B8 RID: 27064
	[Tooltip("Will set layer 1 to full weight if the gun has no ammo")]
	public bool EmptyAmmoLayer;

	// Token: 0x040069B9 RID: 27065
	[Tooltip("Will update a parameter called 'hasAmmo' on the vm animator")]
	public bool SetHasAmmoParam;
}
