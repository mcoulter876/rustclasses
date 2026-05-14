using System;
using System.Collections.Generic;
using CompanionServer;
using CompanionServer.Cameras;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Network;
using Facepunch.Rcon;
using Facepunch.Rust;
using Facepunch.Rust.Profiling;
using Rust.Ai;
using Rust.Ai.Gen2;
using UnityEngine;

// Token: 0x02000072 RID: 114
public class ConsoleGen
{
	// Token: 0x04000288 RID: 648
	public static ConsoleSystem.Command[] All = new ConsoleSystem.Command[]
	{
		new ConsoleSystem.Command
		{
			Name = "overrideadventcalendarday",
			Parent = "adventcalendar",
			FullName = "adventcalendar.overrideadventcalendarday",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int overrideAdventCalendarDay = global::AdventCalendar.overrideAdventCalendarDay;
				if (overrideAdventCalendarDay < -1 || overrideAdventCalendarDay > 127)
				{
					return overrideAdventCalendarDay.ToString();
				}
				return Memoized.IntToString.Get(overrideAdventCalendarDay);
			},
			SetOveride = delegate(string str)
			{
				global::AdventCalendar.overrideAdventCalendarDay = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "overrideadventcalendarmonth",
			Parent = "adventcalendar",
			FullName = "adventcalendar.overrideadventcalendarmonth",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int overrideAdventCalendarMonth = global::AdventCalendar.overrideAdventCalendarMonth;
				if (overrideAdventCalendarMonth < -1 || overrideAdventCalendarMonth > 127)
				{
					return overrideAdventCalendarMonth.ToString();
				}
				return Memoized.IntToString.Get(overrideAdventCalendarMonth);
			},
			SetOveride = delegate(string str)
			{
				global::AdventCalendar.overrideAdventCalendarMonth = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "humanknownplayerslosupdateinterval",
			Parent = "aibrainsenses",
			FullName = "aibrainsenses.humanknownplayerslosupdateinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIBrainSenses.HumanKnownPlayersLOSUpdateInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIBrainSenses.HumanKnownPlayersLOSUpdateInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "knownplayerslosupdateinterval",
			Parent = "aibrainsenses",
			FullName = "aibrainsenses.knownplayerslosupdateinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIBrainSenses.KnownPlayersLOSUpdateInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIBrainSenses.KnownPlayersLOSUpdateInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updateinterval",
			Parent = "aibrainsenses",
			FullName = "aibrainsenses.updateinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIBrainSenses.UpdateInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIBrainSenses.UpdateInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usesimpleloscheck",
			Parent = "aiinformationzone",
			FullName = "aiinformationzone.usesimpleloscheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIInformationZone.UseSimpleLOSCheck.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIInformationZone.UseSimpleLOSCheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "burst_length",
			Parent = "aimountedweaponcontroller",
			FullName = "aimountedweaponcontroller.burst_length",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AiMountedWeaponController.burst_length.ToString()),
			SetOveride = delegate(string str)
			{
				global::AiMountedWeaponController.burst_length = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fire_rate",
			Parent = "aimountedweaponcontroller",
			FullName = "aimountedweaponcontroller.fire_rate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AiMountedWeaponController.fire_rate.ToString()),
			SetOveride = delegate(string str)
			{
				global::AiMountedWeaponController.fire_rate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "time_between_bursts",
			Parent = "aimountedweaponcontroller",
			FullName = "aimountedweaponcontroller.time_between_bursts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AiMountedWeaponController.time_between_bursts.ToString()),
			SetOveride = delegate(string str)
			{
				global::AiMountedWeaponController.time_between_bursts = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "animalframebudgetms",
			Parent = "aithinkmanager",
			FullName = "aithinkmanager.animalframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIThinkManager.animalframebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIThinkManager.animalframebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetms",
			Parent = "aithinkmanager",
			FullName = "aithinkmanager.framebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIThinkManager.framebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIThinkManager.framebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "petframebudgetms",
			Parent = "aithinkmanager",
			FullName = "aithinkmanager.petframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::AIThinkManager.petframebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AIThinkManager.petframebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ammo_update_ms",
			Parent = "autoturret",
			FullName = "autoturret.ammo_update_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on ammo updating per frame",
			Variable = true,
			GetOveride = (() => global::AutoTurret.ammo_update_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AutoTurret.ammo_update_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scan_budget_ms",
			Parent = "autoturret",
			FullName = "autoturret.scan_budget_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on target scanning per frame",
			Variable = true,
			GetOveride = (() => global::AutoTurret.scan_budget_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AutoTurret.scan_budget_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_update_ms",
			Parent = "autoturret",
			FullName = "autoturret.tick_update_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on a tick per frame",
			Variable = true,
			GetOveride = (() => global::AutoTurret.tick_update_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::AutoTurret.tick_update_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reload",
			Parent = "ballistagun",
			FullName = "ballistagun.reload",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::BallistaGun.reload(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug_eject_ai",
			Parent = "baseboat",
			FullName = "baseboat.debug_eject_ai",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseBoat.debug_eject_ai.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseBoat.debug_eject_ai = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "do_shore_drift",
			Parent = "baseboat",
			FullName = "baseboat.do_shore_drift",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseBoat.do_shore_drift.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseBoat.do_shore_drift = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drift_speed",
			Parent = "baseboat",
			FullName = "baseboat.drift_speed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseBoat.drift_speed.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseBoat.drift_speed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "generate_paths",
			Parent = "baseboat",
			FullName = "baseboat.generate_paths",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseBoat.generate_paths.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseBoat.generate_paths = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "seconds_between_shore_drift",
			Parent = "baseboat",
			FullName = "baseboat.seconds_between_shore_drift",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				int num = global::BaseBoat.seconds_between_shore_drift(arg);
				arg.ReplyWithObject(num);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "seconds_until_shore_drift",
			Parent = "baseboat",
			FullName = "baseboat.seconds_until_shore_drift",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				int num = global::BaseBoat.seconds_until_shore_drift(arg);
				arg.ReplyWithObject(num);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxactivefireworks",
			Parent = "basefirework",
			FullName = "basefirework.maxactivefireworks",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxActiveFireworks = global::BaseFirework.maxActiveFireworks;
				if (maxActiveFireworks < -1 || maxActiveFireworks > 127)
				{
					return maxActiveFireworks.ToString();
				}
				return Memoized.IntToString.Get(maxActiveFireworks);
			},
			SetOveride = delegate(string str)
			{
				global::BaseFirework.maxActiveFireworks = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forcefail",
			Parent = "basefishingrod",
			FullName = "basefishingrod.forcefail",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseFishingRod.ForceFail.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseFishingRod.ForceFail = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forcesuccess",
			Parent = "basefishingrod",
			FullName = "basefishingrod.forcesuccess",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseFishingRod.ForceSuccess.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseFishingRod.ForceSuccess = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "immediatehook",
			Parent = "basefishingrod",
			FullName = "basefishingrod.immediatehook",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseFishingRod.ImmediateHook.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseFishingRod.ImmediateHook = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "detectlongrangetick",
			Parent = "basemetaldetector",
			FullName = "basemetaldetector.detectlongrangetick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseMetalDetector.DetectLongRangeTick.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMetalDetector.DetectLongRangeTick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "detectminmovementdistance",
			Parent = "basemetaldetector",
			FullName = "basemetaldetector.detectminmovementdistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseMetalDetector.DetectMinMovementDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMetalDetector.DetectMinMovementDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nearestdistancetick",
			Parent = "basemetaldetector",
			FullName = "basemetaldetector.nearestdistancetick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseMetalDetector.NearestDistanceTick.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMetalDetector.NearestDistanceTick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "missionsenabled",
			Parent = "basemission",
			FullName = "basemission.missionsenabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseMission.missionsenabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMission.missionsenabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "missionvalidstateworkqueuebudget",
			Parent = "basemission",
			FullName = "basemission.missionvalidstateworkqueuebudget",
			ServerAdmin = true,
			Saved = true,
			Description = "How long per frame (ms) to spend processing which missions are valid",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::BaseMission.missionValidStateWorkQueueBudget.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMission.missionValidStateWorkQueueBudget = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "canpausemountedplayersync",
			Parent = "basemountable",
			FullName = "basemountable.canpausemountedplayersync",
			ServerAdmin = true,
			Description = "Toggles the usage of mountable MountedPlayerSync optimisations (only used by boat scientists currently)",
			Variable = true,
			GetOveride = (() => global::BaseMountable.canPauseMountedPlayerSync.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseMountable.canPauseMountedPlayerSync = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "basenavmovementframeinterval",
			Parent = "basenavigator",
			FullName = "basenavigator.basenavmovementframeinterval",
			ServerAdmin = true,
			Description = "How many frames between base navigation movement updates",
			Variable = true,
			GetOveride = delegate()
			{
				int baseNavMovementFrameInterval = global::BaseNavigator.baseNavMovementFrameInterval;
				if (baseNavMovementFrameInterval < -1 || baseNavMovementFrameInterval > 127)
				{
					return baseNavMovementFrameInterval.ToString();
				}
				return Memoized.IntToString.Get(baseNavMovementFrameInterval);
			},
			SetOveride = delegate(string str)
			{
				global::BaseNavigator.baseNavMovementFrameInterval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxstepupdistance",
			Parent = "basenavigator",
			FullName = "basenavigator.maxstepupdistance",
			ServerAdmin = true,
			Description = "The max step-up height difference for pet base navigation",
			Variable = true,
			GetOveride = (() => global::BaseNavigator.maxStepUpDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseNavigator.maxStepUpDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "navtypedistance",
			Parent = "basenavigator",
			FullName = "basenavigator.navtypedistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseNavigator.navTypeDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseNavigator.navTypeDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "navtypeheightoffset",
			Parent = "basenavigator",
			FullName = "basenavigator.navtypeheightoffset",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BaseNavigator.navTypeHeightOffset.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseNavigator.navTypeHeightOffset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stucktriggerduration",
			Parent = "basenavigator",
			FullName = "basenavigator.stucktriggerduration",
			ServerAdmin = true,
			Description = "How long we are not moving for before trigger the stuck event",
			Variable = true,
			GetOveride = (() => global::BaseNavigator.stuckTriggerDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseNavigator.stuckTriggerDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "movementupdatebudgetms",
			Parent = "basepet",
			FullName = "basepet.movementupdatebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePet.movementupdatebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePet.movementupdatebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "onlyqueuebasenavmovements",
			Parent = "basepet",
			FullName = "basepet.onlyqueuebasenavmovements",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePet.onlyQueueBaseNavMovements.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePet.onlyQueueBaseNavMovements = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "queuedmovementsallowed",
			Parent = "basepet",
			FullName = "basepet.queuedmovementsallowed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePet.queuedMovementsAllowed.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePet.queuedMovementsAllowed = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowrelationshipserverocclusion",
			Parent = "baseplayer",
			FullName = "baseplayer.allowrelationshipserverocclusion",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::BasePlayer.allowRelationshipServerOcclusion.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePlayer.allowRelationshipServerOcclusion = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "botcolliderframebudgetms",
			Parent = "baseplayer",
			FullName = "baseplayer.botcolliderframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePlayer.botColliderFrameBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePlayer.botColliderFrameBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lifestoryframebudgetms",
			Parent = "baseplayer",
			FullName = "baseplayer.lifestoryframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePlayer.lifeStoryFramebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePlayer.lifeStoryFramebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "relationshipupdatequeueframebudgetms",
			Parent = "baseplayer",
			FullName = "baseplayer.relationshipupdatequeueframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BasePlayer.relationshipUpdateQueueFrameBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::BasePlayer.relationshipUpdateQueueFrameBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "basesiegeweapon",
			FullName = "basesiegeweapon.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How many minutes before a siege weapon loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::BaseSiegeWeapon.outsideDecayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseSiegeWeapon.outsideDecayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepwaterdecayminutes",
			Parent = "basesubmarine",
			FullName = "basesubmarine.deepwaterdecayminutes",
			ServerAdmin = true,
			Description = "How long before a submarine loses all its health while in deep water",
			Variable = true,
			GetOveride = (() => global::BaseSubmarine.deepwaterdecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseSubmarine.deepwaterdecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "basesubmarine",
			FullName = "basesubmarine.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a submarine loses all its health while outside. If it's in deep water, deepwaterdecayminutes is used",
			Variable = true,
			GetOveride = (() => global::BaseSubmarine.outsidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseSubmarine.outsidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "oxygenminutes",
			Parent = "basesubmarine",
			FullName = "basesubmarine.oxygenminutes",
			ServerAdmin = true,
			Description = "How long a submarine can stay underwater until players start taking damage from low oxygen",
			Variable = true,
			GetOveride = (() => global::BaseSubmarine.oxygenminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::BaseSubmarine.oxygenminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxbuildingblockgrade",
			Parent = "batteringram",
			FullName = "batteringram.maxbuildingblockgrade",
			ServerAdmin = true,
			ClientAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxBuildingBlockGrade = global::BatteringRam.maxBuildingBlockGrade;
				if (maxBuildingBlockGrade < -1 || maxBuildingBlockGrade > 127)
				{
					return maxBuildingBlockGrade.ToString();
				}
				return Memoized.IntToString.Get(maxBuildingBlockGrade);
			},
			SetOveride = delegate(string str)
			{
				global::BatteringRam.maxBuildingBlockGrade = str.ToInt(0);
			},
			Default = "2"
		},
		new ConsoleSystem.Command
		{
			Name = "hurt",
			Parent = "batteringramhead",
			FullName = "batteringramhead.hurt",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::BatteringRamHead.hurt(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "bear",
			FullName = "bear.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Bear.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bear.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatehiveinterval",
			Parent = "beehive",
			FullName = "beehive.updatehiveinterval",
			ServerAdmin = true,
			Description = "How long before a Beehive will update",
			Variable = true,
			GetOveride = (() => global::Beehive.updateHiveInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::Beehive.updateHiveInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatehivestatsinterval",
			Parent = "beehive",
			FullName = "beehive.updatehivestatsinterval",
			ServerAdmin = true,
			Description = "How long before the Beehive will perform temperature and inside checks",
			Variable = true,
			GetOveride = (() => global::Beehive.updateHiveStatsInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::Beehive.updateHiveStatsInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "xpincreaseperhoneycomb",
			Parent = "beehive",
			FullName = "beehive.xpincreaseperhoneycomb",
			ServerAdmin = true,
			Description = "How much the Nucleus's XP should be increased per honeycomb generated",
			Variable = true,
			GetOveride = delegate()
			{
				int xpIncreasePerHoneycomb = global::Beehive.xpIncreasePerHoneycomb;
				if (xpIncreasePerHoneycomb < -1 || xpIncreasePerHoneycomb > 127)
				{
					return xpIncreasePerHoneycomb.ToString();
				}
				return Memoized.IntToString.Get(xpIncreasePerHoneycomb);
			},
			SetOveride = delegate(string str)
			{
				global::Beehive.xpIncreasePerHoneycomb = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakrange",
			Parent = "beeswarmai",
			FullName = "beeswarmai.breakrange",
			ServerAdmin = true,
			Description = "Range to leave current target alone (should be higher than search)",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.breakRange.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.breakRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disable",
			Parent = "beeswarmai",
			FullName = "beeswarmai.disable",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.disable.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.disable = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flamesettingdistance",
			Parent = "beeswarmai",
			FullName = "beeswarmai.flamesettingdistance",
			ServerAdmin = true,
			Description = "How far away fire has to be to set the swarm on fire",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.flameSettingDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.flameSettingDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killwithouttargettime",
			Parent = "beeswarmai",
			FullName = "beeswarmai.killwithouttargettime",
			ServerAdmin = true,
			Description = "How long a swarm will stick around without a target",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.killWithoutTargetTime.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.killWithoutTargetTime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "searchrange",
			Parent = "beeswarmai",
			FullName = "beeswarmai.searchrange",
			ServerAdmin = true,
			Description = "Range to find new targets",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.searchRange.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.searchRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "think_budget_ms",
			Parent = "beeswarmai",
			FullName = "beeswarmai.think_budget_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on thinking per frame",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.think_budget_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.think_budget_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "waterthreshold",
			Parent = "beeswarmai",
			FullName = "beeswarmai.waterthreshold",
			ServerAdmin = true,
			Description = "How much water a player needs to be in to be ignored",
			Variable = true,
			GetOveride = (() => global::BeeSwarmAI.waterThreshold.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmAI.waterThreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "amounttospawn",
			Parent = "beeswarmmaster",
			FullName = "beeswarmmaster.amounttospawn",
			ServerAdmin = true,
			Description = "How many child swarms a master swarm will create",
			Variable = true,
			GetOveride = delegate()
			{
				int amountToSpawn = global::BeeSwarmMaster.amountToSpawn;
				if (amountToSpawn < -1 || amountToSpawn > 127)
				{
					return amountToSpawn.ToString();
				}
				return Memoized.IntToString.Get(amountToSpawn);
			},
			SetOveride = delegate(string str)
			{
				global::BeeSwarmMaster.amountToSpawn = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killwithoutatargettime",
			Parent = "beeswarmmaster",
			FullName = "beeswarmmaster.killwithoutatargettime",
			ServerAdmin = true,
			Description = "How long a master swarm will stick around without a target",
			Variable = true,
			GetOveride = (() => global::BeeSwarmMaster.killWithoutATargetTime.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmMaster.killWithoutATargetTime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "secondsbetweenspawns",
			Parent = "beeswarmmaster",
			FullName = "beeswarmmaster.secondsbetweenspawns",
			ServerAdmin = true,
			Description = "How long before a master swarm will create a child",
			Variable = true,
			GetOveride = (() => global::BeeSwarmMaster.secondsBetweenSpawns.ToString()),
			SetOveride = delegate(string str)
			{
				global::BeeSwarmMaster.secondsBetweenSpawns = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spinfrequencyseconds",
			Parent = "bigwheelgame",
			FullName = "bigwheelgame.spinfrequencyseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BigWheelGame.spinFrequencySeconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::BigWheelGame.spinFrequencySeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "doplayerdamage",
			Parent = "bike",
			FullName = "bike.doplayerdamage",
			ServerAdmin = true,
			Description = "Can bike crashes cause damage or death to the rider?",
			Variable = true,
			GetOveride = (() => global::Bike.doPlayerDamage.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.doPlayerDamage = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "motorbikemonumentpopulation",
			Parent = "bike",
			FullName = "bike.motorbikemonumentpopulation",
			ServerAdmin = true,
			Description = "Motorbike population in monuments",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Bike.motorbikeMonumentPopulation.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.motorbikeMonumentPopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "bike",
			FullName = "bike.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a bike loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::Bike.outsideDecayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.outsideDecayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pedalmonumentpopulation",
			Parent = "bike",
			FullName = "bike.pedalmonumentpopulation",
			ServerAdmin = true,
			Description = "Pedal bike population in monuments",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Bike.pedalMonumentPopulation.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.pedalMonumentPopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pedalroadsidepopulation",
			Parent = "bike",
			FullName = "bike.pedalroadsidepopulation",
			ServerAdmin = true,
			Description = "Pedal bike population active on the server (roadside spawns)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Bike.pedalRoadsidePopulation.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.pedalRoadsidePopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerdamageragdolltheshold",
			Parent = "bike",
			FullName = "bike.playerdamageragdolltheshold",
			ServerAdmin = true,
			Description = "Amount of collision damage on a bike required to ragdoll the player",
			Variable = true,
			GetOveride = (() => global::Bike.playerDamageRagdollTheshold.ToString()),
			SetOveride = delegate(string str)
			{
				global::Bike.playerDamageRagdollTheshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxbet",
			Parent = "blackjackmachine",
			FullName = "blackjackmachine.maxbet",
			ServerAdmin = true,
			Description = "Maximum initial bet per round",
			Variable = true,
			GetOveride = delegate()
			{
				int maxbet = global::BlackjackMachine.maxbet;
				if (maxbet < -1 || maxbet > 127)
				{
					return maxbet.ToString();
				}
				return Memoized.IntToString.Get(maxbet);
			},
			SetOveride = delegate(string str)
			{
				global::BlackjackMachine.maxbet = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "boar",
			FullName = "boar.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Boar.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Boar.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allow_sleeping",
			Parent = "boatai",
			FullName = "boatai.allow_sleeping",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.allow_sleeping.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.allow_sleeping = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "avoidance_update_interval",
			Parent = "boatai",
			FullName = "boatai.avoidance_update_interval",
			ServerAdmin = true,
			Description = "How often to update the avoidance cache. Lower number means a more accurate cache at the expensive of performance.",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.avoidance_update_interval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.avoidance_update_interval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "boat_ai_frame_budget_ms",
			Parent = "boatai",
			FullName = "boatai.boat_ai_frame_budget_ms",
			ServerAdmin = true,
			Saved = true,
			Description = "How long per frame to spend on boat ai",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.boat_ai_frame_budget_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.boat_ai_frame_budget_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "draw_debugs",
			Parent = "boatai",
			FullName = "boatai.draw_debugs",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.DRAW_DEBUGS.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.DRAW_DEBUGS = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enable_mount_sync_distance",
			Parent = "boatai",
			FullName = "boatai.enable_mount_sync_distance",
			ServerAdmin = true,
			Description = "Distance players need to be to start syncing mounted seats",
			Variable = true,
			GetOveride = (() => global::BoatAI.enable_mount_sync_distance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.enable_mount_sync_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_speed_percentage",
			Parent = "boatai",
			FullName = "boatai.max_speed_percentage",
			ServerAdmin = true,
			Saved = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.max_speed_percentage.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.max_speed_percentage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_debugs",
			Parent = "boatai",
			FullName = "boatai.print_debugs",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.PRINT_DEBUGS.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.PRINT_DEBUGS = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "seconds_until_sleep",
			Parent = "boatai",
			FullName = "boatai.seconds_until_sleep",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatAI.seconds_until_sleep.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatAI.seconds_until_sleep = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forwarddamagetoparentboat",
			Parent = "boatbuildingblock",
			FullName = "boatbuildingblock.forwarddamagetoparentboat",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatBuildingBlock.ForwardDamageToParentBoat.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingBlock.ForwardDamageToParentBoat = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decaydelayminutes",
			Parent = "boatbuildingblockdecay",
			FullName = "boatbuildingblockdecay.decaydelayminutes",
			ServerAdmin = true,
			Description = "Multiplied by the base BuildingBlockDecay duration",
			Variable = true,
			GetOveride = (() => global::BoatBuildingBlockDecay.DecayDelayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingBlockDecay.DecayDelayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decaydurationmultiplier",
			Parent = "boatbuildingblockdecay",
			FullName = "boatbuildingblockdecay.decaydurationmultiplier",
			ServerAdmin = true,
			Description = "Multiplied by the base BuildingBlockDecay duration",
			Variable = true,
			GetOveride = (() => global::BoatBuildingBlockDecay.DecayDurationMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingBlockDecay.DecayDurationMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autocloseplayercheckinterval",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.autocloseplayercheckinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatBuildingStation.AutoClosePlayerCheckInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.AutoClosePlayerCheckInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autocloseplayerchecktriggercount",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.autocloseplayerchecktriggercount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int autoClosePlayerCheckTriggerCount = global::BoatBuildingStation.AutoClosePlayerCheckTriggerCount;
				if (autoClosePlayerCheckTriggerCount < -1 || autoClosePlayerCheckTriggerCount > 127)
				{
					return autoClosePlayerCheckTriggerCount.ToString();
				}
				return Memoized.IntToString.Get(autoClosePlayerCheckTriggerCount);
			},
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.AutoClosePlayerCheckTriggerCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "editfinishuseinterval",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.editfinishuseinterval",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::BoatBuildingStation.EditFinishUseInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.EditFinishUseInterval = str.ToFloat(0f);
			},
			Default = "5"
		},
		new ConsoleSystem.Command
		{
			Name = "globaleditfinishuseinterval",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.globaleditfinishuseinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatBuildingStation.GlobalEditFinishUseInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.GlobalEditFinishUseInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logboatbuildingevents",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.logboatbuildingevents",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BoatBuildingStation.LogBoatBuildingEvents.ToString()),
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.LogBoatBuildingEvents = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_bbs",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.max_bbs",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_bbs = global::BoatBuildingStation.max_bbs;
				if (max_bbs < -1 || max_bbs > 127)
				{
					return max_bbs.ToString();
				}
				return Memoized.IntToString.Get(max_bbs);
			},
			SetOveride = delegate(string str)
			{
				global::BoatBuildingStation.max_bbs = str.ToInt(0);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "print_stats",
			Parent = "boatbuildingstation",
			FullName = "boatbuildingstation.print_stats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::BoatBuildingStation.print_stats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "backtracklength",
			Parent = "boombox",
			FullName = "boombox.backtracklength",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = delegate()
			{
				int backtrackLength = global::BoomBox.BacktrackLength;
				if (backtrackLength < -1 || backtrackLength > 127)
				{
					return backtrackLength.ToString();
				}
				return Memoized.IntToString.Get(backtrackLength);
			},
			SetOveride = delegate(string str)
			{
				global::BoomBox.BacktrackLength = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearradiobyuser",
			Parent = "boombox",
			FullName = "boombox.clearradiobyuser",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::BoomBox.ClearRadioByUser(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverurllist",
			Parent = "boombox",
			FullName = "boombox.serverurllist",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "A list of radio stations that are valid on this server. Format: NAME,URL,NAME,URL,etc",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::BoomBox.ServerUrlList ?? ""),
			SetOveride = delegate(string str)
			{
				global::BoomBox.ServerUrlList = str;
			},
			Default = ""
		},
		new ConsoleSystem.Command
		{
			Name = "deployattackdistancemax",
			Parent = "bradleyapc",
			FullName = "bradleyapc.deployattackdistancemax",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.DeployAttackDistanceMax.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.DeployAttackDistanceMax = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployhealthrangemax",
			Parent = "bradleyapc",
			FullName = "bradleyapc.deployhealthrangemax",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.DeployHealthRangeMax.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.DeployHealthRangeMax = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployhealthrangemin",
			Parent = "bradleyapc",
			FullName = "bradleyapc.deployhealthrangemin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.DeployHealthRangeMin.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.DeployHealthRangeMin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployinterval",
			Parent = "bradleyapc",
			FullName = "bradleyapc.deployinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.DeployInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.DeployInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployondamagecheckinterval",
			Parent = "bradleyapc",
			FullName = "bradleyapc.deployondamagecheckinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.DeployOnDamageCheckInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.DeployOnDamageCheckInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killscientistsonbradleydeath",
			Parent = "bradleyapc",
			FullName = "bradleyapc.killscientistsonbradleydeath",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.KillScientistsOnBradleyDeath.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.KillScientistsOnBradleyDeath = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mountafternotattackedduration",
			Parent = "bradleyapc",
			FullName = "bradleyapc.mountafternotattackedduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.MountAfterNotAttackedDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.MountAfterNotAttackedDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mountafternotfiredduration",
			Parent = "bradleyapc",
			FullName = "bradleyapc.mountafternotfiredduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.MountAfterNotFiredDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.MountAfterNotFiredDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mountafternottargetsduration",
			Parent = "bradleyapc",
			FullName = "bradleyapc.mountafternottargetsduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.MountAfterNotTargetsDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.MountAfterNotTargetsDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scientistredeploymentmininterval",
			Parent = "bradleyapc",
			FullName = "bradleyapc.scientistredeploymentmininterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.ScientistRedeploymentMinInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.ScientistRedeploymentMinInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnroadbradley",
			Parent = "bradleyapc",
			FullName = "bradleyapc.spawnroadbradley",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::BradleyAPC.svspawnroadbradley(arg.GetVector3(0, Vector3.zero), arg.GetVector3(1, Vector3.zero));
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usesmokegrenades",
			Parent = "bradleyapc",
			FullName = "bradleyapc.usesmokegrenades",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::BradleyAPC.UseSmokeGrenades.ToString()),
			SetOveride = delegate(string str)
			{
				global::BradleyAPC.UseSmokeGrenades = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_batching",
			Parent = "buoyancy",
			FullName = "buoyancy.use_batching",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Buoyancy.use_batching.ToString()),
			SetOveride = delegate(string str)
			{
				global::Buoyancy.use_batching = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "burieditemweight",
			Parent = "burieditems",
			FullName = "burieditems.burieditemweight",
			ServerAdmin = true,
			Description = "Metal detector loot weight is 100.",
			Variable = true,
			GetOveride = delegate()
			{
				int buriedItemWeight = global::BuriedItems.buriedItemWeight;
				if (buriedItemWeight < -1 || buriedItemWeight > 127)
				{
					return buriedItemWeight.ToString();
				}
				return Memoized.IntToString.Get(buriedItemWeight);
			},
			SetOveride = delegate(string str)
			{
				global::BuriedItems.buriedItemWeight = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "buryitemchance",
			Parent = "burieditems",
			FullName = "burieditems.buryitemchance",
			ServerAdmin = true,
			Description = "[0.0 to 1.0]",
			Variable = true,
			GetOveride = (() => global::BuriedItems.buryItemChance.ToString()),
			SetOveride = delegate(string str)
			{
				global::BuriedItems.buryItemChance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "expirytime",
			Parent = "burieditems",
			FullName = "burieditems.expirytime",
			ServerAdmin = true,
			Description = "Time in seconds before an item expires.",
			Variable = true,
			GetOveride = (() => global::BuriedItems.expiryTime.ToString()),
			SetOveride = delegate(string str)
			{
				global::BuriedItems.expiryTime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxburieditems",
			Parent = "burieditems",
			FullName = "burieditems.maxburieditems",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxBuriedItems = global::BuriedItems.maxBuriedItems;
				if (maxBuriedItems < -1 || maxBuriedItems > 127)
				{
					return maxBuriedItems.ToString();
				}
				return Memoized.IntToString.Get(maxBuriedItems);
			},
			SetOveride = delegate(string str)
			{
				global::BuriedItems.maxBuriedItems = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminfire",
			Parent = "cannon",
			FullName = "cannon.adminfire",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::Cannon.AdminFire(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ignore_boat_mount_restrictions",
			Parent = "cannon",
			FullName = "cannon.ignore_boat_mount_restrictions",
			ServerAdmin = true,
			Description = "Allows mounting cannons outside of boats for testing.",
			Variable = true,
			GetOveride = (() => global::Cannon.ignore_boat_mount_restrictions.ToString()),
			SetOveride = delegate(string str)
			{
				global::Cannon.ignore_boat_mount_restrictions = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cargo_escape_boat_rhib",
			Parent = "cargoship",
			FullName = "cargoship.cargo_escape_boat_rhib",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.cargo_escape_boat_rhib.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.cargo_escape_boat_rhib = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug_cargo_status",
			Parent = "cargoship",
			FullName = "cargoship.debug_cargo_status",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::CargoShip.debug_cargo_status(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug_info",
			Parent = "cargoship",
			FullName = "cargoship.debug_info",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::CargoShip.debug_info(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dock_time",
			Parent = "cargoship",
			FullName = "cargoship.dock_time",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.dock_time.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.dock_time = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "docking_debug",
			Parent = "cargoship",
			FullName = "cargoship.docking_debug",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.docking_debug.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.docking_debug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "egress",
			Parent = "cargoship",
			FullName = "cargoship.egress",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::CargoShip.egress(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "egress_duration_minutes",
			Parent = "cargoship",
			FullName = "cargoship.egress_duration_minutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.egress_duration_minutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.egress_duration_minutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "event_duration_minutes",
			Parent = "cargoship",
			FullName = "cargoship.event_duration_minutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.event_duration_minutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.event_duration_minutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "event_enabled",
			Parent = "cargoship",
			FullName = "cargoship.event_enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.event_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.event_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "loot_round_spacing_minutes",
			Parent = "cargoship",
			FullName = "cargoship.loot_round_spacing_minutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.loot_round_spacing_minutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.loot_round_spacing_minutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "loot_rounds",
			Parent = "cargoship",
			FullName = "cargoship.loot_rounds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int loot_rounds = global::CargoShip.loot_rounds;
				if (loot_rounds < -1 || loot_rounds > 127)
				{
					return loot_rounds.ToString();
				}
				return Memoized.IntToString.Get(loot_rounds);
			},
			SetOveride = delegate(string str)
			{
				global::CargoShip.loot_rounds = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refresh_loot_on_dock",
			Parent = "cargoship",
			FullName = "cargoship.refresh_loot_on_dock",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.refresh_loot_on_dock.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.refresh_loot_on_dock = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "should_dock",
			Parent = "cargoship",
			FullName = "cargoship.should_dock",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CargoShip.should_dock.ToString()),
			SetOveride = delegate(string str)
			{
				global::CargoShip.should_dock = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearcassettes",
			Parent = "cassette",
			FullName = "cassette.clearcassettes",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Cassette.ClearCassettes(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearcassettesbyuser",
			Parent = "cassette",
			FullName = "cassette.clearcassettesbyuser",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Cassette.ClearCassettesByUser(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxcassettefilesizemb",
			Parent = "cassette",
			FullName = "cassette.maxcassettefilesizemb",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::Cassette.MaxCassetteFileSizeMB.ToString()),
			SetOveride = delegate(string str)
			{
				global::Cassette.MaxCassetteFileSizeMB = str.ToFloat(0f);
			},
			Default = "5"
		},
		new ConsoleSystem.Command
		{
			Name = "fire",
			Parent = "catapult",
			FullName = "catapult.fire",
			ServerAdmin = true,
			Description = "Fire all catapults",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Catapult.fire(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reload",
			Parent = "catapult",
			FullName = "catapult.reload",
			ServerAdmin = true,
			Description = "Reload all catapults. 0: empty, 1: stone boulder, 2: fire bomb, 3: propane explosive, 4: bee bomb, 5: bot player",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Catapult.reload(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "camera_disable_seconds",
			Parent = "cctv",
			FullName = "cctv.camera_disable_seconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CCTV_RC.CameraDisableSeconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::CCTV_RC.CameraDisableSeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "inputbudgetms",
			Parent = "cctv",
			FullName = "cctv.inputbudgetms",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::CCTV_RC.inputBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::CCTV_RC.inputBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropcrate",
			Parent = "ch47helicopteraicontroller",
			FullName = "ch47helicopteraicontroller.dropcrate",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::CH47HelicopterAIController.dropCrate();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "chicken",
			FullName = "chicken.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Chicken.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Chicken.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hideobjects",
			Parent = "cinematicentity",
			FullName = "cinematicentity.hideobjects",
			ServerAdmin = true,
			Description = "Hides cinematic entities by group (0= none, 1= lights, 2= BGs, 3= props, 4= misc)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::CinematicEntity.HideObjects(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clothloddist",
			Parent = "clothlod",
			FullName = "clothlod.clothloddist",
			ServerAdmin = true,
			Description = "distance cloth will simulate until",
			Variable = true,
			GetOveride = (() => global::ClothLOD.clothLODDist.ToString()),
			SetOveride = delegate(string str)
			{
				global::ClothLOD.clothLODDist = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lockoutcooldown",
			Parent = "codelock",
			FullName = "codelock.lockoutcooldown",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CodeLock.lockoutCooldown.ToString()),
			SetOveride = delegate(string str)
			{
				global::CodeLock.lockoutCooldown = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxfailedattempts",
			Parent = "codelock",
			FullName = "codelock.maxfailedattempts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::CodeLock.maxFailedAttempts.ToString()),
			SetOveride = delegate(string str)
			{
				global::CodeLock.maxFailedAttempts = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "commands_enabled",
			Parent = "commandblock",
			FullName = "commandblock.commands_enabled",
			ServerAdmin = true,
			Description = "Can command blocks execute commands",
			Variable = true,
			GetOveride = (() => global::CommandBlock.commands_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::CommandBlock.commands_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log_executions",
			Parent = "commandblock",
			FullName = "commandblock.log_executions",
			ServerAdmin = true,
			Description = "Print a log message when a command block is executed",
			Variable = true,
			GetOveride = (() => global::CommandBlock.log_executions.ToString()),
			SetOveride = delegate(string str)
			{
				global::CommandBlock.log_executions = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_player",
			Parent = "commandblock",
			FullName = "commandblock.use_player",
			ServerAdmin = true,
			Description = "If enabled, commands from command blocks will run using the last player who set them, allowing for a wider range of commands to be used",
			Variable = true,
			GetOveride = (() => global::CommandBlock.use_player.ToString()),
			SetOveride = delegate(string str)
			{
				global::CommandBlock.use_player = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "echo",
			Parent = "commands",
			FullName = "commands.echo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Commands.Echo(arg.FullString);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find",
			Parent = "commands",
			FullName = "commands.find",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Commands.Find(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pool_stats",
			Parent = "camerarenderermanager",
			FullName = "camerarenderermanager.pool_stats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				CompanionServer.CameraRendererManager.pool_stats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "completionframebudgetms",
			Parent = "camerarenderer",
			FullName = "camerarenderer.completionframebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.completionFrameBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.completionFrameBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "camerarenderer",
			FullName = "camerarenderer.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entitymaxage",
			Parent = "camerarenderer",
			FullName = "camerarenderer.entitymaxage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int entityMaxAge = CompanionServer.Cameras.CameraRenderer.entityMaxAge;
				if (entityMaxAge < -1 || entityMaxAge > 127)
				{
					return entityMaxAge.ToString();
				}
				return Memoized.IntToString.Get(entityMaxAge);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.entityMaxAge = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entitymaxdistance",
			Parent = "camerarenderer",
			FullName = "camerarenderer.entitymaxdistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int entityMaxDistance = CompanionServer.Cameras.CameraRenderer.entityMaxDistance;
				if (entityMaxDistance < -1 || entityMaxDistance > 127)
				{
					return entityMaxDistance.ToString();
				}
				return Memoized.IntToString.Get(entityMaxDistance);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.entityMaxDistance = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "farplane",
			Parent = "camerarenderer",
			FullName = "camerarenderer.farplane",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.farPlane.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.farPlane = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "height",
			Parent = "camerarenderer",
			FullName = "camerarenderer.height",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int height = CompanionServer.Cameras.CameraRenderer.height;
				if (height < -1 || height > 127)
				{
					return height.ToString();
				}
				return Memoized.IntToString.Get(height);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.height = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "layermask",
			Parent = "camerarenderer",
			FullName = "camerarenderer.layermask",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int layerMask = CompanionServer.Cameras.CameraRenderer.layerMask;
				if (layerMask < -1 || layerMask > 127)
				{
					return layerMask.ToString();
				}
				return Memoized.IntToString.Get(layerMask);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.layerMask = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxraysperframe",
			Parent = "camerarenderer",
			FullName = "camerarenderer.maxraysperframe",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxRaysPerFrame = CompanionServer.Cameras.CameraRenderer.maxRaysPerFrame;
				if (maxRaysPerFrame < -1 || maxRaysPerFrame > 127)
				{
					return maxRaysPerFrame.ToString();
				}
				return Memoized.IntToString.Get(maxRaysPerFrame);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.maxRaysPerFrame = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxrendersperframe",
			Parent = "camerarenderer",
			FullName = "camerarenderer.maxrendersperframe",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxRendersPerFrame = CompanionServer.Cameras.CameraRenderer.maxRendersPerFrame;
				if (maxRendersPerFrame < -1 || maxRendersPerFrame > 127)
				{
					return maxRendersPerFrame.ToString();
				}
				return Memoized.IntToString.Get(maxRendersPerFrame);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.maxRendersPerFrame = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nearplane",
			Parent = "camerarenderer",
			FullName = "camerarenderer.nearplane",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.nearPlane.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.nearPlane = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playermaxdistance",
			Parent = "camerarenderer",
			FullName = "camerarenderer.playermaxdistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int playerMaxDistance = CompanionServer.Cameras.CameraRenderer.playerMaxDistance;
				if (playerMaxDistance < -1 || playerMaxDistance > 127)
				{
					return playerMaxDistance.ToString();
				}
				return Memoized.IntToString.Get(playerMaxDistance);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.playerMaxDistance = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playernamemaxdistance",
			Parent = "camerarenderer",
			FullName = "camerarenderer.playernamemaxdistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int playerNameMaxDistance = CompanionServer.Cameras.CameraRenderer.playerNameMaxDistance;
				if (playerNameMaxDistance < -1 || playerNameMaxDistance > 127)
				{
					return playerNameMaxDistance.ToString();
				}
				return Memoized.IntToString.Get(playerNameMaxDistance);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.playerNameMaxDistance = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "renderinterval",
			Parent = "camerarenderer",
			FullName = "camerarenderer.renderinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.renderInterval.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.renderInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "samplesperrender",
			Parent = "camerarenderer",
			FullName = "camerarenderer.samplesperrender",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int samplesPerRender = CompanionServer.Cameras.CameraRenderer.samplesPerRender;
				if (samplesPerRender < -1 || samplesPerRender > 127)
				{
					return samplesPerRender.ToString();
				}
				return Memoized.IntToString.Get(samplesPerRender);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.samplesPerRender = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "verticalfov",
			Parent = "camerarenderer",
			FullName = "camerarenderer.verticalfov",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => CompanionServer.Cameras.CameraRenderer.verticalFov.ToString()),
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.verticalFov = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "width",
			Parent = "camerarenderer",
			FullName = "camerarenderer.width",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int width = CompanionServer.Cameras.CameraRenderer.width;
				if (width < -1 || width > 127)
				{
					return width.ToString();
				}
				return Memoized.IntToString.Get(width);
			},
			SetOveride = delegate(string str)
			{
				CompanionServer.Cameras.CameraRenderer.width = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "alternativeloschecks_enabled",
			Parent = "construction",
			FullName = "construction.alternativeloschecks_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::Construction.alternativeLOSChecks_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::Construction.alternativeLOSChecks_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "add_wallpaper_radius",
			Parent = "global",
			FullName = "global.add_wallpaper_radius",
			ServerAdmin = true,
			Description = "<name/id> <radius> | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.add_wallpaper_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_deleteugccontent",
			Parent = "global",
			FullName = "global.adminui_deleteugccontent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_DeleteUGCContent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_fullrefresh",
			Parent = "global",
			FullName = "global.adminui_fullrefresh",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_FullRefresh(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestfireworkpattern",
			Parent = "global",
			FullName = "global.adminui_requestfireworkpattern",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestFireworkPattern(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestplayerlist",
			Parent = "global",
			FullName = "global.adminui_requestplayerlist",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestPlayerList(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestserverconvars",
			Parent = "global",
			FullName = "global.adminui_requestserverconvars",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestServerConvars(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestserverinfo",
			Parent = "global",
			FullName = "global.adminui_requestserverinfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestServerInfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestugccontent",
			Parent = "global",
			FullName = "global.adminui_requestugccontent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestUGCContent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "adminui_requestugclist",
			Parent = "global",
			FullName = "global.adminui_requestugclist",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.AdminUI_RequestUGCList(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowadminui",
			Parent = "global",
			FullName = "global.allowadminui",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Controls whether the in-game admin UI is displayed to admins",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Admin.allowAdminUI.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Admin.allowAdminUI = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "applygenes",
			Parent = "global",
			FullName = "global.applygenes",
			ServerAdmin = true,
			Description = "<gene string> - Applies the given genes (e.g. \"YYYGGG\") to the clone/seed in your hands",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.applygenes(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "authcount",
			Parent = "global",
			FullName = "global.authcount",
			ServerAdmin = true,
			Description = "Returns all entities that the provided player is authed to (TC's, locks, etc), supports --json",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.authcount(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "authradius",
			Parent = "global",
			FullName = "global.authradius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.authradius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "authradius_multi",
			Parent = "global",
			FullName = "global.authradius_multi",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.authradius_multi(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "authradius_radius",
			Parent = "global",
			FullName = "global.authradius_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.authradius_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ban",
			Parent = "global",
			FullName = "global.ban",
			ServerAdmin = true,
			Description = "ban <player> <reason> [optional duration]",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.ban(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "banid",
			Parent = "global",
			FullName = "global.banid",
			ServerAdmin = true,
			Description = "banid <steamid> <username> <reason> [optional duration]",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.banid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "banlist",
			Parent = "global",
			FullName = "global.banlist",
			ServerAdmin = true,
			Description = "List of banned users (sourceds compat)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.banlist(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "banlistex",
			Parent = "global",
			FullName = "global.banlistex",
			ServerAdmin = true,
			Description = "List of banned users - shows reasons and usernames",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.banlistex(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bans",
			Parent = "global",
			FullName = "global.bans",
			ServerAdmin = true,
			Description = "List of banned users",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::ServerUsers.User[] rval = ConVar.Admin.Bans();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "buildinfo",
			Parent = "global",
			FullName = "global.buildinfo",
			ServerAdmin = true,
			Description = "Get information about this build",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				BuildInfo rval = ConVar.Admin.BuildInfo();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "carstats",
			Parent = "global",
			FullName = "global.carstats",
			ServerAdmin = true,
			Description = "Get information about all the cars in the world",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.carstats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "change_wallpaper_radius",
			Parent = "global",
			FullName = "global.change_wallpaper_radius",
			ServerAdmin = true,
			Description = "<name/id> <radius> | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.change_wallpaper_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_wallpaper_radius",
			Parent = "global",
			FullName = "global.clear_wallpaper_radius",
			ServerAdmin = true,
			Description = "clear_wallpaper_radius <radius>",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clear_wallpaper_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearugcbyplayer",
			Parent = "global",
			FullName = "global.clearugcbyplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clearUGCByPlayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearugcentitiesinrange",
			Parent = "global",
			FullName = "global.clearugcentitiesinrange",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clearugcentitiesinrange(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearugcentity",
			Parent = "global",
			FullName = "global.clearugcentity",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clearugcentity(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearvendingmachinenamescontaining",
			Parent = "global",
			FullName = "global.clearvendingmachinenamescontaining",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clearVendingMachineNamesContaining(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clientperf",
			Parent = "global",
			FullName = "global.clientperf",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.clientperf(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deauthradius",
			Parent = "global",
			FullName = "global.deauthradius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.deauthradius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deauthradius_multi",
			Parent = "global",
			FullName = "global.deauthradius_multi",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.deauthradius_multi(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deauthradius_radius",
			Parent = "global",
			FullName = "global.deauthradius_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.deauthradius_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entcount",
			Parent = "global",
			FullName = "global.entcount",
			ServerAdmin = true,
			Description = "Returns all entities that the provided player has placed, supports --json",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.entcount(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entid",
			Parent = "global",
			FullName = "global.entid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.entid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "getugcinfo",
			Parent = "global",
			FullName = "global.getugcinfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.getugcinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "injureplayer",
			Parent = "global",
			FullName = "global.injureplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.injureplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "kick",
			Parent = "global",
			FullName = "global.kick",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.kick(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "kickall",
			Parent = "global",
			FullName = "global.kickall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.kickall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killallplayers",
			Parent = "global",
			FullName = "global.killallplayers",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.killallplayers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killbees",
			Parent = "global",
			FullName = "global.killbees",
			ServerAdmin = true,
			Description = "Kills all bee swarms",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.killbees(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killplayer",
			Parent = "global",
			FullName = "global.killplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.killplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listid",
			Parent = "global",
			FullName = "global.listid",
			ServerAdmin = true,
			Description = "List of banned users, by ID (sourceds compat)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.listid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "moderatorid",
			Parent = "global",
			FullName = "global.moderatorid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.moderatorid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mute",
			Parent = "global",
			FullName = "global.mute",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.mute(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mutelist",
			Parent = "global",
			FullName = "global.mutelist",
			ServerAdmin = true,
			Description = "Print a list of currently muted players",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.mutelist(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ownerid",
			Parent = "global",
			FullName = "global.ownerid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.ownerid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerlist",
			Parent = "global",
			FullName = "global.playerlist",
			ServerAdmin = true,
			Description = "Get a list of players",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.PlayerInfo[] rval = ConVar.Admin.playerlist();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerlistids",
			Parent = "global",
			FullName = "global.playerlistids",
			ServerAdmin = true,
			Description = "Get a list of player's IDs",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.PlayerIDInfo[] rval = ConVar.Admin.playerlistids();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "players",
			Parent = "global",
			FullName = "global.players",
			ServerAdmin = true,
			Description = "Print out currently connected clients etc",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.players(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_wallpaper_skins",
			Parent = "global",
			FullName = "global.print_wallpaper_skins",
			ServerAdmin = true,
			Description = "Lists all wallpaper skins",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.print_wallpaper_skins(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "recoverplayer",
			Parent = "global",
			FullName = "global.recoverplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.recoverplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "removemoderator",
			Parent = "global",
			FullName = "global.removemoderator",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.removemoderator(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "removeowner",
			Parent = "global",
			FullName = "global.removeowner",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.removeowner(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "removeskipqueue",
			Parent = "global",
			FullName = "global.removeskipqueue",
			ServerAdmin = true,
			Description = "Removes skip queue permission from a SteamID",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.removeskipqueue(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "say",
			Parent = "global",
			FullName = "global.say",
			ServerAdmin = true,
			Description = "Sends a message in chat",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.say(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverinfo",
			Parent = "global",
			FullName = "global.serverinfo",
			ServerAdmin = true,
			Description = "Get a list of information about the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.ServerInfoOutput serverInfoOutput = ConVar.Admin.ServerInfo();
				arg.ReplyWithObject(serverInfoOutput);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skick",
			Parent = "global",
			FullName = "global.skick",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.skick(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skin_looking",
			Parent = "global",
			FullName = "global.skin_looking",
			ServerAdmin = true,
			Description = "<skin>",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.skin_looking(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skin_radius",
			Parent = "global",
			FullName = "global.skin_radius",
			ServerAdmin = true,
			Description = "skin_radius 'skin' 'radius'",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.skin_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skipqueue",
			Parent = "global",
			FullName = "global.skipqueue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.skipqueue(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skipqueueid",
			Parent = "global",
			FullName = "global.skipqueueid",
			ServerAdmin = true,
			Description = "Adds skip queue permissions to a SteamID",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.skipqueueid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleepingusers",
			Parent = "global",
			FullName = "global.sleepingusers",
			ServerAdmin = true,
			Description = "Show user info for players on server.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.sleepingusers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleepingusersinrange",
			Parent = "global",
			FullName = "global.sleepingusersinrange",
			ServerAdmin = true,
			Description = "Show user info for sleeping players on server in range of the player.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.sleepingusersinrange(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stats",
			Parent = "global",
			FullName = "global.stats",
			ServerAdmin = true,
			Description = "Print out stats of currently connected clients",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.stats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "status",
			Parent = "global",
			FullName = "global.status",
			ServerAdmin = true,
			Description = "Print out currently connected clients",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.status(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teaminfo",
			Parent = "global",
			FullName = "global.teaminfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Admin.teaminfo(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unban",
			Parent = "global",
			FullName = "global.unban",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.unban(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unmute",
			Parent = "global",
			FullName = "global.unmute",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.unmute(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_looking",
			Parent = "global",
			FullName = "global.upgrade_looking",
			ServerAdmin = true,
			Description = "<grade>",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.upgrade_looking(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_radius",
			Parent = "global",
			FullName = "global.upgrade_radius",
			ServerAdmin = true,
			Description = "upgrade_radius 'grade' 'radius'",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.upgrade_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "users",
			Parent = "global",
			FullName = "global.users",
			ServerAdmin = true,
			Description = "Show user info for players on server.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.users(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usersinrange",
			Parent = "global",
			FullName = "global.usersinrange",
			ServerAdmin = true,
			Description = "Show user info for players on server in range of the player.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.usersinrange(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usersinrangeofplayer",
			Parent = "global",
			FullName = "global.usersinrangeofplayer",
			ServerAdmin = true,
			Description = "Show user info for players on server in range of the supplied player (eg. Jim 50)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Admin.usersinrangeofplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "accuratevisiondistance",
			Parent = "ai",
			FullName = "ai.accuratevisiondistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.accuratevisiondistance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.accuratevisiondistance = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "addignoreplayer",
			Parent = "ai",
			FullName = "ai.addignoreplayer",
			ServerAdmin = true,
			Description = "Add a player (or command user if no player is specified) to the AIs ignore list.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.addignoreplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "aimedatangle",
			Parent = "ai",
			FullName = "ai.aimedatangle",
			ServerAdmin = true,
			Description = "The angle under which the AI will think it's being aimed at at by a player",
			Variable = true,
			GetOveride = (() => ConVar.AI.aimedAtAngle.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.aimedAtAngle = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "aizonestats",
			Parent = "ai",
			FullName = "ai.aizonestats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.aizonestats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowdesigning",
			Parent = "ai",
			FullName = "ai.allowdesigning",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.allowdesigning.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.allowdesigning = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "animal_ignore_food",
			Parent = "ai",
			FullName = "ai.animal_ignore_food",
			ServerAdmin = true,
			Description = "If animal_ignore_food is true, animals will not sense food sources or interact with them (server optimization). (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.animal_ignore_food.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.animal_ignore_food = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "brainstats",
			Parent = "ai",
			FullName = "ai.brainstats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.brainstats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearignoredplayers",
			Parent = "ai",
			FullName = "ai.clearignoredplayers",
			ServerAdmin = true,
			Description = "Remove all players from the AIs ignore list.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.clearignoredplayers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "defaultinterpolationdelay",
			Parent = "ai",
			FullName = "ai.defaultinterpolationdelay",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.defaultInterpolationDelay.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.defaultInterpolationDelay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "effectaiweapons",
			Parent = "ai",
			FullName = "ai.effectaiweapons",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.effectaiweapons.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.effectaiweapons = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "frametime",
			Parent = "ai",
			FullName = "ai.frametime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.frametime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.frametime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "groups",
			Parent = "ai",
			FullName = "ai.groups",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.groups.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.groups = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ignoreplayers",
			Parent = "ai",
			FullName = "ai.ignoreplayers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.ignoreplayers.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.ignoreplayers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killanimals",
			Parent = "ai",
			FullName = "ai.killanimals",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.killanimals(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killscientists",
			Parent = "ai",
			FullName = "ai.killscientists",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.killscientists(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logissues",
			Parent = "ai",
			FullName = "ai.logissues",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.logIssues.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.logIssues = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "move",
			Parent = "ai",
			FullName = "ai.move",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.move.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.move = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_carve_height",
			Parent = "ai",
			FullName = "ai.nav_carve_height",
			ServerAdmin = true,
			Description = "The height of the carve volume. (default: 2)",
			Variable = true,
			GetOveride = (() => ConVar.AI.nav_carve_height.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.nav_carve_height = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_carve_min_base_size",
			Parent = "ai",
			FullName = "ai.nav_carve_min_base_size",
			ServerAdmin = true,
			Description = "The minimum size we allow a carving volume to be. (default: 2)",
			Variable = true,
			GetOveride = (() => ConVar.AI.nav_carve_min_base_size.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.nav_carve_min_base_size = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_carve_min_building_blocks_to_apply_optimization",
			Parent = "ai",
			FullName = "ai.nav_carve_min_building_blocks_to_apply_optimization",
			ServerAdmin = true,
			Description = "The minimum number of building blocks a building needs to consist of for this optimization to be applied. (default: 25)",
			Variable = true,
			GetOveride = delegate()
			{
				int nav_carve_min_building_blocks_to_apply_optimization = ConVar.AI.nav_carve_min_building_blocks_to_apply_optimization;
				if (nav_carve_min_building_blocks_to_apply_optimization < -1 || nav_carve_min_building_blocks_to_apply_optimization > 127)
				{
					return nav_carve_min_building_blocks_to_apply_optimization.ToString();
				}
				return Memoized.IntToString.Get(nav_carve_min_building_blocks_to_apply_optimization);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.nav_carve_min_building_blocks_to_apply_optimization = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_carve_size_multiplier",
			Parent = "ai",
			FullName = "ai.nav_carve_size_multiplier",
			ServerAdmin = true,
			Description = "The size multiplier applied to the size of the carve volume. The smaller the value, the tighter the skirt around foundation edges, but too small and animals can attack through walls. (default: 4)",
			Variable = true,
			GetOveride = (() => ConVar.AI.nav_carve_size_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.nav_carve_size_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_carve_use_building_optimization",
			Parent = "ai",
			FullName = "ai.nav_carve_use_building_optimization",
			ServerAdmin = true,
			Description = "If nav_carve_use_building_optimization is true, we attempt to reduce the amount of navmesh carves for a building. (default: false)",
			Variable = true,
			GetOveride = (() => ConVar.AI.nav_carve_use_building_optimization.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.nav_carve_use_building_optimization = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "navthink",
			Parent = "ai",
			FullName = "ai.navthink",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.navthink.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.navthink = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_alertness_drain_rate",
			Parent = "ai",
			FullName = "ai.npc_alertness_drain_rate",
			ServerAdmin = true,
			Description = "npc_alertness_drain_rate define the rate at which we drain the alertness level of an NPC when there are no enemies in sight. (Default: 0.01)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_alertness_drain_rate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_alertness_drain_rate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_alertness_to_aim_modifier",
			Parent = "ai",
			FullName = "ai.npc_alertness_to_aim_modifier",
			ServerAdmin = true,
			Description = "This is multiplied with the current alertness (0-10) to decide how long it will take for the NPC to deliberately miss again. (default: 0.33)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_alertness_to_aim_modifier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_alertness_to_aim_modifier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_alertness_zero_detection_mod",
			Parent = "ai",
			FullName = "ai.npc_alertness_zero_detection_mod",
			ServerAdmin = true,
			Description = "npc_alertness_zero_detection_mod define the threshold of visibility required to detect an enemy when alertness is zero. (Default: 0.5)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_alertness_zero_detection_mod.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_alertness_zero_detection_mod = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_check_spawner_is_on_navmesh",
			Parent = "ai",
			FullName = "ai.npc_check_spawner_is_on_navmesh",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_check_spawner_is_on_navmesh.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_check_spawner_is_on_navmesh = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_cover_compromised_cooldown",
			Parent = "ai",
			FullName = "ai.npc_cover_compromised_cooldown",
			ServerAdmin = true,
			Description = "npc_cover_compromised_cooldown defines how long a cover point is marked as compromised before it's cleared again for selection. (default: 10)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_cover_compromised_cooldown.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_cover_compromised_cooldown = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_cover_info_tick_rate_multiplier",
			Parent = "ai",
			FullName = "ai.npc_cover_info_tick_rate_multiplier",
			ServerAdmin = true,
			Description = "The rate at which we gather information about available cover points. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 20)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_cover_info_tick_rate_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_cover_info_tick_rate_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_cover_path_vs_straight_dist_max_diff",
			Parent = "ai",
			FullName = "ai.npc_cover_path_vs_straight_dist_max_diff",
			ServerAdmin = true,
			Description = "npc_cover_path_vs_straight_dist_max_diff defines what the maximum difference between straight-line distance and path distance can be when evaluating cover points. (default: 2)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_cover_path_vs_straight_dist_max_diff.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_cover_path_vs_straight_dist_max_diff = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_cover_use_path_distance",
			Parent = "ai",
			FullName = "ai.npc_cover_use_path_distance",
			ServerAdmin = true,
			Description = "If npc_cover_use_path_distance is set to true then npcs will look at the distance between the cover point and their target using the path between the two, rather than the straight-line distance.",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_cover_use_path_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_cover_use_path_distance = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_deliberate_hit_randomizer",
			Parent = "ai",
			FullName = "ai.npc_deliberate_hit_randomizer",
			ServerAdmin = true,
			Description = "The percentage away from a maximum miss the randomizer is allowed to travel when shooting to deliberately hit the target (we don't want perfect hits with every shot). (default: 0.85f)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_deliberate_hit_randomizer.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_deliberate_hit_randomizer = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_deliberate_miss_offset_multiplier",
			Parent = "ai",
			FullName = "ai.npc_deliberate_miss_offset_multiplier",
			ServerAdmin = true,
			Description = "The offset with which the NPC will maximum miss the target. (default: 1.25)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_deliberate_miss_offset_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_deliberate_miss_offset_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_deliberate_miss_to_hit_alignment_time",
			Parent = "ai",
			FullName = "ai.npc_deliberate_miss_to_hit_alignment_time",
			ServerAdmin = true,
			Description = "The time it takes for the NPC to deliberately miss to the time the NPC tries to hit its target. (default: 1.5)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_deliberate_miss_to_hit_alignment_time.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_deliberate_miss_to_hit_alignment_time = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_door_trigger_size",
			Parent = "ai",
			FullName = "ai.npc_door_trigger_size",
			ServerAdmin = true,
			Description = "npc_door_trigger_size defines the size of the trigger box on doors that opens the door as npcs walk close to it (default: 1.5)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_door_trigger_size.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_door_trigger_size = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_enable",
			Parent = "ai",
			FullName = "ai.npc_enable",
			ServerAdmin = true,
			Description = "If npc_enable is set to false then npcs won't spawn. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_enable.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_enable = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_families_no_hurt",
			Parent = "ai",
			FullName = "ai.npc_families_no_hurt",
			ServerAdmin = true,
			Description = "If npc_families_no_hurt is true, npcs of the same family won't be able to hurt each other. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_families_no_hurt.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_families_no_hurt = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_gun_noise_silencer_modifier",
			Parent = "ai",
			FullName = "ai.npc_gun_noise_silencer_modifier",
			ServerAdmin = true,
			Description = "The modifier by which a silencer reduce the noise that a gun makes when shot. (Default: 0.15)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_gun_noise_silencer_modifier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_gun_noise_silencer_modifier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_htn_player_base_damage_modifier",
			Parent = "ai",
			FullName = "ai.npc_htn_player_base_damage_modifier",
			ServerAdmin = true,
			Description = "Baseline damage modifier for the new HTN Player NPCs to nerf their damage compared to the old NPCs. (default: 1.15f)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_htn_player_base_damage_modifier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_htn_player_base_damage_modifier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_htn_player_frustration_threshold",
			Parent = "ai",
			FullName = "ai.npc_htn_player_frustration_threshold",
			ServerAdmin = true,
			Description = "npc_htn_player_frustration_threshold defines where the frustration threshold for NPCs go, where they have the opportunity to change to a more aggressive tactic. (default: 3)",
			Variable = true,
			GetOveride = delegate()
			{
				int npc_htn_player_frustration_threshold = ConVar.AI.npc_htn_player_frustration_threshold;
				if (npc_htn_player_frustration_threshold < -1 || npc_htn_player_frustration_threshold > 127)
				{
					return npc_htn_player_frustration_threshold.ToString();
				}
				return Memoized.IntToString.Get(npc_htn_player_frustration_threshold);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_htn_player_frustration_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_ignore_chairs",
			Parent = "ai",
			FullName = "ai.npc_ignore_chairs",
			ServerAdmin = true,
			Description = "If npc_ignore_chairs is true, npcs won't care about seeking out and sitting in chairs. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_ignore_chairs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_ignore_chairs = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_junkpile_dist_aggro_gate",
			Parent = "ai",
			FullName = "ai.npc_junkpile_dist_aggro_gate",
			ServerAdmin = true,
			Description = "npc_junkpile_dist_aggro_gate define at what range (or closer) a junkpile scientist will get aggressive. (Default: 8)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_junkpile_dist_aggro_gate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_junkpile_dist_aggro_gate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_junkpilespawn_chance",
			Parent = "ai",
			FullName = "ai.npc_junkpilespawn_chance",
			ServerAdmin = true,
			Description = "defines the chance for scientists to spawn at NPC junkpiles. (Default: 0.1)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_junkpilespawn_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_junkpilespawn_chance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_max_junkpile_count",
			Parent = "ai",
			FullName = "ai.npc_max_junkpile_count",
			ServerAdmin = true,
			Description = "npc_max_junkpile_count define how many npcs can spawn into the world at junkpiles at the same time (does not include monuments) (Default: 30)",
			Variable = true,
			GetOveride = delegate()
			{
				int npc_max_junkpile_count = ConVar.AI.npc_max_junkpile_count;
				if (npc_max_junkpile_count < -1 || npc_max_junkpile_count > 127)
				{
					return npc_max_junkpile_count.ToString();
				}
				return Memoized.IntToString.Get(npc_max_junkpile_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_max_junkpile_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_max_population_military_tunnels",
			Parent = "ai",
			FullName = "ai.npc_max_population_military_tunnels",
			ServerAdmin = true,
			Description = "npc_max_population_military_tunnels defines the size of the npc population at military tunnels. (default: 3)",
			Variable = true,
			GetOveride = delegate()
			{
				int npc_max_population_military_tunnels = ConVar.AI.npc_max_population_military_tunnels;
				if (npc_max_population_military_tunnels < -1 || npc_max_population_military_tunnels > 127)
				{
					return npc_max_population_military_tunnels.ToString();
				}
				return Memoized.IntToString.Get(npc_max_population_military_tunnels);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_max_population_military_tunnels = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_max_roam_multiplier",
			Parent = "ai",
			FullName = "ai.npc_max_roam_multiplier",
			ServerAdmin = true,
			Description = "This is multiplied with the max roam range stat of an NPC to determine how far from its spawn point the NPC is allowed to roam. (default: 3)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_max_roam_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_max_roam_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_only_hurt_active_target_in_safezone",
			Parent = "ai",
			FullName = "ai.npc_only_hurt_active_target_in_safezone",
			ServerAdmin = true,
			Description = "If npc_only_hurt_active_target_in_safezone is true, npcs won't any player other than their actively targeted player when in a safe zone. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_only_hurt_active_target_in_safezone.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_only_hurt_active_target_in_safezone = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_patrol_point_cooldown",
			Parent = "ai",
			FullName = "ai.npc_patrol_point_cooldown",
			ServerAdmin = true,
			Description = "npc_patrol_point_cooldown defines the cooldown time on a patrol point until it's available again (default: 5)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_patrol_point_cooldown.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_patrol_point_cooldown = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_reasoning_system_tick_rate_multiplier",
			Parent = "ai",
			FullName = "ai.npc_reasoning_system_tick_rate_multiplier",
			ServerAdmin = true,
			Description = "The rate at which we tick the reasoning system. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 1)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_reasoning_system_tick_rate_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_reasoning_system_tick_rate_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_respawn_delay_max_military_tunnels",
			Parent = "ai",
			FullName = "ai.npc_respawn_delay_max_military_tunnels",
			ServerAdmin = true,
			Description = "npc_respawn_delay_max_military_tunnels defines the maximum delay between spawn ticks at military tunnels. (default: 1920)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_respawn_delay_max_military_tunnels.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_respawn_delay_max_military_tunnels = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_respawn_delay_min_military_tunnels",
			Parent = "ai",
			FullName = "ai.npc_respawn_delay_min_military_tunnels",
			ServerAdmin = true,
			Description = "npc_respawn_delay_min_military_tunnels defines the minimum delay between spawn ticks at military tunnels. (default: 480)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_respawn_delay_min_military_tunnels.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_respawn_delay_min_military_tunnels = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_sensory_system_tick_rate_multiplier",
			Parent = "ai",
			FullName = "ai.npc_sensory_system_tick_rate_multiplier",
			ServerAdmin = true,
			Description = "The rate at which we tick the sensory system. Minimum value is 1, as it multiplies with the tick-rate of the fixed AI tick rate of 0.1 (Default: 5)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_sensory_system_tick_rate_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_sensory_system_tick_rate_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_spawn_on_cargo_ship",
			Parent = "ai",
			FullName = "ai.npc_spawn_on_cargo_ship",
			ServerAdmin = true,
			Description = "Spawn NPCs on the Cargo Ship. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_spawn_on_cargo_ship.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_spawn_on_cargo_ship = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_spawn_on_deep_sea_islands",
			Parent = "ai",
			FullName = "ai.npc_spawn_on_deep_sea_islands",
			ServerAdmin = true,
			Description = "Spawn NPCs on deep sea islands (default: false)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_spawn_on_deep_sea_islands.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_spawn_on_deep_sea_islands = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_spawn_on_junkpile",
			Parent = "ai",
			FullName = "ai.npc_spawn_on_junkpile",
			ServerAdmin = true,
			Description = "Spawn NPCs on junkpiles (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_spawn_on_junkpile.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_spawn_on_junkpile = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_spawn_per_tick_max_military_tunnels",
			Parent = "ai",
			FullName = "ai.npc_spawn_per_tick_max_military_tunnels",
			ServerAdmin = true,
			Description = "npc_spawn_per_tick_max_military_tunnels defines how many can maximum spawn at once at military tunnels. (default: 1)",
			Variable = true,
			GetOveride = delegate()
			{
				int npc_spawn_per_tick_max_military_tunnels = ConVar.AI.npc_spawn_per_tick_max_military_tunnels;
				if (npc_spawn_per_tick_max_military_tunnels < -1 || npc_spawn_per_tick_max_military_tunnels > 127)
				{
					return npc_spawn_per_tick_max_military_tunnels.ToString();
				}
				return Memoized.IntToString.Get(npc_spawn_per_tick_max_military_tunnels);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_spawn_per_tick_max_military_tunnels = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_spawn_per_tick_min_military_tunnels",
			Parent = "ai",
			FullName = "ai.npc_spawn_per_tick_min_military_tunnels",
			ServerAdmin = true,
			Description = "npc_spawn_per_tick_min_military_tunnels defineshow many will minimum spawn at once at military tunnels. (default: 1)",
			Variable = true,
			GetOveride = delegate()
			{
				int npc_spawn_per_tick_min_military_tunnels = ConVar.AI.npc_spawn_per_tick_min_military_tunnels;
				if (npc_spawn_per_tick_min_military_tunnels < -1 || npc_spawn_per_tick_min_military_tunnels > 127)
				{
					return npc_spawn_per_tick_min_military_tunnels.ToString();
				}
				return Memoized.IntToString.Get(npc_spawn_per_tick_min_military_tunnels);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_spawn_per_tick_min_military_tunnels = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_speed_crouch_run",
			Parent = "ai",
			FullName = "ai.npc_speed_crouch_run",
			ServerAdmin = true,
			Description = "npc_speed_crouch_run define the speed of an npc when in the crouched run state, and should be a number between 0 and 1. (Default: 0.25)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_speed_crouch_run.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_speed_crouch_run = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_speed_crouch_walk",
			Parent = "ai",
			FullName = "ai.npc_speed_crouch_walk",
			ServerAdmin = true,
			Description = "npc_speed_walk define the speed of an npc when in the crouched walk state, and should be a number between 0 and 1. (Default: 0.1)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_speed_crouch_walk.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_speed_crouch_walk = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_speed_run",
			Parent = "ai",
			FullName = "ai.npc_speed_run",
			ServerAdmin = true,
			Description = "npc_speed_walk define the speed of an npc when in the run state, and should be a number between 0 and 1. (Default: 0.4)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_speed_run.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_speed_run = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_speed_sprint",
			Parent = "ai",
			FullName = "ai.npc_speed_sprint",
			ServerAdmin = true,
			Description = "npc_speed_walk define the speed of an npc when in the sprint state, and should be a number between 0 and 1. (Default: 1.0)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_speed_sprint.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_speed_sprint = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_speed_walk",
			Parent = "ai",
			FullName = "ai.npc_speed_walk",
			ServerAdmin = true,
			Description = "npc_speed_walk define the speed of an npc when in the walk state, and should be a number between 0 and 1. (Default: 0.18)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_speed_walk.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_speed_walk = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_use_new_aim_system",
			Parent = "ai",
			FullName = "ai.npc_use_new_aim_system",
			ServerAdmin = true,
			Description = "If npc_use_new_aim_system is true, npcs will miss on purpose on occasion, where the old system would randomize aim cone. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_use_new_aim_system.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_use_new_aim_system = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_use_thrown_weapons",
			Parent = "ai",
			FullName = "ai.npc_use_thrown_weapons",
			ServerAdmin = true,
			Description = "If npc_use_thrown_weapons is true, npcs will throw grenades, etc. This is an experimental feature. (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_use_thrown_weapons.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_use_thrown_weapons = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_valid_aim_cone",
			Parent = "ai",
			FullName = "ai.npc_valid_aim_cone",
			ServerAdmin = true,
			Description = "npc_valid_aim_cone defines how close their aim needs to be on target in order to fire. (default: 0.8)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_valid_aim_cone.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_valid_aim_cone = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npc_valid_mounted_aim_cone",
			Parent = "ai",
			FullName = "ai.npc_valid_mounted_aim_cone",
			ServerAdmin = true,
			Description = "npc_valid_mounted_aim_cone defines how close their aim needs to be on target in order to fire while mounted. (default: 0.92)",
			Variable = true,
			GetOveride = (() => ConVar.AI.npc_valid_mounted_aim_cone.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npc_valid_mounted_aim_cone = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npcbarksenabled",
			Parent = "ai",
			FullName = "ai.npcbarksenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.npcBarksEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npcBarksEnabled = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "npchealthmultiplier",
			Parent = "ai",
			FullName = "ai.npchealthmultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.npcHealthMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npcHealthMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npcswimming",
			Parent = "ai",
			FullName = "ai.npcswimming",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.npcswimming.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.npcswimming = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ocean_patrol_path_iterations",
			Parent = "ai",
			FullName = "ai.ocean_patrol_path_iterations",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int ocean_patrol_path_iterations = ConVar.AI.ocean_patrol_path_iterations;
				if (ocean_patrol_path_iterations < -1 || ocean_patrol_path_iterations > 127)
				{
					return ocean_patrol_path_iterations.ToString();
				}
				return Memoized.IntToString.Get(ocean_patrol_path_iterations);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AI.ocean_patrol_path_iterations = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printignoredplayers",
			Parent = "ai",
			FullName = "ai.printignoredplayers",
			ServerAdmin = true,
			Description = "Print a lost of all the players in the AI ignore list.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.printignoredplayers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "removeignoreplayer",
			Parent = "ai",
			FullName = "ai.removeignoreplayer",
			ServerAdmin = true,
			Description = "Remove a player (or command user if no player is specified) from the AIs ignore list.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.removeignoreplayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scientist_spawners_enabled",
			Parent = "ai",
			FullName = "ai.scientist_spawners_enabled",
			ServerAdmin = true,
			Description = "Do any kind of scientists spawn on the map (default: true)",
			Variable = true,
			GetOveride = (() => ConVar.AI.scientist_spawners_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.scientist_spawners_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "selectnpclookatserver",
			Parent = "ai",
			FullName = "ai.selectnpclookatserver",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.selectNPCLookatServer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sensetime",
			Parent = "ai",
			FullName = "ai.sensetime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.sensetime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.sensetime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setdestinationsamplenavmesh",
			Parent = "ai",
			FullName = "ai.setdestinationsamplenavmesh",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.setdestinationsamplenavmesh.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.setdestinationsamplenavmesh = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setnpcreactiontime",
			Parent = "ai",
			FullName = "ai.setnpcreactiontime",
			ServerAdmin = true,
			Description = "The time it takes for a NPC to fully notice a player standing right in front of them, in seconds.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.SetNpcReactionTime(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "showdistributions",
			Parent = "ai",
			FullName = "ai.showdistributions",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.showDistributions(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "showstate",
			Parent = "ai",
			FullName = "ai.showstate",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.showState(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleepwake",
			Parent = "ai",
			FullName = "ai.sleepwake",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.sleepwake.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.sleepwake = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleepwakestats",
			Parent = "ai",
			FullName = "ai.sleepwakestats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.sleepwakestats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spliceupdates",
			Parent = "ai",
			FullName = "ai.spliceupdates",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.spliceupdates.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.spliceupdates = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "think",
			Parent = "ai",
			FullName = "ai.think",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.think.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.think = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickrate",
			Parent = "ai",
			FullName = "ai.tickrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.tickrate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.tickrate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usecalculatepath",
			Parent = "ai",
			FullName = "ai.usecalculatepath",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.usecalculatepath.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.usecalculatepath = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usegrid",
			Parent = "ai",
			FullName = "ai.usegrid",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.usegrid.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.usegrid = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usesetdestinationfallback",
			Parent = "ai",
			FullName = "ai.usesetdestinationfallback",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AI.usesetdestinationfallback.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.usesetdestinationfallback = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wakesleepingai",
			Parent = "ai",
			FullName = "ai.wakesleepingai",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.AI.wakesleepingai(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "watchedangle",
			Parent = "ai",
			FullName = "ai.watchedangle",
			ServerAdmin = true,
			Description = "The angle under which the AI will think it's being watched by another entity",
			Variable = true,
			GetOveride = (() => ConVar.AI.watchedAngle.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AI.watchedAngle = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "admincheat",
			Parent = "antihack",
			FullName = "antihack.admincheat",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.admincheat.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.admincheat = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_inside_check",
			Parent = "antihack",
			FullName = "antihack.build_inside_check",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int build_inside_check = ConVar.AntiHack.build_inside_check;
				if (build_inside_check < -1 || build_inside_check > 127)
				{
					return build_inside_check.ToString();
				}
				return Memoized.IntToString.Get(build_inside_check);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.build_inside_check = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_losradius",
			Parent = "antihack",
			FullName = "antihack.build_losradius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.build_losradius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.build_losradius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_losradius_sleepingbag",
			Parent = "antihack",
			FullName = "antihack.build_losradius_sleepingbag",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.build_losradius_sleepingbag.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.build_losradius_sleepingbag = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_terraincheck",
			Parent = "antihack",
			FullName = "antihack.build_terraincheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.build_terraincheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.build_terraincheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_vehiclecheck",
			Parent = "antihack",
			FullName = "antihack.build_vehiclecheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.build_vehiclecheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.build_vehiclecheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debuglevel",
			Parent = "antihack",
			FullName = "antihack.debuglevel",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int debuglevel = ConVar.AntiHack.debuglevel;
				if (debuglevel < -1 || debuglevel > 127)
				{
					return debuglevel.ToString();
				}
				return Memoized.IntToString.Get(debuglevel);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.debuglevel = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enforcementlevel",
			Parent = "antihack",
			FullName = "antihack.enforcementlevel",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int enforcementlevel = ConVar.AntiHack.enforcementlevel;
				if (enforcementlevel < -1 || enforcementlevel > 127)
				{
					return enforcementlevel.ToString();
				}
				return Memoized.IntToString.Get(enforcementlevel);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.enforcementlevel = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "explosive_vehicle_parent_damage_deployables",
			Parent = "antihack",
			FullName = "antihack.explosive_vehicle_parent_damage_deployables",
			ServerAdmin = true,
			Description = "Should explosives parented to vehicles damage deployables",
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.explosive_vehicle_parent_damage_deployables.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.explosive_vehicle_parent_damage_deployables = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_clientframes",
			Parent = "antihack",
			FullName = "antihack.eye_clientframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_clientframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_clientframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_distance_parented_mounted_forgiveness",
			Parent = "antihack",
			FullName = "antihack.eye_distance_parented_mounted_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_distance_parented_mounted_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_distance_parented_mounted_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_forgiveness",
			Parent = "antihack",
			FullName = "antihack.eye_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_history_forgiveness",
			Parent = "antihack",
			FullName = "antihack.eye_history_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_history_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_history_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_history_penalty",
			Parent = "antihack",
			FullName = "antihack.eye_history_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_history_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_history_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_losradius",
			Parent = "antihack",
			FullName = "antihack.eye_losradius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_losradius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_losradius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_noclip_backtracking",
			Parent = "antihack",
			FullName = "antihack.eye_noclip_backtracking",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_noclip_backtracking.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_noclip_backtracking = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_noclip_cutoff",
			Parent = "antihack",
			FullName = "antihack.eye_noclip_cutoff",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_noclip_cutoff.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_noclip_cutoff = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_noclip_margin",
			Parent = "antihack",
			FullName = "antihack.eye_noclip_margin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_noclip_margin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_noclip_margin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_penalty",
			Parent = "antihack",
			FullName = "antihack.eye_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_protection",
			Parent = "antihack",
			FullName = "antihack.eye_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int eye_protection = ConVar.AntiHack.eye_protection;
				if (eye_protection < -1 || eye_protection > 127)
				{
					return eye_protection.ToString();
				}
				return Memoized.IntToString.Get(eye_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_serverframes",
			Parent = "antihack",
			FullName = "antihack.eye_serverframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_serverframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_serverframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_terraincheck",
			Parent = "antihack",
			FullName = "antihack.eye_terraincheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_terraincheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_terraincheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eye_vehiclecheck",
			Parent = "antihack",
			FullName = "antihack.eye_vehiclecheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.eye_vehiclecheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.eye_vehiclecheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_extrusion",
			Parent = "antihack",
			FullName = "antihack.flyhack_extrusion",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_extrusion.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_extrusion = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_forgiveness_horizontal",
			Parent = "antihack",
			FullName = "antihack.flyhack_forgiveness_horizontal",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_forgiveness_horizontal.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_forgiveness_horizontal = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_forgiveness_horizontal_inertia",
			Parent = "antihack",
			FullName = "antihack.flyhack_forgiveness_horizontal_inertia",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_forgiveness_horizontal_inertia.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_forgiveness_horizontal_inertia = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_forgiveness_vertical",
			Parent = "antihack",
			FullName = "antihack.flyhack_forgiveness_vertical",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_forgiveness_vertical.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_forgiveness_vertical = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_forgiveness_vertical_inertia",
			Parent = "antihack",
			FullName = "antihack.flyhack_forgiveness_vertical_inertia",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_forgiveness_vertical_inertia.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_forgiveness_vertical_inertia = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_margin",
			Parent = "antihack",
			FullName = "antihack.flyhack_margin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_margin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_margin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_maxsteps",
			Parent = "antihack",
			FullName = "antihack.flyhack_maxsteps",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int flyhack_maxsteps = ConVar.AntiHack.flyhack_maxsteps;
				if (flyhack_maxsteps < -1 || flyhack_maxsteps > 127)
				{
					return flyhack_maxsteps.ToString();
				}
				return Memoized.IntToString.Get(flyhack_maxsteps);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_maxsteps = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_penalty",
			Parent = "antihack",
			FullName = "antihack.flyhack_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_protection",
			Parent = "antihack",
			FullName = "antihack.flyhack_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int flyhack_protection = ConVar.AntiHack.flyhack_protection;
				if (flyhack_protection < -1 || flyhack_protection > 127)
				{
					return flyhack_protection.ToString();
				}
				return Memoized.IntToString.Get(flyhack_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_reject",
			Parent = "antihack",
			FullName = "antihack.flyhack_reject",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_reject.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_reject = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_stepsize",
			Parent = "antihack",
			FullName = "antihack.flyhack_stepsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_stepsize.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_stepsize = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flyhack_usecachedstate",
			Parent = "antihack",
			FullName = "antihack.flyhack_usecachedstate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.flyhack_usecachedstate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.flyhack_usecachedstate = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forceposition",
			Parent = "antihack",
			FullName = "antihack.forceposition",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.forceposition.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.forceposition = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "impact_effect_distance_forgiveness",
			Parent = "antihack",
			FullName = "antihack.impact_effect_distance_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.impact_effect_distance_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.impact_effect_distance_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxdeltatime",
			Parent = "antihack",
			FullName = "antihack.maxdeltatime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.maxdeltatime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.maxdeltatime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxdesync",
			Parent = "antihack",
			FullName = "antihack.maxdesync",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.maxdesync.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.maxdesync = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxviolation",
			Parent = "antihack",
			FullName = "antihack.maxviolation",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.maxviolation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.maxviolation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_backtracking",
			Parent = "antihack",
			FullName = "antihack.melee_backtracking",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_backtracking.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_backtracking = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_clientframes",
			Parent = "antihack",
			FullName = "antihack.melee_clientframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_clientframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_clientframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_forgiveness",
			Parent = "antihack",
			FullName = "antihack.melee_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_losforgiveness",
			Parent = "antihack",
			FullName = "antihack.melee_losforgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_losforgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_losforgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_penalty",
			Parent = "antihack",
			FullName = "antihack.melee_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_protection",
			Parent = "antihack",
			FullName = "antihack.melee_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int melee_protection = ConVar.AntiHack.melee_protection;
				if (melee_protection < -1 || melee_protection > 127)
				{
					return melee_protection.ToString();
				}
				return Memoized.IntToString.Get(melee_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_serverframes",
			Parent = "antihack",
			FullName = "antihack.melee_serverframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_serverframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_serverframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_terraincheck",
			Parent = "antihack",
			FullName = "antihack.melee_terraincheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_terraincheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_terraincheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "melee_vehiclecheck",
			Parent = "antihack",
			FullName = "antihack.melee_vehiclecheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.melee_vehiclecheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.melee_vehiclecheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mesh_inside_check_distance",
			Parent = "antihack",
			FullName = "antihack.mesh_inside_check_distance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.mesh_inside_check_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.mesh_inside_check_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "modelstate",
			Parent = "antihack",
			FullName = "antihack.modelstate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.modelstate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.modelstate = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_backtracking",
			Parent = "antihack",
			FullName = "antihack.noclip_backtracking",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_backtracking.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_backtracking = str.ToFloat(0f);
			},
			Default = "0.01"
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_margin",
			Parent = "antihack",
			FullName = "antihack.noclip_margin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_margin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_margin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_margin_dismount",
			Parent = "antihack",
			FullName = "antihack.noclip_margin_dismount",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_margin_dismount.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_margin_dismount = str.ToFloat(0f);
			},
			Default = "0.22"
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_maxsteps",
			Parent = "antihack",
			FullName = "antihack.noclip_maxsteps",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int noclip_maxsteps = ConVar.AntiHack.noclip_maxsteps;
				if (noclip_maxsteps < -1 || noclip_maxsteps > 127)
				{
					return noclip_maxsteps.ToString();
				}
				return Memoized.IntToString.Get(noclip_maxsteps);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_maxsteps = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_penalty",
			Parent = "antihack",
			FullName = "antihack.noclip_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_protection",
			Parent = "antihack",
			FullName = "antihack.noclip_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int noclip_protection = ConVar.AntiHack.noclip_protection;
				if (noclip_protection < -1 || noclip_protection > 127)
				{
					return noclip_protection.ToString();
				}
				return Memoized.IntToString.Get(noclip_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_reject",
			Parent = "antihack",
			FullName = "antihack.noclip_reject",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_reject.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_reject = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "noclip_stepsize",
			Parent = "antihack",
			FullName = "antihack.noclip_stepsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.noclip_stepsize.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.noclip_stepsize = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "objectplacement",
			Parent = "antihack",
			FullName = "antihack.objectplacement",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.objectplacement.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.objectplacement = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_anglechange",
			Parent = "antihack",
			FullName = "antihack.projectile_anglechange",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_anglechange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_anglechange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_backtracking",
			Parent = "antihack",
			FullName = "antihack.projectile_backtracking",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_backtracking.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_backtracking = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_clientframes",
			Parent = "antihack",
			FullName = "antihack.projectile_clientframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_clientframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_clientframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_damagedepth",
			Parent = "antihack",
			FullName = "antihack.projectile_damagedepth",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int projectile_damagedepth = ConVar.AntiHack.projectile_damagedepth;
				if (projectile_damagedepth < -1 || projectile_damagedepth > 127)
				{
					return projectile_damagedepth.ToString();
				}
				return Memoized.IntToString.Get(projectile_damagedepth);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_damagedepth = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_desync",
			Parent = "antihack",
			FullName = "antihack.projectile_desync",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_desync.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_desync = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_distance_forgiveness_minimum",
			Parent = "antihack",
			FullName = "antihack.projectile_distance_forgiveness_minimum",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_distance_forgiveness_minimum.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_distance_forgiveness_minimum = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_forgiveness",
			Parent = "antihack",
			FullName = "antihack.projectile_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_impactspawndepth",
			Parent = "antihack",
			FullName = "antihack.projectile_impactspawndepth",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int projectile_impactspawndepth = ConVar.AntiHack.projectile_impactspawndepth;
				if (projectile_impactspawndepth < -1 || projectile_impactspawndepth > 127)
				{
					return projectile_impactspawndepth.ToString();
				}
				return Memoized.IntToString.Get(projectile_impactspawndepth);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_impactspawndepth = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_losforgiveness",
			Parent = "antihack",
			FullName = "antihack.projectile_losforgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_losforgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_losforgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_penalty",
			Parent = "antihack",
			FullName = "antihack.projectile_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_positionoffset",
			Parent = "antihack",
			FullName = "antihack.projectile_positionoffset",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_positionoffset.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_positionoffset = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_protection",
			Parent = "antihack",
			FullName = "antihack.projectile_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int projectile_protection = ConVar.AntiHack.projectile_protection;
				if (projectile_protection < -1 || projectile_protection > 127)
				{
					return projectile_protection.ToString();
				}
				return Memoized.IntToString.Get(projectile_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_serverframes",
			Parent = "antihack",
			FullName = "antihack.projectile_serverframes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_serverframes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_serverframes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_terraincheck",
			Parent = "antihack",
			FullName = "antihack.projectile_terraincheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_terraincheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_terraincheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_trajectory",
			Parent = "antihack",
			FullName = "antihack.projectile_trajectory",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_trajectory.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_trajectory = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_trajectory_update",
			Parent = "antihack",
			FullName = "antihack.projectile_trajectory_update",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_trajectory_update.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_trajectory_update = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_update_limit",
			Parent = "antihack",
			FullName = "antihack.projectile_update_limit",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int projectile_update_limit = ConVar.AntiHack.projectile_update_limit;
				if (projectile_update_limit < -1 || projectile_update_limit > 127)
				{
					return projectile_update_limit.ToString();
				}
				return Memoized.IntToString.Get(projectile_update_limit);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_update_limit = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_vehiclecheck",
			Parent = "antihack",
			FullName = "antihack.projectile_vehiclecheck",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_vehiclecheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_vehiclecheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "projectile_velocitychange",
			Parent = "antihack",
			FullName = "antihack.projectile_velocitychange",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.projectile_velocitychange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.projectile_velocitychange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "relaxationpause",
			Parent = "antihack",
			FullName = "antihack.relaxationpause",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.relaxationpause.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.relaxationpause = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "relaxationrate",
			Parent = "antihack",
			FullName = "antihack.relaxationrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.relaxationrate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.relaxationrate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reporting",
			Parent = "antihack",
			FullName = "antihack.reporting",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.reporting.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.reporting = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpc_timer_forgiveness",
			Parent = "antihack",
			FullName = "antihack.rpc_timer_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.rpc_timer_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.rpc_timer_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpcstallfade",
			Parent = "antihack",
			FullName = "antihack.rpcstallfade",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.rpcstallfade.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.rpcstallfade = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpcstallmode",
			Parent = "antihack",
			FullName = "antihack.rpcstallmode",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int rpcstallmode = ConVar.AntiHack.rpcstallmode;
				if (rpcstallmode < -1 || rpcstallmode > 127)
				{
					return rpcstallmode.ToString();
				}
				return Memoized.IntToString.Get(rpcstallmode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.rpcstallmode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpcstallthreshold",
			Parent = "antihack",
			FullName = "antihack.rpcstallthreshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.rpcstallthreshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.rpcstallthreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_admin_bypass",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_admin_bypass",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_admin_bypass.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_admin_bypass = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_blocked_grid_threshold",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_blocked_grid_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int server_occlusion_blocked_grid_threshold = ConVar.AntiHack.server_occlusion_blocked_grid_threshold;
				if (server_occlusion_blocked_grid_threshold < -1 || server_occlusion_blocked_grid_threshold > 127)
				{
					return server_occlusion_blocked_grid_threshold.ToString();
				}
				return Memoized.IntToString.Get(server_occlusion_blocked_grid_threshold);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_blocked_grid_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_caching",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_caching",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_caching.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_caching = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_disable_los",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_disable_los",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_disable_los.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_disable_los = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_disable_sleeper_los",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_disable_sleeper_los",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_disable_sleeper_los.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_disable_sleeper_los = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_neighbour_threshold",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_neighbour_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int server_occlusion_neighbour_threshold = ConVar.AntiHack.server_occlusion_neighbour_threshold;
				if (server_occlusion_neighbour_threshold < -1 || server_occlusion_neighbour_threshold > 127)
				{
					return server_occlusion_neighbour_threshold.ToString();
				}
				return Memoized.IntToString.Get(server_occlusion_neighbour_threshold);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_neighbour_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_save_grid",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_save_grid",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_save_grid.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_save_grid = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_occlusion_use_neighbour_thresholds",
			Parent = "antihack",
			FullName = "antihack.server_occlusion_use_neighbour_thresholds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.server_occlusion_use_neighbour_thresholds.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.server_occlusion_use_neighbour_thresholds = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverside_fall_damage",
			Parent = "antihack",
			FullName = "antihack.serverside_fall_damage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.serverside_fall_damage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.serverside_fall_damage = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_forgiveness",
			Parent = "antihack",
			FullName = "antihack.speedhack_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.speedhack_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_forgiveness_inertia",
			Parent = "antihack",
			FullName = "antihack.speedhack_forgiveness_inertia",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.speedhack_forgiveness_inertia.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_forgiveness_inertia = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_penalty",
			Parent = "antihack",
			FullName = "antihack.speedhack_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.speedhack_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_protection",
			Parent = "antihack",
			FullName = "antihack.speedhack_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int speedhack_protection = ConVar.AntiHack.speedhack_protection;
				if (speedhack_protection < -1 || speedhack_protection > 127)
				{
					return speedhack_protection.ToString();
				}
				return Memoized.IntToString.Get(speedhack_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_reject",
			Parent = "antihack",
			FullName = "antihack.speedhack_reject",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.speedhack_reject.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_reject = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "speedhack_slopespeed",
			Parent = "antihack",
			FullName = "antihack.speedhack_slopespeed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.speedhack_slopespeed.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.speedhack_slopespeed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_check_geometry",
			Parent = "antihack",
			FullName = "antihack.terrain_check_geometry",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.terrain_check_geometry.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_check_geometry = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_kill",
			Parent = "antihack",
			FullName = "antihack.terrain_kill",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.terrain_kill.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_kill = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_padding",
			Parent = "antihack",
			FullName = "antihack.terrain_padding",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.terrain_padding.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_padding = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_penalty",
			Parent = "antihack",
			FullName = "antihack.terrain_penalty",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.terrain_penalty.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_penalty = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_protection",
			Parent = "antihack",
			FullName = "antihack.terrain_protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int terrain_protection = ConVar.AntiHack.terrain_protection;
				if (terrain_protection < -1 || terrain_protection > 127)
				{
					return terrain_protection.ToString();
				}
				return Memoized.IntToString.Get(terrain_protection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_protection = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "terrain_timeslice",
			Parent = "antihack",
			FullName = "antihack.terrain_timeslice",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int terrain_timeslice = ConVar.AntiHack.terrain_timeslice;
				if (terrain_timeslice < -1 || terrain_timeslice > 127)
				{
					return terrain_timeslice.ToString();
				}
				return Memoized.IntToString.Get(terrain_timeslice);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.terrain_timeslice = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_buffer_noclip_threshold",
			Parent = "antihack",
			FullName = "antihack.tick_buffer_noclip_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_buffer_noclip_threshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_buffer_noclip_threshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_buffer_preventions",
			Parent = "antihack",
			FullName = "antihack.tick_buffer_preventions",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_buffer_preventions.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_buffer_preventions = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_buffer_reject_threshold",
			Parent = "antihack",
			FullName = "antihack.tick_buffer_reject_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_buffer_reject_threshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_buffer_reject_threshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_buffer_server_lag_threshold",
			Parent = "antihack",
			FullName = "antihack.tick_buffer_server_lag_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_buffer_server_lag_threshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_buffer_server_lag_threshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_distance_forgiveness",
			Parent = "antihack",
			FullName = "antihack.tick_distance_forgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_distance_forgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_distance_forgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_max_distance",
			Parent = "antihack",
			FullName = "antihack.tick_max_distance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_max_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_max_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_max_distance_falling",
			Parent = "antihack",
			FullName = "antihack.tick_max_distance_falling",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_max_distance_falling.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_max_distance_falling = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_max_distance_parented",
			Parent = "antihack",
			FullName = "antihack.tick_max_distance_parented",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tick_max_distance_parented.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tick_max_distance_parented = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickhistoryforgiveness",
			Parent = "antihack",
			FullName = "antihack.tickhistoryforgiveness",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tickhistoryforgiveness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tickhistoryforgiveness = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickhistorytime",
			Parent = "antihack",
			FullName = "antihack.tickhistorytime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.tickhistorytime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.tickhistorytime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_legacy_mesh_inside_check",
			Parent = "antihack",
			FullName = "antihack.use_legacy_mesh_inside_check",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.AntiHack.use_legacy_mesh_inside_check.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.use_legacy_mesh_inside_check = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "userlevel",
			Parent = "antihack",
			FullName = "antihack.userlevel",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int userlevel = ConVar.AntiHack.userlevel;
				if (userlevel < -1 || userlevel > 127)
				{
					return userlevel.ToString();
				}
				return Memoized.IntToString.Get(userlevel);
			},
			SetOveride = delegate(string str)
			{
				ConVar.AntiHack.userlevel = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "alarmcooldown",
			Parent = "app",
			FullName = "app.alarmcooldown",
			ServerAdmin = true,
			Description = "Cooldown time before alarms can send another notification (in seconds)",
			Variable = true,
			GetOveride = (() => ConVar.App.alarmcooldown.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.App.alarmcooldown = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "appban",
			Parent = "app",
			FullName = "app.appban",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.appban(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "appunban",
			Parent = "app",
			FullName = "app.appunban",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.appunban(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "connections",
			Parent = "app",
			FullName = "app.connections",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.connections(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "info",
			Parent = "app",
			FullName = "app.info",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.info(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listenip",
			Parent = "app",
			FullName = "app.listenip",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.App.listenip ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.App.listenip = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxconnections",
			Parent = "app",
			FullName = "app.maxconnections",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxconnections = ConVar.App.maxconnections;
				if (maxconnections < -1 || maxconnections > 127)
				{
					return maxconnections.ToString();
				}
				return Memoized.IntToString.Get(maxconnections);
			},
			SetOveride = delegate(string str)
			{
				ConVar.App.maxconnections = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxconnectionsperip",
			Parent = "app",
			FullName = "app.maxconnectionsperip",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxconnectionsperip = ConVar.App.maxconnectionsperip;
				if (maxconnectionsperip < -1 || maxconnectionsperip > 127)
				{
					return maxconnectionsperip.ToString();
				}
				return Memoized.IntToString.Get(maxconnectionsperip);
			},
			SetOveride = delegate(string str)
			{
				ConVar.App.maxconnectionsperip = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxmessagesize",
			Parent = "app",
			FullName = "app.maxmessagesize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxmessagesize = ConVar.App.maxmessagesize;
				if (maxmessagesize < -1 || maxmessagesize > 127)
				{
					return maxmessagesize.ToString();
				}
				return Memoized.IntToString.Get(maxmessagesize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.App.maxmessagesize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifications",
			Parent = "app",
			FullName = "app.notifications",
			ServerAdmin = true,
			Description = "Enables sending push notifications",
			Variable = true,
			GetOveride = (() => ConVar.App.notifications.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.App.notifications = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pair",
			Parent = "app",
			FullName = "app.pair",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.pair(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "port",
			Parent = "app",
			FullName = "app.port",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int port = ConVar.App.port;
				if (port < -1 || port > 127)
				{
					return port.ToString();
				}
				return Memoized.IntToString.Get(port);
			},
			SetOveride = delegate(string str)
			{
				ConVar.App.port = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "publicip",
			Parent = "app",
			FullName = "app.publicip",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.App.publicip ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.App.publicip = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "queuelimit",
			Parent = "app",
			FullName = "app.queuelimit",
			ServerAdmin = true,
			Description = "Max number of queued messages - set to 0 to disable message processing",
			Variable = true,
			GetOveride = delegate()
			{
				int queuelimit = ConVar.App.queuelimit;
				if (queuelimit < -1 || queuelimit > 127)
				{
					return queuelimit.ToString();
				}
				return Memoized.IntToString.Get(queuelimit);
			},
			SetOveride = delegate(string str)
			{
				ConVar.App.queuelimit = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "regeneratetoken",
			Parent = "app",
			FullName = "app.regeneratetoken",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.regeneratetoken(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetlimiter",
			Parent = "app",
			FullName = "app.resetlimiter",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.resetlimiter(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "retry_initialize",
			Parent = "app",
			FullName = "app.retry_initialize",
			ServerAdmin = true,
			Description = "Retry initializing the Rust+ companion server if it previously failed",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.App.retry_initialize(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverid",
			Parent = "app",
			FullName = "app.serverid",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.App.serverid ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.App.serverid = str;
			},
			Default = ""
		},
		new ConsoleSystem.Command
		{
			Name = "update",
			Parent = "app",
			FullName = "app.update",
			ServerAdmin = true,
			Description = "Disables updating entirely - emergency use only",
			Variable = true,
			GetOveride = (() => ConVar.App.update.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.App.update = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "verbose",
			Parent = "batching",
			FullName = "batching.verbose",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int verbose = ConVar.Batching.verbose;
				if (verbose < -1 || verbose > 127)
				{
					return verbose.ToString();
				}
				return Memoized.IntToString.Get(verbose);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Batching.verbose = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "crouch_server",
			Parent = "bot",
			FullName = "bot.crouch_server",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Bot.crouch_server(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sv_exec_command",
			Parent = "bot",
			FullName = "bot.sv_exec_command",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Bot.sv_exec_command(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sv_exec_command_all",
			Parent = "bot",
			FullName = "bot.sv_exec_command_all",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Bot.sv_exec_command_all(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sv_exec_command_sphere",
			Parent = "bot",
			FullName = "bot.sv_exec_command_sphere",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Bot.sv_exec_command_sphere(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "bradley",
			FullName = "bradley.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Bradley.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Bradley.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "quickrespawn",
			Parent = "bradley",
			FullName = "bradley.quickrespawn",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Bradley.quickrespawn(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawndelayminutes",
			Parent = "bradley",
			FullName = "bradley.respawndelayminutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Bradley.respawnDelayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Bradley.respawnDelayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawndelayvariance",
			Parent = "bradley",
			FullName = "bradley.respawndelayvariance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Bradley.respawnDelayVariance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Bradley.respawnDelayVariance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cardgamesay",
			Parent = "chat",
			FullName = "chat.cardgamesay",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Chat.cardgamesay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clansay",
			Parent = "chat",
			FullName = "chat.clansay",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Chat.clansay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "chat",
			FullName = "chat.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "globalchat",
			Parent = "chat",
			FullName = "chat.globalchat",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.globalchat.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.globalchat = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "hidechatintutorial",
			Parent = "chat",
			FullName = "chat.hidechatintutorial",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.hideChatInTutorial.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.hideChatInTutorial = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "historysize",
			Parent = "chat",
			FullName = "chat.historysize",
			ServerAdmin = true,
			Description = "Number of messages to keep in memory for chat history",
			Variable = true,
			GetOveride = delegate()
			{
				int historysize = ConVar.Chat.historysize;
				if (historysize < -1 || historysize > 127)
				{
					return historysize.ToString();
				}
				return Memoized.IntToString.Get(historysize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Chat.historysize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "localchat",
			Parent = "chat",
			FullName = "chat.localchat",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.localchat.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.localchat = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "localchatrange",
			Parent = "chat",
			FullName = "chat.localchatrange",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.localChatRange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.localChatRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "localsay",
			Parent = "chat",
			FullName = "chat.localsay",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Chat.localsay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "say",
			Parent = "chat",
			FullName = "chat.say",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Chat.say(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "search",
			Parent = "chat",
			FullName = "chat.search",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				IEnumerable<ConVar.Chat.ChatEntry> rval = ConVar.Chat.search(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverlog",
			Parent = "chat",
			FullName = "chat.serverlog",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Chat.serverlog.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Chat.serverlog = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tail",
			Parent = "chat",
			FullName = "chat.tail",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				IEnumerable<ConVar.Chat.ChatEntry> rval = ConVar.Chat.tail(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teamsay",
			Parent = "chat",
			FullName = "chat.teamsay",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Chat.teamsay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "editsrequireclantable",
			Parent = "clan",
			FullName = "clan.editsrequireclantable",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "If enabled then players will need to be near a Clan Table to make changes to clans",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Clan.editsRequireClanTable.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Clan.editsRequireClanTable = str.ToBool();
			},
			Default = "true"
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "clan",
			FullName = "clan.enabled",
			ServerAdmin = true,
			Description = "Enables the clan system if set to true (must be set at boot, requires restart)",
			Variable = true,
			GetOveride = (() => ConVar.Clan.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Clan.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "info",
			Parent = "clan",
			FullName = "clan.info",
			ServerAdmin = true,
			Description = "Prints info about a clan given its ID",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Clan.Info(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxmembercount",
			Parent = "clan",
			FullName = "clan.maxmembercount",
			ServerAdmin = true,
			Description = "Maximum number of members each clan can have (local backend only!)",
			Variable = true,
			GetOveride = delegate()
			{
				int maxMemberCount = ConVar.Clan.maxMemberCount;
				if (maxMemberCount < -1 || maxMemberCount > 127)
				{
					return maxMemberCount.ToString();
				}
				return Memoized.IntToString.Get(maxMemberCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.maxMemberCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scorefordestroyingbradley",
			Parent = "clan",
			FullName = "clan.scorefordestroyingbradley",
			ServerAdmin = true,
			Description = "How much score players earn for destroying bradley",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForDestroyingBradley = ConVar.Clan.scoreForDestroyingBradley;
				if (scoreForDestroyingBradley < -1 || scoreForDestroyingBradley > 127)
				{
					return scoreForDestroyingBradley.ToString();
				}
				return Memoized.IntToString.Get(scoreForDestroyingBradley);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForDestroyingBradley = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scorefordestroyingtoolcupboards",
			Parent = "clan",
			FullName = "clan.scorefordestroyingtoolcupboards",
			ServerAdmin = true,
			Description = "How much score players earn for destroying other player's tool cupboards",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForDestroyingToolCupboards = ConVar.Clan.scoreForDestroyingToolCupboards;
				if (scoreForDestroyingToolCupboards < -1 || scoreForDestroyingToolCupboards > 127)
				{
					return scoreForDestroyingToolCupboards.ToString();
				}
				return Memoized.IntToString.Get(scoreForDestroyingToolCupboards);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForDestroyingToolCupboards = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforhackingcrates",
			Parent = "clan",
			FullName = "clan.scoreforhackingcrates",
			ServerAdmin = true,
			Description = "How much score players earn for hacking crates",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForHackingCrates = ConVar.Clan.scoreForHackingCrates;
				if (scoreForHackingCrates < -1 || scoreForHackingCrates > 127)
				{
					return scoreForHackingCrates.ToString();
				}
				return Memoized.IntToString.Get(scoreForHackingCrates);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForHackingCrates = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforkilledbyplayerinotherclan",
			Parent = "clan",
			FullName = "clan.scoreforkilledbyplayerinotherclan",
			ServerAdmin = true,
			Description = "How much score players earn for being killed by a player in another clan (this value should be negative)",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForKilledByPlayerInOtherClan = ConVar.Clan.scoreForKilledByPlayerInOtherClan;
				if (scoreForKilledByPlayerInOtherClan < -1 || scoreForKilledByPlayerInOtherClan > 127)
				{
					return scoreForKilledByPlayerInOtherClan.ToString();
				}
				return Memoized.IntToString.Get(scoreForKilledByPlayerInOtherClan);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForKilledByPlayerInOtherClan = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforkillingplayerinotherclan",
			Parent = "clan",
			FullName = "clan.scoreforkillingplayerinotherclan",
			ServerAdmin = true,
			Description = "How much score players earn for killing a player in another clan",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForKillingPlayerInOtherClan = ConVar.Clan.scoreForKillingPlayerInOtherClan;
				if (scoreForKillingPlayerInOtherClan < -1 || scoreForKillingPlayerInOtherClan > 127)
				{
					return scoreForKillingPlayerInOtherClan.ToString();
				}
				return Memoized.IntToString.Get(scoreForKillingPlayerInOtherClan);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForKillingPlayerInOtherClan = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforkillingunarmedplayer",
			Parent = "clan",
			FullName = "clan.scoreforkillingunarmedplayer",
			ServerAdmin = true,
			Description = "How much score players earn for killing unarmed players (this value should be negative)",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForKillingUnarmedPlayer = ConVar.Clan.scoreForKillingUnarmedPlayer;
				if (scoreForKillingUnarmedPlayer < -1 || scoreForKillingUnarmedPlayer > 127)
				{
					return scoreForKillingUnarmedPlayer.ToString();
				}
				return Memoized.IntToString.Get(scoreForKillingUnarmedPlayer);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForKillingUnarmedPlayer = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforlootingelitecrate",
			Parent = "clan",
			FullName = "clan.scoreforlootingelitecrate",
			ServerAdmin = true,
			Description = "How much score players earn for looting an elite crate",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForLootingEliteCrate = ConVar.Clan.scoreForLootingEliteCrate;
				if (scoreForLootingEliteCrate < -1 || scoreForLootingEliteCrate > 127)
				{
					return scoreForLootingEliteCrate.ToString();
				}
				return Memoized.IntToString.Get(scoreForLootingEliteCrate);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForLootingEliteCrate = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforopeninghackedcrates",
			Parent = "clan",
			FullName = "clan.scoreforopeninghackedcrates",
			ServerAdmin = true,
			Description = "How much score players earn for opening hacked crates",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForOpeningHackedCrates = ConVar.Clan.scoreForOpeningHackedCrates;
				if (scoreForOpeningHackedCrates < -1 || scoreForOpeningHackedCrates > 127)
				{
					return scoreForOpeningHackedCrates.ToString();
				}
				return Memoized.IntToString.Get(scoreForOpeningHackedCrates);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForOpeningHackedCrates = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforreachingcargoship",
			Parent = "clan",
			FullName = "clan.scoreforreachingcargoship",
			ServerAdmin = true,
			Description = "How much score players earn for reaching cargo ship",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForReachingCargoShip = ConVar.Clan.scoreForReachingCargoShip;
				if (scoreForReachingCargoShip < -1 || scoreForReachingCargoShip > 127)
				{
					return scoreForReachingCargoShip.ToString();
				}
				return Memoized.IntToString.Get(scoreForReachingCargoShip);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForReachingCargoShip = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scoreforrunningexcavator",
			Parent = "clan",
			FullName = "clan.scoreforrunningexcavator",
			ServerAdmin = true,
			Description = "How much score players earn for running the excavator",
			Variable = true,
			GetOveride = delegate()
			{
				int scoreForRunningExcavator = ConVar.Clan.scoreForRunningExcavator;
				if (scoreForRunningExcavator < -1 || scoreForRunningExcavator > 127)
				{
					return scoreForRunningExcavator.ToString();
				}
				return Memoized.IntToString.Get(scoreForRunningExcavator);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Clan.scoreForRunningExcavator = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "search",
			Parent = "console",
			FullName = "console.search",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				IEnumerable<Facepunch.Output.Entry> rval = ConVar.Console.search(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tail",
			Parent = "console",
			FullName = "console.tail",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				IEnumerable<Facepunch.Output.Entry> rval = ConVar.Console.tail(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "frameminutes",
			Parent = "construct",
			FullName = "construct.frameminutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Construct.frameminutes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Construct.frameminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "copybox_sv",
			Parent = "copypaste",
			FullName = "copypaste.copybox_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.copybox_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "copybuilding_sv",
			Parent = "copypaste",
			FullName = "copypaste.copybuilding_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.copybuilding_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "copyradius_sv",
			Parent = "copypaste",
			FullName = "copypaste.copyradius_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.copyradius_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "download_paste",
			Parent = "copypaste",
			FullName = "copypaste.download_paste",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.download_paste(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killbox_sv",
			Parent = "copypaste",
			FullName = "copypaste.killbox_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.killbox_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "list_pastes_sv",
			Parent = "copypaste",
			FullName = "copypaste.list_pastes_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.list_pastes_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printselection_sv",
			Parent = "copypaste",
			FullName = "copypaste.printselection_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.printselection_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "undopaste_sv",
			Parent = "copypaste",
			FullName = "copypaste.undopaste_sv",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.CopyPaste.undopaste_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "add",
			Parent = "craft",
			FullName = "craft.add",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Craft.add(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cancel",
			Parent = "craft",
			FullName = "craft.cancel",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Craft.cancel(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "canceltask",
			Parent = "craft",
			FullName = "craft.canceltask",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Craft.canceltask(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fasttracktask",
			Parent = "craft",
			FullName = "craft.fasttracktask",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Craft.fasttracktask(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "instant",
			Parent = "craft",
			FullName = "craft.instant",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Craft.instant.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Craft.instant = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allusers",
			Parent = "creative",
			FullName = "creative.allusers",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Apply creative mode to the entire server",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.allUsers.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.allUsers = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "alwaysonenabled",
			Parent = "creative",
			FullName = "creative.alwaysonenabled",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.alwaysOnEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.alwaysOnEnabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bypassholdtoplaceduration",
			Parent = "creative",
			FullName = "creative.bypassholdtoplaceduration",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Bypasses bypassHoldToPlaceDuration when deploying items",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.bypassHoldToPlaceDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.bypassHoldToPlaceDuration = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "freebuild",
			Parent = "creative",
			FullName = "creative.freebuild",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Build blocks for free",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.freeBuild.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.freeBuild = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "freeplacement",
			Parent = "creative",
			FullName = "creative.freeplacement",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Bypasses all placement checks",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.freePlacement.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.freePlacement = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "freerepair",
			Parent = "creative",
			FullName = "creative.freerepair",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Bypass the 30s repair cooldown when repairing objects",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.freeRepair.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.freeRepair = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "togglealwayson",
			Parent = "creative",
			FullName = "creative.togglealwayson",
			ServerAdmin = true,
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Creative.toggleAlwaysOn(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglealwaysonall",
			Parent = "creative",
			FullName = "creative.togglealwaysonall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Creative.toggleAlwaysOnAll(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglealwaysonradius",
			Parent = "creative",
			FullName = "creative.togglealwaysonradius",
			ServerAdmin = true,
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Creative.toggleAlwaysOnRadius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglecreativemodeuser",
			Parent = "creative",
			FullName = "creative.togglecreativemodeuser",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Creative.toggleCreativeModeUser(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unlimitedio",
			Parent = "creative",
			FullName = "creative.unlimitedio",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Bypasses limits on IO length and points",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Creative.unlimitedIo.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Creative.unlimitedIo = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "export",
			Parent = "data",
			FullName = "data.export",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Data.export(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ddrawother",
			Parent = "ddraw",
			FullName = "ddraw.ddrawother",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DDraw.ddrawother(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "applybuildingblockrandomisation",
			Parent = "debug",
			FullName = "debug.applybuildingblockrandomisation",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.applyBuildingBlockRandomisation(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "applypuzzleresettime",
			Parent = "debug",
			FullName = "debug.applypuzzleresettime",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.applyPuzzleResetTime(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bag_respawn_parenting",
			Parent = "debug",
			FullName = "debug.bag_respawn_parenting",
			ServerAdmin = true,
			Description = "Whether to parent players immediately on spawning to a boat if the bag is on a boat",
			Variable = true,
			GetOveride = (() => ConVar.Debugging.bag_respawn_parenting.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.bag_respawn_parenting = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bench_io",
			Parent = "debug",
			FullName = "debug.bench_io",
			ServerAdmin = true,
			Description = "Spawn lots of IO entities to lag the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.bench_io(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakheld",
			Parent = "debug",
			FullName = "debug.breakheld",
			ServerAdmin = true,
			Description = "Break the current held object",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.breakheld(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakheld_almost",
			Parent = "debug",
			FullName = "debug.breakheld_almost",
			ServerAdmin = true,
			Description = "Almost break the current held object",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.breakheld_almost(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakitem",
			Parent = "debug",
			FullName = "debug.breakitem",
			ServerAdmin = true,
			Description = "Break all the items in your inventory whose name match the passed string",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.breakitem(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakshield",
			Parent = "debug",
			FullName = "debug.breakshield",
			ServerAdmin = true,
			Description = "Breaks the currently held shield",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.breakshield(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "callbacks",
			Parent = "debug",
			FullName = "debug.callbacks",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.callbacks.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.callbacks = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "checkparentingtriggers",
			Parent = "debug",
			FullName = "debug.checkparentingtriggers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.checkparentingtriggers.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.checkparentingtriggers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "checktriggers",
			Parent = "debug",
			FullName = "debug.checktriggers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.checktriggers.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.checktriggers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearplayermodifiers",
			Parent = "debug",
			FullName = "debug.clearplayermodifiers",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.clearPlayerModifiers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cleartutorialforplayer",
			Parent = "debug",
			FullName = "debug.cleartutorialforplayer",
			ServerAdmin = true,
			Description = "If a player ends up stuck on a tutorial for any reason this will clear the island and reset the player (will also kill player)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.clearTutorialForPlayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "completemission",
			Parent = "debug",
			FullName = "debug.completemission",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.completeMission(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "completemissionstage",
			Parent = "debug",
			FullName = "debug.completemissionstage",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.completeMissionStage(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "completetutorial",
			Parent = "debug",
			FullName = "debug.completetutorial",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.completeTutorial(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "console_print_color",
			Parent = "debug",
			FullName = "debug.console_print_color",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.console_print_color(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "console_spam",
			Parent = "debug",
			FullName = "debug.console_spam",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.console_spam(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "conveyorstrictmodereport",
			Parent = "debug",
			FullName = "debug.conveyorstrictmodereport",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.conveyorStrictModeReport(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugclippingchecks",
			Parent = "debug",
			FullName = "debug.debugclippingchecks",
			ServerAdmin = true,
			Description = "Shows debug info for what objects are causing clipping checks to fail.",
			Variable = true,
			GetOveride = (() => ConVar.Debugging.DebugClippingChecks.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.DebugClippingChecks = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugdismounts",
			Parent = "debug",
			FullName = "debug.debugdismounts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.DebugDismounts.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.DebugDismounts = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deleteentitiesbyshortname",
			Parent = "debug",
			FullName = "debug.deleteentitiesbyshortname",
			ServerAdmin = true,
			Description = "<shortname> (optional: <radius>) - Delete entities with the given short prefab name",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.deleteEntitiesByShortname(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deleteentitybyid",
			Parent = "debug",
			FullName = "debug.deleteentitybyid",
			ServerAdmin = true,
			Description = "Delete entities by id. Supports multiple arguments",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.deleteEntityById(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disablecondition",
			Parent = "debug",
			FullName = "debug.disablecondition",
			ServerAdmin = true,
			Description = "Do not damage any items",
			Variable = true,
			GetOveride = (() => ConVar.Debugging.disablecondition.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.disablecondition = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disablelootnavobstaclesindeepsea",
			Parent = "debug",
			FullName = "debug.disablelootnavobstaclesindeepsea",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.disableLootNavObstaclesInDeepSea.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.disableLootNavObstaclesInDeepSea = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drink",
			Parent = "debug",
			FullName = "debug.drink",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.drink(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropworlditems",
			Parent = "debug",
			FullName = "debug.dropworlditems",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.dropWorldItems(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "eat",
			Parent = "debug",
			FullName = "debug.eat",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.eat(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enable_player_movement",
			Parent = "debug",
			FullName = "debug.enable_player_movement",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.enable_player_movement(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fillmounts",
			Parent = "debug",
			FullName = "debug.fillmounts",
			ServerAdmin = true,
			Description = "fillmounts <radius> - Spawns and mounts a player on every mount point in radius",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.fillmounts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flushgroup",
			Parent = "debug",
			FullName = "debug.flushgroup",
			ServerAdmin = true,
			Description = "Takes you in and out of your current network group, causing you to delete and then download all entities in your PVS again",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.flushgroup(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "foodspoilingdeducttimehours",
			Parent = "debug",
			FullName = "debug.foodspoilingdeducttimehours",
			ServerAdmin = true,
			Description = "Deducts the given number of hours from all spoilable food on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.FoodSpoilingDeductTimeHours(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "foodspoilinginventoryhours",
			Parent = "debug",
			FullName = "debug.foodspoilinginventoryhours",
			ServerAdmin = true,
			Description = "Applies the given number of hours to all food in the players inventory",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.FoodSpoilingInventoryHours(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "foodspoilingspoilall",
			Parent = "debug",
			FullName = "debug.foodspoilingspoilall",
			ServerAdmin = true,
			Description = "Spoils all food on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.FoodSpoilingSpoilAll();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forcechickensspawnegg",
			Parent = "debug",
			FullName = "debug.forcechickensspawnegg",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.ForceChickensSpawnEgg(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "heal",
			Parent = "debug",
			FullName = "debug.heal",
			ServerAdmin = true,
			Description = "To disable revival if player is downed, pass in --no-recover as the first argument.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.heal(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hurt",
			Parent = "debug",
			FullName = "debug.hurt",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.hurt(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "invis",
			Parent = "debug",
			FullName = "debug.invis",
			ServerAdmin = true,
			Description = "Make admin invisible",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.invis(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log",
			Parent = "debug",
			FullName = "debug.log",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.log.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.log = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_topologies",
			Parent = "debug",
			FullName = "debug.print_topologies",
			ServerAdmin = true,
			Description = "Prints out the topologies at your position",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.print_topologies(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printgroups",
			Parent = "debug",
			FullName = "debug.printgroups",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.printgroups(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printmissionspeakinfo",
			Parent = "debug",
			FullName = "debug.printmissionspeakinfo",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.printMissionSpeakInfo.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.printMissionSpeakInfo = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printqueues",
			Parent = "debug",
			FullName = "debug.printqueues",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.printqueues(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "puzzlereset",
			Parent = "debug",
			FullName = "debug.puzzlereset",
			ServerAdmin = true,
			Description = "Reset all puzzles. Optionally provide a number to only reset puzzles within a radius.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.puzzlereset(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "puzzleresetinfo",
			Parent = "debug",
			FullName = "debug.puzzleresetinfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.puzzleResetInfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "puzzleresettimemultiplier",
			Parent = "debug",
			FullName = "debug.puzzleresettimemultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Debugging.puzzleResetTimeMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.puzzleResetTimeMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "quittutorial",
			Parent = "debug",
			FullName = "debug.quittutorial",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.quitTutorial(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refillvitals",
			Parent = "debug",
			FullName = "debug.refillvitals",
			ServerAdmin = true,
			ClientAdmin = true,
			Description = "Refills the vital of a target player. eg. debug.refillsvital jim - leave blank to target yourself, can take multiple players at once. Will revive players if they are injured. To disable this, pass in --no-recover as the first argument.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.refillvitals(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refillvitalsall",
			Parent = "debug",
			FullName = "debug.refillvitalsall",
			ServerAdmin = true,
			ClientAdmin = true,
			Description = "Refills the vitals of all active players on the server. Will revive players if they are injured. To disable this, pass in --no-recover as the first argument.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.refillvitalsall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "removeoverlappingstaticspawnpoints",
			Parent = "debug",
			FullName = "debug.removeoverlappingstaticspawnpoints",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.removeOverlappingStaticSpawnPoints(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "renderinfo",
			Parent = "debug",
			FullName = "debug.renderinfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.renderinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "repair_inventory",
			Parent = "debug",
			FullName = "debug.repair_inventory",
			ServerAdmin = true,
			Description = "Repair all items in inventory",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.repair_inventory(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetsleepingbagtimers",
			Parent = "debug",
			FullName = "debug.resetsleepingbagtimers",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.ResetSleepingBagTimers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawnvinetreesinradius",
			Parent = "debug",
			FullName = "debug.respawnvinetreesinradius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.respawnVineTreesInRadius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setdamage",
			Parent = "debug",
			FullName = "debug.setdamage",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setdamage(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setfood",
			Parent = "debug",
			FullName = "debug.setfood",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setfood(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sethealth",
			Parent = "debug",
			FullName = "debug.sethealth",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.sethealth(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setmaxhealth",
			Parent = "debug",
			FullName = "debug.setmaxhealth",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setmaxhealth(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setradiation",
			Parent = "debug",
			FullName = "debug.setradiation",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setradiation(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setthrowable",
			Parent = "debug",
			FullName = "debug.setthrowable",
			ServerAdmin = true,
			Description = "0 = can't throw, 1 = can throw & melee, 2 = only throwable",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setthrowable(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setunloadablecarfillpercent",
			Parent = "debug",
			FullName = "debug.setunloadablecarfillpercent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setUnloadableCarFillPercent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setwater",
			Parent = "debug",
			FullName = "debug.setwater",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.setwater(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawn_all_deployables",
			Parent = "debug",
			FullName = "debug.spawn_all_deployables",
			ServerAdmin = true,
			Description = "Spawns one of every deployable in a grid",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.spawn_all_deployables(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnovenstresstest",
			Parent = "debug",
			FullName = "debug.spawnovenstresstest",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.spawnOvenStressTest(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnparachutetester",
			Parent = "debug",
			FullName = "debug.spawnparachutetester",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.spawnParachuteTester(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stall",
			Parent = "debug",
			FullName = "debug.stall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.stall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "starttutorial",
			Parent = "debug",
			FullName = "debug.starttutorial",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.startTutorial(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "test_custom_vitals",
			Parent = "debug",
			FullName = "debug.test_custom_vitals",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.test_custom_vitals(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "testtutorialcinematic",
			Parent = "debug",
			FullName = "debug.testtutorialcinematic",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Debugging.testTutorialCinematic(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tutorial_start_cooldown",
			Parent = "debug",
			FullName = "debug.tutorial_start_cooldown",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int tutorial_start_cooldown = ConVar.Debugging.tutorial_start_cooldown;
				if (tutorial_start_cooldown < -1 || tutorial_start_cooldown > 127)
				{
					return tutorial_start_cooldown.ToString();
				}
				return Memoized.IntToString.Get(tutorial_start_cooldown);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Debugging.tutorial_start_cooldown = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tutorialstatus",
			Parent = "debug",
			FullName = "debug.tutorialstatus",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.tutorialStatus(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "vineswinginghighlight",
			Parent = "debug",
			FullName = "debug.vineswinginghighlight",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.vineSwingingHighlight(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "vineswingingreport",
			Parent = "debug",
			FullName = "debug.vineswingingreport",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Debugging.vineSwingingReport(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_0_blockcount",
			Parent = "decay",
			FullName = "decay.bracket_0_blockcount",
			ServerAdmin = true,
			Description = "Number of blocks in the 1st upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_0_blockcount = ConVar.Decay.bracket_0_blockcount;
				if (bracket_0_blockcount < -1 || bracket_0_blockcount > 127)
				{
					return bracket_0_blockcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_0_blockcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_0_blockcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_0_costfraction",
			Parent = "decay",
			FullName = "decay.bracket_0_costfraction",
			ServerAdmin = true,
			Description = "Blocks in the 1st upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_0_costfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_0_costfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_0_doorcount",
			Parent = "decay",
			FullName = "decay.bracket_0_doorcount",
			ServerAdmin = true,
			Description = "Number of doors in the 1st upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_0_doorcount = ConVar.Decay.bracket_0_doorcount;
				if (bracket_0_doorcount < -1 || bracket_0_doorcount > 127)
				{
					return bracket_0_doorcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_0_doorcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_0_doorcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_0_doorfraction",
			Parent = "decay",
			FullName = "decay.bracket_0_doorfraction",
			ServerAdmin = true,
			Description = "Doors in the 1st upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_0_doorfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_0_doorfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_1_blockcount",
			Parent = "decay",
			FullName = "decay.bracket_1_blockcount",
			ServerAdmin = true,
			Description = "Number of blocks in the 2nd upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_1_blockcount = ConVar.Decay.bracket_1_blockcount;
				if (bracket_1_blockcount < -1 || bracket_1_blockcount > 127)
				{
					return bracket_1_blockcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_1_blockcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_1_blockcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_1_costfraction",
			Parent = "decay",
			FullName = "decay.bracket_1_costfraction",
			ServerAdmin = true,
			Description = "Blocks in the 2nd upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_1_costfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_1_costfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_1_doorcount",
			Parent = "decay",
			FullName = "decay.bracket_1_doorcount",
			ServerAdmin = true,
			Description = "Number of doors in the 2nd upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_1_doorcount = ConVar.Decay.bracket_1_doorcount;
				if (bracket_1_doorcount < -1 || bracket_1_doorcount > 127)
				{
					return bracket_1_doorcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_1_doorcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_1_doorcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_1_doorfraction",
			Parent = "decay",
			FullName = "decay.bracket_1_doorfraction",
			ServerAdmin = true,
			Description = "Doors in the 2nd upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_1_doorfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_1_doorfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_2_blockcount",
			Parent = "decay",
			FullName = "decay.bracket_2_blockcount",
			ServerAdmin = true,
			Description = "The number of blocks in the 3rd upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_2_blockcount = ConVar.Decay.bracket_2_blockcount;
				if (bracket_2_blockcount < -1 || bracket_2_blockcount > 127)
				{
					return bracket_2_blockcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_2_blockcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_2_blockcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_2_costfraction",
			Parent = "decay",
			FullName = "decay.bracket_2_costfraction",
			ServerAdmin = true,
			Description = "Blocks in the 3rd upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_2_costfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_2_costfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_2_doorcount",
			Parent = "decay",
			FullName = "decay.bracket_2_doorcount",
			ServerAdmin = true,
			Description = "The number of doors in the 3rd upkeep bracket",
			Variable = true,
			GetOveride = delegate()
			{
				int bracket_2_doorcount = ConVar.Decay.bracket_2_doorcount;
				if (bracket_2_doorcount < -1 || bracket_2_doorcount > 127)
				{
					return bracket_2_doorcount.ToString();
				}
				return Memoized.IntToString.Get(bracket_2_doorcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_2_doorcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_2_doorfraction",
			Parent = "decay",
			FullName = "decay.bracket_2_doorfraction",
			ServerAdmin = true,
			Description = "Doors in the 3rd upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_2_doorfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_2_doorfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_3_costfraction",
			Parent = "decay",
			FullName = "decay.bracket_3_costfraction",
			ServerAdmin = true,
			Description = "Blocks in the 4th upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_3_costfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_3_costfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bracket_3_doorfraction",
			Parent = "decay",
			FullName = "decay.bracket_3_doorfraction",
			ServerAdmin = true,
			Description = "Doors in the 4th upkeep bracket will cost this value per day to maintain",
			Variable = true,
			GetOveride = (() => ConVar.Decay.bracket_3_doorfraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.bracket_3_doorfraction = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "build_twig_cost_multiplier",
			Parent = "decay",
			FullName = "decay.build_twig_cost_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to wood",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.build_twig_cost_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.build_twig_cost_multiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "debug",
			Parent = "decay",
			FullName = "decay.debug",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.debug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.debug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_metal",
			Parent = "decay",
			FullName = "decay.delay_metal",
			ServerAdmin = true,
			Description = "How long should this building grade decay be delayed when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_metal.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_metal = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_override",
			Parent = "decay",
			FullName = "decay.delay_override",
			ServerAdmin = true,
			Description = "When set to a value above 0 everything will decay with this delay",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_override.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_override = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_stone",
			Parent = "decay",
			FullName = "decay.delay_stone",
			ServerAdmin = true,
			Description = "How long should this building grade decay be delayed when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_stone.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_stone = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_toptier",
			Parent = "decay",
			FullName = "decay.delay_toptier",
			ServerAdmin = true,
			Description = "How long should this building grade decay be delayed when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_toptier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_toptier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_twig",
			Parent = "decay",
			FullName = "decay.delay_twig",
			ServerAdmin = true,
			Description = "How long should this building grade decay be delayed when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_twig.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_twig = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delay_wood",
			Parent = "decay",
			FullName = "decay.delay_wood",
			ServerAdmin = true,
			Description = "How long should this building grade decay be delayed when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.delay_wood.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.delay_wood = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_metal",
			Parent = "decay",
			FullName = "decay.duration_metal",
			ServerAdmin = true,
			Description = "How long should this building grade take to decay when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_metal.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_metal = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_override",
			Parent = "decay",
			FullName = "decay.duration_override",
			ServerAdmin = true,
			Description = "When set to a value above 0 everything will decay with this duration",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_override.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_override = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_stone",
			Parent = "decay",
			FullName = "decay.duration_stone",
			ServerAdmin = true,
			Description = "How long should this building grade take to decay when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_stone.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_stone = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_toptier",
			Parent = "decay",
			FullName = "decay.duration_toptier",
			ServerAdmin = true,
			Description = "How long should this building grade take to decay when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_toptier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_toptier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_twig",
			Parent = "decay",
			FullName = "decay.duration_twig",
			ServerAdmin = true,
			Description = "How long should this building grade take to decay when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_twig.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_twig = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "duration_wood",
			Parent = "decay",
			FullName = "decay.duration_wood",
			ServerAdmin = true,
			Description = "How long should this building grade take to decay when not protected by upkeep, in hours",
			Variable = true,
			GetOveride = (() => ConVar.Decay.duration_wood.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.duration_wood = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outside_test_range",
			Parent = "decay",
			FullName = "decay.outside_test_range",
			ServerAdmin = true,
			Description = "Maximum distance to test to see if a structure is outside, higher values are slower but accurate for huge buildings",
			Variable = true,
			GetOveride = (() => ConVar.Decay.outside_test_range.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.outside_test_range = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scale",
			Parent = "decay",
			FullName = "decay.scale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick",
			Parent = "decay",
			FullName = "decay.tick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.tick.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.tick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_hqm_cost_multiplier",
			Parent = "decay",
			FullName = "decay.upgrade_hqm_cost_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to hqm",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_hqm_cost_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_hqm_cost_multiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_hqm_enabled",
			Parent = "decay",
			FullName = "decay.upgrade_hqm_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to hqm",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_hqm_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_hqm_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_metal_cost_multiplier",
			Parent = "decay",
			FullName = "decay.upgrade_metal_cost_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to metal",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_metal_cost_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_metal_cost_multiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_metal_enabled",
			Parent = "decay",
			FullName = "decay.upgrade_metal_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to metal",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_metal_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_metal_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_stone_cost_multiplier",
			Parent = "decay",
			FullName = "decay.upgrade_stone_cost_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to stone",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_stone_cost_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_stone_cost_multiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_stone_enabled",
			Parent = "decay",
			FullName = "decay.upgrade_stone_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to stone",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_stone_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_stone_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_wood_cost_multiplier",
			Parent = "decay",
			FullName = "decay.upgrade_wood_cost_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to wood",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_wood_cost_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_wood_cost_multiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "upgrade_wood_enabled",
			Parent = "decay",
			FullName = "decay.upgrade_wood_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players upgrade building blocks to wood",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Decay.upgrade_wood_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upgrade_wood_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "upkeep",
			Parent = "decay",
			FullName = "decay.upkeep",
			ServerAdmin = true,
			Description = "Is upkeep enabled",
			Variable = true,
			GetOveride = (() => ConVar.Decay.upkeep.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upkeep = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upkeep_grief_protection",
			Parent = "decay",
			FullName = "decay.upkeep_grief_protection",
			ServerAdmin = true,
			Description = "How many minutes can the upkeep cost last after the cupboard was destroyed? default : 1440 (24 hours)",
			Variable = true,
			GetOveride = (() => ConVar.Decay.upkeep_grief_protection.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upkeep_grief_protection = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upkeep_heal_scale",
			Parent = "decay",
			FullName = "decay.upkeep_heal_scale",
			ServerAdmin = true,
			Description = "Scale at which objects heal when upkeep conditions are met, default of 1 is same rate at which they decay",
			Variable = true,
			GetOveride = (() => ConVar.Decay.upkeep_heal_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upkeep_heal_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upkeep_inside_decay_scale",
			Parent = "decay",
			FullName = "decay.upkeep_inside_decay_scale",
			ServerAdmin = true,
			Description = "Scale at which objects decay when they are inside, default of 0.1",
			Variable = true,
			GetOveride = (() => ConVar.Decay.upkeep_inside_decay_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upkeep_inside_decay_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upkeep_period_minutes",
			Parent = "decay",
			FullName = "decay.upkeep_period_minutes",
			ServerAdmin = true,
			Description = "How many minutes does the upkeep cost last? default : 1440 (24 hours)",
			Variable = true,
			GetOveride = (() => ConVar.Decay.upkeep_period_minutes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.upkeep_period_minutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_door_upkeep_brackets",
			Parent = "decay",
			FullName = "decay.use_door_upkeep_brackets",
			ServerAdmin = true,
			Description = "Should doors have their own upkeep brackets separate from building blocks",
			Variable = true,
			GetOveride = (() => ConVar.Decay.use_door_upkeep_brackets.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Decay.use_door_upkeep_brackets = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "block_building",
			Parent = "deepsea",
			FullName = "deepsea.block_building",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.block_building.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.block_building = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "boat_drift_deep_sea",
			Parent = "deepsea",
			FullName = "deepsea.boat_drift_deep_sea",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.boat_drift_deep_sea.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.boat_drift_deep_sea = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "close",
			Parent = "deepsea",
			FullName = "deepsea.close",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.close(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "createdeepsea",
			Parent = "deepsea",
			FullName = "deepsea.createdeepsea",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.createdeepsea(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug_portal_spawnattempts",
			Parent = "deepsea",
			FullName = "deepsea.debug_portal_spawnattempts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.debug_portal_spawnattempts.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.debug_portal_spawnattempts = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "deepsea",
			FullName = "deepsea.enabled",
			ServerAdmin = true,
			Description = "Toggles the deep sea. Needs a server restart to take effect. Any saved deep sea entities will be destroyed at the next startup",
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enterdeepsea",
			Parent = "deepsea",
			FullName = "deepsea.enterdeepsea",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.enterdeepsea(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "floatingcity_count",
			Parent = "deepsea",
			FullName = "deepsea.floatingcity_count",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int floatingcity_count = ConVar.DeepSea.floatingcity_count;
				if (floatingcity_count < -1 || floatingcity_count > 127)
				{
					return floatingcity_count.ToString();
				}
				return Memoized.IntToString.Get(floatingcity_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.floatingcity_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "floatingcity_edgemargin",
			Parent = "deepsea",
			FullName = "deepsea.floatingcity_edgemargin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.floatingcity_edgeMargin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.floatingcity_edgeMargin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "floatingcity_mindist",
			Parent = "deepsea",
			FullName = "deepsea.floatingcity_mindist",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.floatingcity_minDist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.floatingcity_minDist = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "floatingcity_radius",
			Parent = "deepsea",
			FullName = "deepsea.floatingcity_radius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.floatingcity_radius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.floatingcity_radius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forceentranceportaldirection",
			Parent = "deepsea",
			FullName = "deepsea.forceentranceportaldirection",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "0 Map-based, 1 North, 2 East, 3 South, 4 West ",
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int forceEntrancePortalDirection = ConVar.DeepSea.forceEntrancePortalDirection;
				if (forceEntrancePortalDirection < -1 || forceEntrancePortalDirection > 127)
				{
					return forceEntrancePortalDirection.ToString();
				}
				return Memoized.IntToString.Get(forceEntrancePortalDirection);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.forceEntrancePortalDirection = str.ToInt(0);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "ghostship_count",
			Parent = "deepsea",
			FullName = "deepsea.ghostship_count",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int ghostship_count = ConVar.DeepSea.ghostship_count;
				if (ghostship_count < -1 || ghostship_count > 127)
				{
					return ghostship_count.ToString();
				}
				return Memoized.IntToString.Get(ghostship_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.ghostship_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ghostship_edgemargin",
			Parent = "deepsea",
			FullName = "deepsea.ghostship_edgemargin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.ghostship_edgeMargin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.ghostship_edgeMargin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ghostship_mindist",
			Parent = "deepsea",
			FullName = "deepsea.ghostship_mindist",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.ghostship_minDist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.ghostship_minDist = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ghostship_radius",
			Parent = "deepsea",
			FullName = "deepsea.ghostship_radius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.ghostship_radius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.ghostship_radius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hackablecrate_count",
			Parent = "deepsea",
			FullName = "deepsea.hackablecrate_count",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int hackablecrate_count = ConVar.DeepSea.hackablecrate_count;
				if (hackablecrate_count < -1 || hackablecrate_count > 127)
				{
					return hackablecrate_count.ToString();
				}
				return Memoized.IntToString.Get(hackablecrate_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.hackablecrate_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "island_count",
			Parent = "deepsea",
			FullName = "deepsea.island_count",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int island_count = ConVar.DeepSea.island_count;
				if (island_count < -1 || island_count > 127)
				{
					return island_count.ToString();
				}
				return Memoized.IntToString.Get(island_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.island_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "island_edgemargin",
			Parent = "deepsea",
			FullName = "deepsea.island_edgemargin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.island_edgeMargin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.island_edgeMargin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "island_mindist",
			Parent = "deepsea",
			FullName = "deepsea.island_mindist",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.island_minDist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.island_minDist = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "island_portal_terrain_distance",
			Parent = "deepsea",
			FullName = "deepsea.island_portal_terrain_distance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.island_portal_terrain_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.island_portal_terrain_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "island_radius",
			Parent = "deepsea",
			FullName = "deepsea.island_radius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.island_radius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.island_radius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "leavedeepsea",
			Parent = "deepsea",
			FullName = "deepsea.leavedeepsea",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.leavedeepsea(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logs",
			Parent = "deepsea",
			FullName = "deepsea.logs",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.logs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.logs = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "open",
			Parent = "deepsea",
			FullName = "deepsea.open",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.open(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "portals_use_whitelist",
			Parent = "deepsea",
			FullName = "deepsea.portals_use_whitelist",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.portals_use_whitelist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.portals_use_whitelist = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printentitycount",
			Parent = "deepsea",
			FullName = "deepsea.printentitycount",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.printentitycount(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printloot",
			Parent = "deepsea",
			FullName = "deepsea.printloot",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.printloot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printstate",
			Parent = "deepsea",
			FullName = "deepsea.printstate",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.printState(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printtimetowipe",
			Parent = "deepsea",
			FullName = "deepsea.printtimetowipe",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.printtimetowipe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rhib_count",
			Parent = "deepsea",
			FullName = "deepsea.rhib_count",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int rhib_count = ConVar.DeepSea.rhib_count;
				if (rhib_count < -1 || rhib_count > 127)
				{
					return rhib_count.ToString();
				}
				return Memoized.IntToString.Get(rhib_count);
			},
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.rhib_count = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rhib_edgemargin",
			Parent = "deepsea",
			FullName = "deepsea.rhib_edgemargin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.rhib_edgeMargin.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.rhib_edgeMargin = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rhib_mindist",
			Parent = "deepsea",
			FullName = "deepsea.rhib_mindist",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.rhib_minDist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.rhib_minDist = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rhib_radius",
			Parent = "deepsea",
			FullName = "deepsea.rhib_radius",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.rhib_radius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.rhib_radius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "settimetonextopening",
			Parent = "deepsea",
			FullName = "deepsea.settimetonextopening",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.settimetonextopening(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "settimetowipe",
			Parent = "deepsea",
			FullName = "deepsea.settimetowipe",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.settimetowipe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnfloatingcityhere",
			Parent = "deepsea",
			FullName = "deepsea.spawnfloatingcityhere",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.spawnfloatingcityhere(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnghostshiphere",
			Parent = "deepsea",
			FullName = "deepsea.spawnghostshiphere",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.spawnghostshiphere(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnislandhere",
			Parent = "deepsea",
			FullName = "deepsea.spawnislandhere",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.spawnislandhere(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnrhibgrouphere",
			Parent = "deepsea",
			FullName = "deepsea.spawnrhibgrouphere",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.spawnrhibgrouphere(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "testportalspawnlocation",
			Parent = "deepsea",
			FullName = "deepsea.testportalspawnlocation",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.DeepSea.testportalspawnlocation(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipecooldown",
			Parent = "deepsea",
			FullName = "deepsea.wipecooldown",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Seconds before a deep sea re-opens after closing",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.wipeCooldown.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.wipeCooldown = str.ToFloat(0f);
			},
			Default = "5400"
		},
		new ConsoleSystem.Command
		{
			Name = "wipeduration",
			Parent = "deepsea",
			FullName = "deepsea.wipeduration",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Duration in seconds of the deep sea wipe",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.wipeDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.wipeDuration = str.ToFloat(0f);
			},
			Default = "10800"
		},
		new ConsoleSystem.Command
		{
			Name = "wipeendphaseduration",
			Parent = "deepsea",
			FullName = "deepsea.wipeendphaseduration",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Duration in seconds of the final wipe phase, bad weather kicking in etc",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.wipeEndPhaseDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.wipeEndPhaseDuration = str.ToFloat(0f);
			},
			Default = "1800"
		},
		new ConsoleSystem.Command
		{
			Name = "wiperadiationphaseduration",
			Parent = "deepsea",
			FullName = "deepsea.wiperadiationphaseduration",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Seconds before radiation starts to ramp in before the deep sea wipe",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.DeepSea.wipeRadiationPhaseDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.DeepSea.wipeRadiationPhaseDuration = str.ToFloat(0f);
			},
			Default = "300"
		},
		new ConsoleSystem.Command
		{
			Name = "delete_after_upload",
			Parent = "demo",
			FullName = "demo.delete_after_upload",
			ServerAdmin = true,
			Saved = true,
			Description = "Should the full server demos be deleted after they are uploaded",
			Variable = true,
			GetOveride = (() => ConVar.Demo.DeleteDemoAfterUpload.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.DeleteDemoAfterUpload = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_demo_cleanup_interval",
			Parent = "demo",
			FullName = "demo.server_demo_cleanup_interval",
			ServerAdmin = true,
			Saved = true,
			Description = "How many minutes between cleaning up demos from the disk",
			Variable = true,
			GetOveride = delegate()
			{
				int demoDiskCleanupIntervalMinutes = ConVar.Demo.DemoDiskCleanupIntervalMinutes;
				if (demoDiskCleanupIntervalMinutes < -1 || demoDiskCleanupIntervalMinutes > 127)
				{
					return demoDiskCleanupIntervalMinutes.ToString();
				}
				return Memoized.IntToString.Get(demoDiskCleanupIntervalMinutes);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Demo.DemoDiskCleanupIntervalMinutes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_upload_concurrency",
			Parent = "demo",
			FullName = "demo.max_upload_concurrency",
			ServerAdmin = true,
			Description = "Max parallel requests when uploading demos",
			Variable = true,
			GetOveride = delegate()
			{
				int demoUploadConcurrency = ConVar.Demo.DemoUploadConcurrency;
				if (demoUploadConcurrency < -1 || demoUploadConcurrency > 127)
				{
					return demoUploadConcurrency.ToString();
				}
				return Memoized.IntToString.Get(demoUploadConcurrency);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Demo.DemoUploadConcurrency = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_demo_disk_space_gb",
			Parent = "demo",
			FullName = "demo.server_demo_disk_space_gb",
			ServerAdmin = true,
			Saved = true,
			Description = "How much disk space full server demos can take before we start to delete them",
			Variable = true,
			GetOveride = delegate()
			{
				int maxDemoDiskSpaceGB = ConVar.Demo.MaxDemoDiskSpaceGB;
				if (maxDemoDiskSpaceGB < -1 || maxDemoDiskSpaceGB > 127)
				{
					return maxDemoDiskSpaceGB.ToString();
				}
				return Memoized.IntToString.Get(maxDemoDiskSpaceGB);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Demo.MaxDemoDiskSpaceGB = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "record",
			Parent = "demo",
			FullName = "demo.record",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Demo.record(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "recordlist",
			Parent = "demo",
			FullName = "demo.recordlist",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.recordlist ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.recordlist = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "recordlistmode",
			Parent = "demo",
			FullName = "demo.recordlistmode",
			ServerAdmin = true,
			Saved = true,
			Description = "Controls the behavior of recordlist, 0=whitelist, 1=blacklist",
			Variable = true,
			GetOveride = delegate()
			{
				int recordlistmode = ConVar.Demo.recordlistmode;
				if (recordlistmode < -1 || recordlistmode > 127)
				{
					return recordlistmode.ToString();
				}
				return Memoized.IntToString.Get(recordlistmode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Demo.recordlistmode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_demo_directory",
			Parent = "demo",
			FullName = "demo.server_demo_directory",
			ServerAdmin = true,
			Description = "Directory to save full server demos",
			Variable = true,
			GetOveride = (() => ConVar.Demo.ServerDemoDirectory ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.ServerDemoDirectory = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_flush_seconds",
			Parent = "demo",
			FullName = "demo.server_flush_seconds",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = delegate()
			{
				int serverDemoFlushInterval = ConVar.Demo.ServerDemoFlushInterval;
				if (serverDemoFlushInterval < -1 || serverDemoFlushInterval > 127)
				{
					return serverDemoFlushInterval.ToString();
				}
				return Memoized.IntToString.Get(serverDemoFlushInterval);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Demo.ServerDemoFlushInterval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "full_server_demo",
			Parent = "demo",
			FullName = "demo.full_server_demo",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.ServerDemosEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.ServerDemosEnabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "splitmegabytes",
			Parent = "demo",
			FullName = "demo.splitmegabytes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.splitmegabytes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.splitmegabytes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "splitseconds",
			Parent = "demo",
			FullName = "demo.splitseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.splitseconds.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.splitseconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stop",
			Parent = "demo",
			FullName = "demo.stop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Demo.stop(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upload_bandwidth_limit_ratio",
			Parent = "demo",
			FullName = "demo.upload_bandwidth_limit_ratio",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.UploadBandwidthLimitRatio.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.UploadBandwidthLimitRatio = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upload_demos",
			Parent = "demo",
			FullName = "demo.upload_demos",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.UploadDemos.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.UploadDemos = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "upload_url",
			Parent = "demo",
			FullName = "demo.upload_url",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Demo.UploadUrl ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.UploadUrl = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "zip_demos",
			Parent = "demo",
			FullName = "demo.zip_demos",
			ServerAdmin = true,
			Saved = true,
			Description = "Should we be zipping the demos before we upload them",
			Variable = true,
			GetOveride = (() => ConVar.Demo.ZipServerDemos.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Demo.ZipServerDemos = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug_toggle",
			Parent = "entity",
			FullName = "entity.debug_toggle",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.debug_toggle(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deleteby",
			Parent = "entity",
			FullName = "entity.deleteby",
			ServerAdmin = true,
			Description = "Destroy all entities created by provided users (separate users by space)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				int num = ConVar.Entity.DeleteBy(arg);
				arg.ReplyWithObject(num);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deletebytextblock",
			Parent = "entity",
			FullName = "entity.deletebytextblock",
			ServerAdmin = true,
			Description = "Destroy all entities created by users in the provided text block (can use with copied results from ent auth)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.DeleteByTextBlock(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_entity",
			Parent = "entity",
			FullName = "entity.find_entity",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_entity(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_group",
			Parent = "entity",
			FullName = "entity.find_group",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_group(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_id",
			Parent = "entity",
			FullName = "entity.find_id",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_id(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_parent",
			Parent = "entity",
			FullName = "entity.find_parent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_parent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_radius",
			Parent = "entity",
			FullName = "entity.find_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_self",
			Parent = "entity",
			FullName = "entity.find_self",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_self(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "find_status",
			Parent = "entity",
			FullName = "entity.find_status",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.find_status(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nudge",
			Parent = "entity",
			FullName = "entity.nudge",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.nudge(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set_battery_charge",
			Parent = "entity",
			FullName = "entity.set_battery_charge",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.set_battery_charge(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnlootfrom",
			Parent = "entity",
			FullName = "entity.spawnlootfrom",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Entity.spawnlootfrom(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawn",
			Parent = "entity",
			FullName = "entity.spawn",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Entity.svspawn(arg.GetString(0, ""), arg.GetVector3(1, Vector3.zero), arg.GetVector3(2, Vector3.zero), arg.GetInt(3, 1));
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawngrid",
			Parent = "entity",
			FullName = "entity.spawngrid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Entity.svspawngrid(arg.GetString(0, ""), arg.GetInt(1, 5), arg.GetInt(2, 5), arg.GetInt(3, 5));
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnitem",
			Parent = "entity",
			FullName = "entity.spawnitem",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Entity.svspawnitem(arg.GetString(0, ""), arg.GetVector3(1, Vector3.zero));
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "addtime",
			Parent = "env",
			FullName = "env.addtime",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Env.addtime(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "day",
			Parent = "env",
			FullName = "env.day",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int day = ConVar.Env.day;
				if (day < -1 || day > 127)
				{
					return day.ToString();
				}
				return Memoized.IntToString.Get(day);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Env.day = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "month",
			Parent = "env",
			FullName = "env.month",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int month = ConVar.Env.month;
				if (month < -1 || month > 127)
				{
					return month.ToString();
				}
				return Memoized.IntToString.Get(month);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Env.month = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nightlight_brightness",
			Parent = "env",
			FullName = "env.nightlight_brightness",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.nightlight_brightness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.nightlight_brightness = str.ToFloat(0f);
			},
			Default = "0.022"
		},
		new ConsoleSystem.Command
		{
			Name = "nightlight_distance",
			Parent = "env",
			FullName = "env.nightlight_distance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.nightlight_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.nightlight_distance = str.ToFloat(0f);
			},
			Default = "7"
		},
		new ConsoleSystem.Command
		{
			Name = "nightlight_fadefraction",
			Parent = "env",
			FullName = "env.nightlight_fadefraction",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.nightlight_fadefraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.nightlight_fadefraction = str.ToFloat(0f);
			},
			Default = "0.65"
		},
		new ConsoleSystem.Command
		{
			Name = "oceanlevel",
			Parent = "env",
			FullName = "env.oceanlevel",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.oceanlevel.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.oceanlevel = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "progresstime",
			Parent = "env",
			FullName = "env.progresstime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.progresstime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.progresstime = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "redmoon",
			Parent = "env",
			FullName = "env.redmoon",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.redMoon.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.redMoon = str.ToBool();
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "time",
			Parent = "env",
			FullName = "env.time",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Env.time.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Env.time = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "year",
			Parent = "env",
			FullName = "env.year",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int year = ConVar.Env.year;
				if (year < -1 || year > 127)
				{
					return year.ToString();
				}
				return Memoized.IntToString.Get(year);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Env.year = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_server_events",
			Parent = "events",
			FullName = "events.print_server_events",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Events.print_server_events(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set_event_enabled",
			Parent = "events",
			FullName = "events.set_event_enabled",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Events.set_event_enabled(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set_event_max_delay",
			Parent = "events",
			FullName = "events.set_event_max_delay",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Events.set_event_max_delay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set_event_min_delay",
			Parent = "events",
			FullName = "events.set_event_min_delay",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Events.set_event_min_delay(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "limit",
			Parent = "fps",
			FullName = "fps.limit",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = delegate()
			{
				int limit = ConVar.FPS.limit;
				if (limit < -1 || limit > 127)
				{
					return limit.ToString();
				}
				return Memoized.IntToString.Get(limit);
			},
			SetOveride = delegate(string str)
			{
				ConVar.FPS.limit = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set",
			Parent = "gamemode",
			FullName = "gamemode.set",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.gamemode.set(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setteam",
			Parent = "gamemode",
			FullName = "gamemode.setteam",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.gamemode.setteam(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "alloc",
			Parent = "gc",
			FullName = "gc.alloc",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.GC.alloc(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "collect",
			Parent = "gc",
			FullName = "gc.collect",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.GC.collect();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "gc",
			FullName = "gc.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.GC.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.GC.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "incremental_enabled",
			Parent = "gc",
			FullName = "gc.incremental_enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.GC.incremental_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.GC.incremental_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "incremental_milliseconds",
			Parent = "gc",
			FullName = "gc.incremental_milliseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int incremental_milliseconds = ConVar.GC.incremental_milliseconds;
				if (incremental_milliseconds < -1 || incremental_milliseconds > 127)
				{
					return incremental_milliseconds.ToString();
				}
				return Memoized.IntToString.Get(incremental_milliseconds);
			},
			SetOveride = delegate(string str)
			{
				ConVar.GC.incremental_milliseconds = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unload",
			Parent = "gc",
			FullName = "gc.unload",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.GC.unload();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakclothing",
			Parent = "global",
			FullName = "global.breakclothing",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.breakclothing(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "breakitem",
			Parent = "global",
			FullName = "global.breakitem",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.breakitem(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematicgingerbreadcorpses",
			Parent = "global",
			FullName = "global.cinematicgingerbreadcorpses",
			ServerAdmin = true,
			ClientAdmin = true,
			Description = "When enabled a player wearing a gingerbread suit will gib like the gingerbread NPC's",
			Variable = true,
			GetOveride = (() => ConVar.Global.cinematicGingerbreadCorpses.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.cinematicGingerbreadCorpses = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "clearallsprays",
			Parent = "global",
			FullName = "global.clearallsprays",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.ClearAllSprays();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearallspraysbyplayer",
			Parent = "global",
			FullName = "global.clearallspraysbyplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.ClearAllSpraysByPlayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cleardroppeditems",
			Parent = "global",
			FullName = "global.cleardroppeditems",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.ClearDroppedItems();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearspraysatpositioninradius",
			Parent = "global",
			FullName = "global.clearspraysatpositioninradius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.ClearSpraysAtPositionInRadius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearspraysinradius",
			Parent = "global",
			FullName = "global.clearspraysinradius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.ClearSpraysInRadius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "colliders",
			Parent = "global",
			FullName = "global.colliders",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.colliders(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "developer",
			Parent = "global",
			FullName = "global.developer",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int developer = ConVar.Global.developer;
				if (developer < -1 || developer > 127)
				{
					return developer.ToString();
				}
				return Memoized.IntToString.Get(developer);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Global.developer = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disablebagdropping",
			Parent = "global",
			FullName = "global.disablebagdropping",
			ServerAdmin = true,
			Description = "Disables the backpacks that appear after a corpse times out",
			Variable = true,
			GetOveride = (() => ConVar.Global.disableBagDropping.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.disableBagDropping = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "error",
			Parent = "global",
			FullName = "global.error",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.error(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forceunloadbundles",
			Parent = "global",
			FullName = "global.forceunloadbundles",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Global.forceUnloadBundles.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.forceUnloadBundles = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "free",
			Parent = "global",
			FullName = "global.free",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.free(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "injure",
			Parent = "global",
			FullName = "global.injure",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.injure(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "job_system_threads",
			Parent = "global",
			FullName = "global.job_system_threads",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int job_system_threads = ConVar.Global.job_system_threads;
				if (job_system_threads < -1 || job_system_threads > 127)
				{
					return job_system_threads.ToString();
				}
				return Memoized.IntToString.Get(job_system_threads);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Global.job_system_threads = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "kill",
			Parent = "global",
			FullName = "global.kill",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.kill(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "legacymonumentnotifications",
			Parent = "global",
			FullName = "global.legacymonumentnotifications",
			ServerAdmin = true,
			Description = "Forces old monument event notification behaviour (UI popup, no sounds)",
			Variable = true,
			GetOveride = (() => ConVar.Global.legacymonumentnotifications.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.legacymonumentnotifications = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxspraysperplayer",
			Parent = "global",
			FullName = "global.maxspraysperplayer",
			ServerAdmin = true,
			Saved = true,
			Description = "If a player sprays more than this, the oldest spray will be destroyed. 0 will disable",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxSpraysPerPlayer = ConVar.Global.MaxSpraysPerPlayer;
				if (maxSpraysPerPlayer < -1 || maxSpraysPerPlayer > 127)
				{
					return maxSpraysPerPlayer.ToString();
				}
				return Memoized.IntToString.Get(maxSpraysPerPlayer);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Global.MaxSpraysPerPlayer = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxthreads",
			Parent = "global",
			FullName = "global.maxthreads",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxthreads = ConVar.Global.maxthreads;
				if (maxthreads < -1 || maxthreads > 127)
				{
					return maxthreads.ToString();
				}
				return Memoized.IntToString.Get(maxthreads);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Global.maxthreads = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "objects",
			Parent = "global",
			FullName = "global.objects",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.objects(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "perf",
			Parent = "global",
			FullName = "global.perf",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = delegate()
			{
				int perf = ConVar.Global.perf;
				if (perf < -1 || perf > 127)
				{
					return perf.ToString();
				}
				return Memoized.IntToString.Get(perf);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Global.perf = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printallscenesinbuild",
			Parent = "global",
			FullName = "global.printallscenesinbuild",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Global.printAllScenesInBuild(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "queue",
			Parent = "global",
			FullName = "global.queue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.queue(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "quit",
			Parent = "global",
			FullName = "global.quit",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.quit(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "recover",
			Parent = "global",
			FullName = "global.recover",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.recover(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "report",
			Parent = "global",
			FullName = "global.report",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.report(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn",
			Parent = "global",
			FullName = "global.respawn",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.respawn(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn_sleepingbag",
			Parent = "global",
			FullName = "global.respawn_sleepingbag",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.respawn_sleepingbag(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn_sleepingbag_remove",
			Parent = "global",
			FullName = "global.respawn_sleepingbag_remove",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.respawn_sleepingbag_remove(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "restart",
			Parent = "global",
			FullName = "global.restart",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.restart(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setinfo",
			Parent = "global",
			FullName = "global.setinfo",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.setinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleep",
			Parent = "global",
			FullName = "global.sleep",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.sleep(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleeptarget",
			Parent = "global",
			FullName = "global.sleeptarget",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.sleeptarget(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spectate",
			Parent = "global",
			FullName = "global.spectate",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.spectate(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spectateid",
			Parent = "global",
			FullName = "global.spectateid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.spectateid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sprayduration",
			Parent = "global",
			FullName = "global.sprayduration",
			ServerAdmin = true,
			Saved = true,
			Description = "Base time (in seconds) that sprays last",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Global.SprayDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.SprayDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sprayoutofauthmultiplier",
			Parent = "global",
			FullName = "global.sprayoutofauthmultiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "Multiplier applied to SprayDuration if a spray isn't in the sprayers auth (cannot go above 1f)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Global.SprayOutOfAuthMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.SprayOutOfAuthMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "status_sv",
			Parent = "global",
			FullName = "global.status_sv",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.status_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "subscriptions",
			Parent = "global",
			FullName = "global.subscriptions",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.subscriptions(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sysinfo",
			Parent = "global",
			FullName = "global.sysinfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.sysinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sysuid",
			Parent = "global",
			FullName = "global.sysuid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.sysuid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport",
			Parent = "global",
			FullName = "global.teleport",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2autheditem",
			Parent = "global",
			FullName = "global.teleport2autheditem",
			ServerAdmin = true,
			Description = "<steamID/name> <optional: filter> - Teleport to a random entity the player is authed on",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2autheditem(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2death",
			Parent = "global",
			FullName = "global.teleport2death",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2death(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2grid",
			Parent = "global",
			FullName = "global.teleport2grid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2grid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2marker",
			Parent = "global",
			FullName = "global.teleport2marker",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2marker(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2me",
			Parent = "global",
			FullName = "global.teleport2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2mission",
			Parent = "global",
			FullName = "global.teleport2mission",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2mission(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2nearest",
			Parent = "global",
			FullName = "global.teleport2nearest",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2nearest(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleport2owneditem",
			Parent = "global",
			FullName = "global.teleport2owneditem",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleport2owneditem(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportany",
			Parent = "global",
			FullName = "global.teleportany",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportany(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleporteveryone2me",
			Parent = "global",
			FullName = "global.teleporteveryone2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleporteveryone2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportlos",
			Parent = "global",
			FullName = "global.teleportlos",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportlos(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportnonsleepers2me",
			Parent = "global",
			FullName = "global.teleportnonsleepers2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportnonsleepers2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportpos",
			Parent = "global",
			FullName = "global.teleportpos",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportpos(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportsleepers2me",
			Parent = "global",
			FullName = "global.teleportsleepers2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportsleepers2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleporttargetteam2me",
			Parent = "global",
			FullName = "global.teleporttargetteam2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleporttargetteam2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "teleportteam2me",
			Parent = "global",
			FullName = "global.teleportteam2me",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.teleportteam2me(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "textures",
			Parent = "global",
			FullName = "global.textures",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.textures(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglespectateteaminfo",
			Parent = "global",
			FullName = "global.togglespectateteaminfo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.toggleSpectateTeamInfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatemanifest",
			Parent = "global",
			FullName = "global.updatemanifest",
			ServerAdmin = true,
			Client = true,
			Description = "Immediately update the manifest",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.UpdateManifest(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatenetworkpositionwithdebugcamerawhilespectating",
			Parent = "global",
			FullName = "global.updatenetworkpositionwithdebugcamerawhilespectating",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Global.updateNetworkPositionWithDebugCameraWhileSpectating.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Global.updateNetworkPositionWithDebugCameraWhileSpectating = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "version",
			Parent = "global",
			FullName = "global.version",
			ServerAdmin = true,
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Global.version(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "halloween",
			FullName = "halloween.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Halloween.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "murdererpopulation",
			Parent = "halloween",
			FullName = "halloween.murdererpopulation",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.murdererpopulation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.murdererpopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrow_beancan_vs_player_dmg_modifier",
			Parent = "halloween",
			FullName = "halloween.scarecrow_beancan_vs_player_dmg_modifier",
			ServerAdmin = true,
			Description = "Modified damage from beancan explosion vs players (Default: 0.1).",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrow_beancan_vs_player_dmg_modifier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrow_beancan_vs_player_dmg_modifier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrow_body_dmg_modifier",
			Parent = "halloween",
			FullName = "halloween.scarecrow_body_dmg_modifier",
			ServerAdmin = true,
			Description = "Modifier to how much damage scarecrows take to the body. (Default: 0.25)",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrow_body_dmg_modifier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrow_body_dmg_modifier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrow_chase_stopping_distance",
			Parent = "halloween",
			FullName = "halloween.scarecrow_chase_stopping_distance",
			ServerAdmin = true,
			Description = "Stopping distance for destinations set while chasing a target (Default: 0.5)",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrow_chase_stopping_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrow_chase_stopping_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrow_throw_beancan_global_delay",
			Parent = "halloween",
			FullName = "halloween.scarecrow_throw_beancan_global_delay",
			ServerAdmin = true,
			Description = "The delay globally on a server between each time a scarecrow throws a beancan (Default: 8 seconds).",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrow_throw_beancan_global_delay.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrow_throw_beancan_global_delay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrowpopulation",
			Parent = "halloween",
			FullName = "halloween.scarecrowpopulation",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrowpopulation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrowpopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scarecrows_throw_beancans",
			Parent = "halloween",
			FullName = "halloween.scarecrows_throw_beancans",
			ServerAdmin = true,
			Description = "Scarecrows can throw beancans (Default: true).",
			Variable = true,
			GetOveride = (() => ConVar.Halloween.scarecrows_throw_beancans.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Halloween.scarecrows_throw_beancans = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "load",
			Parent = "harmony",
			FullName = "harmony.load",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Harmony.Load(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unload",
			Parent = "harmony",
			FullName = "harmony.unload",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Harmony.Unload(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cd",
			Parent = "hierarchy",
			FullName = "hierarchy.cd",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Hierarchy.cd(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "del",
			Parent = "hierarchy",
			FullName = "hierarchy.del",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Hierarchy.del(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ls",
			Parent = "hierarchy",
			FullName = "hierarchy.ls",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Hierarchy.ls(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "addownership",
			Parent = "inventory",
			FullName = "inventory.addownership",
			ServerAdmin = true,
			Description = "Add ownership to item",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.addownership(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearinventory",
			Parent = "inventory",
			FullName = "inventory.clearinventory",
			ServerAdmin = true,
			Description = "Clears the inventory of a target player. eg. inventory.clearInventory jim. Can take container names as arguments: --belt --wear --backpack",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.clearInventory(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "convertownership",
			Parent = "inventory",
			FullName = "inventory.convertownership",
			ServerAdmin = true,
			Description = "Reduce ownership to item to allow new ownership to be added",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.convertownership(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "copyto",
			Parent = "inventory",
			FullName = "inventory.copyto",
			ServerAdmin = true,
			Description = "Copies the players inventory to the player in front of them",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.copyTo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "defs",
			Parent = "inventory",
			FullName = "inventory.defs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.defs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployloadout",
			Parent = "inventory",
			FullName = "inventory.deployloadout",
			ServerAdmin = true,
			Description = "Deploys the given loadout to a target player. eg. inventory.deployLoadout testloadout jim",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.deployLoadout(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deployloadoutinrange",
			Parent = "inventory",
			FullName = "inventory.deployloadoutinrange",
			ServerAdmin = true,
			Description = "Deploys a loadout to players in a radius eg. inventory.deployLoadoutInRange testloadout 30",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.deployLoadoutInRange(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disableattirelimitations",
			Parent = "inventory",
			FullName = "inventory.disableattirelimitations",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Disables all attire limitations, so NPC clothing and invalid overlaps can be equipped",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Inventory.disableAttireLimitations.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Inventory.disableAttireLimitations = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "endloot",
			Parent = "inventory",
			FullName = "inventory.endloot",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.endloot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "equipslot",
			Parent = "inventory",
			FullName = "inventory.equipslot",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.equipslot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "equipslottarget",
			Parent = "inventory",
			FullName = "inventory.equipslottarget",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.equipslottarget(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "give",
			Parent = "inventory",
			FullName = "inventory.give",
			ServerAdmin = true,
			Description = "{item} {amount} {condition} {skin} {container} {slot}",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.give(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "giveall",
			Parent = "inventory",
			FullName = "inventory.giveall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.giveall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "givearm",
			Parent = "inventory",
			FullName = "inventory.givearm",
			ServerAdmin = true,
			Description = "{itemid} {amount}",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.givearm(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "givebp",
			Parent = "inventory",
			FullName = "inventory.givebp",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.giveBp(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "giveid",
			Parent = "inventory",
			FullName = "inventory.giveid",
			ServerAdmin = true,
			Description = "{itemid} {amount}",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.giveid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "giveto",
			Parent = "inventory",
			FullName = "inventory.giveto",
			ServerAdmin = true,
			Description = "{item} {player} {amount} {skin}",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.giveto(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lighttoggle",
			Parent = "inventory",
			FullName = "inventory.lighttoggle",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.lighttoggle_sv(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listloadouts",
			Parent = "inventory",
			FullName = "inventory.listloadouts",
			ServerAdmin = true,
			Description = "Prints all saved inventory loadouts",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.listloadouts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pipetteid",
			Parent = "inventory",
			FullName = "inventory.pipetteid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.pipetteid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reduceownership",
			Parent = "inventory",
			FullName = "inventory.reduceownership",
			ServerAdmin = true,
			Description = "Reduce ownership to item to allow new ownership to be added",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.reduceownership(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reloaddefs",
			Parent = "inventory",
			FullName = "inventory.reloaddefs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.reloaddefs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetbp",
			Parent = "inventory",
			FullName = "inventory.resetbp",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.resetbp(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "saveloadout",
			Parent = "inventory",
			FullName = "inventory.saveloadout",
			ServerAdmin = true,
			Description = "Saves the current equipped loadout of the calling player. eg. inventory.saveLoadout loaduoutname",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.saveloadout(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "set_item_image",
			Parent = "inventory",
			FullName = "inventory.set_item_image",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.set_item_image(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setwornarmorslots",
			Parent = "inventory",
			FullName = "inventory.setwornarmorslots",
			ServerAdmin = true,
			Description = "Set worn items to have maximum armor slots supported",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.setwornarmorslots(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stackable_item_ownership",
			Parent = "inventory",
			FullName = "inventory.stackable_item_ownership",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Inventory.stackable_item_ownership.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Inventory.stackable_item_ownership = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unlockall",
			Parent = "inventory",
			FullName = "inventory.unlockall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Inventory.unlockall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printmanifest",
			Parent = "manifest",
			FullName = "manifest.printmanifest",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				object rval = ConVar.Manifest.PrintManifest();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printmanifestraw",
			Parent = "manifest",
			FullName = "manifest.printmanifestraw",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				object rval = ConVar.Manifest.PrintManifestRaw();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "full",
			Parent = "memsnap",
			FullName = "memsnap.full",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.MemSnap.full(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "managed",
			Parent = "memsnap",
			FullName = "memsnap.managed",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.MemSnap.managed(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "native",
			Parent = "memsnap",
			FullName = "memsnap.native",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.MemSnap.native(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "global_network_debug",
			Parent = "net",
			FullName = "net.global_network_debug",
			ServerAdmin = true,
			Description = "Toggle printing time taken to send all global entities to client when they connect",
			Variable = true,
			GetOveride = (() => ConVar.Net.global_network_debug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Net.global_network_debug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "global_networked_bases",
			Parent = "net",
			FullName = "net.global_networked_bases",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Net.globalNetworkedBases.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Net.globalNetworkedBases = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "limit_global_update_broadcast",
			Parent = "net",
			FullName = "net.limit_global_update_broadcast",
			ServerAdmin = true,
			Description = "(default) true = only broadcast to clients with global networking enabled, false = broadcast to every client regardless",
			Variable = true,
			GetOveride = (() => ConVar.Net.limit_global_update_broadcast.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Net.limit_global_update_broadcast = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "network_group_debug",
			Parent = "net",
			FullName = "net.network_group_debug",
			ServerAdmin = true,
			Description = "Toggle checking network group bounds whenever an entity changes its network group",
			Variable = true,
			GetOveride = (() => ConVar.Net.network_group_debug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Net.network_group_debug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "visdebug",
			Parent = "net",
			FullName = "net.visdebug",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Net.visdebug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Net.visdebug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "visibilityradiusfaroverride",
			Parent = "net",
			FullName = "net.visibilityradiusfaroverride",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int visibilityRadiusFarOverride = ConVar.Net.visibilityRadiusFarOverride;
				if (visibilityRadiusFarOverride < -1 || visibilityRadiusFarOverride > 127)
				{
					return visibilityRadiusFarOverride.ToString();
				}
				return Memoized.IntToString.Get(visibilityRadiusFarOverride);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Net.visibilityRadiusFarOverride = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "visibilityradiusnearoverride",
			Parent = "net",
			FullName = "net.visibilityradiusnearoverride",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int visibilityRadiusNearOverride = ConVar.Net.visibilityRadiusNearOverride;
				if (visibilityRadiusNearOverride < -1 || visibilityRadiusNearOverride > 127)
				{
					return visibilityRadiusNearOverride.ToString();
				}
				return Memoized.IntToString.Get(visibilityRadiusNearOverride);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Net.visibilityRadiusNearOverride = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "broadcast_ping",
			Parent = "nexus",
			FullName = "nexus.broadcast_ping",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.broadcast_ping(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clanclatbatchduration",
			Parent = "nexus",
			FullName = "nexus.clanclatbatchduration",
			ServerAdmin = true,
			Description = "Maximum duration in seconds to batch clan chat messages to send to other servers on the nexus",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.clanClatBatchDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.clanClatBatchDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "defaultzonecontactradius",
			Parent = "nexus",
			FullName = "nexus.defaultzonecontactradius",
			ServerAdmin = true,
			Description = "Default distance between zones to allow boat travel, if map.contactRadius isn't set in the nexus (uses normalized coordinates)",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.defaultZoneContactRadius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.defaultZoneContactRadius = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "endpoint",
			Parent = "nexus",
			FullName = "nexus.endpoint",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "URL endpoint to use for the Nexus API",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Nexus.endpoint ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.endpoint = str;
			},
			Default = "https://api.facepunch.com/api/nexus/"
		},
		new ConsoleSystem.Command
		{
			Name = "islandspawndistance",
			Parent = "nexus",
			FullName = "nexus.islandspawndistance",
			ServerAdmin = true,
			Description = "How far away islands should be spawned, as a factor of the map size",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.islandSpawnDistance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.islandSpawnDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "loadingtimeout",
			Parent = "nexus",
			FullName = "nexus.loadingtimeout",
			ServerAdmin = true,
			Description = "Time in seconds to keep players in the loading state before going to sleep",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.loadingTimeout.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.loadingTimeout = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logging",
			Parent = "nexus",
			FullName = "nexus.logging",
			ServerAdmin = true,
			Client = true,
			Variable = true,
			GetOveride = (() => ConVar.Nexus.logging.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.logging = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mapimagescale",
			Parent = "nexus",
			FullName = "nexus.mapimagescale",
			ServerAdmin = true,
			Description = "Scale of the map to render and upload to the nexus",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.mapImageScale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.mapImageScale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "messagelockduration",
			Parent = "nexus",
			FullName = "nexus.messagelockduration",
			ServerAdmin = true,
			Description = "Time in seconds to allow the server to process nexus messages before re-sending (requires restart)",
			Variable = true,
			GetOveride = delegate()
			{
				int messageLockDuration = ConVar.Nexus.messageLockDuration;
				if (messageLockDuration < -1 || messageLockDuration > 127)
				{
					return messageLockDuration.ToString();
				}
				return Memoized.IntToString.Get(messageLockDuration);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.messageLockDuration = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping",
			Parent = "nexus",
			FullName = "nexus.ping",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.ping(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pinginterval",
			Parent = "nexus",
			FullName = "nexus.pinginterval",
			ServerAdmin = true,
			Description = "Time in seconds to wait between server status pings",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.pingInterval.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.pingInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playermanifestinterval",
			Parent = "nexus",
			FullName = "nexus.playermanifestinterval",
			ServerAdmin = true,
			Description = "Interval in seconds to broadcast the player manifest to other servers on the nexus",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.playerManifestInterval.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.playerManifestInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playeronline",
			Parent = "nexus",
			FullName = "nexus.playeronline",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.playeronline(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "protectionduration",
			Parent = "nexus",
			FullName = "nexus.protectionduration",
			ServerAdmin = true,
			Description = "Maximum time in seconds to keep transfer protection enabled on entities",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.protectionDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.protectionDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refreshislands",
			Parent = "nexus",
			FullName = "nexus.refreshislands",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.refreshislands(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpctimeoutmultiplier",
			Parent = "nexus",
			FullName = "nexus.rpctimeoutmultiplier",
			ServerAdmin = true,
			Description = "Multiplier for nexus RPC timeout durations in case we expect different latencies",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.rpcTimeoutMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.rpcTimeoutMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "secretkey",
			Parent = "nexus",
			FullName = "nexus.secretkey",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Nexus.secretKey ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.secretKey = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "timeoffset",
			Parent = "nexus",
			FullName = "nexus.timeoffset",
			ServerAdmin = true,
			Description = "Time offset in hours from the nexus clock",
			Variable = true,
			GetOveride = (() => ConVar.Nexus.timeOffset.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.timeOffset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "transfer",
			Parent = "nexus",
			FullName = "nexus.transfer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.transfer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "transferflushtime",
			Parent = "nexus",
			FullName = "nexus.transferflushtime",
			ServerAdmin = true,
			Description = "Maximum amount of time in seconds that transfers should be cached before auto-saving",
			Variable = true,
			GetOveride = delegate()
			{
				int transferFlushTime = ConVar.Nexus.transferFlushTime;
				if (transferFlushTime < -1 || transferFlushTime > 127)
				{
					return transferFlushTime.ToString();
				}
				return Memoized.IntToString.Get(transferFlushTime);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.transferFlushTime = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "uploadmap",
			Parent = "nexus",
			FullName = "nexus.uploadmap",
			ServerAdmin = true,
			Description = "Reupload the map image to the nexus. Normally happens automatically at server boot. WARNING: This will lag the server!",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Nexus.uploadmap(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "zonecontroller",
			Parent = "nexus",
			FullName = "nexus.zonecontroller",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Nexus.zoneController ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Nexus.zoneController = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_attack_heli_enabled",
			Parent = "npc",
			FullName = "npc.vendor_attack_heli_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_attack_heli_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_attack_heli_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_hab_enabled",
			Parent = "npc",
			FullName = "npc.vendor_hab_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_hab_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_hab_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_minicopter_enabled",
			Parent = "npc",
			FullName = "npc.vendor_minicopter_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_minicopter_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_minicopter_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_rhib_enabled",
			Parent = "npc",
			FullName = "npc.vendor_rhib_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_rhib_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_rhib_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_rowboat_enabled",
			Parent = "npc",
			FullName = "npc.vendor_rowboat_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_rowboat_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_rowboat_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_scrap_heli_enabled",
			Parent = "npc",
			FullName = "npc.vendor_scrap_heli_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_scrap_heli_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_scrap_heli_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_sub_duo_enabled",
			Parent = "npc",
			FullName = "npc.vendor_sub_duo_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_sub_duo_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_sub_duo_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "vendor_sub_solo_enabled",
			Parent = "npc",
			FullName = "npc.vendor_sub_solo_enabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.NPC_ConVars.vendor_sub_solo_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.NPC_ConVars.vendor_sub_solo_enabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "maxpartyspawnattempts",
			Parent = "party",
			FullName = "party.maxpartyspawnattempts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpartyspawnattempts = ConVar.party.maxpartyspawnattempts;
				if (maxpartyspawnattempts < -1 || maxpartyspawnattempts > 127)
				{
					return maxpartyspawnattempts.ToString();
				}
				return Memoized.IntToString.Get(maxpartyspawnattempts);
			},
			SetOveride = delegate(string str)
			{
				ConVar.party.maxpartyspawnattempts = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpartyspawndistance",
			Parent = "party",
			FullName = "party.maxpartyspawndistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpartyspawndistance = ConVar.party.maxpartyspawndistance;
				if (maxpartyspawndistance < -1 || maxpartyspawndistance > 127)
				{
					return maxpartyspawndistance.ToString();
				}
				return Memoized.IntToString.Get(maxpartyspawndistance);
			},
			SetOveride = delegate(string str)
			{
				ConVar.party.maxpartyspawndistance = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nearbypartyspawns",
			Parent = "party",
			FullName = "party.nearbypartyspawns",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.party.nearbypartyspawns.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.party.nearbypartyspawns = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bulletaccuracy",
			Parent = "heli",
			FullName = "heli.bulletaccuracy",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.PatrolHelicopter.bulletAccuracy.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.PatrolHelicopter.bulletAccuracy = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bulletdamagescale",
			Parent = "heli",
			FullName = "heli.bulletdamagescale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.PatrolHelicopter.bulletDamageScale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.PatrolHelicopter.bulletDamageScale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "call",
			Parent = "heli",
			FullName = "heli.call",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.call(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "calltome",
			Parent = "heli",
			FullName = "heli.calltome",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.calltome(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "death",
			Parent = "heli",
			FullName = "heli.death",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.death(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drop",
			Parent = "heli",
			FullName = "heli.drop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.drop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flee",
			Parent = "heli",
			FullName = "heli.flee",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.flee(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "guns",
			Parent = "heli",
			FullName = "heli.guns",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int guns = ConVar.PatrolHelicopter.guns;
				if (guns < -1 || guns > 127)
				{
					return guns.ToString();
				}
				return Memoized.IntToString.Get(guns);
			},
			SetOveride = delegate(string str)
			{
				ConVar.PatrolHelicopter.guns = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lifetimeminutes",
			Parent = "heli",
			FullName = "heli.lifetimeminutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.PatrolHelicopter.lifetimeMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.PatrolHelicopter.lifetimeMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "move",
			Parent = "heli",
			FullName = "heli.move",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.move(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "orbit",
			Parent = "heli",
			FullName = "heli.orbit",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.orbit(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "orbitstrafe",
			Parent = "heli",
			FullName = "heli.orbitstrafe",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.orbitstrafe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "patrol",
			Parent = "heli",
			FullName = "heli.patrol",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.patrol(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "strafe",
			Parent = "heli",
			FullName = "heli.strafe",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.strafe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "testpuzzle",
			Parent = "heli",
			FullName = "heli.testpuzzle",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.PatrolHelicopter.testpuzzle(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowhorsetempragdoll",
			Parent = "physics",
			FullName = "physics.allowhorsetempragdoll",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.allowhorsetempragdoll.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.allowhorsetempragdoll = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowplayertempragdoll",
			Parent = "physics",
			FullName = "physics.allowplayertempragdoll",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.allowplayertempragdoll.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.allowplayertempragdoll = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autosynctransforms",
			Parent = "physics",
			FullName = "physics.autosynctransforms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.autosynctransforms.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.autosynctransforms = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "batchsynctransforms",
			Parent = "physics",
			FullName = "physics.batchsynctransforms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.batchsynctransforms.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.batchsynctransforms = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bouncethreshold",
			Parent = "physics",
			FullName = "physics.bouncethreshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.bouncethreshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.bouncethreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "droppedmode",
			Parent = "physics",
			FullName = "physics.droppedmode",
			ServerAdmin = true,
			Description = "The collision detection mode that dropped items and corpses should use",
			Variable = true,
			GetOveride = delegate()
			{
				int droppedmode = ConVar.Physics.droppedmode;
				if (droppedmode < -1 || droppedmode > 127)
				{
					return droppedmode.ToString();
				}
				return Memoized.IntToString.Get(droppedmode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Physics.droppedmode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "getbounds",
			Parent = "physics",
			FullName = "physics.getbounds",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Physics.getbounds(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gravity",
			Parent = "physics",
			FullName = "physics.gravity",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Gravity multiplier",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.gravity.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.gravity = str.ToFloat(0f);
			},
			Default = "1.0"
		},
		new ConsoleSystem.Command
		{
			Name = "groundwatchdebug",
			Parent = "physics",
			FullName = "physics.groundwatchdebug",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.groundwatchdebug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.groundwatchdebug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "groundwatchdelay",
			Parent = "physics",
			FullName = "physics.groundwatchdelay",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.groundwatchdelay.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.groundwatchdelay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "groundwatchfails",
			Parent = "physics",
			FullName = "physics.groundwatchfails",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int groundwatchfails = ConVar.Physics.groundwatchfails;
				if (groundwatchfails < -1 || groundwatchfails > 127)
				{
					return groundwatchfails.ToString();
				}
				return Memoized.IntToString.Get(groundwatchfails);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Physics.groundwatchfails = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_colliders_per_cell",
			Parent = "physics",
			FullName = "physics.print_colliders_per_cell",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Physics.print_colliders_per_cell(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_colliders_per_prefab",
			Parent = "physics",
			FullName = "physics.print_colliders_per_prefab",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Physics.print_colliders_per_prefab(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sendeffects",
			Parent = "physics",
			FullName = "physics.sendeffects",
			ServerAdmin = true,
			Description = "Send effects to clients when physics objects collide",
			Variable = true,
			GetOveride = (() => ConVar.Physics.sendeffects.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.sendeffects = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverragdollmode",
			Parent = "physics",
			FullName = "physics.serverragdollmode",
			ServerAdmin = true,
			Description = "The collision detection mode that server-side ragdolls should use",
			Variable = true,
			GetOveride = delegate()
			{
				int serverragdollmode = ConVar.Physics.serverragdollmode;
				if (serverragdollmode < -1 || serverragdollmode > 127)
				{
					return serverragdollmode.ToString();
				}
				return Memoized.IntToString.Get(serverragdollmode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Physics.serverragdollmode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serversideragdolls",
			Parent = "physics",
			FullName = "physics.serversideragdolls",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Do ragdoll physics calculations on the server, or use the old client-side system",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.serversideragdolls.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.serversideragdolls = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "setbounds",
			Parent = "physics",
			FullName = "physics.setbounds",
			ServerAdmin = true,
			Description = "(center vec3) (extents vec3)",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Physics.setbounds(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleepthreshold",
			Parent = "physics",
			FullName = "physics.sleepthreshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.sleepthreshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.sleepthreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "solveriterationcount",
			Parent = "physics",
			FullName = "physics.solveriterationcount",
			ServerAdmin = true,
			Description = "The default solver iteration count permitted for any rigid bodies (default 7). Must be positive",
			Variable = true,
			GetOveride = delegate()
			{
				int solveriterationcount = ConVar.Physics.solveriterationcount;
				if (solveriterationcount < -1 || solveriterationcount > 127)
				{
					return solveriterationcount.ToString();
				}
				return Memoized.IntToString.Get(solveriterationcount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Physics.solveriterationcount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "towingmaxlinearaccelfromjoint",
			Parent = "physics",
			FullName = "physics.towingmaxlinearaccelfromjoint",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.towingmaxlinearaccelfromjoint.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.towingmaxlinearaccelfromjoint = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "treecollision",
			Parent = "physics",
			FullName = "physics.treecollision",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Do players and vehicles collide with trees?",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Physics.treecollision.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Physics.treecollision = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "auto_refresh_region",
			Parent = "ping",
			FullName = "ping.auto_refresh_region",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Ping.auto_refresh_region.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Ping.auto_refresh_region = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_estimate_logging",
			Parent = "ping",
			FullName = "ping.ping_estimate_logging",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Ping.ping_estimate_logging.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Ping.ping_estimate_logging = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_estimation",
			Parent = "ping",
			FullName = "ping.ping_estimation",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Ping.ping_estimation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Ping.ping_estimation = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_parallel",
			Parent = "ping",
			FullName = "ping.ping_parallel",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Ping.ping_parallel.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Ping.ping_parallel = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_refresh_interval",
			Parent = "ping",
			FullName = "ping.ping_refresh_interval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int ping_refresh_interval = ConVar.Ping.ping_refresh_interval;
				if (ping_refresh_interval < -1 || ping_refresh_interval > 127)
				{
					return ping_refresh_interval.ToString();
				}
				return Memoized.IntToString.Get(ping_refresh_interval);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Ping.ping_refresh_interval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_samples",
			Parent = "ping",
			FullName = "ping.ping_samples",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int ping_samples = ConVar.Ping.ping_samples;
				if (ping_samples < -1 || ping_samples > 127)
				{
					return ping_samples.ToString();
				}
				return Memoized.IntToString.Get(ping_samples);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Ping.ping_samples = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "abandonmission",
			Parent = "player",
			FullName = "player.abandonmission",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.abandonmission(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematic_gesture",
			Parent = "player",
			FullName = "player.cinematic_gesture",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.cinematic_gesture(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematic_play",
			Parent = "player",
			FullName = "player.cinematic_play",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.cinematic_play(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematic_stop",
			Parent = "player",
			FullName = "player.cinematic_stop",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.cinematic_stop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "copyrotation",
			Parent = "player",
			FullName = "player.copyrotation",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.copyrotation(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "createskull",
			Parent = "player",
			FullName = "player.createskull",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.createskull(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "createtrophy",
			Parent = "player",
			FullName = "player.createtrophy",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Player.createTrophy(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dismount",
			Parent = "player",
			FullName = "player.dismount",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.dismount(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropbackpackondeath",
			Parent = "player",
			FullName = "player.dropbackpackondeath",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Player.dropbackpackondeath.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Player.dropbackpackondeath = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropbackpackondowned",
			Parent = "player",
			FullName = "player.dropbackpackondowned",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Player.dropbackpackondowned.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Player.dropbackpackondowned = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fillwater",
			Parent = "player",
			FullName = "player.fillwater",
			ServerAdmin = true,
			Description = "<fresh/salt/rads> - Fills up liquid container items in your hotbar as well as any liquid containers you are looking at",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.fillwater(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gesture_radius",
			Parent = "player",
			FullName = "player.gesture_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.gesture_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gesture_radius_notme",
			Parent = "player",
			FullName = "player.gesture_radius_notme",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.gesture_radius_notme(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gotosleep",
			Parent = "player",
			FullName = "player.gotosleep",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.gotosleep(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "keepteaondeath",
			Parent = "player",
			FullName = "player.keepteaondeath",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Player.keepteaondeath.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Player.keepteaondeath = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "markhostile",
			Parent = "player",
			FullName = "player.markhostile",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.markhostile(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mount",
			Parent = "player",
			FullName = "player.mount",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.mount(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printpresence",
			Parent = "player",
			FullName = "player.printpresence",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.printpresence(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printstats",
			Parent = "player",
			FullName = "player.printstats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.printstats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ragdoll",
			Parent = "player",
			FullName = "player.ragdoll",
			ServerAdmin = true,
			ClientAdmin = true,
			Description = "optional param {player}",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.ragdoll(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ragdollall",
			Parent = "player",
			FullName = "player.ragdollall",
			ServerAdmin = true,
			Description = "ragdolls",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.ragdollall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ragdollallbutme",
			Parent = "player",
			FullName = "player.ragdollallbutme",
			ServerAdmin = true,
			Description = "ragdolls everyone except player",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.ragdollallbutme(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ragdollother",
			Parent = "player",
			FullName = "player.ragdollother",
			ServerAdmin = true,
			ClientAdmin = true,
			Description = "Ragdolls a player you're looking at",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.ragdollother(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reloadweapons",
			Parent = "player",
			FullName = "player.reloadweapons",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.reloadweapons(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetstate",
			Parent = "player",
			FullName = "player.resetstate",
			ServerAdmin = true,
			Description = "Resets the PlayerState of the given player",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.resetstate(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stopgesture_radius",
			Parent = "player",
			FullName = "player.stopgesture_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.stopgesture_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "swapseat",
			Parent = "player",
			FullName = "player.swapseat",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.swapseat(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickrate_cl",
			Parent = "player",
			FullName = "player.tickrate_cl",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int tickrate_cl = ConVar.Player.tickrate_cl;
				if (tickrate_cl < -1 || tickrate_cl > 127)
				{
					return tickrate_cl.ToString();
				}
				return Memoized.IntToString.Get(tickrate_cl);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Player.tickrate_cl = str.ToInt(0);
			},
			Default = "32"
		},
		new ConsoleSystem.Command
		{
			Name = "tickrate_sv",
			Parent = "player",
			FullName = "player.tickrate_sv",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int tickrate_sv = ConVar.Player.tickrate_sv;
				if (tickrate_sv < -1 || tickrate_sv > 127)
				{
					return tickrate_sv.ToString();
				}
				return Memoized.IntToString.Get(tickrate_sv);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Player.tickrate_sv = str.ToInt(0);
			},
			Default = "16"
		},
		new ConsoleSystem.Command
		{
			Name = "trigger_wildlife_trap",
			Parent = "player",
			FullName = "player.trigger_wildlife_trap",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.trigger_wildlife_trap(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unloadweapons",
			Parent = "player",
			FullName = "player.unloadweapons",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.unloadweapons(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wakeup",
			Parent = "player",
			FullName = "player.wakeup",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.wakeup(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wakeupall",
			Parent = "player",
			FullName = "player.wakeupall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Player.wakeupall(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "woundforever",
			Parent = "player",
			FullName = "player.woundforever",
			ServerAdmin = true,
			Saved = true,
			Description = "Whether the crawling state expires",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Player.woundforever.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Player.woundforever = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_assets",
			Parent = "pool",
			FullName = "pool.clear_assets",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.clear_assets(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_memory",
			Parent = "pool",
			FullName = "pool.clear_memory",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.clear_memory(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_prefabs",
			Parent = "pool",
			FullName = "pool.clear_prefabs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.clear_prefabs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug",
			Parent = "pool",
			FullName = "pool.debug",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Pool.debug.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Pool.debug = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "pool",
			FullName = "pool.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Pool.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Pool.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "export_prefabs",
			Parent = "pool",
			FullName = "pool.export_prefabs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.export_prefabs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fill_prefabs",
			Parent = "pool",
			FullName = "pool.fill_prefabs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.fill_prefabs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mode",
			Parent = "pool",
			FullName = "pool.mode",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int mode = ConVar.Pool.mode;
				if (mode < -1 || mode > 127)
				{
					return mode.ToString();
				}
				return Memoized.IntToString.Get(mode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Pool.mode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prewarm",
			Parent = "pool",
			FullName = "pool.prewarm",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Pool.prewarm.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Pool.prewarm = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_arraypool",
			Parent = "pool",
			FullName = "pool.print_arraypool",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.print_arraypool(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_assets",
			Parent = "pool",
			FullName = "pool.print_assets",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.print_assets(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_memory",
			Parent = "pool",
			FullName = "pool.print_memory",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.print_memory(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_prefabs",
			Parent = "pool",
			FullName = "pool.print_prefabs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.print_prefabs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reset_max_pool_counter",
			Parent = "pool",
			FullName = "pool.reset_max_pool_counter",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Pool.reset_max_pool_counter(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "countsyncmoveentities",
			Parent = "profile",
			FullName = "profile.countsyncmoveentities",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.CountSyncMoveEntities(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "exportintervals",
			Parent = "profile",
			FullName = "profile.exportintervals",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int exportIntervalS = ConVar.Profile.ExportIntervalS;
				if (exportIntervalS < -1 || exportIntervalS > 127)
				{
					return exportIntervalS.ToString();
				}
				return Memoized.IntToString.Get(exportIntervalS);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.ExportIntervalS = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flush_analytics",
			Parent = "profile",
			FullName = "profile.flush_analytics",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.flush_analytics(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "immediatemodeenabled",
			Parent = "profile",
			FullName = "profile.immediatemodeenabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Profile.ImmediateModeEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Profile.ImmediateModeEnabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyonmainalloccount",
			Parent = "profile",
			FullName = "profile.notifyonmainalloccount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnMainAllocCount = ConVar.Profile.NotifyOnMainAllocCount;
				if (notifyOnMainAllocCount < -1 || notifyOnMainAllocCount > 127)
				{
					return notifyOnMainAllocCount.ToString();
				}
				return Memoized.IntToString.Get(notifyOnMainAllocCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnMainAllocCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyonmainmemkb",
			Parent = "profile",
			FullName = "profile.notifyonmainmemkb",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnMainMemKB = ConVar.Profile.NotifyOnMainMemKB;
				if (notifyOnMainMemKB < -1 || notifyOnMainMemKB > 127)
				{
					return notifyOnMainMemKB.ToString();
				}
				return Memoized.IntToString.Get(notifyOnMainMemKB);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnMainMemKB = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyontotalalloccount",
			Parent = "profile",
			FullName = "profile.notifyontotalalloccount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnTotalAllocCount = ConVar.Profile.NotifyOnTotalAllocCount;
				if (notifyOnTotalAllocCount < -1 || notifyOnTotalAllocCount > 127)
				{
					return notifyOnTotalAllocCount.ToString();
				}
				return Memoized.IntToString.Get(notifyOnTotalAllocCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnTotalAllocCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyontotalmemkb",
			Parent = "profile",
			FullName = "profile.notifyontotalmemkb",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnTotalMemKB = ConVar.Profile.NotifyOnTotalMemKB;
				if (notifyOnTotalMemKB < -1 || notifyOnTotalMemKB > 127)
				{
					return notifyOnTotalMemKB.ToString();
				}
				return Memoized.IntToString.Get(notifyOnTotalMemKB);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnTotalMemKB = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyonworkeralloccount",
			Parent = "profile",
			FullName = "profile.notifyonworkeralloccount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnWorkerAllocCount = ConVar.Profile.NotifyOnWorkerAllocCount;
				if (notifyOnWorkerAllocCount < -1 || notifyOnWorkerAllocCount > 127)
				{
					return notifyOnWorkerAllocCount.ToString();
				}
				return Memoized.IntToString.Get(notifyOnWorkerAllocCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnWorkerAllocCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "notifyonworkermemkb",
			Parent = "profile",
			FullName = "profile.notifyonworkermemkb",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int notifyOnWorkerMemKB = ConVar.Profile.NotifyOnWorkerMemKB;
				if (notifyOnWorkerMemKB < -1 || notifyOnWorkerMemKB > 127)
				{
					return notifyOnWorkerMemKB.ToString();
				}
				return Memoized.IntToString.Get(notifyOnWorkerMemKB);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Profile.NotifyOnWorkerMemKB = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "perfsnapshot",
			Parent = "profile",
			FullName = "profile.perfsnapshot",
			ServerAdmin = true,
			Description = "profile.perfsnapshot [delay=15, int] [name='Profile', str, no extension, max 32chars] [frames=10, int, max 10] [debug=false, dumps a binary snapshot as well]\nWill produce a JSON perf snapshot of <frames> that can be viewed in Perfetto or similar tools",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.PerfSnapshot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "perfsnapshot_stream",
			Parent = "profile",
			FullName = "profile.perfsnapshot_stream",
			ServerAdmin = true,
			Description = "profile.perfsnapshot_stream [name='Profile', str, no extension, max 32chars] [MainCap=32, int, max 256, buffer size for Main thread in Megabytes] [WorkerCap=8, int, max 256, buffer size for each Worker thread in Megabytes] [debug=false, dumps a binary snapshot as well]\nWill stream <mainCap>MB worth of data and generate a JSON snapshot that can be viewed in Perfetto or similar tools",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.PerfSnapshot_Stream(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "quiet",
			Parent = "profile",
			FullName = "profile.quiet",
			ServerAdmin = true,
			Saved = true,
			Description = "Controls whether perfsnapshot commands emit chat messages",
			Variable = true,
			GetOveride = (() => ConVar.Profile.Quiet.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Profile.Quiet = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetexportinterval",
			Parent = "profile",
			FullName = "profile.resetexportinterval",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.ResetExportInterval(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "start",
			Parent = "profile",
			FullName = "profile.start",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.start(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stop",
			Parent = "profile",
			FullName = "profile.stop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.stop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stopwatchingallocs",
			Parent = "profile",
			FullName = "profile.stopwatchingallocs",
			ServerAdmin = true,
			Description = "Stops tracking of allocations",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.StopWatchingAllocs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "watchallocs",
			Parent = "profile",
			FullName = "profile.watchallocs",
			ServerAdmin = true,
			Description = "Params: [Name = 'Allocs'] [maxStackDepth = 16].\nStarts tracking of allocs, dumping a [Name].json.gz record once conditions are met",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Profile.WatchAllocs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_global_entities",
			Parent = "render",
			FullName = "render.print_global_entities",
			ServerAdmin = true,
			Description = "Print off count of global building entities on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Render.print_global_entities(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "show_building_blocked_server",
			Parent = "render",
			FullName = "render.show_building_blocked_server",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Render.show_building_blocked_server.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Render.show_building_blocked_server = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "tree_entities",
			Parent = "render",
			FullName = "render.tree_entities",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Render.tree_entities(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "exceptionreportmaxlength",
			Parent = "reports",
			FullName = "reports.exceptionreportmaxlength",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int exceptionReportMaxLength = ConVar.reports.ExceptionReportMaxLength;
				if (exceptionReportMaxLength < -1 || exceptionReportMaxLength > 127)
				{
					return exceptionReportMaxLength.ToString();
				}
				return Memoized.IntToString.Get(exceptionReportMaxLength);
			},
			SetOveride = delegate(string str)
			{
				ConVar.reports.ExceptionReportMaxLength = str.ToInt(0);
			},
			Default = "600"
		},
		new ConsoleSystem.Command
		{
			Name = "debugpreventduplicates",
			Parent = "sentry",
			FullName = "sentry.debugpreventduplicates",
			ServerAdmin = true,
			Description = "Prevents auto turrets getting added more than once to the IO queue",
			Variable = true,
			GetOveride = (() => ConVar.Sentry.debugPreventDuplicates.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.debugPreventDuplicates = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hostileduration",
			Parent = "sentry",
			FullName = "sentry.hostileduration",
			ServerAdmin = true,
			Description = "how long until something is considered hostile after it attacked",
			Variable = true,
			GetOveride = (() => ConVar.Sentry.hostileduration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.hostileduration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "interferenceradius",
			Parent = "sentry",
			FullName = "sentry.interferenceradius",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "radius to check for other turrets",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Sentry.interferenceradius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.interferenceradius = str.ToFloat(0f);
			},
			Default = "40"
		},
		new ConsoleSystem.Command
		{
			Name = "maxinterference",
			Parent = "sentry",
			FullName = "sentry.maxinterference",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "max interference from other turrets",
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxinterference = ConVar.Sentry.maxinterference;
				if (maxinterference < -1 || maxinterference > 127)
				{
					return maxinterference.ToString();
				}
				return Memoized.IntToString.Get(maxinterference);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.maxinterference = str.ToInt(0);
			},
			Default = "12"
		},
		new ConsoleSystem.Command
		{
			Name = "scantimer",
			Parent = "sentry",
			FullName = "sentry.scantimer",
			ServerAdmin = true,
			Description = "How quickly can a turret acquire a potential target. Less is faster, but perf taxing",
			Variable = true,
			GetOveride = (() => ConVar.Sentry.scantimer.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.scantimer = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "targetall",
			Parent = "sentry",
			FullName = "sentry.targetall",
			ServerAdmin = true,
			Description = "target everyone regardless of authorization",
			Variable = true,
			GetOveride = (() => ConVar.Sentry.targetall.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Sentry.targetall = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowsorting",
			Parent = "server",
			FullName = "server.allowsorting",
			ServerAdmin = true,
			Description = "Set to false to disable the storage adaptor sorting functionality",
			Variable = true,
			GetOveride = (() => ConVar.Server.allowSorting.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.allowSorting = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowvineswinging",
			Parent = "server",
			FullName = "server.allowvineswinging",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.allowVineSwinging.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.allowVineSwinging = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "anticheatid",
			Parent = "server",
			FullName = "server.anticheatid",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.anticheatid ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.anticheatid = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "anticheatkey",
			Parent = "server",
			FullName = "server.anticheatkey",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.anticheatkey ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.anticheatkey = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "anticheatlog",
			Parent = "server",
			FullName = "server.anticheatlog",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int anticheatlog = ConVar.Server.anticheatlog;
				if (anticheatlog < -1 || anticheatlog > 127)
				{
					return anticheatlog.ToString();
				}
				return Memoized.IntToString.Get(anticheatlog);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.anticheatlog = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "anticheattoken",
			Parent = "server",
			FullName = "server.anticheattoken",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.anticheattoken.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.anticheattoken = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "arrowarmor",
			Parent = "server",
			FullName = "server.arrowarmor",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.arrowarmor.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.arrowarmor = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "arrowdamage",
			Parent = "server",
			FullName = "server.arrowdamage",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.arrowdamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.arrowdamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "artificialtemperaturegrowablerange",
			Parent = "server",
			FullName = "server.artificialtemperaturegrowablerange",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.artificialTemperatureGrowableRange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.artificialTemperatureGrowableRange = str.ToFloat(0f);
			},
			Default = "4"
		},
		new ConsoleSystem.Command
		{
			Name = "authtimeout",
			Parent = "server",
			FullName = "server.authtimeout",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int authtimeout = ConVar.Server.authtimeout;
				if (authtimeout < -1 || authtimeout > 127)
				{
					return authtimeout.ToString();
				}
				return Memoized.IntToString.Get(authtimeout);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.authtimeout = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autouploadmap",
			Parent = "server",
			FullName = "server.autouploadmap",
			ServerAdmin = true,
			Saved = true,
			Description = "Automatically upload procedurally generated maps so that players download them (faster) instead of re-generating them",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.autoUploadMap.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.autoUploadMap = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autouploadmapimages",
			Parent = "server",
			FullName = "server.autouploadmapimages",
			ServerAdmin = true,
			Saved = true,
			Description = "Automatically upload an image of the map, used to show the map in the server browser",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.autoUploadMapImages.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.autoUploadMapImages = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "backup",
			Parent = "server",
			FullName = "server.backup",
			ServerAdmin = true,
			Description = "Backup server folder",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.backup();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bag_quota_item_amount",
			Parent = "server",
			FullName = "server.bag_quota_item_amount",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.bag_quota_item_amount.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bag_quota_item_amount = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "bansserverendpoint",
			Parent = "server",
			FullName = "server.bansserverendpoint",
			ServerAdmin = true,
			Description = "HTTP API endpoint for centralized banning (see wiki)",
			Variable = true,
			GetOveride = (() => ConVar.Server.bansServerEndpoint ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bansServerEndpoint = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bansserverfailuremode",
			Parent = "server",
			FullName = "server.bansserverfailuremode",
			ServerAdmin = true,
			Description = "Failure mode for centralized banning, set to 1 to reject players from joining if it's down (see wiki)",
			Variable = true,
			GetOveride = delegate()
			{
				int bansServerFailureMode = ConVar.Server.bansServerFailureMode;
				if (bansServerFailureMode < -1 || bansServerFailureMode > 127)
				{
					return bansServerFailureMode.ToString();
				}
				return Memoized.IntToString.Get(bansServerFailureMode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.bansServerFailureMode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bansservertimeout",
			Parent = "server",
			FullName = "server.bansservertimeout",
			ServerAdmin = true,
			Description = "Timeout (in seconds) for centralized banning web server requests",
			Variable = true,
			GetOveride = delegate()
			{
				int bansServerTimeout = ConVar.Server.bansServerTimeout;
				if (bansServerTimeout < -1 || bansServerTimeout > 127)
				{
					return bansServerTimeout.ToString();
				}
				return Memoized.IntToString.Get(bansServerTimeout);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.bansServerTimeout = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bleedingarmor",
			Parent = "server",
			FullName = "server.bleedingarmor",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.bleedingarmor.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bleedingarmor = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bleedingdamage",
			Parent = "server",
			FullName = "server.bleedingdamage",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.bleedingdamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bleedingdamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "botcount",
			Parent = "server",
			FullName = "server.botcount",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.BotCount();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "branch",
			Parent = "server",
			FullName = "server.branch",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.branch ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.branch = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "broadcastplayvideo",
			Parent = "server",
			FullName = "server.broadcastplayvideo",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.BroadcastPlayVideo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bulletarmor",
			Parent = "server",
			FullName = "server.bulletarmor",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.bulletarmor.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bulletarmor = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bulletdamage",
			Parent = "server",
			FullName = "server.bulletdamage",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.bulletdamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.bulletdamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "canequipbackpacksinair",
			Parent = "server",
			FullName = "server.canequipbackpacksinair",
			ServerAdmin = true,
			Saved = true,
			Description = "Allows backpack equipping while not grounded",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.canEquipBackpacksInAir.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.canEquipBackpacksInAir = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ceilinglightgrowablerange",
			Parent = "server",
			FullName = "server.ceilinglightgrowablerange",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.ceilingLightGrowableRange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.ceilingLightGrowableRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ceilinglightheightoffset",
			Parent = "server",
			FullName = "server.ceilinglightheightoffset",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.ceilingLightHeightOffset.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.ceilingLightHeightOffset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "censorplayerlist",
			Parent = "server",
			FullName = "server.censorplayerlist",
			ServerAdmin = true,
			Description = "Censors the Steam player list to make player tracking more difficult",
			Variable = true,
			GetOveride = (() => ConVar.Server.censorplayerlist.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.censorplayerlist = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cheatreport",
			Parent = "server",
			FullName = "server.cheatreport",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.cheatreport(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematic",
			Parent = "server",
			FullName = "server.cinematic",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.cinematic.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.cinematic = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "clear_bushes_radius",
			Parent = "server",
			FullName = "server.clear_bushes_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.clear_bushes_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_loot_spawn_cache",
			Parent = "server",
			FullName = "server.clear_loot_spawn_cache",
			ServerAdmin = true,
			Description = "Clears the loot spawn cache used to restrict loot into each era",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.clear_loot_spawn_cache(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_trees_radius",
			Parent = "server",
			FullName = "server.clear_trees_radius",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.clear_trees_radius(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearplayerreportcounts",
			Parent = "server",
			FullName = "server.clearplayerreportcounts",
			ServerAdmin = true,
			Description = "Clear the player reports list",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.clearplayerreportcounts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "combatlog",
			Parent = "server",
			FullName = "server.combatlog",
			ServerAdmin = true,
			ServerUser = true,
			Description = "Get the player combat log",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.combatlog(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "combatlog_outgoing",
			Parent = "server",
			FullName = "server.combatlog_outgoing",
			ServerAdmin = true,
			ServerUser = true,
			Description = "Get the player combat log, only showing outgoing damage",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.combatlog_outgoing(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "combatlogdelay",
			Parent = "server",
			FullName = "server.combatlogdelay",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int combatlogdelay = ConVar.Server.combatlogdelay;
				if (combatlogdelay < -1 || combatlogdelay > 127)
				{
					return combatlogdelay.ToString();
				}
				return Memoized.IntToString.Get(combatlogdelay);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.combatlogdelay = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "combatlogsize",
			Parent = "server",
			FullName = "server.combatlogsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int combatlogsize = ConVar.Server.combatlogsize;
				if (combatlogsize < -1 || combatlogsize > 127)
				{
					return combatlogsize.ToString();
				}
				return Memoized.IntToString.Get(combatlogsize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.combatlogsize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "compassenabled",
			Parent = "server",
			FullName = "server.compassenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Will the in-game compass show at the top of the screen",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.compassenabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.compassenabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "composterupdateinterval",
			Parent = "server",
			FullName = "server.composterupdateinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.composterUpdateInterval.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.composterUpdateInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "compression",
			Parent = "server",
			FullName = "server.compression",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.compression.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.compression = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "conveyormovefrequency",
			Parent = "server",
			FullName = "server.conveyormovefrequency",
			ServerAdmin = true,
			Saved = true,
			Description = "How often industrial conveyors attempt to move items (value is an interval measured in seconds). Setting to 0 will disable all movement",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.conveyorMoveFrequency.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.conveyorMoveFrequency = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "corpsedespawn",
			Parent = "server",
			FullName = "server.corpsedespawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.corpsedespawn.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.corpsedespawn = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "corpseinfo",
			Parent = "server",
			FullName = "server.corpseinfo",
			ServerAdmin = true,
			Description = "Get info on player corpses on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.corpseinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "corpses",
			Parent = "server",
			FullName = "server.corpses",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.corpses.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.corpses = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "crawlingenabled",
			Parent = "server",
			FullName = "server.crawlingenabled",
			ServerAdmin = true,
			Saved = true,
			Description = "Do players go into the crawling wounded state",
			Variable = true,
			GetOveride = (() => ConVar.Server.crawlingenabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.crawlingenabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "crawlingmaximumhealth",
			Parent = "server",
			FullName = "server.crawlingmaximumhealth",
			ServerAdmin = true,
			Description = "Maximum initial health given when a player dies and moves to crawling wounded state",
			Variable = true,
			GetOveride = delegate()
			{
				int crawlingmaximumhealth = ConVar.Server.crawlingmaximumhealth;
				if (crawlingmaximumhealth < -1 || crawlingmaximumhealth > 127)
				{
					return crawlingmaximumhealth.ToString();
				}
				return Memoized.IntToString.Get(crawlingmaximumhealth);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.crawlingmaximumhealth = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "crawlingminimumhealth",
			Parent = "server",
			FullName = "server.crawlingminimumhealth",
			ServerAdmin = true,
			Description = "Minimum initial health given when a player dies and moves to crawling wounded state",
			Variable = true,
			GetOveride = delegate()
			{
				int crawlingminimumhealth = ConVar.Server.crawlingminimumhealth;
				if (crawlingminimumhealth < -1 || crawlingminimumhealth > 127)
				{
					return crawlingminimumhealth.ToString();
				}
				return Memoized.IntToString.Get(crawlingminimumhealth);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.crawlingminimumhealth = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cycletime",
			Parent = "server",
			FullName = "server.cycletime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.cycletime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.cycletime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debrisdespawn",
			Parent = "server",
			FullName = "server.debrisdespawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.debrisdespawn.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.debrisdespawn = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepseafogofwar",
			Parent = "server",
			FullName = "server.deepseafogofwar",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Should the deep sea map be covered by fog of war",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.deepSeaFogofwar.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.deepSeaFogofwar = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "defaultblueprintresearchcost",
			Parent = "server",
			FullName = "server.defaultblueprintresearchcost",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How much scrap is required to research default blueprints",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int defaultBlueprintResearchCost = ConVar.Server.defaultBlueprintResearchCost;
				if (defaultBlueprintResearchCost < -1 || defaultBlueprintResearchCost > 127)
				{
					return defaultBlueprintResearchCost.ToString();
				}
				return Memoized.IntToString.Get(defaultBlueprintResearchCost);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.defaultBlueprintResearchCost = str.ToInt(0);
			},
			Default = "10"
		},
		new ConsoleSystem.Command
		{
			Name = "description",
			Parent = "server",
			FullName = "server.description",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.description ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.description = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "destroytaskbatchcount",
			Parent = "server",
			FullName = "server.destroytaskbatchcount",
			ServerAdmin = true,
			Description = "UsePlayerUpdateJobs 2 related - how many destroy messages to batch into 1 task",
			Variable = true,
			GetOveride = delegate()
			{
				int destroyTaskBatchCount = ConVar.Server.DestroyTaskBatchCount;
				if (destroyTaskBatchCount < -1 || destroyTaskBatchCount > 127)
				{
					return destroyTaskBatchCount.ToString();
				}
				return Memoized.IntToString.Get(destroyTaskBatchCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.DestroyTaskBatchCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drawpuzzleresets",
			Parent = "server",
			FullName = "server.drawpuzzleresets",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.drawpuzzleresets.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.drawpuzzleresets = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropitems",
			Parent = "server",
			FullName = "server.dropitems",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.dropitems.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.dropitems = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "emergencydisableplayerjobs",
			Parent = "server",
			FullName = "server.emergencydisableplayerjobs",
			ServerAdmin = true,
			Description = "Runs extra validation checks to prevent crashes and instead switch back to vanilla processing",
			Variable = true,
			GetOveride = (() => ConVar.Server.EmergencyDisablePlayerJobs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.EmergencyDisablePlayerJobs = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "emojiownershipcheck",
			Parent = "server",
			FullName = "server.emojiownershipcheck",
			ServerAdmin = true,
			Description = "Whether emoji ownership is checked server side. Could be performance draining in high chat volumes",
			Variable = true,
			GetOveride = (() => ConVar.Server.emojiOwnershipCheck.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.emojiOwnershipCheck = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "encryption",
			Parent = "server",
			FullName = "server.encryption",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int encryption = ConVar.Server.encryption;
				if (encryption < -1 || encryption > 127)
				{
					return encryption.ToString();
				}
				return Memoized.IntToString.Get(encryption);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.encryption = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enforce_era_restrictions",
			Parent = "server",
			FullName = "server.enforce_era_restrictions",
			ServerAdmin = true,
			Description = "Deletes items on the server that are not allowed in the era",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.enforce_era_restrictions(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enforcepipechecksonbuildingblockchanges",
			Parent = "server",
			FullName = "server.enforcepipechecksonbuildingblockchanges",
			ServerAdmin = true,
			Saved = true,
			Description = "Whether to check for illegal industrial pipes when changing building block states (roof bunkers)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.enforcePipeChecksOnBuildingBlockChanges.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.enforcePipeChecksOnBuildingBlockChanges = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entitybatchsize",
			Parent = "server",
			FullName = "server.entitybatchsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int entitybatchsize = ConVar.Server.entitybatchsize;
				if (entitybatchsize < -1 || entitybatchsize > 127)
				{
					return entitybatchsize.ToString();
				}
				return Memoized.IntToString.Get(entitybatchsize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.entitybatchsize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entitybatchtime",
			Parent = "server",
			FullName = "server.entitybatchtime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.entitybatchtime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.entitybatchtime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "entityrate",
			Parent = "server",
			FullName = "server.entityrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int entityrate = ConVar.Server.entityrate;
				if (entityrate < -1 || entityrate > 127)
				{
					return entityrate.ToString();
				}
				return Memoized.IntToString.Get(entityrate);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.entityrate = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "era",
			Parent = "server",
			FullName = "server.era",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "none,primitive,medieval,frontier,rust",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.era ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.era = str;
			},
			Default = "None"
		},
		new ConsoleSystem.Command
		{
			Name = "events",
			Parent = "server",
			FullName = "server.events",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.events.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.events = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "explosive_testing_mode",
			Parent = "server",
			FullName = "server.explosive_testing_mode",
			ServerAdmin = true,
			Description = "Lower damage of explosives to 1 and allow them to be triggered multiple times",
			Variable = true,
			GetOveride = (() => ConVar.Server.explosive_testing_mode.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.explosive_testing_mode = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "farmchickenlocalavoidance",
			Parent = "server",
			FullName = "server.farmchickenlocalavoidance",
			ServerAdmin = true,
			Saved = true,
			Description = "Whether to run local avoidance for chickens, disabling might get a slight performance improvement but chickens will clip",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.farmChickenLocalAvoidance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.farmChickenLocalAvoidance = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "favoritesendpoint",
			Parent = "server",
			FullName = "server.favoritesendpoint",
			ServerAdmin = true,
			Saved = true,
			Description = "Domain name to save when players favorite your server. The port can be omitted if using the default port or a SRV DNS record is created.",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.favoritesEndpoint ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.favoritesEndpoint = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "filefolderoverride",
			Parent = "server",
			FullName = "server.filefolderoverride",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.filefolderoverride ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.filefolderoverride = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fillchickencoop",
			Parent = "server",
			FullName = "server.fillchickencoop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.fillChickenCoop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fogofwar",
			Parent = "server",
			FullName = "server.fogofwar",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Should the in-game map be covered by a fog of war",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.fogofwar.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.fogofwar = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "fogofwarrevealsize",
			Parent = "server",
			FullName = "server.fogofwarrevealsize",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "How much area around the player is revealed when using fog of war. Must be a multiple of 32",
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int fogofwarrevealsize = ConVar.Server.fogofwarrevealsize;
				if (fogofwarrevealsize < -1 || fogofwarrevealsize > 127)
				{
					return fogofwarrevealsize.ToString();
				}
				return Memoized.IntToString.Get(fogofwarrevealsize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.fogofwarrevealsize = str.ToInt(0);
			},
			Default = "256"
		},
		new ConsoleSystem.Command
		{
			Name = "foodspoiling",
			Parent = "server",
			FullName = "server.foodspoiling",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Whether to run the food spoiling system",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.foodSpoiling.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.foodSpoiling = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "foodspoilingbudgetms",
			Parent = "server",
			FullName = "server.foodspoilingbudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.foodSpoilingBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.foodSpoilingBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fps",
			Parent = "server",
			FullName = "server.fps",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.fps(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "funwaterdamagethreshold",
			Parent = "server",
			FullName = "server.funwaterdamagethreshold",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.funWaterDamageThreshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.funWaterDamageThreshold = str.ToFloat(0f);
			},
			Default = "0.8"
		},
		new ConsoleSystem.Command
		{
			Name = "funwaterwetnessgain",
			Parent = "server",
			FullName = "server.funwaterwetnessgain",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.funWaterWetnessGain.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.funWaterWetnessGain = str.ToFloat(0f);
			},
			Default = "0.05"
		},
		new ConsoleSystem.Command
		{
			Name = "gamemode",
			Parent = "server",
			FullName = "server.gamemode",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.gamemode ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.gamemode = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hardcorefirearmammunitioncraftingmultiplier",
			Parent = "server",
			FullName = "server.hardcorefirearmammunitioncraftingmultiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Multiplies crafting cost of firearm ammunition",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.hardcoreFirearmAmmunitionCraftingMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.hardcoreFirearmAmmunitionCraftingMultiplier = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "headerimage",
			Parent = "server",
			FullName = "server.headerimage",
			ServerAdmin = true,
			Saved = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.headerimage ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.headerimage = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hideplayermapdirection",
			Parent = "server",
			FullName = "server.hideplayermapdirection",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Should hte player see their direction on the map",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.hideplayermapdirection.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.hideplayermapdirection = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "hideplayeronmap",
			Parent = "server",
			FullName = "server.hideplayeronmap",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Should the player see their position on the map",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.hideplayeronmap.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.hideplayeronmap = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "homingmissiletargetshab",
			Parent = "server",
			FullName = "server.homingmissiletargetshab",
			ServerAdmin = true,
			Description = "If true hot air balloons can be shot down with homing missiles",
			Variable = true,
			GetOveride = (() => ConVar.Server.homingMissileTargetsHab.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.homingMissileTargetsHab = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hopperanimationbudgetms",
			Parent = "server",
			FullName = "server.hopperanimationbudgetms",
			ServerAdmin = true,
			Saved = true,
			Description = "How long per frame to spend animating items moving into the hopper (will be instant if <= 0)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.hopperAnimationBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.hopperAnimationBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hostname",
			Parent = "server",
			FullName = "server.hostname",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.hostname ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.hostname = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "http_connection_limit",
			Parent = "server",
			FullName = "server.http_connection_limit",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int http_connection_limit = ConVar.Server.http_connection_limit;
				if (http_connection_limit < -1 || http_connection_limit > 127)
				{
					return http_connection_limit.ToString();
				}
				return Memoized.IntToString.Get(http_connection_limit);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.http_connection_limit = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "identity",
			Parent = "server",
			FullName = "server.identity",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.identity ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.identity = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "idlekick",
			Parent = "server",
			FullName = "server.idlekick",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int idlekick = ConVar.Server.idlekick;
				if (idlekick < -1 || idlekick > 127)
				{
					return idlekick.ToString();
				}
				return Memoized.IntToString.Get(idlekick);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.idlekick = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "idlekickadmins",
			Parent = "server",
			FullName = "server.idlekickadmins",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int idlekickadmins = ConVar.Server.idlekickadmins;
				if (idlekickadmins < -1 || idlekickadmins > 127)
				{
					return idlekickadmins.ToString();
				}
				return Memoized.IntToString.Get(idlekickadmins);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.idlekickadmins = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "idlekickmode",
			Parent = "server",
			FullName = "server.idlekickmode",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int idlekickmode = ConVar.Server.idlekickmode;
				if (idlekickmode < -1 || idlekickmode > 127)
				{
					return idlekickmode.ToString();
				}
				return Memoized.IntToString.Get(idlekickmode);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.idlekickmode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "incapacitatedrecoverchance",
			Parent = "server",
			FullName = "server.incapacitatedrecoverchance",
			ServerAdmin = true,
			Saved = true,
			Description = "Base chance of recovery after incapacitated wounded state",
			Variable = true,
			GetOveride = (() => ConVar.Server.incapacitatedrecoverchance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.incapacitatedrecoverchance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "industrialallowquickmove",
			Parent = "server",
			FullName = "server.industrialallowquickmove",
			ServerAdmin = true,
			Description = "Enables a faster way to move items around during conveyor transfers. Should be on unless there's a issue",
			Variable = true,
			GetOveride = (() => ConVar.Server.industrialAllowQuickMove.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.industrialAllowQuickMove = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "industrialcrafterfrequency",
			Parent = "server",
			FullName = "server.industrialcrafterfrequency",
			ServerAdmin = true,
			Saved = true,
			Description = "How often industrial crafters attempt to craft items (value is an interval measured in seconds). Setting to 0 will disable all crafting",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.industrialCrafterFrequency.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.industrialCrafterFrequency = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "industrialframebudgetms",
			Parent = "server",
			FullName = "server.industrialframebudgetms",
			ServerAdmin = true,
			Saved = true,
			Description = "How long per frame to spend on industrial jobs",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.industrialFrameBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.industrialFrameBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "industrialtransferstricttimelimits",
			Parent = "server",
			FullName = "server.industrialtransferstricttimelimits",
			ServerAdmin = true,
			Saved = true,
			Description = "When enabled industrial transfers will abort if they start to take too long. Will lead to inconsistent splitting but should retain performance",
			Variable = true,
			GetOveride = (() => ConVar.Server.industrialTransferStrictTimeLimits.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.industrialTransferStrictTimeLimits = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ip",
			Parent = "server",
			FullName = "server.ip",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.ip ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.ip = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ipqueriespermin",
			Parent = "server",
			FullName = "server.ipqueriespermin",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int ipQueriesPerMin = ConVar.Server.ipQueriesPerMin;
				if (ipQueriesPerMin < -1 || ipQueriesPerMin > 127)
				{
					return ipQueriesPerMin.ToString();
				}
				return Memoized.IntToString.Get(ipQueriesPerMin);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.ipQueriesPerMin = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "itemdespawn",
			Parent = "server",
			FullName = "server.itemdespawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.itemdespawn.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.itemdespawn = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "itemdespawn_container_max_multiplier",
			Parent = "server",
			FullName = "server.itemdespawn_container_max_multiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int itemdespawn_container_max_multiplier = ConVar.Server.itemdespawn_container_max_multiplier;
				if (itemdespawn_container_max_multiplier < -1 || itemdespawn_container_max_multiplier > 127)
				{
					return itemdespawn_container_max_multiplier.ToString();
				}
				return Memoized.IntToString.Get(itemdespawn_container_max_multiplier);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.itemdespawn_container_max_multiplier = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "itemdespawn_container_scale",
			Parent = "server",
			FullName = "server.itemdespawn_container_scale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.itemdespawn_container_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.itemdespawn_container_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "itemdespawn_quick",
			Parent = "server",
			FullName = "server.itemdespawn_quick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.itemdespawn_quick.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.itemdespawn_quick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "level",
			Parent = "server",
			FullName = "server.level",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.level ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.level = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "leveltransfer",
			Parent = "server",
			FullName = "server.leveltransfer",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.leveltransfer.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.leveltransfer = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "levelurl",
			Parent = "server",
			FullName = "server.levelurl",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.levelurl ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.levelurl = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listplayerreportcounts",
			Parent = "server",
			FullName = "server.listplayerreportcounts",
			ServerAdmin = true,
			Description = "List the amount of reports players on the server have received",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.listplayerreportcounts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listtoolcupboards",
			Parent = "server",
			FullName = "server.listtoolcupboards",
			ServerAdmin = true,
			Description = "Prints all the Tool Cupboards on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.listtoolcupboards(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "listvendingmachines",
			Parent = "server",
			FullName = "server.listvendingmachines",
			ServerAdmin = true,
			Description = "Prints all the vending machines on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.listvendingmachines(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logoimage",
			Parent = "server",
			FullName = "server.logoimage",
			ServerAdmin = true,
			Saved = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.logoimage ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.logoimage = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "long_distance_sounds",
			Parent = "server",
			FullName = "server.long_distance_sounds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.long_distance_sounds.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.long_distance_sounds = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lowprioritybuoyancyrange",
			Parent = "server",
			FullName = "server.lowprioritybuoyancyrange",
			ServerAdmin = true,
			Description = "If no players are in this range kayaks, boogie boards and inner tubes will switch to a cheaper buoyancy system",
			Variable = true,
			GetOveride = (() => ConVar.Server.lowPriorityBuoyancyRange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.lowPriorityBuoyancyRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mapenabled",
			Parent = "server",
			FullName = "server.mapenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Can players use the in-game map",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.mapenabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.mapenabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "max_explosive_protection",
			Parent = "server",
			FullName = "server.max_explosive_protection",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.max_explosive_protection.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.max_explosive_protection = str.ToFloat(0f);
			},
			Default = "0.75"
		},
		new ConsoleSystem.Command
		{
			Name = "max_sleeping_bags",
			Parent = "server",
			FullName = "server.max_sleeping_bags",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_sleeping_bags = ConVar.Server.max_sleeping_bags;
				if (max_sleeping_bags < -1 || max_sleeping_bags > 127)
				{
					return max_sleeping_bags.ToString();
				}
				return Memoized.IntToString.Get(max_sleeping_bags);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.max_sleeping_bags = str.ToInt(0);
			},
			Default = "15"
		},
		new ConsoleSystem.Command
		{
			Name = "maxclientinfosize",
			Parent = "server",
			FullName = "server.maxclientinfosize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxclientinfosize = ConVar.Server.maxclientinfosize;
				if (maxclientinfosize < -1 || maxclientinfosize > 127)
				{
					return maxclientinfosize.ToString();
				}
				return Memoized.IntToString.Get(maxclientinfosize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxclientinfosize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxconnectionsperip",
			Parent = "server",
			FullName = "server.maxconnectionsperip",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxconnectionsperip = ConVar.Server.maxconnectionsperip;
				if (maxconnectionsperip < -1 || maxconnectionsperip > 127)
				{
					return maxconnectionsperip.ToString();
				}
				return Memoized.IntToString.Get(maxconnectionsperip);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxconnectionsperip = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxdecryptqueuebytes",
			Parent = "server",
			FullName = "server.maxdecryptqueuebytes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxdecryptqueuebytes = ConVar.Server.maxdecryptqueuebytes;
				if (maxdecryptqueuebytes < -1 || maxdecryptqueuebytes > 127)
				{
					return maxdecryptqueuebytes.ToString();
				}
				return Memoized.IntToString.Get(maxdecryptqueuebytes);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxdecryptqueuebytes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxdecryptqueuelength",
			Parent = "server",
			FullName = "server.maxdecryptqueuelength",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxdecryptqueuelength = ConVar.Server.maxdecryptqueuelength;
				if (maxdecryptqueuelength < -1 || maxdecryptqueuelength > 127)
				{
					return maxdecryptqueuelength.ToString();
				}
				return Memoized.IntToString.Get(maxdecryptqueuelength);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxdecryptqueuelength = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxdecryptthreadwait",
			Parent = "server",
			FullName = "server.maxdecryptthreadwait",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxdecryptthreadwait = ConVar.Server.maxdecryptthreadwait;
				if (maxdecryptthreadwait < -1 || maxdecryptthreadwait > 127)
				{
					return maxdecryptthreadwait.ToString();
				}
				return Memoized.IntToString.Get(maxdecryptthreadwait);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxdecryptthreadwait = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxfoodspoiltimediffforitemstack",
			Parent = "server",
			FullName = "server.maxfoodspoiltimediffforitemstack",
			ServerAdmin = true,
			Description = "Maximum difference (in seconds) that two items with spoil timers can have and still be stackable",
			Variable = true,
			GetOveride = (() => ConVar.Server.maxFoodSpoilTimeDiffForItemStack.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxFoodSpoilTimeDiffForItemStack = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maximummapmarkers",
			Parent = "server",
			FullName = "server.maximummapmarkers",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How many markers each player can place",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maximumMapMarkers = ConVar.Server.maximumMapMarkers;
				if (maximumMapMarkers < -1 || maximumMapMarkers > 127)
				{
					return maximumMapMarkers.ToString();
				}
				return Memoized.IntToString.Get(maximumMapMarkers);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maximumMapMarkers = str.ToInt(0);
			},
			Default = "5"
		},
		new ConsoleSystem.Command
		{
			Name = "maximumpings",
			Parent = "server",
			FullName = "server.maximumpings",
			ServerAdmin = true,
			Saved = true,
			Description = "How many pings can be placed by each player",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maximumPings = ConVar.Server.maximumPings;
				if (maximumPings < -1 || maximumPings > 127)
				{
					return maximumPings.ToString();
				}
				return Memoized.IntToString.Get(maximumPings);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maximumPings = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxitemstacksmovedpertickindustrial",
			Parent = "server",
			FullName = "server.maxitemstacksmovedpertickindustrial",
			ServerAdmin = true,
			Saved = true,
			Description = "How many stacks a single conveyor can move in a single tick",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxItemStacksMovedPerTickIndustrial = ConVar.Server.maxItemStacksMovedPerTickIndustrial;
				if (maxItemStacksMovedPerTickIndustrial < -1 || maxItemStacksMovedPerTickIndustrial > 127)
				{
					return maxItemStacksMovedPerTickIndustrial.ToString();
				}
				return Memoized.IntToString.Get(maxItemStacksMovedPerTickIndustrial);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxItemStacksMovedPerTickIndustrial = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxmainthreadwait",
			Parent = "server",
			FullName = "server.maxmainthreadwait",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxmainthreadwait = ConVar.Server.maxmainthreadwait;
				if (maxmainthreadwait < -1 || maxmainthreadwait > 127)
				{
					return maxmainthreadwait.ToString();
				}
				return Memoized.IntToString.Get(maxmainthreadwait);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxmainthreadwait = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketsize_command",
			Parent = "server",
			FullName = "server.maxpacketsize_command",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketsize_command = ConVar.Server.maxpacketsize_command;
				if (maxpacketsize_command < -1 || maxpacketsize_command > 127)
				{
					return maxpacketsize_command.ToString();
				}
				return Memoized.IntToString.Get(maxpacketsize_command);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketsize_command = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketsize_globalentities",
			Parent = "server",
			FullName = "server.maxpacketsize_globalentities",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketsize_globalentities = ConVar.Server.maxpacketsize_globalentities;
				if (maxpacketsize_globalentities < -1 || maxpacketsize_globalentities > 127)
				{
					return maxpacketsize_globalentities.ToString();
				}
				return Memoized.IntToString.Get(maxpacketsize_globalentities);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketsize_globalentities = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketsize_globaltrees",
			Parent = "server",
			FullName = "server.maxpacketsize_globaltrees",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketsize_globaltrees = ConVar.Server.maxpacketsize_globaltrees;
				if (maxpacketsize_globaltrees < -1 || maxpacketsize_globaltrees > 127)
				{
					return maxpacketsize_globaltrees.ToString();
				}
				return Memoized.IntToString.Get(maxpacketsize_globaltrees);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketsize_globaltrees = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond",
			Parent = "server",
			FullName = "server.maxpacketspersecond",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond = ConVar.Server.maxpacketspersecond;
				if (maxpacketspersecond < -1 || maxpacketspersecond > 127)
				{
					return maxpacketspersecond.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_command",
			Parent = "server",
			FullName = "server.maxpacketspersecond_command",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_command = ConVar.Server.maxpacketspersecond_command;
				if (maxpacketspersecond_command < -1 || maxpacketspersecond_command > 127)
				{
					return maxpacketspersecond_command.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_command);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_command = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_rpc",
			Parent = "server",
			FullName = "server.maxpacketspersecond_rpc",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_rpc = ConVar.Server.maxpacketspersecond_rpc;
				if (maxpacketspersecond_rpc < -1 || maxpacketspersecond_rpc > 127)
				{
					return maxpacketspersecond_rpc.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_rpc);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_rpc = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_rpc_signal",
			Parent = "server",
			FullName = "server.maxpacketspersecond_rpc_signal",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_rpc_signal = ConVar.Server.maxpacketspersecond_rpc_signal;
				if (maxpacketspersecond_rpc_signal < -1 || maxpacketspersecond_rpc_signal > 127)
				{
					return maxpacketspersecond_rpc_signal.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_rpc_signal);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_rpc_signal = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_syncvar",
			Parent = "server",
			FullName = "server.maxpacketspersecond_syncvar",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_syncvar = ConVar.Server.maxpacketspersecond_syncvar;
				if (maxpacketspersecond_syncvar < -1 || maxpacketspersecond_syncvar > 127)
				{
					return maxpacketspersecond_syncvar.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_syncvar);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_syncvar = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_tick",
			Parent = "server",
			FullName = "server.maxpacketspersecond_tick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_tick = ConVar.Server.maxpacketspersecond_tick;
				if (maxpacketspersecond_tick < -1 || maxpacketspersecond_tick > 127)
				{
					return maxpacketspersecond_tick.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_tick);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_tick = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_voice",
			Parent = "server",
			FullName = "server.maxpacketspersecond_voice",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_voice = ConVar.Server.maxpacketspersecond_voice;
				if (maxpacketspersecond_voice < -1 || maxpacketspersecond_voice > 127)
				{
					return maxpacketspersecond_voice.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_voice);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_voice = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpacketspersecond_world",
			Parent = "server",
			FullName = "server.maxpacketspersecond_world",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxpacketspersecond_world = ConVar.Server.maxpacketspersecond_world;
				if (maxpacketspersecond_world < -1 || maxpacketspersecond_world > 127)
				{
					return maxpacketspersecond_world.ToString();
				}
				return Memoized.IntToString.Get(maxpacketspersecond_world);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxpacketspersecond_world = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxplayers",
			Parent = "server",
			FullName = "server.maxplayers",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxplayers = ConVar.Server.maxplayers;
				if (maxplayers < -1 || maxplayers > 127)
				{
					return maxplayers.ToString();
				}
				return Memoized.IntToString.Get(maxplayers);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxplayers = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxreadqueuebytes",
			Parent = "server",
			FullName = "server.maxreadqueuebytes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxreadqueuebytes = ConVar.Server.maxreadqueuebytes;
				if (maxreadqueuebytes < -1 || maxreadqueuebytes > 127)
				{
					return maxreadqueuebytes.ToString();
				}
				return Memoized.IntToString.Get(maxreadqueuebytes);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxreadqueuebytes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxreadqueuelength",
			Parent = "server",
			FullName = "server.maxreadqueuelength",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxreadqueuelength = ConVar.Server.maxreadqueuelength;
				if (maxreadqueuelength < -1 || maxreadqueuelength > 127)
				{
					return maxreadqueuelength.ToString();
				}
				return Memoized.IntToString.Get(maxreadqueuelength);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxreadqueuelength = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxreadthreadwait",
			Parent = "server",
			FullName = "server.maxreadthreadwait",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxreadthreadwait = ConVar.Server.maxreadthreadwait;
				if (maxreadthreadwait < -1 || maxreadthreadwait > 127)
				{
					return maxreadthreadwait.ToString();
				}
				return Memoized.IntToString.Get(maxreadthreadwait);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxreadthreadwait = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxreceivetime",
			Parent = "server",
			FullName = "server.maxreceivetime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxreceivetime = ConVar.Server.maxreceivetime;
				if (maxreceivetime < -1 || maxreceivetime > 127)
				{
					return maxreceivetime.ToString();
				}
				return Memoized.IntToString.Get(maxreceivetime);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxreceivetime = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxunack",
			Parent = "server",
			FullName = "server.maxunack",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxunack = ConVar.Server.maxunack;
				if (maxunack < -1 || maxunack > 127)
				{
					return maxunack.ToString();
				}
				return Memoized.IntToString.Get(maxunack);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxunack = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxwritequeuebytes",
			Parent = "server",
			FullName = "server.maxwritequeuebytes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxwritequeuebytes = ConVar.Server.maxwritequeuebytes;
				if (maxwritequeuebytes < -1 || maxwritequeuebytes > 127)
				{
					return maxwritequeuebytes.ToString();
				}
				return Memoized.IntToString.Get(maxwritequeuebytes);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxwritequeuebytes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxwritequeuelength",
			Parent = "server",
			FullName = "server.maxwritequeuelength",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxwritequeuelength = ConVar.Server.maxwritequeuelength;
				if (maxwritequeuelength < -1 || maxwritequeuelength > 127)
				{
					return maxwritequeuelength.ToString();
				}
				return Memoized.IntToString.Get(maxwritequeuelength);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxwritequeuelength = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxwritethreadwait",
			Parent = "server",
			FullName = "server.maxwritethreadwait",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxwritethreadwait = ConVar.Server.maxwritethreadwait;
				if (maxwritethreadwait < -1 || maxwritethreadwait > 127)
				{
					return maxwritethreadwait.ToString();
				}
				return Memoized.IntToString.Get(maxwritethreadwait);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.maxwritethreadwait = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "meleearmor",
			Parent = "server",
			FullName = "server.meleearmor",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.meleearmor.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.meleearmor = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "meleedamage",
			Parent = "server",
			FullName = "server.meleedamage",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.meleedamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.meleedamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "metabolismtick",
			Parent = "server",
			FullName = "server.metabolismtick",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.metabolismtick.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.metabolismtick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "modifiertickrate",
			Parent = "server",
			FullName = "server.modifiertickrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.modifierTickRate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.modifierTickRate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiation",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiation",
			ServerAdmin = true,
			Description = "Allows radiation to flood monuments to force puzzles to reset",
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiation = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationamount",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationamount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiationAmount.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiationAmount = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationmaxradiusincrease",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationmaxradiusincrease",
			ServerAdmin = true,
			Description = "Clamp radiation multiplier to this amount of meters, -1 = ignored",
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationoverride",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationoverride",
			ServerAdmin = true,
			Description = "Force enable radiation in monument puzzles to confirm they work",
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentpuzzleresetradiationoverride.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentpuzzleresetradiationoverride = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationplayeremptytime",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationplayeremptytime",
			ServerAdmin = true,
			Description = "How long does a monument puzzle need to be empty with full rads before it can reset",
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiationPlayerEmptyTime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiationPlayerEmptyTime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationpreresettime",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationpreresettime",
			ServerAdmin = true,
			Description = "How long before the reset happens do we start applying radiation",
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiationPreResetTime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiationPreResetTime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetradiationradiusmultiplier",
			Parent = "server",
			FullName = "server.monumentpuzzleresetradiationradiusmultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monumentpuzzleresetwarnings",
			Parent = "server",
			FullName = "server.monumentpuzzleresetwarnings",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.monumentPuzzleResetWarnings.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.monumentPuzzleResetWarnings = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "motd",
			Parent = "server",
			FullName = "server.motd",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.motd ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.motd = str;
			},
			Default = ""
		},
		new ConsoleSystem.Command
		{
			Name = "netcache",
			Parent = "server",
			FullName = "server.netcache",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.netcache.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.netcache = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "netcachesize",
			Parent = "server",
			FullName = "server.netcachesize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int netcachesize = ConVar.Server.netcachesize;
				if (netcachesize < -1 || netcachesize > 127)
				{
					return netcachesize.ToString();
				}
				return Memoized.IntToString.Get(netcachesize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.netcachesize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "netlog",
			Parent = "server",
			FullName = "server.netlog",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.netlog.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.netlog = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "netprotocol",
			Parent = "server",
			FullName = "server.netprotocol",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.netprotocol(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nonplanterdeathchancepertick",
			Parent = "server",
			FullName = "server.nonplanterdeathchancepertick",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.nonPlanterDeathChancePerTick.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.nonPlanterDeathChancePerTick = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "normalisedfoodspoiltimestackthreshold",
			Parent = "server",
			FullName = "server.normalisedfoodspoiltimestackthreshold",
			ServerAdmin = true,
			Description = "If two spoiled food items are both above this threshold then we will allow them to be stacked",
			Variable = true,
			GetOveride = (() => ConVar.Server.normalisedFoodSpoilTimeStackThreshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.normalisedFoodSpoilTimeStackThreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "npcammolootmultiplier",
			Parent = "server",
			FullName = "server.npcammolootmultiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "All ammo drops from NPC loot will be multiplied by this",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.npcAmmoLootMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.npcAmmoLootMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "official",
			Parent = "server",
			FullName = "server.official",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.official.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.official = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "oilrig_radiation_alarm_threshold",
			Parent = "server",
			FullName = "server.oilrig_radiation_alarm_threshold",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.oilrig_radiation_alarm_threshold.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.oilrig_radiation_alarm_threshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "oilrig_radiation_amount_scale",
			Parent = "server",
			FullName = "server.oilrig_radiation_amount_scale",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.oilrig_radiation_amount_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.oilrig_radiation_amount_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "oilrig_radiation_time_scale",
			Parent = "server",
			FullName = "server.oilrig_radiation_time_scale",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.oilrig_radiation_time_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.oilrig_radiation_time_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "optimalplanterqualitysaturation",
			Parent = "server",
			FullName = "server.optimalplanterqualitysaturation",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.optimalPlanterQualitySaturation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.optimalPlanterQualitySaturation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ovencookbudgetms",
			Parent = "server",
			FullName = "server.ovencookbudgetms",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.ovenCookBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.ovenCookBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "packetlog",
			Parent = "server",
			FullName = "server.packetlog",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.packetlog(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "packetlog_enabled",
			Parent = "server",
			FullName = "server.packetlog_enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.packetlog_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.packetlog_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "paintballoverallsdamage",
			Parent = "server",
			FullName = "server.paintballoverallsdamage",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to scale paintball damage when both the hit player and initiator player have paintball overalls on (see paintballstandarddamage for scaling standard paintball damage)",
			Variable = true,
			GetOveride = (() => ConVar.Server.paintballoverallsdamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.paintballoverallsdamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "paintballstandarddamage",
			Parent = "server",
			FullName = "server.paintballstandarddamage",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to scale standard paintball damage (see paintballoverallsdamage for scaling damage for when players have overalls on)",
			Variable = true,
			GetOveride = (() => ConVar.Server.paintballstandarddamage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.paintballstandarddamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "parachuterepacktime",
			Parent = "server",
			FullName = "server.parachuterepacktime",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How long it takes to pick up a used parachute in seconds",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.parachuteRepackTime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.parachuteRepackTime = str.ToFloat(0f);
			},
			Default = "8"
		},
		new ConsoleSystem.Command
		{
			Name = "pauseindustrialduringsave",
			Parent = "server",
			FullName = "server.pauseindustrialduringsave",
			ServerAdmin = true,
			Description = "Should indusrial be paused during autosaves",
			Variable = true,
			GetOveride = (() => ConVar.Server.pauseindustrialduringsave.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pauseindustrialduringsave = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pauseunlootedpuzzles",
			Parent = "server",
			FullName = "server.pauseunlootedpuzzles",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.pauseunlootedpuzzles.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pauseunlootedpuzzles = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ping_region_code_override",
			Parent = "server",
			FullName = "server.ping_region_code_override",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.ping_region_code_override ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.ping_region_code_override = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pingduration",
			Parent = "server",
			FullName = "server.pingduration",
			ServerAdmin = true,
			Saved = true,
			Description = "How long a ping should last",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.pingDuration.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pingDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "plantlightdetection",
			Parent = "server",
			FullName = "server.plantlightdetection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.plantlightdetection.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.plantlightdetection = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "planttick",
			Parent = "server",
			FullName = "server.planttick",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.planttick.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.planttick = str.ToFloat(0f);
			},
			Default = "60"
		},
		new ConsoleSystem.Command
		{
			Name = "planttickscale",
			Parent = "server",
			FullName = "server.planttickscale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.planttickscale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.planttickscale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_state_cache_count",
			Parent = "server",
			FullName = "server.player_state_cache_count",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.player_state_cache_count(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_state_cache_evictions",
			Parent = "server",
			FullName = "server.player_state_cache_evictions",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.player_state_cache_evictions(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_state_cache_size",
			Parent = "server",
			FullName = "server.player_state_cache_size",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int player_state_cache_size = ConVar.Server.player_state_cache_size;
				if (player_state_cache_size < -1 || player_state_cache_size > 127)
				{
					return player_state_cache_size.ToString();
				}
				return Memoized.IntToString.Get(player_state_cache_size);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.player_state_cache_size = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerlistpos",
			Parent = "server",
			FullName = "server.playerlistpos",
			ServerAdmin = true,
			Description = "Prints the position of all players on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.playerlistpos(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerserverfall",
			Parent = "server",
			FullName = "server.playerserverfall",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.playerserverfall.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.playerserverfall = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playertimeout",
			Parent = "server",
			FullName = "server.playertimeout",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int playertimeout = ConVar.Server.playertimeout;
				if (playertimeout < -1 || playertimeout > 127)
				{
					return playertimeout.ToString();
				}
				return Memoized.IntToString.Get(playertimeout);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.playertimeout = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "port",
			Parent = "server",
			FullName = "server.port",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int port = ConVar.Server.port;
				if (port < -1 || port > 127)
				{
					return port.ToString();
				}
				return Memoized.IntToString.Get(port);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.port = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "premium",
			Parent = "server",
			FullName = "server.premium",
			ServerAdmin = true,
			Description = "Require a premium status account to connect to this server",
			Variable = true,
			GetOveride = (() => ConVar.Server.premium.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.premium = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "premiumrecheckinterval",
			Parent = "server",
			FullName = "server.premiumrecheckinterval",
			ServerAdmin = true,
			Description = "How often to do premium status rechecks",
			Variable = true,
			GetOveride = (() => ConVar.Server.premiumRecheckInterval.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.premiumRecheckInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "premiumrecheckmaxbatchsize",
			Parent = "server",
			FullName = "server.premiumrecheckmaxbatchsize",
			ServerAdmin = true,
			Description = "Maximum number of players to recheck at a time",
			Variable = true,
			GetOveride = delegate()
			{
				int premiumRecheckMaxBatchSize = ConVar.Server.premiumRecheckMaxBatchSize;
				if (premiumRecheckMaxBatchSize < -1 || premiumRecheckMaxBatchSize > 127)
				{
					return premiumRecheckMaxBatchSize.ToString();
				}
				return Memoized.IntToString.Get(premiumRecheckMaxBatchSize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.premiumRecheckMaxBatchSize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "premiumrecheckminseconds",
			Parent = "server",
			FullName = "server.premiumrecheckminseconds",
			ServerAdmin = true,
			Description = "Minimum time to recheck premium status for already connected players (in seconds)",
			Variable = true,
			GetOveride = (() => ConVar.Server.premiumRecheckMinSeconds.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.premiumRecheckMinSeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "premiumverifyendpoint",
			Parent = "server",
			FullName = "server.premiumverifyendpoint",
			ServerAdmin = true,
			Description = "Endpoint to use to check if players have premium status",
			Variable = true,
			GetOveride = (() => ConVar.Server.premiumVerifyEndpoint ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.premiumVerifyEndpoint = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printdecryptqueue",
			Parent = "server",
			FullName = "server.printdecryptqueue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printdecryptqueue(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printeyes",
			Parent = "server",
			FullName = "server.printeyes",
			ServerAdmin = true,
			Description = "Print the current player eyes.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printeyes(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printpos",
			Parent = "server",
			FullName = "server.printpos",
			ServerAdmin = true,
			Description = "Print the current player position.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printpos(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printposcenter",
			Parent = "server",
			FullName = "server.printposcenter",
			ServerAdmin = true,
			Description = "Print the current player center position.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printposcenter(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printreadqueue",
			Parent = "server",
			FullName = "server.printreadqueue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printreadqueue(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printreportstoconsole",
			Parent = "server",
			FullName = "server.printreportstoconsole",
			ServerAdmin = true,
			Saved = true,
			Description = "Should F7 reports from players be printed to console",
			Variable = true,
			GetOveride = (() => ConVar.Server.printReportsToConsole.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.printReportsToConsole = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printrot",
			Parent = "server",
			FullName = "server.printrot",
			ServerAdmin = true,
			Description = "Print the current player rotation.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printrot(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printwipeid",
			Parent = "server",
			FullName = "server.printwipeid",
			ServerAdmin = true,
			Description = "Prints the current wipe id of the sav",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.printwipeid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printwritequeue",
			Parent = "server",
			FullName = "server.printwritequeue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.printwritequeue(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pve",
			Parent = "server",
			FullName = "server.pve",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.pve.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pve = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pvebulletdamagemultiplier",
			Parent = "server",
			FullName = "server.pvebulletdamagemultiplier",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.pveBulletDamageMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pveBulletDamageMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pvp_ttk_bullet",
			Parent = "server",
			FullName = "server.pvp_ttk_bullet",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to increase time to kill bullets in pvp globally, 2.0 = twice as long, 0.5 = half as long",
			Variable = true,
			GetOveride = (() => ConVar.Server.pvp_ttk_bullet.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pvp_ttk_bullet = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pvp_ttk_global",
			Parent = "server",
			FullName = "server.pvp_ttk_global",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to increase time to kill in pvp globally, 2.0 = twice as long, 0.5 = half as long",
			Variable = true,
			GetOveride = (() => ConVar.Server.pvp_ttk_global.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pvp_ttk_global = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pvp_ttk_melee",
			Parent = "server",
			FullName = "server.pvp_ttk_melee",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to increase time to kill with melee in pvp globally, 2.0 = twice as long, 0.5 = half as long",
			Variable = true,
			GetOveride = (() => ConVar.Server.pvp_ttk_melee.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pvp_ttk_melee = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pvpbulletdamagemultiplier",
			Parent = "server",
			FullName = "server.pvpbulletdamagemultiplier",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.pvpBulletDamageMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.pvpBulletDamageMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "queriespersecond",
			Parent = "server",
			FullName = "server.queriespersecond",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int queriesPerSecond = ConVar.Server.queriesPerSecond;
				if (queriesPerSecond < -1 || queriesPerSecond > 127)
				{
					return queriesPerSecond.ToString();
				}
				return Memoized.IntToString.Get(queriesPerSecond);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.queriesPerSecond = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "queryport",
			Parent = "server",
			FullName = "server.queryport",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int queryport = ConVar.Server.queryport;
				if (queryport < -1 || queryport > 127)
				{
					return queryport.ToString();
				}
				return Memoized.IntToString.Get(queryport);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.queryport = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "radiation",
			Parent = "server",
			FullName = "server.radiation",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.radiation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.radiation = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "readcfg",
			Parent = "server",
			FullName = "server.readcfg",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.readcfg(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rejoin_delay",
			Parent = "server",
			FullName = "server.rejoin_delay",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int rejoin_delay = ConVar.Server.rejoin_delay;
				if (rejoin_delay < -1 || rejoin_delay > 127)
				{
					return rejoin_delay.ToString();
				}
				return Memoized.IntToString.Get(rejoin_delay);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.rejoin_delay = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reportsserverendpoint",
			Parent = "server",
			FullName = "server.reportsserverendpoint",
			ServerAdmin = true,
			Saved = true,
			Description = "HTTP API endpoint for receiving F7 reports",
			Variable = true,
			GetOveride = (() => ConVar.Server.reportsServerEndpoint ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.reportsServerEndpoint = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reportsserverendpointkey",
			Parent = "server",
			FullName = "server.reportsserverendpointkey",
			ServerAdmin = true,
			Saved = true,
			Description = "If set, this key will be included with any reports sent via reportsServerEndpoint (for validation)",
			Variable = true,
			GetOveride = (() => ConVar.Server.reportsServerEndpointKey ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.reportsServerEndpointKey = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetrespawns",
			Parent = "server",
			FullName = "server.resetrespawns",
			ServerAdmin = true,
			Description = "Clear all static respawn points",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.resetrespawns(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetserveremoji",
			Parent = "server",
			FullName = "server.resetserveremoji",
			ServerAdmin = true,
			Description = "Rescans the serveremoji folder, note that clients will need to reconnect to get the latest emoji",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.ResetServerEmoji();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawnatdeathposition",
			Parent = "server",
			FullName = "server.respawnatdeathposition",
			ServerAdmin = true,
			Description = "If a player presses the respawn button, respawn at their death location (for trailer filming)",
			Variable = true,
			GetOveride = (() => ConVar.Server.respawnAtDeathPosition.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.respawnAtDeathPosition = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawnresetrange",
			Parent = "server",
			FullName = "server.respawnresetrange",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.respawnresetrange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.respawnresetrange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawntimeadditionbag",
			Parent = "server",
			FullName = "server.respawntimeadditionbag",
			ServerAdmin = true,
			Saved = true,
			Description = "Bags will increase their respawn time by this much",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.respawnTimeAdditionBag.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.respawnTimeAdditionBag = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawntimeadditionbed",
			Parent = "server",
			FullName = "server.respawntimeadditionbed",
			ServerAdmin = true,
			Saved = true,
			Description = "Beds will increase their respawn time by this much",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.respawnTimeAdditionBed.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.respawnTimeAdditionBed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawnwithloadout",
			Parent = "server",
			FullName = "server.respawnwithloadout",
			ServerAdmin = true,
			Description = "When a player respawns give them the loadout assigned to client.RespawnLoadout (created with inventory.saveloadout)",
			Variable = true,
			GetOveride = (() => ConVar.Server.respawnWithLoadout.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.respawnWithLoadout = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rewounddelay",
			Parent = "server",
			FullName = "server.rewounddelay",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.rewounddelay.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.rewounddelay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpclog",
			Parent = "server",
			FullName = "server.rpclog",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = ConVar.Server.rpclog(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpclog_enabled",
			Parent = "server",
			FullName = "server.rpclog_enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.rpclog_enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.rpclog_enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "salt",
			Parent = "server",
			FullName = "server.salt",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int salt = ConVar.Server.salt;
				if (salt < -1 || salt > 127)
				{
					return salt.ToString();
				}
				return Memoized.IntToString.Get(salt);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.salt = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "save",
			Parent = "server",
			FullName = "server.save",
			ServerAdmin = true,
			Description = "Force save the current game",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.save(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "savebackupcount",
			Parent = "server",
			FullName = "server.savebackupcount",
			ServerAdmin = true,
			Saved = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = delegate()
			{
				int saveBackupCount = ConVar.Server.saveBackupCount;
				if (saveBackupCount < -1 || saveBackupCount > 127)
				{
					return saveBackupCount.ToString();
				}
				return Memoized.IntToString.Get(saveBackupCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.saveBackupCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "savecachesize",
			Parent = "server",
			FullName = "server.savecachesize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int savecachesize = ConVar.Server.savecachesize;
				if (savecachesize < -1 || savecachesize > 127)
				{
					return savecachesize.ToString();
				}
				return Memoized.IntToString.Get(savecachesize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.savecachesize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "saveframebudget",
			Parent = "server",
			FullName = "server.saveframebudget",
			ServerAdmin = true,
			Description = "MS per frame to spend warming up entity save caches",
			Variable = true,
			GetOveride = delegate()
			{
				int saveframebudget = ConVar.Server.saveframebudget;
				if (saveframebudget < -1 || saveframebudget > 127)
				{
					return saveframebudget.ToString();
				}
				return Memoized.IntToString.Get(saveframebudget);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.saveframebudget = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "saveinterval",
			Parent = "server",
			FullName = "server.saveinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int saveinterval = ConVar.Server.saveinterval;
				if (saveinterval < -1 || saveinterval > 127)
				{
					return saveinterval.ToString();
				}
				return Memoized.IntToString.Get(saveinterval);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.saveinterval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "schematime",
			Parent = "server",
			FullName = "server.schematime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.schematime.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.schematime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "seed",
			Parent = "server",
			FullName = "server.seed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int seed = ConVar.Server.seed;
				if (seed < -1 || seed > 127)
				{
					return seed.ToString();
				}
				return Memoized.IntToString.Get(seed);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.seed = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sendnetworkupdate",
			Parent = "server",
			FullName = "server.sendnetworkupdate",
			ServerAdmin = true,
			Description = "Send network update for all players",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.sendnetworkupdate(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_id",
			Parent = "server",
			FullName = "server.server_id",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.server_id ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.server_id = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setshowholstereditems",
			Parent = "server",
			FullName = "server.setshowholstereditems",
			ServerAdmin = true,
			Description = "Show holstered items on player bodies",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.setshowholstereditems(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "showholstereditems",
			Parent = "server",
			FullName = "server.showholstereditems",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.showHolsteredItems.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.showHolsteredItems = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "skipdeathscreenfade",
			Parent = "server",
			FullName = "server.skipdeathscreenfade",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Skip death screen fade",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.skipDeathScreenFade.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.skipDeathScreenFade = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "snapshot",
			Parent = "server",
			FullName = "server.snapshot",
			ServerAdmin = true,
			Description = "This sends a snapshot of all the entities in the client's pvs. This is mostly redundant, but we request this when the client starts recording a demo.. so they get all the information.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.snapshot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "snapshottaskbatchcount",
			Parent = "server",
			FullName = "server.snapshottaskbatchcount",
			ServerAdmin = true,
			Description = "UsePlayerUpdateJobs 2 related - how many snapshot messages to batch into 1 task",
			Variable = true,
			GetOveride = delegate()
			{
				int snapshotTaskBatchCount = ConVar.Server.SnapshotTaskBatchCount;
				if (snapshotTaskBatchCount < -1 || snapshotTaskBatchCount > 127)
				{
					return snapshotTaskBatchCount.ToString();
				}
				return Memoized.IntToString.Get(snapshotTaskBatchCount);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.SnapshotTaskBatchCount = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnvinetrees",
			Parent = "server",
			FullName = "server.spawnvinetrees",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.spawnVineTrees.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.spawnVineTrees = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sprinklereyeheightoffset",
			Parent = "server",
			FullName = "server.sprinklereyeheightoffset",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.sprinklerEyeHeightOffset.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.sprinklerEyeHeightOffset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sprinklerradius",
			Parent = "server",
			FullName = "server.sprinklerradius",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.sprinklerRadius.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.sprinklerRadius = str.ToFloat(0f);
			},
			Default = "3"
		},
		new ConsoleSystem.Command
		{
			Name = "stability",
			Parent = "server",
			FullName = "server.stability",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.stability.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.stability = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "start",
			Parent = "server",
			FullName = "server.start",
			ServerAdmin = true,
			Description = "Starts a server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.start(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "statbackup",
			Parent = "server",
			FullName = "server.statbackup",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.statBackup.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.statBackup = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stats",
			Parent = "server",
			FullName = "server.stats",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.stats.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.stats = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stop",
			Parent = "server",
			FullName = "server.stop",
			ServerAdmin = true,
			Description = "Stops a server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.stop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "strictauth_eac",
			Parent = "server",
			FullName = "server.strictauth_eac",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.strictauth_eac.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.strictauth_eac = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "strictauth_steam",
			Parent = "server",
			FullName = "server.strictauth_steam",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.strictauth_steam.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.strictauth_steam = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tags",
			Parent = "server",
			FullName = "server.tags",
			ServerAdmin = true,
			Saved = true,
			Description = "Comma-separated server browser tag values (see wiki)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.tags ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.tags = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickrate",
			Parent = "server",
			FullName = "server.tickrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int tickrate = ConVar.Server.tickrate;
				if (tickrate < -1 || tickrate > 127)
				{
					return tickrate.ToString();
				}
				return Memoized.IntToString.Get(tickrate);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.tickrate = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tutorialenabled",
			Parent = "server",
			FullName = "server.tutorialenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "Controls whether the tutorial is enabled on this server",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.tutorialEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.tutorialEnabled = str.ToBool();
			},
			Default = "false"
		},
		new ConsoleSystem.Command
		{
			Name = "unlockrespawns",
			Parent = "server",
			FullName = "server.unlockrespawns",
			ServerAdmin = true,
			Description = "Unlock all static respawn points",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.unlockrespawns(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatebatch",
			Parent = "server",
			FullName = "server.updatebatch",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int updatebatch = ConVar.Server.updatebatch;
				if (updatebatch < -1 || updatebatch > 127)
				{
					return updatebatch.ToString();
				}
				return Memoized.IntToString.Get(updatebatch);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.updatebatch = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatebatchspawn",
			Parent = "server",
			FullName = "server.updatebatchspawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int updatebatchspawn = ConVar.Server.updatebatchspawn;
				if (updatebatchspawn < -1 || updatebatchspawn > 127)
				{
					return updatebatchspawn.ToString();
				}
				return Memoized.IntToString.Get(updatebatchspawn);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.updatebatchspawn = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "url",
			Parent = "server",
			FullName = "server.url",
			ServerAdmin = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.url ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.Server.url = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "uselegacysprinklerloadprocess",
			Parent = "server",
			FullName = "server.uselegacysprinklerloadprocess",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.useLegacySprinklerLoadProcess.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.useLegacySprinklerLoadProcess = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "uselegacyworkbenchinteraction",
			Parent = "server",
			FullName = "server.uselegacyworkbenchinteraction",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Opens a loot panel when interacting with a workbench instead of going straight into the tech tree. Designed for backwards compatibility with mods.",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.useLegacyWorkbenchInteraction.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.useLegacyWorkbenchInteraction = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "useminimumplantcondition",
			Parent = "server",
			FullName = "server.useminimumplantcondition",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.useMinimumPlantCondition.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.useMinimumPlantCondition = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "useplayerupdatejobs",
			Parent = "server",
			FullName = "server.useplayerupdatejobs",
			ServerAdmin = true,
			Description = "Player Update parallelism mode. 0 - serial(def); 1 - burst jobs; 2 - 1 + managed tasks",
			Variable = true,
			GetOveride = delegate()
			{
				int usePlayerUpdateJobs = ConVar.Server.UsePlayerUpdateJobs;
				if (usePlayerUpdateJobs < -1 || usePlayerUpdateJobs > 127)
				{
					return usePlayerUpdateJobs.ToString();
				}
				return Memoized.IntToString.Get(usePlayerUpdateJobs);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.UsePlayerUpdateJobs = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "watercontainersleavewaterbehind",
			Parent = "server",
			FullName = "server.watercontainersleavewaterbehind",
			ServerAdmin = true,
			Saved = true,
			Description = "When transferring water, should containers keep 1 water behind. Enabling this should help performance if water IO is causing performance loss",
			Variable = true,
			GetOveride = (() => ConVar.Server.waterContainersLeaveWaterBehind.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.waterContainersLeaveWaterBehind = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "waterwellnpcsalesrefreshfrequency",
			Parent = "server",
			FullName = "server.waterwellnpcsalesrefreshfrequency",
			ServerAdmin = true,
			Description = "How often (in hours) the water well NPC's update their sell orders",
			Variable = true,
			GetOveride = (() => ConVar.Server.waterWellNpcSalesRefreshFrequency.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.waterWellNpcSalesRefreshFrequency = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "workbenchtaxrate1",
			Parent = "server",
			FullName = "server.workbenchtaxrate1",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How much of a tax to apply to tech unlocks at a level 1 workbench. 10 = additional 10% scrap cost",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.workbenchTaxRate1.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.workbenchTaxRate1 = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "workbenchtaxrate2",
			Parent = "server",
			FullName = "server.workbenchtaxrate2",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How much of a tax to apply to tech unlocks at a level 2 workbench. 10 = additional 10% scrap cost",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.workbenchTaxRate2.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.workbenchTaxRate2 = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "workbenchtaxrate3",
			Parent = "server",
			FullName = "server.workbenchtaxrate3",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Description = "How much of a tax to apply to tech unlocks at a level 3 workbench. 10 = additional 10% scrap cost",
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Server.workbenchTaxRate3.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.workbenchTaxRate3 = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "worldsize",
			Parent = "server",
			FullName = "server.worldsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int worldsize = ConVar.Server.worldsize;
				if (worldsize < -1 || worldsize > 127)
				{
					return worldsize.ToString();
				}
				return Memoized.IntToString.Get(worldsize);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Server.worldsize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "woundedmaxfoodandwaterbonus",
			Parent = "server",
			FullName = "server.woundedmaxfoodandwaterbonus",
			ServerAdmin = true,
			Saved = true,
			Description = "Maximum percent chance added to base wounded/incapacitated recovery chance, based on the player's food and water level",
			Variable = true,
			GetOveride = (() => ConVar.Server.woundedmaxfoodandwaterbonus.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.woundedmaxfoodandwaterbonus = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "woundedrecoverchance",
			Parent = "server",
			FullName = "server.woundedrecoverchance",
			ServerAdmin = true,
			Saved = true,
			Description = "Base chance of recovery after crawling wounded state",
			Variable = true,
			GetOveride = (() => ConVar.Server.woundedrecoverchance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.woundedrecoverchance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "woundingenabled",
			Parent = "server",
			FullName = "server.woundingenabled",
			ServerAdmin = true,
			Saved = true,
			Description = "Can players be wounded after receiving fatal damage",
			Variable = true,
			GetOveride = (() => ConVar.Server.woundingenabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Server.woundingenabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "writecfg",
			Parent = "server",
			FullName = "server.writecfg",
			ServerAdmin = true,
			Description = "Writes config files",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Server.writecfg(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cargoshipdockingtest",
			Parent = "spawn",
			FullName = "spawn.cargoshipdockingtest",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.cargoshipdockingtest(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cargoshipevent",
			Parent = "spawn",
			FullName = "spawn.cargoshipevent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.cargoshipevent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ch47event",
			Parent = "spawn",
			FullName = "spawn.ch47event",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.ch47event(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delete_all_populations",
			Parent = "spawn",
			FullName = "spawn.delete_all_populations",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.delete_all_populations(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "delete_populations",
			Parent = "spawn",
			FullName = "spawn.delete_populations",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.delete_populations(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dump_map",
			Parent = "spawn",
			FullName = "spawn.dump_map",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.dump_map(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fill_groups",
			Parent = "spawn",
			FullName = "spawn.fill_groups",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.fill_groups(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fill_individuals",
			Parent = "spawn",
			FullName = "spawn.fill_individuals",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.fill_individuals(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fill_populations",
			Parent = "spawn",
			FullName = "spawn.fill_populations",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.fill_populations(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "loot_population_test",
			Parent = "spawn",
			FullName = "spawn.loot_population_test",
			ServerAdmin = true,
			Description = "If set the loot spawn system will consider this the player count, not the actual player count. Useful for testing",
			Variable = true,
			GetOveride = delegate()
			{
				int loot_population_test = ConVar.Spawn.loot_population_test;
				if (loot_population_test < -1 || loot_population_test > 127)
				{
					return loot_population_test.ToString();
				}
				return Memoized.IntToString.Get(loot_population_test);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.loot_population_test = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_density",
			Parent = "spawn",
			FullName = "spawn.max_density",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.max_density.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.max_density = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_rate",
			Parent = "spawn",
			FullName = "spawn.max_rate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.max_rate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.max_rate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "min_density",
			Parent = "spawn",
			FullName = "spawn.min_density",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.min_density.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.min_density = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "min_rate",
			Parent = "spawn",
			FullName = "spawn.min_rate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.min_rate.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.min_rate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_base",
			Parent = "spawn",
			FullName = "spawn.player_base",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.player_base.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.player_base = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_scale",
			Parent = "spawn",
			FullName = "spawn.player_scale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.player_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.player_scale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population_cap_rate",
			Parent = "spawn",
			FullName = "spawn.population_cap_rate",
			ServerAdmin = true,
			Description = "When scaling loot respawn rates by population, this will be considered the 'max' population, preventing loot speeding up if player counts are above this",
			Variable = true,
			GetOveride = delegate()
			{
				int population_cap_rate = ConVar.Spawn.population_cap_rate;
				if (population_cap_rate < -1 || population_cap_rate > 127)
				{
					return population_cap_rate.ToString();
				}
				return Memoized.IntToString.Get(population_cap_rate);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.population_cap_rate = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "report",
			Parent = "spawn",
			FullName = "spawn.report",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.report(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn_groups",
			Parent = "spawn",
			FullName = "spawn.respawn_groups",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.respawn_groups.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.respawn_groups = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn_individuals",
			Parent = "spawn",
			FullName = "spawn.respawn_individuals",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.respawn_individuals.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.respawn_individuals = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "respawn_populations",
			Parent = "spawn",
			FullName = "spawn.respawn_populations",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.respawn_populations.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.respawn_populations = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "scalars",
			Parent = "spawn",
			FullName = "spawn.scalars",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.scalars(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "simulate_loot",
			Parent = "spawn",
			FullName = "spawn.simulate_loot",
			ServerAdmin = true,
			Description = "<iterations> - Simulates a number of iterations on the closest loot container and sums up the items spawned",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.simulate_loot(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "svshielddummy",
			Parent = "spawn",
			FullName = "spawn.svshielddummy",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Spawn.svShieldDummy(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_individuals",
			Parent = "spawn",
			FullName = "spawn.tick_individuals",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.tick_individuals.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.tick_individuals = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_populations",
			Parent = "spawn",
			FullName = "spawn.tick_populations",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Spawn.tick_populations.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Spawn.tick_populations = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "accuracy",
			Parent = "stability",
			FullName = "stability.accuracy",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.accuracy.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.accuracy = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "collapse",
			Parent = "stability",
			FullName = "stability.collapse",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.collapse.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.collapse = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log_ground_missing_death",
			Parent = "stability",
			FullName = "stability.log_ground_missing_death",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.log_ground_missing_death.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.log_ground_missing_death = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log_stability_death",
			Parent = "stability",
			FullName = "stability.log_stability_death",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.log_stability_death.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.log_stability_death = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log_stability_updates",
			Parent = "stability",
			FullName = "stability.log_stability_updates",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.log_stability_updates.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.log_stability_updates = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refresh_stability",
			Parent = "stability",
			FullName = "stability.refresh_stability",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Stability.refresh_stability(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stabilityqueue",
			Parent = "stability",
			FullName = "stability.stabilityqueue",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.stabilityqueue.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.stabilityqueue = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "strikes",
			Parent = "stability",
			FullName = "stability.strikes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int strikes = ConVar.Stability.strikes;
				if (strikes < -1 || strikes > 127)
				{
					return strikes.ToString();
				}
				return Memoized.IntToString.Get(strikes);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Stability.strikes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "surroundingsqueue",
			Parent = "stability",
			FullName = "stability.surroundingsqueue",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Stability.surroundingsqueue.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Stability.surroundingsqueue = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "verbose",
			Parent = "stability",
			FullName = "stability.verbose",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int verbose = ConVar.Stability.verbose;
				if (verbose < -1 || verbose > 127)
				{
					return verbose.ToString();
				}
				return Memoized.IntToString.Get(verbose);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Stability.verbose = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_allow_steam_nicknames",
			Parent = "steam",
			FullName = "steam.server_allow_steam_nicknames",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => ConVar.Steam.server_allow_steam_nicknames.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Steam.server_allow_steam_nicknames = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "call",
			Parent = "supply",
			FullName = "supply.call",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Supply.call(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drop",
			Parent = "supply",
			FullName = "supply.drop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Supply.drop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cpu_affinity",
			Parent = "system",
			FullName = "system.cpu_affinity",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.SystemCommands.cpu_affinity(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cpu_priority",
			Parent = "system",
			FullName = "system.cpu_priority",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.SystemCommands.cpu_priority(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cl_maxstepsperframe",
			Parent = "time",
			FullName = "time.cl_maxstepsperframe",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "The maximum amount physics ticks per frame on clients. If things are taking too long, time slows down",
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int cl_maxstepsperframe = ConVar.Time.cl_maxstepsperframe;
				if (cl_maxstepsperframe < -1 || cl_maxstepsperframe > 127)
				{
					return cl_maxstepsperframe.ToString();
				}
				return Memoized.IntToString.Get(cl_maxstepsperframe);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Time.cl_maxstepsperframe = str.ToInt(0);
			},
			Default = "2"
		},
		new ConsoleSystem.Command
		{
			Name = "cl_steps",
			Parent = "time",
			FullName = "time.cl_steps",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "Desired physics ticks per second on clients",
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int cl_steps = ConVar.Time.cl_steps;
				if (cl_steps < -1 || cl_steps > 127)
				{
					return cl_steps.ToString();
				}
				return Memoized.IntToString.Get(cl_steps);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Time.cl_steps = str.ToInt(0);
			},
			Default = "32"
		},
		new ConsoleSystem.Command
		{
			Name = "missiontimerscale",
			Parent = "time",
			FullName = "time.missiontimerscale",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Time.missiontimerscale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Time.missiontimerscale = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "pausewhileloading",
			Parent = "time",
			FullName = "time.pausewhileloading",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Time.pausewhileloading.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Time.pausewhileloading = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sv_maxstepsperframe",
			Parent = "time",
			FullName = "time.sv_maxstepsperframe",
			ServerAdmin = true,
			Description = "The maximum amount physics ticks per frame on the server. If things are taking too long, time slows down",
			Variable = true,
			GetOveride = delegate()
			{
				int sv_maxstepsperframe = ConVar.Time.sv_maxstepsperframe;
				if (sv_maxstepsperframe < -1 || sv_maxstepsperframe > 127)
				{
					return sv_maxstepsperframe.ToString();
				}
				return Memoized.IntToString.Get(sv_maxstepsperframe);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Time.sv_maxstepsperframe = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sv_steps",
			Parent = "time",
			FullName = "time.sv_steps",
			ServerAdmin = true,
			Description = "Desired physics ticks per second on the server",
			Variable = true,
			GetOveride = delegate()
			{
				int sv_steps = ConVar.Time.sv_steps;
				if (sv_steps < -1 || sv_steps > 127)
				{
					return sv_steps.ToString();
				}
				return Memoized.IntToString.Get(sv_steps);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Time.sv_steps = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "timescale",
			Parent = "time",
			FullName = "time.timescale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Time.timescale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Time.timescale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "global_broadcast",
			Parent = "tree",
			FullName = "tree.global_broadcast",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Tree.global_broadcast.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Tree.global_broadcast = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "simplified_collider",
			Parent = "tree",
			FullName = "tree.simplified_collider",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Tree.simplified_collider.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Tree.simplified_collider = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autohover",
			Parent = "vehicle",
			FullName = "vehicle.autohover",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.autohover(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "boat_corpse_seconds",
			Parent = "vehicle",
			FullName = "vehicle.boat_corpse_seconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.vehicle.boat_corpse_seconds.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.boat_corpse_seconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "boatdriftinfo",
			Parent = "vehicle",
			FullName = "vehicle.boatdriftinfo",
			ServerAdmin = true,
			Description = "Print out boat drift status for all boats",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.boatdriftinfo(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "carwrecks",
			Parent = "vehicle",
			FullName = "vehicle.carwrecks",
			ServerAdmin = true,
			Description = "Determines whether modular cars turn into wrecks when destroyed, or just immediately gib. Default: true",
			Variable = true,
			GetOveride = (() => ConVar.vehicle.carwrecks.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.carwrecks = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cinematictrains",
			Parent = "vehicle",
			FullName = "vehicle.cinematictrains",
			ServerAdmin = true,
			Description = "If true, trains always explode when destroyed, and hitting a barrier always destroys the train immediately. Default: false",
			Variable = true,
			GetOveride = (() => ConVar.vehicle.cinematictrains.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.cinematictrains = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepseaportal_boundary_force_start_distance",
			Parent = "vehicle",
			FullName = "vehicle.deepseaportal_boundary_force_start_distance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.vehicle.deepseaportal_boundary_force_start_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.deepseaportal_boundary_force_start_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disable_wheels_when_sleeping",
			Parent = "vehicle",
			FullName = "vehicle.disable_wheels_when_sleeping",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.vehicle.disable_wheels_when_sleeping.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.disable_wheels_when_sleeping = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fixcars",
			Parent = "vehicle",
			FullName = "vehicle.fixcars",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.fixcars(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killboats",
			Parent = "vehicle",
			FullName = "vehicle.killboats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killboats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killcars",
			Parent = "vehicle",
			FullName = "vehicle.killcars",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killcars(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killdrones",
			Parent = "vehicle",
			FullName = "vehicle.killdrones",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killdrones(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killminis",
			Parent = "vehicle",
			FullName = "vehicle.killminis",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killminis(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killmotorbikes",
			Parent = "vehicle",
			FullName = "vehicle.killmotorbikes",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killmotorbikes(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killpushbikes",
			Parent = "vehicle",
			FullName = "vehicle.killpushbikes",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killpushbikes(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killscraphelis",
			Parent = "vehicle",
			FullName = "vehicle.killscraphelis",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killscraphelis(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killtrains",
			Parent = "vehicle",
			FullName = "vehicle.killtrains",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.killtrains(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stop_all_trains",
			Parent = "vehicle",
			FullName = "vehicle.stop_all_trains",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.stop_all_trains(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "swapseats",
			Parent = "vehicle",
			FullName = "vehicle.swapseats",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.swapseats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "swaptoseat",
			Parent = "vehicle",
			FullName = "vehicle.swaptoseat",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.vehicle.swaptoseat(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "trainskeeprunning",
			Parent = "vehicle",
			FullName = "vehicle.trainskeeprunning",
			ServerAdmin = true,
			Description = "Determines whether trains stop automatically when there's no-one on them. Default: false",
			Variable = true,
			GetOveride = (() => ConVar.vehicle.trainskeeprunning.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.trainskeeprunning = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "vehiclesdroploot",
			Parent = "vehicle",
			FullName = "vehicle.vehiclesdroploot",
			ServerAdmin = true,
			Description = "Determines whether vehicles drop storage items when destroyed. Default: true",
			Variable = true,
			GetOveride = (() => ConVar.vehicle.vehiclesdroploot.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.vehiclesdroploot = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "world_boundary_force_offset",
			Parent = "vehicle",
			FullName = "vehicle.world_boundary_force_offset",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.vehicle.world_boundary_force_offset.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.world_boundary_force_offset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "world_boundary_force_start_distance",
			Parent = "vehicle",
			FullName = "vehicle.world_boundary_force_start_distance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.vehicle.world_boundary_force_start_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.vehicle.world_boundary_force_start_distance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "attack",
			Parent = "vis",
			FullName = "vis.attack",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.attack.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.attack = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "damage",
			Parent = "vis",
			FullName = "vis.damage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.damage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.damage = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hitboxes",
			Parent = "vis",
			FullName = "vis.hitboxes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.hitboxes.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.hitboxes = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lineofsight",
			Parent = "vis",
			FullName = "vis.lineofsight",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.lineofsight.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.lineofsight = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "protection",
			Parent = "vis",
			FullName = "vis.protection",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.protection.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.protection = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sense",
			Parent = "vis",
			FullName = "vis.sense",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.sense.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.sense = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "triggers",
			Parent = "vis",
			FullName = "vis.triggers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.triggers.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.triggers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "weakspots",
			Parent = "vis",
			FullName = "vis.weakspots",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Vis.weakspots.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Vis.weakspots = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglevoicerangeboost",
			Parent = "voice",
			FullName = "voice.togglevoicerangeboost",
			ServerAdmin = true,
			Description = "Enabled/disables voice range boost for a player eg. ToggleVoiceRangeBoost sam 1",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Voice.ToggleVoiceRangeBoost(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "voicerangeboostamount",
			Parent = "voice",
			FullName = "voice.voicerangeboostamount",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Voice.voiceRangeBoostAmount.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Voice.voiceRangeBoostAmount = str.ToFloat(0f);
			},
			Default = "50"
		},
		new ConsoleSystem.Command
		{
			Name = "ambient_light_multiplier",
			Parent = "weather",
			FullName = "weather.ambient_light_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.ambient_light_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.ambient_light_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arctic_fog_ambient_intensity_mult",
			Parent = "weather",
			FullName = "weather.arctic_fog_ambient_intensity_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arctic_fog_ambient_intensity_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arctic_fog_ambient_intensity_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arctic_fog_light_boost_mult",
			Parent = "weather",
			FullName = "weather.arctic_fog_light_boost_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arctic_fog_light_boost_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arctic_fog_light_boost_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arctic_fog_ramp_end",
			Parent = "weather",
			FullName = "weather.arctic_fog_ramp_end",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arctic_fog_ramp_end.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arctic_fog_ramp_end = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arctic_fog_ramp_start",
			Parent = "weather",
			FullName = "weather.arctic_fog_ramp_start",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arctic_fog_ramp_start.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arctic_fog_ramp_start = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arid_fog_ambient_intensity_mult",
			Parent = "weather",
			FullName = "weather.arid_fog_ambient_intensity_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arid_fog_ambient_intensity_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arid_fog_ambient_intensity_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arid_fog_light_boost_mult",
			Parent = "weather",
			FullName = "weather.arid_fog_light_boost_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arid_fog_light_boost_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arid_fog_light_boost_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arid_fog_ramp_end",
			Parent = "weather",
			FullName = "weather.arid_fog_ramp_end",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arid_fog_ramp_end.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arid_fog_ramp_end = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "arid_fog_ramp_start",
			Parent = "weather",
			FullName = "weather.arid_fog_ramp_start",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.arid_fog_ramp_start.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.arid_fog_ramp_start = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_brightness",
			Parent = "weather",
			FullName = "weather.atmosphere_brightness",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_brightness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_brightness = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_contrast",
			Parent = "weather",
			FullName = "weather.atmosphere_contrast",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_contrast.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_contrast = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_directionality",
			Parent = "weather",
			FullName = "weather.atmosphere_directionality",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_directionality.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_directionality = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_fog_height_falloff",
			Parent = "weather",
			FullName = "weather.atmosphere_fog_height_falloff",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_fog_height_falloff.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_fog_height_falloff = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_fog_ramp_end_distance",
			Parent = "weather",
			FullName = "weather.atmosphere_fog_ramp_end_distance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_fog_ramp_end_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_fog_ramp_end_distance = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_fog_ramp_start_distance",
			Parent = "weather",
			FullName = "weather.atmosphere_fog_ramp_start_distance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_fog_ramp_start_distance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_fog_ramp_start_distance = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_mie",
			Parent = "weather",
			FullName = "weather.atmosphere_mie",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_mie.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_mie = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "atmosphere_rayleigh",
			Parent = "weather",
			FullName = "weather.atmosphere_rayleigh",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.atmosphere_rayleigh.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.atmosphere_rayleigh = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "biome_fog_ambient_saturation_mult",
			Parent = "weather",
			FullName = "weather.biome_fog_ambient_saturation_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.biome_fog_ambient_saturation_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.biome_fog_ambient_saturation_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "biome_fog_distance_curve",
			Parent = "weather",
			FullName = "weather.biome_fog_distance_curve",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.biome_fog_distance_curve.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.biome_fog_distance_curve = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "clear_chance",
			Parent = "weather",
			FullName = "weather.clear_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.clear_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.clear_chance = str.ToFloat(0f);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_attenuation",
			Parent = "weather",
			FullName = "weather.cloud_attenuation",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_attenuation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_attenuation = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_brightness",
			Parent = "weather",
			FullName = "weather.cloud_brightness",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_brightness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_brightness = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_coloring",
			Parent = "weather",
			FullName = "weather.cloud_coloring",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_coloring.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_coloring = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_config",
			Parent = "weather",
			FullName = "weather.cloud_config",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int cloud_config = ConVar.Weather.cloud_config;
				if (cloud_config < -1 || cloud_config > 127)
				{
					return cloud_config.ToString();
				}
				return Memoized.IntToString.Get(cloud_config);
			},
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_config = str.ToInt(0);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_coverage",
			Parent = "weather",
			FullName = "weather.cloud_coverage",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_coverage.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_coverage = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_opacity",
			Parent = "weather",
			FullName = "weather.cloud_opacity",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_opacity.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_opacity = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_saturation",
			Parent = "weather",
			FullName = "weather.cloud_saturation",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_saturation.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_saturation = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_scattering",
			Parent = "weather",
			FullName = "weather.cloud_scattering",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_scattering.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_scattering = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_sharpness",
			Parent = "weather",
			FullName = "weather.cloud_sharpness",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_sharpness.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_sharpness = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "cloud_size",
			Parent = "weather",
			FullName = "weather.cloud_size",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.cloud_size.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.cloud_size = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "directional_light_multiplier",
			Parent = "weather",
			FullName = "weather.directional_light_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.directional_light_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.directional_light_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "dust_chance",
			Parent = "weather",
			FullName = "weather.dust_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.dust_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.dust_chance = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "fog",
			Parent = "weather",
			FullName = "weather.fog",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.fog.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.fog = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "fog_chance",
			Parent = "weather",
			FullName = "weather.fog_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.fog_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.fog_chance = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "fog_multiplier",
			Parent = "weather",
			FullName = "weather.fog_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.fog_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.fog_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "jungle_fog_ambient_intensity_mult",
			Parent = "weather",
			FullName = "weather.jungle_fog_ambient_intensity_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.jungle_fog_ambient_intensity_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.jungle_fog_ambient_intensity_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "jungle_fog_light_boost_mult",
			Parent = "weather",
			FullName = "weather.jungle_fog_light_boost_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.jungle_fog_light_boost_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.jungle_fog_light_boost_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "jungle_fog_ramp_end",
			Parent = "weather",
			FullName = "weather.jungle_fog_ramp_end",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.jungle_fog_ramp_end.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.jungle_fog_ramp_end = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "jungle_fog_ramp_start",
			Parent = "weather",
			FullName = "weather.jungle_fog_ramp_start",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.jungle_fog_ramp_start.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.jungle_fog_ramp_start = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "list_cloud_configs",
			Parent = "weather",
			FullName = "weather.list_cloud_configs",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.list_cloud_configs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "load",
			Parent = "weather",
			FullName = "weather.load",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.load(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "load_cloud_config",
			Parent = "weather",
			FullName = "weather.load_cloud_config",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.load_cloud_config(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "moon_mesh_brightness_multiplier",
			Parent = "weather",
			FullName = "weather.moon_mesh_brightness_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.moon_mesh_brightness_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.moon_mesh_brightness_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "ocean_scale",
			Parent = "weather",
			FullName = "weather.ocean_scale",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.ocean_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.ocean_scale = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "ocean_time",
			Parent = "weather",
			FullName = "weather.ocean_time",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.ocean_time.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.ocean_time = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "overcast_chance",
			Parent = "weather",
			FullName = "weather.overcast_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.overcast_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.overcast_chance = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "rain",
			Parent = "weather",
			FullName = "weather.rain",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.rain.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.rain = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "rain_chance",
			Parent = "weather",
			FullName = "weather.rain_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.rain_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.rain_chance = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "rainbow",
			Parent = "weather",
			FullName = "weather.rainbow",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.rainbow.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.rainbow = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "reflection_multiplier",
			Parent = "weather",
			FullName = "weather.reflection_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.reflection_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.reflection_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "report",
			Parent = "weather",
			FullName = "weather.report",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.report(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reset",
			Parent = "weather",
			FullName = "weather.reset",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.reset(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reset_cloud_config",
			Parent = "weather",
			FullName = "weather.reset_cloud_config",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Weather.reset_cloud_config(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "storm_chance",
			Parent = "weather",
			FullName = "weather.storm_chance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.storm_chance.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.storm_chance = str.ToFloat(0f);
			},
			Default = "0"
		},
		new ConsoleSystem.Command
		{
			Name = "sun_mesh_brightness_multiplier",
			Parent = "weather",
			FullName = "weather.sun_mesh_brightness_multiplier",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.sun_mesh_brightness_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.sun_mesh_brightness_multiplier = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "temperate_fog_ambient_intensity_mult",
			Parent = "weather",
			FullName = "weather.temperate_fog_ambient_intensity_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.temperate_fog_ambient_intensity_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.temperate_fog_ambient_intensity_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "temperate_fog_light_boost_mult",
			Parent = "weather",
			FullName = "weather.temperate_fog_light_boost_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.temperate_fog_light_boost_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.temperate_fog_light_boost_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "temperate_fog_ramp_end",
			Parent = "weather",
			FullName = "weather.temperate_fog_ramp_end",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.temperate_fog_ramp_end.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.temperate_fog_ramp_end = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "temperate_fog_ramp_start",
			Parent = "weather",
			FullName = "weather.temperate_fog_ramp_start",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.temperate_fog_ramp_start.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.temperate_fog_ramp_start = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "thunder",
			Parent = "weather",
			FullName = "weather.thunder",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.thunder.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.thunder = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "tundra_fog_ambient_intensity_mult",
			Parent = "weather",
			FullName = "weather.tundra_fog_ambient_intensity_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.tundra_fog_ambient_intensity_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.tundra_fog_ambient_intensity_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "tundra_fog_light_boost_mult",
			Parent = "weather",
			FullName = "weather.tundra_fog_light_boost_mult",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.tundra_fog_light_boost_mult.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.tundra_fog_light_boost_mult = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "tundra_fog_ramp_end",
			Parent = "weather",
			FullName = "weather.tundra_fog_ramp_end",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.tundra_fog_ramp_end.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.tundra_fog_ramp_end = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "tundra_fog_ramp_start",
			Parent = "weather",
			FullName = "weather.tundra_fog_ramp_start",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.tundra_fog_ramp_start.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.tundra_fog_ramp_start = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "vclouds_moon_color_scale",
			Parent = "weather",
			FullName = "weather.vclouds_moon_color_scale",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.vclouds_moon_color_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.vclouds_moon_color_scale = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "vclouds_sun_color_scale",
			Parent = "weather",
			FullName = "weather.vclouds_sun_color_scale",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.vclouds_sun_color_scale.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.vclouds_sun_color_scale = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "wetness_rain",
			Parent = "weather",
			FullName = "weather.wetness_rain",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.wetness_rain.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.wetness_rain = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wetness_snow",
			Parent = "weather",
			FullName = "weather.wetness_snow",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.wetness_snow.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.wetness_snow = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wind",
			Parent = "weather",
			FullName = "weather.wind",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => ConVar.Weather.wind.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.Weather.wind = str.ToFloat(0f);
			},
			Default = "-1"
		},
		new ConsoleSystem.Command
		{
			Name = "print_approved_skins",
			Parent = "workshop",
			FullName = "workshop.print_approved_skins",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.Workshop.print_approved_skins(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cache",
			Parent = "world",
			FullName = "world.cache",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.World.cache.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.World.cache = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "configfile",
			Parent = "world",
			FullName = "world.configfile",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.World.configFile ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.World.configFile = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "configstring",
			Parent = "world",
			FullName = "world.configstring",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.World.configString ?? ""),
			SetOveride = delegate(string str)
			{
				ConVar.World.configString = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monuments",
			Parent = "world",
			FullName = "world.monuments",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.World.monuments(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "renderlabs",
			Parent = "world",
			FullName = "world.renderlabs",
			ServerAdmin = true,
			Client = true,
			Description = "Renders a PNG of the current map's underwater labs, for a specific floor",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.World.renderlabs(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rendermap",
			Parent = "world",
			FullName = "world.rendermap",
			ServerAdmin = true,
			Client = true,
			Description = "Renders a high resolution PNG of the current map",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.World.rendermap(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rendertunnels",
			Parent = "world",
			FullName = "world.rendertunnels",
			ServerAdmin = true,
			Client = true,
			Description = "Renders a PNG of the current map's tunnel network",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.World.rendertunnels(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabled",
			Parent = "xmas",
			FullName = "xmas.enabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.XMas.enabled.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.XMas.enabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "giftsperplayer",
			Parent = "xmas",
			FullName = "xmas.giftsperplayer",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int giftsPerPlayer = ConVar.XMas.giftsPerPlayer;
				if (giftsPerPlayer < -1 || giftsPerPlayer > 127)
				{
					return giftsPerPlayer.ToString();
				}
				return Memoized.IntToString.Get(giftsPerPlayer);
			},
			SetOveride = delegate(string str)
			{
				ConVar.XMas.giftsPerPlayer = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "refill",
			Parent = "xmas",
			FullName = "xmas.refill",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				ConVar.XMas.refill(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnattempts",
			Parent = "xmas",
			FullName = "xmas.spawnattempts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int spawnAttempts = ConVar.XMas.spawnAttempts;
				if (spawnAttempts < -1 || spawnAttempts > 127)
				{
					return spawnAttempts.ToString();
				}
				return Memoized.IntToString.Get(spawnAttempts);
			},
			SetOveride = delegate(string str)
			{
				ConVar.XMas.spawnAttempts = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawnrange",
			Parent = "xmas",
			FullName = "xmas.spawnrange",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => ConVar.XMas.spawnRange.ToString()),
			SetOveride = delegate(string str)
			{
				ConVar.XMas.spawnRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prefab_despawn_time",
			Parent = "convartimedprefabspawner",
			FullName = "convartimedprefabspawner.prefab_despawn_time",
			ServerAdmin = true,
			Saved = true,
			Description = "Time in seconds before spawned prefabs are despawned. Set to 0 to disable despawning.",
			Variable = true,
			GetOveride = (() => global::ConvarTimedPrefabSpawner.prefab_despawn_time.ToString()),
			SetOveride = delegate(string str)
			{
				global::ConvarTimedPrefabSpawner.prefab_despawn_time = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prefab_spawn_interval",
			Parent = "convartimedprefabspawner",
			FullName = "convartimedprefabspawner.prefab_spawn_interval",
			ServerAdmin = true,
			Description = "Time in seconds between prefab spawns. Set to 0 to disable spawning.",
			Variable = true,
			GetOveride = (() => global::ConvarTimedPrefabSpawner.prefab_spawn_interval.ToString()),
			SetOveride = delegate(string str)
			{
				global::ConvarTimedPrefabSpawner.prefab_spawn_interval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prefab_spawn_interval_variance",
			Parent = "convartimedprefabspawner",
			FullName = "convartimedprefabspawner.prefab_spawn_interval_variance",
			ServerAdmin = true,
			Saved = true,
			Description = "Variance in seconds to add/subtract from the spawn interval",
			Variable = true,
			GetOveride = (() => global::ConvarTimedPrefabSpawner.prefab_spawn_interval_variance.ToString()),
			SetOveride = delegate(string str)
			{
				global::ConvarTimedPrefabSpawner.prefab_spawn_interval_variance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prefab_spawn_random_position_offset",
			Parent = "convartimedprefabspawner",
			FullName = "convartimedprefabspawner.prefab_spawn_random_position_offset",
			ServerAdmin = true,
			Saved = true,
			Description = "Maximum random offset (sphere radius) from the spawner's position when spawning prefabs",
			Variable = true,
			GetOveride = (() => global::ConvarTimedPrefabSpawner.prefab_spawn_random_position_offset.ToString()),
			SetOveride = delegate(string str)
			{
				global::ConvarTimedPrefabSpawner.prefab_spawn_random_position_offset = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "prefab_spawn_random_rotation",
			Parent = "convartimedprefabspawner",
			FullName = "convartimedprefabspawner.prefab_spawn_random_rotation",
			ServerAdmin = true,
			Saved = true,
			Description = "If true, spawned prefabs will have a random rotation",
			Variable = true,
			GetOveride = (() => global::ConvarTimedPrefabSpawner.prefab_spawn_random_rotation.ToString()),
			SetOveride = delegate(string str)
			{
				global::ConvarTimedPrefabSpawner.prefab_spawn_random_rotation = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cui_test",
			Parent = "cui",
			FullName = "cui.cui_test",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::cui.cui_test(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cui_test_update",
			Parent = "cui",
			FullName = "cui.cui_test_update",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::cui.cui_test_update(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "endtest",
			Parent = "cui",
			FullName = "cui.endtest",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::cui.endtest(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "demolish_seconds",
			Parent = "decayentity",
			FullName = "decayentity.demolish_seconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int demolish_seconds = global::DecayEntity.demolish_seconds;
				if (demolish_seconds < -1 || demolish_seconds > 127)
				{
					return demolish_seconds.ToString();
				}
				return Memoized.IntToString.Get(demolish_seconds);
			},
			SetOveride = delegate(string str)
			{
				global::DecayEntity.demolish_seconds = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dump",
			Parent = "global",
			FullName = "global.dump",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::DiagnosticsConSys.dump(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "altitudespeedoverride",
			Parent = "drone",
			FullName = "drone.altitudespeedoverride",
			ServerAdmin = true,
			Description = "If greater than zero, overrides the drone's vertical movement speed",
			Variable = true,
			GetOveride = (() => global::Drone.altitudeSpeedOverride.ToString()),
			SetOveride = delegate(string str)
			{
				global::Drone.altitudeSpeedOverride = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disablesamtargeting",
			Parent = "drone",
			FullName = "drone.disablesamtargeting",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Drone.disableSamTargeting.ToString()),
			SetOveride = delegate(string str)
			{
				global::Drone.disableSamTargeting = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxcontrolrange",
			Parent = "drone",
			FullName = "drone.maxcontrolrange",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "How far drones can be flown away from the controlling computer station",
			Replicated = true,
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Drone.maxControlRange.ToString()),
			SetOveride = delegate(string str)
			{
				global::Drone.maxControlRange = str.ToFloat(0f);
			},
			Default = "600"
		},
		new ConsoleSystem.Command
		{
			Name = "movementspeedoverride",
			Parent = "drone",
			FullName = "drone.movementspeedoverride",
			ServerAdmin = true,
			Description = "If greater than zero, overrides the drone's planar movement speed",
			Variable = true,
			GetOveride = (() => global::Drone.movementSpeedOverride.ToString()),
			SetOveride = delegate(string str)
			{
				global::Drone.movementSpeedOverride = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "underwater_drag_budget_ms",
			Parent = "droppeditem",
			FullName = "droppeditem.underwater_drag_budget_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on updating underwater drag levels",
			Variable = true,
			GetOveride = (() => global::DroppedItem.underwater_drag_budget_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::DroppedItem.underwater_drag_budget_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_baked_terrain_mesh",
			Parent = "dungeonnavmesh",
			FullName = "dungeonnavmesh.use_baked_terrain_mesh",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::DungeonNavmesh.use_baked_terrain_mesh.ToString()),
			SetOveride = delegate(string str)
			{
				global::DungeonNavmesh.use_baked_terrain_mesh = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_baked_terrain_mesh",
			Parent = "dynamicnavmesh",
			FullName = "dynamicnavmesh.use_baked_terrain_mesh",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::DynamicNavMesh.use_baked_terrain_mesh.ToString()),
			SetOveride = delegate(string str)
			{
				global::DynamicNavMesh.use_baked_terrain_mesh = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "includebots",
			Parent = "egghuntevent",
			FullName = "egghuntevent.includebots",
			ServerAdmin = true,
			Description = "Will spawn eggs for bots, only for debug purposes - don't enable it!",
			Variable = true,
			GetOveride = (() => global::EggHuntEvent.includeBots.ToString()),
			SetOveride = delegate(string str)
			{
				global::EggHuntEvent.includeBots = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "batteryid",
			Parent = "electricbattery",
			FullName = "electricbattery.batteryid",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::ElectricBattery.batteryid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dischargebudgetms",
			Parent = "electricbattery",
			FullName = "electricbattery.dischargebudgetms",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::ElectricBattery.DischargeBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::ElectricBattery.DischargeBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killallevents",
			Parent = "eventschedule",
			FullName = "eventschedule.killallevents",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::EventSchedule.KillAllEvents();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "triggerevent",
			Parent = "eventschedule",
			FullName = "eventschedule.triggerevent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::EventSchedule.TriggerEvent(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "event_hours_before_wipe",
			Parent = "eventschedulewipeoffset",
			FullName = "eventschedulewipeoffset.event_hours_before_wipe",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::EventScheduleWipeOffset.hoursBeforeWipeRealtime.ToString()),
			SetOveride = delegate(string str)
			{
				global::EventScheduleWipeOffset.hoursBeforeWipeRealtime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "automaticchargeneededforsupplies",
			Parent = "excavatorsignalcomputer",
			FullName = "excavatorsignalcomputer.automaticchargeneededforsupplies",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::ExcavatorSignalComputer.automaticChargeNeededForSupplies.ToString()),
			SetOveride = delegate(string str)
			{
				global::ExcavatorSignalComputer.automaticChargeNeededForSupplies = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "chargeneededforsupplies",
			Parent = "excavatorsignalcomputer",
			FullName = "excavatorsignalcomputer.chargeneededforsupplies",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::ExcavatorSignalComputer.chargeNeededForSupplies.ToString()),
			SetOveride = delegate(string str)
			{
				global::ExcavatorSignalComputer.chargeNeededForSupplies = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamconnectiontimeout",
			Parent = "global",
			FullName = "global.steamconnectiontimeout",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamconnectiontimeout = SteamNetworking.steamconnectiontimeout;
				if (steamconnectiontimeout < -1 || steamconnectiontimeout > 127)
				{
					return steamconnectiontimeout.ToString();
				}
				return Memoized.IntToString.Get(steamconnectiontimeout);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamconnectiontimeout = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnagleflush",
			Parent = "global",
			FullName = "global.steamnagleflush",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => SteamNetworking.steamnagleflush.ToString()),
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnagleflush = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnagletime",
			Parent = "global",
			FullName = "global.steamnagletime",
			ServerAdmin = true,
			Description = "Nagle time, in microseconds",
			Variable = true,
			GetOveride = delegate()
			{
				int steamnagletime = SteamNetworking.steamnagletime;
				if (steamnagletime < -1 || steamnagletime > 127)
				{
					return steamnagletime.ToString();
				}
				return Memoized.IntToString.Get(steamnagletime);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnagletime = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug",
			Parent = "global",
			FullName = "global.steamnetdebug",
			ServerAdmin = true,
			Description = "Turns on varying levels of debug output for the Steam Networking. This will affect performance. (0 = off, 1 = bug, 2 = error, 3 = important, 4 = warning, 5 = message, 6 = verbose, 7 = debug, 8 = everything)",
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug = SteamNetworking.steamnetdebug;
				if (steamnetdebug < -1 || steamnetdebug > 127)
				{
					return steamnetdebug.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_ackrtt",
			Parent = "global",
			FullName = "global.steamnetdebug_ackrtt",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_ackrtt = SteamNetworking.steamnetdebug_ackrtt;
				if (steamnetdebug_ackrtt < -1 || steamnetdebug_ackrtt > 127)
				{
					return steamnetdebug_ackrtt.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_ackrtt);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_ackrtt = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_message",
			Parent = "global",
			FullName = "global.steamnetdebug_message",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_message = SteamNetworking.steamnetdebug_message;
				if (steamnetdebug_message < -1 || steamnetdebug_message > 127)
				{
					return steamnetdebug_message.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_message);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_message = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_p2prendezvous",
			Parent = "global",
			FullName = "global.steamnetdebug_p2prendezvous",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_p2prendezvous = SteamNetworking.steamnetdebug_p2prendezvous;
				if (steamnetdebug_p2prendezvous < -1 || steamnetdebug_p2prendezvous > 127)
				{
					return steamnetdebug_p2prendezvous.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_p2prendezvous);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_p2prendezvous = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_packetdecode",
			Parent = "global",
			FullName = "global.steamnetdebug_packetdecode",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_packetdecode = SteamNetworking.steamnetdebug_packetdecode;
				if (steamnetdebug_packetdecode < -1 || steamnetdebug_packetdecode > 127)
				{
					return steamnetdebug_packetdecode.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_packetdecode);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_packetdecode = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_packetgaps",
			Parent = "global",
			FullName = "global.steamnetdebug_packetgaps",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_packetgaps = SteamNetworking.steamnetdebug_packetgaps;
				if (steamnetdebug_packetgaps < -1 || steamnetdebug_packetgaps > 127)
				{
					return steamnetdebug_packetgaps.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_packetgaps);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_packetgaps = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamnetdebug_sdrrelaypings",
			Parent = "global",
			FullName = "global.steamnetdebug_sdrrelaypings",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int steamnetdebug_sdrrelaypings = SteamNetworking.steamnetdebug_sdrrelaypings;
				if (steamnetdebug_sdrrelaypings < -1 || steamnetdebug_sdrrelaypings > 127)
				{
					return steamnetdebug_sdrrelaypings.ToString();
				}
				return Memoized.IntToString.Get(steamnetdebug_sdrrelaypings);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamnetdebug_sdrrelaypings = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamrelayinit",
			Parent = "global",
			FullName = "global.steamrelayinit",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				SteamNetworking.steamrelayinit();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamsendbuffer",
			Parent = "global",
			FullName = "global.steamsendbuffer",
			ServerAdmin = true,
			Description = "Upper limit of buffered pending bytes to be sent",
			Variable = true,
			GetOveride = delegate()
			{
				int steamsendbuffer = SteamNetworking.steamsendbuffer;
				if (steamsendbuffer < -1 || steamsendbuffer > 127)
				{
					return steamsendbuffer.ToString();
				}
				return Memoized.IntToString.Get(steamsendbuffer);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamsendbuffer = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamsendratemax",
			Parent = "global",
			FullName = "global.steamsendratemax",
			ServerAdmin = true,
			Description = "Maxminum send rate clamp, 0 is no limit",
			Variable = true,
			GetOveride = delegate()
			{
				int steamsendratemax = SteamNetworking.steamsendratemax;
				if (steamsendratemax < -1 || steamsendratemax > 127)
				{
					return steamsendratemax.ToString();
				}
				return Memoized.IntToString.Get(steamsendratemax);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamsendratemax = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamsendratemin",
			Parent = "global",
			FullName = "global.steamsendratemin",
			ServerAdmin = true,
			Description = "Minimum send rate clamp, 0 is no limit",
			Variable = true,
			GetOveride = delegate()
			{
				int steamsendratemin = SteamNetworking.steamsendratemin;
				if (steamsendratemin < -1 || steamsendratemin > 127)
				{
					return steamsendratemin.ToString();
				}
				return Memoized.IntToString.Get(steamsendratemin);
			},
			SetOveride = delegate(string str)
			{
				SteamNetworking.steamsendratemin = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "steamstatus",
			Parent = "global",
			FullName = "global.steamstatus",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = SteamNetworking.steamstatus();
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ban_ip",
			Parent = "rcon",
			FullName = "rcon.ban_ip",
			ServerAdmin = true,
			Description = "Ban an IP address from RCON, preventing it from connecting and kick any clients from this IP, this is permanent and persistent",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.ban_ip(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_rcon_failed_logins",
			Parent = "rcon",
			FullName = "rcon.clear_rcon_failed_logins",
			ServerAdmin = true,
			Description = "Clear all failed login attempts",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.clear_rcon_failed_logins(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clear_subscribers",
			Parent = "rcon",
			FullName = "rcon.clear_subscribers",
			ServerAdmin = true,
			Description = "Clears all subscribers from the server.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.clear_subscribers(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enablesubscriptions",
			Parent = "rcon",
			FullName = "rcon.enablesubscriptions",
			ServerAdmin = true,
			Saved = true,
			Description = "If true, allow RCON connections to subscribe to server events. This could be a performance hit and should only be used if you need it.",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => Facepunch.RCon.EnableSubscriptions.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.RCon.EnableSubscriptions = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ip",
			Parent = "rcon",
			FullName = "rcon.ip",
			ServerAdmin = true,
			Description = "IP Address to listen for RCON connections",
			Variable = true,
			GetOveride = (() => Facepunch.RCon.Ip ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.RCon.Ip = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "port",
			Parent = "rcon",
			FullName = "rcon.port",
			ServerAdmin = true,
			Description = "Port to listen for RCON connections",
			Variable = true,
			GetOveride = delegate()
			{
				int port = Facepunch.RCon.Port;
				if (port < -1 || port > 127)
				{
					return port.ToString();
				}
				return Memoized.IntToString.Get(port);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.RCon.Port = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print",
			Parent = "rcon",
			FullName = "rcon.print",
			ServerAdmin = true,
			Description = "If true, RCON commands will be printed in the console",
			Variable = true,
			GetOveride = (() => Facepunch.RCon.Print.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.RCon.Print = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_rcon_bans",
			Parent = "rcon",
			FullName = "rcon.print_rcon_bans",
			ServerAdmin = true,
			Description = "Print a table of permanently banned IPs and networks. Use '--json' to return a JSON object",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.print_rcon_bans(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_rcon_clients",
			Parent = "rcon",
			FullName = "rcon.print_rcon_clients",
			ServerAdmin = true,
			Description = "Print a table of connected RCON clients. Use '--json' to return a JSON object",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.print_rcon_clients(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_rcon_failed_logins",
			Parent = "rcon",
			FullName = "rcon.print_rcon_failed_logins",
			ServerAdmin = true,
			Description = "Print a table of clients with failed passwords.  Use '--json' to return a JSON object",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.print_rcon_failed_logins(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "subscribe",
			Parent = "rcon",
			FullName = "rcon.subscribe",
			ServerAdmin = true,
			Description = "Un/Subscribes the current RCON connection to changes in server state. This could be a performance hit and should only be used if you need it.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.subscribe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "unban_ip",
			Parent = "rcon",
			FullName = "rcon.unban_ip",
			ServerAdmin = true,
			Description = "Unban an IP address from connecting to RCON, will also remove all attempt history",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.RCon.unban_ip(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "web",
			Parent = "rcon",
			FullName = "rcon.web",
			ServerAdmin = true,
			Description = "If set to true, use websocket RCON. If set to false use legacy, source engine RCON. Source engine RCON is DEPRECATED",
			Variable = true,
			GetOveride = (() => Facepunch.RCon.Web.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.RCon.Web = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "banduration",
			Parent = "rcon",
			FullName = "rcon.banduration",
			ServerAdmin = true,
			Description = "How long in seconds to ban an IP that has exceeded the maximum password failures (default: 300 seconds)",
			Variable = true,
			GetOveride = (() => Facepunch.Rcon.Listener.BanDuration.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rcon.Listener.BanDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "logfailedattempts",
			Parent = "rcon",
			FullName = "rcon.logfailedattempts",
			ServerAdmin = true,
			Description = "Log failed attempts and attempts from banned IP addresses (default: true)",
			Variable = true,
			GetOveride = (() => Facepunch.Rcon.Listener.LogFailedAttempts.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rcon.Listener.LogFailedAttempts = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxpasswordfailures",
			Parent = "rcon",
			FullName = "rcon.maxpasswordfailures",
			ServerAdmin = true,
			Description = "How many password failures before banning an RCON client's IP (default: 5)",
			Variable = true,
			GetOveride = delegate()
			{
				int maxPasswordFailures = Facepunch.Rcon.Listener.MaxPasswordFailures;
				if (maxPasswordFailures < -1 || maxPasswordFailures > 127)
				{
					return maxPasswordFailures.ToString();
				}
				return Memoized.IntToString.Get(maxPasswordFailures);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rcon.Listener.MaxPasswordFailures = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "permanentbanfailedips",
			Parent = "rcon",
			FullName = "rcon.permanentbanfailedips",
			ServerAdmin = true,
			Description = "Permanently ban IPs that trigger too many failed attempts (default: false)",
			Variable = true,
			GetOveride = (() => Facepunch.Rcon.Listener.PermanentBanFailedIPs.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rcon.Listener.PermanentBanFailedIPs = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "analytics_header",
			Parent = "analytics",
			FullName = "analytics.analytics_header",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Header key of secret when uploading analytics",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.AnalyticsHeader ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.AnalyticsHeader = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "analytics_secret",
			Parent = "analytics",
			FullName = "analytics.analytics_secret",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Header secret value when uploading analytics",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.AnalyticsSecret ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.AnalyticsSecret = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "azure_client_id",
			Parent = "analytics",
			FullName = "analytics.azure_client_id",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Azure client id for authentication",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.AzureClientId ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.AzureClientId = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "azure_client_secret",
			Parent = "analytics",
			FullName = "analytics.azure_client_secret",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Azure client secret for authentication",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.AzureClientSecret ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.AzureClientSecret = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "azure_tenant_id",
			Parent = "analytics",
			FullName = "analytics.azure_tenant_id",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Azure tenant id for authentication",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.AzureTenantId ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.AzureTenantId = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "analytics_bulk_container_url",
			Parent = "analytics",
			FullName = "analytics.analytics_bulk_container_url",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Azure blob container url for use with client secret authentication",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.BulkContainerUrl ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.BulkContainerUrl = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "analytics_bulk_upload_url",
			Parent = "analytics",
			FullName = "analytics.analytics_bulk_upload_url",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Azure blob container url + SAS token, enables a more efficient upload method",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.BulkUploadConnectionString ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.BulkUploadConnectionString = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dryrun",
			Parent = "analytics",
			FullName = "analytics.dryrun",
			ServerAdmin = true,
			Client = true,
			Description = "Executes entire flow without actually sending out anything",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.DryRun.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.DryRun = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gameplay_analytics",
			Parent = "analytics",
			FullName = "analytics.gameplay_analytics",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Toggle whether gameplay analytics is collected",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.GameplayAnalyticsConVar.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.GameplayAnalyticsConVar = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gameplay_rpc_analytics",
			Parent = "analytics",
			FullName = "analytics.gameplay_rpc_analytics",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Toggle whether gameplay rpc logging is collected",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.GameplayRpcAnalyticsConVar.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.GameplayRpcAnalyticsConVar = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gameplay_tick_analytics",
			Parent = "analytics",
			FullName = "analytics.gameplay_tick_analytics",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Toggle whether gameplay tick analytics is collected",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.GameplayTickAnalyticsConVar.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.GameplayTickAnalyticsConVar = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pending_analytics",
			Parent = "analytics",
			FullName = "analytics.pending_analytics",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Shows how many analytics events are pending upload",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Analytics.GetPendingAnalytics(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "log",
			Parent = "analytics",
			FullName = "analytics.log",
			ServerAdmin = true,
			Client = true,
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.Log.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.Log = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetstats",
			Parent = "analytics",
			FullName = "analytics.resetstats",
			ServerAdmin = true,
			Client = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Analytics.ResetStats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "server_analytics_url",
			Parent = "analytics",
			FullName = "analytics.server_analytics_url",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.ServerAnalyticsUrl ?? ""),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.ServerAnalyticsUrl = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "performance_analytics",
			Parent = "analytics",
			FullName = "analytics.performance_analytics",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Toggle to turn off server performance collection",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.ServerPerformanceConVar.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.ServerPerformanceConVar = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "small_buffer_send_limit",
			Parent = "analytics",
			FullName = "analytics.small_buffer_send_limit",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Size of analytics events, in bytes, that we try to send off using the same task thread. To disable, set to -1",
			Variable = true,
			GetOveride = delegate()
			{
				int smallBufferSendLimit = Facepunch.Rust.Analytics.SmallBufferSendLimit;
				if (smallBufferSendLimit < -1 || smallBufferSendLimit > 127)
				{
					return smallBufferSendLimit.ToString();
				}
				return Memoized.IntToString.Get(smallBufferSendLimit);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.SmallBufferSendLimit = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "stats",
			Parent = "analytics",
			FullName = "analytics.stats",
			ServerAdmin = true,
			Client = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Analytics.Stats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tablestats",
			Parent = "analytics",
			FullName = "analytics.tablestats",
			ServerAdmin = true,
			Client = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Analytics.TableStats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "uploaderstats",
			Parent = "analytics",
			FullName = "analytics.uploaderstats",
			ServerAdmin = true,
			Client = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Analytics.UploaderStats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "usev2",
			Parent = "analytics",
			FullName = "analytics.usev2",
			ServerAdmin = true,
			Client = true,
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Analytics.UseV2.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Analytics.UseV2 = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "command_lagspike_threshold",
			Parent = "profile",
			FullName = "profile.command_lagspike_threshold",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = delegate()
			{
				int command_lagspike_threshold = Facepunch.Rust.Profiling.RuntimeProfiler.command_lagspike_threshold;
				if (command_lagspike_threshold < -1 || command_lagspike_threshold > 127)
				{
					return command_lagspike_threshold.ToString();
				}
				return Memoized.IntToString.Get(command_lagspike_threshold);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.command_lagspike_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dump_profile_recorders",
			Parent = "profile",
			FullName = "profile.dump_profile_recorders",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.dump_profile_recorders(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_entities",
			Parent = "profile",
			FullName = "profile.profiling_entities",
			ServerAdmin = true,
			RconOnly = true,
			Description = "0 = off, 1 = spawn/kill, 2 = spawn/kill per entity, 3 = count every '5 min'",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_entities = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_entities;
				if (profiling_entities < -1 || profiling_entities > 127)
				{
					return profiling_entities.ToString();
				}
				return Memoized.IntToString.Get(profiling_entities);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_entities = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_entity_count_interval",
			Parent = "profile",
			FullName = "profile.profiling_entity_count_interval",
			ServerAdmin = true,
			RconOnly = true,
			Description = "How frequently to count all entities across the server",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_entity_count_interval = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_entity_count_interval;
				if (profiling_entity_count_interval < -1 || profiling_entity_count_interval > 127)
				{
					return profiling_entity_count_interval.ToString();
				}
				return Memoized.IntToString.Get(profiling_entity_count_interval);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_entity_count_interval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_fixed_invokes",
			Parent = "profile",
			FullName = "profile.profiling_fixed_invokes",
			ServerAdmin = true,
			RconOnly = true,
			Description = "0 = off, 1 = stats per frame, 2 = stats per method",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_fixed_invokes = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_fixed_invokes;
				if (profiling_fixed_invokes < -1 || profiling_fixed_invokes > 127)
				{
					return profiling_fixed_invokes.ToString();
				}
				return Memoized.IntToString.Get(profiling_fixed_invokes);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_fixed_invokes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_invokes",
			Parent = "profile",
			FullName = "profile.profiling_invokes",
			ServerAdmin = true,
			RconOnly = true,
			Description = "0 = off, 1 = stats per frame, 2 = stats per method",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_invokes = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_invokes;
				if (profiling_invokes < -1 || profiling_invokes > 127)
				{
					return profiling_invokes.ToString();
				}
				return Memoized.IntToString.Get(profiling_invokes);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_invokes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_lagspikes",
			Parent = "profile",
			FullName = "profile.profiling_lagspikes",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Record inbound RPC & ConsoleCommands that cause lag spikes",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.profiling_lagspikes.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_lagspikes = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_packets",
			Parent = "profile",
			FullName = "profile.profiling_packets",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Record type of packets inbound/outbound per frame",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.profiling_packets.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_packets = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_ping",
			Parent = "profile",
			FullName = "profile.profiling_ping",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Raknet statistics, 0 = off, 2 = per connection",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_ping = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping;
				if (profiling_ping < -1 || profiling_ping > 127)
				{
					return profiling_ping.ToString();
				}
				return Memoized.IntToString.Get(profiling_ping);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_ping_interval",
			Parent = "profile",
			FullName = "profile.profiling_ping_interval",
			ServerAdmin = true,
			RconOnly = true,
			Description = "How often to flush raknet stats per second",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping_interval.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping_interval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_ping_per_frame",
			Parent = "profile",
			FullName = "profile.profiling_ping_per_frame",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_ping_per_frame = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping_per_frame;
				if (profiling_ping_per_frame < -1 || profiling_ping_per_frame > 127)
				{
					return profiling_ping_per_frame.ToString();
				}
				return Memoized.IntToString.Get(profiling_ping_per_frame);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_ping_per_frame = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_rcon",
			Parent = "profile",
			FullName = "profile.profiling_rcon",
			ServerAdmin = true,
			RconOnly = true,
			Description = "0 = off, 1 = count per frame, 2 = connection attempts, 3 = messages",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_rcon = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_rcon;
				if (profiling_rcon < -1 || profiling_rcon > 127)
				{
					return profiling_rcon.ToString();
				}
				return Memoized.IntToString.Get(profiling_rcon);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_rcon = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_rcon_message_length",
			Parent = "profile",
			FullName = "profile.profiling_rcon_message_length",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Clamp the length of logged RCON messages to prevent the profiler from being flooded with large messages",
			Variable = true,
			GetOveride = delegate()
			{
				int profiling_rcon_message_length = Facepunch.Rust.Profiling.RuntimeProfiler.profiling_rcon_message_length;
				if (profiling_rcon_message_length < -1 || profiling_rcon_message_length > 127)
				{
					return profiling_rcon_message_length.ToString();
				}
				return Memoized.IntToString.Get(profiling_rcon_message_length);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_rcon_message_length = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "profiling_work_queue",
			Parent = "profile",
			FullName = "profile.profiling_work_queue",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Record execution time of ObjectWorkQueues per frame",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.profiling_work_queue.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.profiling_work_queue = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rcon_lagspike_threshold",
			Parent = "profile",
			FullName = "profile.rcon_lagspike_threshold",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = delegate()
			{
				int rcon_lagspike_threshold = Facepunch.Rust.Profiling.RuntimeProfiler.rcon_lagspike_threshold;
				if (rcon_lagspike_threshold < -1 || rcon_lagspike_threshold > 127)
				{
					return rcon_lagspike_threshold.ToString();
				}
				return Memoized.IntToString.Get(rcon_lagspike_threshold);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.rcon_lagspike_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rpc_lagspike_threshold",
			Parent = "profile",
			FullName = "profile.rpc_lagspike_threshold",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = delegate()
			{
				int rpc_lagspike_threshold = Facepunch.Rust.Profiling.RuntimeProfiler.rpc_lagspike_threshold;
				if (rpc_lagspike_threshold < -1 || rpc_lagspike_threshold > 127)
				{
					return rpc_lagspike_threshold.ToString();
				}
				return Memoized.IntToString.Get(rpc_lagspike_threshold);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.rpc_lagspike_threshold = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling",
			Parent = "profile",
			FullName = "profile.runtime_profiling",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "0 = off, 1 = basic, 2 = everything. This will reset all profiling convars, however they can be modified afterwards",
			Variable = true,
			GetOveride = delegate()
			{
				int runtime_profiling = Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling;
				if (runtime_profiling < -1 || runtime_profiling > 127)
				{
					return runtime_profiling.ToString();
				}
				return Memoized.IntToString.Get(runtime_profiling);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling_interval",
			Parent = "profile",
			FullName = "profile.runtime_profiling_interval",
			ServerAdmin = true,
			RconOnly = true,
			Variable = true,
			GetOveride = delegate()
			{
				int runtime_profiling_interval = Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_interval;
				if (runtime_profiling_interval < -1 || runtime_profiling_interval > 127)
				{
					return runtime_profiling_interval.ToString();
				}
				return Memoized.IntToString.Get(runtime_profiling_interval);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_interval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling_persist",
			Parent = "profile",
			FullName = "profile.runtime_profiling_persist",
			ServerAdmin = true,
			RconOnly = true,
			Saved = true,
			Description = "Enable to allow runtime profiling to persist across restarts",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_persist.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_persist = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling_pool_flush_interval",
			Parent = "profile",
			FullName = "profile.runtime_profiling_pool_flush_interval",
			ServerAdmin = true,
			RconOnly = true,
			Description = "How often to flush pooling stats in seconds",
			Variable = true,
			GetOveride = delegate()
			{
				int runtime_profiling_pool_flush_interval = Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_pool_flush_interval;
				if (runtime_profiling_pool_flush_interval < -1 || runtime_profiling_pool_flush_interval > 127)
				{
					return runtime_profiling_pool_flush_interval.ToString();
				}
				return Memoized.IntToString.Get(runtime_profiling_pool_flush_interval);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_pool_flush_interval = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling_pooling",
			Parent = "profile",
			FullName = "profile.runtime_profiling_pooling",
			ServerAdmin = true,
			RconOnly = true,
			Description = "0 = off, 1 = flush every 5 minutes",
			Variable = true,
			GetOveride = delegate()
			{
				int runtime_profiling_pooling = Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_pooling;
				if (runtime_profiling_pooling < -1 || runtime_profiling_pooling > 127)
				{
					return runtime_profiling_pooling.ToString();
				}
				return Memoized.IntToString.Get(runtime_profiling_pooling);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_pooling = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "runtime_profiling_uploader_pooling",
			Parent = "profile",
			FullName = "profile.runtime_profiling_uploader_pooling",
			ServerAdmin = true,
			RconOnly = true,
			Description = "Should analytics bulk uploaders use pooling",
			Variable = true,
			GetOveride = (() => Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_uploader_pooling.ToString()),
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.Profiling.RuntimeProfiler.runtime_profiling_uploader_pooling = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tick_uploader_lifetime",
			Parent = "ticklogging",
			FullName = "ticklogging.tick_uploader_lifetime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int tick_uploader_lifetime = Facepunch.Rust.TickLogging.tick_uploader_lifetime;
				if (tick_uploader_lifetime < -1 || tick_uploader_lifetime > 127)
				{
					return tick_uploader_lifetime.ToString();
				}
				return Memoized.IntToString.Get(tick_uploader_lifetime);
			},
			SetOveride = delegate(string str)
			{
				Facepunch.Rust.TickLogging.tick_uploader_lifetime = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "simhours",
			Parent = "farmableanimal",
			FullName = "farmableanimal.simhours",
			ServerAdmin = true,
			Description = "Simulates the provided number of hours on all farm animals within 10m",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::FarmableAnimal.SimHours(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "movetowardsrate",
			Parent = "frankensteinbrain",
			FullName = "frankensteinbrain.movetowardsrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::FrankensteinBrain.MoveTowardsRate.ToString()),
			SetOveride = delegate(string str)
			{
				global::FrankensteinBrain.MoveTowardsRate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decayminutes",
			Parent = "frankensteinpet",
			FullName = "frankensteinpet.decayminutes",
			ServerAdmin = true,
			Description = "How long before a Frankenstein Pet dies un controlled and not asleep on table",
			Variable = true,
			GetOveride = (() => global::FrankensteinPet.decayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::FrankensteinPet.decayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_building_auth",
			Parent = "gamemodesoftcore",
			FullName = "gamemodesoftcore.reclaim_building_auth",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GameModeSoftcore.reclaim_building_auth.ToString()),
			SetOveride = delegate(string str)
			{
				global::GameModeSoftcore.reclaim_building_auth = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_fraction_belt",
			Parent = "gamemodesoftcore",
			FullName = "gamemodesoftcore.reclaim_fraction_belt",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GameModeSoftcore.reclaim_fraction_belt.ToString()),
			SetOveride = delegate(string str)
			{
				global::GameModeSoftcore.reclaim_fraction_belt = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_fraction_main",
			Parent = "gamemodesoftcore",
			FullName = "gamemodesoftcore.reclaim_fraction_main",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GameModeSoftcore.reclaim_fraction_main.ToString()),
			SetOveride = delegate(string str)
			{
				global::GameModeSoftcore.reclaim_fraction_main = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_fraction_wear",
			Parent = "gamemodesoftcore",
			FullName = "gamemodesoftcore.reclaim_fraction_wear",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GameModeSoftcore.reclaim_fraction_wear.ToString()),
			SetOveride = delegate(string str)
			{
				global::GameModeSoftcore.reclaim_fraction_wear = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_suicide",
			Parent = "gamemodesoftcore",
			FullName = "gamemodesoftcore.reclaim_suicide",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GameModeSoftcore.reclaim_suicide.ToString()),
			SetOveride = delegate(string str)
			{
				global::GameModeSoftcore.reclaim_suicide = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetms",
			Parent = "growableentity",
			FullName = "growableentity.framebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::GrowableEntity.framebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::GrowableEntity.framebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "growall",
			Parent = "growableentity",
			FullName = "growableentity.growall",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::GrowableEntity.GrowAll(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "gun_trap_budget_ms",
			Parent = "guntrap",
			FullName = "guntrap.gun_trap_budget_ms",
			ServerAdmin = true,
			Description = "How many milliseconds to spend on target scanning per frame",
			Variable = true,
			GetOveride = (() => global::GunTrap.gun_trap_budget_ms.ToString()),
			SetOveride = delegate(string str)
			{
				global::GunTrap.gun_trap_budget_ms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decayseconds",
			Parent = "hackablelockedcrate",
			FullName = "hackablelockedcrate.decayseconds",
			ServerAdmin = true,
			Description = "How many seconds until the crate is destroyed without any hack attempts",
			Variable = true,
			GetOveride = (() => global::HackableLockedCrate.decaySeconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::HackableLockedCrate.decaySeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "requiredhackseconds",
			Parent = "hackablelockedcrate",
			FullName = "hackablelockedcrate.requiredhackseconds",
			ServerAdmin = true,
			Description = "How many seconds for the crate to unlock",
			Variable = true,
			GetOveride = (() => global::HackableLockedCrate.requiredHackSeconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::HackableLockedCrate.requiredHackSeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lifetime",
			Parent = "halloweendungeon",
			FullName = "halloweendungeon.lifetime",
			ServerAdmin = true,
			Description = "How long each active dungeon should last before dying",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::HalloweenDungeon.lifetime.ToString()),
			SetOveride = delegate(string str)
			{
				global::HalloweenDungeon.lifetime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "halloweendungeon",
			FullName = "halloweendungeon.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::HalloweenDungeon.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::HalloweenDungeon.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxconditionrepairlossonpush",
			Parent = "handcuffs",
			FullName = "handcuffs.maxconditionrepairlossonpush",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Handcuffs.maxConditionRepairLossOnPush.ToString()),
			SetOveride = delegate(string str)
			{
				global::Handcuffs.maxConditionRepairLossOnPush = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "restrainedpushdamage",
			Parent = "handcuffs",
			FullName = "handcuffs.restrainedpushdamage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Handcuffs.restrainedPushDamage.ToString()),
			SetOveride = delegate(string str)
			{
				global::Handcuffs.restrainedPushDamage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "togglecuffslocked",
			Parent = "handcuffs",
			FullName = "handcuffs.togglecuffslocked",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Handcuffs.togglecuffslocked(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "generategrid",
			Parent = "hexagongridgenerator",
			FullName = "hexagongridgenerator.generategrid",
			ServerAdmin = true,
			Description = "<gridSize> 5 <tileSpacing> 1.35",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::HexagonGridGenerator.generategrid(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minimumaltitudeterrain",
			Parent = "hotairballoon",
			FullName = "hotairballoon.minimumaltitudeterrain",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::HotAirBalloon.minimumAltitudeTerrain.ToString()),
			SetOveride = delegate(string str)
			{
				global::HotAirBalloon.minimumAltitudeTerrain = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "hotairballoon",
			FullName = "hotairballoon.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a HAB loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::HotAirBalloon.outsidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::HotAirBalloon.outsidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "hotairballoon",
			FullName = "hotairballoon.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::HotAirBalloon.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::HotAirBalloon.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serviceceiling",
			Parent = "hotairballoon",
			FullName = "hotairballoon.serviceceiling",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::HotAirBalloon.serviceCeiling.ToString()),
			SetOveride = delegate(string str)
			{
				global::HotAirBalloon.serviceCeiling = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "backtracking",
			Parent = "ioentity",
			FullName = "ioentity.backtracking",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int backtracking = global::IOEntity.backtracking;
				if (backtracking < -1 || backtracking > 127)
				{
					return backtracking.ToString();
				}
				return Memoized.IntToString.Get(backtracking);
			},
			SetOveride = delegate(string str)
			{
				global::IOEntity.backtracking = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugbudget",
			Parent = "ioentity",
			FullName = "ioentity.debugbudget",
			ServerAdmin = true,
			Description = "Print out what is taking so long in the IO frame budget",
			Variable = true,
			GetOveride = (() => global::IOEntity.debugBudget.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.debugBudget = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugbudgetthreshold",
			Parent = "ioentity",
			FullName = "ioentity.debugbudgetthreshold",
			ServerAdmin = true,
			Description = "Ignore frames with a lower ms than this while debugBudget is active",
			Variable = true,
			GetOveride = (() => global::IOEntity.debugBudgetThreshold.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.debugBudgetThreshold = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugqueue",
			Parent = "ioentity",
			FullName = "ioentity.debugqueue",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::IOEntity.DebugQueue(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetelectrichighpriorityms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetelectrichighpriorityms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetElectricHighPriorityMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetElectricHighPriorityMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetelectriclowpriorityms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetelectriclowpriorityms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetElectricLowPriorityMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetElectricLowPriorityMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetfluidms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetfluidms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetFluidMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetFluidMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetgenericms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetgenericms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetGenericMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetGenericMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetindustrialms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetindustrialms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetIndustrialMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetIndustrialMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetkineticms",
			Parent = "ioentity",
			FullName = "ioentity.framebudgetkineticms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.frameBudgetKineticMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.frameBudgetKineticMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "infiniteiopower",
			Parent = "ioentity",
			FullName = "ioentity.infiniteiopower",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "All player placed electrical entities will receive full power without needing to be plugged into anything",
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.infiniteIoPower.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.infiniteIoPower = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "responsetime",
			Parent = "ioentity",
			FullName = "ioentity.responsetime",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::IOEntity.responsetime.ToString()),
			SetOveride = delegate(string str)
			{
				global::IOEntity.responsetime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enablepooling",
			Parent = "itemmanager",
			FullName = "itemmanager.enablepooling",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::ItemManager.EnablePooling.ToString()),
			SetOveride = delegate(string str)
			{
				global::ItemManager.EnablePooling = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "destroyablebyplayerboats",
			Parent = "junkpilewater",
			FullName = "junkpilewater.destroyablebyplayerboats",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::JunkPileWater.DestroyableByPlayerBoats.ToString()),
			SetOveride = delegate(string str)
			{
				global::JunkPileWater.DestroyableByPlayerBoats = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "framebudgetms",
			Parent = "junkpilewater",
			FullName = "junkpilewater.framebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::JunkPileWater.framebudgetms.ToString()),
			SetOveride = delegate(string str)
			{
				global::JunkPileWater.framebudgetms = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minimumplayerboatmasstobedestroyed",
			Parent = "junkpilewater",
			FullName = "junkpilewater.minimumplayerboatmasstobedestroyed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::JunkPileWater.MinimumPlayerBoatMassToBeDestroyed.ToString()),
			SetOveride = delegate(string str)
			{
				global::JunkPileWater.MinimumPlayerBoatMassToBeDestroyed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minimumplayerboatvelocitytobedestroyed",
			Parent = "junkpilewater",
			FullName = "junkpilewater.minimumplayerboatvelocitytobedestroyed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::JunkPileWater.MinimumPlayerBoatVelocityToBeDestroyed.ToString()),
			SetOveride = delegate(string str)
			{
				global::JunkPileWater.MinimumPlayerBoatVelocityToBeDestroyed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_shelters",
			Parent = "legacyshelter",
			FullName = "legacyshelter.max_shelters",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_shelters = global::LegacyShelter.max_shelters;
				if (max_shelters < -1 || max_shelters > 127)
				{
					return max_shelters.ToString();
				}
				return Memoized.IntToString.Get(max_shelters);
			},
			SetOveride = delegate(string str)
			{
				global::LegacyShelter.max_shelters = str.ToInt(0);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "megaphonevoicerange",
			Parent = "megaphone",
			FullName = "megaphone.megaphonevoicerange",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::Megaphone.MegaphoneVoiceRange.ToString()),
			SetOveride = delegate(string str)
			{
				global::Megaphone.MegaphoneVoiceRange = str.ToFloat(0f);
			},
			Default = "100"
		},
		new ConsoleSystem.Command
		{
			Name = "add",
			Parent = "meta",
			FullName = "meta.add",
			ServerAdmin = true,
			Client = true,
			Description = "add <convar> <amount> - adds amount to convar",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::Meta.add(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "timeoutduration",
			Parent = "metaldetectorflag",
			FullName = "metaldetectorflag.timeoutduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MetalDetectorFlag.TimeoutDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::MetalDetectorFlag.TimeoutDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "attemptspersubsourcespawn",
			Parent = "metaldetectorsource",
			FullName = "metaldetectorsource.attemptspersubsourcespawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int attemptsPerSubSourceSpawn = global::MetalDetectorSource.AttemptsPerSubSourceSpawn;
				if (attemptsPerSubSourceSpawn < -1 || attemptsPerSubSourceSpawn > 127)
				{
					return attemptsPerSubSourceSpawn.ToString();
				}
				return Memoized.IntToString.Get(attemptsPerSubSourceSpawn);
			},
			SetOveride = delegate(string str)
			{
				global::MetalDetectorSource.AttemptsPerSubSourceSpawn = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mindistancebetweensubsources",
			Parent = "metaldetectorsource",
			FullName = "metaldetectorsource.mindistancebetweensubsources",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MetalDetectorSource.MinDistanceBetweenSubSources.ToString()),
			SetOveride = delegate(string str)
			{
				global::MetalDetectorSource.MinDistanceBetweenSubSources = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "metaldetectorsource",
			FullName = "metaldetectorsource.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::MetalDetectorSource.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::MetalDetectorSource.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "servercountsources",
			Parent = "metaldetectorsource",
			FullName = "metaldetectorsource.servercountsources",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::MetalDetectorSource.ServerCountSources();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "timeoutduration",
			Parent = "metaldetectorsource",
			FullName = "metaldetectorsource.timeoutduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MetalDetectorSource.TimeoutDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::MetalDetectorSource.TimeoutDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "minicopter",
			FullName = "minicopter.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Minicopter.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Minicopter.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "brokendownminutes",
			Parent = "mlrs",
			FullName = "mlrs.brokendownminutes",
			ServerAdmin = true,
			Description = "How many minutes before the MLRS recovers from use and can be used again",
			Variable = true,
			GetOveride = (() => global::MLRS.brokenDownMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::MLRS.brokenDownMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "modularcar",
			FullName = "modularcar.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How many minutes before a ModularCar loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::ModularCar.outsidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::ModularCar.outsidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "modularcar",
			FullName = "modularcar.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::ModularCar.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::ModularCar.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_baked_terrain_mesh",
			Parent = "monumentnavmesh",
			FullName = "monumentnavmesh.use_baked_terrain_mesh",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MonumentNavMesh.use_baked_terrain_mesh.ToString()),
			SetOveride = delegate(string str)
			{
				global::MonumentNavMesh.use_baked_terrain_mesh = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decaystartdelayminutes",
			Parent = "motorrowboat",
			FullName = "motorrowboat.decaystartdelayminutes",
			ServerAdmin = true,
			Description = "How long until decay begins after the boat was last used",
			Variable = true,
			GetOveride = (() => global::MotorRowboat.decaystartdelayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::MotorRowboat.decaystartdelayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepwaterdecayminutes",
			Parent = "motorrowboat",
			FullName = "motorrowboat.deepwaterdecayminutes",
			ServerAdmin = true,
			Description = "How long before a boat loses all its health while in deep water",
			Variable = true,
			GetOveride = (() => global::MotorRowboat.deepwaterdecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::MotorRowboat.deepwaterdecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "motorrowboat",
			FullName = "motorrowboat.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a boat loses all its health while outside. If it's in deep water, deepwaterdecayminutes is used",
			Variable = true,
			GetOveride = (() => global::MotorRowboat.outsidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::MotorRowboat.outsidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "motorrowboat",
			FullName = "motorrowboat.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::MotorRowboat.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::MotorRowboat.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "antihack_level",
			Parent = "mountedweapon",
			FullName = "mountedweapon.antihack_level",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int antihack_level = global::MountedWeapon.antihack_level;
				if (antihack_level < -1 || antihack_level > 127)
				{
					return antihack_level.ToString();
				}
				return Memoized.IntToString.Get(antihack_level);
			},
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.antihack_level = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "antihack_max_degrees_per_second_pitch",
			Parent = "mountedweapon",
			FullName = "mountedweapon.antihack_max_degrees_per_second_pitch",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MountedWeapon.antihack_max_degrees_per_second_pitch.ToString()),
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.antihack_max_degrees_per_second_pitch = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "antihack_max_degrees_per_second_yaw",
			Parent = "mountedweapon",
			FullName = "mountedweapon.antihack_max_degrees_per_second_yaw",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MountedWeapon.antihack_max_degrees_per_second_yaw.ToString()),
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.antihack_max_degrees_per_second_yaw = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "antihack_max_snap_degrees",
			Parent = "mountedweapon",
			FullName = "mountedweapon.antihack_max_snap_degrees",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::MountedWeapon.antihack_max_snap_degrees.ToString()),
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.antihack_max_snap_degrees = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debug",
			Parent = "mountedweapon",
			FullName = "mountedweapon.debug",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::MountedWeapon.DEBUG.ToString()),
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.DEBUG = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "enable_client_authority",
			Parent = "mountedweapon",
			FullName = "mountedweapon.enable_client_authority",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::MountedWeapon.ENABLE_CLIENT_AUTHORITY.ToString()),
			SetOveride = delegate(string str)
			{
				global::MountedWeapon.ENABLE_CLIENT_AUTHORITY = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "serverprofile",
			Parent = "networkprofiler",
			FullName = "networkprofiler.serverprofile",
			ServerAdmin = true,
			Description = "networkprofiler.serverprofile [time to profile(in seconds), min(0.1), max(1000), float]",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::NetworkProfiler.ServerProfile(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "update",
			Parent = "note",
			FullName = "note.update",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::note.update(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleeperhostiledelay",
			Parent = "npcautoturret",
			FullName = "npcautoturret.sleeperhostiledelay",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Description = "How many seconds until a sleeping player is considered hostile",
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::NPCAutoTurret.sleeperhostiledelay.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCAutoTurret.sleeperhostiledelay = str.ToFloat(0f);
			},
			Default = "1200"
		},
		new ConsoleSystem.Command
		{
			Name = "addhours",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.addhours",
			ServerAdmin = true,
			Description = "Simulates the provided number of hours passing in the vending machine system",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::NPCVendingMachine.addHours(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dynamicpricingenabled",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.dynamicpricingenabled",
			ServerAdmin = true,
			Saved = true,
			Description = "Whether to run the the dynamic pricing system",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.DynamicPricingEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.DynamicPricingEnabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maximumpricemultiplier",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.maximumpricemultiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "The maximum point that a price can increase to (2 = 200%)",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.MaximumPriceMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.MaximumPriceMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minimumpricemultiplier",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.minimumpricemultiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "The Minimum point that the price can drop to (0.5 = 50% off)",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.MinimumPriceMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.MinimumPriceMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pricedecreaseamount",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.pricedecreaseamount",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to decrease the price for if it is underselling (0.05 = 5%)",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.PriceDecreaseAmount.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.PriceDecreaseAmount = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "priceincreaseamount",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.priceincreaseamount",
			ServerAdmin = true,
			Saved = true,
			Description = "How much to increase the price by if it is selling a lot (0.05 = 5%)",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.PriceIncreaseAmount.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.PriceIncreaseAmount = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "priceupdatefrequencybiweekly",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.priceupdatefrequencybiweekly",
			ServerAdmin = true,
			Saved = true,
			Description = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.PriceUpdateFrequencyBiWeekly.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.PriceUpdateFrequencyBiWeekly = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "priceupdatefrequencydefault",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.priceupdatefrequencydefault",
			ServerAdmin = true,
			Saved = true,
			Description = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.PriceUpdateFrequencyDefault.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.PriceUpdateFrequencyDefault = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "priceupdatefrequencyweekly",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.priceupdatefrequencyweekly",
			ServerAdmin = true,
			Saved = true,
			Description = "How many realtime hours are checked when looking for price increases. Max 72 (10 days), min 0.5 (half an hour)",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.PriceUpdateFrequencyWeekly.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.PriceUpdateFrequencyWeekly = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printallpricechanges",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.printallpricechanges",
			ServerAdmin = true,
			Description = "Print out all current price changes on the server",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::NPCVendingMachine.printAllPriceChanges(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetdynamicpricing",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.resetdynamicpricing",
			ServerAdmin = true,
			Description = "Resets the state of all discounts and surcharges from NPC vending machines",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::NPCVendingMachine.resetDynamicPricing();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "resetfrequencytags",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.resetfrequencytags",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::NPCVendingMachine.ResetFrequencyTags(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "startingpricemultiplier",
			Parent = "npcvendingmachine",
			FullName = "npcvendingmachine.startingpricemultiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "What discount surcharge should be applied to items when the server starts",
			Variable = true,
			GetOveride = (() => global::NPCVendingMachine.StartingPriceMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::NPCVendingMachine.StartingPriceMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "bypassrepack",
			Parent = "parachute",
			FullName = "parachute.bypassrepack",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::Parachute.BypassRepack.ToString()),
			SetOveride = delegate(string str)
			{
				global::Parachute.BypassRepack = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "landinganimations",
			Parent = "parachute",
			FullName = "parachute.landinganimations",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::Parachute.LandingAnimations.ToString()),
			SetOveride = delegate(string str)
			{
				global::Parachute.LandingAnimations = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "flee_damage_percentage",
			Parent = "patrolhelicopterai",
			FullName = "patrolhelicopterai.flee_damage_percentage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PatrolHelicopterAI.flee_damage_percentage.ToString()),
			SetOveride = delegate(string str)
			{
				global::PatrolHelicopterAI.flee_damage_percentage = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "monument_crash",
			Parent = "patrolhelicopterai",
			FullName = "patrolhelicopterai.monument_crash",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PatrolHelicopterAI.monument_crash.ToString()),
			SetOveride = delegate(string str)
			{
				global::PatrolHelicopterAI.monument_crash = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "use_danger_zones",
			Parent = "patrolhelicopterai",
			FullName = "patrolhelicopterai.use_danger_zones",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PatrolHelicopterAI.use_danger_zones.ToString()),
			SetOveride = delegate(string str)
			{
				global::PatrolHelicopterAI.use_danger_zones = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "controldistance",
			Parent = "petbrain",
			FullName = "petbrain.controldistance",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::PetBrain.ControlDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::PetBrain.ControlDistance = str.ToFloat(0f);
			},
			Default = "100"
		},
		new ConsoleSystem.Command
		{
			Name = "drownindeepwater",
			Parent = "petbrain",
			FullName = "petbrain.drownindeepwater",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PetBrain.DrownInDeepWater.ToString()),
			SetOveride = delegate(string str)
			{
				global::PetBrain.DrownInDeepWater = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drowntimer",
			Parent = "petbrain",
			FullName = "petbrain.drowntimer",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PetBrain.DrownTimer.ToString()),
			SetOveride = delegate(string str)
			{
				global::PetBrain.DrownTimer = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "idlewhenownermounted",
			Parent = "petbrain",
			FullName = "petbrain.idlewhenownermounted",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PetBrain.IdleWhenOwnerMounted.ToString()),
			SetOveride = delegate(string str)
			{
				global::PetBrain.IdleWhenOwnerMounted = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "idlewhenownerofflineordead",
			Parent = "petbrain",
			FullName = "petbrain.idlewhenownerofflineordead",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PetBrain.IdleWhenOwnerOfflineOrDead.ToString()),
			SetOveride = delegate(string str)
			{
				global::PetBrain.IdleWhenOwnerOfflineOrDead = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "angular_drag_override",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.angular_drag_override",
			ServerAdmin = true,
			Saved = true,
			Description = "Override for rigidbody angular drag. Set to -1 to disable.",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.angular_drag_override.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.angular_drag_override = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drag_override",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.drag_override",
			ServerAdmin = true,
			Saved = true,
			Description = "Override for rigidbody drag. Set to -1 to disable.",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.drag_override.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.drag_override = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_tumbling_force",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.max_tumbling_force",
			ServerAdmin = true,
			Saved = true,
			Description = "Maximum force applied on collision to cause tumbling",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.max_tumbling_force.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.max_tumbling_force = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "min_tumbling_force",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.min_tumbling_force",
			ServerAdmin = true,
			Saved = true,
			Description = "Minimum force applied on collision to cause tumbling",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.min_tumbling_force.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.min_tumbling_force = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "player_impulse_multiplier",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.player_impulse_multiplier",
			ServerAdmin = true,
			Saved = true,
			Description = "Multiplier for impulse applied to players when ragdolled by this entity",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.player_impulse_multiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.player_impulse_multiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tumbling_force_cone_angle",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.tumbling_force_cone_angle",
			ServerAdmin = true,
			Saved = true,
			Description = "Cone angle in degrees for randomizing tumbling force direction",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.tumbling_force_cone_angle.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.tumbling_force_cone_angle = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "velocity_threshold_for_tumbling_force",
			Parent = "physicstumblingentity",
			FullName = "physicstumblingentity.velocity_threshold_for_tumbling_force",
			ServerAdmin = true,
			Saved = true,
			Description = "Minimum velocity required for an object to get tumbling force applied on collision",
			Variable = true,
			GetOveride = (() => global::PhysicsTumblingEntity.velocity_threshold_for_tumbling_force.ToString()),
			SetOveride = delegate(string str)
			{
				global::PhysicsTumblingEntity.velocity_threshold_for_tumbling_force = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidetestdistance",
			Parent = "planterbox",
			FullName = "planterbox.outsidetestdistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlanterBox.outsideTestDistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlanterBox.outsideTestDistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepsearespawnchecktimer",
			Parent = "planterboxstatic",
			FullName = "planterboxstatic.deepsearespawnchecktimer",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlanterBoxStatic.DeepSeaRespawnCheckTimer.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlanterBoxStatic.DeepSeaRespawnCheckTimer = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "favourablegenechance",
			Parent = "planterboxstatic",
			FullName = "planterboxstatic.favourablegenechance",
			ServerAdmin = true,
			Description = "Chance of a favourable gene being picked [0-1]. Setting this to 0 does not ensure no favourable genes are picked up, but it greatly reduces the chances.",
			Variable = true,
			GetOveride = (() => global::PlanterBoxStatic.FavourableGeneChance.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlanterBoxStatic.FavourableGeneChance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "aboardplayercheckinterval",
			Parent = "playerboat",
			FullName = "playerboat.aboardplayercheckinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.AboardPlayerCheckInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.AboardPlayerCheckInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "anchoreddriftdelayseconds",
			Parent = "playerboat",
			FullName = "playerboat.anchoreddriftdelayseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.AnchoredDriftDelaySeconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.AnchoredDriftDelaySeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "corpseseconds",
			Parent = "playerboat",
			FullName = "playerboat.corpseseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.corpseseconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.corpseseconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugvis",
			Parent = "playerboat",
			FullName = "playerboat.debugvis",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.DebugVis.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.DebugVis = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decayminutes",
			Parent = "playerboat",
			FullName = "playerboat.decayminutes",
			ServerAdmin = true,
			Description = "How long before a boat loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::PlayerBoat.decayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.decayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decaystartdelayminutes",
			Parent = "playerboat",
			FullName = "playerboat.decaystartdelayminutes",
			ServerAdmin = true,
			Description = "How long until decay begins after the boat was last used",
			Variable = true,
			GetOveride = (() => global::PlayerBoat.decaystartdelayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.decaystartdelayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "deepseatransitionpowerdowngraceduration",
			Parent = "playerboat",
			FullName = "playerboat.deepseatransitionpowerdowngraceduration",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.DeepSeaTransitionPowerDownGraceDuration.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.DeepSeaTransitionPowerDownGraceDuration = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "editenabled",
			Parent = "playerboat",
			FullName = "playerboat.editenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.EditEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.EditEnabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "enginepositioninfluences",
			Parent = "playerboat",
			FullName = "playerboat.enginepositioninfluences",
			ServerAdmin = true,
			Description = "0 - 1",
			Variable = true,
			GetOveride = (() => global::PlayerBoat.EnginePositionInfluences.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.EnginePositionInfluences = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "finisheditingenabled",
			Parent = "playerboat",
			FullName = "playerboat.finisheditingenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.FinishEditingEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.FinishEditingEnabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "hammerrepairenabled",
			Parent = "playerboat",
			FullName = "playerboat.hammerrepairenabled",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.HammerRepairEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.HammerRepairEnabled = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "kill_all_above_block_count",
			Parent = "playerboat",
			FullName = "playerboat.kill_all_above_block_count",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.kill_all_above_block_count(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "kill_all_above_deployable_count",
			Parent = "playerboat",
			FullName = "playerboat.kill_all_above_deployable_count",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.kill_all_above_deployable_count(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "lookatdragbyangle",
			Parent = "playerboat",
			FullName = "playerboat.lookatdragbyangle",
			ServerAdmin = true,
			ClientAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.LookAtDragByAngle(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxblockcount",
			Parent = "playerboat",
			FullName = "playerboat.maxblockcount",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxBlockCount = global::PlayerBoat.MaxBlockCount;
				if (maxBlockCount < -1 || maxBlockCount > 127)
				{
					return maxBlockCount.ToString();
				}
				return Memoized.IntToString.Get(maxBlockCount);
			},
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.MaxBlockCount = str.ToInt(0);
			},
			Default = "180"
		},
		new ConsoleSystem.Command
		{
			Name = "maxdeployablecount",
			Parent = "playerboat",
			FullName = "playerboat.maxdeployablecount",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxDeployableCount = global::PlayerBoat.MaxDeployableCount;
				if (maxDeployableCount < -1 || maxDeployableCount > 127)
				{
					return maxDeployableCount.ToString();
				}
				return Memoized.IntToString.Get(maxDeployableCount);
			},
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.MaxDeployableCount = str.ToInt(0);
			},
			Default = "120"
		},
		new ConsoleSystem.Command
		{
			Name = "powerdownonnoplayers",
			Parent = "playerboat",
			FullName = "playerboat.powerdownonnoplayers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.PowerdownOnNoPlayers.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.PowerdownOnNoPlayers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "print_stats",
			Parent = "playerboat",
			FullName = "playerboat.print_stats",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.print_stats(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sailpositioninfluence",
			Parent = "playerboat",
			FullName = "playerboat.sailpositioninfluence",
			ServerAdmin = true,
			Description = "0 - 1",
			Variable = true,
			GetOveride = (() => global::PlayerBoat.SailPositionInfluence.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.SailPositionInfluence = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setsailsopen",
			Parent = "playerboat",
			FullName = "playerboat.setsailsopen",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.SetSailsOpen(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sink",
			Parent = "playerboat",
			FullName = "playerboat.sink",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::PlayerBoat.Sink(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "velocitymax",
			Parent = "playerboat",
			FullName = "playerboat.velocitymax",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::PlayerBoat.VelocityMax.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerBoat.VelocityMax = str.ToFloat(0f);
			},
			Default = "15"
		},
		new ConsoleSystem.Command
		{
			Name = "insidedecayminutes",
			Parent = "playerhelicopter",
			FullName = "playerhelicopter.insidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a player helicopter loses all its health while indoors",
			Variable = true,
			GetOveride = (() => global::PlayerHelicopter.insidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerHelicopter.insidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "playerhelicopter",
			FullName = "playerhelicopter.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a player helicopter loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::PlayerHelicopter.outsidedecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerHelicopter.outsidedecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "directionaldropenabled",
			Parent = "playerinventory",
			FullName = "playerinventory.directionaldropenabled",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerInventory.directionalDropEnabled.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerInventory.directionalDropEnabled = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forcebirthday",
			Parent = "playerinventory",
			FullName = "playerinventory.forcebirthday",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::PlayerInventory.forceBirthday.ToString()),
			SetOveride = delegate(string str)
			{
				global::PlayerInventory.forceBirthday = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "polarbear",
			FullName = "polarbear.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Polarbear.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Polarbear.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "materialtoradsratio",
			Parent = "radiation",
			FullName = "radiation.materialtoradsratio",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Radiation.materialToRadsRatio.ToString()),
			SetOveride = delegate(string str)
			{
				global::Radiation.materialToRadsRatio = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "water_inventory_damage",
			Parent = "radiation",
			FullName = "radiation.water_inventory_damage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Radiation.water_inventory_damage.ToString()),
			SetOveride = delegate(string str)
			{
				global::Radiation.water_inventory_damage = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "water_loot_damage",
			Parent = "radiation",
			FullName = "radiation.water_loot_damage",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Radiation.water_loot_damage.ToString()),
			SetOveride = delegate(string str)
			{
				global::Radiation.water_loot_damage = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reclaim_expire_minutes",
			Parent = "reclaimmanager",
			FullName = "reclaimmanager.reclaim_expire_minutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::ReclaimManager.reclaim_expire_minutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::ReclaimManager.reclaim_expire_minutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "acceptinvite",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.acceptinvite",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.acceptinvite(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "addtoteam",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.addtoteam",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.addtoteam(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "contacts",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.contacts",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::RelationshipManager.contacts.ToString()),
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.contacts = str.ToBool();
			},
			Default = "true"
		},
		new ConsoleSystem.Command
		{
			Name = "createandaddtoteam",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.createandaddtoteam",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::RelationshipManager.createAndAddToTeam(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "fakeinvite",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.fakeinvite",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.fakeinvite(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forgetafterminutes",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.forgetafterminutes",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int forgetafterminutes = global::RelationshipManager.forgetafterminutes;
				if (forgetafterminutes < -1 || forgetafterminutes > 127)
				{
					return forgetafterminutes.ToString();
				}
				return Memoized.IntToString.Get(forgetafterminutes);
			},
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.forgetafterminutes = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "kickmember",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.kickmember",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.kickmember(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "leaveteam",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.leaveteam",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.leaveteam(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxplayerrelationships",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.maxplayerrelationships",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxplayerrelationships = global::RelationshipManager.maxplayerrelationships;
				if (maxplayerrelationships < -1 || maxplayerrelationships > 127)
				{
					return maxplayerrelationships.ToString();
				}
				return Memoized.IntToString.Get(maxplayerrelationships);
			},
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.maxplayerrelationships = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxteamsize",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.maxteamsize",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxTeamSize = global::RelationshipManager.maxTeamSize;
				if (maxTeamSize < -1 || maxTeamSize > 127)
				{
					return maxTeamSize.ToString();
				}
				return Memoized.IntToString.Get(maxTeamSize);
			},
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.maxTeamSize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mugshotupdateinterval",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.mugshotupdateinterval",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::RelationshipManager.mugshotUpdateInterval.ToString()),
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.mugshotUpdateInterval = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "promote",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.promote",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.promote(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "promote_id",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.promote_id",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.promote_id(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rejectinvite",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.rejectinvite",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.rejectinvite(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "seendistance",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.seendistance",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::RelationshipManager.seendistance.ToString()),
			SetOveride = delegate(string str)
			{
				global::RelationshipManager.seendistance = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sendinvite",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.sendinvite",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.sendinvite(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sendofflineinvite",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.sendofflineinvite",
			ServerUser = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.sendofflineinvite(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sleeptoggle",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.sleeptoggle",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.sleeptoggle(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "trycreateteam",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.trycreateteam",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.trycreateteam(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipe_all_contacts",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.wipe_all_contacts",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.wipe_all_contacts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipecontacts",
			Parent = "relationshipmanager",
			FullName = "relationshipmanager.wipecontacts",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RelationshipManager.wipecontacts(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "rhibpopulation",
			Parent = "rhib",
			FullName = "rhib.rhibpopulation",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::RHIB.rhibpopulation.ToString()),
			SetOveride = delegate(string str)
			{
				global::RHIB.rhibpopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autoavoidance",
			Parent = "ridablehorse",
			FullName = "ridablehorse.autoavoidance",
			ServerAdmin = true,
			ClientAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.autoAvoidance.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.autoAvoidance = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "debug",
			Parent = "ridablehorse",
			FullName = "ridablehorse.debug",
			ServerAdmin = true,
			ClientAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.debug.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.debug = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "decayminutes",
			Parent = "ridablehorse",
			FullName = "ridablehorse.decayminutes",
			ServerAdmin = true,
			Description = "How long before a horse dies unattended",
			Variable = true,
			GetOveride = (() => global::RidableHorse.decayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.decayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dungtimescale",
			Parent = "ridablehorse",
			FullName = "ridablehorse.dungtimescale",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.dungTimeScale.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.dungTimeScale = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "groundangleupdaterate",
			Parent = "ridablehorse",
			FullName = "ridablehorse.groundangleupdaterate",
			ServerAdmin = true,
			ClientAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.groundAngleUpdateRate.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.groundAngleUpdateRate = str.ToFloat(0f);
			},
			Default = "0.05"
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "ridablehorse",
			FullName = "ridablehorse.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ragdoll",
			Parent = "ridablehorse",
			FullName = "ridablehorse.ragdoll",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RidableHorse.Ragdoll(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setforsale",
			Parent = "ridablehorse",
			FullName = "ridablehorse.setforsale",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RidableHorse.SetForSale(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sethorsebreed",
			Parent = "ridablehorse",
			FullName = "ridablehorse.sethorsebreed",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RidableHorse.SetHorseBreed(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "throttledgroundangleupdate",
			Parent = "ridablehorse",
			FullName = "ridablehorse.throttledgroundangleupdate",
			ServerAdmin = true,
			ClientAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::RidableHorse.throttledGroundAngleUpdate.ToString()),
			SetOveride = delegate(string str)
			{
				global::RidableHorse.throttledGroundAngleUpdate = str.ToBool();
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "ai_dormant",
			Parent = "aimanager",
			FullName = "aimanager.ai_dormant",
			ServerAdmin = true,
			Description = "If ai_dormant is true, any npc outside the range of players will render itself dormant and take up less resources, but wildlife won't simulate as well.",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_dormant.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_dormant = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_dormant_max_wakeup_per_tick",
			Parent = "aimanager",
			FullName = "aimanager.ai_dormant_max_wakeup_per_tick",
			ServerAdmin = true,
			Description = "ai_dormant_max_wakeup_per_tick defines the maximum number of dormant agents we will wake up in a single tick. (default: 30)",
			Variable = true,
			GetOveride = delegate()
			{
				int ai_dormant_max_wakeup_per_tick = Rust.Ai.AiManager.ai_dormant_max_wakeup_per_tick;
				if (ai_dormant_max_wakeup_per_tick < -1 || ai_dormant_max_wakeup_per_tick > 127)
				{
					return ai_dormant_max_wakeup_per_tick.ToString();
				}
				return Memoized.IntToString.Get(ai_dormant_max_wakeup_per_tick);
			},
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_dormant_max_wakeup_per_tick = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_htn_animal_tick_budget",
			Parent = "aimanager",
			FullName = "aimanager.ai_htn_animal_tick_budget",
			ServerAdmin = true,
			Description = "ai_htn_animal_tick_budget defines the maximum amount of milliseconds ticking htn animal agents are allowed to consume. (default: 4 ms)",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_htn_animal_tick_budget.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_htn_animal_tick_budget = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_htn_player_junkpile_tick_budget",
			Parent = "aimanager",
			FullName = "aimanager.ai_htn_player_junkpile_tick_budget",
			ServerAdmin = true,
			Description = "ai_htn_player_junkpile_tick_budget defines the maximum amount of milliseconds ticking htn player junkpile agents are allowed to consume. (default: 4 ms)",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_htn_player_junkpile_tick_budget.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_htn_player_junkpile_tick_budget = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_htn_player_tick_budget",
			Parent = "aimanager",
			FullName = "aimanager.ai_htn_player_tick_budget",
			ServerAdmin = true,
			Description = "ai_htn_player_tick_budget defines the maximum amount of milliseconds ticking htn player agents are allowed to consume. (default: 4 ms)",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_htn_player_tick_budget.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_htn_player_tick_budget = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_htn_use_agency_tick",
			Parent = "aimanager",
			FullName = "aimanager.ai_htn_use_agency_tick",
			ServerAdmin = true,
			Description = "If ai_htn_use_agency_tick is true, the ai manager's agency system will tick htn agents at the ms budgets defined in ai_htn_player_tick_budget and ai_htn_animal_tick_budget. If it's false, each agent registers with the invoke system individually, with no frame-budget restrictions. (default: true)",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_htn_use_agency_tick.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_htn_use_agency_tick = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "ai_to_player_distance_wakeup_range",
			Parent = "aimanager",
			FullName = "aimanager.ai_to_player_distance_wakeup_range",
			ServerAdmin = true,
			Description = "If an agent is beyond this distance to a player, it's flagged for becoming dormant.",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.ai_to_player_distance_wakeup_range.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.ai_to_player_distance_wakeup_range = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_disable",
			Parent = "aimanager",
			FullName = "aimanager.nav_disable",
			ServerAdmin = true,
			Description = "If set to true the navmesh won't generate.. which means Ai that uses the navmesh won't be able to move",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.nav_disable.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.nav_disable = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_obstacles_carve_state",
			Parent = "aimanager",
			FullName = "aimanager.nav_obstacles_carve_state",
			ServerAdmin = true,
			Description = "nav_obstacles_carve_state defines which obstacles can carve the terrain. 0 - No carving, 1 - Only player construction carves, 2 - All obstacles carve.",
			Variable = true,
			GetOveride = delegate()
			{
				int nav_obstacles_carve_state = Rust.Ai.AiManager.nav_obstacles_carve_state;
				if (nav_obstacles_carve_state < -1 || nav_obstacles_carve_state > 127)
				{
					return nav_obstacles_carve_state.ToString();
				}
				return Memoized.IntToString.Get(nav_obstacles_carve_state);
			},
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.nav_obstacles_carve_state = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "nav_wait",
			Parent = "aimanager",
			FullName = "aimanager.nav_wait",
			ServerAdmin = true,
			Description = "If true we'll wait for the navmesh to generate before completely starting the server. This might cause your server to hitch and lag as it generates in the background.",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.nav_wait.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.nav_wait = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "pathfindingiterationsperframe",
			Parent = "aimanager",
			FullName = "aimanager.pathfindingiterationsperframe",
			ServerAdmin = true,
			Description = "The maximum amount of nodes processed each frame in the asynchronous pathfinding process. Increasing this value will cause the paths to be processed faster, but can cause some hiccups in frame rate. Default value is 100, a good range for tuning is between 50 and 500.",
			Variable = true,
			GetOveride = delegate()
			{
				int pathfindingIterationsPerFrame = Rust.Ai.AiManager.pathfindingIterationsPerFrame;
				if (pathfindingIterationsPerFrame < -1 || pathfindingIterationsPerFrame > 127)
				{
					return pathfindingIterationsPerFrame.ToString();
				}
				return Memoized.IntToString.Get(pathfindingIterationsPerFrame);
			},
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.pathfindingIterationsPerFrame = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setdestination_navmesh_failsafe",
			Parent = "aimanager",
			FullName = "aimanager.setdestination_navmesh_failsafe",
			ServerAdmin = true,
			Description = "If set to true, npcs will attempt to place themselves on the navmesh if not on a navmesh when set destination is called.",
			Variable = true,
			GetOveride = (() => Rust.Ai.AiManager.setdestination_navmesh_failsafe.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.AiManager.setdestination_navmesh_failsafe = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cover_point_sample_step_height",
			Parent = "coverpointvolume",
			FullName = "coverpointvolume.cover_point_sample_step_height",
			ServerAdmin = true,
			Description = "cover_point_sample_step_height defines the height of the steps we do vertically for the cover point volume's cover point generation (smaller steps gives more accurate cover points, but at a higher processing cost). (default: 2.0)",
			Variable = true,
			GetOveride = (() => Rust.Ai.CoverPointVolume.cover_point_sample_step_height.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.CoverPointVolume.cover_point_sample_step_height = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cover_point_sample_step_size",
			Parent = "coverpointvolume",
			FullName = "coverpointvolume.cover_point_sample_step_size",
			ServerAdmin = true,
			Description = "cover_point_sample_step_size defines the size of the steps we do horizontally for the cover point volume's cover point generation (smaller steps gives more accurate cover points, but at a higher processing cost). (default: 6.0)",
			Variable = true,
			GetOveride = (() => Rust.Ai.CoverPointVolume.cover_point_sample_step_size.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.CoverPointVolume.cover_point_sample_step_size = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "showclawmarks",
			Parent = "clawmarkspawner",
			FullName = "clawmarkspawner.showclawmarks",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				Rust.Ai.Gen2.ClawMarkSpawner.ShowClawMarks(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "crocodile",
			FullName = "crocodile.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.Crocodile.Population.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.Crocodile.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "panther",
			FullName = "panther.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.Panther.Population.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.Panther.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxrefreshintervalseconds",
			Parent = "sensecomponent",
			FullName = "sensecomponent.maxrefreshintervalseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.SenseComponent.maxRefreshIntervalSeconds.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.SenseComponent.maxRefreshIntervalSeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minrefreshintervalseconds",
			Parent = "sensecomponent",
			FullName = "sensecomponent.minrefreshintervalseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.SenseComponent.minRefreshIntervalSeconds.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.SenseComponent.minRefreshIntervalSeconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "tiger",
			FullName = "tiger.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.Tiger.Population.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.Tiger.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "chargerange",
			Parent = "tigerfsm",
			FullName = "tigerfsm.chargerange",
			ServerAdmin = true,
			Description = "The range at which the tiger will charge instead of fleeing if aimed at",
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.TigerFSM.chargeRange.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.TigerFSM.chargeRange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "minangle",
			Parent = "tigersneaktelegraphgrowl",
			FullName = "tigersneaktelegraphgrowl.minangle",
			ServerAdmin = true,
			Description = "Minimum angle for the tiger to growl when stalking a player",
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.TigerSneakTelegraphGrowl.minAngle.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.TigerSneakTelegraphGrowl.minAngle = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "mintimebetweengrowls",
			Parent = "tigersneaktelegraphgrowl",
			FullName = "tigersneaktelegraphgrowl.mintimebetweengrowls",
			ServerAdmin = true,
			Description = "Time between growls when stalking a player",
			Variable = true,
			GetOveride = (() => Rust.Ai.Gen2.TigerSneakTelegraphGrowl.minTimeBetweenGrowls.ToString()),
			SetOveride = delegate(string str)
			{
				Rust.Ai.Gen2.TigerSneakTelegraphGrowl.minTimeBetweenGrowls = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "level",
			Parent = "log",
			FullName = "log.level",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::RustLog.Level(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "autoreloaddelay",
			Parent = "samsite",
			FullName = "samsite.autoreloaddelay",
			ServerAdmin = true,
			Description = "Delay before SAM sites that haven't shot a target will auto-reload",
			Variable = true,
			GetOveride = (() => global::SamSite.autoreloaddelay.ToString()),
			SetOveride = delegate(string str)
			{
				global::SamSite.autoreloaddelay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "staticrepairseconds",
			Parent = "samsite",
			FullName = "samsite.staticrepairseconds",
			ServerAdmin = true,
			Description = "how long until static sam sites auto repair",
			Variable = true,
			GetOveride = (() => global::SamSite.staticrepairseconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::SamSite.staticrepairseconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "altitudeaboveterrain",
			Parent = "santasleigh",
			FullName = "santasleigh.altitudeaboveterrain",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::SantaSleigh.altitudeAboveTerrain.ToString()),
			SetOveride = delegate(string str)
			{
				global::SantaSleigh.altitudeAboveTerrain = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "desiredaltitude",
			Parent = "santasleigh",
			FullName = "santasleigh.desiredaltitude",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::SantaSleigh.desiredAltitude.ToString()),
			SetOveride = delegate(string str)
			{
				global::SantaSleigh.desiredAltitude = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "drop",
			Parent = "santasleigh",
			FullName = "santasleigh.drop",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::SantaSleigh.drop(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "scraptransporthelicopter",
			FullName = "scraptransporthelicopter.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::ScrapTransportHelicopter.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::ScrapTransportHelicopter.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "occlusionvalidategroups",
			Parent = "serverocclusion",
			FullName = "serverocclusion.occlusionvalidategroups",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::ServerOcclusion.OcclusionValidateGroups(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "serverocclusiondebug",
			Parent = "serverocclusion",
			FullName = "serverocclusion.serverocclusiondebug",
			ServerAdmin = true,
			Description = "Tests occlusion visibility between two positions",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::ServerOcclusion.serverocclusiondebug(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "infiniteshieldblock",
			Parent = "shield",
			FullName = "shield.infiniteshieldblock",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::Shield.InfiniteShieldBlock.ToString()),
			SetOveride = delegate(string str)
			{
				global::Shield.InfiniteShieldBlock = str.ToBool();
			},
			Default = "False"
		},
		new ConsoleSystem.Command
		{
			Name = "disable",
			Parent = "simpleshark",
			FullName = "simpleshark.disable",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::SimpleShark.disable.ToString()),
			SetOveride = delegate(string str)
			{
				global::SimpleShark.disable = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "forcesurfaceamount",
			Parent = "simpleshark",
			FullName = "simpleshark.forcesurfaceamount",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::SimpleShark.forceSurfaceAmount.ToString()),
			SetOveride = delegate(string str)
			{
				global::SimpleShark.forceSurfaceAmount = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "assigntoplayer",
			Parent = "sleepingbag",
			FullName = "sleepingbag.assigntoplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::SleepingBag.AssignToPlayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearfromplayer",
			Parent = "sleepingbag",
			FullName = "sleepingbag.clearfromplayer",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::SleepingBag.ClearFromPlayer(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "useteamlabels",
			Parent = "sleepingbag",
			FullName = "sleepingbag.useteamlabels",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::SleepingBag.UseTeamLabels.ToString()),
			SetOveride = delegate(string str)
			{
				global::SleepingBag.UseTeamLabels = str.ToBool();
			},
			Default = "True"
		},
		new ConsoleSystem.Command
		{
			Name = "forcepayoutindex",
			Parent = "slotmachine",
			FullName = "slotmachine.forcepayoutindex",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int forcePayoutIndex = global::SlotMachine.ForcePayoutIndex;
				if (forcePayoutIndex < -1 || forcePayoutIndex > 127)
				{
					return forcePayoutIndex.ToString();
				}
				return Memoized.IntToString.Get(forcePayoutIndex);
			},
			SetOveride = delegate(string str)
			{
				global::SlotMachine.ForcePayoutIndex = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "snakehazard",
			FullName = "snakehazard.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::SnakeHazard.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::SnakeHazard.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowpassengeronly",
			Parent = "snowmobile",
			FullName = "snowmobile.allowpassengeronly",
			ServerAdmin = true,
			Description = "Allow mounting as a passenger when there's no driver",
			Variable = true,
			GetOveride = (() => global::Snowmobile.allowPassengerOnly.ToString()),
			SetOveride = delegate(string str)
			{
				global::Snowmobile.allowPassengerOnly = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allterrain",
			Parent = "snowmobile",
			FullName = "snowmobile.allterrain",
			ServerAdmin = true,
			Description = "If true, snowmobile goes fast on all terrain types",
			Variable = true,
			GetOveride = (() => global::Snowmobile.allTerrain.ToString()),
			SetOveride = delegate(string str)
			{
				global::Snowmobile.allTerrain = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "outsidedecayminutes",
			Parent = "snowmobile",
			FullName = "snowmobile.outsidedecayminutes",
			ServerAdmin = true,
			Description = "How long before a snowmobile loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::Snowmobile.outsideDecayMinutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::Snowmobile.outsideDecayMinutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "sunupdatebudgetms",
			Parent = "solarpanel",
			FullName = "solarpanel.sunupdatebudgetms",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::SolarPanel.sunUpdateBudgetMs.ToString()),
			SetOveride = delegate(string str)
			{
				global::SolarPanel.sunUpdateBudgetMs = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "stag",
			FullName = "stag.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Stag.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Stag.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reveal_tick_rate",
			Parent = "stash",
			FullName = "stash.reveal_tick_rate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::StashContainer.PlayerDetectionTickRate.ToString()),
			SetOveride = delegate(string str)
			{
				global::StashContainer.PlayerDetectionTickRate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "canrequireauthifnolock",
			Parent = "storagecontainer",
			FullName = "storagecontainer.canrequireauthifnolock",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::StorageContainer.canRequireAuthIfNoLock.ToString()),
			SetOveride = delegate(string str)
			{
				global::StorageContainer.canRequireAuthIfNoLock = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "corpseitemssavedpercent",
			Parent = "storagecontainer",
			FullName = "storagecontainer.corpseitemssavedpercent",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::StorageContainer.corpseItemsSavedPercent.ToString()),
			SetOveride = delegate(string str)
			{
				global::StorageContainer.corpseItemsSavedPercent = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "dropcorpseondeath",
			Parent = "storagecontainer",
			FullName = "storagecontainer.dropcorpseondeath",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::StorageContainer.dropCorpseOnDeath.ToString()),
			SetOveride = delegate(string str)
			{
				global::StorageContainer.dropCorpseOnDeath = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxcalllength",
			Parent = "telephonemanager",
			FullName = "telephonemanager.maxcalllength",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxCallLength = global::TelephoneManager.MaxCallLength;
				if (maxCallLength < -1 || maxCallLength > 127)
				{
					return maxCallLength.ToString();
				}
				return Memoized.IntToString.Get(maxCallLength);
			},
			SetOveride = delegate(string str)
			{
				global::TelephoneManager.MaxCallLength = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "maxconcurrentcalls",
			Parent = "telephonemanager",
			FullName = "telephonemanager.maxconcurrentcalls",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int maxConcurrentCalls = global::TelephoneManager.MaxConcurrentCalls;
				if (maxConcurrentCalls < -1 || maxConcurrentCalls > 127)
				{
					return maxConcurrentCalls.ToString();
				}
				return Memoized.IntToString.Get(maxConcurrentCalls);
			},
			SetOveride = delegate(string str)
			{
				global::TelephoneManager.MaxConcurrentCalls = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printallphones",
			Parent = "telephonemanager",
			FullName = "telephonemanager.printallphones",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::TelephoneManager.PrintAllPhones(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decayminutes",
			Parent = "traincar",
			FullName = "traincar.decayminutes",
			ServerAdmin = true,
			Description = "How long before a train car despawns",
			Variable = true,
			GetOveride = (() => global::TrainCar.decayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCar.decayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "killofftracktrains",
			Parent = "traincar",
			FullName = "traincar.killofftracktrains",
			ServerAdmin = true,
			Description = "Should train cars that are not spawned near train tracks be killed instantly (default = true)",
			Variable = true,
			GetOveride = (() => global::TrainCar.killofftracktrains.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCar.killofftracktrains = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "traincar",
			FullName = "traincar.population",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::TrainCar.population.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCar.population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "trainturretinaccuratepervelocity",
			Parent = "traincar",
			FullName = "traincar.trainturretinaccuratepervelocity",
			ServerAdmin = true,
			Description = "Chance to miss per m/s of velocity for turrets shooting players on moving trains",
			Variable = true,
			GetOveride = (() => global::TrainCar.TrainTurretInaccuratePerVelocity.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCar.TrainTurretInaccuratePerVelocity = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wagons_per_engine",
			Parent = "traincar",
			FullName = "traincar.wagons_per_engine",
			ServerAdmin = true,
			Description = "Ratio of wagons to train engines that spawn",
			Variable = true,
			GetOveride = delegate()
			{
				int wagons_per_engine = global::TrainCar.wagons_per_engine;
				if (wagons_per_engine < -1 || wagons_per_engine > 127)
				{
					return wagons_per_engine.ToString();
				}
				return Memoized.IntToString.Get(wagons_per_engine);
			},
			SetOveride = delegate(string str)
			{
				global::TrainCar.wagons_per_engine = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "decayminutesafterunload",
			Parent = "traincarunloadable",
			FullName = "traincarunloadable.decayminutesafterunload",
			ServerAdmin = true,
			Description = "How long before an unloadable train car despawns afer being unloaded",
			Variable = true,
			GetOveride = (() => global::TrainCarUnloadable.decayminutesafterunload.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCarUnloadable.decayminutesafterunload = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_couple_speed",
			Parent = "traincouplingcontroller",
			FullName = "traincouplingcontroller.max_couple_speed",
			ServerAdmin = true,
			Description = "Maximum difference in velocity for train cars to couple",
			Variable = true,
			GetOveride = (() => global::TrainCouplingController.max_couple_speed.ToString()),
			SetOveride = delegate(string str)
			{
				global::TrainCouplingController.max_couple_speed = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "alive_time_seconds",
			Parent = "travellingvendor",
			FullName = "travellingvendor.alive_time_seconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TravellingVendor.alive_time_seconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::TravellingVendor.alive_time_seconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "attempt_pullovers",
			Parent = "travellingvendor",
			FullName = "travellingvendor.attempt_pullovers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TravellingVendor.attempt_pullovers.ToString()),
			SetOveride = delegate(string str)
			{
				global::TravellingVendor.attempt_pullovers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_speed",
			Parent = "travellingvendor",
			FullName = "travellingvendor.max_speed",
			ServerAdmin = true,
			ClientAdmin = true,
			Client = true,
			Saved = true,
			Replicated = true,
			Variable = true,
			GetOveride = (() => global::TravellingVendor.max_speed.ToString()),
			SetOveride = delegate(string str)
			{
				global::TravellingVendor.max_speed = str.ToFloat(0f);
			},
			Default = "5"
		},
		new ConsoleSystem.Command
		{
			Name = "should_destroy_buildings",
			Parent = "travellingvendor",
			FullName = "travellingvendor.should_destroy_buildings",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TravellingVendor.should_destroy_buildings.ToString()),
			SetOveride = delegate(string str)
			{
				global::TravellingVendor.should_destroy_buildings = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "should_spawn",
			Parent = "travellingvendor",
			FullName = "travellingvendor.should_spawn",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TravellingVendor.should_spawn.ToString()),
			SetOveride = delegate(string str)
			{
				global::TravellingVendor.should_spawn = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawn",
			Parent = "travellingvendor",
			FullName = "travellingvendor.spawn",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::TravellingVendor.svspawntravellingvendor(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "startevent",
			Parent = "travellingvendor",
			FullName = "travellingvendor.startevent",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				string rval = global::TravellingVendor.svspawntravellingvendorevent(arg);
				arg.ReplyWithObject(rval);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "cellsize",
			Parent = "treemanager",
			FullName = "treemanager.cellsize",
			ServerAdmin = true,
			Description = "Define cell size(in m) of a grid for trees  - only has effect on world load and must be > 1. This affects how much data we send per tree cell(bigger the cell - more trees we have to send). The smaller the cell, the more cells we have to process and the more memory we need per player to track what's left to send(gridSize ^ 2 / 8 bytes). We readjust CellSize to ensure gridSize never exceeds 512.",
			Variable = true,
			GetOveride = delegate()
			{
				int cellSize = global::TreeManager.CellSize;
				if (cellSize < -1 || cellSize > 127)
				{
					return cellSize.ToString();
				}
				return Memoized.IntToString.Get(cellSize);
			},
			SetOveride = delegate(string str)
			{
				global::TreeManager.CellSize = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enabletreestreaming",
			Parent = "treemanager",
			FullName = "treemanager.enabletreestreaming",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TreeManager.EnableTreeStreaming.ToString()),
			SetOveride = delegate(string str)
			{
				global::TreeManager.EnableTreeStreaming = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerbudgetms",
			Parent = "treemanager",
			FullName = "treemanager.playerbudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TreeManager.PlayerBudgetMS.ToString()),
			SetOveride = delegate(string str)
			{
				global::TreeManager.PlayerBudgetMS = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "updatebudgetms",
			Parent = "treemanager",
			FullName = "treemanager.updatebudgetms",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TreeManager.UpdateBudgetMS.ToString()),
			SetOveride = delegate(string str)
			{
				global::TreeManager.UpdateBudgetMS = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "uselazyserialization",
			Parent = "treemanager",
			FullName = "treemanager.uselazyserialization",
			ServerAdmin = true,
			Description = "Instead of reserializing grid cell on every tree add/removal(which can cost 0.25ms on 4.5k world), defer it to the streaming update. This reduces amount of times we need to serialize the tree list, but causes the player queue to take longer to process, as that's where evaluation happens.",
			Variable = true,
			GetOveride = (() => global::TreeManager.UseLazySerialization.ToString()),
			SetOveride = delegate(string str)
			{
				global::TreeManager.UseLazySerialization = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearexcludelayers",
			Parent = "triggerbase",
			FullName = "triggerbase.clearexcludelayers",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::TriggerBase.ClearExcludeLayers();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setexcludelayers",
			Parent = "triggerbase",
			FullName = "triggerbase.setexcludelayers",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::TriggerBase.SetExcludeLayers();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "useexcludelayers",
			Parent = "triggerbase",
			FullName = "triggerbase.useexcludelayers",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::TriggerBase.UseExcludeLayers.ToString()),
			SetOveride = delegate(string str)
			{
				global::TriggerBase.UseExcludeLayers = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowtriggersleeping",
			Parent = "triggerparent",
			FullName = "triggerparent.allowtriggersleeping",
			ServerAdmin = true,
			Description = "Allow triggers to sleep if both they and their contents are stationary (TickMode 1 only)",
			Variable = true,
			GetOveride = (() => global::TriggerParent.AllowTriggerSleeping.ToString()),
			SetOveride = delegate(string str)
			{
				global::TriggerParent.AllowTriggerSleeping = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tickmode",
			Parent = "triggerparent",
			FullName = "triggerparent.tickmode",
			ServerAdmin = true,
			Description = "0 - old InvokeHandler, 1 - Jobs",
			Variable = true,
			GetOveride = delegate()
			{
				int tickMode = global::TriggerParent.TickMode;
				if (tickMode < -1 || tickMode > 127)
				{
					return tickMode.ToString();
				}
				return Memoized.IntToString.Get(tickMode);
			},
			SetOveride = delegate(string str)
			{
				global::TriggerParent.TickMode = str.ToInt(0);
			},
			Default = "1"
		},
		new ConsoleSystem.Command
		{
			Name = "useplayerv2shortcuts",
			Parent = "triggerparent",
			FullName = "triggerparent.useplayerv2shortcuts",
			ServerAdmin = true,
			Description = "Can we use cached state from ticks when UsePlayerUpdateJobs == 2",
			Variable = true,
			GetOveride = (() => global::TriggerParent.UsePlayerV2Shortcuts.ToString()),
			SetOveride = delegate(string str)
			{
				global::TriggerParent.UsePlayerV2Shortcuts = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "disable_delayed_exit",
			Parent = "triggerparentdelayedexit",
			FullName = "triggerparentdelayedexit.disable_delayed_exit",
			ServerAdmin = true,
			Description = "Makes TriggerParentDelayedExit act as a TriggerParent again",
			Variable = true,
			GetOveride = (() => global::TriggerParentDelayedExit.disable_delayed_exit.ToString()),
			SetOveride = delegate(string str)
			{
				global::TriggerParentDelayedExit.disable_delayed_exit = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tugcorpseseconds",
			Parent = "tugboat",
			FullName = "tugboat.tugcorpseseconds",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::Tugboat.tugcorpseseconds.ToString()),
			SetOveride = delegate(string str)
			{
				global::Tugboat.tugcorpseseconds = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tugdecayminutes",
			Parent = "tugboat",
			FullName = "tugboat.tugdecayminutes",
			ServerAdmin = true,
			Description = "How long before a tugboat loses all its health while outside",
			Variable = true,
			GetOveride = (() => global::Tugboat.tugdecayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::Tugboat.tugdecayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "tugdecaystartdelayminutes",
			Parent = "tugboat",
			FullName = "tugboat.tugdecaystartdelayminutes",
			ServerAdmin = true,
			Description = "How long until decay begins after the tugboat was last used",
			Variable = true,
			GetOveride = (() => global::Tugboat.tugdecaystartdelayminutes.ToString()),
			SetOveride = delegate(string str)
			{
				global::Tugboat.tugdecaystartdelayminutes = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "debugislandpositions",
			Parent = "tutorialisland",
			FullName = "tutorialisland.debugislandpositions",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::TutorialIsland.debugIslandPositions(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "enforcetrespasschecks",
			Parent = "tutorialisland",
			FullName = "tutorialisland.enforcetrespasschecks",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::TutorialIsland.EnforceTrespassChecks.ToString()),
			SetOveride = delegate(string str)
			{
				global::TutorialIsland.EnforceTrespassChecks = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "overridetutoriallocation",
			Parent = "tutorialisland",
			FullName = "tutorialisland.overridetutoriallocation",
			ServerAdmin = true,
			Description = "Will place the tutorial as close as possible to this pos, only for debugging",
			Variable = true,
			GetOveride = (() => global::TutorialIsland.OverrideTutorialLocation.ToString()),
			SetOveride = delegate(string str)
			{
				global::TutorialIsland.OverrideTutorialLocation = str.ToVector3();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "spawntutorialislandfornewplayer",
			Parent = "tutorialisland",
			FullName = "tutorialisland.spawntutorialislandfornewplayer",
			ServerAdmin = true,
			Saved = true,
			Variable = true,
			GetOveride = (() => global::TutorialIsland.SpawnTutorialIslandForNewPlayer.ToString()),
			SetOveride = delegate(string str)
			{
				global::TutorialIsland.SpawnTutorialIslandForNewPlayer = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "setisrecording",
			Parent = "vddraw",
			FullName = "vddraw.setisrecording",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::VDDraw.SetIsRecording(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearallvendingcustomerhistory",
			Parent = "vendingmachine",
			FullName = "vendingmachine.clearallvendingcustomerhistory",
			ServerAdmin = true,
			Description = "Wipe the backend customer stats data on all vending machines. Slow operation.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::VendingMachine.ClearAllVendingCustomerHistory();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clearallvendinghistory",
			Parent = "vendingmachine",
			FullName = "vendingmachine.clearallvendinghistory",
			ServerAdmin = true,
			Description = "Wipe the backend stats data on all vending machines. Slow operation.",
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::VendingMachine.ClearAllVendingHistory();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_history",
			Parent = "vendingmachine",
			FullName = "vendingmachine.max_history",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_history = global::VendingMachine.max_history;
				if (max_history < -1 || max_history > 127)
				{
					return max_history.ToString();
				}
				return Memoized.IntToString.Get(max_history);
			},
			SetOveride = delegate(string str)
			{
				global::VendingMachine.max_history = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_processed",
			Parent = "vendingmachine",
			FullName = "vendingmachine.max_processed",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_processed = global::VendingMachine.max_processed;
				if (max_processed < -1 || max_processed > 127)
				{
					return max_processed.ToString();
				}
				return Memoized.IntToString.Get(max_processed);
			},
			SetOveride = delegate(string str)
			{
				global::VendingMachine.max_processed = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "max_returned",
			Parent = "vendingmachine",
			FullName = "vendingmachine.max_returned",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int max_returned = global::VendingMachine.max_returned;
				if (max_returned < -1 || max_returned > 127)
				{
					return max_returned.ToString();
				}
				return Memoized.IntToString.Get(max_returned);
			},
			SetOveride = delegate(string str)
			{
				global::VendingMachine.max_returned = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "allowchaining",
			Parent = "vinemountable",
			FullName = "vinemountable.allowchaining",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::VineMountable.allowChaining.ToString()),
			SetOveride = delegate(string str)
			{
				global::VineMountable.allowChaining = str.ToBool();
			}
		},
		new ConsoleSystem.Command
		{
			Name = "racetimeout",
			Parent = "waypointrace",
			FullName = "waypointrace.racetimeout",
			ServerAdmin = true,
			Saved = true,
			Description = "How long a race can go until it times out (in seconds)",
			Variable = true,
			GetOveride = (() => global::WaypointRace.raceTimeout.ToString()),
			SetOveride = delegate(string str)
			{
				global::WaypointRace.raceTimeout = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "startrace",
			Parent = "waypointrace",
			FullName = "waypointrace.startrace",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::WaypointRace.startRace(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "chancetorepositionmultiplier",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.chancetorepositionmultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WildlifeHazard.ChanceToRepositionMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.ChanceToRepositionMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "clienttickrate",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.clienttickrate",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WildlifeHazard.ClientTickRate.ToString()),
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.ClientTickRate = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "reactiontimemultiplier",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.reactiontimemultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WildlifeHazard.ReactionTimeMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.ReactionTimeMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "repositionattempts",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.repositionattempts",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int repositionAttempts = global::WildlifeHazard.RepositionAttempts;
				if (repositionAttempts < -1 || repositionAttempts > 127)
				{
					return repositionAttempts.ToString();
				}
				return Memoized.IntToString.Get(repositionAttempts);
			},
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.RepositionAttempts = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "repositionradiusmultiplier",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.repositionradiusmultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WildlifeHazard.RepositionRadiusMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.RepositionRadiusMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "repositiontimermultiplier",
			Parent = "wildlifehazard",
			FullName = "wildlifehazard.repositiontimermultiplier",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WildlifeHazard.RepositionTimerMultiplier.ToString()),
			SetOveride = delegate(string str)
			{
				global::WildlifeHazard.RepositionTimerMultiplier = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "days_to_add_test",
			Parent = "wipetimer",
			FullName = "wipetimer.days_to_add_test",
			ServerAdmin = true,
			Variable = true,
			GetOveride = delegate()
			{
				int daysToAddTest = global::WipeTimer.daysToAddTest;
				if (daysToAddTest < -1 || daysToAddTest > 127)
				{
					return daysToAddTest.ToString();
				}
				return Memoized.IntToString.Get(daysToAddTest);
			},
			SetOveride = delegate(string str)
			{
				global::WipeTimer.daysToAddTest = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "hours_to_add_test",
			Parent = "wipetimer",
			FullName = "wipetimer.hours_to_add_test",
			ServerAdmin = true,
			Variable = true,
			GetOveride = (() => global::WipeTimer.hoursToAddTest.ToString()),
			SetOveride = delegate(string str)
			{
				global::WipeTimer.hoursToAddTest = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printtimezones",
			Parent = "wipetimer",
			FullName = "wipetimer.printtimezones",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::WipeTimer.PrintTimeZones(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "printwipe",
			Parent = "wipetimer",
			FullName = "wipetimer.printwipe",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::WipeTimer.PrintWipe(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipecronoverride",
			Parent = "wipetimer",
			FullName = "wipetimer.wipecronoverride",
			ServerAdmin = true,
			Description = "Custom cron expression for the wipe schedule. Overrides all other convars (except wipeUnixTimestampOverride) if set. Uses Cronos as a parser: https://github.com/HangfireIO/Cronos/",
			Variable = true,
			GetOveride = (() => global::WipeTimer.wipeCronOverride ?? ""),
			SetOveride = delegate(string str)
			{
				global::WipeTimer.wipeCronOverride = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipedayofweek",
			Parent = "wipetimer",
			FullName = "wipetimer.wipedayofweek",
			ServerAdmin = true,
			Description = "0=sun,1=mon,2=tues,3=wed,4=thur,5=fri,6=sat",
			Variable = true,
			GetOveride = delegate()
			{
				int wipeDayOfWeek = global::WipeTimer.wipeDayOfWeek;
				if (wipeDayOfWeek < -1 || wipeDayOfWeek > 127)
				{
					return wipeDayOfWeek.ToString();
				}
				return Memoized.IntToString.Get(wipeDayOfWeek);
			},
			SetOveride = delegate(string str)
			{
				global::WipeTimer.wipeDayOfWeek = str.ToInt(0);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipehourofday",
			Parent = "wipetimer",
			FullName = "wipetimer.wipehourofday",
			ServerAdmin = true,
			Description = "Which hour to wipe? 14.5 = 2:30pm",
			Variable = true,
			GetOveride = (() => global::WipeTimer.wipeHourOfDay.ToString()),
			SetOveride = delegate(string str)
			{
				global::WipeTimer.wipeHourOfDay = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipetimezone",
			Parent = "wipetimer",
			FullName = "wipetimer.wipetimezone",
			ServerAdmin = true,
			Description = "The timezone to use for wipes. Defaults to the server's time zone if not set or invalid. Value should be a TZ identifier as seen here: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones",
			Variable = true,
			GetOveride = (() => global::WipeTimer.wipeTimezone ?? ""),
			SetOveride = delegate(string str)
			{
				global::WipeTimer.wipeTimezone = str;
			}
		},
		new ConsoleSystem.Command
		{
			Name = "wipeunixtimestampoverride",
			Parent = "wipetimer",
			FullName = "wipetimer.wipeunixtimestampoverride",
			ServerAdmin = true,
			Description = "Unix timestamp (seconds) for the upcoming wipe. Overrides all other convars if set to a time in the future.",
			Variable = true,
			GetOveride = delegate()
			{
				long wipeUnixTimestampOverride = global::WipeTimer.wipeUnixTimestampOverride;
				if (wipeUnixTimestampOverride < -1L || wipeUnixTimestampOverride > 127L)
				{
					return wipeUnixTimestampOverride.ToString();
				}
				return Memoized.IntToString.Get((int)wipeUnixTimestampOverride);
			},
			SetOveride = delegate(string str)
			{
				global::WipeTimer.wipeUnixTimestampOverride = str.ToLong(0L);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "wolf",
			FullName = "wolf.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Wolf.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Wolf.Population = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "playerdetectrange",
			Parent = "xmasdungeon",
			FullName = "xmasdungeon.playerdetectrange",
			ServerAdmin = true,
			Description = "How far we detect players from our inside/outside",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::XmasDungeon.playerdetectrange.ToString()),
			SetOveride = delegate(string str)
			{
				global::XmasDungeon.playerdetectrange = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "xmaslifetime",
			Parent = "xmasdungeon",
			FullName = "xmasdungeon.xmaslifetime",
			ServerAdmin = true,
			Description = "How long each active dungeon should last before dying",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::XmasDungeon.xmaslifetime.ToString()),
			SetOveride = delegate(string str)
			{
				global::XmasDungeon.xmaslifetime = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "xmaspopulation",
			Parent = "xmasdungeon",
			FullName = "xmasdungeon.xmaspopulation",
			ServerAdmin = true,
			Description = "Population active on the server",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::XmasDungeon.xmaspopulation.ToString()),
			SetOveride = delegate(string str)
			{
				global::XmasDungeon.xmaspopulation = str.ToFloat(0f);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "highlight",
			Parent = "ziplinelaunchpoint",
			FullName = "ziplinelaunchpoint.highlight",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::ZiplineLaunchPoint.highlight(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "report",
			Parent = "ziplinelaunchpoint",
			FullName = "ziplinelaunchpoint.report",
			ServerAdmin = true,
			Variable = false,
			Call = delegate(ConsoleSystem.Arg arg)
			{
				global::ZiplineLaunchPoint.report(arg);
			}
		},
		new ConsoleSystem.Command
		{
			Name = "population",
			Parent = "zombie",
			FullName = "zombie.population",
			ServerAdmin = true,
			Description = "Population active on the server, per square km",
			ShowInAdminUI = true,
			Variable = true,
			GetOveride = (() => global::Zombie.Population.ToString()),
			SetOveride = delegate(string str)
			{
				global::Zombie.Population = str.ToFloat(0f);
			}
		}
	};
}
