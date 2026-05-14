using System;
using UnityEngine;

// Token: 0x020009BC RID: 2492
public class ModularVehicleShopFront : global::ShopFront
{
	// Token: 0x0600509C RID: 20636 RVA: 0x001D0BD4 File Offset: 0x001CEDD4
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.WithinUseDistance(player) && base.CanBeLooted(player);
	}

	// Token: 0x0600509D RID: 20637 RVA: 0x001D0BE8 File Offset: 0x001CEDE8
	public bool WithinUseDistance(global::BasePlayer player)
	{
		return base.Distance(player.eyes.position) <= this.maxUseDistance;
	}

	// Token: 0x04003E89 RID: 16009
	[SerializeField]
	public float maxUseDistance = 1.5f;
}
