using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace ServerOcclusionJobs
{
	// Token: 0x020014A3 RID: 5283
	public struct Algorithm
	{
		// Token: 0x06007756 RID: 30550 RVA: 0x002A0048 File Offset: 0x0029E248
		public static bool Trace(int3 from, int3 to, in GridDefinition gridDef, int blockedGridThreshold, int neighbourThreshold, bool useNeighbourThresholds)
		{
			int num = 0;
			int num2 = 0;
			int num3 = from.x;
			int num4 = from.y;
			int num5 = from.z;
			int x = to.x;
			int y = to.y;
			int z = to.z;
			int num6 = x - from.x;
			int num7 = y - from.y;
			int num8 = z - from.z;
			int num9 = Mathf.Abs(num6);
			int num10 = Mathf.Abs(num7);
			int num11 = Mathf.Abs(num8);
			int num12 = num9 << 1;
			int num13 = num10 << 1;
			int num14 = num11 << 1;
			int num15 = (num6 < 0) ? -1 : 1;
			int num16 = (num7 < 0) ? -1 : 1;
			int num17 = (num8 < 0) ? -1 : 1;
			int3 nStep = -math.int3(num15, num16, num17);
			if (num9 >= num10 && num9 >= num11)
			{
				int num18 = num13 - num9;
				int num19 = num14 - num9;
				for (int i = 0; i < num9; i++)
				{
					if (!Algorithm.AddToGridArea(new int3(num3, num4, num5), gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold) && ++num > blockedGridThreshold)
					{
						return true;
					}
					if (num18 > 0)
					{
						num4 += num16;
						num18 -= num12;
					}
					if (num19 > 0)
					{
						num5 += num17;
						num19 -= num12;
					}
					num18 += num13;
					num19 += num14;
					num3 += num15;
				}
			}
			else if (num10 >= num9 && num10 >= num11)
			{
				int num18 = num12 - num10;
				int num19 = num14 - num10;
				for (int j = 0; j < num10; j++)
				{
					if (!Algorithm.AddToGridArea(new int3(num3, num4, num5), gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold) && ++num > blockedGridThreshold)
					{
						return true;
					}
					if (num18 > 0)
					{
						num3 += num15;
						num18 -= num13;
					}
					if (num19 > 0)
					{
						num5 += num17;
						num19 -= num13;
					}
					num18 += num12;
					num19 += num14;
					num4 += num16;
				}
			}
			else
			{
				int num18 = num13 - num11;
				int num19 = num12 - num11;
				for (int k = 0; k < num11; k++)
				{
					if (!Algorithm.AddToGridArea(new int3(num3, num4, num5), gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold) && ++num > blockedGridThreshold)
					{
						return true;
					}
					if (num18 > 0)
					{
						num4 += num16;
						num18 -= num14;
					}
					if (num19 > 0)
					{
						num3 += num15;
						num19 -= num14;
					}
					num18 += num13;
					num19 += num12;
					num5 += num17;
				}
			}
			return false;
		}

		// Token: 0x06007757 RID: 30551 RVA: 0x002A0290 File Offset: 0x0029E490
		public static bool Gather(int3 from, int3 to, in GridDefinition gridDef, int blockedGridThreshold, int neighbourThreshold, bool useNeighbourThresholds, NativeList<ValueTuple<int3, Color>> cells)
		{
			int num = 0;
			int num2 = 0;
			int num3 = from.x;
			int num4 = from.y;
			int num5 = from.z;
			int x = to.x;
			int y = to.y;
			int z = to.z;
			int num6 = x - from.x;
			int num7 = y - from.y;
			int num8 = z - from.z;
			int num9 = Mathf.Abs(num6);
			int num10 = Mathf.Abs(num7);
			int num11 = Mathf.Abs(num8);
			int num12 = num9 << 1;
			int num13 = num10 << 1;
			int num14 = num11 << 1;
			int num15 = (num6 < 0) ? -1 : 1;
			int num16 = (num7 < 0) ? -1 : 1;
			int num17 = (num8 < 0) ? -1 : 1;
			int3 nStep = -math.int3(num15, num16, num17);
			if (num9 >= num10 && num9 >= num11)
			{
				int num18 = num13 - num9;
				int num19 = num14 - num9;
				for (int i = 0; i < num9; i++)
				{
					int3 @int = new int3(num3, num4, num5);
					if (!Algorithm.AddToGridArea(@int, gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold, cells))
					{
						ValueTuple<int3, Color> valueTuple = new ValueTuple<int3, Color>(@int, Color.red);
						cells.Add(valueTuple);
						if (++num > blockedGridThreshold)
						{
							return true;
						}
					}
					if (num18 > 0)
					{
						num4 += num16;
						num18 -= num12;
					}
					if (num19 > 0)
					{
						num5 += num17;
						num19 -= num12;
					}
					num18 += num13;
					num19 += num14;
					num3 += num15;
				}
			}
			else if (num10 >= num9 && num10 >= num11)
			{
				int num18 = num12 - num10;
				int num19 = num14 - num10;
				for (int j = 0; j < num10; j++)
				{
					int3 int2 = new int3(num3, num4, num5);
					if (!Algorithm.AddToGridArea(int2, gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold, cells))
					{
						ValueTuple<int3, Color> valueTuple = new ValueTuple<int3, Color>(int2, Color.red);
						cells.Add(valueTuple);
						if (++num > blockedGridThreshold)
						{
							return true;
						}
					}
					if (num18 > 0)
					{
						num3 += num15;
						num18 -= num13;
					}
					if (num19 > 0)
					{
						num5 += num17;
						num19 -= num13;
					}
					num18 += num12;
					num19 += num14;
					num4 += num16;
				}
			}
			else
			{
				int num18 = num13 - num11;
				int num19 = num12 - num11;
				for (int k = 0; k < num11; k++)
				{
					int3 int3 = new int3(num3, num4, num5);
					if (!Algorithm.AddToGridArea(int3, gridDef, nStep, ref num2, useNeighbourThresholds, neighbourThreshold, cells))
					{
						ValueTuple<int3, Color> valueTuple = new ValueTuple<int3, Color>(int3, Color.red);
						cells.Add(valueTuple);
						if (++num > blockedGridThreshold)
						{
							return true;
						}
					}
					if (num18 > 0)
					{
						num4 += num16;
						num18 -= num14;
					}
					if (num19 > 0)
					{
						num3 += num15;
						num19 -= num14;
					}
					num18 += num13;
					num19 += num12;
					num5 += num17;
				}
			}
			return false;
		}

		// Token: 0x06007758 RID: 30552 RVA: 0x002A0544 File Offset: 0x0029E744
		private static bool NeighbourBlockedOneAxis(in GridDefinition grid, int3 cell, int xDir, int yDir, int zDir)
		{
			if (xDir != 0)
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z + 1), new int3(cell.x, cell.y, cell.z + 1), new int3(cell.x + xDir, cell.y, cell.z + 1)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z - 1), new int3(cell.x, cell.y, cell.z - 1), new int3(cell.x + xDir, cell.y, cell.z - 1)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y + 1, cell.z), new int3(cell.x, cell.y + 1, cell.z), new int3(cell.x + xDir, cell.y + 1, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y - 1, cell.z), new int3(cell.x, cell.y - 1, cell.z), new int3(cell.x + xDir, cell.y - 1, cell.z)))
				{
					return false;
				}
			}
			else if (yDir != 0)
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - 1, cell.y - yDir, cell.z), new int3(cell.x - 1, cell.y, cell.z), new int3(cell.x - 1, cell.y + yDir, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x + 1, cell.y - yDir, cell.z), new int3(cell.x + 1, cell.y, cell.z), new int3(cell.x + 1, cell.y + yDir, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - yDir, cell.z - 1), new int3(cell.x, cell.y, cell.z - 1), new int3(cell.x, cell.y + yDir, cell.z - 1)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - yDir, cell.z + 1), new int3(cell.x, cell.y, cell.z + 1), new int3(cell.x, cell.y + yDir, cell.z + 1)))
				{
					return false;
				}
			}
			else
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - 1, cell.y, cell.z - zDir), new int3(cell.x - 1, cell.y, cell.z), new int3(cell.x - 1, cell.y, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x + 1, cell.y, cell.z - zDir), new int3(cell.x + 1, cell.y, cell.z), new int3(cell.x + 1, cell.y, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - 1, cell.z - zDir), new int3(cell.x, cell.y - 1, cell.z), new int3(cell.x, cell.y - 1, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y + 1, cell.z - zDir), new int3(cell.x, cell.y + 1, cell.z), new int3(cell.x, cell.y + 1, cell.z + zDir)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06007759 RID: 30553 RVA: 0x002A0998 File Offset: 0x0029EB98
		private static bool NeighbourBlockedTwoAxis(in GridDefinition grid, int3 cell, int xDir, int yDir, int zDir)
		{
			if (xDir != 0 && zDir != 0)
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z), new int3(cell.x - xDir, cell.y, cell.z + zDir), new int3(cell.x, cell.y, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y + 1, cell.z - zDir), new int3(cell.x, cell.y + 1, cell.z), new int3(cell.x + xDir, cell.y + 1, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y, cell.z - zDir), new int3(cell.x + xDir, cell.y, cell.z - zDir), new int3(cell.x + xDir, cell.y, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y - 1, cell.z - zDir), new int3(cell.x, cell.y - 1, cell.z), new int3(cell.x + xDir, cell.y - 1, cell.z + zDir)))
				{
					return false;
				}
			}
			else if (xDir != 0 && yDir != 0)
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z), new int3(cell.x - xDir, cell.y + yDir, cell.z), new int3(cell.x, cell.y + yDir, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y - yDir, cell.z + 1), new int3(cell.x, cell.y, cell.z + 1), new int3(cell.x + xDir, cell.y + yDir, cell.z + 1)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - yDir, cell.z), new int3(cell.x + xDir, cell.y - yDir, cell.z), new int3(cell.x + xDir, cell.y, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y - yDir, cell.z - 1), new int3(cell.x, cell.y, cell.z - 1), new int3(cell.x + xDir, cell.y + yDir, cell.z - 1)))
				{
					return false;
				}
			}
			else
			{
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y, cell.z - zDir), new int3(cell.x, cell.y + yDir, cell.z - zDir), new int3(cell.x, cell.y + yDir, cell.z)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x + 1, cell.y - yDir, cell.z - zDir), new int3(cell.x + 1, cell.y, cell.z), new int3(cell.x + 1, cell.y + yDir, cell.z - zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - yDir, cell.z), new int3(cell.x, cell.y - yDir, cell.z + zDir), new int3(cell.x, cell.y, cell.z + zDir)))
				{
					return false;
				}
				if (!Algorithm.AreBlocked(grid, new int3(cell.x - 1, cell.y - yDir, cell.z - zDir), new int3(cell.x - 1, cell.y, cell.z), new int3(cell.x - 1, cell.y + yDir, cell.z - zDir)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600775A RID: 30554 RVA: 0x002A0E10 File Offset: 0x0029F010
		private static bool NeighbourBlockedThreeAxis(in GridDefinition grid, int3 cell, int xDir, int yDir, int zDir)
		{
			return Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z), new int3(cell.x - xDir, cell.y, cell.z + zDir), new int3(cell.x, cell.y, cell.z + zDir)) && Algorithm.AreBlocked(grid, new int3(cell.x, cell.y, cell.z - zDir), new int3(cell.x + xDir, cell.y, cell.z - zDir), new int3(cell.x + xDir, cell.y, cell.z)) && Algorithm.AreBlocked(grid, new int3(cell.x - xDir, cell.y, cell.z - zDir), new int3(cell.x - xDir, cell.y + yDir, cell.z - zDir), new int3(cell.x, cell.y + yDir, cell.z)) && Algorithm.AreBlocked(grid, new int3(cell.x, cell.y - yDir, cell.z), new int3(cell.x + xDir, cell.y - yDir, cell.z + zDir), new int3(cell.x + xDir, cell.y, cell.z + zDir));
		}

		// Token: 0x0600775B RID: 30555 RVA: 0x002A0F8C File Offset: 0x0029F18C
		private static bool AreBlocked(in GridDefinition grid, int3 p1, int3 p2, int3 p3)
		{
			GridDefinition gridDefinition = grid;
			if (gridDefinition.IsValidSubGrid(p1))
			{
				gridDefinition = grid;
				if (gridDefinition.IsBlocked(p1))
				{
					return true;
				}
			}
			gridDefinition = grid;
			if (gridDefinition.IsValidSubGrid(p2))
			{
				gridDefinition = grid;
				if (gridDefinition.IsBlocked(p2))
				{
					return true;
				}
			}
			gridDefinition = grid;
			if (gridDefinition.IsValidSubGrid(p3))
			{
				gridDefinition = grid;
				if (gridDefinition.IsBlocked(p3))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600775C RID: 30556 RVA: 0x002A1008 File Offset: 0x0029F208
		private static bool AddNeighbours(int3 cell, in GridDefinition grid, int3 nStep)
		{
			switch (((nStep.x != 0) ? 1 : 0) + ((nStep.y != 0) ? 1 : 0) + ((nStep.z != 0) ? 1 : 0))
			{
			case 1:
				return !Algorithm.NeighbourBlockedOneAxis(grid, cell, -nStep.x, -nStep.y, -nStep.z);
			case 2:
				return !Algorithm.NeighbourBlockedTwoAxis(grid, cell, -nStep.x, -nStep.y, -nStep.z);
			case 3:
				return !Algorithm.NeighbourBlockedThreeAxis(grid, cell, -nStep.x, -nStep.y, -nStep.z);
			default:
				return true;
			}
		}

		// Token: 0x0600775D RID: 30557 RVA: 0x002A10B4 File Offset: 0x0029F2B4
		private static bool AddToGridArea(int3 cell, in GridDefinition grid, int3 nStep, ref int neighboursChecked, bool useNeighbourThresholds, int neighbourThreshold)
		{
			GridDefinition gridDefinition = grid;
			if (!gridDefinition.IsBlocked(cell))
			{
				return true;
			}
			if (useNeighbourThresholds)
			{
				int num = neighboursChecked + 1;
				neighboursChecked = num;
				if (num > neighbourThreshold)
				{
					return false;
				}
			}
			return Algorithm.AddNeighbours(cell, grid, nStep);
		}

		// Token: 0x0600775E RID: 30558 RVA: 0x002A10F0 File Offset: 0x0029F2F0
		private static bool AddToGridArea(int3 cell, in GridDefinition grid, int3 nStep, ref int neighboursChecked, bool useNeighbourThresholds, int neighbourThreshold, NativeList<ValueTuple<int3, Color>> cells)
		{
			GridDefinition gridDefinition = grid;
			if (!gridDefinition.IsBlocked(cell))
			{
				ValueTuple<int3, Color> valueTuple = new ValueTuple<int3, Color>(cell, Color.green);
				cells.Add(valueTuple);
				return true;
			}
			if (useNeighbourThresholds)
			{
				int num = neighboursChecked + 1;
				neighboursChecked = num;
				if (num > neighbourThreshold)
				{
					return false;
				}
			}
			if (Algorithm.AddNeighbours(cell, grid, nStep))
			{
				ValueTuple<int3, Color> valueTuple = new ValueTuple<int3, Color>(cell, Color.yellow);
				cells.Add(valueTuple);
				return true;
			}
			return false;
		}
	}
}
