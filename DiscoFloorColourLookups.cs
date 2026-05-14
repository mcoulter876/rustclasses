using System;
using UnityEngine;

// Token: 0x0200079B RID: 1947
public class DiscoFloorColourLookups : global::PrefabAttribute, IClientComponent
{
	// Token: 0x06004573 RID: 17779 RVA: 0x0019CA20 File Offset: 0x0019AC20
	protected override Type GetIndexedType()
	{
		return typeof(global::DiscoFloorColourLookups);
	}

	// Token: 0x0400328E RID: 12942
	public float[] InOutLookup;

	// Token: 0x0400328F RID: 12943
	public float[] RadialLookup;

	// Token: 0x04003290 RID: 12944
	public float[] RippleLookup;

	// Token: 0x04003291 RID: 12945
	public float[] CheckerLookup;

	// Token: 0x04003292 RID: 12946
	public float[] BlockLookup;

	// Token: 0x04003293 RID: 12947
	public Gradient[] ColourGradients;
}
