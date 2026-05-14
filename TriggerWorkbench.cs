using System;
using UnityEngine;

// Token: 0x02000BA3 RID: 2979
public class TriggerWorkbench : global::TriggerBase
{
	// Token: 0x06005903 RID: 22787 RVA: 0x001F78D0 File Offset: 0x001F5AD0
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
		return baseEntity.gameObject;
	}

	// Token: 0x06005904 RID: 22788 RVA: 0x001F7914 File Offset: 0x001F5B14
	public float WorkbenchLevel()
	{
		return (float)this.parentBench.Workbenchlevel;
	}

	// Token: 0x06005905 RID: 22789 RVA: 0x001F7924 File Offset: 0x001F5B24
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			basePlayer.metabolism.ForceUpdateWorkbenchFlags();
		}
	}

	// Token: 0x06005906 RID: 22790 RVA: 0x001F7950 File Offset: 0x001F5B50
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			basePlayer.metabolism.ForceUpdateWorkbenchFlags();
		}
	}

	// Token: 0x040046A6 RID: 18086
	public global::Workbench parentBench;
}
