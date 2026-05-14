using System;

// Token: 0x02000493 RID: 1171
public class BeeTriggerHurt : global::TriggerHurtEx
{
	// Token: 0x0600397B RID: 14715 RVA: 0x00165A14 File Offset: 0x00163C14
	protected override void ModifyHit(global::HitInfo info)
	{
		base.ModifyHit(info);
		if (info.Initiator != null && info.Initiator.OwnerID != 0UL)
		{
			info.Initiator = global::BasePlayer.FindByID(info.Initiator.OwnerID);
			info.WeaponPrefab = global::GameManager.server.FindPrefab(this.BeeGrenadePrefab.resourcePath).GetComponent<global::BaseEntity>();
		}
	}

	// Token: 0x04002576 RID: 9590
	public global::GameObjectRef BeeGrenadePrefab;
}
