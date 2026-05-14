using System;

// Token: 0x020007B4 RID: 1972
public class BlowPipeWeapon : global::BaseProjectile
{
	// Token: 0x0600461B RID: 17947 RVA: 0x0019F480 File Offset: 0x0019D680
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x0600461C RID: 17948 RVA: 0x0019F484 File Offset: 0x0019D684
	public override void DidAttackServerside()
	{
		base.SendNetworkUpdateImmediate();
	}
}
