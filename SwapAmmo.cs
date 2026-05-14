using System;
using UnityEngine;

// Token: 0x02001317 RID: 4887
public class SwapAmmo : MonoBehaviour, global::IViewmodelComponent, global::IAnimationEventReceiver
{
	// Token: 0x040069FA RID: 27130
	public global::SwapAmmo.AmmoSetup[] Setups;

	// Token: 0x040069FB RID: 27131
	public bool EventDriven;

	// Token: 0x02001318 RID: 4888
	[Serializable]
	public class AmmoSetup
	{
		// Token: 0x040069FC RID: 27132
		public global::ItemDefinition TargetAmmo;

		// Token: 0x040069FD RID: 27133
		public GameObject[] Roots;
	}
}
