using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200037A RID: 890
public class TriggerSplashable : global::TriggerBase
{
	// Token: 0x06003529 RID: 13609 RVA: 0x00152670 File Offset: 0x00150870
	internal override GameObject InterestedInObject(GameObject obj)
	{
		if (obj.GetComponent<global::ISplashable>() == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null || baseEntity.isClient)
		{
			return null;
		}
		return base.InterestedInObject(obj);
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x001526AC File Offset: 0x001508AC
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (this.visibleState.ContainsKey(ent))
		{
			this.visibleState.Remove(ent);
		}
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x001526D0 File Offset: 0x001508D0
	public bool ShouldCheckLineOfSight(global::BaseEntity ent)
	{
		Vector3 position = ent.transform.position;
		return !this.visibleState.ContainsKey(ent) || (this.visibleState[ent].Item2 - position).sqrMagnitude > 1f;
	}

	// Token: 0x0600352C RID: 13612 RVA: 0x00152720 File Offset: 0x00150920
	public bool HasLineOfSight(global::BaseEntity ent)
	{
		return this.visibleState.ContainsKey(ent) && this.visibleState[ent].Item1;
	}

	// Token: 0x0600352D RID: 13613 RVA: 0x00152744 File Offset: 0x00150944
	public void RecordLineOfSight(global::BaseEntity ent, bool state)
	{
		if (this.visibleState.ContainsKey(ent))
		{
			this.visibleState[ent] = new ValueTuple<bool, Vector3>(state, ent.transform.position);
			return;
		}
		this.visibleState.Add(ent, new ValueTuple<bool, Vector3>(state, ent.transform.position));
	}

	// Token: 0x04001FB2 RID: 8114
	public CapsuleCollider Capsule;

	// Token: 0x04001FB3 RID: 8115
	[TupleElementNames(new string[]
	{
		"visible",
		"lastCheckPos"
	})]
	private ListDictionary<global::BaseEntity, ValueTuple<bool, Vector3>> visibleState = new ListDictionary<global::BaseEntity, ValueTuple<bool, Vector3>>();
}
