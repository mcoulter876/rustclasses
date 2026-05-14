using System;
using GamePhysicsJobs;
using UnityEngine;
using WaterLevelJobs;

// Token: 0x020019BB RID: 6587
internal static class $BurstDirectCallInitializer
{
	// Token: 0x060094A9 RID: 38057 RVA: 0x0034B47C File Offset: 0x0034967C
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	private static void Initialize()
	{
		global::BuoyancyBurstUtility.FillPointData_00004E83$BurstDirectCall.Initialize();
		global::BuoyancyForceAccumulationBurst.Compute_00004E85$BurstDirectCall.Initialize();
		global::EnvironmentVolumeMath.CalculateTransformationBoundsBurst_000054B4$BurstDirectCall.Initialize();
		global::EnvironmentVolumeMath.MultiplyPoint3X4_000054B5$BurstDirectCall.Initialize();
		global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst_000054B6$BurstDirectCall.Initialize();
		global::WaterVolumeBurst.TestBurst_00005937$BurstDirectCall.Initialize();
		global::TerrainWaterFlowMapBurst.GetFlowDirections_00006206$BurstDirectCall.Initialize();
		global::WaterSystemBurst.GetHeightArray_Burst_00006507$BurstDirectCall.Initialize();
		global::WaterSystemBurst.ComputeOceanSimHeight_Burst_00006508$BurstDirectCall.Initialize();
		WaterLevelJobs.WaterLevelBurst.GetBuoyancyWaterInfoBatched_0000771D$BurstDirectCall.Initialize();
		WaterLevelJobs.WaterLevelBurst.ConstructDeepWaterCommands_0000771E$BurstDirectCall.Initialize();
		Util.FindFreeSlot_00007B5D$BurstDirectCall.Initialize();
		Util.FindFreeSlot_00007B5E$BurstDirectCall.Initialize();
	}
}
