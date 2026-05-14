using System;
using ConVar;
using Rust.Ai;
using UnityEngine;

// Token: 0x02000B99 RID: 2969
public class TriggerQTE : global::TriggerBase, IServerComponent
{
	// Token: 0x060058D0 RID: 22736 RVA: 0x001F6A38 File Offset: 0x001F4C38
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
		if (baseEntity as global::BasePlayer == null)
		{
			return null;
		}
		if (baseEntity.IsNpc)
		{
			return null;
		}
		if (ConVar.AI.ignoreplayers)
		{
			return null;
		}
		if (Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(baseEntity as global::BasePlayer))
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x060058D1 RID: 22737 RVA: 0x001F6AB4 File Offset: 0x001F4CB4
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (this.Entity == null)
		{
			Debug.LogWarning("TriggerQTE with no Entity linked", base.gameObject);
			return;
		}
		this.Entity.TriggeredByPlayer(ent as global::BasePlayer);
	}

	// Token: 0x04004682 RID: 18050
	public global::WildlifeHazard Entity;
}
