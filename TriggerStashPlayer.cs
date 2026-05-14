using System;
using UnityEngine;

// Token: 0x02000B9E RID: 2974
public class TriggerStashPlayer : global::TriggerBase
{
	// Token: 0x060058EC RID: 22764 RVA: 0x001F72A4 File Offset: 0x001F54A4
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BasePlayer basePlayer = obj.ToBaseEntity(false) as global::BasePlayer;
		if (basePlayer == null)
		{
			return null;
		}
		if (basePlayer.isClient)
		{
			return null;
		}
		return basePlayer.gameObject;
	}

	// Token: 0x060058ED RID: 22765 RVA: 0x001F72F0 File Offset: 0x001F54F0
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		if (this.entityContents != null && this.entityContents.Contains(ent))
		{
			return;
		}
		base.OnEntityEnter(ent);
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			basePlayer.AddNeabyStash(this.Stash);
		}
	}

	// Token: 0x060058EE RID: 22766 RVA: 0x001F7334 File Offset: 0x001F5534
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			basePlayer.RemoveNearbyStash(this.Stash);
		}
	}

	// Token: 0x04004696 RID: 18070
	public global::StashContainer Stash;
}
