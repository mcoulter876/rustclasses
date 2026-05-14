using System;

// Token: 0x020007B7 RID: 1975
public class CrossbowWeapon : global::BaseProjectile
{
	// Token: 0x06004625 RID: 17957 RVA: 0x0019F59C File Offset: 0x0019D79C
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x06004626 RID: 17958 RVA: 0x0019F5A0 File Offset: 0x0019D7A0
	public override void DidAttackServerside()
	{
		base.SendNetworkUpdateImmediate();
	}
}
