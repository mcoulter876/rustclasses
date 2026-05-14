using System;
using Rust.Water5;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace OceanSimulationJobs
{
	// Token: 0x0200147D RID: 5245
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct OceanTraceJob : IJobParallelForDefer
	{
		// Token: 0x0600771D RID: 30493 RVA: 0x0029D9A4 File Offset: 0x0029BBA4
		public void Execute(int indicesIndex)
		{
			int index = this.Indices[indicesIndex];
			Ray ray = this.Rays[index];
			float maxDist = this.MaxDists[index];
			Vector3 value2;
			bool value = this.Trace(ray, maxDist, out value2);
			this.HitResults[index] = value;
			this.HitPositions[index] = value2;
		}

		// Token: 0x0600771E RID: 30494 RVA: 0x0029DA00 File Offset: 0x0029BC00
		private bool Trace(in Ray ray, float maxDist, out Vector3 result)
		{
			float num = -this.MaxDisplacement;
			Ray ray2 = ray;
			Vector3 point = ray2.GetPoint(maxDist);
			ray2 = ray;
			if (ray2.origin.y > this.MaxDisplacement && point.y > this.MaxDisplacement)
			{
				result = Vector3.zero;
				return false;
			}
			ray2 = ray;
			if (ray2.origin.y < num && point.y < num)
			{
				result = Vector3.zero;
				return false;
			}
			ray2 = ray;
			Vector3 vector = ray2.origin;
			ray2 = ray;
			Vector3 direction = ray2.direction;
			float num2 = 0f;
			float num3 = 2f / (math.abs(direction.y) + 1f);
			result = vector;
			if (direction.y <= -0.99f)
			{
				result.y = this.GetHeight(vector);
				return math.lengthsq(result - vector) < maxDist * maxDist;
			}
			float num4;
			if (vector.y >= this.MaxDisplacement + 0f)
			{
				num4 = (num2 = -(vector.y - this.MaxDisplacement - 0f) / direction.y);
				vector += num4 * direction;
				if (num2 >= maxDist)
				{
					result = Vector3.zero;
					return false;
				}
			}
			int num5 = 0;
			for (;;)
			{
				float height = this.GetHeight(vector);
				num4 = num3 * Mathf.Abs(vector.y - height - 0f);
				vector += num4 * direction;
				num2 += num4;
				if (num5 >= 16 || num4 < 0.1f)
				{
					goto IL_1AF;
				}
				if (num2 >= maxDist)
				{
					break;
				}
				num5++;
			}
			return false;
			IL_1AF:
			if (num4 < 0.1f && num2 >= 0f)
			{
				result = vector;
				return true;
			}
			if (direction.y < 0f)
			{
				num4 = -(vector.y + this.MaxDisplacement - 0f) / direction.y;
				Vector3 a = vector;
				Vector3 a2 = vector;
				float d = num4;
				ray2 = ray;
				Vector3 b = a2 + d * ray2.direction;
				for (int i = 0; i < 16; i++)
				{
					vector = (a + b) * 0.5f;
					float height2 = this.GetHeight(vector);
					if (vector.y - height2 - 0f > 0f)
					{
						a = vector;
					}
					else
					{
						b = vector;
					}
					if (math.abs(vector.y - height2) < 0.1f)
					{
						vector.y = height2;
						break;
					}
				}
				result = vector;
				return true;
			}
			return false;
		}

		// Token: 0x0600771F RID: 30495 RVA: 0x0029DC9C File Offset: 0x0029BE9C
		private float GetHeight(Vector3 point)
		{
			return this.GetHeightRaw(point) * this.GetHeightAttenuation(point);
		}

		// Token: 0x06007720 RID: 30496 RVA: 0x0029DCB0 File Offset: 0x0029BEB0
		public float GetHeightAttenuation(Vector3 position)
		{
			float x = this.HeightMapQueryStructure.TerrainPosition.x;
			float z = this.HeightMapQueryStructure.TerrainPosition.z;
			float x2 = this.HeightMapQueryStructure.TerrainOneOverSize.x;
			float z2 = this.HeightMapQueryStructure.TerrainOneOverSize.z;
			float x3 = (position.x - x) * x2;
			float y = (position.z - z) * z2;
			Vector2 uv = new Vector2(x3, y);
			float coarseDistanceToShore = this.ShoreVectorQueryStructure.GetCoarseDistanceToShore(position);
			float heightFast = this.HeightMapQueryStructure.GetHeightFast(uv);
			float num = Mathf.Clamp01(coarseDistanceToShore / this.distanceAttenuationFactor);
			float num2 = Mathf.Clamp01(Mathf.Abs(heightFast) / this.depthAttenuationFactor);
			return num * num2;
		}

		// Token: 0x06007721 RID: 30497 RVA: 0x0029DD64 File Offset: 0x0029BF64
		private float GetHeightRaw(Vector3 position)
		{
			Vector3 b = Vector3.zero;
			b = this.GetDisplacement(position);
			b = this.GetDisplacement(position - b);
			b = this.GetDisplacement(position - b);
			return this.GetDisplacement(position - b).y;
		}

		// Token: 0x06007722 RID: 30498 RVA: 0x0029DDB0 File Offset: 0x0029BFB0
		private Vector3 GetDisplacement(Vector3 position)
		{
			float normX = position.x * this.OneOverOctave0Scale;
			float normZ = position.z * this.OneOverOctave0Scale;
			return this.GetDisplacement(normX, normZ);
		}

		// Token: 0x06007723 RID: 30499 RVA: 0x0029DDE4 File Offset: 0x0029BFE4
		private Vector3 GetDisplacement(float normX, float normZ)
		{
			normX -= math.floor(normX);
			normZ -= math.floor(normZ);
			float num = normX * 256f - 0.5f;
			float num2 = normZ * 256f - 0.5f;
			int num3 = (int)math.floor(num);
			int num4 = (int)math.floor(num2);
			float s = num - (float)num3;
			float s2 = num2 - (float)num4;
			int num5 = num3 % 256;
			int num6 = num4 % 256;
			int x = (num5 + 256) % 256;
			int z = (num6 + 256) % 256;
			int x2 = (num5 + 1 + 256) % 256;
			int z2 = (num6 + 1 + 256) % 256;
			Vector3 displacementFromSimData = this.GetDisplacementFromSimData(x, z);
			Vector3 displacementFromSimData2 = this.GetDisplacementFromSimData(x2, z);
			Vector3 displacementFromSimData3 = this.GetDisplacementFromSimData(x, z2);
			Vector3 displacementFromSimData4 = this.GetDisplacementFromSimData(x2, z2);
			float3 x3 = math.lerp(displacementFromSimData, displacementFromSimData2, s);
			float3 y = math.lerp(displacementFromSimData3, displacementFromSimData4, s);
			return math.lerp(x3, y, s2);
		}

		// Token: 0x06007724 RID: 30500 RVA: 0x0029DEF0 File Offset: 0x0029C0F0
		private Vector3 GetDisplacementFromSimData(int x, int z)
		{
			int z2 = x * 256 + z;
			float3 x2 = math.lerp(this.SimData[this.Spectrum0, this.Frame0, z2], this.SimData[this.Spectrum1, this.Frame0, z2], this.spectrumBlend);
			float3 y = math.lerp(this.SimData[this.Spectrum0, this.Frame1, z2], this.SimData[this.Spectrum1, this.Frame1, z2], this.spectrumBlend);
			return math.lerp(x2, y, this.frameBlend);
		}

		// Token: 0x040070B1 RID: 28849
		public const int maxSteps = 16;

		// Token: 0x040070B2 RID: 28850
		public const int maxBinarySteps = 16;

		// Token: 0x040070B3 RID: 28851
		public const float intersectionThreshold = 0.1f;

		// Token: 0x040070B4 RID: 28852
		public const float seaLevel = 0f;

		// Token: 0x040070B5 RID: 28853
		public float MaxDisplacement;

		// Token: 0x040070B6 RID: 28854
		[Unity.Collections.ReadOnly]
		public NativeList<int> Indices;

		// Token: 0x040070B7 RID: 28855
		[Unity.Collections.ReadOnly]
		public NativeArray<Ray> Rays;

		// Token: 0x040070B8 RID: 28856
		public NativeArray<float>.ReadOnly MaxDists;

		// Token: 0x040070B9 RID: 28857
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<bool> HitResults;

		// Token: 0x040070BA RID: 28858
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Vector3> HitPositions;

		// Token: 0x040070BB RID: 28859
		public float OneOverOctave0Scale;

		// Token: 0x040070BC RID: 28860
		[Unity.Collections.ReadOnly]
		[NativeDisableParallelForRestriction]
		public NativeOceanDisplacementShort3 SimData;

		// Token: 0x040070BD RID: 28861
		public int Spectrum0;

		// Token: 0x040070BE RID: 28862
		public int Spectrum1;

		// Token: 0x040070BF RID: 28863
		public int Frame0;

		// Token: 0x040070C0 RID: 28864
		public int Frame1;

		// Token: 0x040070C1 RID: 28865
		public float spectrumBlend;

		// Token: 0x040070C2 RID: 28866
		public float frameBlend;

		// Token: 0x040070C3 RID: 28867
		public global::TerrainHeightMap.HeightMapQueryStructure HeightMapQueryStructure;

		// Token: 0x040070C4 RID: 28868
		public global::TerrainTexturing.ShoreVectorQueryStructure ShoreVectorQueryStructure;

		// Token: 0x040070C5 RID: 28869
		public float distanceAttenuationFactor;

		// Token: 0x040070C6 RID: 28870
		public float depthAttenuationFactor;
	}
}
