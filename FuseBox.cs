using System;

// Token: 0x02000A19 RID: 2585
public class FuseBox : global::IOEntity
{
	// Token: 0x06005279 RID: 21113 RVA: 0x001D8FB8 File Offset: 0x001D71B8
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		base.SetFlag(global::BaseEntity.Flags.On, this.IsPowered(), false, true);
	}
}
