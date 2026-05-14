using System;

// Token: 0x020007BE RID: 1982
public interface ITurretNotify
{
	// Token: 0x06004634 RID: 17972
	void WarmupTick(bool wantsShoot);

	// Token: 0x06004635 RID: 17973
	bool CanShoot();

	// Token: 0x06004636 RID: 17974
	void OnAddedRemovedToTurret(bool added);
}
