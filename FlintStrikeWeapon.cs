using System;
using UnityEngine;

// Token: 0x020007B8 RID: 1976
public class FlintStrikeWeapon : global::BaseProjectile
{
	// Token: 0x06004628 RID: 17960 RVA: 0x0019F5B0 File Offset: 0x0019D7B0
	public override global::RecoilProperties GetRecoil()
	{
		return this.strikeRecoil;
	}

	// Token: 0x0400332B RID: 13099
	public float successFraction = 0.5f;

	// Token: 0x0400332C RID: 13100
	[Tooltip("By how much do we increase the chance of firing after each failed strike")]
	public float successIncrease = 0.075f;

	// Token: 0x0400332D RID: 13101
	public global::RecoilProperties strikeRecoil;
}
