using System;

// Token: 0x0200082D RID: 2093
public class Upkeep : global::PrefabAttribute
{
	// Token: 0x060048D8 RID: 18648 RVA: 0x001ABC3C File Offset: 0x001A9E3C
	protected override Type GetIndexedType()
	{
		return typeof(global::Upkeep);
	}

	// Token: 0x0400350E RID: 13582
	public float upkeepMultiplier = 1f;
}
