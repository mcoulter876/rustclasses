using System;
using UnityEngine;

// Token: 0x02000D72 RID: 3442
public class DecorRotate : global::DecorComponent
{
	// Token: 0x0600605C RID: 24668 RVA: 0x00223660 File Offset: 0x00221860
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		uint num = pos.Seed(global::World.Seed) + 2U;
		float x = SeedRandom.Range(ref num, this.MinRotation.x, this.MaxRotation.x);
		float y = SeedRandom.Range(ref num, this.MinRotation.y, this.MaxRotation.y);
		float z = SeedRandom.Range(ref num, this.MinRotation.z, this.MaxRotation.z);
		rot = Quaternion.Euler(x, y, z) * rot;
	}

	// Token: 0x04004F66 RID: 20326
	public Vector3 MinRotation = new Vector3(0f, -180f, 0f);

	// Token: 0x04004F67 RID: 20327
	public Vector3 MaxRotation = new Vector3(0f, 180f, 0f);
}
