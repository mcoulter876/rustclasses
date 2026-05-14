using System;
using UnityEngine;

// Token: 0x02000377 RID: 887
public class SirenLight : global::IOEntity
{
	// Token: 0x0600351A RID: 13594 RVA: 0x00151ED4 File Offset: 0x001500D4
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x04001FA3 RID: 8099
	public global::EmissionToggle toggler;

	// Token: 0x04001FA4 RID: 8100
	public GameObject lightObj;

	// Token: 0x04001FA5 RID: 8101
	public float speed;
}
