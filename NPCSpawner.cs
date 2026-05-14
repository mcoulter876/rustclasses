using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x02000B55 RID: 2901
public class NPCSpawner : global::SpawnGroup
{
	// Token: 0x0600574E RID: 22350 RVA: 0x001EF1A4 File Offset: 0x001ED3A4
	public override void SpawnInitial()
	{
		if (!ConVar.AI.npc_spawn_on_cargo_ship && base.transform.root.ToBaseEntity(false) is global::CargoShip)
		{
			base.enabled = false;
			return;
		}
		if (!ConVar.AI.npc_spawn_on_junkpile && base.transform.root.ToBaseEntity(false) is global::JunkPile)
		{
			base.enabled = false;
			return;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(base.transform.position))
		{
			List<global::DeepSeaIsland> list = Facepunch.Pool.GetList<global::DeepSeaIsland>();
			global::Vis.Entities<global::DeepSeaIsland>(base.transform.position, 10f, list, 8454145, QueryTriggerInteraction.Collide);
			global::DeepSeaIsland deepSeaIsland = (list.Count > 0) ? list[0] : null;
			Facepunch.Pool.FreeUnmanaged<global::DeepSeaIsland>(ref list);
			if (deepSeaIsland != null)
			{
				this.monumentNavMesh = deepSeaIsland.monumentNavMesh;
				if (!ConVar.AI.npc_spawn_on_deep_sea_islands)
				{
					base.enabled = false;
					return;
				}
			}
		}
		this.fillOnSpawn = this.shouldFillOnSpawn;
		if (this.WaitingForNavMesh())
		{
			base.Invoke(new Action(this.LateSpawn), 10f);
			return;
		}
		base.SpawnInitial();
	}

	// Token: 0x0600574F RID: 22351 RVA: 0x001EF2A4 File Offset: 0x001ED4A4
	public bool WaitingForNavMesh()
	{
		if (this.monumentNavMesh != null)
		{
			return this.monumentNavMesh.IsBuilding;
		}
		return !global::DungeonNavmesh.NavReady() || !ConVar.AI.move;
	}

	// Token: 0x06005750 RID: 22352 RVA: 0x001EF2D4 File Offset: 0x001ED4D4
	public void LateSpawn()
	{
		if (!this.WaitingForNavMesh())
		{
			this.SpawnInitial();
			if (ConVar.AI.logIssues)
			{
				string recursiveName = base.transform.GetRecursiveName("");
				Debug.Log("SpawnGroup spawning: \"" + recursiveName + "\"");
				return;
			}
		}
		else
		{
			base.Invoke(new Action(this.LateSpawn), 5f);
		}
	}

	// Token: 0x06005751 RID: 22353 RVA: 0x001EF334 File Offset: 0x001ED534
	protected override void PostSpawnProcess(global::BaseEntity entity, global::BaseSpawnPoint spawnPoint)
	{
		base.PostSpawnProcess(entity, spawnPoint);
		global::BaseNavigator component = entity.GetComponent<global::BaseNavigator>();
		if (this.AdditionalLOSBlockingLayer != 0 && entity != null)
		{
			global::HumanNPC humanNPC = entity as global::HumanNPC;
			if (humanNPC != null)
			{
				humanNPC.AdditionalLosBlockingLayer = this.AdditionalLOSBlockingLayer;
			}
		}
		global::HumanNPC humanNPC2 = entity as global::HumanNPC;
		if (humanNPC2 != null)
		{
			if (this.Loadouts != null && this.Loadouts.Length != 0)
			{
				humanNPC2.EquipLoadout(this.Loadouts);
			}
			this.ModifyHumanBrainStats(humanNPC2.Brain);
		}
		if (this.VirtualInfoZone != null)
		{
			if (this.VirtualInfoZone.Virtual)
			{
				global::NPCPlayer npcplayer = entity as global::NPCPlayer;
				if (npcplayer != null)
				{
					npcplayer.VirtualInfoZone = this.VirtualInfoZone;
					if (humanNPC2 != null)
					{
						humanNPC2.VirtualInfoZone.RegisterSleepableEntity(humanNPC2.Brain);
					}
				}
			}
			else
			{
				Debug.LogError("NPCSpawner trying to set a virtual info zone without the Virtual property!");
			}
		}
		if (component != null)
		{
			component.Path = this.Path;
			component.AStarGraph = this.AStarGraph;
		}
		if (this.attachToParent)
		{
			entity.SetParent(this.attachToParent, true, false);
		}
	}

	// Token: 0x06005752 RID: 22354 RVA: 0x001EF44C File Offset: 0x001ED64C
	private void ModifyHumanBrainStats(global::BaseAIBrain brain)
	{
		if (!this.UseStatModifiers)
		{
			return;
		}
		if (brain == null)
		{
			return;
		}
		brain.SenseRange = this.SenseRange;
		brain.TargetLostRange *= this.TargetLostRange;
		brain.AttackRangeMultiplier = this.AttackRangeMultiplier;
		brain.ListenRange = this.ListenRange;
		brain.CheckLOS = this.CheckLOS;
		if (this.CanUseHealingItemsChance > 0f)
		{
			brain.CanUseHealingItems = (UnityEngine.Random.Range(0f, 1f) <= this.CanUseHealingItemsChance);
		}
	}

	// Token: 0x04004556 RID: 17750
	public int AdditionalLOSBlockingLayer;

	// Token: 0x04004557 RID: 17751
	public global::MonumentNavMesh monumentNavMesh;

	// Token: 0x04004558 RID: 17752
	public bool shouldFillOnSpawn;

	// Token: 0x04004559 RID: 17753
	[Header("InfoZone Config")]
	public global::AIInformationZone VirtualInfoZone;

	// Token: 0x0400455A RID: 17754
	[Header("Navigator Config")]
	public global::AIMovePointPath Path;

	// Token: 0x0400455B RID: 17755
	public global::BasePath AStarGraph;

	// Token: 0x0400455C RID: 17756
	[Header("Human Stat Replacements")]
	public bool UseStatModifiers;

	// Token: 0x0400455D RID: 17757
	public float SenseRange = 30f;

	// Token: 0x0400455E RID: 17758
	public bool CheckLOS = true;

	// Token: 0x0400455F RID: 17759
	public float TargetLostRange = 50f;

	// Token: 0x04004560 RID: 17760
	public float AttackRangeMultiplier = 1f;

	// Token: 0x04004561 RID: 17761
	public float ListenRange = 10f;

	// Token: 0x04004562 RID: 17762
	public float CanUseHealingItemsChance;

	// Token: 0x04004563 RID: 17763
	[Header("Loadout Replacements")]
	public global::PlayerInventoryProperties[] Loadouts;

	// Token: 0x04004564 RID: 17764
	[Header("Parenting")]
	public global::BaseEntity attachToParent;
}
