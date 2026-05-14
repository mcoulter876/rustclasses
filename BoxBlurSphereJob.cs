using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000918 RID: 2328
[BurstCompile]
internal struct BoxBlurSphereJob : IJob
{
	// Token: 0x06004D42 RID: 19778 RVA: 0x001C0BA4 File Offset: 0x001BEDA4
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
						float num2 = 0f;
						int num3 = 0;
						for (int l = -1; l <= 1; l++)
						{
							for (int m = -1; m <= 1; m++)
							{
								for (int n = -1; n <= 1; n++)
								{
									if (l != 0 || m != 0 || n != 0)
									{
										int3 int2 = @int + new int3(l, m, n);
										if (this.Grid.InBounds(int2))
										{
											num2 += this.Grid.Sample(int2);
											num3++;
										}
									}
								}
							}
						}
						this.Grid[@int] = (num2 / (float)num3 > 0.5f);
					}
				}
			}
		}
	}

	// Token: 0x04003A80 RID: 14976
	public Facepunch.MarchingCubes.Point3DGrid Grid;

	// Token: 0x04003A81 RID: 14977
	public int3 Origin;

	// Token: 0x04003A82 RID: 14978
	public int R;
}
