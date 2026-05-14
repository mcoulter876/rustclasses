using System;

// Token: 0x02000C2C RID: 3116
public class ItemModConditionIsSleeping : global::ItemMod
{
	// Token: 0x06005B63 RID: 23395 RVA: 0x00205ED8 File Offset: 0x002040D8
	public override bool Passes(global::Item item)
	{
		global::BasePlayer ownerPlayer = item.GetOwnerPlayer();
		return !(ownerPlayer == null) && ownerPlayer.IsSleeping() == this.requiredState;
	}

	// Token: 0x04004981 RID: 18817
	public bool requiredState;
}
