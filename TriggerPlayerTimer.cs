using System;
using Rust;
using UnityEngine;

// Token: 0x02000B98 RID: 2968
public class TriggerPlayerTimer : global::TriggerBase, IServerComponent
{
	// Token: 0x060058CB RID: 22731 RVA: 0x001F68E8 File Offset: 0x001F4AE8
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj != null)
		{
			global::BaseEntity baseEntity = obj.ToBaseEntity(false);
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && baseEntity.isServer && !basePlayer.isMounted)
			{
				return baseEntity.gameObject;
			}
		}
		return obj;
	}

	// Token: 0x060058CC RID: 22732 RVA: 0x001F6934 File Offset: 0x001F4B34
	internal override void OnObjects()
	{
		base.OnObjects();
		base.Invoke(new Action(this.DamageTarget), this.TimeToDamage);
	}

	// Token: 0x060058CD RID: 22733 RVA: 0x001F6954 File Offset: 0x001F4B54
	internal override void OnEmpty()
	{
		base.OnEmpty();
		base.CancelInvoke(new Action(this.DamageTarget));
	}

	// Token: 0x060058CE RID: 22734 RVA: 0x001F6970 File Offset: 0x001F4B70
	private void DamageTarget()
	{
		bool flag = false;
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && !basePlayer.isMounted)
			{
				flag = true;
			}
		}
		if (flag && this.TargetEntity != null)
		{
			this.TargetEntity.OnAttacked(new global::HitInfo(null, this.TargetEntity, Rust.DamageType.Generic, this.DamageAmount));
		}
		base.Invoke(new Action(this.DamageTarget), this.TimeToDamage);
	}

	// Token: 0x0400467F RID: 18047
	public global::BaseEntity TargetEntity;

	// Token: 0x04004680 RID: 18048
	public float DamageAmount = 20f;

	// Token: 0x04004681 RID: 18049
	public float TimeToDamage = 3f;
}
