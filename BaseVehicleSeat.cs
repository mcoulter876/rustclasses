using System;
using UnityEngine;

// Token: 0x02000944 RID: 2372
public class BaseVehicleSeat : global::BaseVehicleMountPoint
{
	// Token: 0x06004E21 RID: 20001 RVA: 0x001C4D78 File Offset: 0x001C2F78
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle == null)
		{
			return;
		}
		baseVehicle.ScaleDamageForPlayer(player, info);
	}

	// Token: 0x06004E22 RID: 20002 RVA: 0x001C4DA0 File Offset: 0x001C2FA0
	public override void MounteeTookDamage(global::BasePlayer mountee, global::HitInfo info)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle == null)
		{
			return;
		}
		baseVehicle.MounteeTookDamage(mountee, info);
	}

	// Token: 0x06004E23 RID: 20003 RVA: 0x001C4DC8 File Offset: 0x001C2FC8
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null)
		{
			baseVehicle.PlayerServerInput(inputState, player);
		}
		base.PlayerServerInput(inputState, player);
	}

	// Token: 0x06004E24 RID: 20004 RVA: 0x001C4DF8 File Offset: 0x001C2FF8
	public override void LightToggle(global::BasePlayer player)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle == null)
		{
			return;
		}
		baseVehicle.LightToggle(player);
	}

	// Token: 0x06004E25 RID: 20005 RVA: 0x001C4E20 File Offset: 0x001C3020
	public override void SwitchParent(global::BaseEntity ent)
	{
	}

	// Token: 0x06004E26 RID: 20006 RVA: 0x001C4E24 File Offset: 0x001C3024
	public override Vector3 GetMountRagdollVelocity(global::BasePlayer player)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null)
		{
			return baseVehicle.GetMountRagdollVelocity(player);
		}
		return base.GetMountRagdollVelocity(player);
	}

	// Token: 0x04003B42 RID: 15170
	[Header("Vehicle Seat")]
	public bool sendClientInputToVehicleParent;

	// Token: 0x04003B43 RID: 15171
	public bool forcePlayerModelUpdate;

	// Token: 0x04003B44 RID: 15172
	public bool giveCrosshair;

	// Token: 0x04003B45 RID: 15173
	public bool canTeamInteract = true;
}
