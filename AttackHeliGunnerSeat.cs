using System;
using UnityEngine;

// Token: 0x02000972 RID: 2418
public class AttackHeliGunnerSeat : global::BaseVehicleSeat
{
	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x06004F02 RID: 20226 RVA: 0x001CABFC File Offset: 0x001C8DFC
	private global::AttackHelicopter Owner
	{
		get
		{
			if (this._owner == null)
			{
				this._owner = base.GetComponentInParent<global::AttackHelicopter>();
			}
			return this._owner;
		}
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x001CAC20 File Offset: 0x001C8E20
	public override bool CanHoldItems()
	{
		return this.Owner != null && !this.Owner.GunnerIsInGunnerView;
	}

	// Token: 0x06004F04 RID: 20228 RVA: 0x001CAC40 File Offset: 0x001C8E40
	public override Transform GetEyeOverride()
	{
		if (this.Owner != null && this.Owner.GunnerIsInGunnerView)
		{
			return this.Owner.gunnerEyePos;
		}
		return base.GetEyeOverride();
	}

	// Token: 0x06004F05 RID: 20229 RVA: 0x001CAC70 File Offset: 0x001C8E70
	public override Vector3 EyePositionForPlayer(global::BasePlayer player, Quaternion lookRot)
	{
		if (player.GetMounted() != this)
		{
			return Vector3.zero;
		}
		return this.GetEyeOverride().position;
	}

	// Token: 0x06004F06 RID: 20230 RVA: 0x001CAC94 File Offset: 0x001C8E94
	public override Vector3 EyeCenterForPlayer(global::BasePlayer player, Quaternion lookRot)
	{
		if (player.GetMounted() != this)
		{
			return Vector3.zero;
		}
		return this.GetEyeOverride().position;
	}

	// Token: 0x06004F07 RID: 20231 RVA: 0x001CACB8 File Offset: 0x001C8EB8
	public override Vector2 GetPitchClamp()
	{
		if (this.Owner != null && this.Owner.GunnerIsInGunnerView)
		{
			return this.Owner.turretPitchClamp;
		}
		return this.pitchClamp;
	}

	// Token: 0x06004F08 RID: 20232 RVA: 0x001CACE8 File Offset: 0x001C8EE8
	public override Vector2 GetYawClamp()
	{
		if (this.Owner != null && this.Owner.GunnerIsInGunnerView)
		{
			return this.Owner.turretYawClamp;
		}
		return this.yawClamp;
	}

	// Token: 0x04003CD2 RID: 15570
	private global::AttackHelicopter _owner;
}
