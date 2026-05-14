using System;
using System.Collections;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x0200042E RID: 1070
public class ProceduralDynamicDungeon : global::BaseEntity
{
	// Token: 0x060037A1 RID: 14241 RVA: 0x0015DF98 File Offset: 0x0015C198
	public override void InitShared()
	{
		base.InitShared();
		global::ProceduralDynamicDungeon.dungeons.Add(this);
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x0015DFAC File Offset: 0x0015C1AC
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		foreach (global::ProceduralDungeonCell proceduralDungeonCell in this.spawnedCells)
		{
			global::EntityFlag_Toggle[] componentsInChildren = proceduralDungeonCell.GetComponentsInChildren<global::EntityFlag_Toggle>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].DoUpdate(this);
			}
		}
	}

	// Token: 0x060037A3 RID: 14243 RVA: 0x0015E01C File Offset: 0x0015C21C
	public global::BaseEntity GetExitPortal(bool serverSide)
	{
		return this.exitPortal.Get(serverSide);
	}

	// Token: 0x060037A4 RID: 14244 RVA: 0x0015E02C File Offset: 0x0015C22C
	public override void DestroyShared()
	{
		global::ProceduralDynamicDungeon.dungeons.Remove(this);
		this.RetireAllCells();
		base.DestroyShared();
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x0015E048 File Offset: 0x0015C248
	public bool ContainsAnyPlayers()
	{
		Bounds bounds = new Bounds(base.transform.position, new Vector3((float)this.gridResolution * this.gridSpacing, 20f, (float)this.gridResolution * this.gridSpacing));
		for (int i = 0; i < global::BasePlayer.activePlayerList.Count; i++)
		{
			global::BasePlayer basePlayer = global::BasePlayer.activePlayerList[i];
			if (bounds.Contains(basePlayer.transform.position))
			{
				return true;
			}
		}
		for (int j = 0; j < global::BasePlayer.sleepingPlayerList.Count; j++)
		{
			global::BasePlayer basePlayer2 = global::BasePlayer.sleepingPlayerList[j];
			if (bounds.Contains(basePlayer2.transform.position))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060037A6 RID: 14246 RVA: 0x0015E100 File Offset: 0x0015C300
	public void KillPlayers()
	{
		Bounds bounds = new Bounds(base.transform.position, new Vector3((float)this.gridResolution * this.gridSpacing, 20f, (float)this.gridResolution * this.gridSpacing));
		for (int i = 0; i < global::BasePlayer.activePlayerList.Count; i++)
		{
			global::BasePlayer basePlayer = global::BasePlayer.activePlayerList[i];
			if (bounds.Contains(basePlayer.transform.position))
			{
				basePlayer.Hurt(10000f, Rust.DamageType.Suicide, null, false);
			}
		}
		for (int j = 0; j < global::BasePlayer.sleepingPlayerList.Count; j++)
		{
			global::BasePlayer basePlayer2 = global::BasePlayer.sleepingPlayerList[j];
			if (bounds.Contains(basePlayer2.transform.position))
			{
				basePlayer2.Hurt(10000f, Rust.DamageType.Suicide, null, false);
			}
		}
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x0015E1D0 File Offset: 0x0015C3D0
	internal override void DoServerDestroy()
	{
		this.KillPlayers();
		if (this.exitPortal.IsValid(true))
		{
			this.exitPortal.Get(true).Kill(global::BaseNetworkable.DestroyMode.None);
		}
		base.DoServerDestroy();
	}

	// Token: 0x060037A8 RID: 14248 RVA: 0x0015E200 File Offset: 0x0015C400
	public override void ServerInit()
	{
		if (!Rust.Application.isLoadingSave)
		{
			this.baseseed = (this.seed = (uint)UnityEngine.Random.Range(0, 12345567));
			string str = "Spawning dungeon with seed :";
			int num = (int)this.seed;
			Debug.Log(str + num.ToString());
		}
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.DoGeneration();
			global::BasePortal component = global::GameManager.server.CreateEntity(this.exitPortalPrefab.resourcePath, this.entranceHack.exitPointHack.position, this.entranceHack.exitPointHack.rotation, true).GetComponent<global::BasePortal>();
			component.Spawn();
			this.exitPortal.Set(component);
		}
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x0015E2AC File Offset: 0x0015C4AC
	public void DoGeneration()
	{
		this.GenerateGrid();
		this.CreateAIZ();
		if (base.isServer)
		{
			Debug.Log("Server DoGeneration,calling routine update nav mesh");
			base.StartCoroutine(this.UpdateNavMesh());
		}
		base.Invoke(new Action(this.InitSpawnGroups), 1f);
	}

	// Token: 0x060037AA RID: 14250 RVA: 0x0015E2FC File Offset: 0x0015C4FC
	private void CreateAIZ()
	{
		global::AIInformationZone aiinformationZone = base.gameObject.AddComponent<global::AIInformationZone>();
		aiinformationZone.UseCalculatedCoverDistances = false;
		aiinformationZone.bounds.extents = new Vector3((float)this.gridResolution * this.gridSpacing * 0.75f, 10f, (float)this.gridResolution * this.gridSpacing * 0.75f);
		aiinformationZone.Init();
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x0015E360 File Offset: 0x0015C560
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.DoGeneration();
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x0015E370 File Offset: 0x0015C570
	public IEnumerator UpdateNavMesh()
	{
		Debug.Log("Dungeon Building navmesh");
		yield return base.StartCoroutine(this.monumentNavMesh.UpdateNavMeshAndWait());
		Debug.Log("Dungeon done!");
		yield break;
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x0015E380 File Offset: 0x0015C580
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.proceduralDungeon == null)
		{
			info.msg.proceduralDungeon = Pool.Get<ProceduralDungeon>();
		}
		info.msg.proceduralDungeon.seed = this.baseseed;
		info.msg.proceduralDungeon.exitPortalID = this.exitPortal.uid;
		info.msg.proceduralDungeon.mapOffset = this.mapOffset;
	}

	// Token: 0x060037AE RID: 14254 RVA: 0x0015E3F8 File Offset: 0x0015C5F8
	public global::BasePortal GetExitPortal()
	{
		return this.exitPortal.Get(true);
	}

	// Token: 0x060037AF RID: 14255 RVA: 0x0015E408 File Offset: 0x0015C608
	public void InitSpawnGroups()
	{
		foreach (global::ProceduralDungeonCell proceduralDungeonCell in this.spawnedCells)
		{
			if (!(this.entranceHack != null) || Vector3.Distance(this.entranceHack.transform.position, proceduralDungeonCell.transform.position) >= 20f)
			{
				global::SpawnGroup[] spawnGroups = proceduralDungeonCell.spawnGroups;
				for (int i = 0; i < spawnGroups.Length; i++)
				{
					spawnGroups[i].Spawn();
				}
			}
		}
	}

	// Token: 0x060037B0 RID: 14256 RVA: 0x0015E4A8 File Offset: 0x0015C6A8
	public void CleanupSpawnGroups()
	{
		foreach (global::ProceduralDungeonCell proceduralDungeonCell in this.spawnedCells)
		{
			global::SpawnGroup[] spawnGroups = proceduralDungeonCell.spawnGroups;
			for (int i = 0; i < spawnGroups.Length; i++)
			{
				spawnGroups[i].Clear();
			}
		}
	}

	// Token: 0x060037B1 RID: 14257 RVA: 0x0015E510 File Offset: 0x0015C710
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.proceduralDungeon != null)
		{
			this.baseseed = (this.seed = info.msg.proceduralDungeon.seed);
			this.exitPortal.uid = info.msg.proceduralDungeon.exitPortalID;
			this.mapOffset = info.msg.proceduralDungeon.mapOffset;
		}
	}

	// Token: 0x060037B2 RID: 14258 RVA: 0x0015E584 File Offset: 0x0015C784
	[ExecuteInEditMode]
	[ContextMenu("Test Grid")]
	public void GenerateGrid()
	{
		Vector3 a = base.transform.position - new Vector3((float)this.gridResolution * this.gridSpacing * 0.5f, 0f, (float)this.gridResolution * this.gridSpacing * 0.5f);
		this.RetireAllCells();
		this.grid = new bool[this.gridResolution * this.gridResolution];
		for (int i = 0; i < this.grid.Length; i++)
		{
			this.grid[i] = ((SeedRandom.Range(ref this.seed, 0, 2) == 0) ? true : false);
		}
		this.SetEntrance(3, 0);
		for (int j = 0; j < this.gridResolution; j++)
		{
			for (int k = 0; k < this.gridResolution; k++)
			{
				if (this.GetGridState(j, k) && !this.HasPathToEntrance(j, k))
				{
					this.SetGridState(j, k, false);
				}
			}
		}
		for (int l = 0; l < this.gridResolution; l++)
		{
			for (int m = 0; m < this.gridResolution; m++)
			{
				if (this.GetGridState(l, m))
				{
					bool gridState = this.GetGridState(l, m + 1);
					bool gridState2 = this.GetGridState(l, m - 1);
					bool gridState3 = this.GetGridState(l - 1, m);
					bool gridState4 = this.GetGridState(l + 1, m);
					bool flag = this.IsEntrance(l, m);
					global::GameObjectRef gameObjectRef = null;
					global::ProceduralDungeonCell x = null;
					if (x == null)
					{
						foreach (global::GameObjectRef gameObjectRef2 in this.cellPrefabReferences)
						{
							global::ProceduralDungeonCell component = gameObjectRef2.Get().GetComponent<global::ProceduralDungeonCell>();
							if (component.north == gridState && component.south == gridState2 && component.west == gridState3 && component.east == gridState4 && component.entrance == flag)
							{
								x = component;
								gameObjectRef = gameObjectRef2;
								break;
							}
						}
					}
					if (x != null)
					{
						global::ProceduralDungeonCell proceduralDungeonCell = this.CellInstantiate(gameObjectRef.resourcePath);
						proceduralDungeonCell.transform.position = a + new Vector3((float)l * this.gridSpacing, 0f, (float)m * this.gridSpacing);
						this.spawnedCells.Add(proceduralDungeonCell);
						proceduralDungeonCell.transform.SetParent(base.transform);
						if (proceduralDungeonCell.entrance && this.entranceHack == null)
						{
							this.entranceHack = proceduralDungeonCell;
						}
					}
				}
			}
		}
	}

	// Token: 0x060037B3 RID: 14259 RVA: 0x0015E81C File Offset: 0x0015CA1C
	public global::ProceduralDungeonCell CellInstantiate(string path)
	{
		if (base.isServer)
		{
			return global::GameManager.server.CreatePrefab(path, true).GetComponent<global::ProceduralDungeonCell>();
		}
		return null;
	}

	// Token: 0x060037B4 RID: 14260 RVA: 0x0015E83C File Offset: 0x0015CA3C
	public void RetireCell(GameObject cell)
	{
		if (cell == null)
		{
			return;
		}
		if (base.isServer)
		{
			global::GameManager.server.Retire(cell);
		}
	}

	// Token: 0x060037B5 RID: 14261 RVA: 0x0015E85C File Offset: 0x0015CA5C
	public void RetireAllCells()
	{
		if (base.isServer)
		{
			this.CleanupSpawnGroups();
		}
		for (int i = this.spawnedCells.Count - 1; i >= 0; i--)
		{
			global::ProceduralDungeonCell proceduralDungeonCell = this.spawnedCells[i];
			if (proceduralDungeonCell)
			{
				this.RetireCell(proceduralDungeonCell.gameObject);
			}
		}
		this.spawnedCells.Clear();
	}

	// Token: 0x060037B6 RID: 14262 RVA: 0x0015E8BC File Offset: 0x0015CABC
	public bool CanSeeEntrance(int x, int y, ref List<int> checkedCells)
	{
		int gridIndex = this.GetGridIndex(x, y);
		if (checkedCells.Contains(gridIndex))
		{
			return false;
		}
		checkedCells.Add(gridIndex);
		if (!this.GetGridState(x, y))
		{
			return false;
		}
		if (this.IsEntrance(x, y))
		{
			return true;
		}
		bool flag = this.CanSeeEntrance(x, y + 1, ref checkedCells);
		bool flag2 = this.CanSeeEntrance(x, y - 1, ref checkedCells);
		bool flag3 = this.CanSeeEntrance(x - 1, y, ref checkedCells);
		bool flag4 = this.CanSeeEntrance(x + 1, y, ref checkedCells);
		return flag || flag4 || flag3 || flag2;
	}

	// Token: 0x060037B7 RID: 14263 RVA: 0x0015E934 File Offset: 0x0015CB34
	public bool HasPathToEntrance(int x, int y)
	{
		List<int> list = new List<int>();
		bool result = this.CanSeeEntrance(x, y, ref list);
		list.Clear();
		return result;
	}

	// Token: 0x060037B8 RID: 14264 RVA: 0x0015E958 File Offset: 0x0015CB58
	public bool CanFindEntrance(int x, int y)
	{
		new List<int>();
		this.GetGridState(x, y + 1);
		this.GetGridState(x, y - 1);
		this.GetGridState(x - 1, y);
		this.GetGridState(x + 1, y);
		return true;
	}

	// Token: 0x060037B9 RID: 14265 RVA: 0x0015E990 File Offset: 0x0015CB90
	public bool IsEntrance(int x, int y)
	{
		return this.GetGridIndex(x, y) == this.GetEntranceIndex();
	}

	// Token: 0x060037BA RID: 14266 RVA: 0x0015E9A4 File Offset: 0x0015CBA4
	public int GetEntranceIndex()
	{
		return this.GetGridIndex(3, 0);
	}

	// Token: 0x060037BB RID: 14267 RVA: 0x0015E9B0 File Offset: 0x0015CBB0
	public void SetEntrance(int x, int y)
	{
		this.grid[this.GetGridIndex(x, y)] = true;
		this.grid[this.GetGridIndex(x, y + 1)] = true;
		this.grid[this.GetGridIndex(x - 1, y)] = false;
		this.grid[this.GetGridIndex(x + 1, y)] = false;
		this.grid[this.GetGridIndex(x, y + 2)] = true;
		this.grid[this.GetGridIndex(x + 1, y + 2)] = ((SeedRandom.Range(ref this.seed, 0, 1) == 1) ? true : false);
		this.grid[this.GetGridIndex(x + 2, y + 2)] = ((SeedRandom.Range(ref this.seed, 0, 1) == 1) ? true : false);
		this.grid[this.GetGridIndex(x, y + 3)] = true;
		this.grid[this.GetGridIndex(x, y + 4)] = true;
		this.grid[this.GetGridIndex(x - 1, y + 4)] = ((SeedRandom.Range(ref this.seed, 0, 1) == 1) ? true : false);
		this.grid[this.GetGridIndex(x - 2, y + 4)] = ((SeedRandom.Range(ref this.seed, 0, 1) == 1) ? true : false);
	}

	// Token: 0x060037BC RID: 14268 RVA: 0x0015EAD8 File Offset: 0x0015CCD8
	public void SetGridState(int x, int y, bool state)
	{
		int gridIndex = this.GetGridIndex(x, y);
		this.grid[gridIndex] = state;
	}

	// Token: 0x060037BD RID: 14269 RVA: 0x0015EAF8 File Offset: 0x0015CCF8
	public bool GetGridState(int x, int y)
	{
		return this.GetGridIndex(x, y) < this.grid.Length && x >= 0 && x < this.gridResolution && y >= 0 && y < this.gridResolution && this.grid[this.GetGridIndex(x, y)];
	}

	// Token: 0x060037BE RID: 14270 RVA: 0x0015EB48 File Offset: 0x0015CD48
	public int GetGridX(int index)
	{
		return index % this.gridResolution;
	}

	// Token: 0x060037BF RID: 14271 RVA: 0x0015EB54 File Offset: 0x0015CD54
	public int GetGridY(int index)
	{
		return Mathf.FloorToInt((float)index / (float)this.gridResolution);
	}

	// Token: 0x060037C0 RID: 14272 RVA: 0x0015EB68 File Offset: 0x0015CD68
	public int GetGridIndex(int x, int y)
	{
		return y * this.gridResolution + x;
	}

	// Token: 0x04002394 RID: 9108
	public int gridResolution = 6;

	// Token: 0x04002395 RID: 9109
	public float gridSpacing = 12f;

	// Token: 0x04002396 RID: 9110
	public bool[] grid;

	// Token: 0x04002397 RID: 9111
	public List<global::GameObjectRef> cellPrefabReferences = new List<global::GameObjectRef>();

	// Token: 0x04002398 RID: 9112
	public List<global::ProceduralDungeonCell> spawnedCells = new List<global::ProceduralDungeonCell>();

	// Token: 0x04002399 RID: 9113
	public global::EnvironmentVolume envVolume;

	// Token: 0x0400239A RID: 9114
	public global::MonumentNavMesh monumentNavMesh;

	// Token: 0x0400239B RID: 9115
	public global::GameObjectRef exitPortalPrefab;

	// Token: 0x0400239C RID: 9116
	private global::EntityRef<global::BasePortal> exitPortal;

	// Token: 0x0400239D RID: 9117
	public global::TriggerRadiation exitRadiation;

	// Token: 0x0400239E RID: 9118
	public uint seed;

	// Token: 0x0400239F RID: 9119
	public uint baseseed;

	// Token: 0x040023A0 RID: 9120
	public Vector3 mapOffset = Vector3.zero;

	// Token: 0x040023A1 RID: 9121
	public static readonly List<global::ProceduralDynamicDungeon> dungeons = new List<global::ProceduralDynamicDungeon>();

	// Token: 0x040023A2 RID: 9122
	public global::ProceduralDungeonCell entranceHack;
}
