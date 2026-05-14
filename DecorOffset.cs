using System;
using UnityEngine;

// Token: 0x02000D71 RID: 3441
public class DecorOffset : global::DecorComponent
{
	// Token: 0x0600605A RID: 24666 RVA: 0x00223578 File Offset: 0x00221778
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		uint num = pos.Seed(global::World.Seed) + 1U;
		pos.x += scale.x * SeedRandom.Range(ref num, this.MinOffset.x, this.MaxOffset.x);
		pos.y += scale.y * SeedRandom.Range(ref num, this.MinOffset.y, this.MaxOffset.y);
		pos.z += scale.z * SeedRandom.Range(ref num, this.MinOffset.z, this.MaxOffset.z);
	}

	// Token: 0x04004F64 RID: 20324
	public Vector3 MinOffset = new Vector3(0f, 0f, 0f);

	// Token: 0x04004F65 RID: 20325
	public Vector3 MaxOffset = new Vector3(0f, 0f, 0f);
}
