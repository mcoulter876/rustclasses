using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BA1 RID: 2977
public class TriggerWakeAIZ : global::TriggerBase, IServerComponent
{
	// Token: 0x060058F7 RID: 22775 RVA: 0x001F7554 File Offset: 0x001F5754
	public void Init(global::AIInformationZone zone = null)
	{
		if (zone != null)
		{
			this.aiz = zone;
		}
		else if (this.zones == null || this.zones.Count == 0)
		{
			Transform transform = base.transform.parent;
			if (transform == null)
			{
				transform = base.transform;
			}
			this.aiz = transform.GetComponentInChildren<global::AIInformationZone>();
		}
		if (this.aiz != null && !this.aiz.wakeTriggers.Contains(this))
		{
			this.aiz.wakeTriggers.Add(this);
		}
		this.SetZonesSleeping(true);
	}

	// Token: 0x060058F8 RID: 22776 RVA: 0x001F75EC File Offset: 0x001F57EC
	protected override void Awake()
	{
		base.Awake();
		this.Init(null);
	}

	// Token: 0x060058F9 RID: 22777 RVA: 0x001F75FC File Offset: 0x001F57FC
	private void SetZonesSleeping(bool flag)
	{
		if (this.aiz != null)
		{
			if (flag)
			{
				this.aiz.SleepAI();
			}
			else
			{
				this.aiz.WakeAI();
			}
		}
		if (this.zones != null && this.zones.Count > 0)
		{
			foreach (global::AIInformationZone aiinformationZone in this.zones)
			{
				if (aiinformationZone != null)
				{
					if (flag)
					{
						aiinformationZone.SleepAI();
					}
					else
					{
						aiinformationZone.WakeAI();
					}
				}
			}
		}
	}

	// Token: 0x060058FA RID: 22778 RVA: 0x001F76A4 File Offset: 0x001F58A4
	internal override GameObject InterestedInObject(GameObject obj)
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
		global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
		if (basePlayer != null && basePlayer.IsNpc)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x060058FB RID: 22779 RVA: 0x001F7704 File Offset: 0x001F5904
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (this.aiz == null && (this.zones == null || this.zones.Count == 0))
		{
			return;
		}
		base.CancelInvoke(new Action(this.SleepAI));
		this.SetZonesSleeping(false);
	}

	// Token: 0x060058FC RID: 22780 RVA: 0x001F7758 File Offset: 0x001F5958
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (this.aiz == null && (this.zones == null || this.zones.Count == 0))
		{
			return;
		}
		if (this.entityContents == null || this.entityContents.Count == 0)
		{
			this.DelayedSleepAI();
		}
	}

	// Token: 0x060058FD RID: 22781 RVA: 0x001F77AC File Offset: 0x001F59AC
	private void DelayedSleepAI()
	{
		base.CancelInvoke(new Action(this.SleepAI));
		base.Invoke(new Action(this.SleepAI), this.SleepDelaySeconds);
	}

	// Token: 0x060058FE RID: 22782 RVA: 0x001F77D8 File Offset: 0x001F59D8
	private void SleepAI()
	{
		this.SetZonesSleeping(true);
	}

	// Token: 0x0400469E RID: 18078
	public float SleepDelaySeconds = 30f;

	// Token: 0x0400469F RID: 18079
	public List<global::AIInformationZone> zones = new List<global::AIInformationZone>();

	// Token: 0x040046A0 RID: 18080
	private global::AIInformationZone aiz;
}
