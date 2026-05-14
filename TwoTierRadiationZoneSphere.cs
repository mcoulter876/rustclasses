using System;
using UnityEngine;

// Token: 0x02000BA7 RID: 2983
public class TwoTierRadiationZoneSphere : global::TwoTierRadiationZone
{
	// Token: 0x0600591E RID: 22814 RVA: 0x001F83BC File Offset: 0x001F65BC
	public override void Apply(float inner, float outer)
	{
		base.Apply(inner, outer);
		this.Inner.radius = inner;
		this.Outer.radius = outer;
	}

	// Token: 0x040046B2 RID: 18098
	public SphereCollider Inner;

	// Token: 0x040046B3 RID: 18099
	public SphereCollider Outer;
}
