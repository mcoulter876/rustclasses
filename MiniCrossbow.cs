using System;
using System.Collections.Generic;

// Token: 0x020004A3 RID: 1187
public class MiniCrossbow : global::BaseProjectile
{
	// Token: 0x060039B2 RID: 14770 RVA: 0x00166954 File Offset: 0x00164B54
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x060039B3 RID: 14771 RVA: 0x00166958 File Offset: 0x00164B58
	public override void DidAttackServerside()
	{
		base.DidAttackServerside();
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x040025DC RID: 9692
	public List<global::LODGroupRenderers> ArrowRenderers;
}
