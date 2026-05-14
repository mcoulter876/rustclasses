using System;
using UnityEngine;

// Token: 0x02000B4B RID: 2891
public static class FloodedSpawnHandler
{
	// Token: 0x06005718 RID: 22296 RVA: 0x001EE808 File Offset: 0x001ECA08
	public static bool GetSpawnPoint(global::BasePlayer.SpawnPoint spawnPoint, float searchHeight)
	{
		global::SpawnHandler instance = SingletonComponent<global::SpawnHandler>.Instance;
		if (global::TerrainMeta.HeightMap == null || instance == null)
		{
			return false;
		}
		LayerMask placementMask = instance.PlacementMask;
		LayerMask placementCheckMask = instance.PlacementCheckMask;
		float placementCheckHeight = instance.PlacementCheckHeight;
		LayerMask radiusCheckMask = instance.RadiusCheckMask;
		float radiusCheckDistance = instance.RadiusCheckDistance;
		int i = 0;
		while (i < 10)
		{
			Vector3 vector = global::FloodedSpawnHandler.FindSpawnPoint(searchHeight);
			RaycastHit raycastHit;
			if (placementCheckMask == 0 || !Physics.Raycast(vector + Vector3.up * placementCheckHeight, Vector3.down, out raycastHit, placementCheckHeight, placementCheckMask))
			{
				goto IL_B4;
			}
			if ((1 << raycastHit.transform.gameObject.layer & placementMask) != 0)
			{
				vector.y = raycastHit.point.y;
				goto IL_B4;
			}
			IL_FD:
			i++;
			continue;
			IL_B4:
			if (radiusCheckMask == 0 || !Physics.CheckSphere(vector, radiusCheckDistance, radiusCheckMask))
			{
				spawnPoint.pos = vector;
				spawnPoint.rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
				return true;
			}
			goto IL_FD;
		}
		return false;
	}

	// Token: 0x06005719 RID: 22297 RVA: 0x001EE924 File Offset: 0x001ECB24
	private static Vector3 FindSpawnPoint(float searchHeight)
	{
		Vector3 b = (global::TerrainMeta.Size / 2f).WithY(0f);
		float magnitude = b.magnitude;
		float distance = magnitude / 50f;
		float num = global::FloodedSpawnHandler.RandomAngle();
		float num2 = num + 3.1415927f;
		Vector3 vector = global::TerrainMeta.Position + b + global::FloodedSpawnHandler.Step(num, magnitude);
		for (int i = 0; i < 50; i++)
		{
			float num3 = float.MinValue;
			Vector3 v = Vector3.zero;
			float num4 = 0f;
			foreach (int num5 in global::FloodedSpawnHandler.SpreadSteps)
			{
				float num6 = num2 + (float)num5 * 0.17453292f;
				Vector3 vector2 = vector + global::FloodedSpawnHandler.Step(num6, distance);
				float height = global::TerrainMeta.HeightMap.GetHeight(vector2);
				if (height > num3)
				{
					num3 = height;
					v = vector2;
					num4 = num6;
				}
			}
			vector = v.WithY(num3);
			num2 = (num2 + num4) / 2f;
			if (num3 >= searchHeight)
			{
				break;
			}
		}
		return vector;
	}

	// Token: 0x0600571A RID: 22298 RVA: 0x001EEA30 File Offset: 0x001ECC30
	private static Vector3 Step(float angle, float distance)
	{
		return new Vector3(distance * Mathf.Cos(angle), 0f, distance * -Mathf.Sin(angle));
	}

	// Token: 0x0600571B RID: 22299 RVA: 0x001EEA50 File Offset: 0x001ECC50
	private static float RandomAngle()
	{
		return UnityEngine.Random.value * 6.2831855f;
	}

	// Token: 0x0400453B RID: 17723
	private static readonly int[] SpreadSteps = new int[]
	{
		0,
		1,
		-1,
		2,
		-2,
		3,
		-3
	};
}
