using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000919 RID: 2329
[BurstCompile]
public struct CarveAndBlurCylinderJob : IJob
{
	// Token: 0x06004D43 RID: 19779 RVA: 0x001C0CFC File Offset: 0x001BEEFC
	public void Execute()
	{
		float3 rhs = math.float3(this.R);
		float3 @float = math.min(this.P0, this.P1) - rhs;
		float3 float2 = math.max(this.P0, this.P1) + rhs;
		float3 float3 = this.P1 - this.P0;
		float v = math.dot(float3, float3);
		float num = this.R * this.R;
		NativeList<int3> nativeList = new NativeList<int3>((int)num, Allocator.Temp);
		for (float num2 = @float.x; num2 <= float2.x; num2 += 1f)
		{
			for (float num3 = @float.y; num3 <= float2.y; num3 += 1f)
			{
				for (float num4 = @float.z; num4 <= float2.z; num4 += 1f)
				{
					float3 float4 = math.float3(num2, num3, num4);
					int3 p = math.int3(float4);
					if (this.Grid.InBounds(p) && global::SculptMathUtil.InFlatEndedCapsule(this.P0, float3, v, num, float4))
					{
						this.Grid[p] = false;
						nativeList.Add(p);
					}
				}
			}
		}
		NativeArray<int3> nativeArray = nativeList.AsArray();
		int length = nativeList.Length;
		for (int i = 0; i < length; i++)
		{
			int3 @int = nativeArray[i];
			if (this.Grid.InBoundsNotTouching(@int))
			{
				float num5 = 0f;
				int num6 = 0;
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						for (int l = -1; l <= 1; l++)
						{
							if (j != 0 || k != 0 || l != 0)
							{
								int3 int2 = @int + new int3(j, k, l);
								if (this.Grid.InBounds(int2))
								{
									num5 += this.Grid.Sample(int2);
									num6++;
								}
							}
						}
					}
				}
				this.Grid[@int] = (num5 / (float)num6 > 0.5f);
			}
		}
	}

	// Token: 0x04003A83 RID: 14979
	public Facepunch.MarchingCubes.Point3DGrid Grid;

	// Token: 0x04003A84 RID: 14980
	public float3 P0;

	// Token: 0x04003A85 RID: 14981
	public float3 P1;

	// Token: 0x04003A86 RID: 14982
	public float R;
}
