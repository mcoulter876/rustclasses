using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Oxide.Core;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000A52 RID: 2642
public class ServerBuildingManager : global::BuildingManager
{
	// Token: 0x060053B0 RID: 21424 RVA: 0x001DEAC4 File Offset: 0x001DCCC4
	public void CheckSplit(global::DecayEntity ent)
	{
		if (ent.buildingID == 0U)
		{
			return;
		}
		global::BuildingManager.Building building = ent.GetBuilding();
		if (building == null)
		{
			return;
		}
		if (this.ShouldSplit(building))
		{
			this.Split(building);
		}
	}

	// Token: 0x060053B1 RID: 21425 RVA: 0x001DEAF8 File Offset: 0x001DCCF8
	private bool ShouldSplit(global::BuildingManager.Building building)
	{
		if (building.HasBuildingBlocks())
		{
			building.buildingBlocks[0].EntityLinkBroadcast();
			using (ListHashSet<global::BuildingBlock>.Enumerator enumerator = building.buildingBlocks.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.ReceivedEntityLinkBroadcast())
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x060053B2 RID: 21426 RVA: 0x001DEB6C File Offset: 0x001DCD6C
	private void Split(global::BuildingManager.Building oldBuilding)
	{
		List<global::BuildingManager.Building> list = Facepunch.Pool.Get<List<global::BuildingManager.Building>>();
		global::BuildingManager.Building largestSplit = null;
		while (oldBuilding.HasBuildingBlocks())
		{
			global::BaseEntity baseEntity = oldBuilding.buildingBlocks[0];
			uint newID = global::BuildingManager.server.NewBuildingID();
			Interface.CallHook("OnBuildingSplit", oldBuilding, newID);
			baseEntity.EntityLinkBroadcast<global::BuildingBlock>(delegate(global::BuildingBlock b)
			{
				b.AttachToBuilding(newID);
			});
			global::BuildingManager.Building building = global::BuildingManager.server.GetBuilding(newID);
			if (building != null)
			{
				list.Add(building);
			}
		}
		int num = 0;
		foreach (global::BuildingManager.Building building2 in list)
		{
			if (building2.buildingBlocks.Count > num)
			{
				num = building2.buildingBlocks.Count;
				largestSplit = building2;
			}
		}
		global::ServerBuildingManager.SplitEntities<global::BuildingPrivlidge>(oldBuilding.buildingPrivileges, largestSplit);
		global::ServerBuildingManager.SplitEntities<global::DecayEntity>(oldBuilding.decayEntities, largestSplit);
		if (ConVar.AI.nav_carve_use_building_optimization)
		{
			oldBuilding.isNavMeshCarvingDirty = true;
			int num2 = 2;
			this.UpdateNavMeshCarver(oldBuilding, ref num2, 0);
		}
		Facepunch.Pool.FreeUnmanaged<global::BuildingManager.Building>(ref list);
	}

	// Token: 0x060053B3 RID: 21427 RVA: 0x001DEC8C File Offset: 0x001DCE8C
	private static void SplitEntities<T>(ListHashSet<T> input, global::BuildingManager.Building largestSplit) where T : global::DecayEntity
	{
		List<T> list = Facepunch.Pool.Get<List<T>>();
		list.AddRange(input);
		foreach (T t in list)
		{
			global::BuildingBlock nearbyBuildingBlock = t.GetNearbyBuildingBlock();
			uint num = (t is global::ContainerCorpse || t.GetParentEntity() is global::ContainerCorpse) ? largestSplit.ID : 0U;
			t.AttachToBuilding(nearbyBuildingBlock ? nearbyBuildingBlock.buildingID : num);
		}
		Facepunch.Pool.FreeUnmanaged<T>(ref list);
	}

	// Token: 0x060053B4 RID: 21428 RVA: 0x001DED40 File Offset: 0x001DCF40
	public void CheckMerge(global::DecayEntity ent)
	{
		if (ent.buildingID == 0U)
		{
			return;
		}
		global::BuildingManager.Building building = ent.GetBuilding();
		if (building == null)
		{
			return;
		}
		ent.EntityLinkMessage<global::BuildingBlock>(delegate(global::BuildingBlock b)
		{
			global::BuildingManager.Building building;
			if (b.buildingID != building.ID)
			{
				building = b.GetBuilding();
				if (building != null)
				{
					this.Merge(building, building);
				}
			}
		});
		if (ConVar.AI.nav_carve_use_building_optimization)
		{
			building.isNavMeshCarvingDirty = true;
			int num = 2;
			this.UpdateNavMeshCarver(building, ref num, 0);
		}
	}

	// Token: 0x060053B5 RID: 21429 RVA: 0x001DEDB0 File Offset: 0x001DCFB0
	private void Merge(global::BuildingManager.Building building1, global::BuildingManager.Building building2)
	{
		Interface.CallHook("OnBuildingMerge", this, building1, building2);
		while (building2.HasDecayEntities())
		{
			building2.decayEntities[0].AttachToBuilding(building1.ID);
		}
		if (ConVar.AI.nav_carve_use_building_optimization)
		{
			building1.isNavMeshCarvingDirty = true;
			building2.isNavMeshCarvingDirty = true;
			int num = 3;
			this.UpdateNavMeshCarver(building1, ref num, 0);
			this.UpdateNavMeshCarver(building1, ref num, 0);
		}
	}

	// Token: 0x060053B6 RID: 21430 RVA: 0x001DEE18 File Offset: 0x001DD018
	public void Cycle()
	{
		using (TimeWarning.New("StabilityCheckQueue", 0))
		{
			global::StabilityEntity.stabilityCheckQueue.RunQueue((double)ConVar.Stability.stabilityqueue);
		}
		using (TimeWarning.New("UpdateSurroundingsQueue", 0))
		{
			global::StabilityEntity.updateSurroundingsQueue.RunQueue((double)ConVar.Stability.surroundingsqueue);
		}
		using (TimeWarning.New("UpdateSkinQueue", 0))
		{
			global::BuildingBlock.updateSkinQueueServer.RunQueue(1.0);
		}
		using (TimeWarning.New("BuildingDecayTick", 0))
		{
			int num = 5;
			BufferList<global::BuildingManager.Building> values = this.buildingDictionary.Values;
			int num2 = this.decayTickBuildingIndex;
			while (num2 < values.Count && num > 0)
			{
				BufferList<global::DecayEntity> values2 = values[num2].decayEntities.Values;
				int num3 = this.decayTickEntityIndex;
				while (num3 < values2.Count && num > 0)
				{
					values2[num3].DecayTick();
					num--;
					if (num <= 0)
					{
						this.decayTickBuildingIndex = num2;
						this.decayTickEntityIndex = num3;
					}
					num3++;
				}
				if (num > 0)
				{
					this.decayTickEntityIndex = 0;
				}
				num2++;
			}
			if (num > 0)
			{
				this.decayTickBuildingIndex = 0;
			}
		}
		using (TimeWarning.New("WorldDecayTick", 0))
		{
			int num4 = 5;
			BufferList<global::DecayEntity> values3 = this.decayEntities.Values;
			int num5 = this.decayTickWorldIndex;
			while (num5 < values3.Count && num4 > 0)
			{
				values3[num5].DecayTick();
				num4--;
				if (num4 <= 0)
				{
					this.decayTickWorldIndex = num5;
				}
				num5++;
			}
			if (num4 > 0)
			{
				this.decayTickWorldIndex = 0;
			}
		}
		if (ConVar.AI.nav_carve_use_building_optimization)
		{
			using (TimeWarning.New("NavMeshCarving", 0))
			{
				int num6 = 5;
				BufferList<global::BuildingManager.Building> values4 = this.buildingDictionary.Values;
				int num7 = this.navmeshCarveTickBuildingIndex;
				while (num7 < values4.Count && num6 > 0)
				{
					global::BuildingManager.Building building = values4[num7];
					this.UpdateNavMeshCarver(building, ref num6, num7);
					num7++;
				}
				if (num6 > 0)
				{
					this.navmeshCarveTickBuildingIndex = 0;
				}
			}
		}
	}

	// Token: 0x060053B7 RID: 21431 RVA: 0x001DF080 File Offset: 0x001DD280
	public void UpdateNavMeshCarver(global::BuildingManager.Building building, ref int ticks, int i)
	{
		if (!ConVar.AI.nav_carve_use_building_optimization || (!building.isNavMeshCarveOptimized && building.navmeshCarvers.Count < ConVar.AI.nav_carve_min_building_blocks_to_apply_optimization))
		{
			return;
		}
		if (building.isNavMeshCarvingDirty)
		{
			building.isNavMeshCarvingDirty = false;
			if (building.navmeshCarvers == null)
			{
				if (building.buildingNavMeshObstacle != null)
				{
					UnityEngine.Object.Destroy(building.buildingNavMeshObstacle.gameObject);
					building.buildingNavMeshObstacle = null;
					building.isNavMeshCarveOptimized = false;
				}
				return;
			}
			Vector3 vector = new Vector3(global::World.Size, global::World.Size, global::World.Size);
			Vector3 vector2 = new Vector3((float)(-(float)((ulong)global::World.Size)), (float)(-(float)((ulong)global::World.Size)), (float)(-(float)((ulong)global::World.Size)));
			int count = building.navmeshCarvers.Count;
			if (count > 0)
			{
				for (int j = 0; j < count; j++)
				{
					NavMeshObstacle navMeshObstacle = building.navmeshCarvers[j];
					if (navMeshObstacle.enabled)
					{
						navMeshObstacle.enabled = false;
					}
					for (int k = 0; k < 3; k++)
					{
						if (navMeshObstacle.transform.position[k] < vector[k])
						{
							vector[k] = navMeshObstacle.transform.position[k];
						}
						if (navMeshObstacle.transform.position[k] > vector2[k])
						{
							vector2[k] = navMeshObstacle.transform.position[k];
						}
					}
				}
				Vector3 vector3 = (vector2 + vector) * 0.5f;
				Vector3 vector4 = Vector3.zero;
				float num = Mathf.Abs(vector3.x - vector.x);
				float num2 = Mathf.Abs(vector3.y - vector.y);
				float num3 = Mathf.Abs(vector3.z - vector.z);
				float num4 = Mathf.Abs(vector2.x - vector3.x);
				float num5 = Mathf.Abs(vector2.y - vector3.y);
				float num6 = Mathf.Abs(vector2.z - vector3.z);
				vector4.x = Mathf.Max((num > num4) ? num : num4, ConVar.AI.nav_carve_min_base_size);
				vector4.y = Mathf.Max((num2 > num5) ? num2 : num5, ConVar.AI.nav_carve_min_base_size);
				vector4.z = Mathf.Max((num3 > num6) ? num3 : num6, ConVar.AI.nav_carve_min_base_size);
				if (count < 10)
				{
					vector4 *= ConVar.AI.nav_carve_size_multiplier;
				}
				else
				{
					vector4 *= ConVar.AI.nav_carve_size_multiplier - 1f;
				}
				if (building.navmeshCarvers.Count > 0)
				{
					if (building.buildingNavMeshObstacle == null)
					{
						building.buildingNavMeshObstacle = new GameObject(string.Format("Building ({0}) NavMesh Carver", building.ID)).AddComponent<NavMeshObstacle>();
						building.buildingNavMeshObstacle.enabled = false;
						building.buildingNavMeshObstacle.carving = true;
						building.buildingNavMeshObstacle.shape = NavMeshObstacleShape.Box;
						building.buildingNavMeshObstacle.height = ConVar.AI.nav_carve_height;
						building.isNavMeshCarveOptimized = true;
					}
					if (building.buildingNavMeshObstacle != null)
					{
						building.buildingNavMeshObstacle.transform.position = vector3;
						building.buildingNavMeshObstacle.size = vector4;
						if (!building.buildingNavMeshObstacle.enabled)
						{
							building.buildingNavMeshObstacle.enabled = true;
						}
					}
				}
			}
			else if (building.buildingNavMeshObstacle != null)
			{
				UnityEngine.Object.Destroy(building.buildingNavMeshObstacle.gameObject);
				building.buildingNavMeshObstacle = null;
				building.isNavMeshCarveOptimized = false;
			}
			ticks--;
			if (ticks <= 0)
			{
				this.navmeshCarveTickBuildingIndex = i;
			}
		}
	}

	// Token: 0x060053B8 RID: 21432 RVA: 0x001DF42C File Offset: 0x001DD62C
	public uint NewBuildingID()
	{
		uint result = this.maxBuildingID + 1U;
		this.maxBuildingID = result;
		return result;
	}

	// Token: 0x060053B9 RID: 21433 RVA: 0x001DF44C File Offset: 0x001DD64C
	public void LoadBuildingID(uint id)
	{
		this.maxBuildingID = Mathx.Max(this.maxBuildingID, id);
	}

	// Token: 0x060053BA RID: 21434 RVA: 0x001DF460 File Offset: 0x001DD660
	protected override global::BuildingManager.Building CreateBuilding(uint id)
	{
		return new global::BuildingManager.Building
		{
			ID = id
		};
	}

	// Token: 0x060053BB RID: 21435 RVA: 0x001DF470 File Offset: 0x001DD670
	protected override void DisposeBuilding(ref global::BuildingManager.Building building)
	{
		building = null;
	}

	// Token: 0x04004167 RID: 16743
	private int decayTickBuildingIndex;

	// Token: 0x04004168 RID: 16744
	private int decayTickEntityIndex;

	// Token: 0x04004169 RID: 16745
	private int decayTickWorldIndex;

	// Token: 0x0400416A RID: 16746
	private int navmeshCarveTickBuildingIndex;

	// Token: 0x0400416B RID: 16747
	private uint maxBuildingID;
}
