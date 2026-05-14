using System;
using System.Collections.Generic;
using Facepunch;
using Spatial;
using UnityEngine;

// Token: 0x02000328 RID: 808
public class VineLaunchPoint : MonoBehaviour
{
	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06003376 RID: 13174 RVA: 0x0014BCD8 File Offset: 0x00149ED8
	// (set) Token: 0x06003377 RID: 13175 RVA: 0x0014BCE8 File Offset: 0x00149EE8
	private global::VineMountable spawnedVine
	{
		get
		{
			return this.ParentTree.GetSpawnedVine(this);
		}
		set
		{
			this.ParentTree.SetSpawnedVine(this, value);
		}
	}

	// Token: 0x06003378 RID: 13176 RVA: 0x0014BCF8 File Offset: 0x00149EF8
	public int Index()
	{
		if (this.ParentTree != null)
		{
			for (int i = 0; i < this.ParentTree.LaunchPoints.Length; i++)
			{
				if (this.ParentTree.LaunchPoints[i] == this)
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x06003379 RID: 13177 RVA: 0x0014BD44 File Offset: 0x00149F44
	public Vector3 GetSwingPointAtTime(float time, global::VineLaunchPoint forPoint)
	{
		return this.GetSwingPointAtTime(time, forPoint.transform.position);
	}

	// Token: 0x0600337A RID: 13178 RVA: 0x0014BD58 File Offset: 0x00149F58
	public Vector3 GetSwingPointAtTime(float time, Vector3 forPoint)
	{
		Vector3 vector = base.transform.position;
		Vector3 normalized = (forPoint - vector).normalized;
		vector += normalized * this.VineSpawnOffset;
		Vector3 vector2 = forPoint + normalized * -this.VineSpawnOffset;
		float t = Mathx.RemapValClamped(Vector3.Distance(vector, vector2), this.MinimumDestinationRange, this.MaximumDestinationRange, 0f, 1f);
		Vector3 point = global::VineUtils.SampleParabola(vector, vector2, Mathf.Lerp(this.minDistanceHeight, this.maxDistanceHeight, t), time, this.useLevelDirection);
		Vector3 pivot = (vector + vector2) / 2f;
		return global::VineUtils.RotateAroundWorldAxis(point, pivot, (vector - vector2).normalized, this.angle);
	}

	// Token: 0x0600337B RID: 13179 RVA: 0x0014BE20 File Offset: 0x0014A020
	public void ServerInit()
	{
		Vector3 position = base.transform.position;
		global::VineLaunchPoint.pointGrid.Add(this, position.x, position.z);
		this.hasDied = false;
	}

	// Token: 0x0600337C RID: 13180 RVA: 0x0014BE58 File Offset: 0x0014A058
	public void DoServerDestroy()
	{
		if (this.hasDied)
		{
			return;
		}
		this.hasDied = true;
		global::VineLaunchPoint.pointGrid.Remove(this);
		global::VineMountable.NotifyVinesLaunchSiteRemoved(this);
	}

	// Token: 0x0600337D RID: 13181 RVA: 0x0014BE7C File Offset: 0x0014A07C
	public void SpawnVineIfPossible(global::VineSwingingTree fromTree)
	{
		this.hasDied = false;
		global::VineMountable spawnedVine = this.spawnedVine;
		using (PooledList<global::VineLaunchPoint> pooledList = Pool.Get<PooledList<global::VineLaunchPoint>>())
		{
			if (spawnedVine != null)
			{
				if (this.GetReceivePoints(pooledList))
				{
					spawnedVine.Initialise(this, pooledList, spawnedVine.WorldSpaceAnchorPoint);
					spawnedVine.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
			else
			{
				pooledList.Clear();
				this.GetReceivePoints(pooledList);
				if (pooledList.Count > 0)
				{
					Vector3 vector = base.transform.TransformPoint(Vector3.forward * this.VineSpawnOffset);
					using (PooledList<global::VineMountable> pooledList2 = Pool.Get<PooledList<global::VineMountable>>())
					{
						global::GamePhysics.OverlapSphere<global::VineMountable>(vector, 5f, pooledList2, 134217728, QueryTriggerInteraction.Collide);
						using (List<global::VineMountable>.Enumerator enumerator = pooledList2.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (!enumerator.Current.HasFlag(global::BaseEntity.Flags.Reserved1))
								{
									return;
								}
							}
						}
						global::VineMountable vineMountable = global::GameManager.server.CreateEntity(this.VineMountablePrefab.resourcePath, vector, Quaternion.identity, true) as global::VineMountable;
						Vector3 position;
						if (this.FindVacantArrivalPoint(vineMountable, out position))
						{
							vineMountable.transform.position = position;
						}
						this.spawnedVine = vineMountable;
						Vector3 vineSpawnPos = fromTree.GetVineSpawnPos(pooledList);
						vineMountable.Initialise(this, pooledList, vineSpawnPos);
						vineMountable.Spawn();
						vineMountable.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
				}
			}
		}
	}

	// Token: 0x0600337E RID: 13182 RVA: 0x0014C020 File Offset: 0x0014A220
	public void OnVineKilled()
	{
		this.spawnedVine = null;
	}

	// Token: 0x0600337F RID: 13183 RVA: 0x0014C02C File Offset: 0x0014A22C
	private bool GetReceivePoints(List<global::VineLaunchPoint> points)
	{
		Vector3 position = base.transform.position;
		Vector3 forward = base.transform.forward;
		bool result = false;
		using (PooledList<global::VineLaunchPoint> pooledList = Pool.Get<PooledList<global::VineLaunchPoint>>())
		{
			if (!UnityEngine.Application.isPlaying)
			{
				pooledList.AddRange(UnityEngine.Object.FindObjectsByType<global::VineLaunchPoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));
			}
			else
			{
				global::VineLaunchPoint.pointGrid.Query(position.x, position.z, this.MaximumDestinationRange, pooledList);
			}
			foreach (global::VineLaunchPoint vineLaunchPoint in pooledList)
			{
				if (!(vineLaunchPoint == this) && !points.Contains(vineLaunchPoint))
				{
					Vector3 position2 = vineLaunchPoint.transform.position;
					float num = Vector3.Distance(position, position2.WithY(position.y));
					if (num <= this.MaximumDestinationRange && num >= this.MinimumDestinationRange && Vector3.Angle(forward, (position2.WithY(position.y) - position).normalized) <= 45f && Vector3.Angle(forward, -vineLaunchPoint.transform.forward) <= 90f)
					{
						if (!global::GamePhysics.LineOfSightRadius(position, position2, 1084293377, 0.25f, this.ParentTree))
						{
							return false;
						}
						Vector3 swingPointAtTime = this.GetSwingPointAtTime(0.5f, position2);
						if (!global::GamePhysics.LineOfSightRadius(position, swingPointAtTime, 1084293377, 0.25f, this.ParentTree))
						{
							return false;
						}
						if (!global::GamePhysics.LineOfSightRadius(position2, swingPointAtTime, 1084293377, 0.25f, this.ParentTree))
						{
							return false;
						}
						points.Add(vineLaunchPoint);
						result = true;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06003380 RID: 13184 RVA: 0x0014C21C File Offset: 0x0014A41C
	public bool FindVacantArrivalPoint(global::VineMountable forMountable, out Vector3 worldPos)
	{
		if (!forMountable.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			worldPos = base.transform.TransformPoint(Vector3.forward * this.VineSpawnOffset);
			return true;
		}
		worldPos = Vector3.zero;
		bool result;
		using (PooledList<global::VineMountable> pooledList = Pool.Get<PooledList<global::VineMountable>>())
		{
			global::Vis.Entities<global::VineMountable>(base.transform.position, 2f, pooledList, 134217728, QueryTriggerInteraction.Collide);
			float num = float.MaxValue;
			Transform transform = null;
			foreach (Transform transform2 in this.VineArrivalPoints)
			{
				Vector3 position = transform2.position;
				bool flag = true;
				foreach (global::VineMountable vineMountable in pooledList)
				{
					if (!vineMountable.isClient && !(vineMountable == forMountable) && Vector3.Distance(position, vineMountable.transform.position.WithY(position.y)) < 0.1f)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					float num2 = Vector3.Distance(forMountable.transform.position.WithY(position.y), position);
					if (num2 < num)
					{
						num = num2;
						transform = transform2;
					}
				}
			}
			bool flag2 = transform != null;
			if (flag2)
			{
				worldPos = transform.position;
			}
			result = flag2;
		}
		return result;
	}

	// Token: 0x04001E64 RID: 7780
	[Header("References")]
	public global::GameObjectRef VineMountablePrefab;

	// Token: 0x04001E65 RID: 7781
	public float MaximumDestinationRange;

	// Token: 0x04001E66 RID: 7782
	public float MinimumDestinationRange;

	// Token: 0x04001E67 RID: 7783
	[Header("Arc Settings")]
	public float maxDistanceHeight = -10f;

	// Token: 0x04001E68 RID: 7784
	public float minDistanceHeight = -4f;

	// Token: 0x04001E69 RID: 7785
	public int resolution = 30;

	// Token: 0x04001E6A RID: 7786
	public bool drawArc = true;

	// Token: 0x04001E6B RID: 7787
	public float angle;

	// Token: 0x04001E6C RID: 7788
	public float VineSpawnOffset = 0.1f;

	// Token: 0x04001E6D RID: 7789
	public bool useLevelDirection = true;

	// Token: 0x04001E6E RID: 7790
	public Transform[] VineArrivalPoints;

	// Token: 0x04001E6F RID: 7791
	public global::VineSwingingTree ParentTree;

	// Token: 0x04001E70 RID: 7792
	private static Grid<global::VineLaunchPoint> pointGrid = new Grid<global::VineLaunchPoint>(32, 8096f);

	// Token: 0x04001E71 RID: 7793
	private bool hasDied;
}
