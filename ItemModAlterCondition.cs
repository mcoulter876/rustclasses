using System;

// Token: 0x02000C18 RID: 3096
public class ItemModAlterCondition : global::ItemMod
{
	// Token: 0x06005B30 RID: 23344 RVA: 0x00205650 File Offset: 0x00203850
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (item.amount < 1)
		{
			return;
		}
		if (this.conditionChange < 0f)
		{
			item.LoseCondition(this.conditionChange * -1f);
			return;
		}
		item.RepairCondition(this.conditionChange);
	}

	// Token: 0x0400494B RID: 18763
	public float conditionChange;
}
