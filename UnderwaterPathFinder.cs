using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000537 RID: 1335
public class UnderwaterPathFinder : global::BasePathFinder
{
	// Token: 0x06003D58 RID: 15704 RVA: 0x0017632C File Offset: 0x0017452C
	public void Init(global::BaseEntity npc)
	{
		this.npc = npc;
	}

	// Token: 0x06003D59 RID: 15705 RVA: 0x00176338 File Offset: 0x00174538
	public override Vector3 GetBestRoamPosition(global::BaseNavigator navigator, Vector3 anchorPos, Vector3 fallbackPos, float minRange, float maxRange)
	{
		List<Vector3> list = Pool.Get<List<Vector3>>();
		ValueTuple<float, float> waterAndTerrainSurface = global::WaterLevel.GetWaterAndTerrainSurface(navigator.transform.position, false, false, null);
		float item = waterAndTerrainSurface.Item1;
		float item2 = waterAndTerrainSurface.Item2;
		for (int i = 0; i < 8; i++)
		{
			Vector3 pointOnCircle = global::BasePathFinder.GetPointOnCircle(fallbackPos, UnityEngine.Random.Range(1f, navigator.MaxRoamDistanceFromHome), UnityEngine.Random.Range(0f, 359f));
			pointOnCircle.y += UnityEngine.Random.Range(-2f, 2f);
			pointOnCircle.y = Mathf.Clamp(pointOnCircle.y, item2, item);
			list.Add(pointOnCircle);
		}
		float num = -1f;
		int num2 = -1;
		for (int j = 0; j < list.Count; j++)
		{
			Vector3 vector = list[j];
			if (this.npc.IsVisible(vector, float.PositiveInfinity))
			{
				float num3 = 0f;
				Vector3 rhs = Vector3Ex.Direction2D(vector, navigator.transform.position);
				float value = Vector3.Dot(navigator.transform.forward, rhs);
				num3 += Mathf.InverseLerp(0.25f, 0.8f, value) * 5f;
				float value2 = Mathf.Abs(vector.y - navigator.transform.position.y);
				num3 += 1f - Mathf.InverseLerp(1f, 3f, value2) * 5f;
				if (num3 > num || num2 == -1)
				{
					num = num3;
					num2 = j;
				}
			}
		}
		Vector3 result = list[num2];
		Pool.FreeUnmanaged<Vector3>(ref list);
		return result;
	}

	// Token: 0x06003D5A RID: 15706 RVA: 0x001764CC File Offset: 0x001746CC
	public override bool GetBestFleePosition(global::BaseNavigator navigator, global::AIBrainSenses senses, global::BaseEntity fleeFrom, Vector3 fallbackPos, float minRange, float maxRange, out Vector3 result)
	{
		if (fleeFrom == null)
		{
			result = navigator.transform.position;
			return false;
		}
		Vector3 a = Vector3Ex.Direction2D(navigator.transform.position, fleeFrom.transform.position);
		result = navigator.transform.position + a * UnityEngine.Random.Range(minRange, maxRange);
		return true;
	}

	// Token: 0x04002858 RID: 10328
	private global::BaseEntity npc;
}
