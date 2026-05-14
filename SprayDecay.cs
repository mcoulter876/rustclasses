using System;
using ConVar;
using UnityEngine;

// Token: 0x0200082C RID: 2092
public class SprayDecay : global::Decay
{
	// Token: 0x060048D4 RID: 18644 RVA: 0x001ABC14 File Offset: 0x001A9E14
	public override bool ShouldDecay(global::BaseEntity entity)
	{
		return true;
	}

	// Token: 0x060048D5 RID: 18645 RVA: 0x001ABC18 File Offset: 0x001A9E18
	public override float GetDecayDelay(global::BaseEntity entity)
	{
		return 0f;
	}

	// Token: 0x060048D6 RID: 18646 RVA: 0x001ABC20 File Offset: 0x001A9E20
	public override float GetDecayDuration(global::BaseEntity entity)
	{
		return Mathf.Max(ConVar.Global.SprayDuration, 1f);
	}
}
