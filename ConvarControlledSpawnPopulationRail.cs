using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000B40 RID: 2880
public class ConvarControlledSpawnPopulationRail : global::ConvarControlledSpawnPopulation
{
	// Token: 0x060056D3 RID: 22227 RVA: 0x001ED058 File Offset: 0x001EB258
	public override bool GetSpawnPosOverride(global::Prefab<global::Spawnable> prefab, ref Vector3 newPos, ref Quaternion newRot)
	{
		if (global::TrainTrackSpline.SidingSplines.Count <= 0)
		{
			return false;
		}
		global::TrainCar component = prefab.Object.GetComponent<global::TrainCar>();
		if (component == null)
		{
			Debug.LogError(base.GetType().Name + ": Train prefab has no TrainCar component: " + prefab.Object.name);
			return false;
		}
		int num = 0;
		using (List<global::TrainTrackSpline>.Enumerator enumerator = global::TrainTrackSpline.SidingSplines.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.HasAnyUsersOfType(global::TrainCar.TrainCarType.Engine))
				{
					num++;
				}
			}
		}
		bool flag = component.CarType == global::TrainCar.TrainCarType.Engine;
		int i = 0;
		while (i < 20)
		{
			i++;
			global::TrainTrackSpline trainTrackSpline = null;
			if (flag)
			{
				foreach (global::TrainTrackSpline trainTrackSpline2 in global::TrainTrackSpline.SidingSplines)
				{
					if (!trainTrackSpline2.HasAnyUsersOfType(global::TrainCar.TrainCarType.Engine))
					{
						trainTrackSpline = trainTrackSpline2;
						break;
					}
				}
			}
			if (trainTrackSpline == null)
			{
				int index = UnityEngine.Random.Range(0, global::TrainTrackSpline.SidingSplines.Count);
				trainTrackSpline = global::TrainTrackSpline.SidingSplines[index];
			}
			if (trainTrackSpline != null && this.TryGetRandomPointOnSpline(trainTrackSpline, component, out newPos, out newRot))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060056D4 RID: 22228 RVA: 0x001ED1B0 File Offset: 0x001EB3B0
	public override void SubFill(global::SpawnPopulationBase.ISpawnHandler spawnHandler, global::SpawnDistribution distribution, int numToFill, bool initialSpawn)
	{
		base.SubFill(spawnHandler, distribution, numToFill, initialSpawn);
		List<global::Prefab<global::Spawnable>> list = Pool.Get<List<global::Prefab<global::Spawnable>>>();
		foreach (global::Prefab<global::Spawnable> prefab in this.Prefabs)
		{
			global::TrainCar component = prefab.Object.GetComponent<global::TrainCar>();
			if (component != null && component.CarType == global::TrainCar.TrainCarType.Engine)
			{
				list.Add(prefab);
			}
		}
		foreach (global::TrainTrackSpline trainTrackSpline in global::TrainTrackSpline.SidingSplines)
		{
			if (!trainTrackSpline.HasAnyUsersOfType(global::TrainCar.TrainCarType.Engine))
			{
				int num = UnityEngine.Random.Range(0, list.Count);
				global::Prefab<global::Spawnable> prefab2 = this.Prefabs[num];
				global::TrainCar component2 = prefab2.Object.GetComponent<global::TrainCar>();
				if (!(component2 == null))
				{
					int j = 0;
					while (j < 20)
					{
						j++;
						Vector3 pos;
						Quaternion rot;
						if (this.TryGetRandomPointOnSpline(trainTrackSpline, component2, out pos, out rot))
						{
							GameObject gameObject;
							global::SpawnPopulationBase.Status status = spawnHandler.TrySpawn(this, prefab2, pos, rot, out gameObject);
							spawnHandler.ReportAttempt(status, pos);
							break;
						}
					}
				}
			}
		}
		Pool.FreeUnmanaged<global::Prefab<global::Spawnable>>(ref list);
	}

	// Token: 0x060056D5 RID: 22229 RVA: 0x001ED2D8 File Offset: 0x001EB4D8
	public override int EstimateMaxAttempts(int toSpawn)
	{
		return base.EstimateMaxAttempts(toSpawn) + global::TrainTrackSpline.SidingSplines.Count * 20;
	}

	// Token: 0x060056D6 RID: 22230 RVA: 0x001ED2F0 File Offset: 0x001EB4F0
	protected override float GetPrefabWeight(global::Prefab<global::Spawnable> prefab)
	{
		float num = prefab.Parameters ? prefab.Parameters.Count : 1f;
		global::TrainCar component = prefab.Object.GetComponent<global::TrainCar>();
		if (component != null)
		{
			if (component.CarType == global::TrainCar.TrainCarType.Wagon)
			{
				num *= (float)global::TrainCar.wagons_per_engine;
			}
		}
		else
		{
			Debug.LogError(base.GetType().Name + ": No TrainCar script on train prefab " + prefab.Object.name);
		}
		return num;
	}

	// Token: 0x060056D7 RID: 22231 RVA: 0x001ED36C File Offset: 0x001EB56C
	private bool TryGetRandomPointOnSpline(global::TrainTrackSpline spline, global::TrainCar trainCar, out Vector3 pos, out Quaternion rot)
	{
		float length = spline.GetLength();
		if (length < 80f)
		{
			pos = Vector3.zero;
			rot = Quaternion.identity;
			return false;
		}
		float distance = UnityEngine.Random.Range(75f, length - 75f);
		Vector3 forward;
		pos = spline.GetPointAndTangentCubicHermiteWorld(distance, out forward) + Vector3.up * 0.5f;
		rot = Quaternion.LookRotation(forward);
		float radius = trainCar.bounds.extents.Max();
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(pos, radius, list, 32768, QueryTriggerInteraction.Ignore);
		bool result = true;
		foreach (Collider collider in list)
		{
			if (!trainCar.ColliderIsPartOfTrain(collider))
			{
				result = false;
				break;
			}
		}
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x040044FE RID: 17662
	private const float MIN_MARGIN = 75f;

	// Token: 0x040044FF RID: 17663
	private const int SPLINE_SAMPLE_ATTEMPTS = 20;
}
