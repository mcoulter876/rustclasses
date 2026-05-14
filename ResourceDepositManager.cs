using System;
using System.Collections.Generic;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000873 RID: 2163
public class ResourceDepositManager : global::BaseEntity
{
	// Token: 0x060049DD RID: 18909 RVA: 0x001AF668 File Offset: 0x001AD868
	public static Vector2i GetIndexFrom(Vector3 pos)
	{
		return new Vector2i((int)pos.x / 20, (int)pos.z / 20);
	}

	// Token: 0x060049DE RID: 18910 RVA: 0x001AF684 File Offset: 0x001AD884
	public static global::ResourceDepositManager Get()
	{
		return global::ResourceDepositManager._manager;
	}

	// Token: 0x060049DF RID: 18911 RVA: 0x001AF68C File Offset: 0x001AD88C
	public ResourceDepositManager()
	{
		global::ResourceDepositManager._manager = this;
		this._deposits = new Dictionary<Vector2i, global::ResourceDepositManager.ResourceDeposit>();
	}

	// Token: 0x060049E0 RID: 18912 RVA: 0x001AF6A8 File Offset: 0x001AD8A8
	public global::ResourceDepositManager.ResourceDeposit CreateFromPosition(Vector3 pos)
	{
		Vector2i indexFrom = global::ResourceDepositManager.GetIndexFrom(pos);
		UnityEngine.Random.State state = UnityEngine.Random.state;
		UnityEngine.Random.InitState((int)new Vector2((float)indexFrom.x, (float)indexFrom.y).Seed(global::World.Seed + global::World.Salt));
		global::ResourceDepositManager.ResourceDeposit resourceDeposit = new global::ResourceDepositManager.ResourceDeposit();
		resourceDeposit.origin = new Vector3((float)(indexFrom.x * 20), 0f, (float)(indexFrom.y * 20));
		if (UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			resourceDeposit.Add(global::ItemManager.FindItemDefinition("stones"), 1f, 100, 1f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
		}
		else
		{
			bool flag = false;
			float num = 0f;
			if (global::World.Procedural)
			{
				if (global::TerrainMeta.BiomeMap.GetBiome(pos, 1) > 0.5f)
				{
					num += 0.25f;
				}
			}
			else
			{
				num += 0.15f;
			}
			if (UnityEngine.Random.Range(0f, 1f) >= 1f - num)
			{
				resourceDeposit.Add(global::ItemManager.FindItemDefinition("crude.oil"), 1f, UnityEngine.Random.Range(5000, 10000), UnityEngine.Random.Range(8f, 10f), global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, true);
				flag = true;
			}
			if (!flag)
			{
				resourceDeposit.Add(global::ItemManager.FindItemDefinition("stones"), 1f, UnityEngine.Random.Range(30000, 100000), UnityEngine.Random.Range(0.3f, 0.5f), global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
				float num2;
				if (global::World.Procedural)
				{
					num2 = ((global::TerrainMeta.BiomeMap.GetBiome(pos, 2) > 0.5f) ? 1f : 0f) * 0.25f;
				}
				else
				{
					num2 = 0.1f;
				}
				if (UnityEngine.Random.Range(0f, 1f) >= 1f - num2)
				{
					resourceDeposit.Add(global::ItemManager.FindItemDefinition("metal.ore"), 1f, UnityEngine.Random.Range(10000, 100000), UnityEngine.Random.Range(2f, 4f), global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
				}
				float num3;
				if (global::World.Procedural)
				{
					num3 = ((global::TerrainMeta.BiomeMap.GetBiome(pos, 1) > 0.5f) ? 1f : 0f) * (0.25f + 0.25f * (global::TerrainMeta.TopologyMap.GetTopology(pos, 8) ? 1f : 0f) + 0.25f * (global::TerrainMeta.TopologyMap.GetTopology(pos, 1) ? 1f : 0f));
				}
				else
				{
					num3 = 0.1f;
				}
				if (UnityEngine.Random.Range(0f, 1f) >= 1f - num3)
				{
					resourceDeposit.Add(global::ItemManager.FindItemDefinition("sulfur.ore"), 1f, UnityEngine.Random.Range(10000, 100000), UnityEngine.Random.Range(4f, 4f), global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
				}
				float num4 = 0f;
				if (global::World.Procedural)
				{
					if (global::TerrainMeta.BiomeMap.GetBiome(pos, 8) > 0.5f || global::TerrainMeta.BiomeMap.GetBiome(pos, 4) > 0.5f)
					{
						num4 += 0.25f;
					}
				}
				else
				{
					num4 += 0.15f;
				}
				if (UnityEngine.Random.Range(0f, 1f) >= 1f - num4)
				{
					resourceDeposit.Add(global::ItemManager.FindItemDefinition("hq.metal.ore"), 1f, UnityEngine.Random.Range(5000, 10000), UnityEngine.Random.Range(30f, 50f), global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
				}
			}
		}
		this._deposits.Add(indexFrom, resourceDeposit);
		Interface.CallHook("OnResourceDepositCreated", resourceDeposit);
		UnityEngine.Random.state = state;
		return resourceDeposit;
	}

	// Token: 0x060049E1 RID: 18913 RVA: 0x001AFA1C File Offset: 0x001ADC1C
	public global::ResourceDepositManager.ResourceDeposit GetFromPosition(Vector3 pos)
	{
		global::ResourceDepositManager.ResourceDeposit result = null;
		if (this._deposits.TryGetValue(global::ResourceDepositManager.GetIndexFrom(pos), out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x060049E2 RID: 18914 RVA: 0x001AFA44 File Offset: 0x001ADC44
	public static global::ResourceDepositManager.ResourceDeposit GetOrCreate(Vector3 pos)
	{
		global::ResourceDepositManager.ResourceDeposit fromPosition = global::ResourceDepositManager.Get().GetFromPosition(pos);
		if (fromPosition != null)
		{
			return fromPosition;
		}
		return global::ResourceDepositManager.Get().CreateFromPosition(pos);
	}

	// Token: 0x04003634 RID: 13876
	public static global::ResourceDepositManager _manager;

	// Token: 0x04003635 RID: 13877
	private const int resolution = 20;

	// Token: 0x04003636 RID: 13878
	public Dictionary<Vector2i, global::ResourceDepositManager.ResourceDeposit> _deposits;

	// Token: 0x02000874 RID: 2164
	[Serializable]
	public class ResourceDeposit
	{
		// Token: 0x060049E3 RID: 18915 RVA: 0x001AFA70 File Offset: 0x001ADC70
		public ResourceDeposit()
		{
			this._resources = new List<global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry>();
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x001AFA90 File Offset: 0x001ADC90
		public void Add(global::ItemDefinition type, float efficiency, int amount, float workNeeded, global::ResourceDepositManager.ResourceDeposit.surveySpawnType spawnType, bool liquid = false)
		{
			global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry resourceDepositEntry = new global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry();
			resourceDepositEntry.type = type;
			resourceDepositEntry.efficiency = efficiency;
			global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry resourceDepositEntry2 = resourceDepositEntry;
			resourceDepositEntry.amount = amount;
			resourceDepositEntry2.startAmount = amount;
			resourceDepositEntry.spawnType = spawnType;
			resourceDepositEntry.workNeeded = workNeeded;
			resourceDepositEntry.isLiquid = liquid;
			this._resources.Add(resourceDepositEntry);
		}

		// Token: 0x04003637 RID: 13879
		public float lastSurveyTime = float.NegativeInfinity;

		// Token: 0x04003638 RID: 13880
		public Vector3 origin;

		// Token: 0x04003639 RID: 13881
		public List<global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry> _resources;

		// Token: 0x02000875 RID: 2165
		[Serializable]
		public enum surveySpawnType
		{
			// Token: 0x0400363B RID: 13883
			ITEM,
			// Token: 0x0400363C RID: 13884
			OIL,
			// Token: 0x0400363D RID: 13885
			WATER
		}

		// Token: 0x02000876 RID: 2166
		[Serializable]
		public class ResourceDepositEntry
		{
			// Token: 0x060049E5 RID: 18917 RVA: 0x001AFAE8 File Offset: 0x001ADCE8
			public void Subtract(int subamount)
			{
				if (subamount <= 0)
				{
					return;
				}
				this.amount -= subamount;
				if (this.amount < 0)
				{
					this.amount = 0;
				}
			}

			// Token: 0x0400363E RID: 13886
			public global::ItemDefinition type;

			// Token: 0x0400363F RID: 13887
			public float efficiency = 1f;

			// Token: 0x04003640 RID: 13888
			public int amount;

			// Token: 0x04003641 RID: 13889
			public int startAmount;

			// Token: 0x04003642 RID: 13890
			public float workNeeded = 1f;

			// Token: 0x04003643 RID: 13891
			public float workDone;

			// Token: 0x04003644 RID: 13892
			public global::ResourceDepositManager.ResourceDeposit.surveySpawnType spawnType;

			// Token: 0x04003645 RID: 13893
			public bool isLiquid;
		}
	}
}
