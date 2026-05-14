using System;

// Token: 0x02000C65 RID: 3173
public class ItemModSwitchFlag : global::ItemMod
{
	// Token: 0x06005C12 RID: 23570 RVA: 0x00209820 File Offset: 0x00207A20
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (item.amount < 1)
		{
			return;
		}
		if (item.HasFlag(this.flag) == this.state)
		{
			return;
		}
		item.SetFlag(this.flag, this.state);
		item.MarkDirty();
	}

	// Token: 0x04004A52 RID: 19026
	public global::Item.Flag flag;

	// Token: 0x04004A53 RID: 19027
	public bool state;
}
