using System;
using UnityEngine;

// Token: 0x020005E2 RID: 1506
public class SocketMod_AngleCheck : global::SocketMod
{
	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x06003F98 RID: 16280 RVA: 0x00180B54 File Offset: 0x0017ED54
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::ConstructionErrors.InvalidAngle;
		}
	}

	// Token: 0x06003F99 RID: 16281 RVA: 0x00180B5C File Offset: 0x0017ED5C
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 point = this.usePlacementNormal ? Vector3.forward : Vector3.up;
		float num = this.worldNormal.DotDegrees(place.rotation * point);
		if (!this.usePlacementNormal)
		{
			return num < this.withinDegrees;
		}
		return num >= this.withinDegrees;
	}

	// Token: 0x04002C03 RID: 11267
	public bool wantsAngle = true;

	// Token: 0x04002C04 RID: 11268
	public Vector3 worldNormal = Vector3.up;

	// Token: 0x04002C05 RID: 11269
	public float withinDegrees = 45f;

	// Token: 0x04002C06 RID: 11270
	public bool usePlacementNormal;
}
