using System;
using UnityEngine;

// Token: 0x02000818 RID: 2072
public class PoweredWaterPurifier : global::WaterPurifier
{
	// Token: 0x06004860 RID: 18528 RVA: 0x001AA498 File Offset: 0x001A8698
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06004861 RID: 18529 RVA: 0x001AA4A0 File Offset: 0x001A86A0
	protected override void SpawnStorageEnt(bool load)
	{
		if (load)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::LiquidContainer liquidContainer = baseEntity as global::LiquidContainer;
				if (liquidContainer != null)
				{
					this.purifiedWaterStorage = liquidContainer;
				}
			}
		}
		if (this.purifiedWaterStorage != null)
		{
			this.purifiedWaterStorage.SetConnectedTo(this);
			return;
		}
		this.purifiedWaterStorage = (global::GameManager.server.CreateEntity(this.storagePrefab.resourcePath, this.storagePrefabAnchor.position, this.storagePrefabAnchor.rotation, true) as global::LiquidContainer);
		this.purifiedWaterStorage.SetParent(this, true, false);
		this.purifiedWaterStorage.Spawn();
		this.purifiedWaterStorage.SetConnectedTo(this);
	}

	// Token: 0x06004862 RID: 18530 RVA: 0x001AA578 File Offset: 0x001A8778
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (base.HasDirtyWater() || base.HasPurifiedWater())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return true;
	}

	// Token: 0x06004863 RID: 18531 RVA: 0x001AA5B0 File Offset: 0x001A87B0
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (base.HasLiquidItem())
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved8) && !base.IsInvoking(new Action(this.ConvertWater)))
			{
				base.InvokeRandomized(new Action(this.ConvertWater), this.ConvertInterval, this.ConvertInterval, this.ConvertInterval * 0.1f);
				return;
			}
		}
		else if (base.IsInvoking(new Action(this.ConvertWater)))
		{
			base.CancelInvoke(new Action(this.ConvertWater));
		}
	}

	// Token: 0x06004864 RID: 18532 RVA: 0x001AA640 File Offset: 0x001A8840
	private void ConvertWater()
	{
		if (!base.HasDirtyWater())
		{
			return;
		}
		base.ConvertWater(this.ConvertInterval);
		this.dirtyWaterProcssed = 0f;
	}

	// Token: 0x06004865 RID: 18533 RVA: 0x001AA664 File Offset: 0x001A8864
	public override int ConsumptionAmount()
	{
		return this.PowerDrain;
	}

	// Token: 0x06004866 RID: 18534 RVA: 0x001AA66C File Offset: 0x001A886C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			if (old.HasFlag(global::BaseEntity.Flags.Reserved8) != next.HasFlag(global::BaseEntity.Flags.Reserved8))
			{
				if (next.HasFlag(global::BaseEntity.Flags.Reserved8))
				{
					if (!base.IsInvoking(new Action(this.ConvertWater)))
					{
						base.InvokeRandomized(new Action(this.ConvertWater), this.ConvertInterval, this.ConvertInterval, this.ConvertInterval * 0.1f);
					}
				}
				else if (base.IsInvoking(new Action(this.ConvertWater)))
				{
					base.CancelInvoke(new Action(this.ConvertWater));
				}
			}
			if (this.purifiedWaterStorage != null)
			{
				this.purifiedWaterStorage.SetFlag(global::BaseEntity.Flags.Reserved8, base.HasFlag(global::BaseEntity.Flags.Reserved8), false, true);
			}
		}
	}

	// Token: 0x040034C2 RID: 13506
	public float ConvertInterval = 5f;

	// Token: 0x040034C3 RID: 13507
	public int PowerDrain = 5;

	// Token: 0x040034C4 RID: 13508
	public Material PoweredMaterial;

	// Token: 0x040034C5 RID: 13509
	public Material UnpoweredMaterial;

	// Token: 0x040034C6 RID: 13510
	public MeshRenderer TargetRenderer;
}
