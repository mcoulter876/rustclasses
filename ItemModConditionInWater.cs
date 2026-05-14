using System;

// Token: 0x02000C2B RID: 3115
public class ItemModConditionInWater : global::ItemMod
{
	// Token: 0x06005B61 RID: 23393 RVA: 0x00205EA0 File Offset: 0x002040A0
	public override bool Passes(global::Item item)
	{
		global::BasePlayer ownerPlayer = item.GetOwnerPlayer();
		return !(ownerPlayer == null) && ownerPlayer.IsHeadUnderwater() == this.requiredState;
	}

	// Token: 0x04004980 RID: 18816
	public bool requiredState;
}
