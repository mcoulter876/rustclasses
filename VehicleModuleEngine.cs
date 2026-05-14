using System;
using Oxide.Core;
using Rust;
using Rust.Modular;
using UnityEngine;

// Token: 0x020009BF RID: 2495
public class VehicleModuleEngine : global::VehicleModuleStorage
{
	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x060050A2 RID: 20642 RVA: 0x001D0C38 File Offset: 0x001CEE38
	public override bool HasAnEngine
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x060050A3 RID: 20643 RVA: 0x001D0C3C File Offset: 0x001CEE3C
	// (set) Token: 0x060050A4 RID: 20644 RVA: 0x001D0C44 File Offset: 0x001CEE44
	public bool IsUsable { get; set; }

	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x060050A5 RID: 20645 RVA: 0x001D0C50 File Offset: 0x001CEE50
	// (set) Token: 0x060050A6 RID: 20646 RVA: 0x001D0C58 File Offset: 0x001CEE58
	public float PerformanceFractionAcceleration { get; set; }

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x060050A7 RID: 20647 RVA: 0x001D0C64 File Offset: 0x001CEE64
	// (set) Token: 0x060050A8 RID: 20648 RVA: 0x001D0C6C File Offset: 0x001CEE6C
	public float PerformanceFractionTopSpeed { get; set; }

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x060050A9 RID: 20649 RVA: 0x001D0C78 File Offset: 0x001CEE78
	// (set) Token: 0x060050AA RID: 20650 RVA: 0x001D0C80 File Offset: 0x001CEE80
	public float PerformanceFractionFuelEconomy { get; set; }

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x060050AB RID: 20651 RVA: 0x001D0C8C File Offset: 0x001CEE8C
	// (set) Token: 0x060050AC RID: 20652 RVA: 0x001D0C94 File Offset: 0x001CEE94
	public float OverallPerformanceFraction { get; set; }

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x060050AD RID: 20653 RVA: 0x001D0CA0 File Offset: 0x001CEEA0
	public bool AtLowPerformance
	{
		get
		{
			return this.OverallPerformanceFraction <= 0.5f;
		}
	}

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x060050AE RID: 20654 RVA: 0x001D0CB4 File Offset: 0x001CEEB4
	public bool AtPeakPerformance
	{
		get
		{
			return Mathf.Approximately(this.OverallPerformanceFraction, 1f);
		}
	}

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x060050AF RID: 20655 RVA: 0x001D0CC8 File Offset: 0x001CEEC8
	public int KW
	{
		get
		{
			return this.engine.engineKW;
		}
	}

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x060050B0 RID: 20656 RVA: 0x001D0CD8 File Offset: 0x001CEED8
	public global::EngineAudioSet AudioSet
	{
		get
		{
			return this.engine.audioSet;
		}
	}

	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x060050B1 RID: 20657 RVA: 0x001D0CE8 File Offset: 0x001CEEE8
	private bool EngineIsOn
	{
		get
		{
			return base.Car != null && base.Car.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.On;
		}
	}

	// Token: 0x060050B2 RID: 20658 RVA: 0x001D0D08 File Offset: 0x001CEF08
	public override void InitShared()
	{
		base.InitShared();
		this.RefreshPerformanceStats(base.GetContainer() as Rust.Modular.EngineStorage);
	}

	// Token: 0x060050B3 RID: 20659 RVA: 0x001D0D24 File Offset: 0x001CEF24
	public override void OnEngineStateChanged(global::VehicleEngineController<global::GroundVehicle>.EngineState oldState, global::VehicleEngineController<global::GroundVehicle>.EngineState newState)
	{
		base.OnEngineStateChanged(oldState, newState);
		this.RefreshPerformanceStats(base.GetContainer() as Rust.Modular.EngineStorage);
	}

	// Token: 0x060050B4 RID: 20660 RVA: 0x001D0D40 File Offset: 0x001CEF40
	public override float GetMaxDriveForce()
	{
		if (!this.IsUsable)
		{
			return 0f;
		}
		return (float)this.engine.engineKW * 12.75f * this.PerformanceFractionTopSpeed;
	}

	// Token: 0x060050B5 RID: 20661 RVA: 0x001D0D6C File Offset: 0x001CEF6C
	public void RefreshPerformanceStats(Rust.Modular.EngineStorage engineStorage)
	{
		if (Interface.CallHook("OnEngineStatsRefresh", this, engineStorage) != null)
		{
			return;
		}
		if (engineStorage == null)
		{
			this.IsUsable = false;
			this.PerformanceFractionAcceleration = 0f;
			this.PerformanceFractionTopSpeed = 0f;
			this.PerformanceFractionFuelEconomy = 0f;
		}
		else
		{
			this.IsUsable = engineStorage.isUsable;
			this.PerformanceFractionAcceleration = this.GetPerformanceFraction(engineStorage.accelerationBoostPercent);
			this.PerformanceFractionTopSpeed = this.GetPerformanceFraction(engineStorage.topSpeedBoostPercent);
			this.PerformanceFractionFuelEconomy = this.GetPerformanceFraction(engineStorage.fuelEconomyBoostPercent);
		}
		this.OverallPerformanceFraction = (this.PerformanceFractionAcceleration + this.PerformanceFractionTopSpeed + this.PerformanceFractionFuelEconomy) / 3f;
		Interface.CallHook("OnEngineStatsRefreshed", this, engineStorage);
	}

