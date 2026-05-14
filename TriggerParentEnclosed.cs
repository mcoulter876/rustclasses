using System;
using ConVar;
using UnityEngine;

// Token: 0x02000B90 RID: 2960
public class TriggerParentEnclosed : global::TriggerParent
{
	// Token: 0x060058AB RID: 22699 RVA: 0x001F6148 File Offset: 0x001F4348
	protected void OnEnable()
	{
		this.boxCollider = base.GetComponent<BoxCollider>();
	}

	// Token: 0x060058AC RID: 22700 RVA: 0x001F6158 File Offset: 0x001F4358
	public override bool ShouldParent(global::BaseEntity ent, bool bypassOtherTriggerCheck = false)
	{
		return base.ShouldParent(ent, bypassOtherTriggerCheck) && this.IsInside(ent, this.Padding);
	}

	// Token: 0x060058AD RID: 22701 RVA: 0x001F6174 File Offset: 0x001F4374
	internal override bool SkipOnTriggerExit(Collider collider)
	{
		if (!this.CheckBoundsOnUnparent)
		{
			return false;
		}
		if (!ConVar.Debugging.checkparentingtriggers)
		{
			return false;
		}
		global::BaseEntity baseEntity = collider.ToBaseEntity(false);
		return !(baseEntity == null) && this.IsInside(baseEntity, 0f);
	}

	// Token: 0x060058AE RID: 22702 RVA: 0x001F61B4 File Offset: 0x001F43B4
	public bool IsInside(global::BaseEntity ent, float padding)
	{
		Bounds bounds = new Bounds(this.boxCollider.center, this.boxCollider.size);
		if (padding > 0f)
		{
			bounds.Expand(padding);
		}
		OBB obb = new OBB(this.boxCollider.transform, bounds);
		Vector3 target = (this.intersectionMode == global::TriggerParentEnclosed.TriggerMode.TriggerPoint) ? ent.TriggerPoint() : ent.PivotPoint();
		return obb.Contains(target);
	}

	// Token: 0x0400466A RID: 18026
	public float Padding;

	// Token: 0x0400466B RID: 18027
	[Tooltip("AnyIntersect: Look for any intersection with the trigger. OriginIntersect: Only consider objects in the trigger if their origin is inside")]
	public global::TriggerParentEnclosed.TriggerMode intersectionMode;

	// Token: 0x0400466C RID: 18028
	public bool CheckBoundsOnUnparent;

	// Token: 0x0400466D RID: 18029
	public BoxCollider boxCollider;

	// Token: 0x02000B91 RID: 2961
	public enum TriggerMode
	{
		// Token: 0x0400466F RID: 18031
		TriggerPoint,
		// Token: 0x04004670 RID: 18032
		PivotPoint
	}
}
