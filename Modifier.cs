using System;
using System.Text;
using Facepunch;
using ProtoBuf;

// Token: 0x020008D2 RID: 2258
public class Modifier
{
	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x06004C24 RID: 19492 RVA: 0x001BB760 File Offset: 0x001B9960
	// (set) Token: 0x06004C25 RID: 19493 RVA: 0x001BB768 File Offset: 0x001B9968
	public global::Modifier.ModifierType Type { get; private set; }

	// Token: 0x170005B3 RID: 1459
	// (get) Token: 0x06004C26 RID: 19494 RVA: 0x001BB774 File Offset: 0x001B9974
	// (set) Token: 0x06004C27 RID: 19495 RVA: 0x001BB77C File Offset: 0x001B997C
	public global::Modifier.ModifierSource Source { get; private set; }

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x06004C28 RID: 19496 RVA: 0x001BB788 File Offset: 0x001B9988
	// (set) Token: 0x06004C29 RID: 19497 RVA: 0x001BB790 File Offset: 0x001B9990
	public float Value { get; private set; } = 1f;

	// Token: 0x170005B5 RID: 1461
	// (get) Token: 0x06004C2A RID: 19498 RVA: 0x001BB79C File Offset: 0x001B999C
	// (set) Token: 0x06004C2B RID: 19499 RVA: 0x001BB7A4 File Offset: 0x001B99A4
	public float Duration { get; private set; } = 10f;

	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x06004C2C RID: 19500 RVA: 0x001BB7B0 File Offset: 0x001B99B0
	// (set) Token: 0x06004C2D RID: 19501 RVA: 0x001BB7B8 File Offset: 0x001B99B8
	public double TimeRemaining { get; private set; }

	// Token: 0x170005B7 RID: 1463
	// (get) Token: 0x06004C2E RID: 19502 RVA: 0x001BB7C4 File Offset: 0x001B99C4
	// (set) Token: 0x06004C2F RID: 19503 RVA: 0x001BB7CC File Offset: 0x001B99CC
	public bool Expired { get; private set; }

	// Token: 0x06004C30 RID: 19504 RVA: 0x001BB7D8 File Offset: 0x001B99D8
	public void Init(global::Modifier.ModifierType type, global::Modifier.ModifierSource source, float value, float duration, double remaining)
	{
		this.Type = type;
		this.Source = source;
		this.Value = value;
		this.Duration = duration;
		this.Expired = false;
		this.TimeRemaining = remaining;
	}

	// Token: 0x06004C31 RID: 19505 RVA: 0x001BB808 File Offset: 0x001B9A08
	public void Tick(global::BaseCombatEntity ownerEntity, double delta)
	{
		this.TimeRemaining -= delta;
		this.Expired = (this.Duration > 0f && this.TimeRemaining <= 0.0);
	}

	// Token: 0x06004C32 RID: 19506 RVA: 0x001BB844 File Offset: 0x001B9A44
	public ProtoBuf.Modifier Save()
	{
		ProtoBuf.Modifier modifier = Pool.Get<ProtoBuf.Modifier>();
		modifier.type = (int)this.Type;
		modifier.source = (int)this.Source;
		modifier.value = this.Value;
		modifier.timeRemaining = this.TimeRemaining;
		modifier.duration = this.Duration;
		return modifier;
	}

	// Token: 0x06004C33 RID: 19507 RVA: 0x001BB894 File Offset: 0x001B9A94
	public void Load(ProtoBuf.Modifier m)
	{
		this.Type = (global::Modifier.ModifierType)m.type;
		this.Source = (global::Modifier.ModifierSource)m.source;
		this.Value = m.value;
		this.TimeRemaining = m.timeRemaining;
		this.Duration = m.duration;
	}

