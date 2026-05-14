using System;
using ConVar;
using Development.Attributes;
using UnityEngine.AI;

// Token: 0x02000A50 RID: 2640
[Development.Attributes.ResetStaticFields]
public abstract class BuildingManager
{
	// Token: 0x06005399 RID: 21401 RVA: 0x001DE654 File Offset: 0x001DC854
	public global::BuildingManager.Building GetBuilding(uint buildingID)
	{
		global::BuildingManager.Building result = null;
		this.buildingDictionary.TryGetValue(buildingID, out result);
		return result;
	}

	// Token: 0x0600539A RID: 21402 RVA: 0x001DE674 File Offset: 0x001DC874
	public void Add(global::DecayEntity ent)
	{
		if (ent.buildingID == 0U)
		{
			if (!this.decayEntities.Contains(ent))
			{
				this.decayEntities.Add(ent);
			}
			return;
		}
		global::BuildingManager.Building building = this.GetBuilding(ent.buildingID);
		if (building == null)
		{
			building = this.CreateBuilding(ent.buildingID);
			this.buildingDictionary.Add(ent.buildingID, building);
		}
		building.Add(ent);
		building.Dirty();
	}

	// Token: 0x0600539B RID: 21403 RVA: 0x001DE6E0 File Offset: 0x001DC8E0
	public void Remove(global::DecayEntity ent)
	{
		if (ent.buildingID == 0U)
		{
			this.decayEntities.Remove(ent);
			return;
		}
		global::BuildingManager.Building building = this.GetBuilding(ent.buildingID);
		if (building == null)
		{
			return;
		}
		building.Remove(ent);
		if (building.IsEmpty())
		{
			this.buildingDictionary.Remove(ent.buildingID);
			this.DisposeBuilding(ref building);
			return;
		}
		building.Dirty();
	}

	// Token: 0x0600539C RID: 21404 RVA: 0x001DE744 File Offset: 0x001DC944
	public void Clear()
	{
		this.buildingDictionary.Clear();
	}

	// Token: 0x0600539D RID: 21405
	protected abstract global::BuildingManager.Building CreateBuilding(uint id);

	// Token: 0x0600539E RID: 21406
	protected abstract void DisposeBuilding(ref global::BuildingManager.Building building);

	// Token: 0x0400415B RID: 16731
	public static global::ServerBuildingManager server = new global::ServerBuildingManager();

	// Token: 0x0400415C RID: 16732
	public ListHashSet<global::DecayEntity> decayEntities = new ListHashSet<global::DecayEntity>();

	// Token: 0x0400415D RID: 16733
	public ListDictionary<uint, global::BuildingManager.Building> buildingDictionary = new ListDictionary<uint, global::BuildingManager.Building>();

	// Token: 0x02000A51 RID: 2641
	public class Building
	{
		// Token: 0x060053A1 RID: 21409 RVA: 0x001DE780 File Offset: 0x001DC980
		public bool IsEmpty()
		{
			return !this.HasBuildingPrivileges() && !this.HasBuildingBlocks() && !this.HasDecayEntities();
		}

