using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F4 RID: 1268
public class AIMovePoint : global::AIPoint
{
	// Token: 0x06003BF4 RID: 15348 RVA: 0x0016FC38 File Offset: 0x0016DE38
	public void OnDrawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.green;
		global::GizmosUtil.DrawWireCircleY(base.transform.position, this.radius);
		Gizmos.color = color;
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x0016FC64 File Offset: 0x0016DE64
	public void DrawLookAtPoints()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.gray;
		if (this.LookAtPoints != null)
		{
			foreach (Transform transform in this.LookAtPoints)
			{
				if (!(transform == null))
				{
					Gizmos.DrawSphere(transform.position, 0.2f);
					Gizmos.DrawLine(base.transform.position, transform.position);
				}
			}
		}
		Gizmos.color = color;
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x0016FD00 File Offset: 0x0016DF00
	public void Clear()
	{
		this.LookAtPoints = null;
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x0016FD0C File Offset: 0x0016DF0C
	public void AddLookAtPoint(Transform transform)
	{
		if (this.LookAtPoints == null)
		{
			this.LookAtPoints = new List<Transform>();
		}
		this.LookAtPoints.Add(transform);
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x0016FD30 File Offset: 0x0016DF30
	public bool HasLookAtPoints()
	{
		return this.LookAtPoints != null && this.LookAtPoints.Count > 0;
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x0016FD4C File Offset: 0x0016DF4C
	public Transform GetRandomLookAtPoint()
	{
		if (this.LookAtPoints == null || this.LookAtPoints.Count == 0)
		{
			return null;
		}
		return this.LookAtPoints[UnityEngine.Random.Range(0, this.LookAtPoints.Count)];
	}

	// Token: 0x040026E5 RID: 9957
	public ListDictionary<global::AIMovePoint, float> distances = new ListDictionary<global::AIMovePoint, float>();

	// Token: 0x040026E6 RID: 9958
	public ListDictionary<global::AICoverPoint, float> distancesToCover = new ListDictionary<global::AICoverPoint, float>();

	// Token: 0x040026E7 RID: 9959
	public float radius = 1f;

	// Token: 0x040026E8 RID: 9960
	public float WaitTime;

	// Token: 0x040026E9 RID: 9961
	public List<Transform> LookAtPoints;

	// Token: 0x020004F5 RID: 1269
	public class DistTo
	{
		// Token: 0x040026EA RID: 9962
		public float distance;

		// Token: 0x040026EB RID: 9963
		public global::AIMovePoint target;
	}
}
