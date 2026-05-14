using System;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000080 RID: 128
public class AttackHelicopterTurret : global::StorageContainer
{
	// Token: 0x06000EB8 RID: 3768 RVA: 0x0004DEB4 File Offset: 0x0004C0B4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AttackHelicopterTurret.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0004DEF4 File Offset: 0x0004C0F4
	public bool HasOwner
	{
		get
		{
			return this.owner != null;
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0004DF04 File Offset: 0x0004C104
	// (set) Token: 0x06000EBB RID: 3771 RVA: 0x0004DF0C File Offset: 0x0004C10C
	public global::AttackHelicopterTurret.GunStatus GunState { get; set; }

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0004DF18 File Offset: 0x0004C118
	public float GunXAngle
	{
		get
		{
			return this.turretVertical.localEulerAngles.x;
		}
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0004DF2C File Offset: 0x0004C12C
	public float GunYAngle
	{
		get
		{
			return this.turretHorizontal.localEulerAngles.y;
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0004DF40 File Offset: 0x0004C140
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.attackHeliTurret != null)
		{
			global::AttackHelicopterTurret.GunStatus gunState = this.GunState;
			this.GunState = (global::AttackHelicopterTurret.GunStatus)info.msg.attackHeliTurret.gunState;
			float xRot = info.msg.attackHeliTurret.xRot;
			float yRot = info.msg.attackHeliTurret.yRot;
			this.SetGunRotation(xRot, yRot);
			this.attachedHeldEntity.uid = info.msg.attackHeliTurret.heldEntityID;
		}
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0004DFC4 File Offset: 0x0004C1C4
	public void SetGunRotation(float xRot, float yRot)
	{
		if (this.owner == null)
		{
			return;
		}
		this.turretHorizontal.localEulerAngles = new Vector3(0f, yRot, 0f);
		this.turretVertical.localEulerAngles = new Vector3(-xRot, 0f, 0f);
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0004E018 File Offset: 0x0004C218
	public global::HeldEntity GetAttachedHeldEntity()
	{
		global::HeldEntity heldEntity = this.attachedHeldEntity.Get(base.isServer);
		if (heldEntity.IsValid())
		{
			return heldEntity;
		}
		return null;
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0004E044 File Offset: 0x0004C244
	public void GetAmmoAmounts(out int clip, out int available)
	{
		clip = 0;
		available = 0;
		if (base.isServer)
		{
			global::BaseProjectile baseProjectile = this.GetAttachedHeldEntity() as global::BaseProjectile;
			if (baseProjectile != null)
			{
				clip = baseProjectile.primaryMagazine.contents;
				if (baseProjectile.primaryMagazine.allowAmmoSwitching)
				{
					available = base.inventory.GetAmmoAmount(baseProjectile.primaryMagazine.definition.ammoTypes);
					return;
				}
				available = base.inventory.GetAmmoAmount(baseProjectile.primaryMagazine.ammoType);
			}
		}
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0004E0C0 File Offset: 0x0004C2C0
	public Vector3 GetProjectedHitPos()
	{
		global::HeldEntity heldEntity = this.GetAttachedHeldEntity();
		if (heldEntity == null || heldEntity.MuzzleTransform == null)
		{
			return global::Ballistics.GetBulletHitPoint(this.turretSocket.position, this.turretSocket.forward, null);
		}
		return global::Ballistics.GetBulletHitPoint(heldEntity.MuzzleTransform.position, heldEntity.MuzzleTransform.forward, null);
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0004E124 File Offset: 0x0004C324
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		base.InvokeRandomized(new Action(this.RefreshGunState), 0f, 0.25f, 0.05f);
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0004E180 File Offset: 0x0004C380
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!this.HasOwner)
		{
			return;
		}
		info.msg.attackHeliTurret = Pool.Get<AttackHeliTurret>();
		int clipAmmo;
		int totalAmmo;
		this.GetAmmoAmounts(out clipAmmo, out totalAmmo);
		info.msg.attackHeliTurret.clipAmmo = clipAmmo;
		info.msg.attackHeliTurret.totalAmmo = totalAmmo;
		info.msg.attackHeliTurret.gunState = (int)this.GunState;
		info.msg.attackHeliTurret.xRot = this.turretVertical.localEulerAngles.x;
		info.msg.attackHeliTurret.yRot = this.turretHorizontal.localEulerAngles.y;
		info.msg.attackHeliTurret.heldEntityID = this.attachedHeldEntity.uid;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0004E24C File Offset: 0x0004C44C
	public override global::BasePlayer ToPlayer()
	{
		if (this.HasOwner)
		{
			return this.owner.GetPassenger();
		}
		return null;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x0004E264 File Offset: 0x0004C464
	public bool CanAcceptItem(global::Item item, int targetSlot)
	{
		global::Item slot = base.inventory.GetSlot(0);
		return (this.IsValidWeapon(item) && targetSlot == 0) || (item.info.category == global::ItemCategory.Ammunition && (this.forceAcceptAmmo || (slot != null && !(this.GetAttachedHeldEntity() == null) && targetSlot != 0)));
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0004E2C0 File Offset: 0x0004C4C0
	public bool IsValidWeapon(global::Item item)
	{
		global::ItemDefinition info = item.info;
		if (item.isBroken)
		{
			return false;
		}
		global::ItemModEntity component = info.GetComponent<global::ItemModEntity>();
		if (component == null)
		{
			return false;
		}
		global::HeldEntity component2 = component.entityPrefab.Get().GetComponent<global::HeldEntity>();
		return !(component2 == null) && component2.IsUsableByTurret;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0004E318 File Offset: 0x0004C518
	public bool InputTick(global::AttackHelicopter.GunnerInputState input)
	{
		if (!this.owner.GunnerIsInGunnerView)
		{
			return false;
		}
		bool result = false;
		if (input.reload)
		{
			this.TryReload();
		}
		else if (input.fire1)
		{
			result = this.TryFireWeapon();
		}
		else
		{
			global::ITurretNotify turretNotify = this.GetAttachedHeldEntity() as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.WarmupTick(false);
			}
		}
		input.eyeRay.direction = this.ClampEyeAngle(this.owner.transform, input.eyeRay.direction, this.owner.turretPitchClamp, this.owner.turretYawClamp);
		Vector3 bulletHitPoint = global::Ballistics.GetBulletHitPoint(input.eyeRay, null);
		bulletHitPoint.y -= this.muzzleYOffset;
		Vector3 vector = bulletHitPoint - this.turretSocket.position;
		vector = base.transform.InverseTransformDirection(vector);
		Vector3 eulerAngles = Quaternion.LookRotation(vector, Vector3.up).eulerAngles;
		float num = -eulerAngles.x;
		float y = eulerAngles.y;
		this.SetGunRotation(num, y);
		if (Mathf.Abs(num - this.lastSentX) > 1f || Mathf.Abs(y - this.lastSentY) > 1f)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("RPCRotation"), this.GetNetworkTime(), num, y);
			this.lastSentX = num;
			this.lastSentY = y;
		}
		return result;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0004E46C File Offset: 0x0004C66C
	public Vector3 ClampEyeAngle(Transform heliTransform, Vector3 eyeDir, Vector2 pitchRange, Vector2 yawRange)
	{
		Vector3 vector = heliTransform.InverseTransformDirection(eyeDir);
		float x = Mathf.Clamp(Mathf.Asin(-vector.y) * 57.29578f, pitchRange.x, pitchRange.y);
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		num = Mathf.Clamp(num, yawRange.x, yawRange.y);
		vector = Quaternion.Euler(x, num, 0f) * Vector3.forward;
		return heliTransform.TransformDirection(vector);
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0004E4F0 File Offset: 0x0004C6F0
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (item.info.GetComponent<global::ItemModEntity>())
		{
			if (base.IsInvoking(new Action(this.UpdateAttachedWeapon)))
			{
				this.UpdateAttachedWeapon();
			}
			base.Invoke(new Action(this.UpdateAttachedWeapon), 0.5f);
		}
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x0004E548 File Offset: 0x0004C748
	public void UpdateAttachedWeapon()
	{
		if (!this.HasOwner)
		{
			Debug.LogError(base.GetType().Name + ": Turret socket not yet set.");
			return;
		}
		global::HeldEntity heldEntity = global::AutoTurret.TryAddWeaponToTurret(base.inventory.GetSlot(0), this.turretSocket, this, -0.5f);
		if (heldEntity != null)
		{
			this.attachedHeldEntity.Set(heldEntity);
			this.muzzleYOffset = this.turretSocket.InverseTransformPoint(heldEntity.MuzzleTransform.position).y;
		}
		else
		{
			global::HeldEntity heldEntity2 = this.GetAttachedHeldEntity();
			if (heldEntity2 != null)
			{
				heldEntity2.SetGenericVisible(false);
				heldEntity2.SetLightsOn(false);
				global::ITurretNotify turretNotify = heldEntity2 as global::ITurretNotify;
				if (turretNotify != null)
				{
					turretNotify.WarmupTick(false);
				}
			}
			this.attachedHeldEntity.Set(null);
			this.muzzleYOffset = 0f;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0004E61C File Offset: 0x0004C81C
	public bool TryReload()
	{
		global::BaseProjectile baseProjectile = this.GetAttachedHeldEntity() as global::BaseProjectile;
		return !(baseProjectile == null) && baseProjectile.ServerTryReload(base.inventory);
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x0004E64C File Offset: 0x0004C84C
	public bool TryFireWeapon()
	{
		global::HeldEntity heldEntity = this.GetAttachedHeldEntity();
		if (heldEntity == null)
		{
			return false;
		}
		if (this.owner.InSafeZone())
		{
			return false;
		}
		global::BaseProjectile baseProjectile = heldEntity as global::BaseProjectile;
		if (baseProjectile != null)
		{
			if (baseProjectile.primaryMagazine.contents <= 0)
			{
				baseProjectile.ServerTryReload(base.inventory);
				return false;
			}
			if (baseProjectile.NextAttackTime > Time.time)
			{
				return false;
			}
			global::ITurretNotify turretNotify = baseProjectile as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.WarmupTick(true);
				if (!turretNotify.CanShoot())
				{
					return false;
				}
			}
		}
		heldEntity.ServerUse(1f, 1f, null, true);
		int num;
		int num2;
		this.GetAmmoAmounts(out num, out num2);
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPCAmmo"), (short)num, (short)num2);
		return true;
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x0004E70C File Offset: 0x0004C90C
	public void RefreshGunState()
	{
		global::HeldEntity heldEntity = this.GetAttachedHeldEntity();
		global::AttackHelicopterTurret.GunStatus gunStatus;
		if (heldEntity)
		{
			gunStatus = global::AttackHelicopterTurret.GunStatus.Ready;
			global::BaseProjectile baseProjectile = heldEntity as global::BaseProjectile;
			if (baseProjectile != null)
			{
				if (baseProjectile.ServerIsReloading())
				{
					gunStatus = global::AttackHelicopterTurret.GunStatus.Reloading;
				}
				else
				{
					int num;
					int num2;
					this.GetAmmoAmounts(out num, out num2);
					if (num == 0 && num2 == 0)
					{
						gunStatus = global::AttackHelicopterTurret.GunStatus.NoAmmo;
					}
				}
			}
		}
		else
		{
			gunStatus = global::AttackHelicopterTurret.GunStatus.NoWeapon;
		}
		if (gunStatus != this.GunState)
		{
			this.GunState = gunStatus;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x040002EF RID: 751
	[SerializeField]
	public Transform turretSocket;

	// Token: 0x040002F0 RID: 752
	[SerializeField]
	public Transform turretHorizontal;

	// Token: 0x040002F1 RID: 753
	[SerializeField]
	public Transform turretVertical;

	// Token: 0x040002F2 RID: 754
	[NonSerialized]
	public global::AttackHelicopter owner;

	// Token: 0x040002F4 RID: 756
	public global::EntityRef<global::HeldEntity> attachedHeldEntity;

	// Token: 0x040002F5 RID: 757
	[NonSerialized]
	public bool forceAcceptAmmo;

	// Token: 0x040002F6 RID: 758
	public const float WEAPON_Z_OFFSET_SCALE = -0.5f;

	// Token: 0x040002F7 RID: 759
	public float muzzleYOffset;

	// Token: 0x040002F8 RID: 760
	public float lastSentX;

	// Token: 0x040002F9 RID: 761
	public float lastSentY;

	// Token: 0x02000081 RID: 129
	public enum GunStatus
	{
		// Token: 0x040002FB RID: 763
		NoWeapon,
		// Token: 0x040002FC RID: 764
		Ready,
		// Token: 0x040002FD RID: 765
		Reloading,
		// Token: 0x040002FE RID: 766
		NoAmmo
	}
}
