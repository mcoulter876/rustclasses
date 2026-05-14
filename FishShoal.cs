using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000501 RID: 1281
public class FishShoal : IDisposable
{
	// Token: 0x06003C70 RID: 15472 RVA: 0x00171A88 File Offset: 0x0016FC88
	public FishShoal(global::FishShoal.FishType fishType)
	{
		this.fishType = fishType;
		this.castCommands = new NativeArray<RaycastCommand>(fishType.castsPerFrame, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.castResults = new NativeArray<RaycastHit>(fishType.castsPerFrame, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.fishCastIndices = new NativeArray<int>(fishType.castsPerFrame, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.fishData = new NativeArray<global::FishShoal.FishData>(fishType.maxCount, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.fishRenderData = new NativeArray<global::FishShoal.FishRenderData>(fishType.maxCount, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.fishCount = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.fishBuffer = new ComputeBuffer(fishType.maxCount, UnsafeUtility.SizeOf<global::FishShoal.FishRenderData>());
		this.materialPropertyBlock = new MaterialPropertyBlock();
		this.materialPropertyBlock.SetBuffer("_FishData", this.fishBuffer);
	}

	// Token: 0x06003C71 RID: 15473 RVA: 0x00171B48 File Offset: 0x0016FD48
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float3 GetTarget(float3 spawnPos, ref Unity.Mathematics.Random random)
	{
		float2 @float = random.NextFloat2Direction();
		return spawnPos + new float3(@float.x, 0f, @float.y) * random.NextFloat(10f, 15f);
	}

	// Token: 0x06003C72 RID: 15474 RVA: 0x00171B90 File Offset: 0x0016FD90
	private int GetPopulationScaleForPoint(float3 cameraPosition)
	{
		return 1;
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x00171B94 File Offset: 0x0016FD94
	public void TrySpawn(float3 cameraPosition)
	{
		ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(cameraPosition, false, false, null);
		float num = waterAndTerrainSurface.Item1;
		float item = waterAndTerrainSurface.Item2;
		num -= 3f;
		if (math.abs(num - item) < 4f || num < item)
		{
			return;
		}
		int num2 = this.fishCount[0];
		int num3 = Mathf.Min(Mathf.CeilToInt((float)(this.fishType.maxCount * this.GetPopulationScaleForPoint(cameraPosition))) - num2, 5);
		if (num3 <= 0)
		{
			return;
		}
		uint num4 = (uint)(Time.frameCount + this.fishType.mesh.vertexCount);
		int num5 = this.fishCount[0];
		int num6 = math.min(num5 + num3, this.fishType.maxCount);
		for (int i = num5; i < num6; i++)
		{
			Unity.Mathematics.Random random = new Unity.Mathematics.Random((uint)((long)(i * 3245) + (long)((ulong)num4)));
			float3 @float = cameraPosition + random.NextFloat3Direction() * random.NextFloat(40f);
			@float.y = random.NextFloat(math.max(item + 1f, cameraPosition.y - 30f), math.min(num, cameraPosition.y + 30f));
			if (!(global::WaterSystem.Instance == null) && global::WaterLevel.Test(@float, false, false, null) && global::TerrainMeta.HeightMap.GetHeight(@float) <= @float.y && !global::EnvironmentManager.Check(@float, global::EnvironmentType.UnderwaterLab, 30f))
			{
				float3 target = global::FishShoal.GetTarget(@float, ref random);
				float3 float2 = math.normalize(target - @float);
				this.fishData[num2] = new global::FishShoal.FishData
				{
					isAlive = true,
					spawnX = @float.x,
					spawnZ = @float.z,
					destinationX = target.x,
					destinationZ = target.z,
					scale = random.NextFloat(this.fishType.minScale, this.fishType.maxScale)
				};
				this.fishRenderData[num2] = new global::FishShoal.FishRenderData
				{
					position = @float,
					rotation = math.atan2(float2.z, float2.x),
					scale = 0f,
					seed = random.NextFloat(0f, 2f)
				};
				num2++;
			}
		}
		this.fishCount[0] = num2;
	}

	// Token: 0x06003C74 RID: 15476 RVA: 0x00171E24 File Offset: 0x00170024
	public void OnUpdate(float3 cameraPosition)
	{
		this.UpdateJobs(cameraPosition);
	}

	// Token: 0x06003C75 RID: 15477 RVA: 0x00171E30 File Offset: 0x00170030
	private unsafe void UpdateJobs(float3 cameraPosition)
	{
		this.jobHandle.Complete();
		int num = this.fishCount[0];
		if (num == 0)
		{
			return;
		}
		float num2 = global::WaterLevel.GetWaterAndTerrainSurface(cameraPosition, false, false, null).Item1;
		num2 -= 3f;
		int castCount = math.min(this.fishType.castsPerFrame, num);
		uint seed = (uint)(Time.frameCount + this.fishType.mesh.vertexCount);
		global::FishShoal.FishCollisionGatherJob jobData = new global::FishShoal.FishCollisionGatherJob
		{
			layerMask = -1,
			seed = seed,
			castCount = castCount,
			fishCount = num,
			castCommands = this.castCommands,
			fishCastIndices = this.fishCastIndices,
			fishDataArray = this.fishData,
			fishRenderDataArray = this.fishRenderData
		};
		global::FishShoal.FishCollisionProcessJob jobData2 = new global::FishShoal.FishCollisionProcessJob
		{
			castCount = castCount,
			castResults = this.castResults,
			fishCastIndices = this.fishCastIndices,
			fishDataArray = this.fishData,
			fishRenderDataArray = this.fishRenderData
		};
		global::FishShoal.FishUpdateJob jobData3 = new global::FishShoal.FishUpdateJob
		{
			cameraPosition = cameraPosition,
			seed = seed,
			dt = Time.deltaTime,
			minSpeed = this.fishType.minSpeed,
			maxSpeed = this.fishType.maxSpeed,
			minTurnSpeed = this.fishType.minTurnSpeed,
			maxTurnSpeed = this.fishType.maxTurnSpeed,
			fishDataArray = (global::FishShoal.FishData*)this.fishData.GetUnsafePtr<global::FishShoal.FishData>(),
			fishRenderDataArray = (global::FishShoal.FishRenderData*)this.fishRenderData.GetUnsafePtr<global::FishShoal.FishRenderData>(),
			minDepth = num2 - 3f
		};
		global::FishShoal.KillFish jobData4 = new global::FishShoal.KillFish
		{
			fishCount = this.fishCount,
			fishDataArray = this.fishData,
			fishRenderDataArray = this.fishRenderData
		};
		this.jobHandle = jobData.Schedule(default(JobHandle));
		this.jobHandle = RaycastCommand.ScheduleBatch(this.castCommands, this.castResults, 5, this.jobHandle);
		this.jobHandle = jobData2.Schedule(this.jobHandle);
		this.jobHandle = jobData3.Schedule(num, 10, this.jobHandle);
		this.jobHandle = jobData4.Schedule(this.jobHandle);
	}

	// Token: 0x06003C76 RID: 15478 RVA: 0x00172090 File Offset: 0x00170290
	public void OnLateUpdate(float3 cameraPosition)
	{
		this.jobHandle.Complete();
		if (this.fishCount[0] == 0)
		{
			return;
		}
		Bounds bounds = new Bounds(cameraPosition, Vector3.one * 40f);
		this.fishBuffer.SetData<global::FishShoal.FishRenderData>(this.fishRenderData);
		Graphics.DrawMeshInstancedProcedural(this.fishType.mesh, 0, this.fishType.material, bounds, this.fishCount[0], this.materialPropertyBlock, ShadowCastingMode.On, true, 0, null, LightProbeUsage.BlendProbes, null);
	}

	// Token: 0x06003C77 RID: 15479 RVA: 0x0017211C File Offset: 0x0017031C
	public void Dispose()
	{
		this.jobHandle.Complete();
		this.castCommands.Dispose();
		this.castResults.Dispose();
		this.fishCastIndices.Dispose();
		this.fishData.Dispose();
		this.fishRenderData.Dispose();
		this.fishCount.Dispose();
		this.fishBuffer.Dispose();
	}

	// Token: 0x06003C78 RID: 15480 RVA: 0x00172184 File Offset: 0x00170384
	public void OnDrawGizmosSelected()
	{
		this.jobHandle.Complete();
		int num = this.fishCount[0];
	}

	// Token: 0x04002753 RID: 10067
	private const float maxFishDistance = 40f;

	// Token: 0x04002754 RID: 10068
	private global::FishShoal.FishType fishType;

	// Token: 0x04002755 RID: 10069
	private JobHandle jobHandle;

	// Token: 0x04002756 RID: 10070
	private NativeArray<RaycastCommand> castCommands;

	// Token: 0x04002757 RID: 10071
	private NativeArray<RaycastHit> castResults;

	// Token: 0x04002758 RID: 10072
	private NativeArray<int> fishCastIndices;

	// Token: 0x04002759 RID: 10073
	private NativeArray<global::FishShoal.FishData> fishData;

	// Token: 0x0400275A RID: 10074
	private NativeArray<global::FishShoal.FishRenderData> fishRenderData;

	// Token: 0x0400275B RID: 10075
	private NativeArray<int> fishCount;

	// Token: 0x0400275C RID: 10076
	private MaterialPropertyBlock materialPropertyBlock;

	// Token: 0x0400275D RID: 10077
	private ComputeBuffer fishBuffer;

	// Token: 0x02000502 RID: 1282
	[Serializable]
	public struct FishType
	{
		// Token: 0x0400275E RID: 10078
		public Mesh mesh;

		// Token: 0x0400275F RID: 10079
		public Material material;

		// Token: 0x04002760 RID: 10080
		public int castsPerFrame;

		// Token: 0x04002761 RID: 10081
		public int maxCount;

		// Token: 0x04002762 RID: 10082
		public float minSpeed;

		// Token: 0x04002763 RID: 10083
		public float maxSpeed;

		// Token: 0x04002764 RID: 10084
		public float idealDepth;

		// Token: 0x04002765 RID: 10085
		public float minTurnSpeed;

		// Token: 0x04002766 RID: 10086
		public float maxTurnSpeed;

		// Token: 0x04002767 RID: 10087
		public float minScale;

		// Token: 0x04002768 RID: 10088
		public float maxScale;
	}

	// Token: 0x02000503 RID: 1283
	public struct FishData
	{
		// Token: 0x04002769 RID: 10089
		public bool isAlive;

		// Token: 0x0400276A RID: 10090
		public float updateTime;

		// Token: 0x0400276B RID: 10091
		public float startleTime;

		// Token: 0x0400276C RID: 10092
		public float spawnX;

		// Token: 0x0400276D RID: 10093
		public float spawnZ;

		// Token: 0x0400276E RID: 10094
		public float destinationX;

		// Token: 0x0400276F RID: 10095
		public float destinationZ;

		// Token: 0x04002770 RID: 10096
		public float directionX;

		// Token: 0x04002771 RID: 10097
		public float directionZ;

		// Token: 0x04002772 RID: 10098
		public float speed;

		// Token: 0x04002773 RID: 10099
		public float scale;
	}

	// Token: 0x02000504 RID: 1284
	public struct FishRenderData
	{
		// Token: 0x04002774 RID: 10100
		public float3 position;

		// Token: 0x04002775 RID: 10101
		public float rotation;

		// Token: 0x04002776 RID: 10102
		public float scale;

		// Token: 0x04002777 RID: 10103
		public float distance;

		// Token: 0x04002778 RID: 10104
		public float seed;
	}

	// Token: 0x02000505 RID: 1285
	public struct FishCollisionGatherJob : IJob
	{
		// Token: 0x06003C79 RID: 15481 RVA: 0x001721A0 File Offset: 0x001703A0
		public void Execute()
		{
			Unity.Mathematics.Random random = new Unity.Mathematics.Random(this.seed);
			int length = this.castCommands.Length;
			for (int i = 0; i < length; i++)
			{
				if (i >= this.castCount)
				{
					this.castCommands[i] = default(RaycastCommand);
				}
				else
				{
					int num = random.NextInt(0, this.fishCount);
					global::FishShoal.FishData fishData = this.fishDataArray[num];
					global::FishShoal.FishRenderData fishRenderData = this.fishRenderDataArray[num];
					this.castCommands[i] = new RaycastCommand
					{
						from = fishRenderData.position,
						direction = new float3(fishData.directionX, 0f, fishData.directionZ),
						distance = 4f,
						layerMask = this.layerMask,
						maxHits = 1
					};
					this.fishCastIndices[i] = num;
				}
			}
		}

		// Token: 0x04002779 RID: 10105
		public int layerMask;

		// Token: 0x0400277A RID: 10106
		public uint seed;

		// Token: 0x0400277B RID: 10107
		public int castCount;

		// Token: 0x0400277C RID: 10108
		public int fishCount;

		// Token: 0x0400277D RID: 10109
		public NativeArray<RaycastCommand> castCommands;

		// Token: 0x0400277E RID: 10110
		public NativeArray<global::FishShoal.FishData> fishDataArray;

		// Token: 0x0400277F RID: 10111
		public NativeArray<global::FishShoal.FishRenderData> fishRenderDataArray;

		// Token: 0x04002780 RID: 10112
		public NativeArray<int> fishCastIndices;
	}

	// Token: 0x02000506 RID: 1286
	public struct FishCollisionProcessJob : IJob
	{
		// Token: 0x06003C7A RID: 15482 RVA: 0x001722A4 File Offset: 0x001704A4
		public void Execute()
		{
			for (int i = 0; i < this.castCount; i++)
			{
				if (this.castResults[i].normal != default(Vector3))
				{
					int index = this.fishCastIndices[i];
					global::FishShoal.FishData fishData = this.fishDataArray[index];
					if (fishData.startleTime <= 0f)
					{
						float2 xz = this.fishRenderDataArray[index].position.xz;
						float2 lhs = math.normalize(new float2(this.castResults[i].point.x, this.castResults[i].point.z) - xz);
						float2 @float = xz - lhs * 8f;
						fishData.destinationX = @float.x;
						fishData.destinationZ = @float.y;
						fishData.startleTime = 2f;
						fishData.updateTime = 6f;
						this.fishDataArray[index] = fishData;
					}
				}
			}
		}

		// Token: 0x04002781 RID: 10113
		public int castCount;

		// Token: 0x04002782 RID: 10114
		public NativeArray<global::FishShoal.FishData> fishDataArray;

		// Token: 0x04002783 RID: 10115
		[global::ReadOnly]
		public NativeArray<RaycastHit> castResults;

		// Token: 0x04002784 RID: 10116
		[global::ReadOnly]
		public NativeArray<int> fishCastIndices;

		// Token: 0x04002785 RID: 10117
		[global::ReadOnly]
		public NativeArray<global::FishShoal.FishRenderData> fishRenderDataArray;
	}

	// Token: 0x02000507 RID: 1287
	public struct FishUpdateJob : IJobParallelFor
	{
		// Token: 0x06003C7B RID: 15483 RVA: 0x001723D4 File Offset: 0x001705D4
		public unsafe void Execute(int i)
		{
			global::FishShoal.FishData* ptr = this.fishDataArray + i;
			global::FishShoal.FishRenderData* ptr2 = this.fishRenderDataArray + i;
			Unity.Mathematics.Random random = new Unity.Mathematics.Random((uint)((long)(i * 3245) + (long)((ulong)this.seed)));
			float num = math.distancesq(this.cameraPosition, ptr2->position);
			bool flag = ptr->startleTime > 0f;
			if (num > math.pow(40f, 2f) || ptr2->position.y > this.minDepth)
			{
				ptr->isAlive = false;
				return;
			}
			if (!flag && num < 100f)
			{
				ptr->startleTime = 2f;
				flag = true;
			}
			float3 @float = new float3(ptr->destinationX, ptr2->position.y, ptr->destinationZ);
			if (ptr->updateTime >= 8f || math.distancesq(@float, ptr2->position) < 1f)
			{
				float3 target = global::FishShoal.GetTarget(new float3(ptr->spawnX, 0f, ptr->spawnZ), ref random);
				ptr->updateTime = 0f;
				ptr->destinationX = target.x;
				ptr->destinationZ = target.z;
			}
			ptr2->scale = math.lerp(ptr2->scale, ptr->scale, this.dt * 5f);
			ptr->speed = math.lerp(ptr->speed, flag ? this.maxSpeed : this.minSpeed, this.dt * 4f);
			float3 float2 = math.normalize(@float - ptr2->position);
			float a = math.atan2(float2.z, float2.x);
			ptr2->rotation = -ptr2->rotation + 1.5707964f;
			float num2 = flag ? this.maxTurnSpeed : this.minTurnSpeed;
			ptr2->rotation = global::FishShoal.FishUpdateJob.LerpAngle(ptr2->rotation, a, this.dt * num2);
			float3 zero = float3.zero;
			math.sincos(ptr2->rotation, out zero.z, out zero.x);
			ptr->directionX = zero.x;
			ptr->directionZ = zero.z;
			ptr2->position += zero * ptr->speed * this.dt;
			ptr2->rotation = -ptr2->rotation + 1.5707964f;
			ptr2->distance += ptr->speed * this.dt;
			ptr->updateTime += this.dt;
			ptr->startleTime -= this.dt;
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x00172678 File Offset: 0x00170878
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float LerpAngle(float a0, float a1, float t)
		{
			float num = a1 - a0;
			num = math.clamp(num - math.floor(num / 6.2831855f) * 6.2831855f, 0f, 6.2831855f);
			return math.lerp(a0, a0 + ((num > 3.1415927f) ? (num - 6.2831855f) : num), t);
		}

		// Token: 0x04002786 RID: 10118
		[global::ReadOnly]
		public float3 cameraPosition;

		// Token: 0x04002787 RID: 10119
		[global::ReadOnly]
		public uint seed;

		// Token: 0x04002788 RID: 10120
		[global::ReadOnly]
		public float dt;

		// Token: 0x04002789 RID: 10121
		[global::ReadOnly]
		public float minSpeed;

		// Token: 0x0400278A RID: 10122
		[global::ReadOnly]
		public float maxSpeed;

		// Token: 0x0400278B RID: 10123
		[global::ReadOnly]
		public float minTurnSpeed;

		// Token: 0x0400278C RID: 10124
		[global::ReadOnly]
		public float maxTurnSpeed;

		// Token: 0x0400278D RID: 10125
		[global::ReadOnly]
		public float minDepth;

		// Token: 0x0400278E RID: 10126
		[NativeDisableUnsafePtrRestriction]
		public unsafe global::FishShoal.FishData* fishDataArray;

		// Token: 0x0400278F RID: 10127
		[NativeDisableUnsafePtrRestriction]
		public unsafe global::FishShoal.FishRenderData* fishRenderDataArray;
	}

	// Token: 0x02000508 RID: 1288
	public struct KillFish : IJob
	{
		// Token: 0x06003C7D RID: 15485 RVA: 0x001726C8 File Offset: 0x001708C8
		public void Execute()
		{
			int num = this.fishCount[0];
			for (int i = num - 1; i >= 0; i--)
			{
				if (!this.fishDataArray[i].isAlive)
				{
					if (i < num - 1)
					{
						this.fishDataArray[i] = this.fishDataArray[num - 1];
						this.fishRenderDataArray[i] = this.fishRenderDataArray[num - 1];
					}
					num--;
				}
			}
			this.fishCount[0] = num;
		}

		// Token: 0x04002790 RID: 10128
		public NativeArray<global::FishShoal.FishData> fishDataArray;

		// Token: 0x04002791 RID: 10129
		public NativeArray<global::FishShoal.FishRenderData> fishRenderDataArray;

		// Token: 0x04002792 RID: 10130
		public NativeArray<int> fishCount;
	}
}
