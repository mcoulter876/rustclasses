using System;
using Facepunch;
using UnityEngine;

// Token: 0x0200034D RID: 845
public class DroneStorage : global::StorageContainer
{
	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x0600340E RID: 13326 RVA: 0x0014E664 File Offset: 0x0014C864
	// (set) Token: 0x0600340F RID: 13327 RVA: 0x0014E66C File Offset: 0x0014C86C
	public global::Drone Drone { get; set; }

	// Token: 0x06003410 RID: 13328 RVA: 0x0014E678 File Offset: 0x0014C878
	public void UpdateFlags()
	{
		if (this.Drone.HasFlag(global::BaseEntity.Flags.Reserved5))
		{
			global::Item item;
			global::BaseEntity baseEntity;
			if (this.TryGetItem(out item) && this.TryGetHeldEntity(item, out baseEntity))
			{
				global::ThrownWeapon thrownWeapon = baseEntity as global::ThrownWeapon;
				if (thrownWeapon != null)
				{
					this.Drone.SetFlag(global::BaseEntity.Flags.Reserved5, thrownWeapon.HasAttackCooldown(), false, true);
					return;
				}
			}
			this.Drone.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
			return;
		}
	}

	// Token: 0x06003411 RID: 13329 RVA: 0x0014E6E4 File Offset: 0x0014C8E4
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		RaycastHit raycastHit;
		return base.ItemFilter(item, targetSlot) && (this.Drone.HasFlag(global::BaseEntity.Flags.Reserved3) || !this.Drone.body.SweepTest(this.Drone.transform.up, out raycastHit, 0.14f));
	}

	// Token: 0x06003412 RID: 13330 RVA: 0x0014E73C File Offset: 0x0014C93C
	public override global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		RaycastHit raycastHit;
		if (this.Drone.body.SweepTest(this.Drone.transform.up, out raycastHit, 0.14f))
		{
			return global::PlayerInventory.CanMoveFromResponse.Failure(global::DroneStorage.FailPhrase);
		}
		return base.CanMoveFrom(player, item);
	}

	// Token: 0x06003413 RID: 13331 RVA: 0x0014E788 File Offset: 0x0014C988
	public override bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		if (!base.CanOpenLootPanel(player, panelName))
		{
			return false;
		}
		RaycastHit raycastHit;
		if (this.Drone.body.SweepTest(this.Drone.transform.up, out raycastHit, 0.14f))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::DroneStorage.FailPhrase, false, Array.Empty<string>());
			return false;
		}
		return true;
	}

	// Token: 0x06003414 RID: 13332 RVA: 0x0014E7E0 File Offset: 0x0014C9E0
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (added && !this.Drone.HasFlag(global::BaseEntity.Flags.Reserved2) && !this.Drone.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			this.Drone.body.position += this.Drone.transform.up * 0.14f;
		}
		this.Drone.body.WakeUp();
		this.Drone.body.isKinematic = false;
	}

	// Token: 0x06003415 RID: 13333 RVA: 0x0014E874 File Offset: 0x0014CA74
	public bool TryServerDrop()
	{
		global::Item item;
		if (!this.TryGetItem(out item))
		{
			return false;
		}
		global::BaseEntity baseEntity;
		if (this.TryGetHeldEntity(item, out baseEntity))
		{
			global::ThrownWeapon thrownWeapon = baseEntity as global::ThrownWeapon;
			if (thrownWeapon != null)
			{
				return this.TryServerWeaponDrop(base.inventory.GetSlot(0), thrownWeapon);
			}
		}
		return this.TryServerItemDrop(base.inventory.GetSlot(0));
	}

	// Token: 0x06003416 RID: 13334 RVA: 0x0014E8D0 File Offset: 0x0014CAD0
	private bool TryGetItem(out global::Item item)
	{
		item = null;
		if (base.inventory.IsEmpty())
		{
			return false;
		}
		item = base.inventory.GetSlot(0);
		return item != null;
	}

	// Token: 0x06003417 RID: 13335 RVA: 0x0014E8FC File Offset: 0x0014CAFC
	private bool TryGetHeldEntity(global::Item item, out global::BaseEntity held)
	{
		held = null;
		if (item == null)
		{
			return false;
		}
		held = item.GetHeldEntity();
		return !(held == null);
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x0014E91C File Offset: 0x0014CB1C
	private bool TryServerWeaponDrop(global::Item item, global::ThrownWeapon weapon)
	{
		if (item.amount <= 0 || weapon.HasAttackCooldown())
		{
			return false;
		}
		if (this.Drone == null)
		{
			return false;
		}
		Vector3 eyePos;
		Quaternion rotation;
		this.AttachPoint.GetPositionAndRotation(out eyePos, out rotation);
		Vector3 throwVelocityOverride = this.GetInheritedThrowVelocity(rotation * Vector3.down) + this.ReleaseVelocity;
		global::BasePlayer owningPlayer = this.Drone.ToPlayer();
		global::BaseEntity ent;
		weapon.DoThrowImpl(eyePos, rotation * Vector3.down, owningPlayer, out ent, 1f, throwVelocityOverride, item);
		if (weapon is global::GrenadeWeapon)
		{
			weapon.StartAttackCooldown(weapon.repeatDelay * this.GrenadeWeaponDelayMod);
		}
		else
		{
			weapon.StartAttackCooldown(weapon.repeatDelay * this.ThrownWeaponDelayMod);
		}
		item.UseItem(1);
		this.TempIgnoreParent(ent);
		this.Drone.MarkHostileFor(60f);
		if (weapon.HasAttackCooldown())
		{
			this.Drone.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		}
		base.SendNetworkUpdateImmediate();
		return true;
	}

	// Token: 0x06003419 RID: 13337 RVA: 0x0014EA14 File Offset: 0x0014CC14
	private bool TryServerItemDrop(global::Item item)
	{
		Vector3 vPos;
		Quaternion rotation;
		this.AttachPoint.GetPositionAndRotation(out vPos, out rotation);
		global::BaseEntity ent = item.Drop(vPos, this.GetInheritedProjectileVelocity(rotation * Vector3.down) + this.ReleaseVelocity, default(Quaternion));
		this.TempIgnoreParent(ent);
		return true;
	}

	// Token: 0x0600341A RID: 13338 RVA: 0x0014EA68 File Offset: 0x0014CC68
	private void TempIgnoreParent(global::BaseEntity ent)
	{
		if (ent == null)
		{
			return;
		}
		if (!this.parentEntity.IsValid(true))
		{
			return;
		}
		ent.gameObject.SetIgnoreCollisions(this.parentEntity.Get(true).gameObject, true);
		base.Invoke(delegate()
		{
			global::BaseEntity ent2 = ent;
			if (ent2 == null)
			{
				return;
			}
			global::BaseEntity baseEntity = this.parentEntity.Get(true);
			if (baseEntity == null)
			{
				return;
			}
			baseEntity.gameObject.SetIgnoreCollisions(ent2.gameObject, false);
		}, 2f);
	}

	// Token: 0x04001F16 RID: 7958
	[Header("Drone Storage")]
	public Transform AttachPoint;

	// Token: 0x04001F17 RID: 7959
	public Vector3 ReleaseVelocity;

	// Token: 0x04001F18 RID: 7960
	public float GrenadeWeaponDelayMod = 3f;

	// Token: 0x04001F19 RID: 7961
	public float ThrownWeaponDelayMod = 1f;

	// Token: 0x04001F1A RID: 7962
	private static readonly Translate.Phrase FailPhrase = new Translate.Phrase("drone_storage.fail", "Drone is stuck, can't access inventory");

	// Token: 0x04001F1C RID: 7964
	private const float DroneBoxOffset = 0.14f;
}
