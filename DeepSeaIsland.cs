using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using UnityEngine;

// Token: 0x02000837 RID: 2103
public class DeepSeaIsland : global::BaseEntity, global::IDeepSeaSpawner
{
	// Token: 0x060048ED RID: 18669 RVA: 0x001ABF84 File Offset: 0x001AA184
	public override void ServerInit()
	{
		base.ServerInit();
		global::DeepSeaManager.ServerIslands.Add(this);
		if (this.MapMarker.isValid)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.MapMarker.resourcePath, base.transform.position, base.transform.rotation, true);
			global::UIDeepSeaIslandMapMarker uideepSeaIslandMapMarker = baseEntity as global::UIDeepSeaIslandMapMarker;
			if (uideepSeaIslandMapMarker != null)
			{
				uideepSeaIslandMapMarker.IslandType = this.Variant;
			}
			baseEntity.Spawn();
		}
		if (this._spawnGroups.IsEmpty<global::SpawnGroup>())
		{
			this.GetAllSpawnGroups();
		}
		global::BakedShoreVectors bakedShoreVectors = global::PrefabAttribute.server.Find<global::BakedShoreVectors>(this.prefabID);
		if (bakedShoreVectors != null)
		{
			base.Invoke(delegate()
			{
				global::TerrainMeta.Texturing.ApplyBakedDeepSeaVectors(bakedShoreVectors, this.transform);
			}, 1f);
		}
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x001AC054 File Offset: 0x001AA254
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::DeepSeaManager.ServerIslands.Remove(this);
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x001AC068 File Offset: 0x001AA268
	public IEnumerator TriggerSpawnGroups()
	{
		foreach (global::SpawnGroup spawnGroup in this._spawnGroups)
		{
			if (!spawnGroup.HasSpawnedAny() || !spawnGroup.wantsInitialSpawn)
			{
				spawnGroup.Fill();
				yield return null;
			}
		}
		global::SpawnGroup[] array = null;
		yield return this.TriggerDwellingSpawnGroups();
		yield break;
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x001AC078 File Offset: 0x001AA278
	private IEnumerator TriggerDwellingSpawnGroups()
	{
		foreach (global::SpawnGroup spawnGroup in this._spawnGroups)
		{
			foreach (global::SpawnPointInstance spawnPointInstance in spawnGroup.SpawnInstances)
			{
				global::BaseEntity entity = spawnPointInstance.Entity;
				if (entity != null)
				{
					global::NPCDwelling npcdwelling = entity as global::NPCDwelling;
					if (npcdwelling != null)
					{
						foreach (global::SpawnGroup spawnGroup2 in npcdwelling.spawnGroups)
						{
							if (!spawnGroup2.HasSpawnedAny() && !spawnGroup2.wantsInitialSpawn)
							{
								spawnGroup2.Fill();
								yield return null;
							}
						}
						global::SpawnGroup[] array2 = null;
					}
				}
			}
			IEnumerator<global::SpawnPointInstance> enumerator = null;
		}
		global::SpawnGroup[] array = null;
		yield break;
		yield break;
	}

	// Token: 0x060048F1 RID: 18673 RVA: 0x001AC088 File Offset: 0x001AA288
	public void GenerateNavMesh()
	{
		if (this.monumentNavMesh == null || !ConVar.AI.move)
		{
			if (!ConVar.AI.move)
			{
				base.Invoke(new Action(this.GenerateNavMesh), 5f);
			}
			return;
		}
		base.StartCoroutine(this.UpdateNavMesh());
	}

	// Token: 0x060048F2 RID: 18674 RVA: 0x001AC0D8 File Offset: 0x001AA2D8
	public IEnumerator UpdateNavMesh()
	{
		yield return base.StartCoroutine(this.monumentNavMesh.UpdateNavMeshAndWait());
		yield break;
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x001AC0E8 File Offset: 0x001AA2E8
	public override void AdminKill()
	{
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x001AC0EC File Offset: 0x001AA2EC
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (clientside)
		{
			return;
		}
		this.GetAllSpawnGroups();
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x001AC108 File Offset: 0x001AA308
	public void GetAllSpawnGroups()
	{
		this._spawnGroups = base.GetComponentsInChildren<global::SpawnGroup>();
	}

	// Token: 0x04003528 RID: 13608
	public global::MeshTerrainRoot meshTerrain;

	// Token: 0x04003529 RID: 13609
	public global::MonumentNavMesh monumentNavMesh;

	// Token: 0x0400352A RID: 13610
	public global::GameObjectRef MapMarker;

	// Token: 0x0400352B RID: 13611
	public global::DeepSeaIsland.IslandType Variant;

	// Token: 0x0400352C RID: 13612
	private global::SpawnGroup[] _spawnGroups = new global::SpawnGroup[0];

	// Token: 0x02000838 RID: 2104
	public enum IslandType
	{
		// Token: 0x0400352E RID: 13614
		Horseshoe,
		// Token: 0x0400352F RID: 13615
		Blob,
		// Token: 0x04003530 RID: 13616
		Round,
		// Token: 0x04003531 RID: 13617
		Line
	}
}
