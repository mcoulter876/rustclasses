using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000275 RID: 629
public class PlayerMetabolism : global::BaseMetabolism<global::BasePlayer>
{
	// Token: 0x06002928 RID: 10536 RVA: 0x00104724 File Offset: 0x00102924
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerMetabolism.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002929 RID: 10537 RVA: 0x00104764 File Offset: 0x00102964
	public override void Reset()
	{
		base.Reset();
		this.poison.Reset();
		this.radiation_level.Reset();
		this.radiation_poison.Reset();
		this.temperature.Reset();
		this.oxygen.Reset();
		this.bleeding.Reset();
		this.wetness.Reset();
		this.dirtyness.Reset();
		this.comfort.Reset();
		this.pending_health.Reset();
		this.lastConsumeTime = float.NegativeInfinity;
		this.isDirty = true;
	}

	// Token: 0x0600292A RID: 10538 RVA: 0x001047F8 File Offset: 0x001029F8
	public override void ServerUpdate(global::BaseCombatEntity ownerEntity, float delta)
	{
		base.ServerUpdate(ownerEntity, delta);
		Interface.CallHook("OnPlayerMetabolize", this, ownerEntity, delta);
		if (this.owner.IsConnected)
		{
			this.SendChangesToClient();
		}
	}

	// Token: 0x0600292B RID: 10539 RVA: 0x00104828 File Offset: 0x00102A28
	internal bool HasChanged()
	{
		bool flag = this.isDirty;
		flag = (this.calories.HasChanged() || flag);
		flag = (this.hydration.HasChanged() || flag);
		flag = (this.heartrate.HasChanged() || flag);
		flag = (this.poison.HasChanged() || flag);
		flag = (this.radiation_level.HasChanged() || flag);
		flag = (this.radiation_poison.HasChanged() || flag);
		flag = (this.temperature.HasChanged() || flag);
		flag = (this.wetness.HasChanged() || flag);
		flag = (this.dirtyness.HasChanged() || flag);
		flag = (this.comfort.HasChanged() || flag);
		return this.pending_health.HasChanged() || flag;
	}

	// Token: 0x0600292C RID: 10540 RVA: 0x001048D8 File Offset: 0x00102AD8
	protected override void DoMetabolismDamage(global::BaseCombatEntity ownerEntity, float delta)
	{
		if (this.owner.IsConnected)
		{
			base.DoMetabolismDamage(ownerEntity, delta);
			if (this.temperature.value < -20f)
			{
				this.owner.Hurt(Mathf.InverseLerp(1f, -50f, this.temperature.value) * delta * 1f, Rust.DamageType.Cold, null, true);
			}
			else if (this.temperature.value < -10f)
			{
				this.owner.Hurt(Mathf.InverseLerp(1f, -50f, this.temperature.value) * delta * 0.3f, Rust.DamageType.Cold, null, true);
			}
			else if (this.temperature.value < 1f)
			{
				this.owner.Hurt(Mathf.InverseLerp(1f, -50f, this.temperature.value) * delta * 0.1f, Rust.DamageType.Cold, null, true);
			}
			if (this.temperature.value > 60f)
			{
				this.owner.Hurt(Mathf.InverseLerp(60f, 200f, this.temperature.value) * delta * 5f, Rust.DamageType.Heat, null, true);
			}
			if (!this.owner.IsGod() && this.bleeding.value > 0f)
			{
				float num = delta * 0.33333334f;
				this.owner.Hurt(num, Rust.DamageType.Bleeding, null, true);
				this.bleeding.Subtract(num);
			}
			if (!this.owner.IsGod() && this.poison.value > 0f)
			{
				this.owner.Hurt(this.poison.value * delta * 0.1f, Rust.DamageType.Poison, null, true);
			}
			if (ConVar.Server.radiation && this.radiation_poison.value > 0f)
			{
				float num2 = (1f + Mathf.Clamp01(this.radiation_poison.value / 25f) * 5f) * (delta / 5f);
				this.owner.Hurt(num2, Rust.DamageType.Radiation, null, true);
				this.radiation_poison.Subtract(num2);
			}
		}
		if (this.oxygen.value < 0.5f)
		{
			float num3 = this.owner.IsConnected ? 1f : 0.01f;
			this.owner.Hurt(Mathf.InverseLerp(0.5f, 0f, this.oxygen.value) * delta * 20f * num3, Rust.DamageType.Drowned, null, false);
		}
	}

