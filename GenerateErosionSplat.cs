using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GenerateErosionJobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000E29 RID: 3625
public class GenerateErosionSplat : global::ProceduralComponent
{
	// Token: 0x0600639A RID: 25498 RVA: 0x00237D10 File Offset: 0x00235F10
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			return;
		}
		Debug.Assert(global::GenerateErosion.splatPaintingData.IsValid, "GenerateErosion.splatPaintingData is not populated, GenerateErosion likely missing from WorldSetup");
		if (!global::GenerateErosion.splatPaintingData.IsValid)
		{
			return;
		}
		this.PaintSplat();
	}

	// Token: 0x0600639B RID: 25499 RVA: 0x00237D44 File Offset: 0x00235F44
	private void PaintSplat()
	{
		Debug.Assert(global::GenerateErosion.splatPaintingData.HeightMapDelta.IsCreated);
		Debug.Assert(global::GenerateErosion.splatPaintingData.AngleMap.IsCreated);
		global::TerrainSplatMap splatMap = global::TerrainMeta.SplatMap;
		NativeArray<float> heightMapDelta = global::GenerateErosion.splatPaintingData.HeightMapDelta;
		NativeArray<float> angleMap = global::GenerateErosion.splatPaintingData.AngleMap;
		int res = global::TerrainMeta.HeightMap.res;
		Parallel.For(1, res - 1, delegate(int z)
		{
			for (int i = 1; i < res - 1; i++)
			{
				angleMap[z * res + i] = global::TerrainMeta.HeightMap.GetSlope(i, z);
			}
		});
		splatMap.Push();
		NativeHashMap<int, int> nativeHashMap = new NativeHashMap<int, int>(splatMap.num, Allocator.TempJob);
		foreach (KeyValuePair<int, int> keyValuePair in TerrainSplat.GetType2IndexDic())
		{
			int num;
			int num2;
			keyValuePair.Deconstruct(out num, out num2);
			int key = num;
			int item = num2;
			nativeHashMap.Add(key, item);
		}
		JobHandle jobHandle = default(JobHandle);
		PaintSplatJob paintSplatJob = new PaintSplatJob
		{
			HeightMapDelta = heightMapDelta.AsReadOnly(),
			HeightMapRes = global::TerrainMeta.HeightMap.res,
			AngleMapDeg = angleMap.AsReadOnly(),
			TopologyMap = global::TerrainMeta.TopologyMap.src.AsReadOnly(),
			TopologyMapRes = global::TerrainMeta.TopologyMap.res,
			SplatMap = splatMap.dst,
			SplatMapRes = splatMap.res,
			SplatNum = splatMap.num,
			SplatType2Index = nativeHashMap.AsReadOnly(),
			TerrainOneOverSizeX = global::TerrainMeta.OneOverSize.x
		};
		jobHandle = ref paintSplatJob.ScheduleByRef(heightMapDelta.Length, jobHandle);
		nativeHashMap.Dispose(jobHandle);
		global::GenerateErosion.splatPaintingData.Dispose(jobHandle);
		jobHandle.Complete();
		splatMap.Pop();
	}
}
