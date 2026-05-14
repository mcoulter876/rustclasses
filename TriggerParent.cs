using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Rust;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UtilityJobs;

// Token: 0x02000B86 RID: 2950
[RequireComponent(typeof(Collider))]
public class TriggerParent : global::TriggerBase, IStableIndex, IServerComponent
{
	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x06005873 RID: 22643 RVA: 0x001F40F4 File Offset: 0x001F22F4
	// (set) Token: 0x06005874 RID: 22644 RVA: 0x001F40FC File Offset: 0x001F22FC
	[ServerVar(Help = "0 - old InvokeHandler, 1 - Jobs", Default = "1")]
	public static int TickMode
	{
		get
		{
			return global::TriggerParent._TickMode;
		}
		set
		{
			if (global::TriggerParent._TickMode != value)
			{
				int tickMode = global::TriggerParent._TickMode;
				if (tickMode != 0)
				{
					if (tickMode != 1)
					{
					}
				}
				else
				{
					foreach (global::TriggerParent triggerParent in global::TriggerParent.ActiveTriggers.Valid)
					{
						triggerParent.CancelInvoke(new Action(triggerParent.OnTick));
					}
				}
				global::TriggerParent._TickMode = value;
				tickMode = global::TriggerParent._TickMode;
				if (tickMode != 0)
				{
					if (tickMode != 1)
					{
						return;
					}
				}
				else
				{
					using (StableObjectCache<global::TriggerParent>.ValidEnumerator enumerator = global::TriggerParent.ActiveTriggers.Valid.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							global::TriggerParent triggerParent2 = enumerator.Current;
							triggerParent2.InvokeRepeating(new Action(triggerParent2.OnTick), 0f, 0f);
						}
						return;
					}
				}
				ref global::TriggerParent.LastTriggerLocalPos.Expand(global::TriggerParent.ActiveTriggers.Objects.Length, NativeArrayOptions.UninitializedMemory, true, false);
				UtilityJobs.FillJob<Vector3> fillJob = new UtilityJobs.FillJob<Vector3>
				{
					Values = global::TriggerParent.LastTriggerLocalPos,
					Value = Vector3.negativeInfinity
				};
				ref fillJob.RunByRef<UtilityJobs.FillJob<Vector3>>();
			}
		}
	}

	// Token: 0x06005875 RID: 22645 RVA: 0x001F422C File Offset: 0x001F242C
	public static void InitInternalState()
	{
		global::TriggerParent.DisposeInternalState();
		global::TriggerParent.TraceCommands = new NativeList<RaycastCommand>(64, Allocator.Persistent);
		global::TriggerParent.TraceHits = new NativeArray<RaycastHit>(64, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::TriggerParent.ClippingOBBs = new NativeList<OBB>(64, Allocator.Persistent);
		global::TriggerParent.ClippingOBBLayerMasks = new NativeList<int>(64, Allocator.Persistent);
		global::TriggerParent.ClippingHits = new NativeArray<ColliderHit>(64, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		global::TriggerParent.LastTriggerLocalPos = new NativeArray<Vector3>(64, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
	}

	// Token: 0x06005876 RID: 22646 RVA: 0x001F42A0 File Offset: 0x001F24A0
	public static void DisposeInternalState()
	{
		ref global::TriggerParent.TraceCommands.SafeDispose<RaycastCommand>();
		ref global::TriggerParent.TraceHits.SafeDispose<RaycastHit>();
		ref global::TriggerParent.ClippingOBBs.SafeDispose<OBB>();
		ref global::TriggerParent.ClippingOBBLayerMasks.SafeDispose<int>();
		ref global::TriggerParent.ClippingHits.SafeDispose<ColliderHit>();
		ref global::TriggerParent.LastTriggerLocalPos.SafeDispose<Vector3>();
	}

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x06005877 RID: 22647 RVA: 0x001F42E0 File Offset: 0x001F24E0
	// (set) Token: 0x06005878 RID: 22648 RVA: 0x001F42E8 File Offset: 0x001F24E8
	public int StableIndex { get; set; } = -1;

	// Token: 0x06005879 RID: 22649 RVA: 0x001F42F4 File Offset: 0x001F24F4
	private void AddToActiveTriggers()
	{
		if (this.StableIndex != -1)
		{
			return;
		}
		global::TriggerParent.ActiveTriggers.Add(this);
		int tickMode = global::TriggerParent._TickMode;
		if (tickMode == 0)
		{
			base.InvokeRepeating(new Action(this.OnTick), 0f, 0f);
			return;
		}
		if (tickMode != 1)
		{
			return;
		}
		ref global::TriggerParent.LastTriggerLocalPos.Expand(global::TriggerParent.ActiveTriggers.Objects.Length, NativeArrayOptions.UninitializedMemory, true, false);
		global::TriggerParent.LastTriggerLocalPos[this.StableIndex] = Vector3.negativeInfinity;
	}

	// Token: 0x0600587A RID: 22650 RVA: 0x001F4370 File Offset: 0x001F2570
	private void RemoveFromActiveTriggers()
	{
		if (this.StableIndex == -1)
		{
			return;
		}
		global::TriggerParent.ActiveTriggers.Remove(this);
		if (global::TriggerParent._TickMode == 0)
		{
			base.CancelInvoke(new Action(this.OnTick));
		}
	}

	// Token: 0x0600587B RID: 22651 RVA: 0x001F43A0 File Offset: 0x001F25A0
	public static void RunOnTick()
	{
		int tickMode = global::TriggerParent.TickMode;
		if (tickMode != 0 && tickMode == 1)
		{
			global::TriggerParent.RunCustomJobsQueue();
		}
	}

	// Token: 0x0600587C RID: 22652 RVA: 0x001F43C0 File Offset: 0x001F25C0
	private static void RunCustomJobsQueue()
	{
		NativeList<int> toUpdate = new NativeList<int>(global::TriggerParent.ActiveTriggers.Count, Allocator.Temp);
		int overlapCount = global::TriggerParent.UpdateTriggerParams(toUpdate);
		global::TriggerParent.ShouldParentEntitiesJobs(toUpdate.AsReadOnly(), overlapCount);
		toUpdate.Dispose();
	}

	// Token: 0x0600587D RID: 22653 RVA: 0x001F4400 File Offset: 0x001F2600
	private static int UpdateTriggerParams(NativeList<int> toUpdate)
	{
		int num = 0;
		foreach (global::TriggerParent triggerParent in global::TriggerParent.ActiveTriggers.Valid)
		{
			if (!triggerParent.entityContents.IsNullOrEmpty<global::BaseEntity>())
			{
				toUpdate.AddNoResize(triggerParent.StableIndex);
				num += triggerParent.entityContents.Count;
			}
		}
		return num;
	}

	// Token: 0x0600587E RID: 22654 RVA: 0x001F4480 File Offset: 0x001F2680
	private static void ShouldParentEntitiesJobs(NativeArray<int>.ReadOnly toUpdate, int overlapCount)
	{
		using (TimeWarning.New("ShouldParentEntitiesJobs", 0))
		{
			global::TriggerParent.AreSwimmingState areSwimmingState = new global::TriggerParent.AreSwimmingState(overlapCount);
			try
			{
				ref global::TriggerParent.TraceCommands.Expand(overlapCount, false);
				global::TriggerParent.HasObjUnderFeetState hasObjUnderFeetState = new global::TriggerParent.HasObjUnderFeetState(overlapCount, global::TriggerParent.TraceCommands);
				ref global::TriggerParent.ClippingOBBs.Expand(overlapCount, false);
				ref global::TriggerParent.ClippingOBBLayerMasks.Expand(overlapCount, false);
				global::TriggerParent.IsClippingState isClippingState = new global::TriggerParent.IsClippingState(overlapCount, global::TriggerParent.ClippingOBBs, global::TriggerParent.ClippingOBBLayerMasks);
				BufferList<global::BaseEntity> bufferList = Facepunch.Pool.Get<BufferList<global::BaseEntity>>();
				if (bufferList.Capacity < overlapCount)
				{
					bufferList.Resize(overlapCount);
				}
				using (NativeList<int> entToTriggerLookup = new NativeList<int>(overlapCount, Allocator.Temp))
				{
					using (NativeList<bool> shouldParentEnt = new NativeList<bool>(overlapCount, Allocator.Temp))
					{
						global::TriggerParent.InitialShouldParentChecks(toUpdate, areSwimmingState, isClippingState, hasObjUnderFeetState, bufferList, entToTriggerLookup, shouldParentEnt);
						isClippingState.OBBOverlapsHandle = default(JobHandle);
						if (isClippingState.OBBs.Length > 0)
						{
							global::TriggerParent.IsClippingState.ReadOnly readOnly = isClippingState.AsReadOnly();
							isClippingState.OBBOverlapsHandle = global::TriggerParent.ScheduleClippingOverlaps(readOnly);
						}
						if (areSwimmingState.Players.Count > 0)
						{
							global::TriggerParent.AreSwimmingState.ReadOnly readOnly2 = areSwimmingState.AsReadOnly();
							global::TriggerParent.RunAreSwimmingChecks(readOnly2, shouldParentEnt.AsArray());
						}
						if (hasObjUnderFeetState.Commands.Length > 0)
						{
							global::TriggerParent.HasObjUnderFeetState.ReadOnly readOnly3 = hasObjUnderFeetState.AsReadOnly();
							global::TriggerParent.RunCheckForObjUnderFeet(readOnly3, shouldParentEnt.AsArray());
						}
						if (isClippingState.OBBs.Length > 0)
						{
							global::TriggerParent.IsClippingState.ReadOnly readOnly = isClippingState.AsReadOnly();
							global::TriggerParent.RunClippingChecks(readOnly, bufferList.ContentReadOnlySpan(), shouldParentEnt.AsArray());
						}
						global::TriggerParent.CommitShouldParentResults(bufferList.ContentReadOnlySpan(), entToTriggerLookup.AsReadOnly(), shouldParentEnt.AsReadOnly());
						Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref bufferList);
						hasObjUnderFeetState.Dispose();
						isClippingState.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)areSwimmingState).Dispose();
			}
		}
	}

	// Token: 0x0600587F RID: 22655 RVA: 0x001F469C File Offset: 0x001F289C
	private unsafe static void InitialShouldParentChecks(NativeArray<int>.ReadOnly toUpdate, in global::TriggerParent.AreSwimmingState areSwimmingState, in global::TriggerParent.IsClippingState isClippingState, in global::TriggerParent.HasObjUnderFeetState hasObjUnderFeetState, BufferList<global::BaseEntity> entities, NativeList<int> entToTriggerLookup, NativeList<bool> shouldParentEnt)
	{
		using (TimeWarning.New("InitialShouldParentChecks", 0))
		{
			int frameCount = UnityEngine.Time.frameCount;
			bool flag = global::TriggerParent.UsePlayerV2Shortcuts && ConVar.Server.UsePlayerTasks;
			foreach (int num in toUpdate)
			{
				global::TriggerParent triggerParent = *global::TriggerParent.ActiveTriggers.All[num];
				global::BaseMountable baseMountable = triggerParent.associatedMountable;
				bool flag2 = baseMountable != null;
				bool flag3 = !global::TriggerParent.AllowTriggerSleeping;
				if (!flag3)
				{
					flag3 = (triggerParent.TriggerMovementMask == global::BaseEntity.Axis.None);
				}
				if (!flag3)
				{
					Vector3 localPosition = triggerParent.transform.localPosition;
					global::TriggerParent.LastTriggerLocalPos[num] - localPosition;
					flag3 = ((global::BaseEntity.ComparePos(global::TriggerParent.LastTriggerLocalPos[num], localPosition) & triggerParent.TriggerMovementMask) > global::BaseEntity.Axis.None);
					if (flag3)
					{
						global::TriggerParent.LastTriggerLocalPos[num] = localPosition;
					}
				}
				foreach (global::BaseEntity baseEntity in triggerParent.entityContents)
				{
					if (baseEntity.IsValid() && !baseEntity.IsDestroyed)
					{
						bool flag4 = triggerParent.EntityMovementMask == global::BaseEntity.Axis.None;
						if (!flag4)
						{
							flag4 = ((baseEntity.HasMovedInLS(frameCount) & triggerParent.EntityMovementMask) > global::BaseEntity.Axis.None);
						}
						if (flag3 || flag4)
						{
							bool flag5 = false;
							bool flag6 = false;
							global::BasePlayer basePlayer = null;
							if (baseEntity.canTriggerParent)
							{
								if (!triggerParent.overrideOtherTriggers)
								{
									global::BaseEntity parentEntity = baseEntity.GetParentEntity();
									if (parentEntity.IsValid() && parentEntity != triggerParent.Entity)
									{
										goto IL_284;
									}
								}
								global::TriggerParentExclusion triggerParentExclusion = baseEntity.FindTrigger<global::TriggerParentExclusion>();
								if (triggerParentExclusion != null && triggerParentExclusion.IgnoreIfOnLadder)
								{
									global::BasePlayer basePlayer2 = baseEntity as global::BasePlayer;
									if (basePlayer2 != null && ((flag && basePlayer2.StableIndex != -1) ? global::BasePlayer.ReadCachedStates[basePlayer2.StableIndex].IsOnLadder : basePlayer2.OnLadder()))
									{
										goto IL_284;
									}
								}
								basePlayer = baseEntity.ToPlayer();
								if (basePlayer != null)
								{
									if (!triggerParent.parentSwimmers)
									{
										if (flag && basePlayer.StableIndex != -1)
										{
											if (global::BasePlayer.ReadCachedStates[basePlayer.StableIndex].IsSwimming)
											{
												goto IL_284;
											}
										}
										else
										{
											flag6 = true;
										}
									}
									if ((!triggerParent.parentMountedPlayers && basePlayer.isMounted) || (!triggerParent.parentSleepers && basePlayer.IsSleeping()) || (flag2 && basePlayer.isMounted && !triggerParent.IsParentedToUs(basePlayer) && !baseMountable.HasValidDismountPosition(basePlayer)))
									{
										goto IL_284;
									}
								}
								flag5 = true;
							}
							IL_284:
							if (flag5)
							{
								if (!triggerParent.parentSwimmers && flag6)
								{
									Transform transform = basePlayer.transform;
									areSwimmingState.Players.Add(basePlayer);
									NativeList<Vector3> posi = areSwimmingState.Posi;
									posi.AddNoResize(transform.position);
									NativeList<Quaternion> rots = areSwimmingState.Rots;
									rots.AddNoResize(transform.rotation);
									NativeList<int> nativeList = areSwimmingState.EntLookup;
									nativeList.AddNoResize(shouldParentEnt.Length);
								}
								if (triggerParent.checkForObjUnderFeet)
								{
									Vector3 from = baseEntity.PivotPoint() + baseEntity.transform.up * 0.1f;
									float distance = triggerParent.triggerHeight + 0.1f;
									QueryParameters queryParameters = new QueryParameters(1503731969, false, QueryTriggerInteraction.Ignore, false);
									RaycastCommand value = new RaycastCommand(from, -triggerParent.transform.up, queryParameters, distance);
									NativeList<RaycastCommand> commands = hasObjUnderFeetState.Commands;
									commands.AddNoResize(value);
									hasObjUnderFeetState.IgnoreEnts.Add(baseEntity);
									NativeList<int> nativeList = hasObjUnderFeetState.TriggerLookup;
									nativeList.AddNoResize(num);
									nativeList = hasObjUnderFeetState.EntLookup;
									nativeList.AddNoResize(shouldParentEnt.Length);
								}
								if (triggerParent.doClippingCheck && !(baseEntity is global::BaseCorpse))
								{
									NativeList<OBB> obbs = isClippingState.OBBs;
									obbs.AddNoResize(baseEntity.WorldSpaceBounds());
									NativeList<int> nativeList = isClippingState.OBBLayerMasks;
									nativeList.AddNoResize(1218511105);
									nativeList = isClippingState.TriggerLookup;
									nativeList.AddNoResize(num);
									nativeList = isClippingState.EntLookup;
									nativeList.AddNoResize(shouldParentEnt.Length);
								}
							}
							entities.Add(baseEntity);
							entToTriggerLookup.AddNoResize(num);
							shouldParentEnt.AddNoResize(flag5);
						}
					}
				}
			}
		}
	}

	// Token: 0x06005880 RID: 22656 RVA: 0x001F4B58 File Offset: 0x001F2D58
	private static JobHandle ScheduleClippingOverlaps(in global::TriggerParent.IsClippingState.ReadOnly state)
	{
		JobHandle result;
		using (TimeWarning.New("ScheduleClippingOverlaps", 0))
		{
			NativeArray<OBB>.ReadOnly obbs = state.OBBs;
			ref global::TriggerParent.ClippingHits.Expand(obbs.Length * 6, NativeArrayOptions.UninitializedMemory, false, false);
			JobHandle jobHandle = global::GamePhysics.OverlapOBBs(state.OBBs, state.OBBLayerMasks, global::TriggerParent.ClippingHits, 6, QueryTriggerInteraction.Ignore, global::GamePhysics.MasksToValidate.Terrain);
			JobHandle.ScheduleBatchedJobs();
			result = jobHandle;
		}
		return result;
	}

	// Token: 0x06005881 RID: 22657 RVA: 0x001F4BCC File Offset: 0x001F2DCC
	private static void RunAreSwimmingChecks(in global::TriggerParent.AreSwimmingState.ReadOnly state, NativeArray<bool> shouldParentEnt)
	{
		using (TimeWarning.New("RunAreSwimmingChecks", 0))
		{
			NativeArray<Vector3>.ReadOnly posi = state.Posi;
			using (NativeList<int> values = new NativeList<int>(posi.Length, Allocator.TempJob))
			{
				UtilityJobs.GenerateAscSeqListJob generateAscSeqListJob = default(UtilityJobs.GenerateAscSeqListJob);
				generateAscSeqListJob.Values = values;
				generateAscSeqListJob.Start = 0;
				generateAscSeqListJob.Step = 1;
				posi = state.Posi;
				generateAscSeqListJob.Count = posi.Length;
				UtilityJobs.GenerateAscSeqListJob generateAscSeqListJob2 = generateAscSeqListJob;
				ref generateAscSeqListJob2.RunByRef<UtilityJobs.GenerateAscSeqListJob>();
				posi = state.Posi;
				using (NativeArray<global::WaterLevel.WaterInfo> infos = new NativeArray<global::WaterLevel.WaterInfo>(posi.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
				{
					posi = state.Posi;
					using (NativeArray<float> factors = new NativeArray<float>(posi.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory))
					{
						global::BasePlayer.GetWaterFactors(state.Players, state.Posi, state.Rots, values.AsReadOnly(), infos, factors);
						int num = 0;
						for (;;)
						{
							int num2 = num;
							posi = state.Posi;
							if (num2 >= posi.Length)
							{
								break;
							}
							if (global::BasePlayer.IsSwimming(factors[num]))
							{
								NativeArray<int>.ReadOnly entLookup = state.EntLookup;
								int index = entLookup[num];
								shouldParentEnt[index] = false;
							}
							num++;
						}
					}
				}
			}
		}
	}

	// Token: 0x06005882 RID: 22658 RVA: 0x001F4D78 File Offset: 0x001F2F78
	private unsafe static void RunCheckForObjUnderFeet(in global::TriggerParent.HasObjUnderFeetState.ReadOnly state, NativeArray<bool> shouldParentEnt)
	{
		using (TimeWarning.New("RunCheckForObjUnderFeet", 0))
		{
			NativeArray<RaycastCommand> commands = state.Commands;
			ref global::TriggerParent.TraceHits.Expand(commands.Length, NativeArrayOptions.UninitializedMemory, false, false);
			global::GamePhysics.TraceRealmRays(global::GamePhysics.Realm.Server, state.Commands, global::TriggerParent.TraceHits, false, state.IgnoreEnts);
			int num = 0;
			for (;;)
			{
				int num2 = num;
				commands = state.Commands;
				if (num2 >= commands.Length)
				{
					break;
				}
				RaycastHit raycastHit = global::TriggerParent.TraceHits[num];
				bool flag = false;
				if (raycastHit.colliderInstanceID != 0)
				{
					ReadOnlySpan<global::TriggerParent> all = global::TriggerParent.ActiveTriggers.All;
					NativeArray<int>.ReadOnly readOnly = state.TriggerLookup;
					global::TriggerParent triggerParent = *all[readOnly[num]];
					global::BaseEntity entity = triggerParent.Entity;
					global::BaseEntity baseEntity = raycastHit.collider.ToBaseEntity(false);
					if (baseEntity == null || !baseEntity.HasEntityInParents(entity) || (triggerParent.associatedMountable && !baseEntity.HasEntityInParents(triggerParent.associatedMountable)))
					{
						flag = true;
					}
				}
				if (flag)
				{
					NativeArray<int>.ReadOnly readOnly = state.EntLookup;
					int index = readOnly[num];
					shouldParentEnt[index] = false;
				}
				num++;
			}
		}
	}

	// Token: 0x06005883 RID: 22659 RVA: 0x001F4EB8 File Offset: 0x001F30B8
	private unsafe static void RunClippingChecks(in global::TriggerParent.IsClippingState.ReadOnly state, ReadOnlySpan<global::BaseEntity> entities, NativeArray<bool> shouldParentEnt)
	{
		using (TimeWarning.New("RunCheckForObjUnderFeet", 0))
		{
			using (TimeWarning.New("Wait for overlaps", 0))
			{
				JobHandle obboverlapsHandle = state.OBBOverlapsHandle;
				obboverlapsHandle.Complete();
			}
			int num = 0;
			for (;;)
			{
				int num2 = num;
				NativeArray<OBB>.ReadOnly obbs = state.OBBs;
				if (num2 >= obbs.Length)
				{
					break;
				}
				NativeArray<int>.ReadOnly readOnly = state.EntLookup;
				int index = readOnly[num];
				if (shouldParentEnt[index])
				{
					ReadOnlySpan<global::TriggerParent> all = global::TriggerParent.ActiveTriggers.All;
					readOnly = state.TriggerLookup;
					global::TriggerParent triggerParent = *all[readOnly[num]];
					bool flag = triggerParent.associatedMountable != null;
					bool flag2 = false;
					int i = 0;
					while (i < 6)
					{
						ColliderHit colliderHit = global::TriggerParent.ClippingHits[num * 6 + i];
						if (colliderHit.instanceID != 0)
						{
							if (!flag)
							{
								goto IL_EB;
							}
							global::BaseEntity baseEntity = colliderHit.collider.ToBaseEntity(false);
							if (baseEntity && baseEntity.isServer && !(baseEntity.GetRootParentEntity() == triggerParent.associatedMountable))
							{
								goto IL_EB;
							}
							IL_EE:
							i++;
							continue;
							IL_EB:
							flag2 = true;
							goto IL_EE;
						}
						break;
					}
					if (flag2 && triggerParent.doExpensivePlayerClippingChecks)
					{
						global::BasePlayer basePlayer = entities[index]->ToPlayer();
						if (basePlayer != null)
						{
							Vector3 vector = basePlayer.TriggerPoint();
							float radius = global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin);
							Collider collider;
							if (global::AntiHack.TestNoClipping(basePlayer, vector, vector + Vector3.one * 0.0001f, radius, ConVar.AntiHack.noclip_backtracking, out collider, false, triggerParent.associatedMountable, false, false))
							{
								if (flag)
								{
									global::BaseEntity baseEntity2 = collider.ToBaseEntity(false);
									if (baseEntity2 && global::GamePhysics.CompareEntity(baseEntity2.GetRootParentEntity(), triggerParent.associatedMountable))
									{
										flag2 = false;
									}
								}
							}
							else
							{
								flag2 = false;
							}
						}
					}
					if (flag2)
					{
						shouldParentEnt[index] = false;
					}
				}
				num++;
			}
		}
	}

	// Token: 0x06005884 RID: 22660 RVA: 0x001F50D0 File Offset: 0x001F32D0
	private unsafe static void CommitShouldParentResults(ReadOnlySpan<global::BaseEntity> entities, NativeArray<int>.ReadOnly triggerLookup, NativeArray<bool>.ReadOnly shouldParentEnt)
	{
		using (TimeWarning.New("CommitShouldParentResults", 0))
		{
			for (int i = 0; i < entities.Length; i++)
			{
				global::BaseEntity ent = *entities[i];
				global::TriggerParent triggerParent = *global::TriggerParent.ActiveTriggers.All[triggerLookup[i]];
				if (shouldParentEnt[i])
				{
					triggerParent.Parent(ent);
				}
				else
				{
					triggerParent.Unparent(ent);
				}
			}
		}
	}

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x06005885 RID: 22661 RVA: 0x001F5158 File Offset: 0x001F3358
	protected global::BaseEntity Entity
	{
		get
		{
			if (this.cachedEntity.IsRealNull())
			{
				this.cachedEntity = base.gameObject.ToBaseEntity(false);
				if (this.cachedEntity.IsUnityNull<global::BaseEntity>())
				{
					this.cachedEntity = null;
				}
			}
			else if (this.cachedEntity != null && this.cachedEntity.IsDestroyed)
			{
				return null;
			}
			return this.cachedEntity;
		}
	}

	// Token: 0x06005886 RID: 22662 RVA: 0x001F51C0 File Offset: 0x001F33C0
	private void OnTransformParentChanged()
	{
		this.cachedEntity = null;
	}

	// Token: 0x06005887 RID: 22663 RVA: 0x001F51CC File Offset: 0x001F33CC
	protected override void Awake()
	{
		base.Awake();
		Collider component = base.GetComponent<Collider>();
		this.triggerHeight = component.bounds.size.y;
	}

	// Token: 0x06005888 RID: 22664 RVA: 0x001F5200 File Offset: 0x001F3400
	public override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06005889 RID: 22665 RVA: 0x001F5244 File Offset: 0x001F3444
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		global::NPCPlayer npcplayer = ent as global::NPCPlayer;
		if (npcplayer != null)
		{
			if (!this.ParentNPCPlayers)
			{
				return;
			}
			if (!this.CanParentNPC(npcplayer))
			{
				return;
			}
		}
		if (this.ShouldParent(ent, false))
		{
			this.Parent(ent);
		}
		base.OnEntityEnter(ent);
		if (this.entityContents != null && this.entityContents.Count == 1)
		{
			this.AddToActiveTriggers();
		}
	}

	// Token: 0x0600588A RID: 22666 RVA: 0x001F52A4 File Offset: 0x001F34A4
	public override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (this.entityContents == null || this.entityContents.Count == 0)
		{
			this.RemoveFromActiveTriggers();
		}
		global::BasePlayer basePlayer = ent.ToPlayer();
		if (this.parentSleepers && basePlayer != null && basePlayer.IsSleeping())
		{
			return;
		}
		this.Unparent(ent);
	}

	// Token: 0x0600588B RID: 22667 RVA: 0x001F52FC File Offset: 0x001F34FC
	internal override void OnEmpty()
	{
		base.OnEmpty();
		this.RemoveFromActiveTriggers();
	}

	// Token: 0x0600588C RID: 22668 RVA: 0x001F530C File Offset: 0x001F350C
	internal virtual bool CanParentNPC(global::NPCPlayer npcPly)
	{
		return this.SkipNPCChecks || !(npcPly is global::NPCShopKeeper);
	}

	// Token: 0x0600588D RID: 22669 RVA: 0x001F5324 File Offset: 0x001F3524
	public virtual bool ShouldParent(global::BaseEntity ent, bool bypassOtherTriggerCheck = false)
	{
		if (!ent.canTriggerParent)
		{
			return false;
		}
		if (!bypassOtherTriggerCheck && !this.overrideOtherTriggers)
		{
			global::BaseEntity parentEntity = ent.GetParentEntity();
			if (parentEntity.IsValid() && parentEntity != this.Entity)
			{
				return false;
			}
		}
		global::TriggerParentExclusion triggerParentExclusion = ent.FindTrigger<global::TriggerParentExclusion>();
		if (triggerParentExclusion != null)
		{
			if (triggerParentExclusion.IgnoreIfOnLadder)
			{
				global::BasePlayer basePlayer = ent as global::BasePlayer;
				if (basePlayer != null && basePlayer.OnLadder())
				{
					goto IL_63;
				}
			}
			return false;
		}
		IL_63:
		if (this.doClippingCheck && !(ent is global::BaseCorpse) && this.IsClipping(ent))
		{
			return false;
		}
		if (this.checkForObjUnderFeet && this.HasObjUnderFeet(ent))
		{
			return false;
		}
		global::BasePlayer basePlayer2 = ent.ToPlayer();
		if (basePlayer2 != null)
		{
			if (!this.parentSwimmers && basePlayer2.IsSwimming())
			{
				return false;
			}
			if (!this.parentMountedPlayers && basePlayer2.isMounted)
			{
				return false;
			}
			if (!this.parentSleepers && basePlayer2.IsSleeping())
			{
				return false;
			}
			if (basePlayer2.isMounted && this.associatedMountable != null && !this.IsParentedToUs(basePlayer2) && !this.associatedMountable.HasValidDismountPosition(basePlayer2))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600588E RID: 22670 RVA: 0x001F5438 File Offset: 0x001F3638
	public void ForceParentEarly(global::BaseEntity ent)
	{
		this.OnEntityEnter(ent);
		base.Invoke(new Action(this.CheckAllParenting), 0.1f);
	}

	// Token: 0x0600588F RID: 22671 RVA: 0x001F5458 File Offset: 0x001F3658
	private void CheckAllParenting()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		if (this.contents != null)
		{
			foreach (GameObject gameObject in this.contents)
			{
				if (!(gameObject == null))
				{
					global::BaseEntity baseEntity = gameObject.ToBaseEntity(false);
					if (baseEntity != null && !list.Contains(baseEntity))
					{
						list.Add(baseEntity);
					}
				}
			}
		}
		List<global::BaseEntity> list2 = Facepunch.Pool.Get<List<global::BaseEntity>>();
		if (this.entityContents != null)
		{
			foreach (global::BaseEntity item in this.entityContents)
			{
				if (!list.Contains(item))
				{
					list2.Add(item);
				}
			}
		}
		foreach (global::BaseEntity ent in list2)
		{
			this.OnEntityLeave(ent);
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list2);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06005890 RID: 22672 RVA: 0x001F558C File Offset: 0x001F378C
	protected void Parent(global::BaseEntity ent)
	{
		global::BaseEntity entity = this.Entity;
		if (ent.GetParentEntity() == entity)
		{
			return;
		}
		if (entity.GetParentEntity() == ent)
		{
			return;
		}
		ent.SetParent(this.Entity, true, true);
	}

	// Token: 0x06005891 RID: 22673 RVA: 0x001F55CC File Offset: 0x001F37CC
	protected void Unparent(global::BaseEntity ent)
	{
		if (!ent)
		{
			return;
		}
		if (ent.GetParentEntity() != this.Entity)
		{
			return;
		}
		if (ent.IsValid() && !ent.IsDestroyed)
		{
			global::TriggerParent triggerParent = ent.FindSuitableParent();
			if (triggerParent != null && triggerParent.Entity.IsValid())
			{
				triggerParent.Parent(ent);
				return;
			}
		}
		ent.SetParent(null, true, true);
		global::BasePlayer basePlayer = ent.ToPlayer();
		if (basePlayer != null)
		{
			basePlayer.unparentTime = UnityEngine.Time.time;
			basePlayer.PauseFlyHackDetection(5f);
			basePlayer.PauseSpeedHackDetection(5f);
			basePlayer.PauseTickDistanceDetection(5f);
			Collider collider;
			if (global::AntiHack.TestNoClipping(basePlayer, basePlayer.transform.position, basePlayer.transform.position, global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin), ConVar.AntiHack.noclip_backtracking, out collider, true, null, false, false))
			{
				basePlayer.PauseVehicleNoClipDetection(5f);
			}
			if (this.associatedMountable != null && ((this.doClippingCheck && this.IsClipping(ent)) || basePlayer.IsSleeping()))
			{
				Vector3 vector;
				if (this.associatedMountable.GetDismountPosition(basePlayer, out vector, false))
				{
					basePlayer.MovePosition(vector, false);
					basePlayer.transform.rotation = Quaternion.identity;
					basePlayer.SendNetworkUpdateImmediate();
					basePlayer.ClientRPC(global::RpcTarget.Player("ForcePositionTo", basePlayer), vector);
					return;
				}
				this.killPlayerTemp = basePlayer;
				base.Invoke(new Action(this.KillPlayerDelayed), 0f);
			}
		}
	}

	// Token: 0x06005892 RID: 22674 RVA: 0x001F573C File Offset: 0x001F393C
	private bool IsParentedToUs(global::BaseEntity ent)
	{
		global::BaseEntity entity = this.Entity;
		return ent.GetParentEntity() == entity;
	}

	// Token: 0x06005893 RID: 22675 RVA: 0x001F575C File Offset: 0x001F395C
	private void KillPlayerDelayed()
	{
		if (this.killPlayerTemp.IsValid() && !this.killPlayerTemp.IsDead())
		{
			this.killPlayerTemp.Hurt(1000f, Rust.DamageType.Suicide, this.killPlayerTemp, false);
		}
		this.killPlayerTemp = null;
	}

	// Token: 0x06005894 RID: 22676 RVA: 0x001F5798 File Offset: 0x001F3998
	private void OnTick()
	{
		if (this.entityContents == null)
		{
			return;
		}
		if (!this.Entity.IsValid())
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (baseEntity.IsValid() && !baseEntity.IsDestroyed)
			{
				if (this.ShouldParent(baseEntity, false))
				{
					this.Parent(baseEntity);
				}
				else
				{
					this.Unparent(baseEntity);
				}
			}
		}
	}

	// Token: 0x06005895 RID: 22677 RVA: 0x001F5828 File Offset: 0x001F3A28
	protected virtual bool IsClipping(global::BaseEntity ent)
	{
		bool flag = this.associatedMountable != null;
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(ent.WorldSpaceBounds(), list, 1218511105, QueryTriggerInteraction.Ignore);
		bool flag2 = false;
		foreach (Collider collider in list)
		{
			if (flag)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!baseEntity || !baseEntity.isServer || baseEntity.GetRootParentEntity() == this.associatedMountable)
				{
					continue;
				}
			}
			flag2 = true;
			break;
		}
		global::BasePlayer basePlayer;
		if (!this.doExpensivePlayerClippingChecks || !flag2 || !((basePlayer = ent.ToPlayer()) != null))
		{
			Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
			return flag2;
		}
		Vector3 vector = basePlayer.TriggerPoint();
		Collider collider2;
		if (global::AntiHack.TestNoClipping(basePlayer, vector, vector + Vector3.one * 0.0001f, global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin), ConVar.AntiHack.noclip_backtracking, out collider2, false, this.associatedMountable, false, false))
		{
			if (flag)
			{
				global::BaseEntity baseEntity2 = collider2.ToBaseEntity(false);
				if (baseEntity2 && global::GamePhysics.CompareEntity(baseEntity2.GetRootParentEntity(), this.associatedMountable))
				{
					Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
					return false;
				}
			}
			Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
			return true;
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return false;
	}

	// Token: 0x06005896 RID: 22678 RVA: 0x001F5980 File Offset: 0x001F3B80
	private bool HasObjUnderFeet(global::BaseEntity ent)
	{
		Vector3 origin = ent.PivotPoint() + ent.transform.up * 0.1f;
		float maxDistance = this.triggerHeight + 0.1f;
		Ray ray = new Ray(origin, -base.transform.up);
		RaycastHit raycastHit;
		if (global::GamePhysics.TraceRealm(global::GamePhysics.Realm.Server, ray, 0f, out raycastHit, maxDistance, 1503731969, QueryTriggerInteraction.Ignore, ent) && raycastHit.collider != null)
		{
			global::BaseEntity entity = this.Entity;
			global::BaseEntity baseEntity = raycastHit.collider.ToBaseEntity(false);
			if (baseEntity == null || !baseEntity.HasEntityInParents(entity) || (this.associatedMountable && !baseEntity.HasEntityInParents(this.associatedMountable)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400462C RID: 17964
	private static int _TickMode = 1;

	// Token: 0x0400462D RID: 17965
	[ServerVar(Help = "Can we use cached state from ticks when UsePlayerUpdateJobs == 2")]
	public static bool UsePlayerV2Shortcuts = true;

	// Token: 0x0400462E RID: 17966
	[ServerVar(Help = "Allow triggers to sleep if both they and their contents are stationary (TickMode 1 only)")]
	public static bool AllowTriggerSleeping = true;

	// Token: 0x0400462F RID: 17967
	private const int InitialCapacity = 64;

	// Token: 0x04004630 RID: 17968
	private static StableObjectCache<global::TriggerParent> ActiveTriggers = new StableObjectCache<global::TriggerParent>(64);

	// Token: 0x04004631 RID: 17969
	private static NativeArray<Vector3> LastTriggerLocalPos;

	// Token: 0x04004632 RID: 17970
	private static NativeList<RaycastCommand> TraceCommands;

	// Token: 0x04004633 RID: 17971
	private static NativeArray<RaycastHit> TraceHits;

	// Token: 0x04004634 RID: 17972
	private static NativeList<OBB> ClippingOBBs;

	// Token: 0x04004635 RID: 17973
	private static NativeList<int> ClippingOBBLayerMasks;

	// Token: 0x04004636 RID: 17974
	private static NativeArray<ColliderHit> ClippingHits;

	// Token: 0x04004638 RID: 17976
	[Header("General")]
	[SerializeField]
	[Tooltip("Deparent if the parented entity clips into an obstacle")]
	protected bool doClippingCheck;

	// Token: 0x04004639 RID: 17977
	[Tooltip("If deparenting via clipping, this will be used (if assigned) to also move the entity to a valid dismount position")]
	public global::BaseMountable associatedMountable;

	// Token: 0x0400463A RID: 17978
	[Tooltip("Needed if the player might dismount inside the trigger and the trigger might be moving. Being mounting inside the trigger lets them dismount in local trigger-space, which means client and server will sync up.Otherwise the client/server delay can have them dismounting into invalid space.")]
	public bool parentMountedPlayers;

	// Token: 0x0400463B RID: 17979
	[Tooltip("Sleepers don't have all the checks (e.g. clipping) that awake players get. If that might be a problem,sleeper parenting can be disabled. You'll need an associatedMountable though so that the sleeper can be dismounted.")]
	public bool parentSleepers = true;

	// Token: 0x0400463C RID: 17980
	[Tooltip("This was added to allow parenting in some cases with sinking tugboats, it's generally not needed")]
	public bool parentSwimmers;

	// Token: 0x0400463D RID: 17981
	[Header("NPC")]
	public bool ParentNPCPlayers;

	// Token: 0x0400463E RID: 17982
	[Tooltip("When parenting an NPC don't check if they are shop keepers or mission providers.")]
	public bool SkipNPCChecks;

	// Token: 0x0400463F RID: 17983
	[Tooltip("If the player is already parented to something else, they'll switch over to another parent only if this is true")]
	[Header("Other")]
	public bool overrideOtherTriggers;

	// Token: 0x04004640 RID: 17984
	[Tooltip("Requires associatedMountable to be set. Prevents players entering the trigger if there's something between their feet and the bottom of the parent trigger")]
	public bool checkForObjUnderFeet;

	// Token: 0x04004641 RID: 17985
	[SerializeField]
	[Header("You probably don't need it")]
	private bool doExpensivePlayerClippingChecks;

	// Token: 0x04004642 RID: 17986
	[Tooltip("TickMode 1 only - Allow trigger to sleep if it hasn't moved on selected axis. Set to None if it should never ignore")]
	public global::BaseEntity.Axis TriggerMovementMask = global::BaseEntity.Axis.XYZ;

	// Token: 0x04004643 RID: 17987
	[Tooltip("TickMode 1 only - Allow to ignore entity that haven't moved on selected axis. Set to None if it should never ignore")]
	public global::BaseEntity.Axis EntityMovementMask = global::BaseEntity.Axis.XYZ;

	// Token: 0x04004644 RID: 17988
	public const int CLIP_CHECK_MASK = 1218511105;

	// Token: 0x04004645 RID: 17989
	protected float triggerHeight;

	// Token: 0x04004646 RID: 17990
	private global::BaseEntity cachedEntity;

	// Token: 0x04004647 RID: 17991
	private global::BasePlayer killPlayerTemp;

	// Token: 0x02000B87 RID: 2951
	private struct AreSwimmingState : IDisposable
	{
		// Token: 0x06005899 RID: 22681 RVA: 0x001F5A8C File Offset: 0x001F3C8C
		public AreSwimmingState(int playerCount)
		{
			this.EntLookup = new NativeList<int>(playerCount, Allocator.Temp);
			this.Players = Facepunch.Pool.Get<BufferList<global::BasePlayer>>();
			if (this.Players.Capacity < playerCount)
			{
				this.Players.Resize(playerCount);
			}
			this.Posi = new NativeList<Vector3>(playerCount, Allocator.TempJob);
			this.Rots = new NativeList<Quaternion>(playerCount, Allocator.TempJob);
		}

		// Token: 0x0600589A RID: 22682 RVA: 0x001F5AF4 File Offset: 0x001F3CF4
		public global::TriggerParent.AreSwimmingState.ReadOnly AsReadOnly()
		{
			return new global::TriggerParent.AreSwimmingState.ReadOnly
			{
				EntLookup = this.EntLookup.AsReadOnly(),
				Players = this.Players.Buffer,
				Posi = this.Posi.AsReadOnly(),
				Rots = this.Rots.AsReadOnly()
			};
		}

		// Token: 0x0600589B RID: 22683 RVA: 0x001F5B54 File Offset: 0x001F3D54
		public void Dispose()
		{
			this.Rots.Dispose();
			this.Posi.Dispose();
			Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref this.Players);
			this.EntLookup.Dispose();
		}

		// Token: 0x04004648 RID: 17992
		public NativeList<int> EntLookup;

		// Token: 0x04004649 RID: 17993
		public BufferList<global::BasePlayer> Players;

		// Token: 0x0400464A RID: 17994
		public NativeList<Vector3> Posi;

		// Token: 0x0400464B RID: 17995
		public NativeList<Quaternion> Rots;

		// Token: 0x02000B88 RID: 2952
		public ref struct ReadOnly
		{
			// Token: 0x0400464C RID: 17996
			public NativeArray<int>.ReadOnly EntLookup;

			// Token: 0x0400464D RID: 17997
			public global::BasePlayer[] Players;

			// Token: 0x0400464E RID: 17998
			public NativeArray<Vector3>.ReadOnly Posi;

			// Token: 0x0400464F RID: 17999
			public NativeArray<Quaternion>.ReadOnly Rots;
		}
	}

	// Token: 0x02000B89 RID: 2953
	private struct HasObjUnderFeetState : IDisposable
	{
		// Token: 0x0600589C RID: 22684 RVA: 0x001F5B84 File Offset: 0x001F3D84
		public HasObjUnderFeetState(int overlapCount, NativeList<RaycastCommand> commands)
		{
			this.TriggerLookup = new NativeList<int>(overlapCount, Allocator.Temp);
			this.EntLookup = new NativeList<int>(overlapCount, Allocator.Temp);
			this.Commands = commands;
			this.IgnoreEnts = Facepunch.Pool.Get<BufferList<global::BaseEntity>>();
			if (this.IgnoreEnts.Capacity < overlapCount)
			{
				this.IgnoreEnts.Resize(overlapCount);
			}
		}

		// Token: 0x0600589D RID: 22685 RVA: 0x001F5BE4 File Offset: 0x001F3DE4
		public global::TriggerParent.HasObjUnderFeetState.ReadOnly AsReadOnly()
		{
			return new global::TriggerParent.HasObjUnderFeetState.ReadOnly
			{
				TriggerLookup = this.TriggerLookup.AsReadOnly(),
				EntLookup = this.EntLookup.AsReadOnly(),
				Commands = this.Commands.AsArray(),
				IgnoreEnts = this.IgnoreEnts.ContentReadOnlySpan()
			};
		}

		// Token: 0x0600589E RID: 22686 RVA: 0x001F5C44 File Offset: 0x001F3E44
		public void Dispose()
		{
			this.TriggerLookup.Dispose();
			this.EntLookup.Dispose();
			Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref this.IgnoreEnts);
		}

		// Token: 0x04004650 RID: 18000
		public NativeList<int> TriggerLookup;

		// Token: 0x04004651 RID: 18001
		public NativeList<int> EntLookup;

		// Token: 0x04004652 RID: 18002
		public NativeList<RaycastCommand> Commands;

		// Token: 0x04004653 RID: 18003
		public BufferList<global::BaseEntity> IgnoreEnts;

		// Token: 0x02000B8A RID: 2954
		public ref struct ReadOnly
		{
			// Token: 0x04004654 RID: 18004
			public NativeArray<int>.ReadOnly TriggerLookup;

			// Token: 0x04004655 RID: 18005
			public NativeArray<int>.ReadOnly EntLookup;

			// Token: 0x04004656 RID: 18006
			public NativeArray<RaycastCommand> Commands;

			// Token: 0x04004657 RID: 18007
			public ReadOnlySpan<global::BaseEntity> IgnoreEnts;
		}
	}

	// Token: 0x02000B8B RID: 2955
	private struct IsClippingState : IDisposable
	{
		// Token: 0x0600589F RID: 22687 RVA: 0x001F5C68 File Offset: 0x001F3E68
		public IsClippingState(int overlapCount, NativeList<OBB> obbs, NativeList<int> obbLayerMasks)
		{
			this.TriggerLookup = new NativeList<int>(overlapCount, Allocator.Temp);
			this.EntLookup = new NativeList<int>(overlapCount, Allocator.Temp);
			this.OBBs = obbs;
			this.OBBLayerMasks = obbLayerMasks;
			this.OBBOverlapsHandle = default(JobHandle);
		}

		// Token: 0x060058A0 RID: 22688 RVA: 0x001F5CA8 File Offset: 0x001F3EA8
		public global::TriggerParent.IsClippingState.ReadOnly AsReadOnly()
		{
			return new global::TriggerParent.IsClippingState.ReadOnly
			{
				TriggerLookup = this.TriggerLookup.AsReadOnly(),
				EntLookup = this.EntLookup.AsReadOnly(),
				OBBs = this.OBBs.AsReadOnly(),
				OBBLayerMasks = this.OBBLayerMasks.AsReadOnly(),
				OBBOverlapsHandle = this.OBBOverlapsHandle
			};
		}

		// Token: 0x060058A1 RID: 22689 RVA: 0x001F5D14 File Offset: 0x001F3F14
		public void Dispose()
		{
			this.TriggerLookup.Dispose();
			this.EntLookup.Dispose();
		}

		// Token: 0x04004658 RID: 18008
		public const int MaxOverlaps = 6;

		// Token: 0x04004659 RID: 18009
		public NativeList<int> TriggerLookup;

		// Token: 0x0400465A RID: 18010
		public NativeList<int> EntLookup;

		// Token: 0x0400465B RID: 18011
		public NativeList<OBB> OBBs;

		// Token: 0x0400465C RID: 18012
		public NativeList<int> OBBLayerMasks;

		// Token: 0x0400465D RID: 18013
		public JobHandle OBBOverlapsHandle;

		// Token: 0x02000B8C RID: 2956
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		public ref struct ReadOnly
		{
			// Token: 0x0400465E RID: 18014
			public NativeArray<int>.ReadOnly TriggerLookup;

			// Token: 0x0400465F RID: 18015
			public NativeArray<int>.ReadOnly EntLookup;

			// Token: 0x04004660 RID: 18016
			public NativeArray<OBB>.ReadOnly OBBs;

			// Token: 0x04004661 RID: 18017
			public NativeArray<int>.ReadOnly OBBLayerMasks;

			// Token: 0x04004662 RID: 18018
			public JobHandle OBBOverlapsHandle;
		}
	}
}
