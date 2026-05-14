using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000982 RID: 2434
public class CH47PathFinder : global::BasePathFinder
{
	// Token: 0x06004F96 RID: 20374 RVA: 0x001CDB08 File Offset: 0x001CBD08
	public override Vector3 GetRandomPatrolPoint()
	{
		Vector3 vector = Vector3.zero;
		global::MonumentInfo monumentInfo = null;
		if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Monuments != null && global::TerrainMeta.Path.Monuments.Count > 0)
		{
			using (PooledList<global::MonumentInfo> pooledList = Pool.Get<PooledList<global::MonumentInfo>>())
			{
				foreach (global::MonumentInfo monumentInfo2 in global::TerrainMeta.Path.Monuments)
				{
					if (monumentInfo2.Type != global::MonumentType.Cave && monumentInfo2.Type != global::MonumentType.WaterWell && monumentInfo2.Tier != global::MonumentTier.Tier0 && !monumentInfo2.IsSafeZone && (monumentInfo2.Tier & global::MonumentTier.Tier0) <= (global::MonumentTier)0)
					{
						bool flag = false;
						foreach (Vector3 b in this.visitedPatrolPoints)
						{
							if (Vector3Ex.Distance2D(monumentInfo2.transform.position, b) < 100f)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							pooledList.Add(monumentInfo2);
						}
					}
				}
				if (pooledList.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, pooledList.Count);
					monumentInfo = pooledList[index];
				}
				if (monumentInfo == null)
				{
					this.visitedPatrolPoints.Clear();
					monumentInfo = this.GetRandomValidMonumentInfo();
				}
			}
		}
		if (monumentInfo != null)
		{
			this.visitedPatrolPoints.Add(monumentInfo.transform.position);
			vector = monumentInfo.transform.position;
		}
		else
		{
			float x = global::TerrainMeta.Size.x;
			float y = 30f;
			vector = Vector3Ex.Range(-1f, 1f);
			vector.y = 0f;
			vector.Normalize();
			vector *= x * UnityEngine.Random.Range(0f, 0.75f);
			vector.y = y;
		}
		float waterOrTerrainSurface = global::WaterLevel.GetWaterOrTerrainSurface(vector, false, false, null);
		float num = waterOrTerrainSurface;
		RaycastHit raycastHit;
		if (Physics.SphereCast(vector + new Vector3(0f, 200f, 0f), 20f, Vector3.down, out raycastHit, 300f, 1218511105))
		{
			num = Mathf.Max(raycastHit.point.y, waterOrTerrainSurface);
		}
		vector.y = num + 30f;
		return vector;
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x001CDDB0 File Offset: 0x001CBFB0
	private global::MonumentInfo GetRandomValidMonumentInfo()
	{
		int count = global::TerrainMeta.Path.Monuments.Count;
		int num = UnityEngine.Random.Range(0, count);
		for (int i = 0; i < count; i++)
		{
			int num2 = i + num;
			if (num2 >= count)
			{
				num2 -= count;
			}
			global::MonumentInfo monumentInfo = global::TerrainMeta.Path.Monuments[num2];
			if (monumentInfo.Type != global::MonumentType.Cave && monumentInfo.Type != global::MonumentType.WaterWell && monumentInfo.Tier != global::MonumentTier.Tier0 && !monumentInfo.IsSafeZone)
			{
				return monumentInfo;
			}
		}
		return null;
	}

	// Token: 0x04003D38 RID: 15672
	public List<Vector3> visitedPatrolPoints = new List<Vector3>();
}
