using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using GamePhysicsJobs;
using Unity.Burst;
using WaterLevelJobs;

[assembly: AssemblyVersion("0.0.0.0")]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(WaterLevelJobs.WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(WaterLevelJobs.WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(Util.FindFreeSlot_00007B5D$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(Util.FindFreeSlot_00007B5E$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall))]
[assembly: BurstCompiler.StaticTypeReinitAttribute(typeof(global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall))]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
