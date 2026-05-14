using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using GamePhysicsJobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UtilityJobs;

// Token: 0x020006A3 RID: 1699
public static class GamePhysics
{
	// Token: 0x06004183 RID: 16771 RVA: 0x0018A780 File Offset: 0x00188980
	public static bool CheckSphere(Vector3 position, float radius, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(position, layerMask);
		return UnityEngine.Physics.CheckSphere(position, radius, layerMask, triggerInteraction);
	}

	// Token: 0x06004184 RID: 16772 RVA: 0x0018A794 File Offset: 0x00188994
	public static void CheckSpheres(NativeArray<Vector3>.ReadOnly pos, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, NativeArray<bool> results, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All)
	{
		using (TimeWarning.New("GamePhysics.CheckSpheres", 0))
		{
			NativeArray<ColliderHit> hits = new NativeArray<ColliderHit>(pos.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::GamePhysics.OverlapSpheres(pos, radii, layerMasks, hits, 1, triggerInteraction, validate);
			GamePhysicsJobs.CheckHitsJob checkHitsJob = new GamePhysicsJobs.CheckHitsJob
			{
				Results = results,
				Hits = hits.AsReadOnly()
			};
			ref checkHitsJob.RunByRef<GamePhysicsJobs.CheckHitsJob>();
			hits.Dispose();
		}
	}

	// Token: 0x06004185 RID: 16773 RVA: 0x0018A814 File Offset: 0x00188A14
	public static bool CheckCapsule(global::GamePhysics.Realm realm, Vector3 start, Vector3 end, float radius, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
	{
		return global::GamePhysics.CheckCapsule(start, end, radius, layerMask, triggerInteraction);
	}

	// Token: 0x06004186 RID: 16774 RVA: 0x0018A824 File Offset: 0x00188A24
	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision((start + end) * 0.5f, layerMask);
		return UnityEngine.Physics.CheckCapsule(start, end, radius, layerMask, triggerInteraction);
	}

	// Token: 0x06004187 RID: 16775 RVA: 0x0018A84C File Offset: 0x00188A4C
	public static void CheckCapsules(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, NativeArray<bool> results, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All, bool mitigateSpheres = true)
	{
		using (TimeWarning.New("GamePhysics.CheckCapsules", 0))
		{
			NativeArray<int>.ReadOnly layerMasks2 = layerMasks;
			NativeArray<int> nativeArray = default(NativeArray<int>);
			if (validate != global::GamePhysics.MasksToValidate.None)
			{
				nativeArray = new NativeArray<int>(layerMasks.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				layerMasks.CopyTo(nativeArray);
				NativeArray<Vector3> results2 = new NativeArray<Vector3>(starts.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				GamePhysicsJobs.CalcMidpoingJob calcMidpoingJob = new GamePhysicsJobs.CalcMidpoingJob
				{
					Results = results2,
					From = starts,
					To = ends
				};
				ref calcMidpoingJob.RunByRef<GamePhysicsJobs.CalcMidpoingJob>();
				global::GamePhysics.HandleIgnoreCollision(results2.AsReadOnly(), nativeArray, validate);
				results2.Dispose();
				layerMasks2 = nativeArray.AsReadOnly();
			}
			NativeArray<OverlapCapsuleCommand> nativeArray2 = new NativeArray<OverlapCapsuleCommand>(starts.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob generateOverlapCapsuleCommandsJob = new GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob
			{
				CapsuleCommands = nativeArray2,
				From = starts,
				To = ends,
				Radiii = radii,
				LayerMasks = layerMasks2,
				TriggerInteraction = triggerInteraction,
				HitBackfaces = false,
				HitMultipleFaces = false
			};
			ref generateOverlapCapsuleCommandsJob.RunByRef<GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob>();
			ref nativeArray.SafeDispose<int>();
			NativeArray<ColliderHit> hits = new NativeArray<ColliderHit>(starts.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			if (mitigateSpheres)
			{
				global::GamePhysics.MitigateSphereCapsuleCommands(nativeArray2, hits, 1);
			}
			else
			{
				global::GamePhysics.ExecuteOverlapCapsuleCommands(nativeArray2, hits, 1);
			}
			nativeArray2.Dispose();
			GamePhysicsJobs.CheckHitsJob checkHitsJob = new GamePhysicsJobs.CheckHitsJob
			{
				Results = results,
				Hits = hits.AsReadOnly()
			};
			ref checkHitsJob.RunByRef<GamePhysicsJobs.CheckHitsJob>();
			hits.Dispose();
		}
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x0018A9D8 File Offset: 0x00188BD8
	public static bool CheckOBB(OBB obb, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(obb.position, layerMask);
		return UnityEngine.Physics.CheckBox(obb.position, obb.extents, obb.rotation, layerMask, triggerInteraction);
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x0018AA04 File Offset: 0x00188C04
	public static bool CheckOBBAndEntity(OBB obb, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(obb.position, layerMask);
		int num = UnityEngine.Physics.OverlapBoxNonAlloc(obb.position, obb.extents, global::GamePhysics.colBuffer, obb.rotation, layerMask, triggerInteraction);
		for (int i = 0; i < num; i++)
		{
			global::BaseEntity baseEntity = global::GamePhysics.colBuffer[i].ToBaseEntity(false);
			if (!(baseEntity != null) || !(ignoreEntity != null) || (baseEntity.isServer == ignoreEntity.isServer && !(baseEntity == ignoreEntity)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x0018AA84 File Offset: 0x00188C84
	public static bool CheckBounds(Bounds bounds, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(bounds.center, layerMask);
		return UnityEngine.Physics.CheckBox(bounds.center, bounds.extents, Quaternion.identity, layerMask, triggerInteraction);
	}

	// Token: 0x0600418B RID: 16779 RVA: 0x0018AAB0 File Offset: 0x00188CB0
	public static void CheckBounds(NativeArray<Vector3>.ReadOnly centers, NativeArray<Vector3>.ReadOnly halfExtents, NativeArray<int>.ReadOnly layerMasks, NativeArray<bool> results, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All)
	{
		NativeArray<int>.ReadOnly layerMasks2 = layerMasks;
		NativeArray<int> nativeArray = default(NativeArray<int>);
		if (validate != global::GamePhysics.MasksToValidate.None)
		{
			nativeArray = new NativeArray<int>(layerMasks.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			layerMasks.CopyTo(nativeArray);
			global::GamePhysics.HandleIgnoreCollision(centers, nativeArray, validate);
			layerMasks2 = nativeArray.AsReadOnly();
		}
		NativeArray<OverlapBoxCommand> nativeArray2 = new NativeArray<OverlapBoxCommand>(centers.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		new GamePhysicsJobs.GenerateOverlapBoxCommandsJob
		{
			BoxCommands = nativeArray2,
			Centers = centers,
			Extents = halfExtents,
			LayerMasks = layerMasks2,
			TriggerInteraction = triggerInteraction,
			HitBackfaces = false,
			HitMultipleFaces = false
		}.Run<GamePhysicsJobs.GenerateOverlapBoxCommandsJob>();
		ref nativeArray.SafeDispose<int>();
		NativeArray<ColliderHit> hits = new NativeArray<ColliderHit>(centers.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		global::GamePhysics.ExecuteOverlapBoxCommands(nativeArray2, hits, 1).Complete();
		nativeArray2.Dispose();
		GamePhysicsJobs.CheckHitsJob checkHitsJob = new GamePhysicsJobs.CheckHitsJob
		{
			Results = results,
			Hits = hits.AsReadOnly()
		};
		ref checkHitsJob.RunByRef<GamePhysicsJobs.CheckHitsJob>();
		hits.Dispose();
	}

	// Token: 0x0600418C RID: 16780 RVA: 0x0018ABAC File Offset: 0x00188DAC
	private static JobHandle ExecuteOverlapBoxCommands(NativeArray<OverlapBoxCommand> commands, NativeArray<ColliderHit> hits, int maxResPerCast)
	{
		if (Debug.isDebugBuild)
		{
			NativeList<int> invalidIndices = new NativeList<int>(commands.Length, Allocator.TempJob);
			GamePhysicsJobs.ValidateOverlapBoxCommandsJob validateOverlapBoxCommandsJob = new GamePhysicsJobs.ValidateOverlapBoxCommandsJob
			{
				InvalidIndices = invalidIndices,
				Commands = commands.AsReadOnly()
			};
			ref validateOverlapBoxCommandsJob.RunByRef<GamePhysicsJobs.ValidateOverlapBoxCommandsJob>();
			if (!invalidIndices.IsEmpty)
			{
				int num = invalidIndices[0];
				OverlapBoxCommand overlapBoxCommand = commands[num];
				Debug.LogError(string.Format("OverlapBox has {0} invalid box commands!", invalidIndices.Length) + string.Format("\nFirst one was at index {0}:", num) + string.Format("\n\tCenter: {0}", overlapBoxCommand.center) + string.Format("\n\tExtents: {0}", overlapBoxCommand.halfExtents) + "\nThese queries will be skipped!");
			}
			invalidIndices.Dispose();
		}
		int batchSize = global::GamePhysics.GetBatchSize(commands.Length, 4, 64);
		return OverlapBoxCommand.ScheduleBatch(commands, hits, batchSize, maxResPerCast, default(JobHandle));
	}

	// Token: 0x0600418D RID: 16781 RVA: 0x0018ACBC File Offset: 0x00188EBC
	public static bool CheckInsideNonConvexMesh(Vector3 point, int layerMask = -5)
	{
		bool queriesHitBackfaces = UnityEngine.Physics.queriesHitBackfaces;
		UnityEngine.Physics.queriesHitBackfaces = true;
		int num = UnityEngine.Physics.RaycastNonAlloc(point, Vector3.up, global::GamePhysics.hitBuffer, 100f, layerMask);
		int num2 = UnityEngine.Physics.RaycastNonAlloc(point, -Vector3.up, global::GamePhysics.hitBufferB, 100f, layerMask);
		if (num >= global::GamePhysics.hitBuffer.Length)
		{
			Debug.LogWarning("CheckInsideNonConvexMesh query is exceeding hitBuffer length.");
			return false;
		}
		if (num2 > global::GamePhysics.hitBufferB.Length)
		{
			Debug.LogWarning("CheckInsideNonConvexMesh query is exceeding hitBufferB length.");
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				if (global::GamePhysics.hitBuffer[i].collider == global::GamePhysics.hitBufferB[j].collider)
				{
					UnityEngine.Physics.queriesHitBackfaces = queriesHitBackfaces;
					return true;
				}
			}
		}
		UnityEngine.Physics.queriesHitBackfaces = queriesHitBackfaces;
		return false;
	}

	// Token: 0x0600418E RID: 16782 RVA: 0x0018AD88 File Offset: 0x00188F88
	public static bool CheckInsideAnyCollider(Vector3 point, int layerMask = -5)
	{
		return UnityEngine.Physics.CheckSphere(point, 0f, layerMask) || global::GamePhysics.CheckInsideNonConvexMesh(point, layerMask) || (global::TerrainMeta.HeightMap != null && global::TerrainMeta.HeightMap.GetHeight(point) > point.y);
	}

	// Token: 0x0600418F RID: 16783 RVA: 0x0018ADC8 File Offset: 0x00188FC8
	public static void OverlapSphere(Vector3 position, float radius, List<Collider> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(position, layerMask);
		int count = UnityEngine.Physics.OverlapSphereNonAlloc(position, radius, global::GamePhysics.colBuffer, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x06004190 RID: 16784 RVA: 0x0018ADFC File Offset: 0x00188FFC
	public static void OverlapSpheres(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, NativeArray<ColliderHit> hits, int maxResPerCast, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All)
	{
		using (TimeWarning.New("GamePhysics.OverlapSpheres", 0))
		{
			NativeArray<int>.ReadOnly layerMasks2 = layerMasks;
			NativeArray<int> nativeArray = default(NativeArray<int>);
			if (validate != global::GamePhysics.MasksToValidate.None)
			{
				nativeArray = new NativeArray<int>(layerMasks.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				layerMasks.CopyTo(nativeArray);
				global::GamePhysics.HandleIgnoreCollision(positions, nativeArray, validate);
				layerMasks2 = nativeArray.AsReadOnly();
			}
			NativeArray<OverlapSphereCommand> nativeArray2 = new NativeArray<OverlapSphereCommand>(positions.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			GamePhysicsJobs.GenerateOverlapSphereCommandsJob generateOverlapSphereCommandsJob = new GamePhysicsJobs.GenerateOverlapSphereCommandsJob
			{
				SphereCommands = nativeArray2,
				Pos = positions,
				Radiii = radii,
				LayerMasks = layerMasks2,
				TriggerInteraction = triggerInteraction,
				HitBackfaces = false,
				HitMultipleFaces = false
			};
			ref generateOverlapSphereCommandsJob.RunByRef<GamePhysicsJobs.GenerateOverlapSphereCommandsJob>();
			ref nativeArray.SafeDispose<int>();
			global::GamePhysics.ExecuteOverlapSphereCommands(nativeArray2, hits, maxResPerCast);
			nativeArray2.Dispose();
		}
	}

	// Token: 0x06004191 RID: 16785 RVA: 0x0018AEDC File Offset: 0x001890DC
	private static void ExecuteOverlapSphereCommands(NativeArray<OverlapSphereCommand> commands, NativeArray<ColliderHit> hits, int maxResPerCast)
	{
		if (Debug.isDebugBuild)
		{
			NativeList<int> invalidIndices = new NativeList<int>(commands.Length, Allocator.TempJob);
			GamePhysicsJobs.ValidateOverlapSphereCommandsJob validateOverlapSphereCommandsJob = new GamePhysicsJobs.ValidateOverlapSphereCommandsJob
			{
				InvalidIndices = invalidIndices,
				Commands = commands.AsReadOnly()
			};
			ref validateOverlapSphereCommandsJob.RunByRef<GamePhysicsJobs.ValidateOverlapSphereCommandsJob>();
			if (!invalidIndices.IsEmpty)
			{
				int num = invalidIndices[0];
				OverlapSphereCommand overlapSphereCommand = commands[num];
				Debug.LogError(string.Format("OverlapSpheres has {0} invalid sphere commands!", invalidIndices.Length) + string.Format("\nFirst one was at index {0}:", num) + string.Format("\n\tPos: {0}", overlapSphereCommand.point) + string.Format("\n\tRadius: {0}", overlapSphereCommand.radius) + "\nThese queries will be skipped!");
			}
			invalidIndices.Dispose();
		}
		int batchSize = global::GamePhysics.GetBatchSize(commands.Length, 4, 64);
		OverlapSphereCommand.ScheduleBatch(commands, hits, batchSize, maxResPerCast, default(JobHandle)).Complete();
	}

	// Token: 0x06004192 RID: 16786 RVA: 0x0018AFF4 File Offset: 0x001891F4
	public static void OBBSweep(OBB obb, Vector3 direction, float distance, List<RaycastHit> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(obb.position, layerMask);
		global::GamePhysics.HitBufferToList(UnityEngine.Physics.BoxCastNonAlloc(obb.position, obb.extents, direction, global::GamePhysics.hitBuffer, obb.rotation, distance, layerMask, triggerInteraction), list);
	}

	// Token: 0x06004193 RID: 16787 RVA: 0x0018B030 File Offset: 0x00189230
	public static void CapsuleSweep(Vector3 position0, Vector3 position1, float radius, Vector3 direction, float distance, List<RaycastHit> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(position0, layerMask);
		layerMask = global::GamePhysics.HandleIgnoreCollision(position1, layerMask);
		global::GamePhysics.HitBufferToList(UnityEngine.Physics.CapsuleCastNonAlloc(position0, position1, radius, direction, global::GamePhysics.hitBuffer, distance, layerMask, triggerInteraction), list);
	}

	// Token: 0x06004194 RID: 16788 RVA: 0x0018B064 File Offset: 0x00189264
	public static void OverlapCapsule(Vector3 point0, Vector3 point1, float radius, List<Collider> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(point0, layerMask);
		layerMask = global::GamePhysics.HandleIgnoreCollision(point1, layerMask);
		int count = UnityEngine.Physics.OverlapCapsuleNonAlloc(point0, point1, radius, global::GamePhysics.colBuffer, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x06004195 RID: 16789 RVA: 0x0018B0A4 File Offset: 0x001892A4
	public static void OverlapCapsules(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, NativeArray<ColliderHit> hits, int maxResPerCast, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All, bool mitigateSpheres = true)
	{
		using (TimeWarning.New("GamePhysics.OverlapCapsules", 0))
		{
			NativeArray<int>.ReadOnly layerMasks2 = layerMasks;
			NativeArray<int> nativeArray = default(NativeArray<int>);
			if (validate != global::GamePhysics.MasksToValidate.None)
			{
				nativeArray = new NativeArray<int>(layerMasks.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				layerMasks.CopyTo(nativeArray);
				global::GamePhysics.HandleIgnoreCollision(starts, nativeArray, validate);
				global::GamePhysics.HandleIgnoreCollision(ends, nativeArray, validate);
				layerMasks2 = nativeArray.AsReadOnly();
			}
			NativeArray<OverlapCapsuleCommand> nativeArray2 = new NativeArray<OverlapCapsuleCommand>(starts.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob generateOverlapCapsuleCommandsJob = new GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob
			{
				CapsuleCommands = nativeArray2,
				From = starts,
				To = ends,
				Radiii = radii,
				LayerMasks = layerMasks2,
				TriggerInteraction = triggerInteraction,
				HitBackfaces = false,
				HitMultipleFaces = false
			};
			ref generateOverlapCapsuleCommandsJob.RunByRef<GamePhysicsJobs.GenerateOverlapCapsuleCommandsJob>();
			ref nativeArray.SafeDispose<int>();
			if (mitigateSpheres)
			{
				global::GamePhysics.MitigateSphereCapsuleCommands(nativeArray2, hits, maxResPerCast);
			}
			else
			{
				global::GamePhysics.ExecuteOverlapCapsuleCommands(nativeArray2, hits, maxResPerCast);
			}
			nativeArray2.Dispose();
		}
	}

	// Token: 0x06004196 RID: 16790 RVA: 0x0018B1A4 File Offset: 0x001893A4
	private static void MitigateSphereCapsuleCommands(NativeArray<OverlapCapsuleCommand> commands, NativeArray<ColliderHit> hits, int maxResPerCast)
	{
		NativeList<int> nativeList = new NativeList<int>(commands.Length, Allocator.TempJob);
		GamePhysicsJobs.FindSphereCmdsInCapsuleCmdsJob findSphereCmdsInCapsuleCmdsJob = new GamePhysicsJobs.FindSphereCmdsInCapsuleCmdsJob
		{
			SphereIndices = nativeList,
			Commands = commands.AsReadOnly()
		};
		ref findSphereCmdsInCapsuleCmdsJob.RunByRef<GamePhysicsJobs.FindSphereCmdsInCapsuleCmdsJob>();
		if (nativeList.IsEmpty)
		{
			nativeList.Dispose();
			global::GamePhysics.ExecuteOverlapCapsuleCommands(commands, hits, maxResPerCast);
			return;
		}
		int num = Math.Max(nativeList.Length, commands.Length - nativeList.Length);
		NativeArray<ColliderHit> hits2 = new NativeArray<ColliderHit>(num * maxResPerCast, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeList<OverlapSphereCommand> sphereCommands = new NativeList<OverlapSphereCommand>(nativeList.Length, Allocator.TempJob);
		GamePhysicsJobs.GenerateSphereCmdsFromCapsuleCmdsJob generateSphereCmdsFromCapsuleCmdsJob = new GamePhysicsJobs.GenerateSphereCmdsFromCapsuleCmdsJob
		{
			SphereCommands = sphereCommands,
			Commands = commands.AsReadOnly(),
			Indices = nativeList.AsReadOnly()
		};
		ref generateSphereCmdsFromCapsuleCmdsJob.RunByRef<GamePhysicsJobs.GenerateSphereCmdsFromCapsuleCmdsJob>();
		global::GamePhysics.ExecuteOverlapSphereCommands(sphereCommands.AsArray(), hits2, maxResPerCast);
		GamePhysicsJobs.ScatterColliderHitsJob scatterColliderHitsJob = new GamePhysicsJobs.ScatterColliderHitsJob
		{
			To = hits,
			From = hits2.AsReadOnly(),
			Indices = nativeList.AsReadOnly(),
			MaxHitsPerRay = maxResPerCast
		};
		ref scatterColliderHitsJob.RunByRef<GamePhysicsJobs.ScatterColliderHitsJob>();
		sphereCommands.Dispose();
		if (nativeList.Length != commands.Length)
		{
			NativeArray<bool> workBuffer = new NativeArray<bool>(commands.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			UtilityJobs.InvertIndexListJob invertIndexListJob = new UtilityJobs.InvertIndexListJob
			{
				Indices = nativeList,
				WorkBuffer = workBuffer
			};
			ref invertIndexListJob.RunByRef<UtilityJobs.InvertIndexListJob>();
			workBuffer.Dispose();
			NativeArray<OverlapCapsuleCommand> nativeArray = new NativeArray<OverlapCapsuleCommand>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			UtilityJobs.GatherJob<OverlapCapsuleCommand> gatherJob = new UtilityJobs.GatherJob<OverlapCapsuleCommand>
			{
				Results = nativeArray,
				Source = commands.AsReadOnly(),
				Indices = nativeList.AsReadOnly()
			};
			ref gatherJob.RunByRef<UtilityJobs.GatherJob<OverlapCapsuleCommand>>();
			global::GamePhysics.ExecuteOverlapCapsuleCommands(nativeArray, hits2, maxResPerCast);
			GamePhysicsJobs.ScatterColliderHitsJob scatterColliderHitsJob2 = new GamePhysicsJobs.ScatterColliderHitsJob
			{
				To = hits,
				From = hits2.AsReadOnly(),
				Indices = nativeList.AsReadOnly(),
				MaxHitsPerRay = maxResPerCast
			};
			ref scatterColliderHitsJob2.RunByRef<GamePhysicsJobs.ScatterColliderHitsJob>();
			nativeArray.Dispose();
		}
		hits2.Dispose();
		nativeList.Dispose();
	}

	// Token: 0x06004197 RID: 16791 RVA: 0x0018B3C4 File Offset: 0x001895C4
	private static void ExecuteOverlapCapsuleCommands(NativeArray<OverlapCapsuleCommand> commands, NativeArray<ColliderHit> hits, int maxResPerCast)
	{
		if (Debug.isDebugBuild)
		{
			NativeList<int> invalidIndices = new NativeList<int>(commands.Length, Allocator.TempJob);
			GamePhysicsJobs.ValidateOverlapCapsuleCommandsJob validateOverlapCapsuleCommandsJob = new GamePhysicsJobs.ValidateOverlapCapsuleCommandsJob
			{
				InvalidIndices = invalidIndices,
				Commands = commands.AsReadOnly()
			};
			ref validateOverlapCapsuleCommandsJob.RunByRef<GamePhysicsJobs.ValidateOverlapCapsuleCommandsJob>();
			if (!invalidIndices.IsEmpty)
			{
				int num = invalidIndices[0];
				OverlapCapsuleCommand overlapCapsuleCommand = commands[num];
				Debug.LogError(string.Format("OverlapCapsules has {0} invalid sphere commands!", invalidIndices.Length) + string.Format("\nFirst one was at index {0}:", num) + string.Format("\n\tPoint0: {0}", overlapCapsuleCommand.point0) + string.Format("\n\tPoint1: {0}", overlapCapsuleCommand.point1) + string.Format("\n\tRadius: {0}", overlapCapsuleCommand.radius) + "\nThese queries will be skipped!");
			}
			invalidIndices.Dispose();
		}
		int batchSize = global::GamePhysics.GetBatchSize(commands.Length, 4, 64);
		OverlapCapsuleCommand.ScheduleBatch(commands, hits, batchSize, maxResPerCast, default(JobHandle)).Complete();
	}

	// Token: 0x06004198 RID: 16792 RVA: 0x0018B4F8 File Offset: 0x001896F8
	public static void OverlapOBB(OBB obb, List<Collider> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(obb.position, layerMask);
		int count = UnityEngine.Physics.OverlapBoxNonAlloc(obb.position, obb.extents, global::GamePhysics.colBuffer, obb.rotation, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x06004199 RID: 16793 RVA: 0x0018B540 File Offset: 0x00189740
	public static JobHandle OverlapOBBs(NativeArray<OBB>.ReadOnly obbs, NativeArray<int>.ReadOnly layerMasks, NativeArray<ColliderHit> results, int maxResPerCast, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All)
	{
		NativeArray<int>.ReadOnly layerMasks2 = layerMasks;
		NativeArray<int> nativeArray = default(NativeArray<int>);
		if (validate != global::GamePhysics.MasksToValidate.None)
		{
			nativeArray = new NativeArray<int>(layerMasks.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			layerMasks.CopyTo(nativeArray);
			using (NativeArray<Vector3> posi = new NativeArray<Vector3>(obbs.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
			{
				GamePhysicsJobs.GatherPosFromOBBsJob gatherPosFromOBBsJob = new GamePhysicsJobs.GatherPosFromOBBsJob
				{
					Posi = posi,
					OBBs = obbs
				};
				ref gatherPosFromOBBsJob.RunByRef<GamePhysicsJobs.GatherPosFromOBBsJob>();
				global::GamePhysics.HandleIgnoreCollision(posi.AsReadOnly(), nativeArray, validate);
				layerMasks2 = nativeArray.AsReadOnly();
			}
		}
		NativeArray<OverlapBoxCommand> nativeArray2 = new NativeArray<OverlapBoxCommand>(obbs.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		new GamePhysicsJobs.GenerateOverlapBoxCommandsFromOBBsJob
		{
			BoxCommands = nativeArray2,
			OBBs = obbs,
			LayerMasks = layerMasks2,
			TriggerInteraction = triggerInteraction,
			HitBackfaces = false,
			HitMultipleFaces = false
		}.Run<GamePhysicsJobs.GenerateOverlapBoxCommandsFromOBBsJob>();
		ref nativeArray.SafeDispose<int>();
		JobHandle jobHandle = global::GamePhysics.ExecuteOverlapBoxCommands(nativeArray2, results, maxResPerCast);
		nativeArray2.Dispose(jobHandle);
		return jobHandle;
	}

	// Token: 0x0600419A RID: 16794 RVA: 0x0018B648 File Offset: 0x00189848
	public static void OverlapBounds(Bounds bounds, List<Collider> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(bounds.center, layerMask);
		int count = UnityEngine.Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, global::GamePhysics.colBuffer, Quaternion.identity, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x0600419B RID: 16795 RVA: 0x0018B690 File Offset: 0x00189890
	private static void BufferToList(Collider[] buffer, int count, List<Collider> list)
	{
		for (int i = 0; i < count; i++)
		{
			list.Add(buffer[i]);
			buffer[i] = null;
		}
	}

	// Token: 0x0600419C RID: 16796 RVA: 0x0018B6B8 File Offset: 0x001898B8
	public static bool CheckSphere<T>(Vector3 pos, float radius, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(pos, radius, list, layerMask, triggerInteraction);
		bool result = global::GamePhysics.CheckComponent<T>(list);
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x0600419D RID: 16797 RVA: 0x0018B6E4 File Offset: 0x001898E4
	public unsafe static void CheckSpheres<T>(NativeArray<Vector3>.ReadOnly positions, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, Span<bool> results, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, int maxResPerCast = 16, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All) where T : Component
	{
		using (TimeWarning.New("GamePhysics.CheckSpheres<T>", 0))
		{
			NativeArray<ColliderHit> hits = new NativeArray<ColliderHit>(positions.Length * maxResPerCast, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::GamePhysics.OverlapSpheres(positions, radii, layerMasks, hits, maxResPerCast, triggerInteraction, validate);
			using (TimeWarning.New("FindComponent", 0))
			{
				for (int i = 0; i < positions.Length; i++)
				{
					bool flag = false;
					int num = i * maxResPerCast;
					for (int j = 0; j < maxResPerCast; j++)
					{
						ColliderHit colliderHit = hits[num + j];
						if (colliderHit.instanceID == 0)
						{
							break;
						}
						T t;
						if (colliderHit.collider.TryGetComponent<T>(out t))
						{
							flag = true;
							break;
						}
					}
					*results[i] = flag;
				}
				hits.Dispose();
			}
		}
	}

	// Token: 0x0600419E RID: 16798 RVA: 0x0018B7C8 File Offset: 0x001899C8
	public static bool CheckCapsule<T>(Vector3 start, Vector3 end, float radius, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapCapsule(start, end, radius, list, layerMask, triggerInteraction);
		bool result = global::GamePhysics.CheckComponent<T>(list);
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x0600419F RID: 16799 RVA: 0x0018B7F4 File Offset: 0x001899F4
	public static bool CheckOBB<T>(OBB obb, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(obb, list, layerMask, triggerInteraction);
		bool result = global::GamePhysics.CheckComponent<T>(list);
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x060041A0 RID: 16800 RVA: 0x0018B820 File Offset: 0x00189A20
	public static bool CheckBounds<T>(Bounds bounds, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapBounds(bounds, list, layerMask, triggerInteraction);
		bool result = global::GamePhysics.CheckComponent<T>(list);
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x060041A1 RID: 16801 RVA: 0x0018B84C File Offset: 0x00189A4C
	private static bool CheckComponent<T>(List<Collider> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			T t;
			if (list[i].gameObject.TryGetComponent<T>(out t))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060041A2 RID: 16802 RVA: 0x0018B884 File Offset: 0x00189A84
	public static void OverlapSphere<T>(Vector3 position, float radius, List<T> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(position, layerMask);
		int count = UnityEngine.Physics.OverlapSphereNonAlloc(position, radius, global::GamePhysics.colBuffer, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList<T>(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x060041A3 RID: 16803 RVA: 0x0018B8B8 File Offset: 0x00189AB8
	public unsafe static void CheckCapsules<T>(NativeArray<Vector3>.ReadOnly starts, NativeArray<Vector3>.ReadOnly ends, NativeArray<float>.ReadOnly radii, NativeArray<int>.ReadOnly layerMasks, Span<bool> results, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore, int maxResPerCast = 16, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All, bool mitigateSpheres = true) where T : Component
	{
		using (TimeWarning.New("GamePhysics.CheckCapsules<T>", 0))
		{
			NativeArray<ColliderHit> hits = new NativeArray<ColliderHit>(starts.Length * maxResPerCast, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::GamePhysics.OverlapCapsules(starts, ends, radii, layerMasks, hits, maxResPerCast, triggerInteraction, validate, mitigateSpheres);
			using (TimeWarning.New("FindComponent", 0))
			{
				for (int i = 0; i < starts.Length; i++)
				{
					bool flag = false;
					int num = i * maxResPerCast;
					for (int j = 0; j < maxResPerCast; j++)
					{
						ColliderHit colliderHit = hits[num + j];
						if (colliderHit.instanceID == 0)
						{
							break;
						}
						T t;
						if (colliderHit.collider.TryGetComponent<T>(out t))
						{
							flag = true;
							break;
						}
					}
					*results[i] = flag;
				}
				hits.Dispose();
			}
		}
	}

	// Token: 0x060041A4 RID: 16804 RVA: 0x0018B9A0 File Offset: 0x00189BA0
	public static void OverlapCapsule<T>(Vector3 point0, Vector3 point1, float radius, List<T> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(point0, layerMask);
		layerMask = global::GamePhysics.HandleIgnoreCollision(point1, layerMask);
		int count = UnityEngine.Physics.OverlapCapsuleNonAlloc(point0, point1, radius, global::GamePhysics.colBuffer, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList<T>(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x060041A5 RID: 16805 RVA: 0x0018B9E0 File Offset: 0x00189BE0
	public static void OverlapOBB<T>(OBB obb, List<T> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(obb.position, layerMask);
		int count = UnityEngine.Physics.OverlapBoxNonAlloc(obb.position, obb.extents, global::GamePhysics.colBuffer, obb.rotation, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList<T>(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x060041A6 RID: 16806 RVA: 0x0018BA28 File Offset: 0x00189C28
	public static void OverlapBounds<T>(Bounds bounds, List<T> list, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore) where T : Component
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(bounds.center, layerMask);
		int count = UnityEngine.Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, global::GamePhysics.colBuffer, Quaternion.identity, layerMask, triggerInteraction);
		global::GamePhysics.BufferToList<T>(global::GamePhysics.colBuffer, count, list);
	}

	// Token: 0x060041A7 RID: 16807 RVA: 0x0018BA70 File Offset: 0x00189C70
	private static void BufferToList<T>(Collider[] buffer, int count, List<T> list) where T : Component
	{
		for (int i = 0; i < count; i++)
		{
			T item;
			if (buffer[i].TryGetComponent<T>(out item))
			{
				list.Add(item);
			}
			buffer[i] = null;
		}
	}

	// Token: 0x060041A8 RID: 16808 RVA: 0x0018BAA0 File Offset: 0x00189CA0
	private static void HitBufferToList(int count, List<RaycastHit> list)
	{
		if (count >= global::GamePhysics.hitBuffer.Length)
		{
			Debug.LogWarning("Physics query is exceeding collider buffer length.");
		}
		for (int i = 0; i < count; i++)
		{
			list.Add(global::GamePhysics.hitBuffer[i]);
		}
	}

	// Token: 0x060041A9 RID: 16809 RVA: 0x0018BAE0 File Offset: 0x00189CE0
	public static bool TraceRealm(global::GamePhysics.Realm realm, Ray ray, float radius, out RaycastHit hitInfo, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(ray, radius, out raycastHit, maxDistance, layerMask, triggerInteraction, ignoreEntity))
		{
			hitInfo = raycastHit;
			return true;
		}
		hitInfo = default(RaycastHit);
		return false;
	}

	// Token: 0x060041AA RID: 16810 RVA: 0x0018BB14 File Offset: 0x00189D14
	public static void TraceRealmRays(global::GamePhysics.Realm realm, NativeArray<RaycastCommand> cmds, NativeArray<RaycastHit> hits, bool traceWater = true, ReadOnlySpan<global::BaseEntity> ignoreEntities = default(ReadOnlySpan<global::BaseEntity>))
	{
		global::GamePhysics.TraceRays(cmds, hits, 1, traceWater, ignoreEntities);
	}

	// Token: 0x060041AB RID: 16811 RVA: 0x0018BB24 File Offset: 0x00189D24
	public static global::BaseNetworkable TraceRealmEntity(global::GamePhysics.Realm realm, Ray ray, float radius = 0f, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		RaycastHit hit;
		if (!global::GamePhysics.Trace(ray, radius, out hit, maxDistance, layerMask, triggerInteraction, ignoreEntity))
		{
			return null;
		}
		return hit.GetEntity();
	}

	// Token: 0x060041AC RID: 16812 RVA: 0x0018BB4C File Offset: 0x00189D4C
	public static bool Trace(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAllUnordered(ray, radius, list, maxDistance, layerMask, triggerInteraction, ignoreEntity);
		if (list.Count == 0)
		{
			hitInfo = default(RaycastHit);
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
			return false;
		}
		global::GamePhysics.Sort(list);
		hitInfo = list[0];
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		return true;
	}

	// Token: 0x060041AD RID: 16813 RVA: 0x0018BBA4 File Offset: 0x00189DA4
	public static void TraceAll(Ray ray, float radius, List<RaycastHit> hits, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		global::GamePhysics.TraceAllUnordered(ray, radius, hits, maxDistance, layerMask, triggerInteraction, ignoreEntity);
		global::GamePhysics.Sort(hits);
	}

	// Token: 0x060041AE RID: 16814 RVA: 0x0018BBBC File Offset: 0x00189DBC
	public static void TraceAllUnordered(Ray ray, float radius, List<RaycastHit> hits, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal, global::BaseEntity ignoreEntity = null)
	{
		int num;
		if (radius == 0f)
		{
			num = UnityEngine.Physics.RaycastNonAlloc(ray, global::GamePhysics.hitBuffer, maxDistance, layerMask, triggerInteraction);
		}
		else
		{
			num = UnityEngine.Physics.SphereCastNonAlloc(ray, radius, global::GamePhysics.hitBuffer, maxDistance, layerMask, triggerInteraction);
		}
		Vector3 vector;
		Vector3 normal;
		if (num < global::GamePhysics.hitBuffer.Length && (layerMask & 16) != 0 && global::WaterSystem.Trace(ray, out vector, out normal, maxDistance))
		{
			RaycastHit raycastHit = new RaycastHit
			{
				point = vector,
				normal = normal,
				distance = (vector - ray.origin).magnitude
			};
			global::GamePhysics.hitBuffer[num++] = raycastHit;
		}
		if (num == 0)
		{
			return;
		}
		if (num >= global::GamePhysics.hitBuffer.Length)
		{
			Debug.LogWarning("Physics query is exceeding hit buffer length.");
		}
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit2 = global::GamePhysics.hitBuffer[i];
			if (global::GamePhysics.Verify(raycastHit2, ray.origin, ignoreEntity))
			{
				hits.Add(raycastHit2);
			}
		}
	}

	// Token: 0x060041AF RID: 16815 RVA: 0x0018BCAC File Offset: 0x00189EAC
	public static void TraceRaysUnordered(NativeArray<RaycastCommand> rays, NativeArray<RaycastHit> hits, int maxHitsPerTrace, bool traceWater = true, ReadOnlySpan<global::BaseEntity> ignoreEntities = default(ReadOnlySpan<global::BaseEntity>))
	{
		using (TimeWarning.New("GamePhysics.TraceRaysUnordered", 0))
		{
			int batchSize = global::GamePhysics.GetBatchSize(rays.Length, 4, 64);
			JobHandle jobHandle = RaycastCommand.ScheduleBatch(rays, hits, batchSize, maxHitsPerTrace, default(JobHandle));
			if (traceWater)
			{
				if (false)
				{
					JobHandle.ScheduleBatchedJobs();
					NativeArray<RaycastHit> hits2 = new NativeArray<RaycastHit>(rays.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
					JobHandle job = global::GamePhysics.TraceWaterRaysDeferred(hits2, rays, 1, default(JobHandle));
					JobHandle dependsOn = JobHandle.CombineDependencies(jobHandle, job);
					AppendRaycastHitsJob appendRaycastHitsJob = new AppendRaycastHitsJob
					{
						Dst = hits,
						Src = hits2.AsReadOnly(),
						DstMaxHitsPerBatch = maxHitsPerTrace,
						SrcMaxHitsPerBatch = 1
					};
					jobHandle = ref appendRaycastHitsJob.ScheduleByRef(dependsOn);
					hits2.Dispose(jobHandle);
				}
				else
				{
					jobHandle = global::GamePhysics.TraceWaterRaysDeferred(hits, rays, maxHitsPerTrace, jobHandle);
				}
			}
			jobHandle.Complete();
			global::GamePhysics.VerifyRays(hits, rays, maxHitsPerTrace, ignoreEntities);
		}
	}

	// Token: 0x060041B0 RID: 16816 RVA: 0x0018BDA4 File Offset: 0x00189FA4
	public static JobHandle TraceWaterRaysDeferred(NativeArray<RaycastHit> hits, NativeArray<RaycastCommand> rays, int maxHitsPerTrace, JobHandle inputDeps)
	{
		JobHandle result;
		using (TimeWarning.New("ScheduleTraceWaterRaysDeferred", 0))
		{
			if (!rays.IsCreated || rays.Length == 0)
			{
				result = inputDeps;
			}
			else
			{
				NativeList<Vector2i> waterIndices = new NativeList<Vector2i>(rays.Length, Allocator.TempJob);
				NativeList<Ray> nativeList = new NativeList<Ray>(rays.Length, Allocator.TempJob);
				NativeList<int> deepIndices = new NativeList<int>(rays.Length, Allocator.TempJob);
				NativeList<int> mainIndices = new NativeList<int>(rays.Length, Allocator.TempJob);
				NativeArray<bool> nativeArray = new NativeArray<bool>(rays.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<float> nativeArray2 = new NativeArray<float>(rays.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray3 = new NativeArray<Vector3>(rays.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray4 = new NativeArray<Vector3>(rays.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				PreProcessWaterRaysJob preProcessWaterRaysJob = new PreProcessWaterRaysJob
				{
					hits = hits.AsReadOnly(),
					rays = rays.AsReadOnly(),
					maxHitsPerTrace = maxHitsPerTrace,
					WaterIndices = waterIndices,
					WaterRays = nativeList,
					WaterMaxDists = nativeArray2,
					DeepIndices = deepIndices,
					MainIndices = mainIndices,
					DeepSeaBounds = global::DeepSeaManager.DeepSeaBounds
				};
				inputDeps = ref preProcessWaterRaysJob.ScheduleByRef(inputDeps);
				inputDeps = global::WaterSystem.ScheduleTraceBatchDefer(nativeList, nativeArray2, nativeArray, nativeArray3, nativeArray4, deepIndices, mainIndices, inputDeps);
				PostProcessWaterRaysJob postProcessWaterRaysJob = new PostProcessWaterRaysJob
				{
					hits = hits,
					rays = nativeList.AsDeferredJobArray(),
					WaterIndices = waterIndices,
					hitsSub = nativeArray,
					positionsSub = nativeArray3,
					normalsSub = nativeArray4
				};
				inputDeps = ref postProcessWaterRaysJob.ScheduleByRef(inputDeps);
				waterIndices.Dispose(inputDeps);
				nativeList.Dispose(inputDeps);
				deepIndices.Dispose(inputDeps);
				mainIndices.Dispose(inputDeps);
				nativeArray.Dispose(inputDeps);
				nativeArray2.Dispose(inputDeps);
				nativeArray3.Dispose(inputDeps);
				nativeArray4.Dispose(inputDeps);
				result = inputDeps;
			}
		}
		return result;
	}

	// Token: 0x060041B1 RID: 16817 RVA: 0x0018BFAC File Offset: 0x0018A1AC
	public unsafe static void VerifyRays(NativeArray<RaycastHit> hits, NativeArray<RaycastCommand> rays, int maxHitsPerCast, ReadOnlySpan<global::BaseEntity> ignoreEntities = default(ReadOnlySpan<global::BaseEntity>))
	{
		using (TimeWarning.New("VerifyRays", 0))
		{
			Debug.Assert(ignoreEntities.Length == 0 || rays.Length == ignoreEntities.Length);
			hits = hits.GetSubArray(0, rays.Length * maxHitsPerCast);
			using (NativeList<RaycastHit> colliderHits = new NativeList<RaycastHit>(hits.Length, Allocator.TempJob))
			{
				using (NativeList<int> colliderIndices = new NativeList<int>(hits.Length, Allocator.TempJob))
				{
					using (NativeList<Vector3> waterHits = new NativeList<Vector3>(hits.Length, Allocator.TempJob))
					{
						using (NativeList<int> waterIndices = new NativeList<int>(hits.Length, Allocator.TempJob))
						{
							GamePhysicsJobs.FilterRaycastHitsJob filterRaycastHitsJob = new GamePhysicsJobs.FilterRaycastHitsJob
							{
								ColliderHits = colliderHits,
								ColliderIndices = colliderIndices,
								WaterHits = waterHits,
								WaterIndices = waterIndices,
								Hits = hits.AsReadOnly(),
								HitsPerBatch = maxHitsPerCast
							};
							ref filterRaycastHitsJob.RunByRef<GamePhysicsJobs.FilterRaycastHitsJob>();
							NativeArray<bool> results = new NativeArray<bool>(hits.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
							using (NativeArray<bool> res = new NativeArray<bool>(waterHits.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
							{
								global::GamePhysics.VerifyWaterHits(waterHits.AsReadOnly(), res);
								UtilityJobs.ScatterToJob<bool> scatterToJob = new UtilityJobs.ScatterToJob<bool>
								{
									Results = results,
									Source = res.AsReadOnly(),
									Indices = waterIndices.AsReadOnly()
								};
								ref scatterToJob.RunByRef<UtilityJobs.ScatterToJob<bool>>();
								using (TimeWarning.New("VerifyColliderHits", 0))
								{
									waterHits.Clear();
									if (waterHits.Capacity < colliderHits.Length)
									{
										waterHits.SetCapacity(colliderHits.Length);
									}
									waterIndices.Clear();
									if (waterIndices.Capacity < colliderHits.Length)
									{
										waterIndices.SetCapacity(colliderHits.Length);
									}
									for (int i = 0; i < colliderIndices.Length; i++)
									{
										RaycastHit raycastHit = colliderHits[i];
										int num = colliderIndices[i];
										Collider collider = raycastHit.collider;
										if (collider is TerrainCollider)
										{
											Vector3 vector = raycastHit.point;
											if (vector == Vector3.zero && raycastHit.distance == 0f)
											{
												vector = rays[num].from;
											}
											waterHits.AddNoResize(vector);
											waterIndices.AddNoResize(num);
										}
										else
										{
											bool flag = true;
											if (ignoreEntities != default(ReadOnlySpan<global::BaseEntity>))
											{
												int index = num / maxHitsPerCast;
												global::BaseEntity b = *ignoreEntities[index];
												if (global::GamePhysics.CompareEntity(collider.ToBaseEntity(false), b))
												{
													flag = false;
												}
											}
											if (flag)
											{
												flag = collider.enabled;
											}
											results[num] = flag;
										}
									}
								}
								using (NativeArray<bool> res2 = new NativeArray<bool>(hits.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
								{
									global::GamePhysics.VerifyTerrainColliderHits(waterHits.AsReadOnly(), res2);
									UtilityJobs.ScatterToJob<bool> scatterToJob2 = new UtilityJobs.ScatterToJob<bool>
									{
										Results = results,
										Source = res2.AsReadOnly(),
										Indices = waterIndices.AsReadOnly()
									};
									ref scatterToJob2.RunByRef<UtilityJobs.ScatterToJob<bool>>();
									GamePhysicsJobs.RemoveInvalidRaycastHitsJob removeInvalidRaycastHitsJob = new GamePhysicsJobs.RemoveInvalidRaycastHitsJob
									{
										Hits = hits,
										AreValid = results.AsReadOnly(),
										HitsPerBatch = maxHitsPerCast
									};
									ref removeInvalidRaycastHitsJob.RunByRef<GamePhysicsJobs.RemoveInvalidRaycastHitsJob>();
									results.Dispose();
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060041B2 RID: 16818 RVA: 0x0018C3F4 File Offset: 0x0018A5F4
	private static void VerifyWaterHits(NativeArray<Vector3>.ReadOnly hits, NativeArray<bool> res)
	{
		if (hits.Length == 0)
		{
			return;
		}
		using (TimeWarning.New("VerifyWaterHits", 0))
		{
			if (global::WaterSystem.Collision == null)
			{
				UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
				{
					Values = res,
					Value = true
				};
				ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			}
			else
			{
				using (NativeArray<float> values = new NativeArray<float>(hits.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
				{
					UtilityJobs.FillJob<float> fillJob2 = new UtilityJobs.FillJob<float>
					{
						Values = values,
						Value = 0.01f
					};
					ref fillJob2.RunByRef<UtilityJobs.FillJob<float>>();
					global::WaterSystem.Collision.GetIgnore(hits, values.AsReadOnly(), res);
					UtilityJobs.FlipBoolJob flipBoolJob = new UtilityJobs.FlipBoolJob
					{
						Values = res
					};
					ref flipBoolJob.RunByRef<UtilityJobs.FlipBoolJob>();
				}
			}
		}
	}

	// Token: 0x060041B3 RID: 16819 RVA: 0x0018C4E4 File Offset: 0x0018A6E4
	private static void VerifyTerrainColliderHits(NativeArray<Vector3>.ReadOnly hits, NativeArray<bool> res)
	{
		if (hits.Length == 0)
		{
			return;
		}
		using (TimeWarning.New("VerifyTerrainColliderHits", 0))
		{
			if (global::TerrainMeta.Collision == null)
			{
				UtilityJobs.FillJob<bool> fillJob = new UtilityJobs.FillJob<bool>
				{
					Values = res,
					Value = true
				};
				ref fillJob.RunByRef<UtilityJobs.FillJob<bool>>();
			}
			else
			{
				using (NativeArray<float> values = new NativeArray<float>(hits.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
				{
					UtilityJobs.FillJob<float> fillJob2 = new UtilityJobs.FillJob<float>
					{
						Values = values,
						Value = 0.01f
					};
					ref fillJob2.RunByRef<UtilityJobs.FillJob<float>>();
					global::TerrainMeta.Collision.GetIgnore(hits, values.AsReadOnly(), res);
					UtilityJobs.FlipBoolJob flipBoolJob = new UtilityJobs.FlipBoolJob
					{
						Values = res
					};
					ref flipBoolJob.RunByRef<UtilityJobs.FlipBoolJob>();
				}
			}
		}
	}

	// Token: 0x060041B4 RID: 16820 RVA: 0x0018C5D4 File Offset: 0x0018A7D4
	public static void TraceRays(NativeArray<RaycastCommand> rays, NativeArray<RaycastHit> hits, int maxHitsPerTrace, bool traceWater = true, ReadOnlySpan<global::BaseEntity> ignoreEntities = default(ReadOnlySpan<global::BaseEntity>))
	{
		if (rays.Length == 0)
		{
			return;
		}
		int num = Mathf.Max(32, maxHitsPerTrace * 2);
		NativeArray<RaycastHit> nativeArray = new NativeArray<RaycastHit>(rays.Length * num, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		global::GamePhysics.TraceRaysUnordered(rays, nativeArray, num, traceWater, ignoreEntities);
		global::GamePhysics.SelectNearest(maxHitsPerTrace, nativeArray, hits, rays.Length, num, default(JobHandle)).Complete();
		nativeArray.Dispose();
	}

	// Token: 0x060041B5 RID: 16821 RVA: 0x0018C63C File Offset: 0x0018A83C
	public static void TraceSpheresUnordered(NativeArray<SpherecastCommand> spheres, NativeArray<RaycastHit> hits, int maxHitsPerTrace, bool traceWater = true)
	{
		using (TimeWarning.New("GamePhysics.TraceSpheresUnordered", 0))
		{
			int batchSize = global::GamePhysics.GetBatchSize(spheres.Length, 4, 64);
			JobHandle inputDeps = SpherecastCommand.ScheduleBatch(spheres, hits, batchSize, maxHitsPerTrace, default(JobHandle));
			if (traceWater)
			{
				inputDeps = global::GamePhysics.TraceWaterSpheresDeferred(hits, spheres, maxHitsPerTrace, inputDeps);
			}
			inputDeps.Complete();
			global::GamePhysics.VerifySpheres(hits, spheres, maxHitsPerTrace);
		}
	}

	// Token: 0x060041B6 RID: 16822 RVA: 0x0018C6B0 File Offset: 0x0018A8B0
	public static JobHandle TraceWaterSpheresDeferred(NativeArray<RaycastHit> hits, NativeArray<SpherecastCommand> spheres, int maxHitsPerTrace, JobHandle inputDeps)
	{
		JobHandle result;
		using (TimeWarning.New("ScheduleTraceWaterSpheresDeferred", 0))
		{
			if (!spheres.IsCreated || spheres.Length == 0)
			{
				result = inputDeps;
			}
			else
			{
				NativeList<Vector2i> waterIndices = new NativeList<Vector2i>(spheres.Length, Allocator.TempJob);
				NativeList<Ray> nativeList = new NativeList<Ray>(spheres.Length, Allocator.TempJob);
				NativeList<int> deepIndices = new NativeList<int>(spheres.Length, Allocator.TempJob);
				NativeList<int> mainIndices = new NativeList<int>(spheres.Length, Allocator.TempJob);
				NativeArray<bool> nativeArray = new NativeArray<bool>(spheres.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<float> nativeArray2 = new NativeArray<float>(spheres.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray3 = new NativeArray<Vector3>(spheres.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				NativeArray<Vector3> nativeArray4 = new NativeArray<Vector3>(spheres.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				PreProcessWaterSpheresJob preProcessWaterSpheresJob = new PreProcessWaterSpheresJob
				{
					hits = hits.AsReadOnly(),
					rays = spheres.AsReadOnly(),
					maxHitsPerTrace = maxHitsPerTrace,
					WaterIndices = waterIndices,
					WaterRays = nativeList,
					WaterMaxDists = nativeArray2,
					DeepIndices = deepIndices,
					MainIndices = mainIndices,
					DeepSeaBounds = global::DeepSeaManager.DeepSeaBounds
				};
				inputDeps = ref preProcessWaterSpheresJob.ScheduleByRef(inputDeps);
				inputDeps = global::WaterSystem.ScheduleTraceBatchDefer(nativeList, nativeArray2, nativeArray, nativeArray3, nativeArray4, deepIndices, mainIndices, inputDeps);
				PostProcessWaterRaysJob postProcessWaterRaysJob = new PostProcessWaterRaysJob
				{
					hits = hits,
					rays = nativeList.AsDeferredJobArray(),
					WaterIndices = waterIndices,
					hitsSub = nativeArray,
					positionsSub = nativeArray3,
					normalsSub = nativeArray4
				};
				inputDeps = ref postProcessWaterRaysJob.ScheduleByRef(inputDeps);
				waterIndices.Dispose(inputDeps);
				nativeList.Dispose(inputDeps);
				deepIndices.Dispose(inputDeps);
				mainIndices.Dispose(inputDeps);
				nativeArray.Dispose(inputDeps);
				nativeArray2.Dispose(inputDeps);
				nativeArray3.Dispose(inputDeps);
				nativeArray4.Dispose(inputDeps);
				result = inputDeps;
			}
		}
		return result;
	}

	// Token: 0x060041B7 RID: 16823 RVA: 0x0018C8B8 File Offset: 0x0018AAB8
	public static void VerifySpheres(NativeArray<RaycastHit> hits, NativeArray<SpherecastCommand> spheres, int maxHitsPerCast)
	{
		using (TimeWarning.New("VerifySpheres", 0))
		{
			for (int i = 0; i < spheres.Length; i++)
			{
				SpherecastCommand spherecastCommand = spheres[i];
				int num = i * maxHitsPerCast;
				int num2 = 0;
				for (int j = 0; j < maxHitsPerCast; j++)
				{
					int index = i * maxHitsPerCast + j;
					RaycastHit raycastHit = hits[index];
					if (hits[index].normal == Vector3.zero)
					{
						break;
					}
					if (global::GamePhysics.Verify(raycastHit, spherecastCommand.origin, null))
					{
						hits[num + num2++] = raycastHit;
					}
				}
				if (num2 < maxHitsPerCast)
				{
					hits[num + num2] = default(RaycastHit);
				}
			}
		}
	}

	// Token: 0x060041B8 RID: 16824 RVA: 0x0018C994 File Offset: 0x0018AB94
	public static void TraceSpheres(NativeArray<SpherecastCommand> spheres, NativeArray<RaycastHit> hits, int maxHitsPerTrace, bool traceWater = true)
	{
		global::GamePhysics.TraceSpheresUnordered(spheres, hits, maxHitsPerTrace, traceWater);
		global::GamePhysics.Sort(hits, spheres.Length, maxHitsPerTrace);
	}

	// Token: 0x060041B9 RID: 16825 RVA: 0x0018C9B0 File Offset: 0x0018ABB0
	public static bool LineOfSightRadius(Vector3 p0, Vector3 p1, int layerMask, float radius, float padding0, float padding1, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightInternal(p0, p1, layerMask, radius, padding0, padding1, ignoreEntity);
	}

	// Token: 0x060041BA RID: 16826 RVA: 0x0018C9C4 File Offset: 0x0018ABC4
	public static bool LineOfSightRadius(Vector3 p0, Vector3 p1, int layerMask, float radius, float padding, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightInternal(p0, p1, layerMask, radius, padding, padding, ignoreEntity);
	}

	// Token: 0x060041BB RID: 16827 RVA: 0x0018C9D8 File Offset: 0x0018ABD8
	public static bool LineOfSightRadius(Vector3 p0, Vector3 p1, int layerMask, float radius, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightInternal(p0, p1, layerMask, radius, 0f, 0f, ignoreEntity);
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x0018C9F0 File Offset: 0x0018ABF0
	public static bool LineOfSight(Vector3 p0, Vector3 p1, int layerMask, float padding0, float padding1, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightRadius(p0, p1, layerMask, 0f, padding0, padding1, ignoreEntity);
	}

	// Token: 0x060041BD RID: 16829 RVA: 0x0018CA04 File Offset: 0x0018AC04
	public static bool LineOfSight(Vector3 p0, Vector3 p1, int layerMask, float padding, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightRadius(p0, p1, layerMask, 0f, padding, padding, ignoreEntity);
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x0018CA18 File Offset: 0x0018AC18
	public static bool LineOfSight(Vector3 p0, Vector3 p1, int layerMask, global::BaseEntity ignoreEntity = null)
	{
		return global::GamePhysics.LineOfSightRadius(p0, p1, layerMask, 0f, 0f, 0f, ignoreEntity);
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x0018CA34 File Offset: 0x0018AC34
	private static bool LineOfSightInternal(Vector3 p0, Vector3 p1, int layerMask, float radius, float padding0, float padding1, global::BaseEntity ignoreEntity = null)
	{
		if (!global::ValidBounds.TestOuterBounds(p0))
		{
			return false;
		}
		if (!global::ValidBounds.TestOuterBounds(p1))
		{
			return false;
		}
		Vector3 a = p1 - p0;
		float magnitude = a.magnitude;
		if (magnitude <= padding0 + padding1)
		{
			return true;
		}
		Vector3 vector = a / magnitude;
		Ray ray = new Ray(p0 + vector * padding0, vector);
		float maxDistance = magnitude - padding0 - padding1;
		RaycastHit raycastHit;
		bool flag;
		if (!ignoreEntity.IsRealNull() || (layerMask & 8388608) != 0)
		{
			flag = global::GamePhysics.Trace(ray, 0f, out raycastHit, maxDistance, layerMask, QueryTriggerInteraction.Ignore, ignoreEntity);
			if (radius > 0f && !flag)
			{
				flag = global::GamePhysics.Trace(ray, radius, out raycastHit, maxDistance, layerMask, QueryTriggerInteraction.Ignore, ignoreEntity);
			}
		}
		else
		{
			flag = UnityEngine.Physics.Raycast(ray, out raycastHit, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
			if (radius > 0f && !flag)
			{
				flag = UnityEngine.Physics.SphereCast(ray, radius, out raycastHit, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
			}
		}
		if (!flag)
		{
			if (ConVar.Vis.lineofsight)
			{
				global::ConsoleNetwork.BroadcastToAllClients("ddraw.line", new object[]
				{
					60f,
					Color.green,
					p0,
					p1
				});
			}
			return true;
		}
		if (ConVar.Vis.lineofsight)
		{
			global::ConsoleNetwork.BroadcastToAllClients("ddraw.line", new object[]
			{
				60f,
				Color.red,
				p0,
				p1
			});
			global::ConsoleNetwork.BroadcastToAllClients("ddraw.text", new object[]
			{
				60f,
				Color.white,
				raycastHit.point,
				raycastHit.collider.name
			});
		}
		return false;
	}

	// Token: 0x060041C0 RID: 16832 RVA: 0x0018CBE4 File Offset: 0x0018ADE4
	public static bool Verify(RaycastHit hitInfo, Vector3 rayOrigin, global::BaseEntity ignoreEntity = null)
	{
		Vector3 vector = hitInfo.point;
		if (hitInfo.collider is TerrainCollider && vector == Vector3.zero && hitInfo.distance == 0f)
		{
			vector = rayOrigin;
		}
		return global::GamePhysics.Verify(hitInfo.collider, vector, ignoreEntity);
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0018CC34 File Offset: 0x0018AE34
	public static bool Verify(Collider collider, Vector3 point, global::BaseEntity ignoreEntity = null)
	{
		if (collider == null)
		{
			return !global::WaterSystem.Collision || !global::WaterSystem.Collision.GetIgnore(point, 0.01f);
		}
		if (collider is TerrainCollider)
		{
			return !global::TerrainMeta.Collision || !global::TerrainMeta.Collision.GetIgnore(point, 0.01f);
		}
		return (ignoreEntity.IsRealNull() || !global::GamePhysics.CompareEntity(collider.ToBaseEntity(false), ignoreEntity)) && collider.enabled;
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x0018CCB8 File Offset: 0x0018AEB8
	public static bool CompareEntity(global::BaseEntity a, global::BaseEntity b)
	{
		return !a.IsRealNull() && !b.IsRealNull() && a == b;
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x0018CCD8 File Offset: 0x0018AED8
	public static int HandleIgnoreCollision(Vector3 position, int layerMask)
	{
		int num = 8388608;
		if ((layerMask & num) != 0 && global::TerrainMeta.Collision && global::TerrainMeta.Collision.GetIgnore(position, 0.01f))
		{
			layerMask &= ~num;
		}
		int num2 = 16;
		if ((layerMask & num2) != 0 && global::WaterSystem.Collision && global::WaterSystem.Collision.GetIgnore(position, 0.01f))
		{
			layerMask &= ~num2;
		}
		return layerMask;
	}

	// Token: 0x060041C4 RID: 16836 RVA: 0x0018CD44 File Offset: 0x0018AF44
	public static void HandleIgnoreTerrain(NativeArray<Vector3>.ReadOnly positions, NativeArray<bool> hitIgnoreVolumes)
	{
		NativeArray<float> values = new NativeArray<float>(positions.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		UtilityJobs.FillJob<float> fillJob = new UtilityJobs.FillJob<float>
		{
			Values = values,
			Value = 0.01f
		};
		ref fillJob.RunByRef<UtilityJobs.FillJob<float>>();
		global::TerrainMeta.Collision.GetIgnore(positions, values.AsReadOnly(), hitIgnoreVolumes);
		values.Dispose();
	}

	// Token: 0x060041C5 RID: 16837 RVA: 0x0018CDA0 File Offset: 0x0018AFA0
	public static void HandleIgnoreWater(NativeArray<Vector3>.ReadOnly positions, NativeArray<bool> hitIgnoreVolumes)
	{
		NativeArray<float> values = new NativeArray<float>(positions.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		UtilityJobs.FillJob<float> fillJob = new UtilityJobs.FillJob<float>
		{
			Values = values,
			Value = 0.01f
		};
		ref fillJob.RunByRef<UtilityJobs.FillJob<float>>();
		global::WaterSystem.Collision.GetIgnore(positions, values.AsReadOnly(), hitIgnoreVolumes);
		values.Dispose();
	}

	// Token: 0x060041C6 RID: 16838 RVA: 0x0018CDFC File Offset: 0x0018AFFC
	public static void HandleIgnoreCollision(NativeArray<Vector3>.ReadOnly positions, NativeArray<int> layerMasks, global::GamePhysics.MasksToValidate validate = global::GamePhysics.MasksToValidate.All)
	{
		if (validate.HasFlag(global::GamePhysics.MasksToValidate.Terrain))
		{
			NativeArray<bool> hitIgnoreVolumes = new NativeArray<bool>(positions.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::GamePhysics.HandleIgnoreTerrain(positions, hitIgnoreVolumes);
			GamePhysicsJobs.RemoveLayerMaskJob removeLayerMaskJob = new GamePhysicsJobs.RemoveLayerMaskJob
			{
				LayerMasks = layerMasks,
				ShouldIgnore = hitIgnoreVolumes.AsReadOnly(),
				MaskToRemove = 8388608
			};
			ref removeLayerMaskJob.RunByRef<GamePhysicsJobs.RemoveLayerMaskJob>();
			hitIgnoreVolumes.Dispose();
		}
		if (validate.HasFlag(global::GamePhysics.MasksToValidate.Water))
		{
			NativeArray<bool> hitIgnoreVolumes2 = new NativeArray<bool>(positions.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			global::GamePhysics.HandleIgnoreWater(positions, hitIgnoreVolumes2);
			GamePhysicsJobs.RemoveLayerMaskJob removeLayerMaskJob2 = new GamePhysicsJobs.RemoveLayerMaskJob
			{
				LayerMasks = layerMasks,
				ShouldIgnore = hitIgnoreVolumes2.AsReadOnly(),
				MaskToRemove = 16
			};
			ref removeLayerMaskJob2.RunByRef<GamePhysicsJobs.RemoveLayerMaskJob>();
			hitIgnoreVolumes2.Dispose();
		}
	}

	// Token: 0x060041C7 RID: 16839 RVA: 0x0018CED0 File Offset: 0x0018B0D0
	public static void Sort(List<RaycastHit> hits)
	{
		hits.Sort((RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
	}

	// Token: 0x060041C8 RID: 16840 RVA: 0x0018CEF8 File Offset: 0x0018B0F8
	public static void Sort(RaycastHit[] hits)
	{
		Array.Sort<RaycastHit>(hits, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
	}

	// Token: 0x060041C9 RID: 16841 RVA: 0x0018CF20 File Offset: 0x0018B120
	public static void Sort(NativeArray<RaycastHit> hits, int queryCount, int maxHitsPerQuery)
	{
		using (TimeWarning.New("GamePhysics.Sort", 0))
		{
			global::GamePhysics.SortDeferred(hits, queryCount, maxHitsPerQuery, default(JobHandle)).Complete();
		}
	}

	// Token: 0x060041CA RID: 16842 RVA: 0x0018CF70 File Offset: 0x0018B170
	public static JobHandle SortDeferred(NativeArray<RaycastHit> hits, int queryCount, int maxHitsPerQuery, JobHandle dependsOn = default(JobHandle))
	{
		JobHandle jobHandle;
		using (TimeWarning.New("GamePhysics.SortDeferred", 0))
		{
			NativeArray<int> counts = new NativeArray<int>(queryCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			GamePhysicsJobs.CountRaycastHitsJobs countRaycastHitsJobs = new GamePhysicsJobs.CountRaycastHitsJobs
			{
				Counts = counts,
				Hits = hits.AsReadOnly(),
				MaxHitsPerRay = maxHitsPerQuery
			};
			ref countRaycastHitsJobs.RunByRef<GamePhysicsJobs.CountRaycastHitsJobs>();
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(counts.Length, Allocator.Temp);
			NativeList<SortJob<RaycastHit, GamePhysicsJobs.RaycastHitComparer>> results = new NativeList<SortJob<RaycastHit, GamePhysicsJobs.RaycastHitComparer>>(queryCount, Allocator.TempJob);
			GamePhysicsJobs.GenerateRaycastSortJobs<RaycastHit, GamePhysicsJobs.RaycastHitComparer> generateRaycastSortJobs = new GamePhysicsJobs.GenerateRaycastSortJobs<RaycastHit, GamePhysicsJobs.RaycastHitComparer>
			{
				Results = results,
				Data = hits,
				Counts = counts.AsReadOnly(),
				Comp = default(GamePhysicsJobs.RaycastHitComparer)
			};
			ref generateRaycastSortJobs.RunByRef<GamePhysicsJobs.GenerateRaycastSortJobs<RaycastHit, GamePhysicsJobs.RaycastHitComparer>>();
			foreach (SortJob<RaycastHit, GamePhysicsJobs.RaycastHitComparer> sortJob in results)
			{
				jobHandle = default(JobHandle);
				nativeList.AddNoResize(sortJob.Schedule(jobHandle));
			}
			results.Dispose();
			JobHandle jobHandle2 = JobHandle.CombineDependencies(nativeList.AsArray());
			nativeList.Dispose();
			counts.Dispose(jobHandle2);
			jobHandle = jobHandle2;
		}
		return jobHandle;
	}

	// Token: 0x060041CB RID: 16843 RVA: 0x0018D0D4 File Offset: 0x0018B2D4
	public static int GetBatchSize(int count, int subdivideFactor = 4, int minBatchSize = 64)
	{
		return Math.Max(count / JobsUtility.JobWorkerCount / subdivideFactor, minBatchSize);
	}

	// Token: 0x060041CC RID: 16844 RVA: 0x0018D0E8 File Offset: 0x0018B2E8
	public static JobHandle SelectNearest(int nearestCount, NativeArray<RaycastHit> from, NativeArray<RaycastHit> to, int queryCount, int maxHitsPerQuery, JobHandle dependsOn = default(JobHandle))
	{
		Debug.Assert(maxHitsPerQuery > 0, "Invalid maxHitsPerQuery param!");
		Debug.Assert(nearestCount < maxHitsPerQuery, "Invalid nearestCount param!");
		if (nearestCount == 1)
		{
			GamePhysicsJobs.SelectNearestHitsJob selectNearestHitsJob = new GamePhysicsJobs.SelectNearestHitsJob
			{
				Results = to,
				Hits = from.AsReadOnly(),
				HitsPerBatch = maxHitsPerQuery
			};
			return ref selectNearestHitsJob.ScheduleByRef(dependsOn);
		}
		JobHandle dependsOn2 = global::GamePhysics.SortDeferred(from, queryCount, maxHitsPerQuery, dependsOn);
		GamePhysicsJobs.SelectNearestNHitsJob selectNearestNHitsJob = new GamePhysicsJobs.SelectNearestNHitsJob
		{
			Results = to,
			Hits = from.AsReadOnly(),
			HitsPerBatch = maxHitsPerQuery,
			SelectCount = nearestCount
		};
		return ref selectNearestNHitsJob.ScheduleByRef(dependsOn2);
	}

	// Token: 0x04002EF8 RID: 12024
	public const int BufferLength = 32768;

	// Token: 0x04002EF9 RID: 12025
	private static RaycastHit[] hitBuffer = new RaycastHit[32768];

	// Token: 0x04002EFA RID: 12026
	private static RaycastHit[] hitBufferB = new RaycastHit[32768];

	// Token: 0x04002EFB RID: 12027
	private static Collider[] colBuffer = new Collider[32768];

	// Token: 0x04002EFC RID: 12028
	public const int DefaultMaxResultsPerQuery = 16;

	// Token: 0x020006A4 RID: 1700
	public enum Realm
	{
		// Token: 0x04002EFE RID: 12030
		Client,
		// Token: 0x04002EFF RID: 12031
		Server
	}

	// Token: 0x020006A5 RID: 1701
	[Flags]
	public enum MasksToValidate : byte
	{
		// Token: 0x04002F01 RID: 12033
		None = 0,
		// Token: 0x04002F02 RID: 12034
		Terrain = 1,
		// Token: 0x04002F03 RID: 12035
		Water = 2,
		// Token: 0x04002F04 RID: 12036
		All = 3
	}
}
