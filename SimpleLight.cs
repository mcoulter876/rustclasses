using System;
using UnityEngine;

// Token: 0x02000A1E RID: 2590
public class SimpleLight : global::IOEntity
{
	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x06005284 RID: 21124 RVA: 0x001D9174 File Offset: 0x001D7374
	public override bool VisibilityPassesThroughParent
	{
		get
		{
			return this.visibilityPassesThroughParent;
		}
	}

	// Token: 0x06005285 RID: 21125 RVA: 0x001D917C File Offset: 0x001D737C
	public override int ConsumptionAmount()
	{
		return this.powerConsumption;
	}

	// Token: 0x06005286 RID: 21126 RVA: 0x001D9184 File Offset: 0x001D7384
	public override void ResetIOState()
	{
		base.ResetIOState();
		if (base.IsOn())
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x06005287 RID: 21127 RVA: 0x001D91A4 File Offset: 0x001D73A4
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		bool flag = base.IsOn();
		bool flag2 = this.IsPowered();
		if (flag != flag2)
		{
			base.SetFlag(global::BaseEntity.Flags.On, flag2, false, false);
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x04004083 RID: 16515
	public bool visibilityPassesThroughParent;

	// Token: 0x04004084 RID: 16516
	[SerializeField]
	private int powerConsumption = 1;
}
