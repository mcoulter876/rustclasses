using System;
using UnityEngine;

// Token: 0x02000812 RID: 2066
public class BoxStorage : global::StorageContainer
{
	// Token: 0x06004842 RID: 18498 RVA: 0x001AA028 File Offset: 0x001A8228
	public override Vector3 GetDropPosition()
	{
		return base.ClosestPoint(base.GetDropPosition() + base.LastAttackedDir * 10f);
	}

	// Token: 0x06004843 RID: 18499 RVA: 0x001AA04C File Offset: 0x001A824C
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06004844 RID: 18500 RVA: 0x001AA050 File Offset: 0x001A8250
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.children.Count != 0)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasAttachment, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x040034BD RID: 13501
	public global::Hopper.MountType HopperMountType;
}
