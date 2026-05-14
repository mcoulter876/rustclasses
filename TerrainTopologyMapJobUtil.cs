using System;
using Unity.Collections;

namespace TerrainTopologyMapJobs
{
	// Token: 0x02001491 RID: 5265
	public static class TerrainTopologyMapJobUtil
	{
		// Token: 0x0600773E RID: 30526 RVA: 0x0029F374 File Offset: 0x0029D574
		public static int GetTopologyRadius(NativeArray<int>.ReadOnly src, int res, float terrainOneOverSizeX, float radius, float normX, float normZ)
		{
			float num = terrainOneOverSizeX * radius;
			int x_mid = TerrainTopologyMapJobUtil.Index(normX, res);
			int z_mid = TerrainTopologyMapJobUtil.Index(normZ, res);
			int x_min = TerrainTopologyMapJobUtil.Index(normX - num, res);
			int x_max = TerrainTopologyMapJobUtil.Index(normX + num, res);
			int z_min = TerrainTopologyMapJobUtil.Index(normZ - num, res);
			int z_max = TerrainTopologyMapJobUtil.Index(normZ + num, res);
			return TerrainTopologyMapJobUtil.GetTopologyRadius(src, res, radius, x_min, x_mid, x_max, z_min, z_mid, z_max);
		}

		// Token: 0x0600773F RID: 30527 RVA: 0x0029F3D8 File Offset: 0x0029D5D8
		private static int Index(float normalized, int res)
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

		// Token: 0x06007740 RID: 30528 RVA: 0x0029F3FC File Offset: 0x0029D5FC
		internal static int GetTopologyRadius(NativeArray<int>.ReadOnly src, int res, float radius, int x_min, int x_mid, int x_max, int z_min, int z_mid, int z_max)
		{
			int num = 0;
			float num2 = radius * radius;
			for (int i = z_min; i <= z_max; i++)
			{
				int num3 = i - z_mid;
				int num4 = num3 * num3;
				for (int j = x_min; j <= x_max; j++)
				{
					int num5 = j - x_mid;
					if ((float)(num5 * num5 + num4) <= num2)
					{
						num |= src[i * res + j];
					}
				}
			}
			return num;
		}
	}
}