	// Token: 0x060050B6 RID: 20662 RVA: 0x001D0E2C File Offset: 0x001CF02C
	public float GetPerformanceFraction(float statBoostPercent)
	{
		if (!this.IsUsable)
		{
			return 0f;
		}
		float num = Mathf.Lerp(0f, 0.25f, base.healthFraction);
		float num2;
		if (base.healthFraction == 0f)
		{
			num2 = 0f;
		}
		else
		{
			num2 = statBoostPercent * 0.75f;
		}
		return num + num2;
	}

	// Token: 0x060050B7 RID: 20663 RVA: 0x001D0E7C File Offset: 0x001CF07C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.RefreshPerformanceStats(base.GetContainer() as Rust.Modular.EngineStorage);
	}

	// Token: 0x060050B8 RID: 20664 RVA: 0x001D0E98 File Offset: 0x001CF098
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player);
	}

	// Token: 0x060050B9 RID: 20665 RVA: 0x001D0EA8 File Offset: 0x001CF0A8
	public override void VehicleFixedUpdate()
	{
		if (!this.isSpawned || !base.IsOnAVehicle)
		{
			return;
		}
		using (TimeWarning.New("VehicleModuleEngine.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (base.Vehicle.IsMovingOrOn && !(base.Car == null))
			{
				if (base.Car.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.On && this.IsUsable)
				{
					float num = Mathf.Lerp(this.engine.idleFuelPerSec, this.engine.maxFuelPerSec, Mathf.Abs(base.Car.GetThrottleInput()));
					num /= this.PerformanceFractionFuelEconomy;
					base.Car.TickFuel(num);
				}
			}
		}
	}

	// Token: 0x060050BA RID: 20666 RVA: 0x001D0F68 File Offset: 0x001CF168
	public override float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float maxDriveForce = this.GetMaxDriveForce();
		float bias = Mathf.Lerp(0.0002f, 0.7f, this.PerformanceFractionAcceleration);
		float num = MathEx.BiasedLerp(1f - absSpeed / topSpeed, bias);
		return maxDriveForce * num;
	}

	// Token: 0x060050BB RID: 20667 RVA: 0x001D0FA4 File Offset: 0x001CF1A4
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
		if (base.IsTransferProtected() || info.damageTypes.GetMajorityDamageType() == Rust.DamageType.Decay)
		{
			return;
		}
		float num = info.damageTypes.Total();
		Rust.Modular.EngineStorage engineStorage = base.GetContainer() as Rust.Modular.EngineStorage;
		if (engineStorage != null && num > 0f)
		{
			engineStorage.OnModuleDamaged(num);
		}
	}

	// Token: 0x060050BC RID: 20668 RVA: 0x001D1000 File Offset: 0x001CF200
	public override void OnHealthChanged(float oldValue, float newValue)
	{
		base.OnHealthChanged(oldValue, newValue);
		if (!base.isServer)
		{
			return;
		}
		this.RefreshPerformanceStats(base.GetContainer() as Rust.Modular.EngineStorage);
	}

	// Token: 0x060050BD RID: 20669 RVA: 0x001D1024 File Offset: 0x001CF224
	public override bool AdminFixUp(int tier)
	{
		if (!base.AdminFixUp(tier))
		{
			return false;
		}
		Rust.Modular.EngineStorage engineStorage = base.GetContainer() as Rust.Modular.EngineStorage;
		engineStorage.AdminAddParts(tier);
		this.RefreshPerformanceStats(engineStorage);
		return true;
	}

	// Token: 0x04003E8F RID: 16015
	[SerializeField]
	public global::VehicleModuleEngine.Engine engine;

	// Token: 0x04003E95 RID: 16021
	private const float FORCE_MULTIPLIER = 12.75f;

	// Token: 0x04003E96 RID: 16022
	private const float HEALTH_PERFORMANCE_FRACTION = 0.25f;

	// Token: 0x04003E97 RID: 16023
	private const float LOW_PERFORMANCE_THRESHOLD = 0.5f;

	// Token: 0x04003E98 RID: 16024
	private global::Sound badPerformanceLoop;

	// Token: 0x04003E99 RID: 16025
	private global::SoundModulation.Modulator badPerformancePitchModulator;

	// Token: 0x04003E9A RID: 16026
	private float prevSmokePercent;

	// Token: 0x04003E9B RID: 16027
	private const float MIN_FORCE_BIAS = 0.0002f;

	// Token: 0x04003E9C RID: 16028
	private const float MAX_FORCE_BIAS = 0.7f;

	// Token: 0x020009C0 RID: 2496
	[Serializable]
	public class Engine
	{
		// Token: 0x04003E9D RID: 16029
		[Header("Engine Stats")]
		public int engineKW;

		// Token: 0x04003E9E RID: 16030
		public float idleFuelPerSec = 0.25f;

		// Token: 0x04003E9F RID: 16031
		public float maxFuelPerSec = 0.25f;

		// Token: 0x04003EA0 RID: 16032
		[Header("Engine Audio")]
		public global::EngineAudioSet audioSet;

		// Token: 0x04003EA1 RID: 16033
		[Header("Engine FX")]
		public global::ParticleSystemContainer[] engineParticles;

		// Token: 0x04003EA2 RID: 16034
		public ParticleSystem[] exhaustSmoke;

		// Token: 0x04003EA3 RID: 16035
		public ParticleSystem[] exhaustBackfire;

		// Token: 0x04003EA4 RID: 16036
		public float exhaustSmokeMinOpacity = 0.1f;

		// Token: 0x04003EA5 RID: 16037
		public float exhaustSmokeMaxOpacity = 0.7f;

		// Token: 0x04003EA6 RID: 16038
		public float exhaustSmokeChangeRate = 0.5f;
	}
}
