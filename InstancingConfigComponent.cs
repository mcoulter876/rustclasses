using System;

// Token: 0x02000F03 RID: 3843
public class InstancingConfigComponent : global::PrefabAttribute, IClientComponent
{
	// Token: 0x060065FD RID: 26109 RVA: 0x0024ABD8 File Offset: 0x00248DD8
	protected override Type GetIndexedType()
	{
		return typeof(global::InstancingConfigComponent);
	}

	// Token: 0x0400554F RID: 21839
	public bool DisableInstancing;
}
