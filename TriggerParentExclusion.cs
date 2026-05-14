using System;
using UnityEngine;

// Token: 0x02000B92 RID: 2962
public class TriggerParentExclusion : global::TriggerBase, IServerComponent
{
	// Token: 0x060058B0 RID: 22704 RVA: 0x001F6228 File Offset: 0x001F4428
	public override GameObject InterestedInObject(GameObject obj)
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
		if (this.IgnoreIfOnLadder)
		{
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && basePlayer.OnLadder())
			{
				return null;
			}
		}
		return baseEntity.gameObject;
	}

	// Token: 0x04004671 RID: 18033
	public bool IgnoreIfOnLadder;
}
