using System;
using UnityEngine;

// Token: 0x02000D73 RID: 3443
public class DecorScale : global::DecorComponent
{
	// Token: 0x0600605E RID: 24670 RVA: 0x00223730 File Offset: 0x00221930
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		uint num = pos.Seed(global::World.Seed) + 3U;
		float t = SeedRandom.Value(ref num);
		scale.x *= Mathf.Lerp(this.MinScale.x, this.MaxScale.x, t);
		scale.y *= Mathf.Lerp(this.MinScale.y, this.MaxScale.y, t);
		scale.z *= Mathf.Lerp(this.MinScale.z, this.MaxScale.z, t);
	}

	// Token: 0x04004F68 RID: 20328
	public Vector3 MinScale = new Vector3(1f, 1f, 1f);

	// Token: 0x04004F69 RID: 20329
	public Vector3 MaxScale = new Vector3(2f, 2f, 2f);
}
