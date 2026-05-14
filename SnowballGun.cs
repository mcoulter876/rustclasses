using System;

// Token: 0x0200041F RID: 1055
public class SnowballGun : global::BaseProjectile
{
	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x06003757 RID: 14167 RVA: 0x0015CD40 File Offset: 0x0015AF40
	public static global::ItemDefinition SnowballInventoryItem
	{
		get
		{
			if (global::SnowballGun._snowballInventoryItem == null)
			{
				global::SnowballGun._snowballInventoryItem = global::ItemManager.FindItemDefinition("snowball");
			}
			return global::SnowballGun._snowballInventoryItem;
		}
	}

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06003758 RID: 14168 RVA: 0x0015CD64 File Offset: 0x0015AF64
	public static global::ItemDefinition SnowballAmmoItem
	{
		get
		{
			if (global::SnowballGun._snowballAmmoItem == null)
			{
				global::SnowballGun._snowballAmmoItem = global::ItemManager.FindItemDefinition("ammo.snowballgun");
			}
			return global::SnowballGun._snowballAmmoItem;
		}
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x0015CD88 File Offset: 0x0015AF88
	public override bool TryReloadMagazine(global::IAmmoContainer ammoSource, int desiredAmount = -1)
	{
		desiredAmount = 1;
		if (!base.TryReload(ammoSource, desiredAmount, this.CanRefundAmmo))
		{
			return false;
		}
		base.SetAmmoCount(this.primaryMagazine.capacity);
		this.primaryMagazine.ammoType = this.OverrideProjectile;
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			ownerPlayer.inventory.ServerUpdate(0f);
		}
		return true;
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x0600375A RID: 14170 RVA: 0x0015CDFC File Offset: 0x0015AFFC
	protected override global::ItemDefinition PrimaryMagazineAmmo
	{
		get
		{
			if (!(this.OverrideProjectile != null))
			{
				return base.PrimaryMagazineAmmo;
			}
			return this.OverrideProjectile;
		}
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x0600375B RID: 14171 RVA: 0x0015CE1C File Offset: 0x0015B01C
	protected override bool CanRefundAmmo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04002349 RID: 9033
	public global::ItemDefinition OverrideProjectile;

	// Token: 0x0400234A RID: 9034
	private static global::ItemDefinition _snowballInventoryItem;

	// Token: 0x0400234B RID: 9035
	private static global::ItemDefinition _snowballAmmoItem;
}
