using System;
using UnityEngine;

// Token: 0x020005C3 RID: 1475
public class DecayPoint : global::PrefabAttribute
{
	// Token: 0x06003F38 RID: 16184 RVA: 0x0017F4E0 File Offset: 0x0017D6E0
	public bool IsOccupied(global::BaseEntity entity)
	{
		return entity.IsOccupied(this.socket);
	}

	// Token: 0x06003F39 RID: 16185 RVA: 0x0017F4F0 File Offset: 0x0017D6F0
	protected override Type GetIndexedType()
	{
		return typeof(global::DecayPoint);
	}

	// Token: 0x04002B98 RID: 11160
	[Tooltip("If this point is occupied this will take this % off the power of the decay")]
	public float protection = 0.25f;

	// Token: 0x04002B99 RID: 11161
	public global::Socket_Base socket;
}