	// Token: 0x0600292D RID: 10541 RVA: 0x00104B4C File Offset: 0x00102D4C
	public bool SignificantBleeding()
	{
		return this.bleeding.value > 0f;
	}

	// Token: 0x0600292E RID: 10542 RVA: 0x00104B60 File Offset: 0x00102D60
	public void ForceUpdateWorkbenchFlags()
	{
		this.owner.InvalidateWorkbenchCache();
		this.UpdateWorkbenchFlags();
	}

	// Token: 0x0600292F RID: 10543 RVA: 0x00104B74 File Offset: 0x00102D74
	private void UpdateWorkbenchFlags()
	{
		float currentCraftLevel = this.owner.currentCraftLevel;
		this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.Workbench1, currentCraftLevel == 1f);
		this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.Workbench2, currentCraftLevel == 2f);
		this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.Workbench3, currentCraftLevel == 3f);
	}

	// Token: 0x06002930 RID: 10544 RVA: 0x00104BD8 File Offset: 0x00102DD8
	protected override void RunMetabolism(global::BaseCombatEntity ownerEntity, float delta)
	{
		if (Interface.CallHook("OnRunPlayerMetabolism", this, ownerEntity, delta) != null)
		{
			return;
		}
		if (this.owner.IsConnected)
		{
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			float num = this.owner.currentTemperature;
			float fTarget = this.owner.currentComfort;
			this.UpdateWorkbenchFlags();
			this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.SafeZone, this.owner.InSafeZone());
			this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.NoRespawnZone, this.owner.InNoRespawnZone());
			this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.ModifyClan, ConVar.Clan.editsRequireClanTable && this.owner.CanModifyClan());
			bool flag = activeGameMode == null || activeGameMode.allowTemperature;
			if (this.owner.IsInTutorial)
			{
				num = 25f;
			}
			if (flag)
			{
				float num2 = num + this.GetCoreTempAdjustment() - this.DeltaWet() * 34f;
				float num3 = Mathf.Clamp(this.owner.baseProtection.amounts[18] * 1.5f, -1f, 1f);
				float num4 = Mathf.InverseLerp(20f, -50f, num);
				float num5 = Mathf.InverseLerp(20f, 30f, num);
				float fTarget2 = Mathf.Clamp(num2 + num4 * 70f * num3 + num5 * 10f * Mathf.Abs(num3) + this.heartrate.value * 5f, this.GetCoreTempMin(), this.GetCoreTempMax());
				this.temperature.MoveTowards(fTarget2, delta * 5f);
			}
			else
			{
				this.temperature.value = 25f;
			}
			if (this.temperature.value >= 40f)
			{
				fTarget = 0f;
			}
			this.comfort.MoveTowards(fTarget, delta / 5f);
			float num6 = 0.6f + 0.4f * this.comfort.value;
			if (this.calories.value > 100f && this.owner.healthFraction < num6 && this.radiation_poison.Fraction() < 0.25f && this.owner.SecondsSinceAttacked > 10f && !this.SignificantBleeding() && this.temperature.value >= 10f && this.hydration.value > 40f)
			{
				float num7 = Mathf.InverseLerp(this.calories.min, this.calories.max, this.calories.value);
				float num8 = 5f;
				float num9 = num8 * this.owner.MaxHealth() * 0.8f / 600f;
				num9 += num9 * num7 * 0.5f;
				float num10 = num9 / num8;
				num10 += num10 * this.comfort.value * 6f;
				ownerEntity.Heal(num10 * delta);
				this.calories.Subtract(num9 * delta);
				this.hydration.Subtract(num9 * delta * 0.2f);
			}
			float num11 = this.owner.estimatedSpeed2D / this.owner.GetMaxSpeed() * 0.75f;
			float fTarget3 = Mathf.Clamp(0.05f + num11, 0f, 1f);
			this.heartrate.MoveTowards(fTarget3, delta * 0.1f);
			if (!this.owner.IsGod())
			{
				float num12 = this.heartrate.Fraction() * 0.375f;
				this.calories.MoveTowards(0f, delta * num12);
				float num13 = 0.008333334f;
				num13 += Mathf.InverseLerp(40f, 60f, this.temperature.value) * 0.083333336f;
				num13 += this.heartrate.value * 0.06666667f;
				this.hydration.MoveTowards(0f, delta * num13);
			}
			bool b = this.hydration.Fraction() <= 0f || this.radiation_poison.value >= 100f;
			this.owner.SetPlayerFlag(global::BasePlayer.PlayerFlags.NoSprint, b);
			if (this.temperature.value > 40f)
			{
				this.hydration.Add(Mathf.InverseLerp(40f, 200f, this.temperature.value) * delta * -1f);
			}
			if (this.temperature.value < 10f)
			{
				float num14 = Mathf.InverseLerp(20f, -100f, this.temperature.value);
				this.heartrate.MoveTowards(Mathf.Lerp(0.2f, 1f, num14), delta * 2f * num14);
			}
			float f = 0f;
			float f2 = 0f;
			if (this.owner.IsOutside(this.owner.eyes.position))
			{
				f = global::Climate.GetRain(this.owner.eyes.position) * ConVar.Weather.wetness_rain;
				f2 = global::Climate.GetSnow(this.owner.eyes.position) * ConVar.Weather.wetness_snow;
			}
			bool flag2 = this.owner.baseProtection.amounts[4] > 0f;
			float num15 = this.owner.currentEnvironmentalWetness;
			num15 = Mathf.Clamp(num15, 0f, 0.8f);
			float num16 = this.owner.WaterFactor();
			if (!flag2 && num16 > 0f)
			{
				this.wetness.value = Mathf.Max(this.wetness.value, Mathf.Clamp(num16, this.wetness.min, this.wetness.max));
			}
			float num17 = Mathx.Max(this.wetness.value, f, f2, num15);
			num17 = Mathf.Min(num17, flag2 ? 0f : num17);
			this.wetness.MoveTowards(num17, delta * 0.05f);
			if (num16 < this.wetness.value && num15 <= 0f)
			{
				this.wetness.MoveTowards(0f, delta * 0.2f * Mathf.InverseLerp(0f, 100f, num));
			}
			this.poison.MoveTowards(0f, delta * 0.5555556f);
			if (this.wetness.Fraction() > 0.4f && this.owner.estimatedSpeed > 0.25f && this.radiation_level.Fraction() == 0f)
			{
				this.radiation_poison.Subtract(this.radiation_poison.value * 0.2f * this.wetness.Fraction() * delta * 0.2f);
			}
			if (ConVar.Server.radiation)
			{
				if (!this.owner.IsGod())
				{
					float radiationAfterProtection = global::Radiation.GetRadiationAfterProtection(this.owner.modifiers.GetValue(global::Modifier.ModifierType.Radiation, 0f), ownerEntity.RadiationProtection());
					this.radiation_level.value = this.owner.radiationLevel + radiationAfterProtection;
					if (this.radiation_level.value > 0f)
					{
						this.radiation_poison.Add(this.radiation_level.value * delta);
					}
				}
				else if (this.radiation_level.value > 0f)
				{
					this.radiation_level.value = 0f;
					this.radiation_poison.value = 0f;
				}
			}
			if (this.pending_health.value > 0f)
			{
				float num18 = 1f + this.owner.modifiers.GetValue(global::Modifier.ModifierType.MetabolismBooster, 0f);
				float num19 = Mathf.Min(1f * delta * num18, this.pending_health.value);
				ownerEntity.Heal(num19);
				if (ownerEntity.healthFraction == 1f)
				{
					this.pending_health.value = 0f;
				}
				else
				{
					this.pending_health.Subtract(num19);
				}
			}
		}
		float num20 = this.owner.AirFactor();
		float num21 = (num20 > this.oxygen.value) ? 1f : 0.1f;
		this.oxygen.MoveTowards(num20, delta * num21);
	}

	// Token: 0x06002931 RID: 10545 RVA: 0x001053EC File Offset: 0x001035EC
	private float GetCoreTempAdjustment()
	{
		if (this.owner == null)
		{
			return 0f;
		}
		global::PlayerModifiers modifiers = this.owner.modifiers;
		if (modifiers == null)
		{
			return 0f;
		}
		return 0f + modifiers.GetValue(global::Modifier.ModifierType.Warming, 0f) + modifiers.GetValue(global::Modifier.ModifierType.Cooling, 0f);
	}

	// Token: 0x06002932 RID: 10546 RVA: 0x00105448 File Offset: 0x00103648
	private float GetCoreTempMin()
	{
		if (this.owner == null)
		{
			return this.temperature.min;
		}
		global::PlayerModifiers modifiers = this.owner.modifiers;
		if (modifiers == null)
		{
			return this.temperature.min;
		}
		return modifiers.GetValue(global::Modifier.ModifierType.CoreTemperatureMinAdjustment, this.temperature.min);
	}

	// Token: 0x06002933 RID: 10547 RVA: 0x001054A4 File Offset: 0x001036A4
	private float GetCoreTempMax()
	{
		if (this.owner == null)
		{
			return this.temperature.max;
		}
		global::PlayerModifiers modifiers = this.owner.modifiers;
		if (modifiers == null)
		{
			return this.temperature.max;
		}
		return modifiers.GetValue(global::Modifier.ModifierType.CoreTemperatureMaxAdjustment, this.temperature.max);
	}

	// Token: 0x06002934 RID: 10548 RVA: 0x00105500 File Offset: 0x00103700
	private float DeltaHot()
	{
		return Mathf.InverseLerp(20f, 100f, this.temperature.value);
	}

	// Token: 0x06002935 RID: 10549 RVA: 0x0010551C File Offset: 0x0010371C
	private float DeltaCold()
	{
		return Mathf.InverseLerp(20f, -50f, this.temperature.value);
	}

	// Token: 0x06002936 RID: 10550 RVA: 0x00105538 File Offset: 0x00103738
	private float DeltaWet()
	{
		return this.wetness.value;
	}

	// Token: 0x06002937 RID: 10551 RVA: 0x00105548 File Offset: 0x00103748
	public void UseHeart(float frate)
	{
		if (this.heartrate.value > frate)
		{
			this.heartrate.Add(frate);
			return;
		}
		this.heartrate.value = frate;
	}

	// Token: 0x06002938 RID: 10552 RVA: 0x00105574 File Offset: 0x00103774
	public void SendChangesToClient()
	{
		if (!this.HasChanged())
		{
			return;
		}
		this.isDirty = false;
		using (ProtoBuf.PlayerMetabolism playerMetabolism = this.Save())
		{
			base.baseEntity.ClientRPC(global::RpcTarget.PlayerAndSpectators("UpdateMetabolism", base.baseEntity), playerMetabolism);
		}
	}

	// Token: 0x06002939 RID: 10553 RVA: 0x001055D0 File Offset: 0x001037D0
	public override void ApplyChange(global::MetabolismAttribute.Type type, float amount, float time)
	{
		global::MetabolismAttribute metabolismAttribute = this.FindAttribute(type);
		if (metabolismAttribute == null)
		{
			return;
		}
		metabolismAttribute.Add(amount);
	}

	// Token: 0x0600293A RID: 10554 RVA: 0x001055F0 File Offset: 0x001037F0
	public bool CanConsume()
	{
		return (!this.owner || !this.owner.IsHeadUnderwater()) && UnityEngine.Time.time - this.lastConsumeTime > 1f;
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x00105624 File Offset: 0x00103824
	public void MarkConsumption()
	{
		this.lastConsumeTime = UnityEngine.Time.time;
	}

	// Token: 0x0600293C RID: 10556 RVA: 0x00105634 File Offset: 0x00103834
	public ProtoBuf.PlayerMetabolism Save()
	{
		ProtoBuf.PlayerMetabolism playerMetabolism = Facepunch.Pool.Get<ProtoBuf.PlayerMetabolism>();
		playerMetabolism.calories = this.calories.value;
		playerMetabolism.hydration = this.hydration.value;
		playerMetabolism.heartrate = this.heartrate.value;
		playerMetabolism.temperature = this.temperature.value;
		playerMetabolism.radiation_level = this.radiation_level.value;
		playerMetabolism.radiation_poisoning = this.radiation_poison.value;
		playerMetabolism.wetness = this.wetness.value;
		playerMetabolism.dirtyness = this.dirtyness.value;
		playerMetabolism.oxygen = this.oxygen.value;
		playerMetabolism.bleeding = this.bleeding.value;
		playerMetabolism.comfort = this.comfort.value;
		playerMetabolism.poison = this.poison.value;
		playerMetabolism.pending_health = this.pending_health.value;
		if (this.owner)
		{
			playerMetabolism.health = this.owner.Health();
		}
		return playerMetabolism;
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x00105744 File Offset: 0x00103944
	public void Load(ProtoBuf.PlayerMetabolism s)
	{
		this.calories.SetValue(s.calories);
		this.hydration.SetValue(s.hydration);
		this.comfort.SetValue(s.comfort);
		this.heartrate.value = s.heartrate;
		this.temperature.value = s.temperature;
		this.radiation_level.value = s.radiation_level;
		this.radiation_poison.value = s.radiation_poisoning;
		this.wetness.value = s.wetness;
		this.dirtyness.value = s.dirtyness;
		this.oxygen.value = s.oxygen;
		this.bleeding.value = s.bleeding;
		this.poison.value = s.poison;
		this.pending_health.value = s.pending_health;
		if (this.owner)
		{
			this.owner.health = s.health;
		}
	}

	// Token: 0x0600293E RID: 10558 RVA: 0x0010584C File Offset: 0x00103A4C
	public void SetAttribute(global::MetabolismAttribute.Type type, float amount)
	{
		global::MetabolismAttribute metabolismAttribute = this.FindAttribute(type);
		if (metabolismAttribute == null)
		{
			return;
		}
		float num = metabolismAttribute.value - amount;
		metabolismAttribute.Add(-num);
	}

	// Token: 0x0600293F RID: 10559 RVA: 0x00105878 File Offset: 0x00103A78
	public override global::MetabolismAttribute FindAttribute(global::MetabolismAttribute.Type type)
	{
		switch (type)
		{
		case global::MetabolismAttribute.Type.Poison:
			return this.poison;
		case global::MetabolismAttribute.Type.Radiation:
			return this.radiation_poison;
		case global::MetabolismAttribute.Type.Bleeding:
			return this.bleeding;
		case global::MetabolismAttribute.Type.HealthOverTime:
			return this.pending_health;
		}
		return base.FindAttribute(type);
	}

	// Token: 0x04001679 RID: 5753
	public const float HotThreshold = 40f;

	// Token: 0x0400167A RID: 5754
	public const float ColdThreshold = 5f;

	// Token: 0x0400167B RID: 5755
	public const float OxygenHurtThreshold = 0.5f;

	// Token: 0x0400167C RID: 5756
	public const float OxygenDepleteTime = 10f;

	// Token: 0x0400167D RID: 5757
	public const float OxygenRefillTime = 1f;

	// Token: 0x0400167E RID: 5758
	public global::MetabolismAttribute temperature = new global::MetabolismAttribute();

	// Token: 0x0400167F RID: 5759
	public global::MetabolismAttribute poison = new global::MetabolismAttribute();

	// Token: 0x04001680 RID: 5760
	public global::MetabolismAttribute radiation_level = new global::MetabolismAttribute();

	// Token: 0x04001681 RID: 5761
	public global::MetabolismAttribute radiation_poison = new global::MetabolismAttribute();

	// Token: 0x04001682 RID: 5762
	public global::MetabolismAttribute wetness = new global::MetabolismAttribute();

	// Token: 0x04001683 RID: 5763
	public global::MetabolismAttribute dirtyness = new global::MetabolismAttribute();

	// Token: 0x04001684 RID: 5764
	public global::MetabolismAttribute oxygen = new global::MetabolismAttribute();

	// Token: 0x04001685 RID: 5765
	public global::MetabolismAttribute bleeding = new global::MetabolismAttribute();

	// Token: 0x04001686 RID: 5766
	public global::MetabolismAttribute comfort = new global::MetabolismAttribute();

	// Token: 0x04001687 RID: 5767
	public global::MetabolismAttribute pending_health = new global::MetabolismAttribute();

	// Token: 0x04001688 RID: 5768
	public bool isDirty;

	// Token: 0x04001689 RID: 5769
	private float lastConsumeTime;
}
