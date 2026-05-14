using System;
using UnityEngine;

// Token: 0x0200033B RID: 827
public class Plank : global::DecayEntity, IBoatBuildingPiece
{
	// Token: 0x060033C3 RID: 13251 RVA: 0x0014DD70 File Offset: 0x0014BF70
	void IBoatBuildingPiece.OnAddedToBoat(global::PlayerBoat boat)
	{
		if (this.ParentTrigger)
		{
			this.ParentTrigger.associatedMountable = boat;
		}
	}

	// Token: 0x060033C4 RID: 13252 RVA: 0x0014DD8C File Offset: 0x0014BF8C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(this);
	}

	// Token: 0x060033C5 RID: 13253 RVA: 0x0014DDA4 File Offset: 0x0014BFA4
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

	// Token: 0x04001ECC RID: 7884
	[Header("Plank")]
	public global::TriggerParent ParentTrigger;
}
