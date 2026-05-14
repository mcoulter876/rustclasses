using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;
using UtilityJobs;
using WaterLevelJobs;

// Token: 0x02000955 RID: 2389
public class Buoyancy : global::ListComponent<global::Buoyancy>, IServerComponent, IPrefabPreProcess
{
	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x06004E63 RID: 20067 RVA: 0x001C65C8 File Offset: 0x001C47C8
	// (set) Token: 0x06004E64 RID: 20068 RVA: 0x001C65D0 File Offset: 0x001C47D0
	public float timeOutOfWater { get; private set; }

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x06004E65 RID: 20069 RVA: 0x001C65DC File Offset: 0x001C47DC
	public bool InWater
	{
		get
		{
			return this.submergedFraction > this.requiredSubmergedFraction;
		}
	}

	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x06004E66 RID: 20070 RVA: 0x001C65EC File Offset: 0x001C47EC
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E67 RID: 20071 RVA: 0x001C65F0 File Offset: 0x001C47F0
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (UnityEngine.Application.isPlaying && !serverside)
		{
			return;
		}
		this.SavePointData(false);
	}

	// Token: 0x06004E68 RID: 20072 RVA: 0x001C6608 File Offset: 0x001C4808
	public void SavePointData(bool forced)
	{
		if (this.points == null || this.points.Length == 0)
		{
			Rigidbody rigidbody = base.GetComponent<Rigidbody>();
			if (rigidbody == null)
			{
				rigidbody = base.gameObject.AddComponent<Rigidbody>();
			}
			global::BuoyancyPoint buoyancyPoint = new GameObject("BuoyancyPoint")
			{
				transform = 
				{
					parent = rigidbody.gameObject.transform,
					localPosition = rigidbody.centerOfMass
				}
			}.AddComponent<global::BuoyancyPoint>();
			buoyancyPoint.buoyancyForce = rigidbody.mass * -UnityEngine.Physics.gravity.y;
			buoyancyPoint.buoyancyForce *= 1.32f;
			buoyancyPoint.size = 0.2f;
			this.points = new global::BuoyancyPoint[1];
			this.points[0] = buoyancyPoint;
		}
		if (this.pointData == null || this.pointData.Length != this.points.Length || forced)
		{
			this.pointData = new global::Buoyancy.BuoyancyPointData[this.points.Length];
			for (int i = 0; i < this.points.Length; i++)
			{
				Transform transform = this.points[i].transform;
				this.pointData[i].localPosition = transform.localPosition;
				this.pointData[i].rootToPoint = base.transform.InverseTransformPoint(transform.position);
			}
		}
	}

	// Token: 0x06004E69 RID: 20073 RVA: 0x001C6758 File Offset: 0x001C4958
	public void SetBuoyancyPointLocations(List<Vector3> locations)
	{
		if (this.points == null || this.points.Length != locations.Count)
		{
			Debug.LogWarning("Trying to SetBuoyancyPointLocations with mismatching array lengths");
			return;
		}
		int num = 0;
		global::BuoyancyPoint[] array = this.points;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.position = locations[num];
			num++;
		}
	}

	// Token: 0x06004E6A RID: 20074 RVA: 0x001C67B8 File Offset: 0x001C49B8
	public static string DefaultWaterImpact()
	{
		return "assets/bundled/prefabs/fx/impacts/physics/water-enter-exit.prefab";
	}

	// Token: 0x06004E6B RID: 20075 RVA: 0x001C67C0 File Offset: 0x001C49C0
	private void Awake()
	{
		this.forVehicle = (this.forEntity as global::BaseVehicle);
		base.InvokeRandomized(new Action(this.CheckSleepState), 0.5f, 5f, 1f);
	}

	// Token: 0x06004E6C RID: 20076 RVA: 0x001C67F4 File Offset: 0x001C49F4
	public void Sleep()
	{
		if ((this.forEntity == null || !this.forEntity.BuoyancySleep(this.InWater)) && this.rigidBody != null)
		{
			this.rigidBody.Sleep();
		}
		base.enabled = false;
	}

	// Token: 0x06004E6D RID: 20077 RVA: 0x001C6844 File Offset: 0x001C4A44
	private static void ClearArrays()
	{
		global::Buoyancy.allPositions2D.MemClear<Vector2>();
		global::Buoyancy.allPositions3D.MemClear<Vector3>();
		global::Buoyancy.allUVPositions.MemClear<Vector2>();
		global::Buoyancy.pointShoreDistanceNativeArray.MemClear<float>();
		global::Buoyancy.pointTerrainHeightNativeArray.MemClear<float>();
		global::Buoyancy.pointWaterHeightNativeArray.MemClear<float>();
		global::Buoyancy.pointWaterInfoNativeArray.MemClear<global::WaterLevel.WaterInfo>();
		global::Buoyancy.radiiIgnores.MemClear<float>();
		global::Buoyancy.waterIgnoreResults.MemClear<bool>();
		global::Buoyancy.instanceDoDeepWaterChecksStateArray.MemClear<bool>();
		global::Buoyancy.instancePointCountNativeArray.MemClear<int>();
	}

	// Token: 0x06004E6E RID: 20078 RVA: 0x001C68C0 File Offset: 0x001C4AC0
	private static void EnsureNativeArrayLength(int maxPoints, int maxInstances)
	{
		if (maxPoints <= global::Buoyancy.allPositions2D.Length && maxInstances <= global::Buoyancy.instancePointCountNativeArray.Length)
		{
			return;
		}
		ref global::Buoyancy.allPositions2D.SafeDispose<Vector2>();
		ref global::Buoyancy.allPositions3D.SafeDispose<Vector3>();
		ref global::Buoyancy.allUVPositions.SafeDispose<Vector2>();
		ref global::Buoyancy.pointShoreDistanceNativeArray.SafeDispose<float>();
		ref global::Buoyancy.pointTerrainHeightNativeArray.SafeDispose<float>();
		ref global::Buoyancy.pointWaterHeightNativeArray.SafeDispose<float>();
		ref global::Buoyancy.pointWaterInfoNativeArray.SafeDispose<global::WaterLevel.WaterInfo>();
		ref global::Buoyancy.radiiIgnores.SafeDispose<float>();
		ref global::Buoyancy.waterIgnoreResults.SafeDispose<bool>();
		ref global::Buoyancy.instanceDoDeepWaterChecksStateArray.SafeDispose<bool>();
		ref global::Buoyancy.instancePointCountNativeArray.SafeDispose<int>();
		global::Buoyancy.allPositions2D = new NativeArray<Vector2>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.allPositions3D = new NativeArray<Vector3>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.allUVPositions = new NativeArray<Vector2>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.pointWaterHeightNativeArray = new NativeArray<float>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.pointShoreDistanceNativeArray = new NativeArray<float>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.pointTerrainHeightNativeArray = new NativeArray<float>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.pointWaterHeightNativeArray = new NativeArray<float>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.pointWaterInfoNativeArray = new NativeArray<global::WaterLevel.WaterInfo>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.radiiIgnores = new NativeArray<float>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.waterIgnoreResults = new NativeArray<bool>(maxPoints, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.instanceDoDeepWaterChecksStateArray = new NativeArray<bool>(maxInstances, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		global::Buoyancy.instancePointCountNativeArray = new NativeArray<int>(maxInstances, Allocator.Persistent, NativeArrayOptions.ClearMemory);
	}

	// Token: 0x06004E6F RID: 20079 RVA: 0x001C69F4 File Offset: 0x001C4BF4
	public void Wake()
	{
		if ((this.forEntity == null || !this.forEntity.BuoyancyWake()) && this.rigidBody != null)
		{
			this.rigidBody.WakeUp();
		}
		base.enabled = true;
	}

	// Token: 0x06004E70 RID: 20080 RVA: 0x001C6A34 File Offset: 0x001C4C34
	public void CheckSleepState()
	{
		if (base.transform == null)
		{
			return;
		}
		if (this.rigidBody == null)
		{
			return;
		}
		this.hasLocalPlayers = this.HasLocalPlayers();
		bool flag = this.rigidBody.IsSleeping() || this.rigidBody.isKinematic;
		bool flag2 = flag || (!this.hasLocalPlayers && this.timeInWater > 6f);
		if (this.forVehicle != null && this.forVehicle.IsOn())
		{
			flag2 = false;
		}
		if (base.enabled && flag2)
		{
			base.Invoke(new Action(this.Sleep), 0f);
			return;
		}
		if (!base.enabled && this.hasLocalPlayers && !this.hadLocalPlayers)
		{
			this.DoCycle(true);
		}
		bool flag3 = !flag || this.ShouldWake(this.hasLocalPlayers);
		if (!base.enabled && flag3)
		{
			base.Invoke(new Action(this.Wake), 0f);
		}
		this.hadLocalPlayers = this.hasLocalPlayers;
	}

	// Token: 0x06004E71 RID: 20081 RVA: 0x001C6B48 File Offset: 0x001C4D48
	public void LowPriorityCheck(bool forceHighPriority)
	{
		global::Buoyancy.Priority buoyancyPriority = this.BuoyancyPriority;
		global::Buoyancy.Priority priority;
		if (forceHighPriority)
		{
			priority = global::Buoyancy.Priority.High;
		}
		else
		{
			Vector3 position = base.transform.position;
			priority = (global::BaseNetworkable.HasCloseConnections(position, ConVar.Server.lowPriorityBuoyancyRange) ? global::Buoyancy.Priority.High : global::Buoyancy.Priority.Low);
			if (priority == global::Buoyancy.Priority.Low && priority != buoyancyPriority)
			{
				Vector3 a = base.transform.TransformPoint(Vector3.forward * 2f).WithY(position.y);
				this.rigidBody.rotation = Quaternion.LookRotation((a - this.rigidBody.position).normalized, Vector3.up);
			}
		}
		if (priority != buoyancyPriority)
		{
			this.rigidBody.velocity = Vector3.zero;
			this.rigidBody.angularVelocity = Vector3.zero;
			this.BuoyancyPriority = priority;
		}
	}

	// Token: 0x06004E72 RID: 20082 RVA: 0x001C6C0C File Offset: 0x001C4E0C
	public bool ShouldWake()
	{
		return this.ShouldWake(this.HasLocalPlayers());
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x001C6C1C File Offset: 0x001C4E1C
	public bool ShouldWake(bool hasLocalPlayers)
	{
		return hasLocalPlayers && this.submergedFraction > 0f;
	}

	// Token: 0x06004E74 RID: 20084 RVA: 0x001C6C30 File Offset: 0x001C4E30
	private bool HasLocalPlayers()
	{
		return global::BaseNetworkable.HasCloseConnections(base.transform.position, 100f);
	}

	// Token: 0x06004E75 RID: 20085 RVA: 0x001C6C48 File Offset: 0x001C4E48
	private unsafe static void DoCycleBatched(ReadOnlySpan<global::Buoyancy> buoyancies, bool forced)
	{
		if (buoyancies.Length == 0)
		{
			return;
		}
		using (PooledArray<bool> wasSubmergedStates = new PooledArray<bool>(buoyancies.Length))
		{
			using (PooledList<global::Buoyancy> pooledList = Facepunch.Pool.Get<PooledList<global::Buoyancy>>())
			{
				using (PooledList<global::Buoyancy> pooledList2 = Facepunch.Pool.Get<PooledList<global::Buoyancy>>())
				{
					int num = 0;
					int num2 = 0;
					for (int i = 0; i < buoyancies.Length; i++)
					{
						global::Buoyancy buoyancy = *buoyancies[i];
						if (!(buoyancy == null) && !(buoyancy.rigidBody == null))
						{
							if (buoyancy.buoyancyScale == 0f)
							{
								buoyancy.Sleep();
							}
							else
							{
								wasSubmergedStates[i] = (buoyancy.submergedFraction > 0f);
								if (global::DeepSeaManager.IsInsideDeepSea(buoyancy.transform.position))
								{
									pooledList2.Add(buoyancy);
									num2 += buoyancy.GetPointDataCount();
								}
								else
								{
									num += buoyancy.GetPointDataCount();
									pooledList.Add(buoyancy);
								}
							}
						}
					}
					int count = pooledList.Count;
					int count2 = pooledList2.Count;
					int maxPoints = math.max(num, num2);
					int maxInstances = math.max(count, count2);
					global::Buoyancy.EnsureNativeArrayLength(maxPoints, maxInstances);
					if (count > 0)
					{
						global::Buoyancy.ClearArrays();
						global::Buoyancy.BuoyancyFixedUpdateBatched(pooledList.ListAsReadOnlySpan<global::Buoyancy>(), false);
					}
					if (count2 > 0)
					{
						global::Buoyancy.ClearArrays();
						global::Buoyancy.BuoyancyFixedUpdateBatched(pooledList2.ListAsReadOnlySpan<global::Buoyancy>(), true);
					}
					global::Buoyancy.UpdateSubmergedState(pooledList.ListAsReadOnlySpan<global::Buoyancy>(), wasSubmergedStates);
					global::Buoyancy.UpdateSubmergedState(pooledList2.ListAsReadOnlySpan<global::Buoyancy>(), wasSubmergedStates);
				}
			}
		}
	}

	// Token: 0x06004E76 RID: 20086 RVA: 0x001C6E08 File Offset: 0x001C5008
	private unsafe static void UpdateSubmergedState(ReadOnlySpan<global::Buoyancy> buoyancies, PooledArray<bool> wasSubmergedStates)
	{
		for (int i = 0; i < buoyancies.Length; i++)
		{
			global::Buoyancy buoyancy = *buoyancies[i];
			Rigidbody rigidbody = buoyancy.rigidBody;
			bool flag = buoyancy.submergedFraction > 0f;
			if (wasSubmergedStates[i] != flag)
			{
				if (buoyancy.useUnderwaterDrag && rigidbody != null)
				{
					if (flag)
					{
						buoyancy.defaultDrag = rigidbody.drag;
						buoyancy.defaultAngularDrag = rigidbody.angularDrag;
						rigidbody.drag = buoyancy.underwaterDrag;
						rigidbody.angularDrag = buoyancy.underwaterDrag;
					}
					else
					{
						rigidbody.drag = buoyancy.defaultDrag;
						rigidbody.angularDrag = buoyancy.defaultAngularDrag;
					}
				}
				Action<bool> submergedChanged = buoyancy.SubmergedChanged;
				if (submergedChanged != null)
				{
					submergedChanged(flag);
				}
			}
		}
	}

	// Token: 0x06004E77 RID: 20087 RVA: 0x001C6EC8 File Offset: 0x001C50C8
	protected void DoCycle(bool forced = false)
	{
		if (!base.enabled && !forced)
		{
			return;
		}
		bool flag = this.submergedFraction > 0f;
		this.BuoyancyFixedUpdate();
		bool flag2 = this.submergedFraction > 0f;
		if (flag != flag2)
		{
			if (this.useUnderwaterDrag && this.rigidBody != null)
			{
				if (flag2)
				{
					this.defaultDrag = this.rigidBody.drag;
					this.defaultAngularDrag = this.rigidBody.angularDrag;
					this.rigidBody.drag = this.underwaterDrag;
					this.rigidBody.angularDrag = this.underwaterDrag;
				}
				else
				{
					this.rigidBody.drag = this.defaultDrag;
					this.rigidBody.angularDrag = this.defaultAngularDrag;
				}
			}
			if (this.SubmergedChanged != null)
			{
				this.SubmergedChanged(flag2);
			}
		}
	}

	// Token: 0x06004E78 RID: 20088 RVA: 0x001C6FA0 File Offset: 0x001C51A0
	public static void Cycle()
	{
		bool autoSyncTransforms = UnityEngine.Physics.autoSyncTransforms;
		try
		{
			UnityEngine.Physics.autoSyncTransforms = false;
			global::Buoyancy[] buffer = global::ListComponent<global::Buoyancy>.InstanceList.Values.Buffer;
			int count = global::ListComponent<global::Buoyancy>.InstanceList.Count;
			if (global::Buoyancy.use_batching)
			{
				global::Buoyancy.DoCycleBatched(global::ListComponent<global::Buoyancy>.InstanceList.Values.ContentReadOnlySpan(), false);
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					buffer[i].DoCycle(false);
				}
			}
		}
		finally
		{
			if (autoSyncTransforms)
			{
				UnityEngine.Physics.SyncTransforms();
			}
			UnityEngine.Physics.autoSyncTransforms = autoSyncTransforms;
		}
	}

	// Token: 0x06004E79 RID: 20089 RVA: 0x001C7028 File Offset: 0x001C5228
	private static Vector3 GetFlowDirection(Vector3 worldPos)
	{
		return global::WaterLevel.GetWaterFlowDirection(worldPos);
	}

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x06004E7A RID: 20090 RVA: 0x001C7030 File Offset: 0x001C5230
	// (set) Token: 0x06004E7B RID: 20091 RVA: 0x001C7038 File Offset: 0x001C5238
	public global::Buoyancy.Priority BuoyancyPriority { get; set; }

	// Token: 0x06004E7C RID: 20092 RVA: 0x001C7044 File Offset: 0x001C5244
	private unsafe static void BuoyancyFixedUpdateBatched(ReadOnlySpan<global::Buoyancy> activeComponents, bool isDeepSea)
	{
		Bounds deepSeaBounds = global::DeepSeaManager.DeepSeaBounds;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 oneOverSize = global::TerrainMeta.OneOverSize;
		int num = 0;
		for (int i = 0; i < activeComponents.Length; i++)
		{
			global::Buoyancy buoyancy = *activeComponents[i];
			if (buoyancy.BuoyancyPriority == global::Buoyancy.Priority.High)
			{
				NativeArray<global::Buoyancy.BuoyancyPointData> nativeArray = buoyancy.pointData.CopyToNativeArray(Allocator.Temp);
				Matrix4x4 localToWorldMatrix = buoyancy.transform.localToWorldMatrix;
				int num2;
				global::BuoyancyBurstUtility.FillPointData(num, ref global::Buoyancy.allPositions2D, ref global::Buoyancy.allUVPositions, localToWorldMatrix, ref nativeArray, deepSeaBounds, position, oneOverSize, isDeepSea, ref global::Buoyancy.allPositions3D, out num2);
				num += num2;
				global::Buoyancy.instancePointCountNativeArray[i] = num2;
				nativeArray.Dispose();
			}
			else
			{
				global::Buoyancy.allPositions2D[num] = buoyancy.transform.position;
				global::Buoyancy.allPositions3D[num] = buoyancy.transform.position;
				num++;
				global::Buoyancy.instancePointCountNativeArray[i] = 1;
			}
			global::Buoyancy.instanceDoDeepWaterChecksStateArray[i] = (buoyancy.ArtificialHeight == null);
		}
		NativeArray<Vector2> subArray = global::Buoyancy.allPositions2D.GetSubArray(0, num);
		NativeArray<Vector3> subArray2 = global::Buoyancy.allPositions3D.GetSubArray(0, num);
		NativeArray<Vector2> subArray3 = global::Buoyancy.allUVPositions.GetSubArray(0, num);
		NativeArray<float> subArray4 = global::Buoyancy.pointShoreDistanceNativeArray.GetSubArray(0, num);
		NativeArray<float> subArray5 = global::Buoyancy.pointTerrainHeightNativeArray.GetSubArray(0, num);
		NativeArray<float> subArray6 = global::Buoyancy.pointWaterHeightNativeArray.GetSubArray(0, num);
		NativeArray<global::WaterLevel.WaterInfo> subArray7 = global::Buoyancy.pointWaterInfoNativeArray.GetSubArray(0, num);
		NativeArray<float> subArray8 = global::Buoyancy.radiiIgnores.GetSubArray(0, num);
		NativeArray<bool> subArray9 = global::Buoyancy.waterIgnoreResults.GetSubArray(0, num);
		global::WaterSystem.GetHeightArray(subArray, subArray3, ref subArray4, ref subArray5, ref subArray6, isDeepSea);
		global::TerrainTopologyMap.TopologyQueryStructure queryStructure = global::TerrainMeta.TopologyMap.GetQueryStructure();
		UtilityJobs.FillJob<float> fillJob = new UtilityJobs.FillJob<float>
		{
			Values = subArray8,
			Value = 0.01f
		};
		ref fillJob.RunByRef<UtilityJobs.FillJob<float>>();
		global::WaterSystem.Collision.GetIgnore(subArray2.AsReadOnly(), subArray8.AsReadOnly(), subArray9);
		NativeArray<bool> nativeArray2 = new NativeArray<bool>(subArray7.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);
		int length = activeComponents.Length;
		bool flag;
		WaterLevelJobs.WaterLevelBurst.GetBuoyancyWaterInfoBatched(subArray2, subArray3, subArray5, subArray6, global::Buoyancy.instanceDoDeepWaterChecksStateArray, ref subArray7, global::Buoyancy.instancePointCountNativeArray, length, queryStructure, subArray9, ref nativeArray2, isDeepSea, out flag);
		if (flag)
		{
			NativeList<RaycastCommand> nativeList;
			NativeList<int> nativeList2;
			WaterLevelJobs.WaterLevelBurst.ConstructDeepWaterCommands(subArray2, subArray7, nativeArray2, out nativeList, out nativeList2, Allocator.TempJob);
			if (nativeList.Length > 0)
			{
				NativeArray<RaycastHit> results = new NativeArray<RaycastHit>(nativeList.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				RaycastCommand.ScheduleBatch(nativeList, results, 1, default(JobHandle)).Complete();
				for (int j = 0; j < nativeList.Length; j++)
				{
					if (results[j].colliderInstanceID != 0)
					{
						int index = nativeList2[j];
						global::WaterLevel.WaterInfo waterInfo = subArray7[index];
						float num3 = Mathf.Min(waterInfo.surfaceLevel, results[j].collider.bounds.max.y);
						waterInfo.currentDepth = Mathf.Max(0f, num3 - subArray2[index].y);
						waterInfo.overallDepth = Mathf.Max(0f, num3 - subArray5[index]);
						waterInfo.surfaceLevel = num3;
					}
				}
				results.Dispose();
			}
			nativeList.Dispose();
		}
		float time = UnityEngine.Time.time;
		float fixedDeltaTime = UnityEngine.Time.fixedDeltaTime;
		NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput> nativeArray3 = new NativeArray<global::BuoyancyForceAccumulationBurst.InstanceInput>(activeComponents.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput> nativeArray4 = new NativeArray<global::BuoyancyForceAccumulationBurst.InstanceOutput>(activeComponents.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float> nativeArray5 = new NativeArray<float>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float> nativeArray6 = new NativeArray<float>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float> nativeArray7 = new NativeArray<float>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float> nativeArray8 = new NativeArray<float>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float> nativeArray9 = new NativeArray<float>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		int num4 = 0;
		for (int k = 0; k < activeComponents.Length; k++)
		{
			global::Buoyancy buoyancy2 = *activeComponents[k];
			int num5 = global::Buoyancy.instancePointCountNativeArray[k];
			Rigidbody rigidbody = buoyancy2.rigidBody;
			nativeArray3[k] = new global::BuoyancyForceAccumulationBurst.InstanceInput
			{
				pointStartIndex = num4,
				pointCount = num5,
				buoyancyScale = buoyancy2.buoyancyScale,
				rigidBodyMass = ((rigidbody != null) ? rigidbody.mass : 0f),
				wavesEffect = buoyancy2.wavesEffect,
				scaleForceWithMass = buoyancy2.scaleForceWithMass,
				flowForceDisabled = buoyancy2.FlowForceDisabled,
				flowMovementScale = buoyancy2.flowMovementScale,
				worldCom = ((rigidbody != null) ? rigidbody.worldCenterOfMass : float3.zero)
			};
			if (buoyancy2.BuoyancyPriority == global::Buoyancy.Priority.High)
			{
				for (int l = 0; l < buoyancy2.points.Length; l++)
				{
					global::BuoyancyPoint buoyancyPoint = buoyancy2.points[l];
					int index2 = num4 + l;
					nativeArray5[index2] = buoyancyPoint.size;
					nativeArray6[index2] = buoyancyPoint.buoyancyForce;
					nativeArray7[index2] = buoyancyPoint.randomOffset;
					nativeArray8[index2] = buoyancyPoint.waveFrequency;
					nativeArray9[index2] = buoyancyPoint.waveScale;
				}
			}
			else
			{
				int index3 = num4;
				if (buoyancy2.points != null && buoyancy2.points.Length != 0)
				{
					global::BuoyancyPoint buoyancyPoint2 = buoyancy2.points[0];
					nativeArray5[index3] = buoyancyPoint2.size;
					nativeArray6[index3] = buoyancyPoint2.buoyancyForce;
					nativeArray7[index3] = buoyancyPoint2.randomOffset;
					nativeArray8[index3] = buoyancyPoint2.waveFrequency;
					nativeArray9[index3] = buoyancyPoint2.waveScale;
				}
				else
				{
					nativeArray5[index3] = 0f;
					nativeArray6[index3] = 0f;
					nativeArray7[index3] = 0f;
					nativeArray8[index3] = 0f;
					nativeArray9[index3] = 0f;
				}
			}
			num4 += num5;
		}
		NativeArray<float3> nativeArray10 = (global::TerrainMeta.WaterFlowMap != null) ? global::TerrainMeta.WaterFlowMap.GetFlowDirections(subArray2, Allocator.Temp) : new NativeArray<float3>(num, Allocator.Temp, NativeArrayOptions.ClearMemory);
		NativeArray<float3> nativeArray11 = subArray2.Reinterpret<float3>();
		global::BuoyancyForceAccumulationBurst.Compute(nativeArray3, nativeArray11, subArray4, subArray7, nativeArray5, nativeArray6, nativeArray7, nativeArray8, nativeArray9, nativeArray10, time, ref nativeArray4);
		num4 = 0;
		for (int m = 0; m < activeComponents.Length; m++)
		{
			global::Buoyancy buoyancy3 = *activeComponents[m];
			int pointCount = nativeArray3[m].pointCount;
			int num6 = num4 + pointCount;
			Rigidbody rigidbody2 = buoyancy3.rigidBody;
			global::GameObjectRef[] array = buoyancy3.waterImpacts;
			bool flag2 = buoyancy3.doEffects;
			bool inWater = buoyancy3.InWater;
			global::BuoyancyForceAccumulationBurst.InstanceOutput instanceOutput = nativeArray4[m];
			int numSubmerged = instanceOutput.numSubmerged;
			Vector3 force = instanceOutput.netForce;
			Vector3 torque = instanceOutput.netTorque;
			int num7 = 0;
			for (int n = num4; n < num6; n++)
			{
				global::BuoyancyPoint buoyancyPoint3 = buoyancy3.points[num7];
				Vector3 localPosition = buoyancy3.pointData[num7].localPosition;
				Vector3 vector = subArray2[n];
				global::WaterLevel.WaterInfo waterInfo2 = subArray7[n];
				bool flag3 = waterInfo2.isValid && vector.y < waterInfo2.surfaceLevel;
				if (buoyancyPoint3.doSplashEffects && ((!buoyancyPoint3.wasSubmergedLastFrame && flag3) || (!flag3 && buoyancyPoint3.wasSubmergedLastFrame)) && flag2 && rigidbody2.GetRelativePointVelocity(localPosition).magnitude > 1f)
				{
					string strName = (array != null && array.Length != 0 && array[0].isValid) ? array[0].resourcePath : global::Buoyancy.DefaultWaterImpact();
					Vector3 b = new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), 0f, UnityEngine.Random.Range(-0.25f, 0.25f));
					global::Effect.server.Run(strName, vector + b, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
					buoyancyPoint3.nexSplashTime = time + 0.25f;
				}
				buoyancyPoint3.wasSubmergedLastFrame = flag3;
				num7++;
			}
			num4 += pointCount;
			if (force.sqrMagnitude > 0f)
			{
				rigidbody2.AddForce(force, ForceMode.Force);
			}
			if (torque.sqrMagnitude > 0f)
			{
				rigidbody2.AddTorque(torque, ForceMode.Force);
			}
			if (pointCount > 0)
			{
				buoyancy3.submergedFraction = (float)numSubmerged / (float)pointCount;
			}
			if (inWater)
			{
				buoyancy3.timeInWater += fixedDeltaTime;
				buoyancy3.timeOutOfWater = 0f;
			}
			else
			{
				buoyancy3.timeOutOfWater += fixedDeltaTime;
				buoyancy3.timeInWater = 0f;
			}
		}
	}

	// Token: 0x06004E7D RID: 20093 RVA: 0x001C78D8 File Offset: 0x001C5AD8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private int GetPointDataCount()
	{
		int result;
		if (this.BuoyancyPriority == global::Buoyancy.Priority.High)
		{
			result = this.pointData.Length;
		}
		else
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x06004E7E RID: 20094 RVA: 0x001C78FC File Offset: 0x001C5AFC
	public void BuoyancyFixedUpdate()
	{
		if (this.rigidBody == null)
		{
			return;
		}
		if (this.buoyancyScale == 0f)
		{
			base.Invoke(new Action(this.Sleep), 0f);
			return;
		}
		if (this.BuoyancyPriority == global::Buoyancy.Priority.Low)
		{
			global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(base.transform.position, true, true, this.forEntity);
			Vector3 position = this.rigidBody.position;
			if (position.y < waterInfo.surfaceLevel)
			{
				this.rigidBody.position = new Vector3(position.x, waterInfo.surfaceLevel, position.z);
			}
			return;
		}
		if (!this.initedPointArrays)
		{
			this.InitPointArrays();
		}
		float time = UnityEngine.Time.time;
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		bool flag = global::DeepSeaManager.IsInsideDeepSea(localToWorldMatrix.GetPosition());
		float x;
		float z;
		float x2;
		float z2;
		if (flag)
		{
			x = global::DeepSeaManager.DeepSeaBounds.min.x;
			z = global::DeepSeaManager.DeepSeaBounds.min.z;
			x2 = global::DeepSeaManager.DeepSeaBounds.size.Inverse().x;
			z2 = global::DeepSeaManager.DeepSeaBounds.size.Inverse().z;
		}
		else
		{
			x = global::TerrainMeta.Position.x;
			z = global::TerrainMeta.Position.z;
			x2 = global::TerrainMeta.OneOverSize.x;
			z2 = global::TerrainMeta.OneOverSize.z;
		}
		for (int i = 0; i < this.pointData.Length; i++)
		{
			Vector3 vector = localToWorldMatrix.MultiplyPoint3x4(this.pointData[i].rootToPoint);
			this.pointData[i].position = vector;
			float x3 = (vector.x - x) * x2;
			float y = (vector.z - z) * z2;
			this.pointPositionArray[i] = new Vector2(vector.x, vector.z);
			this.pointPositionUVArray[i] = new Vector2(x3, y);
		}
		global::WaterSystem.GetHeightArray(this.pointPositionArray, this.pointPositionUVArray, this.pointShoreDistanceArray, this.pointTerrainHeightArray, this.pointWaterHeightArray, flag);
		bool flag2 = this.wavesEffect < 1f;
		int num = 0;
		for (int j = 0; j < this.points.Length; j++)
		{
			global::BuoyancyPoint buoyancyPoint = this.points[j];
			Vector3 position2 = this.pointData[j].position;
			Vector3 localPosition = this.pointData[j].localPosition;
			Vector2 posUV = this.pointPositionUVArray[j];
			float terrainHeight = this.pointTerrainHeightArray[j];
			float num2 = this.pointWaterHeightArray[j];
			if (this.ArtificialHeight != null)
			{
				num2 = this.ArtificialHeight.Value;
			}
			else if (flag2)
			{
				num2 = Mathf.Lerp(0f, num2, this.wavesEffect);
			}
			bool doDeepwaterChecks = this.ArtificialHeight == null;
			global::WaterLevel.WaterInfo buoyancyWaterInfo = global::WaterLevel.GetBuoyancyWaterInfo(position2, posUV, terrainHeight, num2, doDeepwaterChecks, this.forEntity);
			if (flag2 && buoyancyWaterInfo.isValid)
			{
				buoyancyWaterInfo.currentDepth = Mathf.Lerp(buoyancyWaterInfo.currentDepth, buoyancyWaterInfo.surfaceLevel - position2.y, this.wavesEffect);
			}
			bool flag3 = false;
			if (position2.y < buoyancyWaterInfo.surfaceLevel && buoyancyWaterInfo.isValid)
			{
				flag3 = true;
				num++;
				float currentDepth = buoyancyWaterInfo.currentDepth;
				float num3 = Mathf.InverseLerp(0f, buoyancyPoint.size, currentDepth);
				float num4 = 1f + Mathf.PerlinNoise(buoyancyPoint.randomOffset + time * buoyancyPoint.waveFrequency, 0f) * buoyancyPoint.waveScale;
				float num5 = buoyancyPoint.buoyancyForce * this.buoyancyScale;
				if (this.scaleForceWithMass)
				{
					num5 *= this.rigidBody.mass;
				}
				Vector3 force = new Vector3(0f, num4 * num3 * num5, 0f);
				float num6 = Mathf.Abs(this.pointShoreDistanceArray[j]);
				global::Buoyancy.AccumulateFlowForce(ref force, position2, buoyancyWaterInfo, num6, ref num5, this.FlowForceDisabled, this.flowMovementScale);
				this.rigidBody.AddForceAtPosition(force, position2, ForceMode.Force);
			}
			if (buoyancyPoint.doSplashEffects && ((!buoyancyPoint.wasSubmergedLastFrame && flag3) || (!flag3 && buoyancyPoint.wasSubmergedLastFrame)) && this.doEffects && this.rigidBody.GetRelativePointVelocity(localPosition).magnitude > 1f)
			{
				string strName = (this.waterImpacts != null && this.waterImpacts.Length != 0 && this.waterImpacts[0].isValid) ? this.waterImpacts[0].resourcePath : global::Buoyancy.DefaultWaterImpact();
				Vector3 b = new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), 0f, UnityEngine.Random.Range(-0.25f, 0.25f));
				global::Effect.server.Run(strName, position2 + b, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				buoyancyPoint.nexSplashTime = UnityEngine.Time.time + 0.25f;
			}
			buoyancyPoint.wasSubmergedLastFrame = flag3;
		}
		if (this.points.Length != 0)
		{
			this.submergedFraction = (float)num / (float)this.points.Length;
		}
		if (this.InWater)
		{
			this.timeInWater += UnityEngine.Time.fixedDeltaTime;
			this.timeOutOfWater = 0f;
			return;
		}
		this.timeOutOfWater += UnityEngine.Time.fixedDeltaTime;
		this.timeInWater = 0f;
	}

	// Token: 0x06004E7F RID: 20095 RVA: 0x001C7E64 File Offset: 0x001C6064
	public static void AccumulateFlowForce(ref Vector3 accumForce, in Vector3 pos, in global::WaterLevel.WaterInfo waterInfo, in float shoreDistance, ref float scaledBuoyancyForce, in bool flowForceDisabled, in float flowMovementScale)
	{
		if (waterInfo.artificalWater)
		{
			return;
		}
		if (flowForceDisabled)
		{
			return;
		}
		if ((waterInfo.topology & 65536) != 0)
		{
			return;
		}
		float num = Mathf.Clamp01(Mathf.InverseLerp(60f, 0f, shoreDistance));
		if (num <= Mathf.Epsilon)
		{
			return;
		}
		num = Mathf.Pow(num, 0.5f);
		Vector3 flowDirection = global::Buoyancy.GetFlowDirection(pos);
		scaledBuoyancyForce *= 0.025f * num;
		accumForce.x += flowDirection.x * scaledBuoyancyForce * flowMovementScale;
		accumForce.z += flowDirection.z * scaledBuoyancyForce * flowMovementScale;
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x001C7F08 File Offset: 0x001C6108
	private void InitPointArrays()
	{
		this.pointPositionArray = new Vector2[this.points.Length];
		this.pointPositionUVArray = new Vector2[this.points.Length];
		this.pointShoreDistanceArray = new float[this.points.Length];
		this.pointTerrainHeightArray = new float[this.points.Length];
		this.pointWaterHeightArray = new float[this.points.Length];
		this.initedPointArrays = true;
	}

	// Token: 0x04003BC3 RID: 15299
	public global::BuoyancyPoint[] points;

	// Token: 0x04003BC4 RID: 15300
	public global::GameObjectRef[] waterImpacts;

	// Token: 0x04003BC5 RID: 15301
	public Rigidbody rigidBody;

	// Token: 0x04003BC6 RID: 15302
	public float buoyancyScale = 1f;

	// Token: 0x04003BC7 RID: 15303
	public bool scaleForceWithMass;

	// Token: 0x04003BC8 RID: 15304
	public bool doEffects = true;

	// Token: 0x04003BC9 RID: 15305
	public float flowMovementScale = 1f;

	// Token: 0x04003BCA RID: 15306
	public float requiredSubmergedFraction = 0.5f;

	// Token: 0x04003BCB RID: 15307
	public bool useUnderwaterDrag;

	// Token: 0x04003BCC RID: 15308
	[Range(0f, 3f)]
	public float underwaterDrag = 2f;

	// Token: 0x04003BCD RID: 15309
	[Range(0f, 1f)]
	[Tooltip("How much this object will pay attention to the wave system, 0 = flat water, 1 = full waves (default 1)")]
	[FormerlySerializedAs("flatWaterLerp")]
	public float wavesEffect = 1f;

	// Token: 0x04003BCF RID: 15311
	public Action<bool> SubmergedChanged;

	// Token: 0x04003BD0 RID: 15312
	public global::BaseEntity forEntity;

	// Token: 0x04003BD1 RID: 15313
	[NonSerialized]
	public float submergedFraction;

	// Token: 0x04003BD2 RID: 15314
	public bool FlowForceDisabled;

	// Token: 0x04003BD3 RID: 15315
	[SerializeField]
	[global::ReadOnly]
	private global::Buoyancy.BuoyancyPointData[] pointData;

	// Token: 0x04003BD4 RID: 15316
	private bool initedPointArrays;

	// Token: 0x04003BD5 RID: 15317
	private Vector2[] pointPositionArray;

	// Token: 0x04003BD6 RID: 15318
	private Vector2[] pointPositionUVArray;

	// Token: 0x04003BD7 RID: 15319
	private float[] pointShoreDistanceArray;

	// Token: 0x04003BD8 RID: 15320
	private float[] pointTerrainHeightArray;

	// Token: 0x04003BD9 RID: 15321
	private float[] pointWaterHeightArray;

	// Token: 0x04003BDA RID: 15322
	private float defaultDrag;

	// Token: 0x04003BDB RID: 15323
	private float defaultAngularDrag;

	// Token: 0x04003BDC RID: 15324
	private float timeInWater;

	// Token: 0x04003BDD RID: 15325
	[NonSerialized]
	public float? ArtificialHeight;

	// Token: 0x04003BDE RID: 15326
	private global::BaseVehicle forVehicle;

	// Token: 0x04003BDF RID: 15327
	private bool hasLocalPlayers;

	// Token: 0x04003BE0 RID: 15328
	private bool hadLocalPlayers;

	// Token: 0x04003BE1 RID: 15329
	private static NativeArray<Vector2> allPositions2D;

	// Token: 0x04003BE2 RID: 15330
	private static NativeArray<Vector3> allPositions3D;

	// Token: 0x04003BE3 RID: 15331
	private static NativeArray<Vector2> allUVPositions;

	// Token: 0x04003BE4 RID: 15332
	private static NativeArray<float> pointWaterHeightNativeArray;

	// Token: 0x04003BE5 RID: 15333
	private static NativeArray<float> pointShoreDistanceNativeArray;

	// Token: 0x04003BE6 RID: 15334
	private static NativeArray<float> pointTerrainHeightNativeArray;

	// Token: 0x04003BE7 RID: 15335
	private static NativeArray<global::WaterLevel.WaterInfo> pointWaterInfoNativeArray;

	// Token: 0x04003BE8 RID: 15336
	private static NativeArray<float> radiiIgnores;

	// Token: 0x04003BE9 RID: 15337
	private static NativeArray<bool> waterIgnoreResults;

	// Token: 0x04003BEA RID: 15338
	private static NativeArray<bool> instanceDoDeepWaterChecksStateArray;

	// Token: 0x04003BEB RID: 15339
	private static NativeArray<int> instancePointCountNativeArray;

	// Token: 0x04003BEC RID: 15340
	[ServerVar]
	public static bool use_batching = true;

	// Token: 0x02000956 RID: 2390
	public enum Priority
	{
		// Token: 0x04003BEF RID: 15343
		High,
		// Token: 0x04003BF0 RID: 15344
		Low
	}

	// Token: 0x02000957 RID: 2391
	[Serializable]
	public struct BuoyancyPointData
	{
		// Token: 0x04003BF1 RID: 15345
		[global::ReadOnly]
		public Vector3 localPosition;

		// Token: 0x04003BF2 RID: 15346
		[global::ReadOnly]
		public Vector3 rootToPoint;

		// Token: 0x04003BF3 RID: 15347
		[NonSerialized]
		public Vector3 position;
	}
}
