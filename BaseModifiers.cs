using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x020008CD RID: 2253
public abstract class BaseModifiers<T> : global::EntityComponent<T> where T : global::BaseCombatEntity
{
	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x06004BFB RID: 19451 RVA: 0x001BAD98 File Offset: 0x001B8F98
	public int ActiveModifierCount
	{
		get
		{
			return this.All.Count;
		}
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x06004BFC RID: 19452 RVA: 0x001BADA8 File Offset: 0x001B8FA8
	public int ActiveTeaCount
	{
		get
		{
			int num = 0;
			foreach (global::Modifier modifier in this.All)
			{
				if (modifier != null && modifier.Source == global::Modifier.ModifierSource.Tea)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x001BAE08 File Offset: 0x001B9008
	public void Add(List<global::ModifierDefintion> modDefs, float effectScale = 1f, float durationScale = 1f)
	{
		foreach (global::ModifierDefintion modifierDefintion in modDefs)
		{
			if (this.IsCompatible(modifierDefintion.type))
			{
				this.Add(modifierDefintion, effectScale, durationScale);
			}
		}
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x001BAE68 File Offset: 0x001B9068
	protected virtual bool IsCompatible(global::Modifier.ModifierType modType)
	{
		return true;
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x001BAE6C File Offset: 0x001B906C
	protected void Add(global::ModifierDefintion def, float effectScale = 1f, float durationScale = 1f)
	{
		global::Modifier modifier = new global::Modifier();
		modifier.Init(def.type, def.source, def.value * effectScale, def.duration * durationScale, (double)(def.duration * durationScale));
		this.Add(modifier);
	}

	// Token: 0x06004C00 RID: 19456 RVA: 0x001BAEB4 File Offset: 0x001B90B4
	protected void Add(global::Modifier modifier)
	{
		if (!this.CanAdd(modifier))
		{
			return;
		}
		int maxModifierCount = this.GetMaxModifierCount(modifier);
		if (this.GetActiveCount(modifier.Type, modifier.Source) >= maxModifierCount)
		{
			global::Modifier shortestLifeModifier = this.GetShortestLifeModifier(modifier.Type, modifier.Source);
			if (shortestLifeModifier == null)
			{
				return;
			}
			this.Remove(shortestLifeModifier);
		}
		this.All.Add(modifier);
		if (!modifier.IsHiddenModifier())
		{
			this.AdjustSourceCount(modifier.Source, 1);
		}
		this.ApplyModifierValue(modifier);
		this.SetDirty(true);
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x001BAF38 File Offset: 0x001B9138
	private void AdjustSourceCount(global::Modifier.ModifierSource source, int adjustBy)
	{
		int num;
		this.sourceCounts.TryGetValue(source, out num);
		this.sourceCounts[source] = num + 1;
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x001BAF64 File Offset: 0x001B9164
	public int GetSourceCount(global::Modifier.ModifierSource source)
	{
		return this.sourceCounts.GetValueOrDefault(source, 0);
	}

	// Token: 0x06004C03 RID: 19459 RVA: 0x001BAF74 File Offset: 0x001B9174
	private void ApplyModifierValue(global::Modifier modifier)
	{
		float value = modifier.Value;
		if (!this.totalValues.ContainsKey(modifier.Type))
		{
			this.totalValues.Add(modifier.Type, value);
		}
		else
		{
			Dictionary<global::Modifier.ModifierType, float> dictionary = this.totalValues;
			global::Modifier.ModifierType type = modifier.Type;
			dictionary[type] += value;
		}
		this.totalValues[modifier.Type] = this.GetClampedValue(modifier, this.totalValues[modifier.Type]);
	}

	// Token: 0x06004C04 RID: 19460 RVA: 0x001BAFF8 File Offset: 0x001B91F8
	private bool CanAdd(global::Modifier modifier)
	{
		if (this.All.Contains(modifier))
		{
			return false;
		}
		if (modifier.HasNegativeSource() && this.owner != null)
		{
			global::BasePlayer basePlayer = this.owner as global::BasePlayer;
			if (basePlayer != null && basePlayer.IsGod())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x001BB050 File Offset: 0x001B9250
	private int GetMaxModifiersForSourceType(global::Modifier.ModifierSource source)
	{
		if (source == global::Modifier.ModifierSource.Tea || source == global::Modifier.ModifierSource.Interaction)
		{
			return 1;
		}
		return int.MaxValue;
	}

	// Token: 0x06004C06 RID: 19462 RVA: 0x001BB060 File Offset: 0x001B9260
	protected virtual int GetMaxModifierCount(global::Modifier modifier)
	{
		if (modifier == null)
		{
			return 0;
		}
		switch (modifier.Source)
		{
		case global::Modifier.ModifierSource.Tea:
		case global::Modifier.ModifierSource.Interaction:
		case global::Modifier.ModifierSource.MedicalSyringe:
			return 1;
		}
		return int.MaxValue;
	}

	// Token: 0x06004C07 RID: 19463 RVA: 0x001BB09C File Offset: 0x001B929C
	protected virtual float GetClampedValue(global::Modifier modifier, float value)
	{
		return value;
	}

	// Token: 0x06004C08 RID: 19464 RVA: 0x001BB0A0 File Offset: 0x001B92A0
	private int GetActiveCount(global::Modifier.ModifierType type, global::Modifier.ModifierSource source)
	{
		int num = 0;
		foreach (global::Modifier modifier in this.All)
		{
			if (modifier.Type == type && modifier.Source == source)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06004C09 RID: 19465 RVA: 0x001BB108 File Offset: 0x001B9308
	private global::Modifier GetShortestLifeModifier(global::Modifier.ModifierType type, global::Modifier.ModifierSource source)
	{
		global::Modifier modifier = null;
		foreach (global::Modifier modifier2 in this.All)
		{
			if (modifier2.Type == type && modifier2.Source == source)
			{
				if (modifier == null)
				{
					modifier = modifier2;
				}
				else if (modifier2.TimeRemaining < modifier.TimeRemaining)
				{
					modifier = modifier2;
				}
			}
		}
		return modifier;
	}

	// Token: 0x06004C0A RID: 19466 RVA: 0x001BB180 File Offset: 0x001B9380
	private void Remove(global::Modifier toRemove)
	{
		bool flag = false;
		bool flag2 = false;
		global::Modifier.ModifierType type = toRemove.Type;
		foreach (global::Modifier modifier in this.All)
		{
			if (toRemove == modifier)
			{
				flag = true;
			}
			else if (modifier.Type == type)
			{
				flag2 = true;
			}
		}
		if (!flag)
		{
			return;
		}
		this.All.Remove(toRemove);
		this.AdjustSourceCount(toRemove.Source, -1);
		if (!flag2)
		{
			this.totalValues.Remove(toRemove.Type);
		}
		this.SetDirty(true);
	}

	// Token: 0x06004C0B RID: 19467 RVA: 0x001BB228 File Offset: 0x001B9428
	public void RemoveAll()
	{
		this.All.Clear();
		this.totalValues.Clear();
		this.sourceCounts.Clear();
		this.SetDirty(true);
	}

	// Token: 0x06004C0C RID: 19468 RVA: 0x001BB254 File Offset: 0x001B9454
	public void RemoveFromSource(global::Modifier.ModifierSource source)
	{
		for (int i = this.All.Count - 1; i >= 0; i--)
		{
			global::Modifier modifier = this.All[i];
			if (modifier != null && modifier.Source == source)
			{
				this.Remove(modifier);
			}
		}
	}

	// Token: 0x06004C0D RID: 19469 RVA: 0x001BB29C File Offset: 0x001B949C
	public void RemoveAllExceptFromSource(global::Modifier.ModifierSource source)
	{
		for (int i = this.All.Count - 1; i >= 0; i--)
		{
			global::Modifier modifier = this.All[i];
			if (modifier != null && modifier.Source != source)
			{
				this.Remove(modifier);
			}
		}
	}

	// Token: 0x06004C0E RID: 19470 RVA: 0x001BB2E4 File Offset: 0x001B94E4
	public float GetValue(global::Modifier.ModifierType type, float defaultValue = 0f)
	{
		float num = 1f;
		if (this.IsModifierCompatibleWithDigestionBoost(type))
		{
			num = this.GetValue(global::Modifier.ModifierType.DigestionBoost, 1f);
		}
		float num2;
		if (this.totalValues.TryGetValue(type, out num2))
		{
			return num2 * num;
		}
		return defaultValue * num;
	}

	// Token: 0x06004C0F RID: 19471 RVA: 0x001BB328 File Offset: 0x001B9528
	public void SetValue(global::Modifier.ModifierSource source, global::Modifier.ModifierType type, float value)
	{
		global::Modifier modifier = new global::Modifier();
		bool flag = false;
		foreach (global::Modifier modifier2 in this.All)
		{
			if (modifier2 != null && modifier2.Source == source && modifier2.Type == type)
			{
				modifier.Init(modifier2.Type, modifier2.Source, value, modifier2.Duration, modifier2.TimeRemaining);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			this.Add(modifier);
		}
	}

	// Token: 0x06004C10 RID: 19472 RVA: 0x001BB3C0 File Offset: 0x001B95C0
	public float GetVariableValue(global::Modifier.ModifierType type, float defaultValue)
	{
		float result;
		if (this.modifierVariables.TryGetValue(type, out result))
		{
			return result;
		}
		return defaultValue;
	}

	// Token: 0x06004C11 RID: 19473 RVA: 0x001BB3E0 File Offset: 0x001B95E0
	public void SetVariableValue(global::Modifier.ModifierType type, float value)
	{
		float num;
		if (this.modifierVariables.TryGetValue(type, out num))
		{
			this.modifierVariables[type] = value;
			return;
		}
		this.modifierVariables.Add(type, value);
	}

	// Token: 0x06004C12 RID: 19474 RVA: 0x001BB418 File Offset: 0x001B9618
	public void RemoveVariable(global::Modifier.ModifierType type)
	{
		this.modifierVariables.Remove(type);
	}

	// Token: 0x06004C13 RID: 19475 RVA: 0x001BB428 File Offset: 0x001B9628
	protected virtual void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.owner = default(T);
	}

	// Token: 0x06004C14 RID: 19476 RVA: 0x001BB440 File Offset: 0x001B9640
	public void SetDirty(bool flag)
	{
		this.dirty = flag;
	}

	// Token: 0x06004C15 RID: 19477 RVA: 0x001BB44C File Offset: 0x001B964C
	public virtual void ServerInit(T owner)
	{
		this.owner = owner;
		this.ResetTicking();
		this.RemoveAll();
	}

	// Token: 0x06004C16 RID: 19478 RVA: 0x001BB464 File Offset: 0x001B9664
	public void ResetTicking()
	{
		this.lastTickTime = UnityEngine.Time.timeAsDouble;
		this.timeSinceLastTick = 0.0;
	}

	// Token: 0x06004C17 RID: 19479 RVA: 0x001BB480 File Offset: 0x001B9680
	public virtual void ServerUpdate(global::BaseCombatEntity ownerEntity)
	{
		double num = UnityEngine.Time.timeAsDouble - this.lastTickTime;
		this.lastTickTime = UnityEngine.Time.timeAsDouble;
		this.timeSinceLastTick += num;
		if (this.timeSinceLastTick <= (double)ConVar.Server.modifierTickRate)
		{
			return;
		}
		if (this.owner != null && !this.owner.IsDead())
		{
			this.TickModifiers(ownerEntity, this.timeSinceLastTick);
		}
		this.timeSinceLastTick = 0.0;
	}

	// Token: 0x06004C18 RID: 19480 RVA: 0x001BB504 File Offset: 0x001B9704
	protected virtual void TickModifiers(global::BaseCombatEntity ownerEntity, double delta)
	{
		for (int i = this.All.Count - 1; i >= 0; i--)
		{
			global::Modifier modifier = this.All[i];
			float num = this.IsModifierCompatibleWithDigestionBoost(modifier.Type) ? this.GetValue(global::Modifier.ModifierType.DigestionBoostTimeMod, 1f) : 1f;
			modifier.Tick(ownerEntity, delta * (double)num);
			if (modifier.Expired)
			{
				this.Remove(modifier);
			}
		}
	}

	// Token: 0x06004C19 RID: 19481 RVA: 0x001BB574 File Offset: 0x001B9774
	protected bool IsModifierCompatibleWithDigestionBoost(global::Modifier.ModifierType modifierType)
	{
		return modifierType <= global::Modifier.ModifierType.Ore_Yield || modifierType == global::Modifier.ModifierType.Scrap_Yield || modifierType == global::Modifier.ModifierType.Harvesting;
	}

	// Token: 0x0400388A RID: 14474
	public List<global::Modifier> All = new List<global::Modifier>();

	// Token: 0x0400388B RID: 14475
	protected Dictionary<global::Modifier.ModifierType, float> totalValues = new Dictionary<global::Modifier.ModifierType, float>();

	// Token: 0x0400388C RID: 14476
	protected Dictionary<global::Modifier.ModifierType, float> modifierVariables = new Dictionary<global::Modifier.ModifierType, float>();

	// Token: 0x0400388D RID: 14477
	protected Dictionary<global::Modifier.ModifierSource, int> sourceCounts = new Dictionary<global::Modifier.ModifierSource, int>();

	// Token: 0x0400388E RID: 14478
	protected T owner;

	// Token: 0x0400388F RID: 14479
	protected bool dirty = true;

	// Token: 0x04003890 RID: 14480
	protected double timeSinceLastTick;

	// Token: 0x04003891 RID: 14481
	protected double lastTickTime;
}
