using System;
using UnityEngine;

// Token: 0x020007C8 RID: 1992
public class Speargun : global::CrossbowWeapon
{
	// Token: 0x0600464D RID: 17997 RVA: 0x0019FC20 File Offset: 0x0019DE20
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x0019FC24 File Offset: 0x0019DE24
	protected override bool VerifyClientAttack(global::BasePlayer player)
	{
		return player.WaterFactor() >= 1f && base.VerifyClientAttack(player);
	}

	// Token: 0x0600464F RID: 17999 RVA: 0x0019FC3C File Offset: 0x0019DE3C
	public override bool CanBeUsedInWater()
	{
		return true;
	}

	// Token: 0x04003367 RID: 13159
	public GameObject worldAmmoModel;
}
