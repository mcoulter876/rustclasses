using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200040D RID: 1037
public class NPCDwelling : global::BaseEntity
{
	// Token: 0x06003712 RID: 14098 RVA: 0x0015B1B8 File Offset: 0x001593B8
	public override void ServerInit()
	{
		base.ServerInit();
		this.UpdateInformationZone(false);
		if (this.npcSpawner != null && UnityEngine.Random.Range(0f, 1f) <= this.NPCSpawnChance)
		{
			this.npcSpawner.SpawnInitial();
		}
		foreach (global::SpawnGroup spawnGroup in this.spawnGroups)
		{
			if (spawnGroup == null)
			{
				Debug.LogWarning("Null spawn group in NPCDwelling " + base.name + " - skipping");
			}
			else
			{
				spawnGroup.SpawnInitial();
			}
		}
	}

	// Token: 0x06003713 RID: 14099 RVA: 0x0015B248 File Offset: 0x00159448
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			this.CleanupSpawned();
		}
		base.DestroyShared();
		if (base.isServer)
		{
			this.UpdateInformationZone(true);
		}
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x0015B270 File Offset: 0x00159470
	public bool ValidateAIPoint(Vector3 pos)
	{
		base.gameObject.SetActive(false);
		bool result = !global::GamePhysics.CheckSphere(pos + Vector3.up * 0.6f, 0.5f, 65537, QueryTriggerInteraction.UseGlobal);
		base.gameObject.SetActive(true);
		return result;
	}

	// Token: 0x06003715 RID: 14101 RVA: 0x0015B2C0 File Offset: 0x001594C0
	public void UpdateInformationZone(bool remove)
	{
		global::AIInformationZone forPoint = global::AIInformationZone.GetForPoint(base.transform.position, true);
		if (forPoint == null)
		{
			return;
		}
		if (remove)
		{
			forPoint.RemoveDynamicAIPoints(this.movePoints, this.coverPoints);
			return;
		}
		forPoint.AddDynamicAIPoints(this.movePoints, this.coverPoints, new Func<Vector3, bool>(this.ValidateAIPoint));
	}

	// Token: 0x06003716 RID: 14102 RVA: 0x0015B320 File Offset: 0x00159520
	public void CheckDespawn()
	{
		if (this.PlayersNearby())
		{
			return;
		}
		if (this.npcSpawner && this.npcSpawner.currentPopulation > 0)
		{
			return;
		}
		this.CleanupSpawned();
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003717 RID: 14103 RVA: 0x0015B354 File Offset: 0x00159554
	public void CleanupSpawned()
	{
		if (this.spawnGroups != null)
		{
			global::SpawnGroup[] array = this.spawnGroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Clear();
			}
		}
		if (this.npcSpawner)
		{
			this.npcSpawner.Clear();
		}
	}

	// Token: 0x06003718 RID: 14104 RVA: 0x0015B3A0 File Offset: 0x001595A0
	public bool PlayersNearby()
	{
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(base.transform.position, this.TimeoutPlayerCheckRadius(), list, 131072, QueryTriggerInteraction.Collide);
		bool result = false;
		foreach (global::BasePlayer basePlayer in list)
		{
			if (!basePlayer.IsSleeping() && basePlayer.IsAlive())
			{
				result = true;
				break;
			}
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		return result;
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x0015B428 File Offset: 0x00159628
	public virtual float TimeoutPlayerCheckRadius()
	{
		return 10f;
	}

	// Token: 0x040022EA RID: 8938
	public global::NPCSpawner npcSpawner;

	// Token: 0x040022EB RID: 8939
	public float NPCSpawnChance = 1f;

	// Token: 0x040022EC RID: 8940
	public global::SpawnGroup[] spawnGroups;

	// Token: 0x040022ED RID: 8941
	public global::AIMovePoint[] movePoints;

	// Token: 0x040022EE RID: 8942
	public global::AICoverPoint[] coverPoints;
}
