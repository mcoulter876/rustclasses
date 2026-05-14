using System;
using UnityEngine;

// Token: 0x02000D77 RID: 3447
public class DecorTransform : global::DecorComponent
{
	// Token: 0x06006068 RID: 24680 RVA: 0x002238E4 File Offset: 0x00221AE4
	public override void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		pos += rot * Vector3.Scale(scale, this.Position);
		rot = Quaternion.Euler(this.Rotation) * rot;
		scale = Vector3.Scale(scale, this.Scale);
	}

	// Token: 0x04004F6A RID: 20330
	public Vector3 Position = new Vector3(0f, 0f, 0f);

	// Token: 0x04004F6B RID: 20331
	public Vector3 Rotation = new Vector3(0f, 0f, 0f);

	// Token: 0x04004F6C RID: 20332
	public Vector3 Scale = new Vector3(1f, 1f, 1f);
}