		// Token: 0x060053A2 RID: 21410 RVA: 0x001DE7A4 File Offset: 0x001DC9A4
		public global::BuildingPrivlidge GetDominatingBuildingPrivilege()
		{
			global::BuildingPrivlidge buildingPrivlidge = null;
			if (this.HasBuildingPrivileges())
			{
				for (int i = 0; i < this.buildingPrivileges.Count; i++)
				{
					global::BuildingPrivlidge buildingPrivlidge2 = this.buildingPrivileges[i];
					if (!(buildingPrivlidge2 == null) && buildingPrivlidge2.IsOlderThan(buildingPrivlidge))
					{
						buildingPrivlidge = buildingPrivlidge2;
					}
				}
			}
			return buildingPrivlidge;
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x001DE7F4 File Offset: 0x001DC9F4
		public bool HasBuildingPrivileges()
		{
			return this.buildingPrivileges != null && this.buildingPrivileges.Count > 0;
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x001DE810 File Offset: 0x001DCA10
		public bool HasBuildingBlocks()
		{
			return this.buildingBlocks != null && this.buildingBlocks.Count > 0;
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x001DE82C File Offset: 0x001DCA2C
		public bool HasDecayEntities()
		{
			return this.decayEntities != null && this.decayEntities.Count > 0;
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x001DE848 File Offset: 0x001DCA48
		public void AddBuildingPrivilege(global::BuildingPrivlidge ent)
		{
			if (ent == null)
			{
				return;
			}
			if (!this.buildingPrivileges.Contains(ent))
			{
				this.buildingPrivileges.Add(ent);
			}
		}

		// Token: 0x060053A7 RID: 21415 RVA: 0x001DE870 File Offset: 0x001DCA70
		public void RemoveBuildingPrivilege(global::BuildingPrivlidge ent)
		{
			if (ent == null)
			{
				return;
			}
			this.buildingPrivileges.Remove(ent);
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x001DE88C File Offset: 0x001DCA8C
		public void AddBuildingBlock(global::BuildingBlock ent)
		{
			if (ent == null)
			{
				return;
			}
			if (!this.buildingBlocks.Contains(ent))
			{
				this.buildingBlocks.Add(ent);
				if (ConVar.AI.nav_carve_use_building_optimization)
				{
					NavMeshObstacle component = ent.GetComponent<NavMeshObstacle>();
					if (component != null)
					{
						this.isNavMeshCarvingDirty = true;
						if (this.navmeshCarvers == null)
						{
							this.navmeshCarvers = new ListHashSet<NavMeshObstacle>();
						}
						this.navmeshCarvers.Add(component);
					}
				}
			}
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x001DE8FC File Offset: 0x001DCAFC
		public void RemoveBuildingBlock(global::BuildingBlock ent)
		{
			if (ent == null)
			{
				return;
			}
			this.buildingBlocks.Remove(ent);
			if (ConVar.AI.nav_carve_use_building_optimization && this.navmeshCarvers != null)
			{
				NavMeshObstacle component = ent.GetComponent<NavMeshObstacle>();
				if (component != null)
				{
					this.navmeshCarvers.Remove(component);
					if (this.navmeshCarvers.Count == 0)
					{
						this.navmeshCarvers = null;
					}
					this.isNavMeshCarvingDirty = true;
					if (this.navmeshCarvers == null)
					{
						global::BuildingManager.Building building = ent.GetBuilding();
						if (building != null)
						{
							int num = 2;
							global::BuildingManager.server.UpdateNavMeshCarver(building, ref num, 0);
						}
					}
				}
			}
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x001DE98C File Offset: 0x001DCB8C
		public void AddDecayEntity(global::DecayEntity ent)
		{
			if (ent == null)
			{
				return;
			}
			if (!this.decayEntities.Contains(ent))
			{
				this.decayEntities.Add(ent);
			}
			global::Door door = ent as global::Door;
			if (door != null && !this.doors.Contains(door))
			{
				this.doors.Add(ent as global::Door);
			}
		}

		// Token: 0x060053AB RID: 21419 RVA: 0x001DE9E8 File Offset: 0x001DCBE8
		public void RemoveDecayEntity(global::DecayEntity ent)
		{
			if (ent == null)
			{
				return;
			}
			this.decayEntities.Remove(ent);
			global::Door door = ent as global::Door;
			if (door != null)
			{
				this.doors.Remove(door);
			}
		}

		// Token: 0x060053AC RID: 21420 RVA: 0x001DEA24 File Offset: 0x001DCC24
		public void Add(global::DecayEntity ent)
		{
			this.AddDecayEntity(ent);
			this.AddBuildingBlock(ent as global::BuildingBlock);
			this.AddBuildingPrivilege(ent as global::BuildingPrivlidge);
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x001DEA48 File Offset: 0x001DCC48
		public void Remove(global::DecayEntity ent)
		{
			this.RemoveDecayEntity(ent);
			this.RemoveBuildingBlock(ent as global::BuildingBlock);
			this.RemoveBuildingPrivilege(ent as global::BuildingPrivlidge);
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x001DEA6C File Offset: 0x001DCC6C
		public void Dirty()
		{
			global::BuildingPrivlidge dominatingBuildingPrivilege = this.GetDominatingBuildingPrivilege();
			if (dominatingBuildingPrivilege != null)
			{
				dominatingBuildingPrivilege.BuildingDirty();
			}
		}

		// Token: 0x0400415E RID: 16734
		public uint ID;

		// Token: 0x0400415F RID: 16735
		public ListHashSet<global::BuildingPrivlidge> buildingPrivileges = new ListHashSet<global::BuildingPrivlidge>();

		// Token: 0x04004160 RID: 16736
		public ListHashSet<global::BuildingBlock> buildingBlocks = new ListHashSet<global::BuildingBlock>();

		// Token: 0x04004161 RID: 16737
		public ListHashSet<global::DecayEntity> decayEntities = new ListHashSet<global::DecayEntity>();

		// Token: 0x04004162 RID: 16738
		public ListHashSet<global::Door> doors = new ListHashSet<global::Door>();

		// Token: 0x04004163 RID: 16739
		public NavMeshObstacle buildingNavMeshObstacle;

		// Token: 0x04004164 RID: 16740
		public ListHashSet<NavMeshObstacle> navmeshCarvers;

		// Token: 0x04004165 RID: 16741
		public bool isNavMeshCarvingDirty;

		// Token: 0x04004166 RID: 16742
		public bool isNavMeshCarveOptimized;
	}
}
