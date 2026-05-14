using System;
using Facepunch.MarchingCubes;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000916 RID: 2326
[BurstCompile]
internal struct BoxBlur3DJob : IJobFor
{
	// Token: 0x06004D40 RID: 19776 RVA: 0x001C08F8 File Offset: 0x001BEAF8
	public void Execute(int index)
	{
		int3 @int = new int3(index % this.Width, index % this.WidthHeight / this.Width, index / this.WidthHeight);
		bool flag = this.InputGrid[index];
		if (!this.InputGrid.InBoundsNotTouching(@int))
		{
			this.OutputGrid.Set(index, false);
			return;
		}
		float num = 0f;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (i != 0 || j != 0 || k != 0)
					{
						num += this.InputGrid.Sample(@int + new int3(i, j, k));
					}
				}
			}
		}
		bool flag2 = num / 26f >= (flag ? 0.33f : 0.66f);
		if (flag2 != flag)
		{
			flag2 = (flag2 || flag2);
		}
		this.OutputGrid.Set(index, flag2);
	}

	// Token: 0x04003A78 RID: 14968
	[Unity.Collections.ReadOnly]
	public Facepunch.MarchingCubes.Point3DGrid InputGrid;

	// Token: 0x04003A79 RID: 14969
	public NativeBitArray OutputGrid;

	// Token: 0x04003A7A RID: 14970
	public int Width;

	// Token: 0x04003A7B RID: 14971
	public int WidthHeight;
}
