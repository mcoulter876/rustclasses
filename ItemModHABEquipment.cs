using System;
using UnityEngine;

// Token: 0x02000C4A RID: 3146
public class ItemModHABEquipment : global::ItemMod
{
	// Token: 0x06005BCE RID: 23502 RVA: 0x002080D8 File Offset: 0x002062D8
	public bool CanEquipToHAB(global::HotAirBalloon hab)
	{
		return hab.CanModifyEquipment() && hab.GetEquipmentCount(this) < this.MaxEquipCount && (!this.GroundEquipOnly || hab.Grounded) && hab.NextUpgradeTime <= Time.time;
	}

	// Token: 0x06005BCF RID: 23503 RVA: 0x00208118 File Offset: 0x00206318
	public void ApplyToHAB(global::HotAirBalloon hab)
	{
		if (!hab.isServer)
		{
			return;
		}
		if (!this.CanEquipToHAB(hab))
		{
			return;
		}
		if (this.Prefab.isValid)
		{
			global::HotAirBalloonEquipment hotAirBalloonEquipment = global::GameManager.server.CreateEntity(this.Prefab.resourcePath, hab.transform.position, hab.transform.rotation, true) as global::HotAirBalloonEquipment;
			if (hotAirBalloonEquipment)
			{
				hotAirBalloonEquipment.SetParent(hab, true, false);
				hotAirBalloonEquipment.Spawn();
				hotAirBalloonEquipment.DelayNextUpgradeOnRemoveDuration = this.DelayNextUpgradeOnRemoveDuration;
			}
		}
	}

	// Token: 0x040049EC RID: 18924
	public global::ItemModHABEquipment.SlotType slot;

	// Token: 0x040049ED RID: 18925
	public global::GameObjectRef Prefab;

	// Token: 0x040049EE RID: 18926
	public int MaxEquipCount = 1;

	// Token: 0x040049EF RID: 18927
	public bool GroundEquipOnly = true;

	// Token: 0x040049F0 RID: 18928
	public float DelayNextUpgradeOnRemoveDuration = 60f;

	// Token: 0x040049F1 RID: 18929
	public Translate.Phrase MenuOptionTitle;

	// Token: 0x040049F2 RID: 18930
	public Translate.Phrase MenuOptionDesc;

	// Token: 0x02000C4B RID: 3147
	public enum SlotType
	{
		// Token: 0x040049F4 RID: 18932
		Basic,
		// Token: 0x040049F5 RID: 18933
		Armor
	}
}
