using System;
using System.Collections.Generic;
using System.Linq;
using Rust;
using UnityEngine;

// Token: 0x02000FA6 RID: 4006
public class TriggerHurtEx : global::TriggerBase, IServerComponent, global::IHurtTrigger
{
	// Token: 0x0600691A RID: 26906 RVA: 0x002648D8 File Offset: 0x00262AD8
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
		if (baseEntity.IsNpc && baseEntity is global::NPCPlayer)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x0600691B RID: 26907 RVA: 0x00264938 File Offset: 0x00262B38
	internal void DoDamage(global::BaseEntity ent, global::TriggerHurtEx.HurtType type, List<Rust.DamageTypeEntry> damage, global::GameObjectRef effect, float multiply = 1f)
	{
		if (!this.damageEnabled)
		{
			return;
		}
		using (TimeWarning.New("TriggerHurtEx.DoDamage", 0))
		{
			if (damage != null && damage.Count > 0)
			{
				RaycastHit raycastHit;
				if (this.LOSCheck && global::GamePhysics.Trace(new Ray(base.transform.position + new Vector3(0f, 0.1f, 0f), (ent.transform.position - base.transform.position).normalized), 0f, out raycastHit, this.LOSDistance, 1218519297, QueryTriggerInteraction.Ignore, base.gameObject.ToBaseEntity(false)))
				{
					return;
				}
				global::BaseCombatEntity baseCombatEntity = ent as global::BaseCombatEntity;
				if (baseCombatEntity)
				{
					global::HitInfo hitInfo = new global::HitInfo();
					hitInfo.damageTypes.Add(damage);
					hitInfo.damageTypes.ScaleAll(multiply);
					hitInfo.DoHitEffects = true;
					hitInfo.DidHit = true;
					hitInfo.Initiator = base.gameObject.ToBaseEntity(false);
					hitInfo.PointStart = base.transform.position;
					hitInfo.PointEnd = baseCombatEntity.transform.position;
					this.ModifyHit(hitInfo);
					if (type == global::TriggerHurtEx.HurtType.Simple)
					{
						baseCombatEntity.Hurt(hitInfo);
					}
					else
					{
						baseCombatEntity.OnAttacked(hitInfo);
					}
				}
			}
			if (effect.isValid)
			{
				global::Effect.server.Run(effect.resourcePath, ent, global::StringPool.closest, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x0600691C RID: 26908 RVA: 0x00264ADC File Offset: 0x00262CDC
	protected virtual void ModifyHit(global::HitInfo info)
	{
	}

	// Token: 0x0600691D RID: 26909 RVA: 0x00264AE0 File Offset: 0x00262CE0
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (ent == null)
		{
			return;
		}
		if (this.entityAddList == null)
		{
			this.entityAddList = new List<global::BaseEntity>();
		}
		this.entityAddList.Add(ent);
		base.Invoke(new Action(this.ProcessQueues), 0.1f);
	}

	// Token: 0x0600691E RID: 26910 RVA: 0x00264B34 File Offset: 0x00262D34
	public override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (ent == null)
		{
			return;
		}
		if (this.entityLeaveList == null)
		{
			this.entityLeaveList = new List<global::BaseEntity>();
		}
		this.entityLeaveList.Add(ent);
		base.Invoke(new Action(this.ProcessQueues), 0.1f);
	}

	// Token: 0x0600691F RID: 26911 RVA: 0x00264B88 File Offset: 0x00262D88
	public override void OnObjects()
	{
		base.InvokeRepeating(new Action(this.OnTick), this.repeatRate, this.repeatRate);
	}

	// Token: 0x06006920 RID: 26912 RVA: 0x00264BA8 File Offset: 0x00262DA8
	public override void OnEmpty()
	{
		base.CancelInvoke(new Action(this.OnTick));
	}

	// Token: 0x06006921 RID: 26913 RVA: 0x00264BBC File Offset: 0x00262DBC
	private void OnTick()
	{
		this.ProcessQueues();
		if (this.entityInfo != null)
		{
			foreach (KeyValuePair<global::BaseEntity, global::TriggerHurtEx.EntityTriggerInfo> keyValuePair in this.entityInfo.ToArray<KeyValuePair<global::BaseEntity, global::TriggerHurtEx.EntityTriggerInfo>>())
			{
				if (keyValuePair.Key.IsValid())
				{
					Vector3 position = keyValuePair.Key.transform.position;
					float magnitude = (position - keyValuePair.Value.lastPosition).magnitude;
					if (magnitude > 0.01f)
					{
						keyValuePair.Value.lastPosition = position;
						this.DoDamage(keyValuePair.Key, this.hurtTypeOnMove, this.damageOnMove, this.effectOnMove, magnitude);
					}
					this.DoDamage(keyValuePair.Key, this.hurtTypeOnTimer, this.damageOnTimer, this.effectOnTimer, this.repeatRate);
				}
			}
		}
	}

	// Token: 0x06006922 RID: 26914 RVA: 0x00264CA0 File Offset: 0x00262EA0
	private void ProcessQueues()
	{
		if (this.entityAddList != null)
		{
			foreach (global::BaseEntity baseEntity in this.entityAddList)
			{
				if (baseEntity.IsValid())
				{
					this.DoDamage(baseEntity, this.hurtTypeOnEnter, this.damageOnEnter, this.effectOnEnter, 1f);
					if (this.entityInfo == null)
					{
						this.entityInfo = new Dictionary<global::BaseEntity, global::TriggerHurtEx.EntityTriggerInfo>();
					}
					if (!this.entityInfo.ContainsKey(baseEntity))
					{
						this.entityInfo.Add(baseEntity, new global::TriggerHurtEx.EntityTriggerInfo
						{
							lastPosition = baseEntity.transform.position
						});
					}
				}
			}
			this.entityAddList = null;
		}
		if (this.entityLeaveList != null)
		{
			foreach (global::BaseEntity baseEntity2 in this.entityLeaveList)
			{
				if (baseEntity2.IsValid())
				{
					this.DoDamage(baseEntity2, this.hurtTypeOnLeave, this.damageOnLeave, this.effectOnLeave, 1f);
					if (this.entityInfo != null)
					{
						this.entityInfo.Remove(baseEntity2);
						if (this.entityInfo.Count == 0)
						{
							this.entityInfo = null;
						}
					}
				}
			}
			this.entityLeaveList.Clear();
		}
	}

	// Token: 0x040058F9 RID: 22777
	public float repeatRate = 0.1f;

	// Token: 0x040058FA RID: 22778
	[Header("LOS Settings")]
	public bool LOSCheck;

	// Token: 0x040058FB RID: 22779
	public float LOSDistance = 2f;

	// Token: 0x040058FC RID: 22780
	[Header("On Enter")]
	public List<Rust.DamageTypeEntry> damageOnEnter;

	// Token: 0x040058FD RID: 22781
	public global::GameObjectRef effectOnEnter;

	// Token: 0x040058FE RID: 22782
	public global::TriggerHurtEx.HurtType hurtTypeOnEnter;

	// Token: 0x040058FF RID: 22783
	[Header("On Timer (damage per second)")]
	public List<Rust.DamageTypeEntry> damageOnTimer;

	// Token: 0x04005900 RID: 22784
	public global::GameObjectRef effectOnTimer;

	// Token: 0x04005901 RID: 22785
	public global::TriggerHurtEx.HurtType hurtTypeOnTimer;

	// Token: 0x04005902 RID: 22786
	[Header("On Move (damage per meter)")]
	public List<Rust.DamageTypeEntry> damageOnMove;

	// Token: 0x04005903 RID: 22787
	public global::GameObjectRef effectOnMove;

	// Token: 0x04005904 RID: 22788
	public global::TriggerHurtEx.HurtType hurtTypeOnMove;

	// Token: 0x04005905 RID: 22789
	[Header("On Leave")]
	public List<Rust.DamageTypeEntry> damageOnLeave;

	// Token: 0x04005906 RID: 22790
	public global::GameObjectRef effectOnLeave;

	// Token: 0x04005907 RID: 22791
	public global::TriggerHurtEx.HurtType hurtTypeOnLeave;

	// Token: 0x04005908 RID: 22792
	public bool damageEnabled = true;

	// Token: 0x04005909 RID: 22793
	internal Dictionary<global::BaseEntity, global::TriggerHurtEx.EntityTriggerInfo> entityInfo;

	// Token: 0x0400590A RID: 22794
	internal List<global::BaseEntity> entityAddList;

	// Token: 0x0400590B RID: 22795
	internal List<global::BaseEntity> entityLeaveList;

	// Token: 0x02000FA7 RID: 4007
	public enum HurtType
	{
		// Token: 0x0400590D RID: 22797
		Simple,
		// Token: 0x0400590E RID: 22798
		IncludeBleedingAndScreenShake
	}

	// Token: 0x02000FA8 RID: 4008
	public class EntityTriggerInfo
	{
		// Token: 0x0400590F RID: 22799
		public Vector3 lastPosition;
	}
}
