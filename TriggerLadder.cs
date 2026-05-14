using System;
using UnityEngine;

// Token: 0x02000B7C RID: 2940
public class TriggerLadder : global::TriggerBase
{
	// Token: 0x0600584D RID: 22605 RVA: 0x001F39D4 File Offset: 0x001F1BD4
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
		if (baseEntity as global::BasePlayer == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x0600584E RID: 22606 RVA: 0x001F3A20 File Offset: 0x001F1C20
	internal override GameObject InterestedInObjectEnterOnly(GameObject obj)
	{
		obj = base.InterestedInObjectEnterOnly(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if ((baseEntity as global::BasePlayer).IsWounded())
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x04004610 RID: 17936
	public global::TriggerLadder.LadderType Type;

	// Token: 0x04004611 RID: 17937
	public bool ForceLookAt;

	// Token: 0x04004612 RID: 17938
	public bool RequireJumpToMount;

	// Token: 0x04004613 RID: 17939
	public global::SoundDefinition ClimbFootstepSound;

	// Token: 0x02000B7D RID: 2941
	public enum LadderType
	{
		// Token: 0x04004615 RID: 17941
		Rungs,
		// Token: 0x04004616 RID: 17942
		Rope
	}
}
