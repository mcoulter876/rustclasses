using System;
using ConVar;
using Rust;

// Token: 0x02000B1C RID: 2844
public class PrefabWeight : global::PrefabAttribute
{
	// Token: 0x06005650 RID: 22096 RVA: 0x001EA7C8 File Offset: 0x001E89C8
	protected override Type GetIndexedType()
	{
		return typeof(global::PrefabWeight);
	}

	// Token: 0x06005651 RID: 22097 RVA: 0x001EA7D4 File Offset: 0x001E89D4
	public bool IsActiveInEra()
	{
		return this.Era == Era.None || this.Era == ConVar.Server.Era;
	}

	// Token: 0x04004484 RID: 17540
	public float Scale = 1f;

	// Token: 0x04004485 RID: 17541
	public Era Era;
}
