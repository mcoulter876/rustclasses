using System;
using AntiHackJobs;
using BasePlayerJobs;
using CoarseQueryGridJobs;
using CompanionServer.Cameras;
using Facepunch.MarchingCubes;
using Facepunch.NativeMeshSimplification;
using GamePhysicsJobs;
using GenerateErosionJobs;
using HitBoxSystemJobs;
using Instancing;
using OceanSimulationJobs;
using ProjectileJobs;
using Rust.Water5;
using ServerOcclusionJobs;
using TerrainHeightMapJobs;
using TerrainTexturingJobs;
using TerrainTopologyMapJobs;
using TerrainWaterMapJobs;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using UtilityJobs;
using WaterLevelJobs;
using WaterSystemJobs;

// Token: 0x020019BA RID: 6586
[DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__1221673671587648887
{
	// Token: 0x060094A7 RID: 38055 RVA: 0x0034B158 File Offset: 0x00349358
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobExtensions.EarlyJobInit<global::FishShoal.FishCollisionGatherJob>();
			IJobExtensions.EarlyJobInit<global::FishShoal.FishCollisionProcessJob>();
			IJobParallelForExtensions.EarlyJobInit<global::FishShoal.FishUpdateJob>();
			IJobExtensions.EarlyJobInit<global::FishShoal.KillFish>();
			IJobParallelForTransformExtensions.EarlyJobInit<global::QueryVisJobs.ConstructCommandsJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<global::QueryVisJobs.CheckWaterLevelVisibilityJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<global::TransformLineRenderer.LineRendererUpdateJob>();
			IJobExtensions.EarlyJobInit<AddAndBlurSphereJob>();
			IJobForExtensions.EarlyJobInit<BoxBlur3DJob>();
			IJobExtensions.EarlyJobInit<global::BoxBlurCylinderJob>();
			IJobExtensions.EarlyJobInit<BoxBlurSphereJob>();
			IJobExtensions.EarlyJobInit<global::CarveAndBlurCylinderJob>();
			IJobExtensions.EarlyJobInit<CarveAndBlurSphereJob>();
			IJobExtensions.EarlyJobInit<CleanFloatingIslandsJob>();
			IJobParallelForExtensions.EarlyJobInit<global::Hopper.FillRaycastJob>();
			IJobExtensions.EarlyJobInit<global::GenerateSpawnPoints>();
			IJobExtensions.EarlyJobInit<global::PostCullingJob>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FlipBoolJob>();
			IJobExtensions.EarlyJobInit<UtilityJobs.GenerateAscSeqListJob>();
			IJobExtensions.EarlyJobInit<UtilityJobs.InvertIndexListJob>();
			IJobExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastSamplePositionsJob>();
			IJobExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastBufferSetupJob>();
			IJobParallelForExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastRaySetupJob>();
			IJobParallelForExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastRayProcessingJob>();
			IJobExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastOutputCompressJob>();
			IJobExtensions.EarlyJobInit<CompanionServer.Cameras.RaycastColliderProcessingJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.GatherPlayersWithTicksJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.BuildLayerMasksJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.GatherHitIndicesJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.BuildBatchLookupMapJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.GatherNoClipBatchesJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.FindValidIndicesJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.InsideTerrainHeightsChecksJob>();
			IJobExtensions.EarlyJobInit<AntiHackJobs.ScatterInvertedBool>();
			IJobForExtensions.EarlyJobInit<AntiHackJobs.GenerateInsideMeshCommandsJob>();
			IJobForExtensions.EarlyJobInit<AntiHackJobs.CheckInsideMeshHitsJob>();
			IJobForExtensions.EarlyJobInit<AntiHackJobs.FilterInsideMeshHitsJob>();
			IJobExtensions.EarlyJobInit<Instancing.PreCullingJob>();
			IJobParallelForDeferExtensions.EarlyJobInit<FillFalseJobDefer>();
			IJobParallelForDeferExtensions.EarlyJobInit<AdjustByTopologyJob>();
			IJobParallelForDeferExtensions.EarlyJobInit<SmallDisplacementPlaneTraceJob>();
			IJobParallelForDeferExtensions.EarlyJobInit<OceanTraceJob>();
			IJobForExtensions.EarlyJobInit<PaintSplatJob>();
			IJobParallelForExtensions.EarlyJobInit<PopulateDeltaHeightJob>();
			IJobParallelForExtensions.EarlyJobInit<CopyBackFloatHeightToShortHeightJob>();
			IJobParallelForExtensions.EarlyJobInit<EvaporationJob>();
			IJobParallelForBatchExtensions.EarlyJobInit<PrepareMapJob>();
			IJobParallelForExtensions.EarlyJobInit<TransportSedimentJob>();
			IJobParallelForExtensions.EarlyJobInit<CalcMinHeightMapJob>();
			IJobParallelForExtensions.EarlyJobInit<ErosionAndDepositionJob>();
			IJobParallelForExtensions.EarlyJobInit<TileCalculateAngleMap>();
			IJobParallelForExtensions.EarlyJobInit<AdjustWaterHeightByFluxJob>();
			IJobParallelForExtensions.EarlyJobInit<CalculateOutputFluxJob>();
			IJobParallelForExtensions.EarlyJobInit<RefillOceanJob>();
			IJobParallelForExtensions.EarlyJobInit<WaterIncrementationJob>();
			IJobExtensions.EarlyJobInit<TerrainTexturingJobs.GetCoarseDistsToShoreJobIndirect>();
			IJobExtensions.EarlyJobInit<TerrainWaterMapJobs.GetHeightByPosJob>();
			IJobExtensions.EarlyJobInit<TerrainWaterMapJobs.GetHeightByUVJob>();
			IJobExtensions.EarlyJobInit<TerrainWaterMapJobs.GetHeightByUVJobIndirect>();
			IJobExtensions.EarlyJobInit<TerrainWaterMapJobs.GetHeightByIndexJob>();
			IJobExtensions.EarlyJobInit<TerrainTopologyMapJobs.GetTopologyByPosJob>();
			IJobExtensions.EarlyJobInit<TerrainTopologyMapJobs.GetTopologyByUVJob>();
			IJobExtensions.EarlyJobInit<GetTopologyRadiusJob>();
			IJobParallelForExtensions.EarlyJobInit<GetTopologyRadiusJobIndirect>();
			IJobParallelForExtensions.EarlyJobInit<GetTopologyRadiusNormalizedJobIndirect>();
			IJobExtensions.EarlyJobInit<TerrainTopologyMapJobs.GetTopologyByIndexJob>();
			IJobExtensions.EarlyJobInit<TerrainTopologyMapJobs.GetTopologyByUVJobIndirect>();
			IJobExtensions.EarlyJobInit<TerrainHeightMapJobs.GetHeightsFastJobIndirect>();
			IJobExtensions.EarlyJobInit<TerrainHeightMapJobs.GetHeightsJob>();
			IJobExtensions.EarlyJobInit<TerrainHeightMapJobs.GetHeightsJobIndirect>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckPosRadJob>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckPosRadBatchJob>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckPosRadBatchJobIndirect>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckBoundsJob>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckBoundsJobIndirect>();
			IJobExtensions.EarlyJobInit<CoarseQueryGridJobs.CheckRayJob>();
			IJobExtensions.EarlyJobInit<ServerOcclusionJobs.CalculatePathBetweenGridsJob>();
			IJobParallelForBatchExtensions.EarlyJobInit<ServerOcclusionJobs.CalculatePathsBetweenGridsJob>();
			IJobForExtensions.EarlyJobInit<ServerOcclusionJobs.CalculateSubGridSamplePointsJob>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.GatherMaxWaterLevelsJob>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.ToUVJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.GatherWavesIndicesJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.ApplyMaxHeightsJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.SelectMaxWaterLevelJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.CalcCenterJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.InitialValidateInfoJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.GatherValidInfosJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.GatherInvalidInfosJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.UpdateWaterHeightsJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.SetupHeadQueryJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.ApplyHeadQueryResultsJobIndirect>();
			IJobExtensions.EarlyJobInit<WaterLevelJobs.ResolveWaterInfosJobIndirect>();
			IJobExtensions.EarlyJobInit<UpdateWaterCache>();
			IJobExtensions.EarlyJobInit<GatherPosToValidateJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<BasePlayerJobs.RecacheTransforms>();
			IJobExtensions.EarlyJobInit<BasePlayerJobs.CalcWaterFactorsJobIndirect>();
			IJobExtensions.EarlyJobInit<BasePlayerJobs.GetWaterFactorsParamsJobIndirect>();
			IJobForExtensions.EarlyJobInit<TraceAllJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.CalcMidpoingJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.CheckHitsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateOverlapBoxCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateOverlapBoxCommandsFromOBBsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GatherPosFromOBBsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.ValidateOverlapBoxCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.ValidateOverlapCapsuleCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.FindSphereCmdsInCapsuleCmdsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateSphereCmdsFromCapsuleCmdsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateOverlapSphereCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.ValidateOverlapSphereCommandsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.RemoveLayerMaskJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.CountRaycastHitsJobs>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.ScatterColliderHitsJob>();
			IJobExtensions.EarlyJobInit<PreProcessWaterSpheresJob>();
			IJobExtensions.EarlyJobInit<PreProcessWaterRaysJob>();
			IJobExtensions.EarlyJobInit<PostProcessWaterRaysJob>();
			IJobExtensions.EarlyJobInit<AppendRaycastHitsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.SelectNearestHitsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.SelectNearestNHitsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.FilterRaycastHitsJob>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.RemoveInvalidRaycastHitsJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<ReadPositionDataTransformJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<BatchUpdateVelocityEndJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<GenerateRaysJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<GenerateRaysMidstepJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<PosRotReadJob>();
			IJobExtensions.EarlyJobInit<CopyBackJob>();
			IJobExtensions.EarlyJobInit<PopulateArraysJob>();
			IJobExtensions.EarlyJobInit<SimplifyMeshJob>();
			IJobParallelForExtensions.EarlyJobInit<BakePhysicsMeshesJob>();
			IJobExtensions.EarlyJobInit<CleanupDuplicateVerticesJob>();
			IJobExtensions.EarlyJobInit<MarchJob>();
			IJobExtensions.EarlyJobInit<GetHeightBatchedJob>();
			IJobParallelForExtensions.EarlyJobInit<GetHeightBatchedJob>();
			IJobExtensions.EarlyJobInit<Rust.Water5.GetHeightsJobIndirect>();
			IJobExtensions.EarlyJobInit<UtilityJobs.GatherJob<OverlapCapsuleCommand>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.ScatterToJob<bool>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FillJob<bool>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FillJob<float>>();
			IJobExtensions.EarlyJobInit<GamePhysicsJobs.GenerateRaycastSortJobs<RaycastHit, GamePhysicsJobs.RaycastHitComparer>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FillJob<Vector3>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FillJob<int>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.GatherJob<Vector3>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.GatherJob<float>>();
			IJobExtensions.EarlyJobInit<CopyArrayJob<float>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.GatherJob<int>>();
			IJobExtensions.EarlyJobInit<UtilityJobs.FillJob<float4>>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex);
		}
	}

	// Token: 0x060094A8 RID: 38056 RVA: 0x0034B474 File Offset: 0x00349674
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		__JobReflectionRegistrationOutput__1221673671587648887.CreateJobReflectionData();
	}
}
