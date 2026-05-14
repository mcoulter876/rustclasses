using System;
using UnityEngine;

// Token: 0x02000536 RID: 1334
public class BasePathFinder
{
	// Token: 0x06003D4D RID: 15693 RVA: 0x00175E38 File Offset: 0x00174038
	public virtual Vector3 GetRandomPatrolPoint()
	{
		return Vector3.zero;
	}

	// Token: 0x06003D4E RID: 15694 RVA: 0x00175E40 File Offset: 0x00174040
	public virtual global::AIMovePoint GetBestRoamPoint(Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, float anchorClampDistance, float lookupMaxRange = 20f)
	{
		return null;
	}

	// Token: 0x06003D4F RID: 15695 RVA: 0x00175E44 File Offset: 0x00174044
	public void DebugDraw()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(this.chosenPosition, 5f);
		Gizmos.color = Color.blue;
		Vector3[] array = global::BasePathFinder.topologySamples;
		for (int i = 0; i < array.Length; i++)
		{
			Gizmos.DrawSphere(array[i], 2.5f);
		}
		Gizmos.color = color;
	}

	// Token: 0x06003D50 RID: 15696 RVA: 0x00175EA8 File Offset: 0x001740A8
	public virtual Vector3 GetRandomPositionAround(Vector3 position, float minDistFrom = 0f, float maxDistFrom = 2f)
	{
		if (maxDistFrom < 0f)
		{
			maxDistFrom = 0f;
		}
		Vector2 vector = UnityEngine.Random.insideUnitCircle * maxDistFrom;
		float x = Mathf.Clamp(Mathf.Max(Mathf.Abs(vector.x), minDistFrom), minDistFrom, maxDistFrom) * Mathf.Sign(vector.x);
		float z = Mathf.Clamp(Mathf.Max(Mathf.Abs(vector.y), minDistFrom), minDistFrom, maxDistFrom) * Mathf.Sign(vector.y);
		return position + new Vector3(x, 0f, z);
	}

	// Token: 0x06003D51 RID: 15697 RVA: 0x00175F2C File Offset: 0x0017412C
	public virtual Vector3 GetBestRoamPosition(global::BaseNavigator navigator, Vector3 anchorPos, Vector3 fallbackPos, float minRange, float maxRange)
	{
		float radius = UnityEngine.Random.Range(minRange, maxRange);
		int num = 0;
		int num2 = 0;
		float num3 = UnityEngine.Random.Range(0f, 90f);
		for (float num4 = 0f; num4 < 360f; num4 += 90f)
		{
			Vector3 pointOnCircle = global::BasePathFinder.GetPointOnCircle(anchorPos, radius, num4 + num3);
			Vector3 vector;
			if (navigator.GetNearestNavmeshPosition(pointOnCircle, out vector, 10f) && navigator.IsPositionABiomeRequirement(vector) && navigator.IsAcceptableWaterDepth(vector) && !navigator.IsPositionPreventTopology(vector))
			{
				global::BasePathFinder.topologySamples[num] = vector;
				num++;
				if (navigator.IsPositionABiomePreference(vector) && navigator.IsPositionATopologyPreference(vector))
				{
					global::BasePathFinder.preferedTopologySamples[num2] = vector;
					num2++;
				}
			}
		}
		if (num2 > 0)
		{
			this.chosenPosition = global::BasePathFinder.preferedTopologySamples[UnityEngine.Random.Range(0, num2)];
		}
		else if (num > 0)
		{
			this.chosenPosition = global::BasePathFinder.topologySamples[UnityEngine.Random.Range(0, num)];
		}
		else
		{
			this.chosenPosition = fallbackPos;
		}
		return this.chosenPosition;
	}

	// Token: 0x06003D52 RID: 15698 RVA: 0x00176030 File Offset: 0x00174230
	public virtual Vector3 GetBestRoamPositionFromAnchor(global::BaseNavigator navigator, Vector3 anchorPos, Vector3 fallbackPos, float minRange, float maxRange)
	{
		float radius = UnityEngine.Random.Range(minRange, maxRange);
		int num = 0;
		int num2 = 0;
		float num3 = UnityEngine.Random.Range(0f, 90f);
		for (float num4 = 0f; num4 < 360f; num4 += 90f)
		{
			Vector3 pointOnCircle = global::BasePathFinder.GetPointOnCircle(anchorPos, radius, num4 + num3);
			Vector3 vector;
			if (navigator.GetNearestNavmeshPosition(pointOnCircle, out vector, 10f) && navigator.IsAcceptableWaterDepth(vector))
			{
				global::BasePathFinder.topologySamples[num] = vector;
				num++;
				if (navigator.IsPositionABiomePreference(vector) && navigator.IsPositionATopologyPreference(vector))
				{
					global::BasePathFinder.preferedTopologySamples[num2] = vector;
					num2++;
				}
			}
		}
		if (UnityEngine.Random.Range(0f, 1f) <= 0.9f && num2 > 0)
		{
			this.chosenPosition = global::BasePathFinder.preferedTopologySamples[UnityEngine.Random.Range(0, num2)];
		}
		else if (num > 0)
		{
			this.chosenPosition = global::BasePathFinder.topologySamples[UnityEngine.Random.Range(0, num)];
		}
		else
		{
			this.chosenPosition = fallbackPos;
		}
		return this.chosenPosition;
	}

	// Token: 0x06003D53 RID: 15699 RVA: 0x00176138 File Offset: 0x00174338
	public virtual bool GetBestFleePosition(global::BaseNavigator navigator, global::AIBrainSenses senses, global::BaseEntity fleeFrom, Vector3 fallbackPos, float minRange, float maxRange, out Vector3 result)
	{
		if (fleeFrom == null)
		{
			result = navigator.transform.position;
			return false;
		}
		Vector3 dirFromThreat = Vector3Ex.Direction2D(navigator.transform.position, fleeFrom.transform.position);
		if (this.TestFleeDirection(navigator, dirFromThreat, 0f, minRange, maxRange, out result))
		{
			return true;
		}
		bool flag = UnityEngine.Random.Range(0, 2) == 1;
		return this.TestFleeDirection(navigator, dirFromThreat, flag ? 45f : 315f, minRange, maxRange, out result) || this.TestFleeDirection(navigator, dirFromThreat, flag ? 315f : 45f, minRange, maxRange, out result) || this.TestFleeDirection(navigator, dirFromThreat, flag ? 90f : 270f, minRange, maxRange, out result) || this.TestFleeDirection(navigator, dirFromThreat, flag ? 270f : 90f, minRange, maxRange, out result) || this.TestFleeDirection(navigator, dirFromThreat, 135f + UnityEngine.Random.Range(0f, 90f), minRange, maxRange, out result);
	}

	// Token: 0x06003D54 RID: 15700 RVA: 0x0017624C File Offset: 0x0017444C
	private bool TestFleeDirection(global::BaseNavigator navigator, Vector3 dirFromThreat, float offsetDegrees, float minRange, float maxRange, out Vector3 result)
	{
		result = navigator.transform.position;
		Vector3 a = Quaternion.Euler(0f, offsetDegrees, 0f) * dirFromThreat;
		Vector3 target = navigator.transform.position + a * UnityEngine.Random.Range(minRange, maxRange);
		Vector3 vector;
		if (!navigator.GetNearestNavmeshPosition(target, out vector, 20f))
		{
			return false;
		}
		if (!navigator.IsAcceptableWaterDepth(vector))
		{
			return false;
		}
		result = vector;
		return true;
	}

	// Token: 0x06003D55 RID: 15701 RVA: 0x001762C8 File Offset: 0x001744C8
	public static Vector3 GetPointOnCircle(Vector3 center, float radius, float degrees)
	{
		float x = center.x + radius * Mathf.Cos(degrees * 0.017453292f);
		float z = center.z + radius * Mathf.Sin(degrees * 0.017453292f);
		return new Vector3(x, center.y, z);
	}

	// Token: 0x04002854 RID: 10324
	private static Vector3[] preferedTopologySamples = new Vector3[4];

	// Token: 0x04002855 RID: 10325
	private static Vector3[] topologySamples = new Vector3[4];

	// Token: 0x04002856 RID: 10326
	private Vector3 chosenPosition;

	// Token: 0x04002857 RID: 10327
	private const float halfPI = 0.017453292f;
}
