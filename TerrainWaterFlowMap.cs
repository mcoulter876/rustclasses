using System;
using System.Threading.Tasks;
using Facepunch;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000DDB RID: 3547
public class TerrainWaterFlowMap : global::TerrainMap<byte>
{
	// Token: 0x06006238 RID: 25144 RVA: 0x0022CDF8 File Offset: 0x0022AFF8
	public override void Setup()
	{
		this.res = this.terrain.terrainData.heightmapResolution;
		base.InitArrays(this.res * this.res);
	}

	// Token: 0x06006239 RID: 25145 RVA: 0x0022CE24 File Offset: 0x0022B024
	public override void PostSetup()
	{
		using (TimeWarning.New("TerrainWaterFlowMap.PostSetup", 0))
		{
			this.WriteWaterFlowFromShoreVectors();
			this.WriteWaterFlowFromRivers();
		}
	}

	// Token: 0x0600623A RID: 25146 RVA: 0x0022CE68 File Offset: 0x0022B068
	private void WriteWaterFlowFromShoreVectors()
	{
		NativeArray<Vector2> normalizedCoords = new NativeArray<Vector2>(this.res * this.res, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<float> radii = new NativeArray<float>(this.res * this.res, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<int> topologies = new NativeArray<int>(this.res * this.res, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		Parallel.For(0, this.res, delegate(int z)
		{
			float y = this.Coordinate(z);
			for (int i = 0; i < this.res; i++)
			{
				float x = this.Coordinate(i);
				normalizedCoords[z * this.res + i] = new Vector2(x, y);
				radii[z * this.res + i] = 16f;
			}
		});
		global::TerrainMeta.TopologyMap.GetTopologiesIndirect(normalizedCoords.AsReadOnly(), radii.AsReadOnly(), topologies);
		global::TerrainTexturing.ShoreData shoreMap = global::TerrainTexturing.Instance.GetMap(false);
		Parallel.For(0, this.res, delegate(int z)
		{
			float num = this.Coordinate(z);
			for (int i = 0; i < this.res; i++)
			{
				float num2 = this.Coordinate(i);
				bool flag = topologies[z * this.res + i] != 0;
				Vector4 rawShoreVector = shoreMap.GetRawShoreVector(new Vector2(num2, num));
				Vector3 flow = new Vector3(rawShoreVector.x, 0f, rawShoreVector.y);
				if (((flag ? 1 : 0) & 82048) != 0)
				{
					this.SetFlowDirection(num2, num, flow);
				}
			}
		});
		normalizedCoords.Dispose(default(JobHandle));
		radii.Dispose(default(JobHandle));
		topologies.Dispose(default(JobHandle));
	}

	// Token: 0x0600623B RID: 25147 RVA: 0x0022CF78 File Offset: 0x0022B178
	private void WriteWaterFlowFromRivers()
	{
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rivers)
		{
			pathList.AdjustTerrainWaterFlow(true);
		}
	}

	// Token: 0x0600623C RID: 25148 RVA: 0x0022CFD0 File Offset: 0x0022B1D0
	public Vector3 GetFlowDirection(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetFlowDirection(normX, normZ);
	}

	// Token: 0x0600623D RID: 25149 RVA: 0x0022D000 File Offset: 0x0022B200
	public Vector3 GetFlowDirection(Vector2 worldPos2D)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos2D.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos2D.y);
		return this.GetFlowDirection(normX, normZ);
	}

	// Token: 0x0600623E RID: 25150 RVA: 0x0022D030 File Offset: 0x0022B230
	public Vector3 GetFlowDirection(float normX, float normZ)
	{
		int num = base.Index(normX);
		int num2 = base.Index(normZ);
		float f = global::TerrainWaterFlowMap.ByteToAngle(this.src[num2 * this.res + num]);
		return new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
	}

	// Token: 0x0600623F RID: 25151 RVA: 0x0022D080 File Offset: 0x0022B280
	public void SetFlowDirection(Vector3 worldPos, Vector3 flow)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetFlowDirection(normX, normZ, flow);
	}

	// Token: 0x06006240 RID: 25152 RVA: 0x0022D0B0 File Offset: 0x0022B2B0
	public void SetFlowDirection(float normX, float normZ, Vector3 flow)
	{
		int num = base.Index(normX);
		int num2 = base.Index(normZ);
		Vector3 normalized = flow.XZ(0f).normalized;
		byte value = global::TerrainWaterFlowMap.AngleToByte(Mathf.Atan2(normalized.x, normalized.z));
		this.src[num2 * this.res + num] = value;
	}

	// Token: 0x06006241 RID: 25153 RVA: 0x0022D110 File Offset: 0x0022B310
	public static float ByteToAngle(byte b)
	{
		return (float)b / 255f * 6.2831855f - 3.1415927f;
	}

	// Token: 0x06006242 RID: 25154 RVA: 0x0022D128 File Offset: 0x0022B328
	private static byte AngleToByte(float a)
	{
		a = Mathf.Clamp(a, -3.1415927f, 3.1415927f);
		return (byte)Mathf.RoundToInt((a + 3.1415927f) / 6.2831855f * 255f);
	}

	// Token: 0x06006243 RID: 25155 RVA: 0x0022D158 File Offset: 0x0022B358
	public NativeArray<float3> GetFlowDirections(NativeArray<Vector3> positions3D, Allocator allocator)
	{
		NativeArray<float3> result = new NativeArray<float3>(positions3D.Length, allocator, NativeArrayOptions.ClearMemory);
		global::TerrainWaterFlowMapBurst.GetFlowDirections(positions3D, ref result, this.src, this.res);
		return result;
	}

	// Token: 0x040050BD RID: 20669
	private const float TwoPi = 6.2831855f;
}
