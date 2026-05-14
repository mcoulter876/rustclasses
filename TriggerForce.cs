using System;
using UnityEngine;

// Token: 0x02000B75 RID: 2933
public class TriggerForce : global::TriggerBase, IServerComponent
{
	// Token: 0x06005827 RID: 22567 RVA: 0x001F310C File Offset: 0x001F130C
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

	// Token: 0x06005828 RID: 22568 RVA: 0x001F3150 File Offset: 0x001F1350
	internal override void OnObjects()
	{
		base.OnObjects();
		base.InvokeRepeatingFixedTime(new Action(this.FixedContentsTick));
	}

	// Token: 0x06005829 RID: 22569 RVA: 0x001F316C File Offset: 0x001F136C
	internal override void OnEmpty()
	{
		base.OnEmpty();
		base.CancelInvokeFixedTime(new Action(this.FixedContentsTick));
	}

	// Token: 0x0600582A RID: 22570 RVA: 0x001F3188 File Offset: 0x001F1388
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		Vector3 vector = base.transform.TransformDirection(this.velocity);
		ent.ApplyInheritedVelocity(vector);
	}

	// Token: 0x0600582B RID: 22571 RVA: 0x001F31B8 File Offset: 0x001F13B8
	public override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		ent.ApplyInheritedVelocity(Vector3.zero);
	}

	// Token: 0x0600582C RID: 22572 RVA: 0x001F31CC File Offset: 0x001F13CC
	private void FixedContentsTick()
	{
		if (this.entityContents == null)
		{
			return;
		}
		Vector3 vector = base.transform.TransformDirection(this.velocity);
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (baseEntity != null)
			{
				baseEntity.ApplyInheritedVelocity(vector);
			}
		}
	}

	// Token: 0x040045F6 RID: 17910
	public const float GravityMultiplier = 0.1f;

	// Token: 0x040045F7 RID: 17911
	public const float VelocityLerp = 10f;

	// Token: 0x040045F8 RID: 17912
	public const float AngularDrag = 10f;

	// Token: 0x040045F9 RID: 17913
	public Vector3 velocity = Vector3.forward;
}
