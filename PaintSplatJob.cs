using System;
using System.Runtime.CompilerServices;
using TerrainTopologyMapJobs;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GenerateErosionJobs
{
	// Token: 0x0200147E RID: 5246
	[BurstCompile(FloatMode = FloatMode.Deterministic)]
	internal struct PaintSplatJob : IJobFor
	{
		// Token: 0x06007725 RID: 30501 RVA: 0x0029DFA4 File Offset: 0x0029C1A4
		public void Execute(int index)
		{
			int num = index % this.HeightMapRes;
			int num2 = index / this.HeightMapRes;
			float num3 = ((float)num - 0.5f) / (float)this.HeightMapRes;
			float num4 = ((float)num2 - 0.5f) / (float)this.HeightMapRes;
			if ((TerrainTopologyMapJobs.TerrainTopologyMapJobUtil.GetTopologyRadius(this.TopologyMap, this.TopologyMapRes, this.TerrainOneOverSizeX, 0f, num3, num4) & 739728) != 0)
			{
				return;
			}
			if ((TerrainTopologyMapJobs.TerrainTopologyMapJobUtil.GetTopologyRadius(this.TopologyMap, this.TopologyMapRes, this.TerrainOneOverSizeX, 8f, num3, num4) & 2) != 0)
			{
				return;
			}
			if (this.AngleMapDeg[num2 * this.HeightMapRes + num] < 3f)
			{
				return;
			}
			float num6;
			float num5 = PaintSplatJob.ConcavityFactor(this.HeightMapDelta, this.HeightMapRes, num, num2, out num6);
			if (num5 < 3.5762787E-07f)
			{
				return;
			}
			int x = PaintSplatJob.<Execute>g__Index|10_0(num3, this.SplatMapRes);
			int z = PaintSplatJob.<Execute>g__Index|10_0(num4, this.SplatMapRes);
			float splat = PaintSplatJob.GetSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, num3, num4, 2);
			float splat2 = PaintSplatJob.GetSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, num3, num4, 4);
			if (splat > 0.25f || splat2 > 0.25f)
			{
				num5 = math.saturate(num5 * 3f);
				num6 = math.pow(num6, 2f);
				PaintSplatJob.AddSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, x, z, 64, math.pow(num5, 0.8f) * num6);
				PaintSplatJob.AddSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, x, z, 128, math.pow(num5, 1.5f) * num6);
				return;
			}
			num5 = math.saturate(num5 * 3f);
			PaintSplatJob.AddSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, x, z, 1, math.pow(num5, 4f) * math.pow(num6, 1.5f));
			num6 = math.pow(num6, 2f);
			PaintSplatJob.AddSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, x, z, 64, math.pow(num5, 0.8f) * num6);
			PaintSplatJob.AddSplat(this.SplatMap, this.SplatMapRes, this.SplatNum, this.SplatType2Index, x, z, 128, math.pow(num5, 1.4f) * num6);
		}

		// Token: 0x06007726 RID: 30502 RVA: 0x0029E224 File Offset: 0x0029C424
		private static void AddSplat(NativeArray<byte> src, int res, int splatNum, NativeHashMap<int, int>.ReadOnly type2Index, int x, int z, int id, float d)
		{
			float splat = PaintSplatJob.GetSplat(src, res, splatNum, type2Index, x, z, id);
			float num = math.saturate(splat + d);
			int num2 = type2Index[id];
			if (splat >= 1f)
			{
				return;
			}
			float num3 = (1f - num) / (1f - splat);
			for (int i = 0; i < splatNum; i++)
			{
				if (i == num2)
				{
					src[(i * res + z) * res + x] = BitUtility.Float2Byte(num);
				}
				else
				{
					src[(i * res + z) * res + x] = BitUtility.Float2Byte(num3 * BitUtility.Byte2Float((int)src[(i * res + z) * res + x]));
				}
			}
		}

		// Token: 0x06007727 RID: 30503 RVA: 0x0029E2D0 File Offset: 0x0029C4D0
		private static float GetSplat(NativeArray<byte> src, int res, int splatNum, NativeHashMap<int, int>.ReadOnly type2Index, float xn, float zn, int mask)
		{
			int num = res - 1;
			float num2 = xn * (float)num;
			float num3 = zn * (float)num;
			int num4 = Mathf.Clamp((int)num2, 0, num);
			int num5 = Mathf.Clamp((int)num3, 0, num);
			int x = Mathf.Min(num4 + 1, num);
			int z = Mathf.Min(num5 + 1, num);
			float a = Mathf.Lerp(PaintSplatJob.GetSplat(src, res, splatNum, type2Index, num4, num5, mask), PaintSplatJob.GetSplat(src, res, splatNum, type2Index, x, num5, mask), num2 - (float)num4);
			float b = Mathf.Lerp(PaintSplatJob.GetSplat(src, res, splatNum, type2Index, num4, z, mask), PaintSplatJob.GetSplat(src, res, splatNum, type2Index, x, z, mask), num2 - (float)num4);
			return Mathf.Lerp(a, b, num3 - (float)num5);
		}

		// Token: 0x06007728 RID: 30504 RVA: 0x0029E374 File Offset: 0x0029C574
		private static float GetSplat(NativeArray<byte> src, int res, int splatNum, NativeHashMap<int, int>.ReadOnly type2Index, int x, int z, int mask)
		{
			if (Mathf.IsPowerOfTwo(mask))
			{
				return BitUtility.Byte2Float((int)src[(type2Index[mask] * res + z) * res + x]);
			}
			int num = 0;
			for (int i = 0; i < splatNum; i++)
			{
				if ((TerrainSplat.IndexToType(i) & mask) != 0)
				{
					num += (int)src[(i * res + z) * res + x];
				}
			}
			return Mathf.Clamp01(BitUtility.Byte2Float(num));
		}

		// Token: 0x06007729 RID: 30505 RVA: 0x0029E3E4 File Offset: 0x0029C5E4
		private static float ConcavityFactor(NativeArray<float>.ReadOnly data, int res, int x, int z, out float grad)
		{
			int num = x - 1;
			int num2 = x + 1;
			int num3 = z - 1;
			int num4 = z + 1;
			float num5 = data[z * res + x];
			float num6 = data[z * res + num];
			float num7 = data[z * res + num2];
			float num8 = data[num4 * res + x];
			float num9 = data[num3 * res + x];
			float num10 = num6 + num7 + num8 + num9;
			float num11 = data[num3 * res + num] + data[num3 * res + num2] + data[num4 * res + num] + data[num4 * res + num2];
			float num12 = num7 - num6;
			float num13 = num8 - num9;
			grad = math.sqrt(num12 * num12 + num13 * num13);
			return math.max(num10 / 4f + num11 / 4f - num5, 0f);
		}

		// Token: 0x0600772A RID: 30506 RVA: 0x0029E4C4 File Offset: 0x0029C6C4
		[CompilerGenerated]
		internal static int <Execute>g__Index|10_0(float normalized, int res)
		{
			int num = (int)(normalized * (float)res);
			if (num < 0)
			{
				return 0;
			}
			if (num <= res - 1)
			{
				return num;
			}
			return res - 1;
		}

		// Token: 0x040070C7 RID: 28871
		[NativeDisableParallelForRestriction]
		public NativeArray<float>.ReadOnly HeightMapDelta;

		// Token: 0x040070C8 RID: 28872
		public int HeightMapRes;

		// Token: 0x040070C9 RID: 28873
		[NativeDisableParallelForRestriction]
		public NativeArray<float>.ReadOnly AngleMapDeg;

		// Token: 0x040070CA RID: 28874
		[NativeDisableParallelForRestriction]
		public NativeArray<int>.ReadOnly TopologyMap;

		// Token: 0x040070CB RID: 28875
		public int TopologyMapRes;

		// Token: 0x040070CC RID: 28876
		[NativeDisableParallelForRestriction]
		public NativeArray<byte> SplatMap;

		// Token: 0x040070CD RID: 28877
		public int SplatMapRes;

		// Token: 0x040070CE RID: 28878
		public int SplatNum;

		// Token: 0x040070CF RID: 28879
		[NativeDisableParallelForRestriction]
		public NativeHashMap<int, int>.ReadOnly SplatType2Index;

		// Token: 0x040070D0 RID: 28880
		public float TerrainOneOverSizeX;
	}
}
