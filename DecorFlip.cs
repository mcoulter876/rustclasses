using System;
using UnityEngine;

// Token: 0x02000D6F RID: 3439
public class DecorFlip : global::DecorComponent
{
	// Token: 0x06006058 RID: 24664 RVA: 0x002234C8 File Offset: 0x002216C8
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		uint num = pos.Seed(global::World.Seed) + 4U;
		if (SeedRandom.Value(ref num) > 0.5f)
		{
			return;
		}
		switch (this.FlipAxis)
		{
		case global::DecorFlip.AxisType.X:
		case global::DecorFlip.AxisType.Z:
			rot = Quaternion.AngleAxis(180f, rot * Vector3.up) * rot;
			return;
		case global::DecorFlip.AxisType.Y:
			rot = Quaternion.AngleAxis(180f, rot * Vector3.forward) * rot;
			return;
		default:
			return;
		}
	}

	// Token: 0x04004F5F RID: 20319
	public global::DecorFlip.AxisType FlipAxis = global::DecorFlip.AxisType.Y;

	// Token: 0x02000D70 RID: 3440
	public enum AxisType
	{
		// Token: 0x04004F61 RID: 20321
		X,
		// Token: 0x04004F62 RID: 20322
		Y,
		// Token: 0x04004F63 RID: 20323
		Z
	}
}
