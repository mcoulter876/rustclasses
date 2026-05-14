using System;
using UnityEngine;

// Token: 0x02000BA6 RID: 2982
public class TwoTierRadiationZoneBox : global::TwoTierRadiationZone
{
	// Token: 0x0600591C RID: 22812 RVA: 0x001F8354 File Offset: 0x001F6554
	public override void Apply(Bounds inner, Bounds outer)
	{
		base.Apply(inner, outer);
		this.Inner.center = inner.center;
		this.Inner.size = inner.size;
		this.Outer.center = outer.center;
		this.Outer.size = outer.size;
	}

	// Token: 0x040046B0 RID: 18096
	public BoxCollider Inner;

	// Token: 0x040046B1 RID: 18097
	public BoxCollider Outer;
}
