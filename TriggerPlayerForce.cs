using System;
using UnityEngine;

// Token: 0x02000B96 RID: 2966
public class TriggerPlayerForce : global::TriggerBase, IServerComponent
{
	// Token: 0x060058B9 RID: 22713 RVA: 0x001F639C File Offset: 0x001F459C
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity != null && baseEntity.isServer)
		{
			return baseEntity.gameObject;
		}
		return null;
	}

	// Token: 0x060058BA RID: 22714 RVA: 0x001F63E0 File Offset: 0x001F45E0
	internal override void OnObjects()
	{
		base.InvokeRepeatingFixedTime(new Action(this.ProcessContentsFixed));
		base.InvokeRepeating(new Action(this.HackDisableTick), 0f, 3.75f);
	}

	// Token: 0x060058BB RID: 22715 RVA: 0x001F6410 File Offset: 0x001F4610
	internal override void OnEmpty()
	{
		base.OnEmpty();
		base.CancelInvokeFixedTime(new Action(this.ProcessContentsFixed));
		base.CancelInvoke(new Action(this.HackDisableTick));
	}

	// Token: 0x060058BC RID: 22716 RVA: 0x001F643C File Offset: 0x001F463C
	protected override void OnDisable()
	{
		base.CancelInvoke(new Action(this.HackDisableTick));
		base.OnDisable();
	}

	// Token: 0x060058BD RID: 22717 RVA: 0x001F6458 File Offset: 0x001F4658
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		ent.ApplyInheritedVelocity(Vector3.zero);
	}

	// Token: 0x060058BE RID: 22718 RVA: 0x001F646C File Offset: 0x001F466C
	private void HackDisableTick()
	{
		if (this.entityContents == null || !base.enabled)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (this.IsInterested(baseEntity))
			{
				global::BasePlayer basePlayer = baseEntity.ToPlayer();
				if (basePlayer != null && !basePlayer.IsNpc)
				{
					basePlayer.PauseVehicleNoClipDetection(4f);
					basePlayer.PauseSpeedHackDetection(4f);
				}
			}
		}
	}

	// Token: 0x060058BF RID: 22719 RVA: 0x001F6500 File Offset: 0x001F4700
	private void ProcessContentsFixed()
	{
		if (this.entityContents == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if ((!this.requireUpAxis || Vector3.Dot(baseEntity.transform.up, base.transform.up) >= 0f) && this.IsInterested(baseEntity))
			{
				Vector3 velocity = this.GetPushVelocity(baseEntity.gameObject);
				baseEntity.ApplyInheritedVelocity(velocity);
			}
		}
	}

	// Token: 0x060058C0 RID: 22720 RVA: 0x001F659C File Offset: 0x001F479C
	private Vector3 GetPushVelocity(GameObject obj)
	{
		Vector3 position = obj.transform.position;
		Vector3 a = Vector3.zero;
		if (this.pushDown)
		{
			a = -this.triggerCollider.transform.up;
		}
		else
		{
			a = position - this.triggerCollider.bounds.center;
			a.Normalize();
			a.y = 0.2f;
			a.Normalize();
		}
		return a * this.pushVelocity;
	}

	// Token: 0x060058C1 RID: 22721 RVA: 0x001F661C File Offset: 0x001F481C
	private bool IsInterested(global::BaseEntity entity)
	{
		if (entity == null || entity.isClient)
		{
			return false;
		}
		global::BasePlayer basePlayer = entity.ToPlayer();
		return !(basePlayer != null) || (((!basePlayer.IsAdmin && !basePlayer.IsDeveloper) || !basePlayer.IsFlying) && (basePlayer != null && basePlayer.IsAlive()) && !basePlayer.isMounted);
	}

	// Token: 0x04004676 RID: 18038
	public Collider triggerCollider;

	// Token: 0x04004677 RID: 18039
	public float pushVelocity = 5f;

	// Token: 0x04004678 RID: 18040
	public bool requireUpAxis;

	// Token: 0x04004679 RID: 18041
	public bool pushDown;

	// Token: 0x0400467A RID: 18042
	private const float HACK_DISABLE_TIME = 4f;
}