	// Token: 0x06004C34 RID: 19508 RVA: 0x001BB8D4 File Offset: 0x001B9AD4
	public static Translate.Phrase GetPhraseForModType(global::Modifier.ModifierType type)
	{
		switch (type)
		{
		case global::Modifier.ModifierType.Wood_Yield:
			return global::Modifier.WoodYieldPhrase;
		case global::Modifier.ModifierType.Ore_Yield:
			return global::Modifier.OreYieldPhrase;
		case global::Modifier.ModifierType.Radiation_Resistance:
			return global::Modifier.RadiationResistancePhrase;
		case global::Modifier.ModifierType.Radiation_Exposure_Resistance:
			return global::Modifier.RadiationExposureResistancePhrase;
		case global::Modifier.ModifierType.Max_Health:
			return global::Modifier.MaxHealthPhrase;
		case global::Modifier.ModifierType.Scrap_Yield:
			return global::Modifier.ScrapYieldPhrase;
		case global::Modifier.ModifierType.MoveSpeed:
			return global::Modifier.MoveSpeedPhrase;
		case global::Modifier.ModifierType.ObscureVision:
			return global::Modifier.ObscureVisionPhrase;
		case global::Modifier.ModifierType.Warming:
			return global::Modifier.WarmingPhrase;
		case global::Modifier.ModifierType.Cooling:
			return global::Modifier.CoolingPhrase;
		case global::Modifier.ModifierType.CoreTemperatureMinAdjustment:
			return global::Modifier.CoreTempMinPhrase;
		case global::Modifier.ModifierType.CoreTemperatureMaxAdjustment:
			return global::Modifier.CoreTempMaxPhrase;
		case global::Modifier.ModifierType.Crafting_Quality:
			return global::Modifier.CraftingQualityPhrase;
		case global::Modifier.ModifierType.VisionCare:
			return global::Modifier.VisionCarePhrase;
		case global::Modifier.ModifierType.MetabolismBooster:
			return global::Modifier.MetabolismBoosterPhrase;
		case global::Modifier.ModifierType.Harvesting:
			return global::Modifier.HarvestingPhrase;
		case global::Modifier.ModifierType.DigestionBoost:
		case global::Modifier.ModifierType.HorseDungProductionBoost:
			return global::Modifier.DigestionBoostPhrase;
		case global::Modifier.ModifierType.FishingBoost:
			return global::Modifier.FishingBoostPhrase;
		case global::Modifier.ModifierType.Collectible_DoubleYield:
			return global::Modifier.CollectibleYieldPhrase;
		case global::Modifier.ModifierType.Farming_BetterGenes:
			return global::Modifier.Farming_BetterGenesPhrase;
		case global::Modifier.ModifierType.HorseGallopSpeed:
			return global::Modifier.HorseGallopSpeedPhrase;
		case global::Modifier.ModifierType.Comfort:
			return global::Modifier.ComfortPhrase;
		case global::Modifier.ModifierType.Clotting:
			return global::Modifier.ClottingPhrase;
		case global::Modifier.ModifierType.HunterVision:
			return global::Modifier.HunterVisionPhrase;
		case global::Modifier.ModifierType.Radiation:
			return global::Modifier.RadiationPhrase;
		default:
			throw new ArgumentOutOfRangeException("type", type, string.Format("Couldn't find a phrase for this modifier! {0}", type));
		}
	}

	// Token: 0x06004C35 RID: 19509 RVA: 0x001BBA0C File Offset: 0x001B9C0C
	public static Translate.Phrase GetPanelPhraseForModType(global::Modifier.ModifierType type)
	{
		if (type == global::Modifier.ModifierType.Farming_BetterGenes)
		{
			return global::Modifier.Farming_BetterGenesPanelPhrase;
		}
		throw new ArgumentOutOfRangeException("type", type, string.Format("Couldn't find a phrase for this modifier! {0}", type));
	}

	// Token: 0x06004C36 RID: 19510 RVA: 0x001BBA3C File Offset: 0x001B9C3C
	public static bool TryAppendModifierDescription(global::Modifier modifier, StringBuilder stringBuilder)
	{
		return global::Modifier.TryAppendModifierDescription(modifier.Type, modifier.Value, stringBuilder);
	}

	// Token: 0x06004C37 RID: 19511 RVA: 0x001BBA50 File Offset: 0x001B9C50
	public static bool TryAppendModifierDescription(global::Modifier.ModifierType type, float value, StringBuilder stringBuilder)
	{
		switch (type)
		{
		case global::Modifier.ModifierType.Warming:
			stringBuilder.Append(global::Modifier.Temperature.translated);
			stringBuilder.Append("+");
			stringBuilder.Append(value);
			return true;
		case global::Modifier.ModifierType.Cooling:
			stringBuilder.Append(global::Modifier.Temperature.translated);
			stringBuilder.Append(value);
			return true;
		case global::Modifier.ModifierType.CoreTemperatureMinAdjustment:
			stringBuilder.Append(global::Modifier.MinTemp.translated);
			stringBuilder.Append(value);
			return true;
		case global::Modifier.ModifierType.CoreTemperatureMaxAdjustment:
			stringBuilder.Append(global::Modifier.MaxTemp.translated);
			stringBuilder.Append(value);
			return true;
		default:
		{
			if (type == global::Modifier.ModifierType.Farming_BetterGenes)
			{
				stringBuilder.Append(global::Modifier.GetPhraseForModType(type).translated);
				return true;
			}
			if (type != global::Modifier.ModifierType.HorseGallopSpeed)
			{
				return false;
			}
			if (value > 0f)
			{
				stringBuilder.Append("+");
			}
			float value2 = value * 60f * 60f / 1000f;
			stringBuilder.Append(value2);
			stringBuilder.Append("km/h ");
			return true;
		}
		}
	}

