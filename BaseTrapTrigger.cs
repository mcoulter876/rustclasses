using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000938 RID: 2360
public class BaseTrapTrigger : global::TriggerBase
{
	// Token: 0x06004DF1 RID: 19953 RVA: 0x001C421C File Offset: 0x001C241C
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

	// Token: 0x06004DF2 RID: 19954 RVA: 0x001C4260 File Offset: 0x001C2460
	internal override void OnObjectAdded(GameObject obj, Collider col)
	{
		Interface.CallHook("OnTrapSnapped", this, obj, col);
		base.OnObjectAdded(obj, col);
		this._trap.ObjectEntered(obj);
	}

	// Token: 0x06004DF3 RID: 19955 RVA: 0x001C4284 File Offset: 0x001C2484
	public override void OnEmpty()
	{
		base.OnEmpty();
		this._trap.OnEmpty();
	}

	// Token: 0x04003B26 RID: 15142
	public global::BaseTrap _trap;
}
