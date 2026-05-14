using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000917 RID: 2327
[BurstCompile]
public struct BoxBlurCylinderJob : IJob
{
	// Token: 0x06004D41 RID: 19777 RVA: 0x001C09E8 File Offset: 0x001BEBE8
	public void Execute()
	{
		float3 rhs = math.float3(this.R);
		float3 @float = math.min(this.P0, this.P1) - rhs;
		float3 float2 = math.max(this.P0, this.P1) + rhs;
		float3 float3 = this.P1 - this.P0;
		float v = math.dot(float3, float3);
		float r = this.R * this.R;
		for (float num = @float.x; num <= float2.x; num += 1f)
		{
			for (float num2 = @float.y; num2 <= float2.y; num2 += 1f)
			{
				for (float num3 = @float.z; num3 <= float2.z; num3 += 1f)
				{
					float3 float4 = math.float3(num, num2, num3);
					int3 @int = math.int3(float4);
					if (this.Grid.InBoundsNotTouching(@int) && global::SculptMathUtil.InFlatEndedCapsule(this.P0, float3, v, r, float4))
					{
						float num4 = 0f;
						int num5 = 0;
						for (int i = -1; i <= 1; i++)
						{
							for (int j = -1; j <= 1; j++)
							{
								for (int k = -1; k <= 1; k++)
								{
									if (i != 0 || j != 0 || k != 0)
									{
										int3 int2 = @int + new int3(i, j, k);
										if (this.Grid.InBounds(int2))
										{
											num4 += this.Grid.Sample(int2);
											num5++;
										}
									}
								}
							}
						}
						this.Grid[@int] = (num4 / (float)num5 > 0.5f);
					}
				}
			}
		}
	}

	// Token: 0x04003A7C RID: 14972
	public Facepunch.MarchingCubes.Point3DGrid Grid;

	// Token: 0x04003A7D RID: 14973
	public float3 P0;

	// Token: 0x04003A7E RID: 14974
	public float3 P1;

	// Token: 0x04003A7F RID: 14975
	public float R;
}
