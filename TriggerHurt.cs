using System;
using System.Linq;
using Rust;
using UnityEngine;

// Token: 0x02000B79 RID: 2937
public class TriggerHurt : global::TriggerBase, IServerComponent, global::IHurtTrigger
{
	// Token: 0x06005838 RID: 22584 RVA: 0x001F3374 File Offset: 0x001F1574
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

	// Token: 0x06005839 RID: 22585 RVA: 0x001F33B8 File Offset: 0x001F15B8
	public override void OnObjects()
	{
		base.InvokeRepeating(new Action(this.OnTick), 0f, 1f / this.DamageTickRate);
	}

	// Token: 0x0600583A RID: 22586 RVA: 0x001F33E0 File Offset: 0x001F15E0
	public override void OnEmpty()
	{
		base.CancelInvoke(new Action(this.OnTick));
	}

	// Token: 0x0600583B RID: 22587 RVA: 0x001F33F4 File Offset: 0x001F15F4
	private void OnTick()
	{
		global::BaseEntity attacker = base.gameObject.ToBaseEntity(false);
		if (this.entityContents == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.entityContents.ToArray<global::BaseEntity>())
		{
			if (baseEntity.IsValid())
			{
				global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
				if (!(baseCombatEntity == null) && this.CanHurt(baseCombatEntity))
				{
					baseCombatEntity.Hurt(this.DamagePerSecond * (1f / this.DamageTickRate), this.damageType, attacker, true);
				}
			}
		}
	}

	// Token: 0x0600583C RID: 22588 RVA: 0x001F347C File Offset: 0x001F167C
	protected virtual bool CanHurt(global::BaseCombatEntity ent)
	{
		return true;
	}

	// Token: 0x040045FC RID: 17916
	public float DamagePerSecond = 1f;

	// Token: 0x040045FD RID: 17917
	public float DamageTickRate = 4f;

	// Token: 0x040045FE RID: 17918
	public Rust.DamageType damageType;
}
