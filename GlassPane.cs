using System;
using UnityEngine;

// Token: 0x020009AF RID: 2479
public class GlassPane : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x04003E5A RID: 15962
	public Renderer glassRendereer;

	// Token: 0x04003E5B RID: 15963
	[SerializeField]
	private global::BaseVehicleModule module;

	// Token: 0x04003E5C RID: 15964
	[SerializeField]
	private float showFullDamageAt = 0.75f;
}
