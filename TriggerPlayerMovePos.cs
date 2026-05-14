using System;
using UnityEngine;

// Token: 0x02000B97 RID: 2967
public class TriggerPlayerMovePos : global::TriggerBase, IServerComponent
{
	// Token: 0x060058C3 RID: 22723 RVA: 0x001F6698 File Offset: 0x001F4898
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity != null)
		{
			return baseEntity.gameObject;
		}
		return null;
	}

	// Token: 0x060058C4 RID: 22724 RVA: 0x001F66D4 File Offset: 0x001F48D4
	internal override void OnObjects()
	{
		base.InvokeRepeating(new Action(this.HackDisableTick), 0f, 1.25f);
	}

	// Token: 0x060058C5 RID: 22725 RVA: 0x001F66F4 File Offset: 0x001F48F4
	internal override void OnEmpty()
	{
		base.OnEmpty();
		base.CancelInvoke(new Action(this.HackDisableTick));
	}

	// Token: 0x060058C6 RID: 22726 RVA: 0x001F6710 File Offset: 0x001F4910
	protected override void OnDisable()
	{
		base.CancelInvoke(new Action(this.HackDisableTick));
		base.OnDisable();
	}

	// Token: 0x060058C7 RID: 22727 RVA: 0x001F672C File Offset: 0x001F492C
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
					basePlayer.PauseVehicleNoClipDetection(1.5f);
					basePlayer.PauseSpeedHackDetection(1.5f);
				}
			}
		}
	}

	// Token: 0x060058C8 RID: 22728 RVA: 0x001F67C0 File Offset: 0x001F49C0
	protected void FixedUpdate()
	{
		if (this.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.entityContents)
			{
				if (this.IsInterested(baseEntity))
				{
					global::BasePlayer basePlayer = baseEntity.ToPlayer();
					if (basePlayer != null && this.shouldPauseMarkHostile)
					{
						basePlayer.SetHostilePauseTime(2f);
					}
					baseEntity.transform.position = this.triggerCollider.bounds.center + this.relativeMoveVector;
				}
			}
		}
	}

	// Token: 0x060058C9 RID: 22729 RVA: 0x001F686C File Offset: 0x001F4A6C
	private bool IsInterested(global::BaseEntity entity)
	{
		if (entity == null || entity.isClient)
		{
			return false;
		}
		global::BasePlayer basePlayer = entity.ToPlayer();
		return !(basePlayer != null) || (((!basePlayer.IsAdmin && !basePlayer.IsDeveloper) || !basePlayer.IsFlying) && (basePlayer != null && basePlayer.IsAlive()) && !basePlayer.isMounted);
	}

	// Token: 0x0400467B RID: 18043
	public BoxCollider triggerCollider;

	// Token: 0x0400467C RID: 18044
	public Vector3 relativeMoveVector = Vector3.up;

	// Token: 0x0400467D RID: 18045
	public bool shouldPauseMarkHostile;

	// Token: 0x0400467E RID: 18046
	private const float HACK_DISABLE_TIME = 1.5f;
}
