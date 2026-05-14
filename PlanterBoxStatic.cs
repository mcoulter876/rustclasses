using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008AA RID: 2218
public class PlanterBoxStatic : global::PlanterBox
{
	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x06004B34 RID: 19252 RVA: 0x001B79CC File Offset: 0x001B5BCC
	private bool DeepSeaMode
	{
		get
		{
			return global::DeepSeaManager.IsInsideDeepSea(this);
		}
	}

	// Token: 0x06004B35 RID: 19253 RVA: 0x001B79D4 File Offset: 0x001B5BD4
	public override void SetupTimeCaches()
	{
	}

	// Token: 0x06004B36 RID: 19254 RVA: 0x001B79D8 File Offset: 0x001B5BD8
	public override void RefreshGrowables(global::GrowableEntity ignoreEntity = null)
	{
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x001B79DC File Offset: 0x001B5BDC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.CreateStaticPlants), 1f, this.DeepSeaMode ? 120f : this.respawnCheckTimer);
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x001B7A10 File Offset: 0x001B5C10
	public void CreateStaticPlants()
	{
		this.soilSaturation = this.soilSaturationMax;
		global::GameObjectRef randomStaticPlant = this.GetRandomStaticPlant();
		global::Socket_Base[] array = global::PrefabAttribute.server.FindAll<global::Socket_Base>(this.prefabID);
		bool deepSeaMode = this.DeepSeaMode;
		if (deepSeaMode && this.lastDeepSeaSpawn < global::PlanterBoxStatic.DeepSeaRespawnCheckTimer)
		{
			return;
		}
		foreach (global::Socket_Base socket_Base in array)
		{
			if (socket_Base is global::Socket_Specific_Female && this.IsSpawnPointFreeSearch(socket_Base.localPosition))
			{
				if (this.randomPerSlot)
				{
					randomStaticPlant = this.GetRandomStaticPlant();
				}
				Vector3 pos = base.transform.TransformPoint(socket_Base.localPosition);
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(randomStaticPlant.resourcePath, pos, Quaternion.identity, true);
				baseEntity.SetParent(this, true, false);
				baseEntity.Spawn();
				global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
				if (growableEntity != null)
				{
					growableEntity.Fertilize();
					growableEntity.SetGodQuality(true);
					growableEntity.SetMaxGrowingConditions();
					growableEntity.Genes.GenerateFavourableGenes(growableEntity, -1f);
					if (deepSeaMode)
					{
						growableEntity.ChangeState(global::PlantProperties.State.Ripe, false, false);
					}
					growableEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					base.OnPlantInserted(growableEntity, null);
					this.lastDeepSeaSpawn = 0f;
				}
			}
		}
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x001B7B48 File Offset: 0x001B5D48
	private global::GameObjectRef GetRandomStaticPlant()
	{
		if (this.staticPlantsSpawnlist == null || this.staticPlantsSpawnlist.Count == 0)
		{
			return null;
		}
		int index = UnityEngine.Random.Range(0, this.staticPlantsSpawnlist.Count);
		return this.staticPlantsSpawnlist[index];
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x001B7B8C File Offset: 0x001B5D8C
	private bool IsSpawnPointFreeSearch(Vector3 localPos)
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (baseEntity is global::GrowableEntity && Vector3.Distance(baseEntity.transform.localPosition, localPos) < 0.05f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040037D0 RID: 14288
	[ServerVar(Help = "Chance of a favourable gene being picked [0-1]. Setting this to 0 does not ensure no favourable genes are picked up, but it greatly reduces the chances.")]
	public static float FavourableGeneChance = 0.5f;

	// Token: 0x040037D1 RID: 14289
	public List<global::GameObjectRef> staticPlantsSpawnlist;

	// Token: 0x040037D2 RID: 14290
	public bool randomPerSlot;

	// Token: 0x040037D3 RID: 14291
	public float respawnCheckTimer = 30f;

	// Token: 0x040037D4 RID: 14292
	[ServerVar]
	public static float DeepSeaRespawnCheckTimer = 600f;

	// Token: 0x040037D5 RID: 14293
	private TimeSince lastDeepSeaSpawn;
}
