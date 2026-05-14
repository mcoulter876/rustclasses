using System;

// Token: 0x02000F00 RID: 3840
public class InstancedEntityComponent : global::PrefabAttribute, IClientComponent
{
	// Token: 0x060065F8 RID: 26104 RVA: 0x0024ABA8 File Offset: 0x00248DA8
	protected override Type GetIndexedType()
	{
		return typeof(global::InstancedEntityComponent);
	}

	// Token: 0x04005543 RID: 21827
	public bool HideInsideNetworkRange;
}
