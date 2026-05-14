using System;
using UnityEngine;

// Token: 0x020008DB RID: 2267
public class LargeShredderTrigger : global::TriggerBase
{
	// Token: 0x06004C4E RID: 19534 RVA: 0x001BC82C File Offset: 0x001BAA2C
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		if (!baseEntity.syncPosition)
		{
			return null;
		}
		if (!baseEntity.GetComponent<global::MagnetLiftable>())
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x001BC88C File Offset: 0x001BAA8C
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		this.shredder.OnEntityEnteredTrigger(ent);
	}

	// Token: 0x04003904 RID: 14596
	public global::LargeShredder shredder;
}
