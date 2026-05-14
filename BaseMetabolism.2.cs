using System;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x0200086C RID: 2156
public abstract class BaseMetabolism<T> : global::EntityComponent<T> where T : global::BaseCombatEntity
{
	// Token: 0x060049B5 RID: 18869 RVA: 0x001AE8E4 File Offset: 0x001ACAE4
	public virtual void Reset()
	{
		this.calories.Reset();
		this.hydration.Reset();
		this.heartrate.Reset();
	}

	// Token: 0x060049B6 RID: 18870 RVA: 0x001AE908 File Offset: 0x001ACB08
	protected virtual void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.owner = default(T);
	}

	// Token: 0x060049B7 RID: 18871 RVA: 0x001AE920 File Offset: 0x001ACB20
	public virtual void ServerInit(T owner)
	{
		this.Reset();
		this.owner = owner;
	}

	// Token: 0x060049B8 RID: 18872 RVA: 0x001AE930 File Offset: 0x001ACB30
	public virtual void ServerUpdate(global::BaseCombatEntity ownerEntity, float delta)
	{
		this.timeSinceLastMetabolism += delta;
		if (this.timeSinceLastMetabolism <= ConVar.Server.metabolismtick)
		{
			return;
		}
		if (this.owner && !this.owner.IsDead())
		{
			this.RunMetabolism(ownerEntity, this.timeSinceLastMetabolism);
			this.DoMetabolismDamage(ownerEntity, this.timeSinceLastMetabolism);
		}
		this.timeSinceLastMetabolism = 0f;
	}

	// Token: 0x060049B9 RID: 18873 RVA: 0x001AE9A4 File Offset: 0x001ACBA4
	protected virtual void DoMetabolismDamage(global::BaseCombatEntity ownerEntity, float delta)
	{
		if (this.calories.value <= 20f)
		{
			using (TimeWarning.New("Calories Hurt", 0))
			{
				ownerEntity.Hurt(Mathf.InverseLerp(20f, 0f, this.calories.value) * delta * 0.083333336f, Rust.DamageType.Hunger, null, true);
			}
		}
		if (this.hydration.value <= 20f)
		{
			using (TimeWarning.New("Hyration Hurt", 0))
			{
				ownerEntity.Hurt(Mathf.InverseLerp(20f, 0f, this.hydration.value) * delta * 0.13333334f, Rust.DamageType.Thirst, null, true);
			}
		}
	}

	// Token: 0x060049BA RID: 18874 RVA: 0x001AEA78 File Offset: 0x001ACC78
	protected virtual void RunMetabolism(global::BaseCombatEntity ownerEntity, float delta)
	{
		if (this.calories.value > 200f)
		{
			ownerEntity.Heal(Mathf.InverseLerp(200f, 1000f, this.calories.value) * delta * 0.016666668f);
		}
		if (this.hydration.value > 200f)
		{
			ownerEntity.Heal(Mathf.InverseLerp(200f, 1000f, this.hydration.value) * delta * 0.016666668f);
		}
		this.hydration.MoveTowards(0f, delta * 0.008333334f);
		this.calories.MoveTowards(0f, delta * 0.016666668f);
		this.heartrate.MoveTowards(0.05f, delta * 0.016666668f);
	}

	// Token: 0x060049BB RID: 18875 RVA: 0x001AEB40 File Offset: 0x001ACD40
	public virtual void ApplyChange(global::MetabolismAttribute.Type type, float amount, float time)
	{
		global::MetabolismAttribute metabolismAttribute = this.FindAttribute(type);
		if (metabolismAttribute == null)
		{
			return;
		}
		metabolismAttribute.Add(amount);
	}

	// Token: 0x060049BC RID: 18876 RVA: 0x001AEB60 File Offset: 0x001ACD60
	public bool ShouldDie()
	{
		return this.owner && this.owner.Health() <= 0f;
	}

	// Token: 0x060049BD RID: 18877 RVA: 0x001AEB90 File Offset: 0x001ACD90
	public virtual global::MetabolismAttribute FindAttribute(global::MetabolismAttribute.Type type)
	{
		switch (type)
		{
		case global::MetabolismAttribute.Type.Calories:
			return this.calories;
		case global::MetabolismAttribute.Type.Hydration:
			return this.hydration;
		case global::MetabolismAttribute.Type.Heartrate:
			return this.heartrate;
		default:
			return null;
		}
	}

	// Token: 0x04003602 RID: 13826
	protected T owner;

	// Token: 0x04003603 RID: 13827
	public global::MetabolismAttribute calories = new global::MetabolismAttribute();

	// Token: 0x04003604 RID: 13828
	public global::MetabolismAttribute hydration = new global::MetabolismAttribute();

	// Token: 0x04003605 RID: 13829
	public global::MetabolismAttribute heartrate = new global::MetabolismAttribute();

	// Token: 0x04003606 RID: 13830
	protected float timeSinceLastMetabolism;
}
