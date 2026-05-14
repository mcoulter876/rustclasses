using System;
using UnityEngine;

// Token: 0x0200033D RID: 829
public class SmallRamp : global::Door, IBoatBuildingPiece
{
	// Token: 0x060033C8 RID: 13256 RVA: 0x0014DDE4 File Offset: 0x0014BFE4
	public void OnAddedToBoat(global::PlayerBoat boat)
	{
		if (this.ParentTrigger)
		{
			this.ParentTrigger.associatedMountable = boat;
		}
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x0014DE00 File Offset: 0x0014C000
	private bool IsBoundsClearOfWorldObstacles()
	{
		return !global::GamePhysics.CheckOBBAndEntity(this.WorldSpaceBounds(), 65536, QueryTriggerInteraction.UseGlobal, this);
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x0014DE18 File Offset: 0x0014C018
	protected override void ReverseDoorAnimation(bool wasOpening, bool reverse)
	{
		AnimatorStateInfo currentAnimatorStateInfo = this.model.animator.GetCurrentAnimatorStateInfo(0);
		this.model.animator.Play("small_ramp_raise", 0, 1f - currentAnimatorStateInfo.normalizedTime);
	}

	// Token: 0x060033CB RID: 13259 RVA: 0x0014DE5C File Offset: 0x0014C05C
	protected override bool CheckOnClose()
	{
		return false;
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x060033CC RID: 13260 RVA: 0x0014DE60 File Offset: 0x0014C060
	protected override bool IgnoreBlockageDotCheck
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x0014DE64 File Offset: 0x0014C064
	protected override bool OnlyCheckForVehicles()
	{
		return false;
	}

	// Token: 0x060033CE RID: 13262 RVA: 0x0014DE68 File Offset: 0x0014C068
	public override void StabilityCheck()
	{
		global::GroundWatch groundWatch;
		if (base.TryGetComponent<global::GroundWatch>(out groundWatch))
		{
			groundWatch.DirectCallOnPhysicsNeighbourChanged();
		}
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x0014DE88 File Offset: 0x0014C088
	protected override bool CanDoorBeOpened()
	{
		return base.CanDoorBeOpened() && this.IsBoundsClearOfWorldObstacles();
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x0014DE9C File Offset: 0x0014C09C
	public override void Hurt(global::HitInfo info)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (parentPlayerBoat != null)
		{
			parentPlayerBoat.OnBoatDeployableHurt(this, info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x0014DECC File Offset: 0x0014C0CC
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfInteractablePlayerBoat(this);
	}

	// Token: 0x04001ECE RID: 7886
	[Header("SmallRamp")]
	public global::TriggerParent ParentTrigger;
}
