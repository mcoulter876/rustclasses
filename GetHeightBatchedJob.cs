using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Rust.Water5
{
	// Token: 0x0200180B RID: 6155
	[BurstCompile]
	internal struct GetHeightBatchedJob : IJob, IJobParallelFor
	{
		// Token: 0x06008EEF RID: 36591 RVA: 0x0032C904 File Offset: 0x0032AB04
		public void Execute()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this.Positions[i] = this.GetHeightRaw(this.Positions[i].xyz);
			}
		}

		// Token: 0x06008EF0 RID: 36592 RVA: 0x0032C950 File Offset: 0x0032AB50
		public void Execute(int index)
		{
			this.Positions[index] = this.GetHeightRaw(this.Positions[index].xyz);
		}

		// Token: 0x06008EF1 RID: 36593 RVA: 0x0032C988 File Offset: 0x0032AB88
		private float GetHeightRaw(float3 position)
		{
			float3 rhs = float3.zero;
			rhs = this.GetDisplacement(position);
			rhs = this.GetDisplacement(position - rhs);
			rhs = this.GetDisplacement(position - rhs);
			return this.GetDisplacement(position - rhs).y;
		}

		// Token: 0x06008EF2 RID: 36594 RVA: 0x0032C9E0 File Offset: 0x0032ABE0
		private Vector3 GetDisplacement(float3 position)
		{
			float normX = position.x * this.OneOverOctave0Scale;
			float normZ = position.z * this.OneOverOctave0Scale;
			return this.GetDisplacement(normX, normZ);
		}

		// Token: 0x06008EF3 RID: 36595 RVA: 0x0032CA18 File Offset: 0x0032AC18
		private float3 GetDisplacement(float normX, float normZ)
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
			float3 displacementFromSimData = this.GetDisplacementFromSimData(x, z);
			float3 displacementFromSimData2 = this.GetDisplacementFromSimData(x2, z);
			float3 displacementFromSimData3 = this.GetDisplacementFromSimData(x, z2);
			float3 displacementFromSimData4 = this.GetDisplacementFromSimData(x2, z2);
			float3 x3 = math.lerp(displacementFromSimData, displacementFromSimData2, s);
			float3 y = math.lerp(displacementFromSimData3, displacementFromSimData4, s);
			return math.lerp(x3, y, s2);
		}

		// Token: 0x06008EF4 RID: 36596 RVA: 0x0032CB0C File Offset: 0x0032AD0C
		private float3 GetDisplacementFromSimData(int x, int z)
		{
			int z2 = x * 256 + z;
			float3 x2 = math.lerp(this.SimData[this.Spectrum0, this.Frame0, z2], this.SimData[this.Spectrum1, this.Frame0, z2], this.spectrumBlend);
			float3 y = math.lerp(this.SimData[this.Spectrum0, this.Frame1, z2], this.SimData[this.Spectrum1, this.Frame1, z2], this.spectrumBlend);
			return math.lerp(x2, y, this.frameBlend);
		}

		// Token: 0x0400888E RID: 34958
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> Positions;

		// Token: 0x0400888F RID: 34959
		public int Count;

		// Token: 0x04008890 RID: 34960
		public float OneOverOctave0Scale;

		// Token: 0x04008891 RID: 34961
		public NativeOceanDisplacementShort3.ReadOnly SimData;

		// Token: 0x04008892 RID: 34962
		public int Spectrum0;

		// Token: 0x04008893 RID: 34963
		public int Spectrum1;

		// Token: 0x04008894 RID: 34964
		public int Frame0;

		// Token: 0x04008895 RID: 34965
		public int Frame1;

		// Token: 0x04008896 RID: 34966
		public float spectrumBlend;

		// Token: 0x04008897 RID: 34967
		public float frameBlend;
	}
}
