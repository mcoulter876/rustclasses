using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Spatial;
using UnityEngine;

// Token: 0x0200050A RID: 1290
public class NpcFireManager : SingletonComponent<global::NpcFireManager>, IServerComponent
{
	// Token: 0x06003C85 RID: 15493 RVA: 0x00172820 File Offset: 0x00170A20
	public void Add(global::BaseEntity entity)
	{
		this.fireGrid.Add(entity, entity.transform.position.x, entity.transform.position.z);
	}

	// Token: 0x06003C86 RID: 15494 RVA: 0x00172850 File Offset: 0x00170A50
	public void Move(global::BaseEntity entity)
	{
		using (TimeWarning.New("NpcFireManager.Move", 0))
		{
			if (global::NpcFireManager.IsOnFire(entity))
			{
				Vector3 position = entity.transform.position;
				this.fireGrid.Move(entity, position.x, position.z);
			}
		}
	}

	// Token: 0x06003C87 RID: 15495 RVA: 0x001728B4 File Offset: 0x00170AB4
	public void Remove(global::BaseEntity entity)
	{
		this.fireGrid.Remove(entity);
	}

	// Token: 0x06003C88 RID: 15496 RVA: 0x001728C4 File Offset: 0x00170AC4
	public void GetFiresAround(Vector3 position, float range, List<global::BaseEntity> results)
	{
		using (TimeWarning.New("NpcFireManager.GetFiresAround", 0))
		{
			if (this.fireGrid != null)
			{
				this.fireGrid.Query(position.x, position.z, range, results);
				for (int i = results.Count - 1; i >= 0; i--)
				{
					if (!results[i].IsValid())
					{
						if (ConVar.AI.logIssues)
						{
							Debug.LogWarning(string.Format("Removed null fire from results list near {0}, this is unusual as fires should be removed from the grid when destroyed.", position));
						}
						results.RemoveAt(i);
					}
				}
			}
		}
	}

	// Token: 0x06003C89 RID: 15497 RVA: 0x00172960 File Offset: 0x00170B60
	public void OnReceivedSignalServer(global::BaseEntity entity, global::BaseEntity.Signal signal, string arg)
	{
		if (signal != global::BaseEntity.Signal.Attack)
		{
			return;
		}
		global::HeldEntity heldEntity = entity as global::HeldEntity;
		if (heldEntity != null && global::NpcFireManager.IsOnFire(heldEntity))
		{
			global::BasePlayer ownerPlayer = heldEntity.GetOwnerPlayer();
			if (ownerPlayer != null)
			{
				this.recentFireMeleeEvents[ownerPlayer] = UnityEngine.Time.timeAsDouble;
			}
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null && global::NpcFireManager.IsOnFire(basePlayer.GetHeldEntity()) && entity != null)
		{
			this.recentFireMeleeEvents[entity] = UnityEngine.Time.timeAsDouble;
		}
	}

	// Token: 0x06003C8A RID: 15498 RVA: 0x001729D8 File Offset: 0x00170BD8
	public bool DidMeleeWithFireRecently(global::BaseEntity querier, global::BaseEntity target, out double meleeTime, float maxDistance = 10f)
	{
		bool result;
		using (TimeWarning.New("NpcFireManager.DidMeleeWithFireRecently", 0))
		{
			double num;
			if (this.recentFireMeleeEvents.TryGetValue(target, out num) && Vector3.Distance(querier.transform.position, target.transform.position) <= maxDistance)
			{
				meleeTime = num;
				result = true;
			}
			else
			{
				meleeTime = 0.0;
				result = false;
			}
		}
		return result;
	}

	// Token: 0x06003C8B RID: 15499 RVA: 0x00172A54 File Offset: 0x00170C54
	public static bool IsOnFire(global::BaseEntity entity)
	{
		if (!entity.IsValid())
		{
			return false;
		}
		if (entity.IsOnFire())
		{
			return true;
		}
		global::BaseOven baseOven = entity as global::BaseOven;
		return baseOven != null && baseOven.IsOn() && baseOven.hasOpenFlame;
	}

	// Token: 0x06003C8C RID: 15500 RVA: 0x00172A94 File Offset: 0x00170C94
	public void Tick()
	{
		if (UnityEngine.Time.timeAsDouble < this.nextTickTime)
		{
			return;
		}
		this.nextTickTime = UnityEngine.Time.timeAsDouble + (double)UnityEngine.Random.Range(4f, 6f);
		using (TimeWarning.New("NpcFireManager.RemoveStaleEntries", 0))
		{
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				foreach (KeyValuePair<global::BaseEntity, double> keyValuePair in this.recentFireMeleeEvents)
				{
					global::BaseEntity baseEntity;
					double num;
					keyValuePair.Deconstruct(out baseEntity, out num);
					global::BaseEntity baseEntity2 = baseEntity;
					double num2 = num;
					if (!baseEntity2.IsValid() || UnityEngine.Time.timeAsDouble - num2 > 1.0)
					{
						pooledList.Add(baseEntity2);
					}
				}
				foreach (global::BaseEntity key in pooledList)
				{
					this.recentFireMeleeEvents.Remove(key);
				}
			}
		}
	}

	// Token: 0x04002794 RID: 10132
	private const float maxFireMeleeAge = 1f;

	// Token: 0x04002795 RID: 10133
	private const float worldSize = 8096f;

	// Token: 0x04002796 RID: 10134
	private const int cellSize = 32;

	// Token: 0x04002797 RID: 10135
	private Grid<global::BaseEntity> fireGrid = new Grid<global::BaseEntity>(32, 8096f);

	// Token: 0x04002798 RID: 10136
	private Dictionary<global::BaseEntity, double> recentFireMeleeEvents = new Dictionary<global::BaseEntity, double>();

	// Token: 0x04002799 RID: 10137
	private double nextTickTime;
}