	// Token: 0x06004C38 RID: 19512 RVA: 0x001BBB58 File Offset: 0x001B9D58
	public bool IsHiddenModifier()
	{
		return this.Type == global::Modifier.ModifierType.DigestionBoostTimeMod;
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x001BBB64 File Offset: 0x001B9D64
	public bool HasNegativeSource()
	{
		return this.Source == global::Modifier.ModifierSource.Dart || this.Source == global::Modifier.ModifierSource.NegativeEffect;
	}

	// Token: 0x040038A4 RID: 14500
	public static Translate.Phrase WoodYieldPhrase = new Translate.Phrase("mod.woodyield", "Wood Yield");

	// Token: 0x040038A5 RID: 14501
	public static Translate.Phrase OreYieldPhrase = new Translate.Phrase("mod.oreyield", "Ore Yield");

	// Token: 0x040038A6 RID: 14502
	public static Translate.Phrase RadiationResistancePhrase = new Translate.Phrase("mod.radiationresistance", "Radiation Resistance");

	// Token: 0x040038A7 RID: 14503
	public static Translate.Phrase RadiationExposureResistancePhrase = new Translate.Phrase("mod.radiationexposureresistance", "Radiation Exposure Resistance");

	// Token: 0x040038A8 RID: 14504
	public static Translate.Phrase MaxHealthPhrase = new Translate.Phrase("mod.maxhealth", "Max Health");

	// Token: 0x040038A9 RID: 14505
	public static Translate.Phrase ScrapYieldPhrase = new Translate.Phrase("mod.scrapyield", "Scrap Yield");

	// Token: 0x040038AA RID: 14506
	public static Translate.Phrase MoveSpeedPhrase = new Translate.Phrase("mod.movespeed", "Movement Speed");

	// Token: 0x040038AB RID: 14507
	public static Translate.Phrase ObscureVisionPhrase = new Translate.Phrase("mod.ObscureVision", "Obscure Vision");

	// Token: 0x040038AC RID: 14508
	public static Translate.Phrase RadiationPhrase = new Translate.Phrase("mod.radiation", "Radiation");

	// Token: 0x040038AD RID: 14509
	public static Translate.Phrase CraftingQualityPhrase = new Translate.Phrase("mod.craftingquality", "Crafting Quality");

	// Token: 0x040038AE RID: 14510
	public static Translate.Phrase WarmingPhrase = new Translate.Phrase("mod.warming", "Warming");

	// Token: 0x040038AF RID: 14511
	public static Translate.Phrase CoolingPhrase = new Translate.Phrase("mod.cooling", "Cooling");

	// Token: 0x040038B0 RID: 14512
	public static Translate.Phrase CoreTempMinPhrase = new Translate.Phrase("mod.coretempmin", "Min Temp");

	// Token: 0x040038B1 RID: 14513
	public static Translate.Phrase CoreTempMaxPhrase = new Translate.Phrase("mod.coretempmax", "Max Temp");

	// Token: 0x040038B2 RID: 14514
	public static Translate.Phrase VisionCarePhrase = new Translate.Phrase("mod.VisionCare", "Vision Care");

	// Token: 0x040038B3 RID: 14515
	public static Translate.Phrase MetabolismBoosterPhrase = new Translate.Phrase("mod.MetabolismBooster", "Metabolism Booster");

	// Token: 0x040038B4 RID: 14516
	public static Translate.Phrase HarvestingPhrase = new Translate.Phrase("mod.Harvesting", "Harvesting");

	// Token: 0x040038B5 RID: 14517
	public static Translate.Phrase DigestionBoostPhrase = new Translate.Phrase("mod.DigestionBoost", "Digestion Boost");

	// Token: 0x040038B6 RID: 14518
	public static Translate.Phrase FishingBoostPhrase = new Translate.Phrase("mod.FishingBoost", "Fishing Boost");

	// Token: 0x040038B7 RID: 14519
	public static Translate.Phrase CollectibleYieldPhrase = new Translate.Phrase("mod.CollectibleDoubleYield", "Double Yield Chance");

	// Token: 0x040038B8 RID: 14520
	public static Translate.Phrase Farming_BetterGenesPhrase = new Translate.Phrase("mod.Farming_BetterGenes", "Better Genes Chance");

	// Token: 0x040038B9 RID: 14521
	public static Translate.Phrase HorseGallopSpeedPhrase = new Translate.Phrase("mod.HorseGallopSpeed", "Horse Gallop Speed");

	// Token: 0x040038BA RID: 14522
	public static Translate.Phrase ComfortPhrase = new Translate.Phrase("mod.Comfort", "Comfort");

	// Token: 0x040038BB RID: 14523
	public static Translate.Phrase ClottingPhrase = new Translate.Phrase("mod.Clotting", "Clotting");

	// Token: 0x040038BC RID: 14524
	public static Translate.Phrase Temperature = new Translate.Phrase("mod.temperature", "Temperature: ");

	// Token: 0x040038BD RID: 14525
	public static Translate.Phrase MinTemp = new Translate.Phrase("mod.mintemp", "Min temperature: ");

	// Token: 0x040038BE RID: 14526
	public static Translate.Phrase MaxTemp = new Translate.Phrase("mod.maxtemp", "Max temperature: ");

	// Token: 0x040038BF RID: 14527
	public static Translate.Phrase HunterVisionPhrase = new Translate.Phrase("mod.huntervision", "Hunter Vision");

	// Token: 0x040038C0 RID: 14528
	public static Translate.Phrase Farming_BetterGenesPanelPhrase = new Translate.Phrase("mod.Farming_BetterGenes.panel", "Increase");

	// Token: 0x020008D3 RID: 2259
	public enum ModifierType
	{
		// Token: 0x040038C2 RID: 14530
		Wood_Yield,
		// Token: 0x040038C3 RID: 14531
		Ore_Yield,
		// Token: 0x040038C4 RID: 14532
		Radiation_Resistance,
		// Token: 0x040038C5 RID: 14533
		Radiation_Exposure_Resistance,
		// Token: 0x040038C6 RID: 14534
		Max_Health,
		// Token: 0x040038C7 RID: 14535
		Scrap_Yield,
		// Token: 0x040038C8 RID: 14536
		MoveSpeed,
		// Token: 0x040038C9 RID: 14537
		ObscureVision,
		// Token: 0x040038CA RID: 14538
		Warming,
		// Token: 0x040038CB RID: 14539
		Cooling,
		// Token: 0x040038CC RID: 14540
		CoreTemperatureMinAdjustment,
		// Token: 0x040038CD RID: 14541
		CoreTemperatureMaxAdjustment,
		// Token: 0x040038CE RID: 14542
		Crafting_Quality,
		// Token: 0x040038CF RID: 14543
		VisionCare,
		// Token: 0x040038D0 RID: 14544
		MetabolismBooster,
		// Token: 0x040038D1 RID: 14545
		Harvesting,
		// Token: 0x040038D2 RID: 14546
		DigestionBoost,
		// Token: 0x040038D3 RID: 14547
		FishingBoost,
		// Token: 0x040038D4 RID: 14548
		Collectible_DoubleYield,
		// Token: 0x040038D5 RID: 14549
		Farming_BetterGenes,
		// Token: 0x040038D6 RID: 14550
		HorseGallopSpeed,
		// Token: 0x040038D7 RID: 14551
		HorseDungProductionBoost,
		// Token: 0x040038D8 RID: 14552
		Comfort,
		// Token: 0x040038D9 RID: 14553
		Clotting,
		// Token: 0x040038DA RID: 14554
		HunterVision,
		// Token: 0x040038DB RID: 14555
		Radiation,
		// Token: 0x040038DC RID: 14556
		DigestionBoostTimeMod
	}

	// Token: 0x020008D4 RID: 2260
	public enum ModifierSource
	{
		// Token: 0x040038DE RID: 14558
		Tea,
		// Token: 0x040038DF RID: 14559
		Dart,
		// Token: 0x040038E0 RID: 14560
		Interaction,
		// Token: 0x040038E1 RID: 14561
		NegativeEffect,
		// Token: 0x040038E2 RID: 14562
		MedicalSyringe
	}
}
