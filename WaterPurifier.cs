using System;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000823 RID: 2083
public class WaterPurifier : global::LiquidContainer
{
	// Token: 0x0600489A RID: 18586 RVA: 0x001AB160 File Offset: 0x001A9360
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnStorageEnt(false);
		}
	}

	// Token: 0x0600489B RID: 18587 RVA: 0x001AB178 File Offset: 0x001A9378
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.SpawnStorageEnt(true);
	}

	// Token: 0x0600489C RID: 18588 RVA: 0x001AB188 File Offset: 0x001A9388
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.purifiedWaterStorage != null)
		{
			this.purifiedWaterStorage.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600489D RID: 18589 RVA: 0x001AB1AC File Offset: 0x001A93AC
	protected virtual void SpawnStorageEnt(bool load)
	{
		if (load)
		{
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (parentEntity)
			{
				foreach (global::BaseEntity baseEntity in parentEntity.children)
				{
					if (baseEntity != this)
					{
						global::LiquidContainer liquidContainer = baseEntity as global::LiquidContainer;
						if (liquidContainer != null)
						{
							this.purifiedWaterStorage = liquidContainer;
							break;
						}
					}
				}
			}
		}
		if (this.purifiedWaterStorage != null)
		{
			this.purifiedWaterStorage.SetConnectedTo(this);
			return;
		}
		this.purifiedWaterStorage = (global::GameManager.server.CreateEntity(this.storagePrefab.resourcePath, this.storagePrefabAnchor.localPosition, this.storagePrefabAnchor.localRotation, true) as global::LiquidContainer);
		this.purifiedWaterStorage.SetParent(base.GetParentEntity(), false, false);
		this.purifiedWaterStorage.Spawn();
		this.purifiedWaterStorage.SetConnectedTo(this);
	}

	// Token: 0x0600489E RID: 18590 RVA: 0x001AB2A4 File Offset: 0x001A94A4
	internal override void OnParentRemoved()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x0600489F RID: 18591 RVA: 0x001AB2B0 File Offset: 0x001A94B0
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (!this.purifiedWaterStorage.IsDestroyed)
		{
			this.purifiedWaterStorage.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x060048A0 RID: 18592 RVA: 0x001AB2D4 File Offset: 0x001A94D4
	public void ParentTemperatureUpdate(float temp)
	{
	}

	// Token: 0x060048A1 RID: 18593 RVA: 0x001AB2D8 File Offset: 0x001A94D8
	public void CheckCoolDown()
	{
		if (!base.GetParentEntity() || !base.GetParentEntity().IsOn() || !this.HasDirtyWater())
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			base.CancelInvoke(new Action(this.CheckCoolDown));
		}
	}

	// Token: 0x060048A2 RID: 18594 RVA: 0x001AB328 File Offset: 0x001A9528
	public bool HasDirtyWater()
	{
		global::Item slot = base.inventory.GetSlot(0);
		return slot != null && slot.info.itemType == global::ItemContainer.ContentsType.Liquid && slot.amount > 0;
	}

	// Token: 0x060048A3 RID: 18595 RVA: 0x001AB360 File Offset: 0x001A9560
	public bool HasPurifiedWater()
	{
		if (this.purifiedWaterStorage == null || this.purifiedWaterStorage.inventory == null)
		{
			return false;
		}
		global::Item slot = this.purifiedWaterStorage.inventory.GetSlot(0);
		return slot != null && slot.info.itemType == global::ItemContainer.ContentsType.Liquid && slot.amount > 0;
	}

	// Token: 0x060048A4 RID: 18596 RVA: 0x001AB3B8 File Offset: 0x001A95B8
	public void Cook(float timeCooked)
	{
		if (this.purifiedWaterStorage == null)
		{
			return;
		}
		bool flag = this.HasDirtyWater();
		if (!this.IsBoiling() && flag)
		{
			base.InvokeRepeating(new Action(this.CheckCoolDown), 2f, 2f);
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		}
		if (!this.IsBoiling())
		{
			return;
		}
		if (flag)
		{
			this.ConvertWater(timeCooked);
		}
	}

	// Token: 0x060048A5 RID: 18597 RVA: 0x001AB428 File Offset: 0x001A9628
	protected void ConvertWater(float timeCooked)
	{
		global::Item slot = this.purifiedWaterStorage.inventory.GetSlot(0);
		if (this.stopWhenOutputFull && slot != null && slot.amount >= slot.MaxStackable())
		{
			return;
		}
		if (Interface.CallHook("OnWaterPurify", this, timeCooked) != null)
		{
			return;
		}
		float num = timeCooked * ((float)this.waterToProcessPerMinute / 60f);
		if (slot != null)
		{
			float num2 = (float)Mathf.Max(slot.MaxStackable() - slot.amount, 0);
			num = Mathf.Min(num, num2 * (float)this.freshWaterRatio);
		}
		this.dirtyWaterProcssed += num;
		if (this.dirtyWaterProcssed >= 1f)
		{
			global::Item slot2 = base.inventory.GetSlot(0);
			int num3 = Mathf.Min(Mathf.FloorToInt(this.dirtyWaterProcssed), slot2.amount);
			num = (float)num3;
			slot2.UseItem(num3);
			this.dirtyWaterProcssed -= (float)num3;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		this.pendingFreshWater += num / (float)this.freshWaterRatio;
		if (this.pendingFreshWater >= 1f)
		{
			int num4 = Mathf.FloorToInt(this.pendingFreshWater);
			this.pendingFreshWater -= (float)num4;
			global::Item slot3 = this.purifiedWaterStorage.inventory.GetSlot(0);
			if (slot3 != null && slot3.info != this.freshWater)
			{
				slot3.RemoveFromContainer();
				slot3.Remove(0f);
			}
			if (slot3 == null)
			{
				global::Item item = global::ItemManager.Create(this.freshWater, num4, 0UL, true);
				if (!item.MoveToContainer(this.purifiedWaterStorage.inventory, -1, true, false, null, true))
				{
					item.Remove(0f);
				}
			}
			else
			{
				slot3.amount += num4;
				slot3.amount = Mathf.Clamp(slot3.amount, 0, this.purifiedWaterStorage.maxStackSize);
				this.purifiedWaterStorage.inventory.MarkDirty();
			}
			Interface.CallHook("OnWaterPurified", this, timeCooked);
			this.purifiedWaterStorage.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060048A6 RID: 18598 RVA: 0x001AB62C File Offset: 0x001A982C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk)
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
	}

	// Token: 0x060048A7 RID: 18599 RVA: 0x001AB648 File Offset: 0x001A9848
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.HasDirtyWater() || this.HasPurifiedWater())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x060048A8 RID: 18600 RVA: 0x001AB684 File Offset: 0x001A9884
	public bool IsBoiling()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x040034F6 RID: 13558
	public global::GameObjectRef storagePrefab;

	// Token: 0x040034F7 RID: 13559
	public Transform storagePrefabAnchor;

	// Token: 0x040034F8 RID: 13560
	public global::ItemDefinition freshWater;

	// Token: 0x040034F9 RID: 13561
	public int waterToProcessPerMinute = 120;

	// Token: 0x040034FA RID: 13562
	public int freshWaterRatio = 4;

	// Token: 0x040034FB RID: 13563
	public bool stopWhenOutputFull;

	// Token: 0x040034FC RID: 13564
	public global::LiquidContainer purifiedWaterStorage;

	// Token: 0x040034FD RID: 13565
	public float dirtyWaterProcssed;

	// Token: 0x040034FE RID: 13566
	public float pendingFreshWater;

	// Token: 0x02000824 RID: 2084
	public static class WaterPurifierFlags
	{
		// Token: 0x040034FF RID: 13567
		public const global::BaseEntity.Flags Boiling = global::BaseEntity.Flags.Reserved1;
	}
}
