using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000439 RID: 1081
public static class TutorialIslandSpawner
{
	// Token: 0x060037DC RID: 14300 RVA: 0x0015F2B4 File Offset: 0x0015D4B4
	public static void GetEdgeSpawnPoints(List<Vector3> positions, Vector3 start, Vector3 bounds, Vector3 cellSize, int loopCount, out Bounds worldBoundsMinusTutorialIslands)
	{
		positions.Clear();
		for (int i = 0; i < loopCount; i++)
		{
			global::TutorialIslandSpawner.GetEdgeSpawnPoints(positions, start, bounds, cellSize, i);
		}
		worldBoundsMinusTutorialIslands = new Bounds(start + bounds / 2f, bounds - cellSize * 2f * (float)loopCount);
		worldBoundsMinusTutorialIslands.size = new Vector3(worldBoundsMinusTutorialIslands.size.x, 1000f, worldBoundsMinusTutorialIslands.size.z);
	}

	// Token: 0x060037DD RID: 14301 RVA: 0x0015F340 File Offset: 0x0015D540
	private static void GetEdgeSpawnPoints(List<Vector3> points, Vector3 start, Vector3 bounds, Vector3 cellSize, int curLoop)
	{
		bounds -= cellSize * 2f * (float)curLoop;
		start += cellSize * (float)curLoop;
		Vector3 vector = start + bounds - cellSize / 2f;
		float num = bounds.x / cellSize.x;
		int num2 = (int)(bounds.z / cellSize.z) - 1;
		Vector3 vector2 = start + cellSize / 2f;
		vector2 = start + cellSize / 2f + new Vector3(0f, 0f, cellSize.z);
		for (int i = 1; i < num2 - 1; i++)
		{
			points.Add(vector2);
			points.Add(new Vector3(vector.x, 0f, vector2.z));
			vector2 += new Vector3(0f, 0f, cellSize.z);
		}
	}
}
