using System;

// Token: 0x020005C5 RID: 1477
public abstract class ModelConditionTest : global::PrefabAttribute
{
	// Token: 0x06003F40 RID: 16192
	public abstract bool DoTest(global::BaseEntity ent);

	// Token: 0x06003F41 RID: 16193 RVA: 0x0017F770 File Offset: 0x0017D970
	protected override Type GetIndexedType()
	{
		return typeof(global::ModelConditionTest);
	}
}
