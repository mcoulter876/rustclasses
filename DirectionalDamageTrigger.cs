using System;
using System.Collections.Generic;
using System.Linq;
using Rust;
using UnityEngine;

// Token: 0x020006BD RID: 1725
public class DirectionalDamageTrigger : global::TriggerBase
{
	// Token: 0x0600427F RID: 17023 RVA: 0x00190F04 File Offset: 0x0018F104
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
		if (!(baseEntity is global::BaseCombatEntity))
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06004280 RID: 17024 RVA: 0x00190F54 File Offset: 0x0018F154
	public override void OnObjects()
	{
		base.InvokeRepeating(new Action(this.OnTick), this.repeatRate, this.repeatRate);
	}

	// Token: 0x06004281 RID: 17025 RVA: 0x00190F74 File Offset: 0x0018F174
	public override void OnEmpty()
	{
		base.CancelInvoke(new Action(this.OnTick));
	}

	// Token: 0x06004282 RID: 17026 RVA: 0x00190F88 File Offset: 0x0018F188
	private void OnTick()
	{
		if (this.attackEffect.isValid)
		{
			global::Effect.server.Run(this.attackEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (this.entityContents == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.entityContents.ToArray<global::BaseEntity>())
		{
			if (baseEntity.IsValid())
			{
				global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
				if (!(baseCombatEntity == null))
				{
					global::HitInfo hitInfo = new global::HitInfo();
					hitInfo.damageTypes.Add(this.damageType);
					hitInfo.DoHitEffects = true;
					hitInfo.DidHit = true;
					hitInfo.PointStart = base.transform.position;
					hitInfo.PointEnd = baseCombatEntity.transform.position;
					baseCombatEntity.Hurt(hitInfo);
				}
			}
		}
	}

	// Token: 0x04002F7F RID: 12159
	public float repeatRate = 1f;

	// Token: 0x04002F80 RID: 12160
	public List<Rust.DamageTypeEntry> damageType;

	// Token: 0x04002F81 RID: 12161
	public global::GameObjectRef attackEffect;
}
