using System;
using System.Collections.Generic;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000B71 RID: 2929
public class TriggerComfort : global::TriggerBase
{
	// Token: 0x06005816 RID: 22550 RVA: 0x001F2CB0 File Offset: 0x001F0EB0
	private void OnValidate()
	{
		this.triggerSize = base.GetComponent<SphereCollider>().radius * base.transform.localScale.y;
	}

	// Token: 0x06005817 RID: 22551 RVA: 0x001F2CD4 File Offset: 0x001F0ED4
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

	// Token: 0x06005818 RID: 22552 RVA: 0x001F2D18 File Offset: 0x001F0F18
	public float CalculateComfort(Vector3 position, global::BasePlayer forPlayer = null)
	{
		float num = Vector3.Distance(base.gameObject.transform.position, position);
		float num2 = 1f - Mathf.Clamp(num - this.minComfortRange, 0f, num / (this.triggerSize - this.minComfortRange));
		bool flag = false;
		float num3 = 0f;
		foreach (global::BaseEntity baseEntity in this._entities)
		{
			if (!(baseEntity == forPlayer))
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && !basePlayer.IsNpc)
				{
					float num4 = 1f;
					if (basePlayer.IsSleeping())
					{
						num4 = 0.5f;
					}
					else if (!basePlayer.IsAlive())
					{
						num4 = 0f;
					}
					num3 += 0.25f * num4;
				}
				if (this.applyToHorses && (baseEntity is global::RidableHorse || baseEntity is global::RidableHorse) && !flag)
				{
					num3 += 0.5f;
					flag = true;
				}
			}
		}
		float num5 = 0f + num3;
		return (this.baseComfort + num5) * num2;
	}

	// Token: 0x06005819 RID: 22553 RVA: 0x001F2E44 File Offset: 0x001F1044
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		if (!(ent is global::BasePlayer) && !(ent is global::RidableHorse) && !(ent is global::RidableHorse))
		{
			return;
		}
		if (Interface.CallHook("OnEntityEnter", this, ent) != null)
		{
			return;
		}
		this._entities.Add(ent);
	}

	// Token: 0x0600581A RID: 22554 RVA: 0x001F2E7C File Offset: 0x001F107C
	public override void OnEntityLeave(global::BaseEntity ent)
	{
		if (!(ent is global::BasePlayer) && !(ent is global::RidableHorse) && !(ent is global::RidableHorse))
		{
			return;
		}
		if (Interface.CallHook("OnEntityLeave", this, ent) != null)
		{
			return;
		}
		this._entities.Remove(ent);
	}

	// Token: 0x040045E9 RID: 17897
	public float triggerSize;

	// Token: 0x040045EA RID: 17898
	public float baseComfort = 0.5f;

	// Token: 0x040045EB RID: 17899
	public float minComfortRange = 2.5f;

	// Token: 0x040045EC RID: 17900
	public bool applyToHorses;

	// Token: 0x040045ED RID: 17901
	private const float perPlayerComfortBonus = 0.25f;

	// Token: 0x040045EE RID: 17902
	private const float horseComfortBonus = 0.5f;

	// Token: 0x040045EF RID: 17903
	private const float bonusComfort = 0f;

	// Token: 0x040045F0 RID: 17904
	private List<global::BaseEntity> _entities = new List<global::BaseEntity>();
}
