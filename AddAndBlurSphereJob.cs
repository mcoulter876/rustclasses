using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000915 RID: 2325
[BurstCompile]
internal struct AddAndBlurSphereJob : IJob
{
	// Token: 0x06004D3F RID: 19775 RVA: 0x001C06F4 File Offset: 0x001BE8F4
	public void Execute()
	{
		int num = this.R * this.R;
		for (int i = -this.R; i <= this.R; i++)
		{
			for (int j = -this.R; j <= this.R; j++)
			{
				for (int k = -this.R; k <= this.R; k++)
				{
					int3 rhs = new int3(i, j, k);
					int3 @int = this.Origin + rhs;
					if (math.distancesq(@int, this.Origin) <= (float)num && this.Grid.InBoundsNotTouching(@int))
					{
						this.Grid[@int] = true;
					}
				}
			}
		}
		for (int l = -this.R; l <= this.R; l++)
		{
			for (int m = -this.R; m <= this.R; m++)
			{
				for (int n = -this.R; n <= this.R; n++)
				{
					int3 rhs2 = new int3(l, m, n);
					int3 int2 = this.Origin + rhs2;
					if (math.distancesq(int2, this.Origin) <= (float)num && this.Grid.InBoundsNotTouching(int2))
					{
						float num2 = 0f;
						int num3 = 0;
						for (int num4 = -1; num4 <= 1; num4++)
						{
							for (int num5 = -1; num5 <= 1; num5++)
							{
								for (int num6 = -1; num6 <= 1; num6++)
								{
									if (num4 != 0 || num5 != 0 || num6 != 0)
									{
										int3 int3 = int2 + new int3(num4, num5, num6);
										if (this.Grid.InBounds(int3))
										{
											num2 += this.Grid.Sample(int3);
											num3++;
										}
									}
								}
							}
						}
						this.Grid[int2] = (num2 / (float)num3 > 0.5f);
					}
				}
			}
		}
	}

	// Token: 0x04003A75 RID: 14965
	public Facepunch.MarchingCubes.Point3DGrid Grid;

	// Token: 0x04003A76 RID: 14966
	public int3 Origin;

	// Token: 0x04003A77 RID: 14967
	public int R;
}
