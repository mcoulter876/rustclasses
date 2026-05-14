using System;
using UnityEngine;

// Token: 0x02000811 RID: 2065
public class BaseLadder : global::BaseCombatEntity
{
	// Token: 0x0600483F RID: 18495 RVA: 0x001A9FC4 File Offset: 0x001A81C4
	public override bool ShouldBlockProjectiles()
	{
		return false;
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x001A9FC8 File Offset: 0x001A81C8
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (base.isServer && this.triggerParent)
		{
			global::BaseVehicle baseVehicle = parent as global::BaseVehicle;
			bool flag = baseVehicle != null;
			this.triggerParent.enabled = flag;
			this.triggerParent.associatedMountable = (flag ? baseVehicle : null);
		}
	}

	// Token: 0x040034BC RID: 13500
	[SerializeField]
	private global::TriggerParent triggerParent;
}
