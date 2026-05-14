using System;
using Facepunch;
using UnityEngine;

// Token: 0x02000485 RID: 1157
public class MountedWeaponSeat : global::BaseVehicleSeat
{
	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x06003954 RID: 14676 RVA: 0x001652A8 File Offset: 0x001634A8
	public GameObject MountedWeaponGameObject
	{
		get
		{
			return this._mountedWeaponGameObject;
		}
	}

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x06003955 RID: 14677 RVA: 0x001652B0 File Offset: 0x001634B0
	public global::MountedWeapon Owner
	{
		get
		{
			if (this._owner == null)
			{
				this._searchCount += 1f;
				if (this._searchCount > 30f)
				{
					Debug.LogError("[MountedWeaponSeat] Could not find mounted weapon for seat " + base.name + ".");
					return null;
				}
				this._owner = this.FindMountedWeapon();
				if (this._owner != null)
				{
					this._owner.AssignSeat(this);
				}
			}
			return this._owner;
		}
	}

	// Token: 0x06003956 RID: 14678 RVA: 0x00165334 File Offset: 0x00163534
	public override void InitShared()
	{
		base.InitShared();
		base.Invoke(delegate()
		{
			if (this.Owner != null)
			{
				this.Owner.AssignSeat(this);
				this.eyePositionOverride = this.Owner.GetCustomEyes();
				this.eyeCenterOverride = this.Owner.GetCustomEyes();
			}
		}, 0.05f);
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x00165354 File Offset: 0x00163554
	public override Transform GetEyeOverride()
	{
		if (this.Owner == null)
		{
			return base.GetEyeOverride();
		}
		return this.Owner.GetCustomEyes();
	}

	// Token: 0x06003958 RID: 14680 RVA: 0x00165378 File Offset: 0x00163578
	private global::MountedWeapon FindMountedWeapon()
	{
		global::MountedWeapon result;
		using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
		{
			global::Vis.Entities<global::BaseEntity>(base.transform.position, 2f, pooledList, -1, QueryTriggerInteraction.Collide);
			global::BaseEntity parentEntity = base.GetParentEntity();
			foreach (global::BaseEntity baseEntity in pooledList)
			{
				if (!(baseEntity == null) && (!(parentEntity != null) || parentEntity.isServer == baseEntity.isServer))
				{
					global::MountedWeapon mountedWeapon = baseEntity as global::MountedWeapon;
					if (mountedWeapon != null)
					{
						this._mountedWeaponGameObject = baseEntity.gameObject;
						return mountedWeapon;
					}
				}
			}
			result = null;
		}
		return result;
	}

	// Token: 0x06003959 RID: 14681 RVA: 0x00165440 File Offset: 0x00163640
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (this.Owner != null)
		{
			this.Owner.PlayerServerInput(inputState, player);
		}
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x00165468 File Offset: 0x00163668
	public override void LightToggle(global::BasePlayer player)
	{
		if (this.Owner == null)
		{
			return;
		}
		this.Owner.LightToggle(player);
	}

	// Token: 0x0600395B RID: 14683 RVA: 0x00165488 File Offset: 0x00163688
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		if (this.Owner != null)
		{
			this.Owner.OnPlayerDismounted(player);
		}
	}

	// Token: 0x0600395C RID: 14684 RVA: 0x001654AC File Offset: 0x001636AC
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		if (this.Owner != null)
		{
			this.Owner.OnPlayerMounted();
		}
	}

	// Token: 0x0600395D RID: 14685 RVA: 0x001654D0 File Offset: 0x001636D0
	public override bool CanHoldItems()
	{
		return false;
	}

	// Token: 0x0600395E RID: 14686 RVA: 0x001654D4 File Offset: 0x001636D4
	public override Vector2 GetPitchClamp()
	{
		return this.pitchClamp;
	}

	// Token: 0x0600395F RID: 14687 RVA: 0x001654DC File Offset: 0x001636DC
	public override Vector2 GetYawClamp()
	{
		return this.yawClamp;
	}

	// Token: 0x0400254A RID: 9546
	private const float MOUNTED_WEAPON_SEARCH_RANGE = 2f;

	// Token: 0x0400254B RID: 9547
	private float _searchCount;

	// Token: 0x0400254C RID: 9548
	private GameObject _mountedWeaponGameObject;

	// Token: 0x0400254D RID: 9549
	private global::MountedWeapon _owner;
}
