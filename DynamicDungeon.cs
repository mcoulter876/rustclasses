using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000429 RID: 1065
public class DynamicDungeon : global::BaseEntity, global::IMissionEntityListener
{
	// Token: 0x06003776 RID: 14198 RVA: 0x0015D338 File Offset: 0x0015B538
	public static void AddDungeon(global::DynamicDungeon newDungeon)
	{
		global::DynamicDungeon._dungeons.Add(newDungeon);
		Vector3 position = newDungeon.transform.position;
		if (position.y >= global::DynamicDungeon.nextDungeonPos.y)
		{
			global::DynamicDungeon.nextDungeonPos = position + Vector3.up * global::DynamicDungeon.dungeonSpacing;
		}
	}

	// Token: 0x06003777 RID: 14199 RVA: 0x0015D388 File Offset: 0x0015B588
	public static void RemoveDungeon(global::DynamicDungeon dungeon)
	{
		Vector3 position = dungeon.transform.position;
		if (global::DynamicDungeon._dungeons.Contains(dungeon))
		{
			global::DynamicDungeon._dungeons.Remove(dungeon);
		}
		global::DynamicDungeon.nextDungeonPos = position;
	}

	// Token: 0x06003778 RID: 14200 RVA: 0x0015D3B4 File Offset: 0x0015B5B4
	public static Vector3 GetNextDungeonPoint()
	{
		if (global::DynamicDungeon.nextDungeonPos == Vector3.zero)
		{
			global::DynamicDungeon.nextDungeonPos = Vector3.one * 700f;
		}
		return global::DynamicDungeon.nextDungeonPos;
	}

	// Token: 0x06003779 RID: 14201 RVA: 0x0015D3E0 File Offset: 0x0015B5E0
	public IEnumerator UpdateNavMesh()
	{
		Debug.Log("Dungeon Building navmesh");
		yield return base.StartCoroutine(this.monumentNavMesh.UpdateNavMeshAndWait());
		Debug.Log("Dunngeon done!");
		yield break;
	}

	// Token: 0x0600377A RID: 14202 RVA: 0x0015D3F0 File Offset: 0x0015B5F0
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::SpawnGroup[] array = this.spawnGroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Clear();
			}
			if (this.exitPortal != null)
			{
				this.exitPortal.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			global::DynamicDungeon.RemoveDungeon(this);
		}
		base.DestroyShared();
	}

	// Token: 0x0600377B RID: 14203 RVA: 0x0015D448 File Offset: 0x0015B648
	public override void ServerInit()
	{
		base.ServerInit();
		global::DynamicDungeon.AddDungeon(this);
		if (this.portalPrefab.isValid)
		{
			this.exitPortal = global::GameManager.server.CreateEntity(this.portalPrefab.resourcePath, this.portalSpawnPoint.position, this.portalSpawnPoint.rotation, true).GetComponent<global::BasePortal>();
			this.exitPortal.SetParent(this, true, false);
			this.exitPortal.Spawn();
		}
		if (this.doorPrefab.isValid)
		{
			this.doorInstance = global::GameManager.server.CreateEntity(this.doorPrefab.resourcePath, this.doorSpawnPoint.position, this.doorSpawnPoint.rotation, true).GetComponent<global::Door>();
			this.doorInstance.SetParent(this, true, false);
			this.doorInstance.Spawn();
		}
		this.MergeAIZones();
		base.StartCoroutine(this.UpdateNavMesh());
	}

	// Token: 0x0600377C RID: 14204 RVA: 0x0015D530 File Offset: 0x0015B730
	private void MergeAIZones()
	{
		if (!this.AutoMergeAIZones)
		{
			return;
		}
		List<global::AIInformationZone> list = base.GetComponentsInChildren<global::AIInformationZone>().ToList<global::AIInformationZone>();
		foreach (global::AIInformationZone aiinformationZone in list)
		{
			aiinformationZone.AddInitialPoints();
		}
		GameObject gameObject = new GameObject("AIZ");
		gameObject.transform.position = base.transform.position;
		global::AIInformationZone.Merge(list, gameObject).ShouldSleepAI = false;
		gameObject.transform.SetParent(base.transform);
	}

	// Token: 0x0600377D RID: 14205 RVA: 0x0015D5D0 File Offset: 0x0015B7D0
	public void MissionStarted(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
		foreach (global::MissionEntity missionEntity in instance.spawnedMissionEntities.Values)
		{
			global::BunkerEntrance component = missionEntity.GetComponent<global::BunkerEntrance>();
			if (component != null)
			{
				global::BasePortal portalInstance = component.portalInstance;
				if (portalInstance)
				{
					portalInstance.targetPortal = this.exitPortal;
					this.exitPortal.targetPortal = portalInstance;
					Debug.Log("Dungeon portal linked...");
				}
			}
		}
	}

	// Token: 0x0600377E RID: 14206 RVA: 0x0015D660 File Offset: 0x0015B860
	public void MissionEnded(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
	}

	// Token: 0x04002368 RID: 9064
	public Transform exitEntitySpawn;

	// Token: 0x04002369 RID: 9065
	public global::GameObjectRef exitEntity;

	// Token: 0x0400236A RID: 9066
	public string exitString;

	// Token: 0x0400236B RID: 9067
	public global::MonumentNavMesh monumentNavMesh;

	// Token: 0x0400236C RID: 9068
	private static List<global::DynamicDungeon> _dungeons = new List<global::DynamicDungeon>();

	// Token: 0x0400236D RID: 9069
	public global::GameObjectRef portalPrefab;

	// Token: 0x0400236E RID: 9070
	public Transform portalSpawnPoint;

	// Token: 0x0400236F RID: 9071
	public global::BasePortal exitPortal;

	// Token: 0x04002370 RID: 9072
	public global::GameObjectRef doorPrefab;

	// Token: 0x04002371 RID: 9073
	public Transform doorSpawnPoint;

	// Token: 0x04002372 RID: 9074
	public global::Door doorInstance;

	// Token: 0x04002373 RID: 9075
	public static Vector3 nextDungeonPos = Vector3.zero;

	// Token: 0x04002374 RID: 9076
	public static Vector3 dungeonStartPoint = Vector3.zero;

	// Token: 0x04002375 RID: 9077
	public static float dungeonSpacing = 50f;

	// Token: 0x04002376 RID: 9078
	public global::SpawnGroup[] spawnGroups;

	// Token: 0x04002377 RID: 9079
	public bool AutoMergeAIZones = true;
}
