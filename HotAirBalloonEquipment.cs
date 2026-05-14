using System;
using UnityEngine;

// Token: 0x0200035F RID: 863
public class HotAirBalloonEquipment : global::BaseCombatEntity
{
	// Token: 0x0600348D RID: 13453 RVA: 0x00150254 File Offset: 0x0014E454
	public virtual void Added(global::HotAirBalloon hab, bool fromSave)
	{
		this.hotAirBalloon.Set(hab);
	}

	// Token: 0x0600348E RID: 13454 RVA: 0x00150264 File Offset: 0x0014E464
	public virtual void Removed(global::HotAirBalloon hab)
	{
		this.hotAirBalloon.Set(null);
	}

	// Token: 0x0600348F RID: 13455 RVA: 0x00150274 File Offset: 0x0014E474
	public override void DoRepair(global::BasePlayer player)
	{
		global::HotAirBalloon hotAirBalloon = this.hotAirBalloon.Get(true);
		if (hotAirBalloon.IsValid())
		{
			hotAirBalloon.DoRepair(player);
		}
	}

	// Token: 0x04001F5C RID: 8028
	[SerializeField]
	private global::DamageRenderer damageRenderer;

	// Token: 0x04001F5D RID: 8029
	[HideInInspector]
	public float DelayNextUpgradeOnRemoveDuration;

	// Token: 0x04001F5E RID: 8030
	private global::EntityRef<global::HotAirBalloon> hotAirBalloon;
}
