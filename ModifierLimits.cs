using System;
using System.Collections.Generic;

// Token: 0x020008D1 RID: 2257
[Serializable]
public class ModifierLimits
{
	// Token: 0x0400389A RID: 14490
	public global::Modifier.ModifierType type;

	// Token: 0x0400389B RID: 14491
	public float minValue;

	// Token: 0x0400389C RID: 14492
	public float maxValue;

	// Token: 0x0400389D RID: 14493
	public List<global::ModifierLimit> limits;
}
